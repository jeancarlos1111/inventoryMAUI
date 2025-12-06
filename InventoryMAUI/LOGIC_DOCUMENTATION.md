# Documentación de Lógica de Recomendación y Verificación

Este documento explica cómo el sistema calcula la "Urgencia" de cada lote de inventario y cómo verificar estos resultados en la interfaz de usuario.

## 1. Factores de Cálculo (Urgency Score)

El sistema evalúa cada lote basándose en 4 factores principales. Cada factor se normaliza de 0 a 1 (0% a 100%) y luego se pondera.

### A. Riesgo de Vencimiento (Peso: 40%)
*   **Qué mide:** Qué tan cerca está el producto de su fecha de caducidad.
*   **Lógica:**
    *   Si faltan más de 30 días: Riesgo bajo (0%).
    *   Si faltan entre 1 y 30 días: El riesgo aumenta linealmente.
    *   **Si está vencido (<= 0 días): Riesgo máximo (100%).**
*   **Fórmula:** `Max(0, 1 - (DiasParaVencer / 30))`

### B. Riesgo de Estancamiento (Peso: 30%)
*   **Qué mide:** Cuánto tiempo ha pasado desde la última venta de este lote específico.
*   **Lógica:**
    *   Si se vendió hoy: Riesgo 0%.
    *   Si lleva 60 días o más sin venderse: Riesgo máximo (100%).
*   **Fórmula:** `Min(1, DiasDesdeUltimaVenta / 60)`

### C. Velocidad de Rotación (Peso: 20%)
*   **Qué mide:** La relación entre las ventas de los últimos 30 días y el stock actual.
*   **Lógica:**
    *   Si la rotación es alta (1.0 o más): Riesgo bajo.
    *   Si la rotación es nula (0): Riesgo máximo (100%).
*   **Fórmula:** `1 - Min(1, Ventas30Dias / Stock)`

### D. Riesgo Financiero (Peso: 10%)
*   **Qué mide:** Cuánto dinero se perdería si este lote se vence.
*   **Lógica:**
    *   Valor numérico normalizado (se asume un techo de $1000 para el cálculo relativo, aunque esto es solo para el score).
*   **Fórmula:** `Min(1, ValorTotal / 1000)`

---

## 2. Ponderación Final

El puntaje final de Urgencia (0 a 100%) se calcula sumando los factores ponderados:

```csharp
Score = (Vencimiento * 0.40) + 
        (Estancamiento * 0.30) + 
        (Rotación * 0.20) + 
        (Financiero * 0.10)
```

**Ejemplo:**
Un producto que vence mañana (100% riesgo vencimiento) pero se vende muy bien (0% riesgo rotación):
`Score = (1.0 * 0.4) + ... = 0.4 (40%) de base asegurada.`

---

## 3. Cómo Verificar en la Interfaz

En la tabla de "Recomendaciones", cada fila muestra una barra de progreso de Urgencia. Justo debajo, verá un texto de desglose:

> **Vencimiento: 80% | Estancamiento: 10% | Rotación: 50% | Fin: 5%**

### Interpretación de la Barra de Progreso y Porcentajes

El **porcentaje grande dentro de la barra** representa la **Urgencia Total** (el resultado de la fórmula de Ponderación Final).

*   **¿Qué significa?** Es la prioridad global que tiene el sistema para tomar acción sobre este producto.
    *   **0% - 64% (Verde/Azul):** Estado normal o precaución baja. Acción sugerida: "Monitorear".
    *   **65% - 84% (Amarillo/Naranja):** Riesgo moderado. Se sugieren acciones preventivas (descuentos leves, exhibición adicional).
    *   **85% - 100% (Rojo):** Riesgo CRÍTICO. Se requiere acción inmediata (liquidación, retiro) para evitar pérdidas totales.

*   **¿Qué significan los colores?**
    *   <span style="color:red">**Rojo:**</span> Acción Inmediata (Ej. Vencimiento inminente).
    *   <span style="color:orange">**Amarillo:**</span> Advertencia (Ej. Baja rotación prolongada).
    *   <span style="color:green">**Verde/Azul:**</span> Situación bajo control.

### Guía de Lectura para Testing:
1.  **Mire su CSV:** Busque un lote específico.
2.  **Verifique el Vencimiento:**
    *   Si la fecha es hoy o ayer -> Debería ver **Vencimiento: 100%**.
    *   Si vence en 2026 -> Debería ver **Vencimiento: 0%**.
3.  **Verifique el Estancamiento:**
    *   Si la columna `LastSaleDate` está vacía o es muy antigua -> Debería ver **Estancamiento: Alto**.
4.  **Compare con la Acción Sugerida:**
    *   Si el score total es alto (>80%), la acción sugerida será agresiva (Descuentos, Promociones).
    *   Si el score es bajo, la acción será "Monitorear".
