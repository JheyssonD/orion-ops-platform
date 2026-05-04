# 📑 Plan de Ejecución Técnico (Fases 1 a 7)

## Fase 1: Cimientos y Multitenancy
* **Qué:** Setup de Docker y aislamiento de datos.
* **Por Qué:** Un sistema industrial debe soportar múltiples plantas o clientes (Tenants) en una sola instancia.
* **Para Qué:** Maximizar el ROI de la infraestructura.
* **Cómo:** Filtro global en EF Core: `builder.HasQueryFilter(e => e.TenantId == _tenantId)`.

## Fase 2: Configuración Dinámica (WorkCenters y Procesos)
* **Qué:** Motor de rutas configurables.
* **Por Qué:** La producción cambia; los WorkCenters se mueven o se añaden nuevos.
* **Para Qué:** Dar flexibilidad al usuario final sin requerir un redeploy.
* **Cómo:** CRUDs dinámicos y lógica de clonación de pasos (Steps) en .NET.

## Fase 3: Control de Operaciones (Orders)
* **Qué:** Máquina de estados de las órdenes de producción.
* **Por Qué:** Evitar estados imposibles (ej. finalizar una orden que no ha iniciado).
* **Para Qué:** Integridad de datos y control de flujo de planta.
* **Cómo:** Patrón State mediante métodos en la entidad: `order.MoveToNextStep()`.

## Fase 4: Inteligencia de Desviaciones (GAP Tracking)
* **Qué:** Registro y detección de retrasos.
* **Por Qué:** El valor real está en saber *por qué* nos detuvimos (Falta de material, daño de máquina).
* **Para Qué:** Análisis de causa raíz.
* **Cómo:** Background Jobs que monitorean el tiempo planeado vs. tiempo real.

## Fase 5: Visualización Reactiva (Real-time Dashboards)
* **Qué:** Dashboards en Angular 22 alimentados por SignalR.
* **Por Qué:** Un supervisor necesita ver el retraso *en el momento en que ocurre*.
* **Para Qué:** Acción inmediata.
* **Cómo:** Integración de `Hubs` en .NET y `Signals` en Angular para updates parciales de UI.

## Fase 6: Seguridad Granular (Auth & RBAC)
* **Qué:** JWT con Claims de permisos.
* **Por Qué:** El operario reporta; el supervisor aprueba; el admin configura.
* **Para Qué:** Control de acceso y responsabilidad.
* **Cómo:** Políticas de autorización basadas en permisos: `[Authorize(Policy = "CanReleaseOrder")]`.

## Fase 7: Hardening y Deployment
* **Qué:** Scripts de BD robustos y CI/CD.
* **Por Qué:** Un sistema industrial no puede fallar durante una actualización de BD.
* **Para Qué:** Confiabilidad y resiliencia.
* **Cómo:** Scripts SQL con transacciones, manejo de `DEFAULT constraints` e índices filtrados para el `TenantId`.

## Entregables por Fase

Fase 3:
- Aggregate Order implementado
- Endpoints Start/Complete
- Tests de dominio

Fase 5:
- Dashboard en tiempo real funcional
- SignalR integrado
