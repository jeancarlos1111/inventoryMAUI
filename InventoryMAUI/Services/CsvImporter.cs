using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace InventoryMAUI.Services
{
    internal partial class CsvImporter
    {
        public string? LastImportedFileName { get; private set; }

        public async Task<List<InventoryLot>?> ImportCsvAsync()
        {
            try
            {
                var options = new PickOptions
                {
                    PickerTitle = "Seleccione archivo de inventario",
                    FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.Android, new[] { "text/csv", "application/vnd.ms-excel" } },
                    { DevicePlatform.iOS, new[] { "public.comma-separated-values-text", "public.csv" } },
                    { DevicePlatform.WinUI, new[] { ".csv" } }
                })
                };

                var result = await FilePicker.Default.PickAsync(options);
                if (result == null) return null;

                LastImportedFileName = result.FileName;
                using var stream = await result.OpenReadAsync();
                return await ParseCsvStreamAsync(stream);
            }
            catch (Exception ex)
            {
                // Lanzar la excepción para que sea manejada por el componente
                throw new Exception($"No se pudo cargar el CSV: {ex.Message}", ex);
            }
        }

        public async Task<List<InventoryLot>> ImportSampleCsvAsync()
        {
            try
            {
                Stream? stream = null;
                try
                {
                    stream = await FileSystem.OpenAppPackageFileAsync("wwwroot/sample_lots.csv");
                }
                catch
                {
                    var localPath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "sample_lots.csv");
                    if (File.Exists(localPath))
                    {
                        stream = File.OpenRead(localPath);
                    }
                }

                if (stream == null)
                    throw new FileNotFoundException("No se encontró el archivo de ejemplo sample_lots.csv.");

                LastImportedFileName = "sample_lots.csv (ejemplo)";
                List<InventoryLot> records;
                using (stream)
                {
                    records = await ParseCsvStreamAsync(stream);
                }

                // Ajustar fechas relativas a la fecha actual para que el ejemplo siempre tenga
                // lotes vencidos, próximos a vencer, estancados y saludables sin importar cuándo se abra.
                var sampleReferenceDate = new DateTime(2026, 12, 10);
                var dayOffset = (DateTime.Today - sampleReferenceDate).Days;
                if (dayOffset != 0)
                {
                    foreach (var lot in records)
                    {
                        lot.ExpirationDate = lot.ExpirationDate.AddDays(dayOffset);
                        lot.EntryDate = lot.EntryDate.AddDays(dayOffset);
                        if (lot.LastSaleDate.HasValue)
                        {
                            lot.LastSaleDate = lot.LastSaleDate.Value.AddDays(dayOffset);
                        }
                    }
                }

                return records;
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudo cargar el archivo de ejemplo: {ex.Message}", ex);
            }
        }

        private async Task<List<InventoryLot>> ParseCsvStreamAsync(Stream stream)
        {
            using var reader = new StreamReader(stream, Encoding.UTF8);

            // Usar InvariantCulture para formato ISO (yyyy-MM-dd) que solicita el usuario
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                Delimiter = ",",
                MissingFieldFound = null // Ignorar campos faltantes
            };

            using var csv = new CsvReader(reader, config);
            csv.Context.RegisterClassMap<LotMap>();

            var records = new List<InventoryLot>();
            await foreach (var record in csv.GetRecordsAsync<InventoryLot>())
            {
                // Validación básica
                if (record.Stock <= 0) continue;
                // NOTA: No filtramos por fecha de vencimiento aquí para permitir detectar vencidos.

                // Calcular días sin vender si no hay fecha
                if (!record.LastSaleDate.HasValue && record.SalesLast30Days == 0)
                {
                    record.LastSaleDate = record.EntryDate.AddDays(-1); // Nunca se vendió
                }

                records.Add(record);
            }

            return records;
        }

        private class LotMap : ClassMap<InventoryLot>
        {
            public LotMap()
            {
                Map(m => m.LotID).Name("LotID", "LoteID", "Lote");
                Map(m => m.ProductID).Name("ProductID", "ProductoID", "IDProducto");
                Map(m => m.ProductName).Name("ProductName", "NombreProducto", "Producto");
                Map(m => m.Brand).Name("Brand", "Marca");
                Map(m => m.Category).Name("Category", "Categoría", "Categoria");
                Map(m => m.Stock).Name("Stock", "Cantidad", "Unidades");
                
                // Usamos InvariantCulture (establecido en config) que soporta yyyy-MM-dd por defecto.
                // Quitamos el Format explícito para evitar problemas con valores vacíos o nulos en el CSV.
                Map(m => m.ExpirationDate).Name("ExpirationDate", "FechaVencimiento", "Vencimiento");
                Map(m => m.EntryDate).Name("EntryDate", "FechaIngreso", "Ingreso");
                Map(m => m.LastSaleDate).Name("LastSaleDate", "UltimaVenta", "FechaUltimaVenta");

                Map(m => m.SalesLast30Days).Name("SalesLast30Days", "Ventas30Dias", "VentasUltimos30Dias");
                Map(m => m.PurchasePrice).Name("PurchasePrice", "PrecioCompra", "Costo");
                Map(m => m.SellingPrice).Name("SellingPrice", "SellingPrice", "PrecioVenta", "Venta");
            }
        }
    }

    public class InventoryLot
    {
        public string LotID { get; set; } = string.Empty;
        public string ProductID { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Stock { get; set; }
        public DateTime ExpirationDate { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime? LastSaleDate { get; set; }
        public int SalesLast30Days { get; set; }
        public float PurchasePrice { get; set; }
        public float SellingPrice { get; set; }

        [JsonIgnore]
        public float DaysInInventory => (DateTime.Today - EntryDate).Days;

        [JsonIgnore]
        public float DaysUntilExpiration => (ExpirationDate - DateTime.Today).Days;

        [JsonIgnore]
        public float FinancialRisk => Stock * PurchasePrice;
    }
}
