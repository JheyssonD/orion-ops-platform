# 📑 Protocolo de Validación de Ingeniería (UAT Master)

Este protocolo unifica los estándares del **DME** con los requerimientos específicos definidos en las **Phases 14-24**.

---

## 1. Aislamiento Industrial (Multi-Plant)
| ID | Origen | Criterio de Aceptación | Estado | Validación Técnica |
| :--- | :--- | :--- | :---: | :--- |
| **TEC-01** | DME 07 | Aislamiento lógico estricto por `PlantId`. | ✅ | Global Query Filter en `OrionDbContext`. |
| **TEC-02** | DME 07 | Persistencia de Idempotencia por Planta para evitar duplicados. | ✅ | Tabla `IdempotencyKeys` con PK compuesta `{Key, PlantId}`. |
| **TEC-03** | SDS | Inyección de `X-Plant-Id` en todo el tráfico saliente. | ✅ | `plantInterceptor` funcional en Angular 21. |
| **TEC-04** | Conv. | Soporte de `plantId: null` para operaciones globales. | ✅ | `UserContext` actualizado y `PlantProvider` con fallback. |

## 2. Seguridad y Gobernanza (RBAC)
| ID | Origen | Criterio de Aceptación | Estado | Validación Técnica |
| :--- | :--- | :--- | :---: | :--- |
| **SEC-01** | Conv. | Jerarquía: SystemAdmin > PlantAdmin > Operator > Viewer. | ✅ | Lógica de pesos en `AuthService.hasPermission`. |
| **SEC-02** | Conv. | Etiquetado "Admin System" para perfiles agnósticos a planta. | ✅ | Lógica ternaria en `shell.component.html`. |
| **SEC-03** | DME 07 | Claims JWT obligatorios: `sub` y `plant_id`. | ✅ | `PlantProvider.cs` lee de `plant_id` o `tenant_id`. |
| **SEC-04** | Conv. | Gestión de Plantas: Solo accesible por `SystemAdmin`. | ✅ | Ruta `/admin/plants` protegida en Sidebar. |

## 3. Frontend de Precisión (UI/UX)
| ID | Origen | Criterio de Aceptación | Estado | Validación Técnica |
| :--- | :--- | :--- | :---: | :--- |
| **UI-01** | DME 15 | Estética "Industrial-First": Contraste Slate-950 / Cyan. | ✅ | Paleta de colores en `tailwind.config` / `index.css`. |
| **UI-02** | DME 15 | Zoneless: Eliminación total de Zone.js para baja latencia. | ✅ | `provideZonelessChangeDetection` activo. |
| **UI-03** | Conv. | Avatar dinámico: Iniciales en mayúsculas del nombre de usuario. | ✅ | Interpolación `{{ user()?.name?.substring(0, 2) }}`. |
| **UI-04** | DME 15 | Manejo de Errores: Consumo de estándar **RFC 7807**. | 🛠️ | *Pendiente de implementación de Global Error Interceptor.* |

## 4. Calidad del Código (Code Hygiene)
| ID | Origen | Criterio de Aceptación | Estado | Validación Técnica |
| :--- | :--- | :--- | :---: | :--- |
| **COD-01** | DME 15 | Prohibición de tipo `any` en todo el proyecto TypeScript. | ✅ | Strict typing en servicios y componentes. |
| **COD-02** | DME 15 | Estructura de directorios basada en **Vertical Slices (Features)**. | ✅ | Refactor de `admin/plants` y `admin/users`. |
| **COD-03** | Conv. | Exclusión de artefactos temporales (`/logs`) en el repo. | ✅ | Regla recursiva en `.gitignore`. |
