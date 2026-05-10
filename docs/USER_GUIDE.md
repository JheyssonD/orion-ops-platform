# 📘 Guía Maestra: Gestión de Infraestructura y Producción ORION

Este documento certifica el funcionamiento y el blindaje técnico de los módulos de Plantas, Usuarios y Órdenes, desarrollados bajo estándares DDD y TDD.

---

## 1. Módulo: Gestión de Infraestructura (Plantas)
**Ubicación:** `/admin/plants`

### 🛠️ Capacidades:
- **Administración Global:** Registro y suspensión de unidades operativas.
- **Aprovisionamiento de Módulos:** Activación selectiva de funcionalidades por planta.
- **Bento Grid Layout:** Visualización de alta densidad para administradores.

### 🛡️ Blindaje (Security Shielding):
- **RBAC Estricto:** Solo el rol `SystemAdmin` tiene acceso a este módulo.
- **Validación de Identificador:** Los "Slugs" industriales son validados para evitar colisiones de datos en el backend.

---

## 2. Módulo: Gestión de Identidades (Usuarios)
**Ubicación:** `/admin/users`

### 🛠️ Capacidades:
- **Provisionamiento Centralizado:** Creación de usuarios con asignación de rol y planta.
- **Identity Bento Grid:** Avatares semánticos que identifican el rango (Cian: Admin, Ámbar: Operador).
- **Control de Acceso:** Activación/Desactivación instantánea de credenciales.

### 🛡️ Blindaje (Security Shielding):
- **Jerarquía de Privilegios:** Solo el `SystemAdmin` puede ver la lista global de usuarios y modificar sus estados.
- **Vínculo Multitenant:** Cada usuario es anclado a una planta específica, lo que "ciega" su acceso a datos de otras unidades operativas de forma automática.

---

## 3. Módulo: Gestión de Órdenes (Producción)
**Ubicación:** `/orders` y `/orders-dashboard`

### 🛠️ Capacidades:
- **Consola de Ejecución Táctica:** Terminal táctil para operadores con botones optimizados para uso industrial.
- **Creación y Liberación:** Flujo completo desde la planificación (`Planned`) hasta la ejecución (`Released`).
- **Reporte de Producción Detallado:** Modal interactivo para capturar `Unidades OK` y piezas de `Scrap` (Desperdicio) con motivos de defecto.
- **Control de Secuencia:** Seguimiento visual y bloqueo de operaciones fuera de orden.

### 🛡️ Blindaje (Security Shielding):
- **Aislamiento Contextual (CBAC):** Los datos están filtrados por la planta asignada al usuario. Un operador nunca verá órdenes de otra planta.
- **Inyección de Dependencias Limpia:** El `OrionDbContext` está desacoplado del contexto web mediante `IPlantProvider`, garantizando integridad en tests y procesos en segundo plano.
- **Máquina de Estados Robusta:** 
    - No se pueden iniciar operaciones en órdenes no liberadas.
    - No se pueden cancelar órdenes finalizadas.
    - Control de Precedencia Dual (DAG): La operación N solo inicia si sus requerimientos explícitos (Inbound) y los pasos que la bloquean (Outbound) están completados. La ruta es secuencial, pero el bloqueo es por grafo.

---

## 4. Módulo: Gestión de Catálogos (Maquinaria)
**Ubicación:** `/admin/machines`

### 🛠️ Capacidades:
- **Inventario de Activos:** Registro centralizado de máquinas industriales y equipos de piso.
- **Vinculación Operativa:** Asociación lógica de máquinas con sus respectivos Centros de Trabajo (WorkCenters).
- **Identificación Unificada:** Control de códigos internos y nombres descriptivos para trazabilidad.

### 🛡️ Blindaje (Security Shielding):
- **Integridad de Catálogo:** Los comandos de creación incluyen validaciones estrictas para asegurar que ningún activo sea registrado sin código o sin un centro de trabajo válido.
- **Aislamiento Multitenant:** Al igual que en los demás módulos, las máquinas son ancladas a la planta activa del usuario mediante el `CurrentPlantId` del contexto de base de datos.
- **Validación de Relaciones:** Se impide el registro de máquinas vinculadas a identificadores de centros de trabajo nulos o vacíos (`Guid.Empty`).

---

## 5. Certificación de Calidad Técnica
- **Tests Unitarios y Features:** +24 pruebas en verde (incluyendo 7 específicas de Producción y 4 de Maquinaria) cubriendo seguridad, analíticas, identidades y lógica de piso.
- **Arquitectura:** Alineada al 100% con DDD, CQRS y los DMEs 01-16.
- **Estética:** Industrial Premium (Slate/Neon/Glassmorphism).

---
**Estado:** 🟢 CERTIFICADO PARA PRODUCCIÓN (HARDENED)
**Última Actualización:** 2024-05-09
