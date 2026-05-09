A continuación, describo el flujo de vida de una orden de producción tal como ha sido desarrollado y endurecido en el ecosistema **ORION MES 2026**:

### 1. Planificación Táctica (Fase de Creación)
El proceso inicia cuando un **PlantAdmin** accede al módulo de órdenes.
*   **Creación con "Explosión de Ruta"**: Al crear una orden, el sistema no solo guarda un registro, sino que consulta el catálogo de **Hojas de Ruta (Routing)**.
*   **Vista Previa Dinámica**: Antes de confirmar, el usuario ve los pasos operativos (soldadura, ensamble, empaque, etc.) y los centros de trabajo asignados.
*   **Estado Inicial**: La orden nace en estado **`Planned`** (Planeada). En esta etapa, la orden existe en el sistema pero no es visible para los operadores en el piso de planta.

### 2. Orquestación en la Torre de Control (Liberación)
Aquí es donde entra la nueva capacidad de **Control Tower**.
*   **Gestión de Alta Densidad**: El administrador cambia a la "Vista de Tabla" para ver cientos de órdenes simultáneamente.
*   **Acciones Masivas (Bulk Actions)**: El administrador selecciona múltiples órdenes `Planned` y utiliza la función **"LIBERAR MASIVAMENTE"**.
*   **Transmisión al Piso**: Al liberar, el estado cambia a **`Released`**. En este momento, las órdenes "aparecen" en los terminales de los operadores (Vista Bento) listas para ser ejecutadas.

### 3. Ejecución en Tiempo Real (Operación)
Cuando un **Operator** toma la orden desde su terminal:
*   **Inicio de Tarea**: Selecciona la primera operación disponible y pulsa **"INICIAR"**. El sistema registra el `ActualStartTime` y cambia el estado de la orden a **`InProgress`**.
*   **Control de Dependencias**: El motor de dominio (desarrollado en C#) valida que no se inicien operaciones si sus predecesoras no han terminado (Lógica de Bloqueo/Requerimiento).

### 4. Cierre y Control de Calidad (Completado)
Al finalizar la tarea física:
*   **Reporte de Producción**: El operador indica cuántas piezas salieron bien (`QuantityOk`) y registra el **Scrap** (piezas defectuosas) con sus respectivos motivos.
*   **Cierre Automático**: Una vez que la última operación de la hoja de ruta se marca como `Completed`, el motor de ORION detecta que la orden no tiene tareas pendientes y cambia el estado global de la orden a **`Completed`**.

### 5. Gestión de Excepciones (Cancelación)
En cualquier momento antes de que la orden sea completada, el administrador puede intervenir:
*   **Purga Masiva**: Si hay un cambio en la demanda, se puede usar la acción masiva de **"CANCELAR"** para limpiar el backlog de la planta, moviendo las órdenes al estado **`Cancelled`**.

---

**Resumen Técnico del Flujo:**
`Planned` *(Admin)* ➔ `Released` *(Bulk Action)* ➔ `InProgress` *(Operador)* ➔ `Completed` *(Cierre Automático)*.

Todo este flujo está respaldado por comandos de **MediatR** en el backend para asegurar la atomicidad y validado por la suite de pruebas **Playwright** que garantiza que ningún paso falle en el entorno real.