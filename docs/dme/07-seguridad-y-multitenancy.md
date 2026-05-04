# 📑 Seguridad Granular y Multitenancy

## 1. Autenticación y Autorización Híbrida (PBAC)
### 🔹 El Qué
Implementación de un sistema de identidad basado en **JWT (JSON Web Tokens)** con un modelo híbrido de **Roles y Permisos (Claims)**.

### 🔹 El Por Qué
Los roles son muy rígidos. Necesitamos validación basada en permisos (`Policy-Based Authorization`).

### 🔹 El Para Qué
Para asegurar la **responsabilidad (Accountability)** y cumplir con normativas de auditoría.

### 🔹 El Cómo
```csharp
[Authorize(Policy = "Orders.Release")]
```

---

## 2. Seguridad Multi-Tenant (Tenant Isolation)
### 🔹 El Qué
Validación estricta de la pertenencia del usuario al `TenantId`.

### 🔹 El Por Qué
El mayor riesgo es el "Cross-Tenant Data Leak". Un usuario no debe ver datos de otra empresa simplemente cambiando un ID en la URL.

### 🔹 El Para Qué
Garantizar el **aislamiento lógico total** de la información.

### 🔹 El Cómo
El usuario puede pertenecer a múltiples Tenants, pero el **contexto activo = 1 Tenant por sesión**.
El JWT incluye:
```json
{
  "userId": "guid",
  "tenantId": "ACTIVE_TENANT_GUID"
}
```
* Nunca confiar en el `tenantId` del request $\implies$ usar siempre el del token.

## 3. Gestión de Tokens

- Expiración JWT: 15 min
- Refresh Token: 7 días
- Rotación obligatoria en cada refresh