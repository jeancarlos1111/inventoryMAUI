using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers.LightGbm;
using System.IO;
#if IOS
using Foundation;
#endif

namespace InventoryMAUI.Services
{
    public class MlEngine
    {
        private ITransformer? _model;
        private readonly MLContext _mlContext = new MLContext(seed: 1);
        private readonly string _modelPath = Path.Combine(FileSystem.AppDataDirectory, "inventory_model.zip");
        private const string HashKey = "InventoryDataHash";
        private const string TrainingDateKey = "LastTrainingDate";

        public enum TrainingResult
        {
            Trained,
            SkippedNoChanges,
            Failed
        }

        // Reemplaza la tupla anónima por una clase de referencia para los datos de entrenamiento
        private class TrainingData
        {
            public float Urgency { get; set; }
            public float DaysInInventory { get; set; }
            public float DaysUntilExpiration { get; set; }
            public float DaysSinceLastSale { get; set; }
            public float RotationSpeed { get; set; }
            public float FinancialRisk { get; set; }
            public string BrandCategory { get; set; } = string.Empty;
        }

        public TrainingResult TrainModel(List<InventoryLot> lots)
        {
            try
            {
                // 1. Calcular Hash de los datos actuales
                string currentHash = ComputeDataHash(lots);
                string storedHash = Preferences.Get(HashKey, string.Empty);
                DateTime lastTraining = Preferences.Get(TrainingDateKey, DateTime.MinValue);

                // 2. Verificar si debemos saltar el entrenamiento
                // Si los datos son idénticos Y ya entrenamos hoy (los features de tiempo no han cambiado significativamente)
                bool isSameData = currentHash == storedHash;
                bool isSameDay = lastTraining.Date == DateTime.Today;

                if (isSameData && isSameDay && File.Exists(_modelPath))
                {
                    Console.WriteLine("[MlEngine] Datos idénticos y fecha actual. Usando caché.");
                    return TrainingResult.SkippedNoChanges;
                }
                // Preparar datos de entrenamiento usando la clase TrainingData
                var trainingData = lots.Select(lot => new TrainingData
                {
                    Urgency = CalculateUrgency(lot),
                    DaysInInventory = lot.DaysInInventory,
                    DaysUntilExpiration = lot.DaysUntilExpiration,
                    DaysSinceLastSale = CalculateDaysSinceLastSale(lot),
                    RotationSpeed = CalculateRotationSpeed(lot),
                    FinancialRisk = lot.FinancialRisk,
                    BrandCategory = $"{lot.Brand}#{lot.Category}"
                }).ToList();

                // Validación de datos
                // Validación de datos - Mínimo 5 datos para entrenar algo coherente con LightGBM
                if (trainingData.Count < 5)
                    throw new Exception($"Insuficientes datos para entrenar (Se requieren min 5, encontrados {trainingData.Count})");

                var dataView = _mlContext.Data.LoadFromEnumerable(trainingData);

                // Pipeline de entrenamiento
                // NOTA: Eliminamos CopyColumns("Label", ...) porque InputFeatures no tiene la columna Urgency
                // y causaba error al crear el PredictionEngine. Definimos LabelColumnName en el entrenador.
                var pipeline = _mlContext.Transforms.Categorical.OneHotEncoding("BrandCategoryEncoded", nameof(TrainingData.BrandCategory))
                    .Append(_mlContext.Transforms.Concatenate("Features",
                        nameof(TrainingData.DaysInInventory),
                        nameof(TrainingData.DaysUntilExpiration),
                        nameof(TrainingData.DaysSinceLastSale),
                        nameof(TrainingData.RotationSpeed),
                        nameof(TrainingData.FinancialRisk),
                        "BrandCategoryEncoded"))
                    .Append(_mlContext.Regression.Trainers.LightGbm(new LightGbmRegressionTrainer.Options
                    {
                        LabelColumnName = nameof(TrainingData.Urgency),
                        MinimumExampleCountPerLeaf = 3,
                        LearningRate = 0.05f,
                        NumberOfLeaves = 20
                    }));

                _model = pipeline.Fit(dataView);

                // Guardar modelo
                _mlContext.Model.Save(_model, dataView.Schema, _modelPath);

                // 3. Actualizar Caché solo si fue exitoso
                Preferences.Set(HashKey, currentHash);
                Preferences.Set(TrainingDateKey, DateTime.Today);

                return TrainingResult.Trained;
            }

            catch (Exception ex)
            {
#if IOS
                // Fallback para iOS (ML.NET no funciona con AOT) - Log y continuar
                Console.WriteLine($"[MlEngine] ML.NET no soportado en iOS o error: {ex.Message}");
#else
                // En lugar de lanzar excepción y detener todo, logueamos el error
                // y permitimos que RecommendationService llame a GetRecommendations,
                // el cual usará el fallback de reglas de negocio al no encontrar/cargar le modelo.
                Console.WriteLine($"[MlEngine] Error entrenando modelo (posiblemente pocos datos): {ex.Message}");
                // No hacemos throw; simplemente no se guarda un nuevo modelo y se usará fallback.
#endif
                return TrainingResult.Failed;
            }
        }

        private string ComputeDataHash(List<InventoryLot> lots)
        {
            if (lots == null || !lots.Any()) return string.Empty;

            // Ordenamos para asegurar consistencia (aunque vengan en distinto orden, si es el mismo set, debe dar igual hash)
            // Usamos una combinación de LotID y Stock, que son los valores que disparan cambios operativos
            var sb = new System.Text.StringBuilder();
            foreach (var lot in lots.OrderBy(l => l.LotID))
            {
                sb.Append($"{lot.LotID}:{lot.Stock}|");
            }
            
            // Retornar un hash simple de la cadena acumulada
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(sb.ToString());
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                return Convert.ToHexString(hashBytes);
            }
        }

        private float CalculateUrgency(InventoryLot lot)
        {
            var today = DateTime.Today;
            var daysInInventory = lot.DaysInInventory;
            var daysUntilExpiration = lot.DaysUntilExpiration;
            var daysSinceLastSale = CalculateDaysSinceLastSale(lot);
            var rotationSpeed = CalculateRotationSpeed(lot);

            // Normalizar valores (escala 0-1)
            float expirationRisk = daysUntilExpiration <= 0 ? 1f :
                                  Math.Max(0, 1 - (daysUntilExpiration / 30f)); // 30 días = umbral crítico

            float stagnantRisk = Math.Min(1, daysSinceLastSale / 60f); // >60 días sin vender = máximo riesgo

            float rotationRisk = rotationSpeed > 0
                ? (float)(1 - Math.Min(1, rotationSpeed)) // Inverso de la rotación
                : 1f; // Si no hay rotación, riesgo máximo

            float financialImpact = lot.FinancialRisk > 0
                ? Math.Min(1, lot.FinancialRisk / 1000f) // Normalizar por $1000
                : 0;

            // Pesos ajustables por el negocio
            return (expirationRisk * 0.4f)    // 40%: productos próximos a vencer
                   + (stagnantRisk * 0.3f)     // 30%: lotes estancados
                   + (rotationRisk * 0.2f)     // 20%: baja rotación
                   + (financialImpact * 0.1f); // 10%: alto valor económico
        }

        private float CalculateDaysSinceLastSale(InventoryLot lot)
        {
            return lot.LastSaleDate.HasValue
                ? (float)(DateTime.Today - lot.LastSaleDate.Value).Days
                : lot.DaysInInventory;
        }

        private float CalculateRotationSpeed(InventoryLot lot)
        {
            if (lot.Stock <= 0) return 0;
            return (float)lot.SalesLast30Days / lot.Stock;
        }

        public List<ProductRecommendation> GetRecommendations(List<InventoryLot> lots)
        {
            var recommendations = new List<ProductRecommendation>();

            // Intentar usar modelo ML.NET
            try
            {
                if (!File.Exists(_modelPath))
                    throw new FileNotFoundException("Modelo no encontrado");

                using var stream = new FileStream(_modelPath, FileMode.Open);
                _model = _mlContext.Model.Load(stream, out var schema);

                var engine = _mlContext.Model.CreatePredictionEngine<InputFeatures, OutputPrediction>(_model);

                foreach (var lot in lots)
                {
                    // Solo filtrar si no hay stock. Permitimos productos vencidos para alertar al usuario.
                    if (lot.Stock <= 0) continue;

                    var input = new InputFeatures
                    {
                        DaysInInventory = lot.DaysInInventory,
                        DaysUntilExpiration = lot.DaysUntilExpiration,
                        DaysSinceLastSale = CalculateDaysSinceLastSale(lot),
                        RotationSpeed = CalculateRotationSpeed(lot),
                        FinancialRisk = lot.FinancialRisk,
                        BrandCategory = $"{lot.Brand}#{lot.Category}"
                    };

                    var prediction = engine.Predict(input);
                    recommendations.Add(CreateRecommendation(lot, prediction.Urgency));
                }
            }
            catch (Exception)
            {
                // Fallback a reglas de negocio si falla ML
                foreach (var lot in lots)
                {
                    if (lot.Stock <= 0) continue;
                    recommendations.Add(CreateRecommendation(lot, CalculateUrgency(lot)));
                }
            }

            return recommendations
                .OrderByDescending(r => r.UrgencyScore)
                .Take(20) // Mostrar top 20
                .ToList();
        }

        private ProductRecommendation CreateRecommendation(InventoryLot lot, float urgency)
        {
            var action = GetSuggestedAction(lot, urgency);
            var financialRiskVal = lot.FinancialRisk > 0
                ? lot.FinancialRisk
                : (lot.Stock * lot.PurchasePrice);

            // Recalcular factores para explicación (esto ayuda a verificar incluso si viene de ML)
            var daysUntilExpiration = lot.DaysUntilExpiration;
            var daysSinceLastSale = CalculateDaysSinceLastSale(lot);
            var rotationSpeed = CalculateRotationSpeed(lot);

            float expirationRisk = daysUntilExpiration <= 0 ? 1f : Math.Max(0, 1 - (daysUntilExpiration / 30f));
            float stagnantRisk = Math.Min(1, daysSinceLastSale / 60f);
            float rotationRisk = rotationSpeed > 0 ? (float)(1 - Math.Min(1, rotationSpeed)) : 1f;
            float financialImpact = financialRiskVal > 0 ? Math.Min(1, financialRiskVal / 1000f) : 0;

            var explanation = $"Vencimiento: {(expirationRisk*100):0}% | Estancamiento: {(stagnantRisk*100):0}% | Rotación: {(rotationRisk*100):0}% | Fin: {(financialImpact*100):0}%";

            return new ProductRecommendation
            {
                LotID = lot.LotID,
                ProductName = lot.ProductName,
                Brand = lot.Brand,
                Category = lot.Category,
                Stock = lot.Stock,
                DaysUntilExpiration = (int)lot.DaysUntilExpiration,
                DaysInInventory = (int)lot.DaysInInventory,
                FinancialRisk = financialRiskVal,
                UrgencyScore = Math.Min(1, Math.Max(0, urgency)), // Normalizar 0-1
                SuggestedAction = action,
                Explanation = explanation
            };
        }

        private string GetSuggestedAction(InventoryLot lot, float urgency)
        {
            if (lot.DaysUntilExpiration <= 0)
                return "¡VENCIDO! Retirar inmediatamente";

            if (lot.DaysUntilExpiration <= 3)
                return "¡VENCIMIENTO INMINENTE! Ofrecer 2x1 HOY";

            if (urgency >= 0.85f && lot.FinancialRisk > 50)
                return $"Aplicar {GetDiscount(lot)}% descuento + promoción caja";

            if (lot.DaysInInventory > 45 && CalculateRotationSpeed(lot) < 0.2f)
                return "Mover a área visible + degustación";

            if (lot.Brand.Contains("Premium", StringComparison.OrdinalIgnoreCase) && urgency > 0.7f)
                return "Ofrecer en combo con producto complementario";

            if (lot.DaysUntilExpiration <= 14)
                return $"Aplicar {GetDiscount(lot)}% descuento";

            return "Monitorear";
        }

        private string GetDiscount(InventoryLot lot)
        {
            return lot.DaysUntilExpiration switch
            {
                <= 7 => "30",
                <= 14 => "20",
                <= 21 => "15",
                _ => "10"
            };
        }

        private class InputFeatures
        {
            public float DaysInInventory { get; set; }
            public float DaysUntilExpiration { get; set; }
            public float DaysSinceLastSale { get; set; }
            public float RotationSpeed { get; set; }
            public float FinancialRisk { get; set; }
            public string BrandCategory { get; set; } = string.Empty;
        }

        private class OutputPrediction
        {
            [ColumnName("Score")]
            public float Urgency { get; set; }
        }
    }

    public class ProductRecommendation
    {
        public string LotID { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int Stock { get; set; }
        public int DaysUntilExpiration { get; set; }
        public int DaysInInventory { get; set; }
        public float FinancialRisk { get; set; }
        public float UrgencyScore { get; set; }
        public string SuggestedAction { get; set; } = string.Empty;
        public string Explanation { get; set; } = string.Empty;
    }
}
