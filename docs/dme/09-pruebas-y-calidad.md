# 📑 Pruebas y Calidad de Código (DoD)

## 1. Estrategia de Testing (Obligatorio)

### 🔹 Unit Tests (Dominio)
* Cobertura mínima: **90% dominio crítico**.
* Casos obligatorios:
  - `Cannot_Start_If_Not_Ready`
  - `Cannot_Have_Two_Active_Gaps`
  - `Order_Completes_When_All_Operations_Finished`

### 🔹 Integration Tests
* EF Core + SQL Server real.
* Validación de Concurrencia (`RowVersion`).
* Validación de Idempotencia.

---

## 2. Definition of Done (DoD)
Una feature NO está completa si no cumple:
* [ ] Código implementado sin warnings.
* [ ] Tests (unit + integration) pasando satisfactoriamente.
* [ ] Endpoint documentado en OpenAPI.
* [ ] Logs estructurados con `CorrelationId`.
* [ ] Seguridad aplicada.


## 3. Convenciones de Base de Datos

- Auditoría en cada tabla de hechos:
  - CreatedAt
  - CreatedBy
  - ModifiedAt
  - ModifiedBy

- Índices filtrados para queries por Tenant:
  ```sql
  CREATE INDEX IX_Orders_Tenant ON Orders(TenantId) WHERE IsActive = 1;
  ```
- Versioning de esquemas con EF Migrations.

## 4. Monitoring y Alerting

- Métricas APM con OpenTelemetry:
  - Latency
  - Throughput
  - Error Rate
- Logs estructurados JSON (Serilog)
- Alertas configuradas para:
  - 5xx > 1%
  - Latency p99 > 500ms
  - Error 401/403 > 0.1%

## 5. CI/CD

- Build + test obligatorio en PR
- Coverage mínimo: 80%
- Bloqueo de merge si falla

## 6. Test Data

- Uso de fixtures
- DB aislada por test