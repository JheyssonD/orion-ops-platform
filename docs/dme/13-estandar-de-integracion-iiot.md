# 📑 13. Estándar de Integración IIoT (Machine-to-App)

## 1. Propósito
Definir los protocolos y estándares para la captura de datos desde el piso de planta (PLCs, Sensores, Terminales HMI) hacia el núcleo de ORION, garantizando la integridad de los eventos en entornos de red inestables.

## 2. Estrategia de Comunicación (Low-Cost Phase)
Para la Fase 1, ORION utilizará **HTTP/REST** como protocolo primario. 
*   **Pulling**: Prohibido desde el servidor hacia las máquinas (no escalable).
*   **Pushing**: Las máquinas o gateways envían datos a la API de ORION.

## 3. Arquitectura de Integración
ORION soporta dos modelos de entrada:
1.  **Direct Connect**: Dispositivos inteligentes (IoT) que pueden realizar llamadas HTTPS directamente.
2.  **Edge Gateway**: Un pequeño servicio (Python/Node/C#) corriendo en una PC industrial o Raspberry Pi que traduce protocolos industriales (OPC-UA, Modbus, MQTT) a comandos REST de ORION.

## 4. Seguridad de Dispositivos
*   **Identidad**: Cada máquina o gateway se considera un "User" dentro de un `TenantId`.
*   **Autenticación**: Uso de **API Keys de larga duración** vinculadas al Tenant, enviadas en el header `X-Device-Key`.
*   **Aislamiento**: Una máquina solo puede reportar eventos para la `LineId` o `EquipmentId` que tiene asignada.

## 5. Contrato de Telemetría (Payload)
Los dispositivos deben enviar datos siguiendo la semántica de la SDS (Cap. 05):
```json
{
  "equipmentId": "CNC-01",
  "commandType": "RecordPulse",
  "payload": {
    "pulseType": "GoodPart",
    "timestamp": "2024-05-04T14:30:00Z"
  },
  "clientKey": "unique-id-from-plc-12345"
}
```

## 6. Resiliencia en el Edge (Store & Forward)
Para evitar la pérdida de datos (SLO Data Drift < 0.1%), el **Edge Gateway** debe implementar:
1.  **Local Buffer**: Almacenar eventos si la API de ORION no responde (HTTP 5xx o timeout).
2.  **Retry Logic**: Reintentar con backoff exponencial.
3.  **Order Preserving**: Los eventos deben enviarse en orden cronológico basado en su `eventTime` original.

## 7. Latencia y QoS
*   **Soft Real-Time**: Se tolera una latencia de hasta 2 segundos desde el evento físico hasta la persistencia en ORION.
*   **Deduplicación**: El `clientKey` generado por la máquina es obligatorio para evitar duplicados en caso de reintentos de red.
