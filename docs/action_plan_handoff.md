# Plan de Acción: Finalización de Gestión de Catálogos (MES Orion)

Este documento detalla los pasos técnicos y criterios de aceptación para completar el módulo de Catálogos, asegurando la integridad del flujo de Órdenes.

## Estado Actual
- **Máquinas:** Backend implementado (`POST`, `GET`). Frontend funcional en `/admin/machines`. Tests unitarios aprobados (4/4).
- **Rutas:** El Shell ha sido reorganizado por jerarquía de dependencias. Los iconos han sido actualizados a símbolos industriales.
- **Bugs Corregidos:** `ThemeService.isDark()` implementado para evitar errores de compilación.

## Fase 1: Sincronización de Rutas (Backend)
**Objetivo:** Eliminar errores 404 unificando los endpoints con el prefijo solicitado por el frontend (`api/catalogs/`).

### [MODIFY] ProductsController.cs
- Cambiar `[Route("api/[controller]")]` por `[Route("api/catalogs/products")]`.
- Asegurar que `GetProducts` y `CreateProduct` usen este prefijo.

### [MODIFY] MachinesController.cs
- Cambiar `[Route("api/[controller]")]` por `[Route("api/catalogs/machines")]`.

## Fase 2: Módulo de Centros de Trabajo (WorkCenters)
**Objetivo:** Implementar el "donde" de la producción.

### [NEW] WorkCenters Management (Full Stack)
1. **Backend:**
   - Implementar `GetWorkCentersQuery` y su Handler.
   - Crear `WorkCentersController` con ruta `api/catalogs/work-centers`.
2. **Frontend:**
   - Crear componente `WorkCentersComponent` en `features/catalogs/work-centers`.
   - Registrar ruta en `app.routes.ts`.

## Fase 3: Blindaje TDD (Obligatorio)
**Objetivo:** Garantizar que ningún cambio rompa la lógica multi-tenant.

### [NEW] Test Suites
- `GetMachinesTests.cs`: Validar que solo se listan máquinas de la planta actual.
- `CreateWorkCenterTests.cs`: Validar creación con aislamiento de `PlantId`.
- `GetProductsTests.cs`: Validar listado por planta.

## Criterios de Aceptación (UAT)

### 1. Integración de Máquinas
- [ ] Al navegar a `/admin/machines`, la tabla debe cargar sin errores 404.
- [ ] El modal de creación debe permitir seleccionar un Centro de Trabajo válido.
- [ ] Los tests de máquinas deben estar en VERDE (`dotnet test`).

### 2. Gestión de Centros de Trabajo
- [ ] Debe existir una vista para listar y crear centros de trabajo.
- [ ] Al crear un centro, debe reflejarse inmediatamente en el selector del formulario de Máquinas.

### 3. Consistencia Visual (Shell)
- [ ] El menú debe seguir el orden: Dashboard -> Productos -> Centros -> Máquinas -> Rutas -> Órdenes.
- [ ] Los iconos deben ser: 📦 (Prod), 🛠️ (WC), 🏭 (Maq), 🗺️ (Rutas).

## Instrucciones para el Reinicio de Contexto
1. **Paso 1:** Asegurar que el commit `feat(catalogs): implement machines...` esté presente.
2. **Paso 2:** Iniciar la API en el puerto `5104`.
3. **Paso 3:** Iniciar el frontend (`npm start`) y validar los 404 en la consola del navegador.
4. **Paso 4:** Proceder con la Fase 1 del plan.
