# InventoryMAUI

![Version](https://img.shields.io/badge/Version-1.1.0-4f46e5) ![Status](https://img.shields.io/badge/Status-Active-059669) ![Platform](https://img.shields.io/badge/Platform-MAUI%20%7C%20Windows%20%7C%20Android%20%7C%20iOS-2563eb) ![Technology](https://img.shields.io/badge/Tech-Blazor%20Hybrid%20%7C%20ML.NET-475569)

**InventoryMAUI** es una aplicación multiplataforma de gestión de rotación de inventario desarrollada con **.NET 10 MAUI**, **Blazor Hybrid** y **ML.NET**. Analiza lotes de inventario de forma 100% local para detectar vencimientos próximos, stock estancado y capital inmovilizado, priorizando acciones comerciales concretas.

![Vista previa de InventoryMAUI](docs/preview.jpg)

---

## Características Principales

- **Dashboard operativo**: resumen inmediato de lotes cargados, acciones críticas, vencimientos en 7 días, capital en riesgo y desglose por categoría.
- **Motor de priorización local (ML.NET + LightGBM)**: calcula el puntaje de urgencia por lote sin enviar datos a la nube (ejecución offline).
- **Tabla interactiva de recomendaciones**: búsqueda instantánea (producto, marca, lote, categoría o acción), filtros por prioridad y categoría, KPIs clicables y ordenamiento múltiple.
- **Panel lateral de detalle por lote**: inspección rápida de fechas, stock, ventas de los últimos 30 días, precio de compra/venta, margen bruto y desglose del cálculo del modelo.
- **Modo claro y modo oscuro**: cambio desde la barra lateral con detección automática del tema del sistema y persistencia local.
- **Datos de ejemplo listos para probar**: carga de un clic con 20 lotes balanceados en 7 categorías y ajuste automático de fechas respecto al día actual.
- **Exportación a PDF**: generación instantánea de reportes con **jsPDF** para compartir o imprimir.

---

## Arquitectura de la Aplicación

La interfaz se construye con componentes **Blazor Hybrid** embebidos en un `BlazorWebView` nativo de **.NET MAUI**, conectados directamente a los servicios locales de importación CSV, estado en memoria y entrenamiento/predicción con **ML.NET**.

```mermaid
graph TD
    User[Usuario] -->|Interactúa| UI[Blazor WebView UI]
    UI -->|Estado y acciones| AppState[AppState]
    UI -->|Solicita análisis| RecService[RecommendationService]

    subgraph Core Logic
        RecService -->|Entrena / Predice| MLEngine[MlEngine - ML.NET]
        UI -->|Importa CSV / Ejemplo| CsvImporter[CsvImporter]
    end

    subgraph Machine Learning
        MLEngine -->|LightGBM Regression| Model[Modelo Local]
        Model -.->|Features| Features["Días en stock, Vencimiento, Rotación, Riesgo"]
        Model -.->|Salida| Prediction[Urgency Score 0..1]
    end

    subgraph External Libs
        UI -->|Genera PDF| JSPDF["jsPDF (JS Interop)"]
        CsvImporter -->|Lectura local| LocalFiles[FilePicker / sample_lots.csv]
    end
```

---

## Motor de Análisis (ML.NET)

El motor evalúa cada lote combinando seis variables para predecir su **Urgency Score** (`0` a `1`):

1. **DaysInInventory**: días que el lote lleva almacenado desde su ingreso.
2. **DaysUntilExpiration**: días restantes hasta la fecha de vencimiento (incluye lotes ya vencidos).
3. **DaysSinceLastSale**: días transcurridos desde la última venta registrada.
4. **RotationSpeed**: relación entre ventas de los últimos 30 días y stock actual.
5. **FinancialRisk**: capital inmovilizado (`Stock × PurchasePrice`).
6. **BrandCategory**: combinación categórica de marca y categoría.

### Niveles de prioridad

| Prioridad | Urgencia | Acción habitual |
| :--- | :--- | :--- |
| **Crítica** | `> 80%` | Retiro inmediato si está vencido, 2x1 hoy o descuento agresivo + promoción en caja. |
| **Urgente** | `61% – 80%` | Aplicar descuento (20%–30%) o promoción en los próximos días. |
| **Preventiva** | `41% – 60%` | Mover a área visible, degustación o combo con producto complementario. |
| **Normal** | `<= 40%` | Rotación saludable; mantener monitoreo habitual. |

---

## Tecnologías Utilizadas

- **Framework**: [.NET 10 MAUI](https://dotnet.microsoft.com/en-us/apps/maui) + Blazor Hybrid.
- **Machine Learning**: [ML.NET](https://dotnet.microsoft.com/en-us/apps/machinelearning) (`Microsoft.ML.LightGbm`).
- **Interfaz**: HTML5, CSS3 (tokens claro/oscuro), Bootstrap 5 y Bootstrap Icons locales.
- **Importación de datos**: [CsvHelper](https://joshclose.github.io/CsvHelper/).
- **Exportación PDF**: [jsPDF](https://github.com/parallax/jsPDF) + `jspdf-autotable` y PDFsharp.

---

## Instrucciones de Uso

### 1. Cargar inventario
Ve a **Cargar CSV** (o desde **Inicio**) y selecciona tu archivo `.csv` delimitado por comas con fechas en formato `yyyy-MM-dd`. También puedes pulsar **Probar con datos de ejemplo** para cargar el conjunto de prueba incluido (`wwwroot/sample_lots.csv`).

**Columnas soportadas** (acepta encabezados en inglés o español):
`LotID`, `ProductID`, `ProductName`, `Brand`, `Category`, `Stock`, `ExpirationDate`, `EntryDate`, `LastSaleDate` *(opcional)*, `SalesLast30Days`, `PurchasePrice`, `SellingPrice`.

### 2. Analizar y filtrar recomendaciones
En **Recomendaciones**, el modelo entrena localmente (con caché inteligente si los datos no cambiaron) y ordena los lotes por urgencia. Puedes:
- Filtrar haciendo clic en las tarjetas KPI o en las etiquetas de prioridad.
- Buscar por producto, marca, lote o acción sugerida.
- Hacer clic en cualquier fila para abrir el panel lateral con el detalle completo del lote.

### 3. Exportar reporte PDF
Pulsa **Exportar PDF** en la barra superior de **Recomendaciones** para generar un reporte con los lotes visibles y el resumen financiero.

---

## Requisitos del Sistema

### Ejecución
- **Windows**: Windows 10 versión 1809 (build 17763) o superior.
- **Android**: Android 7.0 (API 24) o superior.
- **iOS**: iOS 15 o superior.
- **macOS**: macOS 15 o superior (Mac Catalyst).

### Desarrollo
- Visual Studio 2022 / 2026 con el workload **.NET Multi-platform App UI development**.
- **.NET 10.0 SDK** o superior.

---

## Generar Instalador Único de Windows (.exe)

Para compilar la aplicación autocontenida y empaquetarla en un **único instalador `.exe`** (requiere [Inno Setup 6](https://jrsoftware.org/isinfo.php)):

### Opción rápida
Ejecuta el script en la raíz del repositorio:

```cmd
build-single-file.bat
```

Esto publicará la app autocontenida (sin necesidad de instalar .NET ni Windows App Runtime) y generará el instalador único en:
`dist\InventoryMAUI-Setup-1.1.0-win-x64.exe`

### Opción manual (CLI)

```powershell
dotnet restore InventoryMAUI\InventoryMAUI.csproj -r win-x64 -p:TargetFramework=net10.0-windows10.0.19041.0 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
dotnet publish InventoryMAUI\InventoryMAUI.csproj -f net10.0-windows10.0.19041.0 -r win-x64 -c Release -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true -p:PublishReadyToRun=false --no-restore --self-contained true
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer\InventoryMAUI.iss
```
