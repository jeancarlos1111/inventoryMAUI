# 📦 InventoryMAUI - Sistema Inteligente de Gestión de Inventario

## 📖 Descripción General
**InventoryMAUI** es una aplicación multiplataforma de última generación diseñada para optimizar la gestión de inventarios en entornos minoristas y comerciales. Desarrollada con **.NET MAUI** y **Blazor Hybrid**, combia la potencia de las aplicaciones nativas con la flexibilidad de las tecnologías web.

Lo que hace única a esta aplicación es su **Motor de Inteligencia Artificial (ML.NET)** integrado, el cual analiza el comportamiento de los productos para prevenir pérdidas y maximizar ganancias, sugiriendo acciones concretas en lugar de solo mostrar datos estáticos.

---

## 🚀 Características Principales

### 1. 🧠 Motor de Recomendaciones con IA
La aplicación no solo rastrea el stock, sino que lo "entiende". Utiliza un modelo de Machine Learning (LightGBM) para predecir la "Urgencia" de cada lote de productos basándose en:
- **Riesgo de Vencimiento:** Detección temprana de productos próximos a caducar.
- **Velocidad de Rotación:** Análisis de qué tan rápido se vende un producto.
- **Estancamiento:** Identificación de productos "dormidos" en el inventario.
- **Riesgo Financiero:** Evaluación del capital inmovilizado.

### 2. 💡 Sugerencias de Acción Automatizadas
Olvídate de adivinar qué hacer con el stock sobrante. El sistema sugiere automáticamente acciones estratégicas como:
- *"¡VENCIMIENTO INMINENTE! Ofrecer 2x1 HOY"*
- *"Aplicar 20% descuento"*
- *"Mover a área visible + degustación"*
- *"Ofrecer en combo con producto complementario"*

### 3. 📊 Reportes y Exportación PDF
Genera reportes detallados y profesionales directamente desde la aplicación. Gracias a la integración con **jsPDF**, puedes exportar las recomendaciones y tablas de inventario para compartir con el equipo o imprimir.

### 4. 📂 Carga de Datos Flexible
Interfaz intuitiva para la carga masiva de inventarios mediante archivos CSV, facilitando la integración con sistemas ERP existentes o bases de datos manuales.

---

## 🌟 Beneficios para el Negocio

| Beneficio | Descripción |
| :--- | :--- |
| **📉 Reducción de Mermas** | Alerta proactivamente sobre productos próximos a vencer para venderlos antes de que sea tarde. |
| **💰 Mejora del Flujo de Caja** | Identifica stock inmovilizado y sugiere estrategias para convertirlo en efectivo rápidamente. |
| **⚡ Toma de Decisiones Rápida** | Transforma filas de datos complejos en acciones claras y ejecutables en segundos. |
| **📱 Acceso Multiplataforma** | Funciona fluidamente en Windows, Android, iOS y Mac, permitiendo gestionar el inventario desde la oficina o el almacén. |
| **🔒 Privacidad y Seguridad** | El modelo de IA se ejecuta **localmente** en el dispositivo (Edge Computing), por lo que tus datos comerciales sensibles nunca salen de tu control. |

---

## 🛠 Tecnologías Utilizadas
- **Microsoft .NET MAUI & Blazor Hybrid**
- **ML.NET** (Machine Learning local)
- **MudBlazor / Bootstrap** (Interfaz de Usuario)
- **PDFsharp & jsPDF** (Generación de documentos)
