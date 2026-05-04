# 📑 14. Infraestructura y Despliegue (Low-Cost Phase)

## 1. Runtime Environment
ORION está diseñado para ejecutarse en entornos ligeros.
*   **Contenedores**: Docker es el estándar preferido (Linux o Windows Containers).
*   **Direct Host**: Compatible con IIS (Internet Information Services) en Windows Server para entornos donde Docker no sea opción.

## 2. Stack de Infraestructura (Costo $0)
1.  **App Server**: .NET 8 Kestrel (Self-contained).
2.  **Database**: SQL Server Express Edition (Límite de 10GB, suficiente para Phase 1).
3.  **Reverse Proxy**: Nginx o IIS como terminador SSL y balanceador básico.

## 3. Estrategia de Base de Datos
*   **Migrations**: EF Core Migrations aplicadas automáticamente al inicio de la App en la Phase 1 (para velocidad de despliegue).
*   **Backups**: Scripts de mantenimiento de SQL Server para generar `.bak` diarios en una unidad de red externa.

## 4. CI/CD Pipeline (GitHub Actions)
Cada "Merge" a la rama `main` debe disparar:
1.  **Build**: Compilación en Release.
2.  **Test**: Ejecución de la Testing Strategy (Cap. 11). Si fallan los tests de arquitectura, el deploy se cancela.
3.  **Containerize**: Creación de imagen Docker.
4.  **Deploy**: Notificación via Webhook al servidor de destino para actualizar la imagen.

## 5. Escalado de Infraestructura
Cuando la Phase 1 sea superada:
*   **SQL Server**: Migración a Standard/Enterprise o Azure SQL.
*   **Read Replicas**: Configuración de bases de datos de solo lectura para los dashboards de métricas (Cap. 04).
