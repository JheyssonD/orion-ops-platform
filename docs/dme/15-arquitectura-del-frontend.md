# 📑 15. Arquitectura del Frontend (UI/UX Technical Standard)

## 1. Filosofía de Diseño: "Industrial-First"
La UI de ORION no es un sitio web; es una **herramienta de precisión**.
*   **Contrast over Aesthetics**: El contraste visual es más importante que los colores pasteles. Uso de paletas Slate y Dark Mode por defecto para reducir fatiga visual.
*   **Touch Ready**: Botones operativos (Start/Stop) con área mínima de 44x44px para uso con guantes o pantallas táctiles industriales.
*   **Information Density**: Alta densidad en dashboards de gestión, baja densidad en terminales de operario.

## 2. Estructura de Directorios Estricta (Feature-Based SCAM)
Para evitar archivos gigantes y dependencias circulares, se prohíbe la estructura por "tipo de archivo" (services/, components/). Se obliga la estructura por **Features**:
```text
src/app/
├── core/              # Singleton Services (Auth, Interceptors, Global Signals)
│   ├── interceptors/  # Auth & Tenant Enforcement
│   ├── models/        # DTOs espejeados del Backend (SDS)
│   └── services/      # App-wide services (Theme, Clock)
├── shared/            # UI Components puros (Buttons, Inputs, Kendo Wrappers)
└── features/          # Vertical Slices del Frontend
    ├── orders/        # Dominio de Órdenes
    │   ├── components/
    │   ├── services/  # Signal-based Data Services
    │   └── orders.routes.ts
    └── dashboard/     # Dashboards de OEE
```

## 3. Reglas de Oro de Signals (Anti-State Pollution)
Para evitar que el estado se disperse y se vuelva impredecible:
1.  **State in Services only**: Los componentes **tienen prohibido** manejar lógica de estado compleja. Solo consumen Signals expuestos por servicios.
2.  **Private Write, Public Read**: Los servicios exponen el estado como `asReadonly()` para evitar que un componente mute el Signal directamente.
3.  **Effect() Monitoring**: El uso de `effect()` está restringido a sincronización con APIs externas (ej. LocalStorage). Prohibido usarlo para mutar otros Signals (causa loops infinitos).

## 4. Comunicación: Smart Polling & Interceptors
### 🔹 Interceptor Obligatorio (Security Enforcement)
Todo request saliente debe inyectar mediante un Interceptor funcional:
*   `Authorization: Bearer <token>`
*   `X-Tenant-Id: <tenant_id>` (Extraído del UserSignal en `core/services`).

### 🔹 Patrón de Smart Polling (Performance Enforcement)
Para evitar saturación de red y fugas de memoria, todo polling debe seguir este patrón reactivo:
```typescript
// En el Servicio de la Feature (ej. OeeService)
private pollInterval$ = timer(0, 5000).pipe(
  filter(() => document.visibilityState === 'visible'), // Detener si la pestaña no es activa
  switchMap(() => this.http.get<OeeMetrics>('/api/metrics')),
  tap(data => this._metrics.set(data)),
  takeUntilDestroyed() // Blindaje automático contra fugas de memoria
);
```

## 5. Manejo de Errores Industrial (RFC 7807)
El Frontend no debe "adivinar" el error ni fallar silenciosamente:
*   **Global Error Interceptor**: Debe capturar respuestas 4xx/5xx y extraer el campo `detail` y `errors` del estándar RFC 7807.
*   **Feedback Visual**: Los errores se muestran mediante **Kendo UI Notification Service** con un `hideAfter` de 5000ms.
*   **Prohibido**: Uso de `alert()`, `confirm()` nativos o `console.log()` para comunicar estados al usuario.

## 6. Reglas "Anti-Alucinación" (Hard Constraints)
1.  **No `any`**: El uso de `any` es motivo de rechazo automático en CI/CD. Todo debe estar tipado.
2.  **OnPush Everywhere**: Todos los componentes deben declarar `changeDetection: ChangeDetectionStrategy.OnPush`.
3.  **CSS Variables Only**: Prohibido el uso de colores "hardcoded" (ej. `#ff0000`). Se debe usar el sistema de tokens de `styles.css` (ej. `var(--orion-danger)`).
4.  **No Manual Subscriptions**: Prohibido el uso de `.subscribe()` dentro de componentes. Se debe usar el `AsyncPipe` o, preferiblemente, convertir Observables a Signals con `toSignal()`.

## 7. Testing y Calidad
*   **Visual Consistency**: Las pantallas deben probarse en resolución 1366x768 (estándar industrial).
*   **Accessibility**: Contraste mínimo de 4.5:1 (WCAG AA) para legibilidad en entornos con alta iluminación.
