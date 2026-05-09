# 📑 15. Arquitectura del Frontend (UI/UX Technical Standard)

---

# 15.1 Filosofía de Diseño: “Industrial-First”

La UI de ORION no es un sitio web convencional; es una herramienta operacional de precisión para entornos industriales.

Las decisiones visuales y arquitectónicas deben priorizar:

* legibilidad
* velocidad operacional
* mantenibilidad
* aislamiento de responsabilidades
* reducción de fatiga visual
* estabilidad de rendering

---

## 🔹 Contrast over Aesthetics

El contraste visual es más importante que estilos decorativos.

### Reglas:

* Dark Mode por defecto
* Uso obligatorio de paletas Slate/Neutral
* Contraste mínimo WCAG AA (4.5:1)
* Colores semánticos centralizados mediante design tokens

---

## 🔹 Touch Ready

Toda interacción operacional debe ser compatible con:

* pantallas táctiles industriales
* uso con guantes
* baja precisión táctil

### Reglas:

* Área mínima interactiva: `44x44px`
* Separación mínima entre acciones críticas
* Estados hover nunca deben ser la única señal visual

---

## 🔹 Information Density

La densidad visual depende del contexto operacional.

| Contexto               | Densidad |
| ---------------------- | -------- |
| Dashboards gerenciales | Alta     |
| Terminales de operario | Baja     |
| Formularios críticos   | Media    |

---

# 15.2 Arquitectura Frontend Obligatoria (Feature-Based Vertical Slice)

Se prohíbe la organización basada en tipo técnico (`components/`, `services/`, `helpers/` globales).

Toda la aplicación debe organizarse por dominio funcional.

---

## ✅ Estructura Obligatoria

```text
src/app/
├── core/
│   ├── interceptors/
│   ├── guards/
│   ├── services/
│   ├── state/
│   ├── models/
│   └── config/
│
├── shared/
│   ├── ui/
│   ├── directives/
│   ├── pipes/
│   └── utils/
│
└── features/
    ├── orders/
    │   ├── pages/
    │   ├── components/
    │   ├── services/
    │   ├── state/
    │   ├── models/
    │   ├── dialogs/
    │   ├── grids/
    │   └── orders.routes.ts
    │
    └── dashboard/
```

---

# 15.3 Componentización Obligatoria (UI Composition Enforcement)

---

## 🔹 Filosofía

Las Features NO representan componentes visuales únicos.

Toda Feature debe actuar como:

* boundary de dominio
* composition root
* coordinador de estado
* orquestador de layout

---

## ❌ Prohibido

Templates monolíticos que contengan:

* grids
* dialogs
* toolbars
* forms
* widgets
* cards
* tabs
* summaries
* filtros
* dashboards completos

dentro de un único componente.

---

## ✅ Obligatorio

Toda pantalla debe fragmentarse en componentes especializados.

---

## ✅ Estructura Correcta

```text
features/orders/
├── pages/
│   └── orders-page/
│
├── components/
│   ├── order-toolbar/
│   ├── order-filters/
│   ├── order-summary/
│   ├── order-status-badge/
│   └── order-cards/
│
├── grids/
│   └── order-grid/
│
├── dialogs/
│   └── order-dialog/
```

---

# 15.4 Smart / Presentation Pattern

---

## 🔹 Smart Components (Containers)

Responsabilidades:

* consumir Signals
* coordinación de layout
* integración con rutas
* orquestación de eventos

### ❌ Prohibido:

* templates extensos
* lógica visual compleja
* grids inline
* dialogs inline

---

## 🔹 Presentation Components

Responsabilidad única:

* renderizar una sección visual específica

Ejemplos:

* toolbar
* filters
* cards
* summary
* dialog
* badge

---

## 🔹 Atomic Components

Componentes mínimos reutilizables:

```text
status-badge
metric-card (KPI)
machine-indicator
pareto-chart (Analítico)
signal-pill
```

---

# 15.5 Patrón de Layout: Bento Grid Industrial

Para dashboards de alta densidad (gerenciales y operativos), se adopta el patrón **Bento Grid** para organizar la información de forma jerárquica y visualmente balanceada.

### Reglas del Bento Grid:
* **Jerarquía:** Los KPIs primarios (OEE, Disponibilidad) deben ocupar el nivel superior o áreas destacadas.
* **Agrupación:** La información analítica (Paros, Defectos) se agrupa en tarjetas de mayor tamaño en niveles inferiores.
* **Aislamiento:** Cada celda del Bento Grid DEBE ser un componente independiente (p.ej. `app-kpi-card`, `app-pareto-card`).
* **Estética:** Uso obligatorio de *Glassmorphism* (backdrop-blur) y acentos neón para indicadores críticos.

---

# 15.6 Gestión de Horarios y Turnos (Temporal Aggregation)

La gestión de horarios es una responsabilidad del dominio de **Plantas** y debe ser consumida de forma dinámica por los dashboards operacionales.

### Definición Técnica:
* **Persistencia:** Los horarios deben ser dinámicos y provenir de la base de datos (Entidad `Shift`).
* **Inyección de Dependencia:** El `OeeService` o servicios de dashboard deben exponer la colección de turnos disponibles mediante `Signals`.
* **Sincronización:** Al cambiar el turno en la UI, el sistema debe emitir un nuevo contexto de filtrado que actualice atómicamente todos los KPIs de la vista.
* **UX Standard:** El selector de turnos debe incluir el rango horario visible: `Nombre (HH:mm - HH:mm)`.

---

# 15.7 Separación Obligatoria de Archivos

---

## ❌ Prohibido

Uso de:

* inline templates
* inline styles
* componentes autocontenidos gigantes
* HTML dentro del `.ts`
* CSS dentro del `.ts`

---

## ✅ Estructura Obligatoria

```text
component-name/
├── component-name.component.ts
├── component-name.component.html
├── component-name.component.scss
└── component-name.component.spec.ts
```

---

## 🚫 Inline Template Ban

### Prohibido:

```typescript
@Component({
  template: `...`
})
```

---

## 🚫 Inline Styles Ban

### Prohibido:

```typescript
styles: [`...`]
```

---

# 15.8 Reglas de Oro de Signals (Anti-State Pollution)

---

## 🔹 State in Services Only

Los componentes tienen prohibido manejar estado complejo.

El estado global o feature-level debe vivir exclusivamente en:

* services
* stores
* signal facades

---

## 🔹 Private Write / Public Read

```typescript
private readonly _orders = signal<Order[]>([]);

readonly orders = this._orders.asReadonly();
```

---

## 🔹 Effect Usage Restriction

`effect()` solo puede usarse para:

* sincronización externa
* localStorage
* telemetry
* analytics
* integrations

---

## ❌ Prohibido

Usar `effect()` para:

* mutar otros signals
* encadenar estados
* lógica de negocio

---

# 15.9 Comunicación y Networking

---

# 🔹 Security Interceptor (Obligatorio)

Todo request HTTP debe inyectar automáticamente:

```http
Authorization: Bearer <token>
X-Tenant-Id: <tenant>
```

---

# 🔹 Smart Polling Pattern

Todo polling debe:

* detenerse en tabs inactivas
* evitar memory leaks
* cancelar requests obsoletos

---

## ✅ Patrón Obligatorio

```typescript
timer(0, 5000).pipe(
  filter(() => document.visibilityState === 'visible'),
  switchMap(() => this.http.get(...)),
  takeUntilDestroyed()
);
```

---

# 15.10 Manejo de Errores Industrial (RFC 7807)

---

## 🔹 Estándar Obligatorio

El frontend debe consumir errores bajo RFC 7807.

---

## 🔹 Global Error Interceptor

Debe capturar:

* 4xx
* 5xx
* network failures

y extraer:

* `detail`
* `errors`
* `status`
* `traceId`

---

## 🔹 Feedback Visual

Todo error debe mostrarse mediante:

* Kendo Notification Service
* snackbars centralizados
* mensajes consistentes

---

## ❌ Prohibido

* `alert()`
* `confirm()`
* `console.log()` como UX

---

# 15.11 Hard Constraints (Anti-Alucinación)

---

## 🚫 No `any`

El uso de `any` implica rechazo automático en CI/CD.

---

## 🚫 OnPush Everywhere

Todos los componentes deben usar:

```typescript
changeDetection: ChangeDetectionStrategy.OnPush
```

---

## 🚫 CSS Hardcoded Colors

### Prohibido:

```scss
color: #ff0000;
```

### Obligatorio:

```scss
color: var(--orion-danger);
```

---

## 🚫 Manual Subscriptions

### Prohibido:

```typescript
observable.subscribe(...)
```

en componentes.

---

## ✅ Obligatorio

Uso de:

* `AsyncPipe`
* `toSignal()`

---

# 15.12 Restricciones de Complejidad

---

## 📏 Límites Máximos

| Elemento | Máximo     |
| -------- | ---------- |
| `.ts`    | 200 líneas |
| `.html`  | 150 líneas |
| `.scss`  | 200 líneas |

---

## 🚫 Extract Component Rule

Si un componente contiene:

* múltiples secciones
* múltiples cards
* múltiples grids
* múltiples dialogs
* tabs
* accordions
* widgets

👉 extracción obligatoria.

---

# 15.13 Performance Enforcement

---

## 🔹 Render Boundaries

Toda sección pesada debe encapsularse en componentes independientes para minimizar rendering innecesario.

---

## 🔹 Virtualization

Grids industriales grandes deben usar:

* virtual scrolling
* pagination server-side
* lazy rendering

---

## 🔹 Lazy Loading

Toda Feature debe ser lazy-loaded.

---

# 15.14 Testing y Calidad

---

## 🔹 Visual Consistency

Todas las pantallas deben validarse en:

```text
1366x768
```

(entorno industrial estándar)

---

## 🔹 Accessibility

Cumplimiento obligatorio:

* WCAG AA
* navegación teclado
* focus states visibles
* contraste mínimo 4.5:1

---

## 🔹 Component Isolation Testing

Todo componente presentation debe poder probarse de forma aislada.

---

# 15.15 Principios Arquitectónicos Finales

---

## 🔹 Regla Fundamental

> “Todo componente debe ser cognitivamente pequeño y visualmente aislable.”

---

## 🔹 Composition Root Rule

> “Los componentes raíz de Features actúan exclusivamente como composition containers.”

---

## 🔹 Single Visual Responsibility

> “Cada componente debe tener exactamente una responsabilidad visual claramente identificable.”

---

## 🔹 Enterprise Maintainability First

La prioridad arquitectónica del frontend es:

1. mantenibilidad
2. claridad
3. aislamiento
4. predictibilidad
5. performance
6. estética

La estética nunca puede comprometer:

* legibilidad
* estabilidad operacional
* capacidad de evolución del sistema.

---

## 15.7 Seguridad Declarativa y Contextual (RBAC/CBAC)

Para garantizar la segregación de datos multiplanta y la limpieza de la UI, se establece el siguiente estándar de seguridad.

### 🔹 Directiva `*appHasRole`
Toda acción administrativa o selector de contexto (cambio de planta/máquina) DEBE ser protegido mediante la directiva estructural `appHasRole`.

```html
<!-- Ejemplo de uso -->
<app-admin-panel *appHasRole="['SystemAdmin', 'PlantAdmin']"></app-admin-panel>
```

### 🔹 Inyección de Contexto en Servicios
Los servicios de Feature (OEE, Orders, etc.) NO deben recibir IDs de planta o máquina como parámetros estáticos. Deben inyectar el `AuthService` y usar el `userContext` para anexar los filtros a las peticiones HTTP de forma reactiva.

### 🔹 Regla de Oro
La UI debe adaptarse al rol más restrictivo por defecto. Si un usuario es **Operator**, el sistema debe bloquear la navegación y visibilidad a su máquina asignada automáticamente.
