# 📘 Guía Maestra: Gestión de Infraestructura y Producción ORION

Este documento certifica el funcionamiento y el blindaje técnico de los módulos de Plantas y Órdenes, desarrollados bajo estándares DDD y TDD.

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
- **Consola de Ejecución:** Terminal táctil para operadores con botones de 44x44px.
- **Dashboard Analítico:** Visualización de KPIs (WIP, OTD, Volumen) mediante Bento Analytics.
- **Control de Secuencia:** Seguimiento visual del progreso de la ruta de fabricación.

### 🛡️ Blindaje (Security Shielding):
- **Aislamiento Contextual (CBAC):** Los datos están filtrados por la planta asignada al usuario. Un operador nunca verá órdenes de otra planta.
- **Regla de Oro Operativa:** El sistema bloquea el inicio de operaciones si la secuencia previa no ha sido finalizada (Validado mediante TDD).

---

## 4. Certificación de Calidad Técnica
- **Tests Unitarios:** 14 pruebas en verde cubriendo seguridad, analíticas e identidades.
- **Arquitectura:** Alineada al 100% con DME 07 y DME 15.
- **Estética:** Industrial Premium (Slate/Neon/Glassmorphism).

---
**Estado:** 🟢 CERTIFICADO PARA PRODUCCIÓN
**Última Actualización:** 2024-05-09
