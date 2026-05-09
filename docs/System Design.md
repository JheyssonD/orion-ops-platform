# 📑 ORION MES — System Design Specification (2026)

## 🎨 System Design: Industrial Cyber-Grid

### 1. Paleta de Colores Evolucionada (Premium Palette)
Inyectada mediante variables dinámicas para asegurar un contraste WCAG AA+.

| Elemento | Dark Mode (Deep Nebula) | Light Mode (Industrial Ice) | Atributo Técnico |
| :--- | :--- | :--- | :--- |
| **Fondo Base** | `#020617` (Slate 950) | `#F8FAFC` (Slate 50) | `--bg-primary` |
| **Superficie Card** | `rgba(15, 23, 42, 0.85)` | `#FFFFFF` (Solid White) | `--bg-card` |
| **Bordes** | `rgba(56, 189, 248, 0.1)` | `rgba(15, 23, 42, 0.08)` | `--orion-border` |
| **Accento Primario** | `#22d3ee` (Cyan 400 - Neon) | `#0891B2` (Cyan 600 - Pro) | `--orion-cyan` |
| **Accento Alerta** | `#fbbf24` (Amber 400 - Gold) | `#d97706` (Amber 600 - Rust) | `--orion-amber` |
| **Texto Primario** | `#F8FAFC` (Slate 50) | `#0F172A` (Slate 900) | `--text-primary` |

### 2. Principios de Diseño Industrial Aplicados
*   **Grid Overlay:** El fondo base incorpora un patrón de rejilla técnica (`1px` cada `40px`) con opacidad sutil (`0.03`) para enfatizar el concepto "Cyber-Grid".
*   **Depth Strategy:** Uso de sombras "Soft-Heavy". En modo claro, la tarjeta bento proyecta una sombra de `25px` de difusión para crear una elevación física tangible.
*   **Vivid States:** Los estados operativos no son solo colores planos; usan gradientes lineales con `drop-shadow` de color para visibilidad periférica.

---

## 3. Componentes Core

### 3.1 Bento Card (The Container)
*   **Radius:** `2rem` (32px).
*   **Border:** `1px` sólido con opacidad dinámica.
*   **Hover Interaction:** `scale(1.01)` + `translateY(-2px)`. Solo para elementos interactivos.

### 3.2 Indicadores de Estado
*   **Running:** `Cyan Neon` gradiente.
*   **Down:** `Rose 500` gradiente.
*   **Idle:** `Amber Gold` gradiente.

---

## 4. Patrones de Implementación (Best Practices)

### 4.1 Anti-Palidez (Industrial Ice)
1.  **Fondo Contrastado:** El fondo de la app (`Slate 50`) es un gris frío muy leve que hace resaltar el blanco puro de las tarjetas.
2.  **Saturación de Accento:** Los colores de acento se oscurecen en modo claro para garantizar legibilidad en etiquetas y botones.

---
**Gobernanza:** DME §15.
**Proyecto:** ORION MES Intelligence (2026)