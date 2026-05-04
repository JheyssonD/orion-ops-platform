# 📑 11. Testing Strategy (Low Cost Edition)

---

## 1. Principio Fundamental

> **“Si no es determinista y repetible, no es un test; es una suposición.”**

---

## 2. Estrategia General

### 🔹 Enfoque

```text id="x8q2kp"
Pirámide real del sistema:
1. Domain (core del sistema)
2. Application (orquestación)
3. Integration (EF Core + Outbox)
4. Architecture (reglas estructurales)
5. API (contratos)
```

---

### 🔹 Regla base

```text id="k3v9dp"
No se testea infraestructura compleja en fase low cost.
Se testea comportamiento.
```

---

## 3. Definition of Done (DoD Testable)

Una funcionalidad SOLO está “done” si:

* ✔ invariantes del dominio validadas
* ✔ comandos son idempotentes
* ✔ outbox se genera correctamente
* ✔ no rompe arquitectura
* ✔ comportamiento es determinista

---

## 4. Domain Testing (CORE DEL SISTEMA)

### 🔹 Qué valida

* invariantes del Aggregate
* FSM (estados)
* reglas de negocio
* eventos emitidos

---

### 🔹 Características

```text id="9v7xna"
✔ sin DB
✔ sin mocks de repositorios
✔ 100% determinista
✔ rápido (< 1ms ideal)
```

---

### 🔹 Ejemplo

```csharp id="d8k2mq"
[Fact]
public void Order_Should_Transition_To_InProgress_When_Operation_Starts()
{
    var order = OrderFactory.Released();

    order.StartOperation(opId, userId, clock);

    order.Status.Should().Be(OrderStatus.InProgress);
}
```

---

### 🔹 Regla crítica

```text id="v2m8px"
Cada invariante del dominio = mínimo 1 test
```

---

## 5. Application Testing (Handlers / Commands)

### 🔹 Qué valida

* orquestación de dominio
* idempotencia
* persistencia Outbox
* validaciones

---

### 🔹 Setup low cost

* EF Core in-memory o SQLite
* Test DB reutilizable
* sin mocking excesivo

---

### 🔹 Ejemplo

```csharp id="q7z4lm"
[Fact]
public async Task Should_Create_Outbox_Message_When_Command_Is_Executed()
{
    await handler.Handle(command, CancellationToken.None);

    var message = await db.OutboxMessages.FirstAsync();

    message.Should().NotBeNull();
}
```

---

## 6. Idempotency Testing (CRÍTICO)

### 🔹 Qué valida

```text id="x1n9qp"
mismo comando → mismo resultado → sin duplicación
```

---

### 🔹 Ejemplo

```csharp id="m4t7bz"
var r1 = await handler.Handle(cmd);
var r2 = await handler.Handle(cmd);

r1.Should().BeEquivalentTo(r2);
```

---

## 7. Integration Testing (EF Core + Outbox)

### 🔹 Qué valida

* transacciones ACID
* persistencia correcta
* Outbox atomicidad
* rollback consistente

---

### 🔹 Regla clave

```text id="p8v3kx"
NO mockear base de datos
```

---

### 🔹 Ejemplo

```csharp id="c5z9tm"
[Fact]
public async Task Should_Rollback_On_Failure()
{
    await Assert.ThrowsAsync<Exception>(() =>
        handler.Handle(invalidCommand));

    db.OutboxMessages.Should().BeEmpty();
}
```

---

## 8. Architecture Testing (ENFORCEMENT DME)

### 🔹 Qué valida

* dependencias correctas
* separación Domain / Infra
* reglas de modularidad

---

### 🔹 Ejemplo NetArchTest

```csharp id="h2k8qp"
[Fact]
public void Domain_Should_Not_Depend_On_Infrastructure()
{
    var result = Types.InAssembly(typeof(Order).Assembly)
        .ShouldNot()
        .HaveDependencyOn("Orion.Infrastructure")
        .GetResult();

    result.IsSuccessful.Should().BeTrue();
}
```

---

## 9. Concurrency Testing (REAL WORLD)

### 🔹 Qué valida

* condiciones de carrera
* RowVersion
* conflictos de estado

---

### 🔹 Ejemplo

```csharp id="n6x4kp"
await Task.WhenAll(
    handler.Handle(cmd),
    handler.Handle(cmd)
);
```

---

### 🔹 Resultado esperado

```text id="r3m8qz"
✔ 1 éxito
✔ 1 conflicto (409)
```

---

## 10. API Contract Testing

### 🔹 Qué valida

* status codes
* headers
* idempotency key
* formato de error

---

### 🔹 Ejemplo

```csharp id="t9v3mx"
response.StatusCode.Should().Be(HttpStatusCode.Accepted);
response.Headers.Should().ContainKey("X-Correlation-Id");
```

---

## 11. Determinismo (REGLA GLOBAL)

### 🔹 Prohibido

* DateTime.Now
* random sin seed
* dependencias externas en tests

---

### 🔹 Obligatorio

```text id="b7x9kp"
IClock (tiempo controlado)
factories determinísticas
```

---

## 12. Test Data Strategy

### 🔹 Pattern obligatorio

```csharp id="u8m2zp"
OrderFactory.InProgress();
OrderFactory.Completed();
```

---

### 🔹 Regla

```text id="l5v7tm"
No data hardcodeada en tests
```

---

## 13. CI/CD (LOW COST)

### 🔹 Pipeline mínimo

```text id="z3k8qp"
Build
→ Run Tests
→ Fail si cualquier test falla
```

---

### 🔹 Regla crítica

```text id="w9m4xp"
Si los tests fallan → no hay deploy
```

---

## 14. Métricas de Calidad

| Área         | Objetivo         |
| ------------ | ---------------- |
| Domain       | 100%             |
| Application  | 80%              |
| Infra        | 60%              |
| Architecture | 100% enforcement |

---

## 15. Anti-Patterns Prohibidos

| Anti-pattern           | Impacto          |
| ---------------------- | ---------------- |
| mocks en dominio       | falsos positivos |
| tests no deterministas | flakiness        |
| test sin invariantes   | bugs ocultos     |
| dependencia de orden   | inestabilidad    |
| DateTime.Now en tests  | no reproducible  |

---

## 16. Enforcement Checklist

* [ ] Domain 100% testado
* [ ] No mocks en dominio
* [ ] Idempotencia validada
* [ ] Outbox verificado
* [ ] Concurrency cubierto
* [ ] Arquitectura validada
* [ ] API contracts probados
* [ ] CI bloquea errores

---

## 17. Principio Rector

> **“El dominio define la verdad; los tests garantizan que nunca se rompa bajo presión.”**

---

## 18. Resultado Final

Con este capítulo tienes:

* ✔ testing determinista real
* ✔ protección contra regresiones críticas
* ✔ base para escalar sin miedo
* ✔ validación de arquitectura automática
* ✔ confiabilidad de producción desde día 1