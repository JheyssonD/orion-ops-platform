# 📑 Estrategia de Datos (Híbrida)

## 1. El Qué: EF Core + Dapper
Uso de **Entity Framework Core** para transacciones y **Dapper** para consultas.

## 2. El Por Qué
EF Core es excelente para manejar grafos de objetos complejos (como clonar procesos), pero Dapper es imbatible en velocidad para reportes y dashboards.

## 3. El Para Qué
Para garantizar la **Consistencia** en la escritura y la **Baja Latencia** en la lectura (Senior Performance).

## 4. El Cómo
* **Escritura (EF Core):** Implementación de *Domain Events* y *Auditoría*.
* **Lectura (Dapper):** Queries SQL directas con `NOLOCK` y proyecciones a DTOs planos.

### Ejemplo de Lectura optimizada con Dapper
```csharp
public async Task<IEnumerable<OrderSummaryDto>> GetActiveOrders(Guid tenantId) {
    const string sql = @"
        SELECT o.Id, o.Status, p.Name as ProcessName,
               (SELECT COUNT(*) FROM OrderOperations WHERE OrderId = o.Id AND IsCompleted = 1) as Progress
        FROM Orders o WITH (NOLOCK)
        INNER JOIN Processes p ON o.ProcessId = p.Id
        WHERE o.TenantId = @tenantId AND o.Status != 'Closed'";
        
    return await _dapperConnection.QueryAsync<OrderSummaryDto>(sql, new { tenantId });
}
```

---

## 5. Alcance del Soft Delete
NO es global. Es selectivo por tipo de entidad.

| Entidad | Soft Delete | Motivo |
| :--- | :--- | :--- |
| **Processes** | ✅ | Mantenimiento de catálogos sin romper relaciones. |
| **WorkCenters** | ✅ | Mantenimiento de catálogos sin romper relaciones. |
| **Users** | ✅ | Seguridad y desactivación. |
| **Catalogs** | ✅ | Mantenimiento. |
| **Orders** | ❌ | Auditoría (No se elimina). |
| **OrderOperations**| ❌ | Trazabilidad (No se elimina). |
| **Gaps** | ❌ | Métricas OEE (No se elimina). |
| **AuditLogs** | ❌ | Forense (No se elimina). |

*Regla de oro:* "Todo lo que afecta métricas o auditoría NO se elimina."

## 6. Convenciones de Base de Datos

- Todas las entidades críticas deben incluir:
  - Id (GUID)
  - TenantId (INDEX)
  - RowVersion (rowversion / timestamp)

## 7. Constraints Críticos

- Un solo GAP activo por operación:
  UNIQUE(OperationId) WHERE EndTime IS NULL

- Concurrency:
  RowVersion obligatorio en Orders y Operations