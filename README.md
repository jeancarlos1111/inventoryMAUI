# 📦 InventoryMAUI

![Status](https://img.shields.io/badge/Status-Active-brightgreen) ![Platform](https://img.shields.io/badge/Platform-MAUI%20%7C%20Windows%20%7C%20Android%20%7C%20iOS-blue) ![Technology](https://img.shields.io/badge/Tech-Blazor%20Hybrid%20%7C%20ML.NET-purple)

**InventoryMAUI** es un sistema inteligente de gestión de inventarios diseñado para revolucionar la forma en que los negocios minoristas manejan su stock. Utilizando el poder de **.NET MAUI** y **Machine Learning**, esta aplicación no solo registra productos, sino que analiza su comportamiento para sugerir acciones que maximizan la rentabilidad.

## 🚀 Características Principales

- **Gestión Multiplataforma**: Una sola base de código funcionando nativamente en Windows, Android, iOS y macOS.
- **Predicción Inteligente**: Motor de IA local que evalúa la urgencia de venta de cada lote.
- **Reportes Profesionales**: Generación de PDFs al instante para compartir recomendaciones.
- **Funcionamiento Offline**: Capacidad total para operar sin conexión a internet, procesando datos sensibles directamente en el dispositivo (Edge Computing).
- **Interfaz Moderna**: UI responsive basada en Blazor Hybrid y Bootstrap.

---

## 🏗 Arquitectura de la Aplicación

El sistema utiliza una arquitectura híbrida donde la lógica de negocio y la interfaz residen en componentes Blazor, mientras que los servicios nativos y de ML se ejecutan en el backend de .NET.

```mermaid
graph TD
    User[Usuario] -->|Interactúa| UI[Blazor WebView UI]
    UI -->|Llama| Services[Capa de Servicios]
    
    subgraph Core Logic
    Services -->|Invoca| MLEngine[ML.NET Engine]
    Services -->|Gestiona| InventoryService[Servicio de Inventario]
    end
    
    subgraph Machine Learning
    MLEngine -->|Entrena/Predice| Model[Modelo LightGBM]
    Model -.->|Entrada| Features["Datos: Días, Rotación, Riesgo"]
    Model -.->|Salida| Prediction[Score de Urgencia]
    end

    subgraph External Libs
    UI -->|Genera PDF| JSPDF["jsPDF (JavaScript)"]
    Services -->|IO Archivos| LocalDB[FileSystem / CSV]
    end
```

---

## 🧠 Motor de Inteligencia Artificial (ML)

El corazón de InventoryMAUI es su motor de análisis predictivo basado en **ML.NET** y el algoritmo **LightGBM** (Gradient Boosting Machine).

### ¿Cómo funciona?
El modelo analiza múltiples variables de cada lote de inventario para calcular un **"Score de Urgencia"** (0 a 1).

**Variables de Entrada (Features):**
1.  **DaysInInventory**: Días que el producto ha estado almacenado.
2.  **DaysUntilExpiration**: Días restantes para la fecha de caducidad.
3.  **DaysSinceLastSale**: Tiempo transcurrido desde la última venta.
4.  **RotationSpeed**: Velocidad de venta promedio en los últimos 30 días.
5.  **FinancialRisk**: Valor monetario inmovilizado ($).
6.  **BrandCategory**: Combinación categórica de Marca y Categoría.

**Salida (Prediction):**
-   **Urgency Score**: Un valor numérico que determina qué acción tomar.
    -   `> 0.85`: Acción Crítica (Ej. Oferta agresiva 2x1).
    -   `0.5 - 0.85`: Acción Moderada (Ej. Descuento 15%).
    -   `< 0.5`: Monitoreo regular.

---

## 💻 Tecnologías Utilizadas

-   **Framework Principal**: [.NET 10 MAUI](https://dotnet.microsoft.com/en-us/apps/maui) con Blazor Hybrid.
-   **Machine Learning**: [ML.NET](https://dotnet.microsoft.com/en-us/apps/machinelearning) (Regresión con LightGBM).
-   **Interfaz Web**: HTML5, CSS3, Bootstrap 5.
-   **Generación de Documentos**: [jsPDF](https://github.com/parallax/jsPDF) (vía Interop JS) y PDFsharp.
-   **Manejo de Datos**: CsvHelper para importación/exportación.

---

## 📖 Instrucciones de Uso

### 1. Carga de Datos
Navega a la sección "Importar" y carga tu archivo CSV de inventario.
*Formato requerido:* `LotID, ProductName, Brand, Category, Stock, ExpirationDate, EntryDate, PurchasePrice, SalePrice, ...`

### 2. Entrenamiento (Opcional)
Al cargar nuevos datos históricos, la aplicación re-entrenará automáticamente el modelo local para adaptarse a las nuevas tendencias de venta de tus productos.

### 3. Visualizar Recomendaciones
Ve a la pantalla de "Dashboard" o "Recomendaciones". El sistema ordenará los productos por "Urgencia", mostrando primero aquellos que requieren atención inmediata para evitar pérdidas.

### 4. Exportar Reporte
Haz clic en el botón "Exportar PDF" para obtener un documento formateado listo para imprimir o enviar por correo electrónico.

---

## ⚙️ Requisitos del Sistema

### Para Ejecutar (Usuario Final)
-   **Windows**: Windows 10 versión 1809 o superior.
-   **Android**: Android 7.0 (API 24) o superior.
-   **iOS**: iOS 14 o superior.
-   **Mac**: macOS 11 o superior (con Mac Catalyst).

### Para Desarrollo
-   Visual Studio 2022 (v17.8+).
-   Workload de ".NET Multi-platform App UI development".
-   .NET 10.0 SDK o superior.

## 📦 Generar Ejecutable Windows (Portable)

Para crear un archivo único `.exe` que no requiera instalación:

### Opción Rápida (Recomendada)
Simplemente ejecuta el archivo incluido en la raíz del proyecto:
```cmd
build-single-file.bat
```
El ejecutable aparecerá en: `bin\Release\net10.0-windows10.0.19041.0\win10-x64\publish\`

### Opción Manual (CLI)
Si prefieres hacerlo manualmente, ejecuta estos dos comandos en orden:

1. **Restaurar:**
```powershell
dotnet restore -r win10-x64 -p:TargetFramework=net10.0-windows10.0.19041.0 -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true
```

2. **Publicar:**
```powershell
dotnet publish -f net10.0-windows10.0.19041.0 -r win10-x64 -c Release -p:WindowsPackageType=None -p:WindowsAppSDKSelfContained=true --no-restore --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```
