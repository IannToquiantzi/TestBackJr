# EVALUACIÓN TÉCNICA NUXIBA

Prueba: **DESARROLLADOR JR**

Deadline: **1 día**

Nombre: Horacio Iann Toquiantzi Escarcega

## Levantar SQL Server con Docker

Ejecutar el siguiente comando en una terminal:

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong!Passw0rd" \
-p 1433:1433 --name sqlserver -d mcr.microsoft.com/mssql/server:2019-latest
```

Verificar que el contenedor esté corriendo:

```bash
docker ps
```

---

## Conexión a la Base de Datos

Utilizar las siguientes credenciales:

* **Servidor:** localhost,1433
* **Usuario:** sa
* **Contraseña:** YourStrong!Passw0rd

---

## Configuración y Ejecución de la API

1. Clonar el repositorio:

```bash
git clone <https://github.com/IannToquiantzi/TestBackJr.git>
cd Nuxiba.Api
```

2. Restaurar dependencias:

```bash
dotnet restore
```

3. Ejecutar migraciones (si aplica):

```bash
dotnet ef database update
```

4. Ejecutar la API:

```bash
dotnet run
```

La API quedará disponible en:

```
http://localhost:5050
```

Swagger:

```
http://localhost:5050/swagger
```

---

## Endpoints Disponibles

### Logins

* `GET /api/logins` → Obtener registros de login/logout
* `POST /api/logins` → Registrar login o logout
* `PUT /api/logins/{id}` → Actualizar registro
* `DELETE /api/logins/{id}` → Eliminar registro

### Reportes

* `GET /api/reports/hours-csv` → Descargar reporte CSV de horas trabajadas

---

## Descargar CSV con curl

Con la API en ejecución, ejecutar:

```bash
curl http://localhost:5050/api/reports/hours-csv -o reporte_horas_trabajadas.csv
```

El archivo CSV se descargará en la carpeta actual.

---

## Datos de Prueba

Para evitar que el CSV se genere vacío, se insertaron datos de prueba manualmente en SQL Server.

### Insertar usuarios

```sql
INSERT INTO CcUsers (Login)
VALUES ('testuser'), ('admin'), ('agent01');
```

### Insertar logins y logouts

```sql
INSERT INTO CcLogLogin (User_id, Extension, TipoMov, Fecha)
VALUES
(1, 100, 1, '2026-01-21 08:00:00'),
(1, 100, 0, '2026-01-21 16:00:00'),
(2, 200, 1, '2026-01-21 09:00:00'),
(2, 200, 0, '2026-01-21 18:30:00'),
(3, 300, 1, '2026-01-21 07:30:00'),
(3, 300, 0, '2026-01-21 15:00:00');
```

---

## Consultas SQL – Ejercicio 2

A continuación se incluyen las consultas utilizadas para resolver el **Ejercicio 2: Consultas SQL y Optimización**, basadas en la tabla `CcLogLogin`.

### Usuario que más tiempo ha estado logueado

```sql
WITH Sesiones AS (
    SELECT 
        l1.User_id,
        DATEDIFF(SECOND, l1.Fecha, l2.Fecha) AS Segundos
    FROM CcLogLogin l1
    INNER JOIN CcLogLogin l2 
        ON l1.User_id = l2.User_id
       AND l1.TipoMov = 1
       AND l2.TipoMov = 0
       AND l2.Fecha > l1.Fecha
       AND NOT EXISTS (
            SELECT 1 FROM CcLogLogin x
            WHERE x.User_id = l1.User_id
              AND x.Fecha > l1.Fecha
              AND x.Fecha < l2.Fecha
       )
)
SELECT TOP 1
    User_id,
    SUM(Segundos) AS TotalSegundos
FROM Sesiones
GROUP BY User_id
ORDER BY TotalSegundos DESC;
```

---

### Usuario que menos tiempo ha estado logueado

```sql
WITH Sesiones AS (
    SELECT 
        l1.User_id,
        DATEDIFF(SECOND, l1.Fecha, l2.Fecha) AS Segundos
    FROM CcLogLogin l1
    INNER JOIN CcLogLogin l2 
        ON l1.User_id = l2.User_id
       AND l1.TipoMov = 1
       AND l2.TipoMov = 0
       AND l2.Fecha > l1.Fecha
       AND NOT EXISTS (
            SELECT 1 FROM CcLogLogin x
            WHERE x.User_id = l1.User_id
              AND x.Fecha > l1.Fecha
              AND x.Fecha < l2.Fecha
       )
)
SELECT TOP 1
    User_id,
    SUM(Segundos) AS TotalSegundos
FROM Sesiones
GROUP BY User_id
ORDER BY TotalSegundos ASC;
```

---

### Promedio de tiempo logueado por usuario y mes

```sql
WITH Sesiones AS (
    SELECT 
        l1.User_id,
        YEAR(l1.Fecha) AS Anio,
        MONTH(l1.Fecha) AS Mes,
        DATEDIFF(SECOND, l1.Fecha, l2.Fecha) AS Segundos
    FROM CcLogLogin l1
    INNER JOIN CcLogLogin l2 
        ON l1.User_id = l2.User_id
       AND l1.TipoMov = 1
       AND l2.TipoMov = 0
       AND l2.Fecha > l1.Fecha
       AND NOT EXISTS (
            SELECT 1 FROM CcLogLogin x
            WHERE x.User_id = l1.User_id
              AND x.Fecha > l1.Fecha
              AND x.Fecha < l2.Fecha
       )
)
SELECT
    User_id,
    Anio,
    Mes,
    AVG(Segundos) AS PromedioSegundos
FROM Sesiones
GROUP BY User_id, Anio, Mes
ORDER BY User_id, Anio, Mes;
```

---

## Notas Técnicas

* El cálculo de horas trabajadas se realiza emparejando logins (TipoMov = 1) con su logout inmediato (TipoMov = 0).
* El join final para el CSV se realiza **en memoria** para evitar errores de traducción LINQ → SQL.
* La tabla `ccRIACat_Areas` no estaba disponible, por lo que se manejó un valor fijo "SIN ÁREA".

---

## Pruebas Unitarias (Opcional)

No se incluyeron pruebas unitarias en esta entrega.

---


