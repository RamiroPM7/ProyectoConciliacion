# ProyectoConciliacion: contexto del proyecto

Documento breve para dar contexto a cualquier agente o persona que trabaje en el repositorio.
Describe el proyecto como si estuviera terminado. La sección final dice qué existe hoy.

## 1. Qué es

Es un **motor de conciliación financiera** en .NET. Toma los movimientos contables de tres sistemas, los traduce a un catálogo común, los agrupa y compara los saldos. Así encuentra diferencias entre sistemas por fecha, zona, sucursal y cuenta.

Es un proyecto de portafolio. Se construye **por tecnología, no por funcionalidad**: cada herramienta entra solo cuando hace falta y debe poder justificarse en una entrevista.

## 2. Reglas de confidencialidad (obligatorias)

- Solo se usan **datos sintéticos**, generados con Bogus.
- Los sistemas tienen nombres genéricos: **Core, ERP, Cards**.
- No se usan nombres, estructuras, reglas ni código de empleadores anteriores.
- No se consultan ni copian herramientas internas de terceros, como Jira o Confluence.

## 3. Forma de trabajo

- Se avanza paso a paso: se explica la siguiente pieza, se espera el OK y se escribe solo esa pieza.
- Cada cambio va en una rama `feature/...` y entra a `master` por medio de un Pull Request.
- La carpeta `output/` nunca entra en un commit: `git add -A -- . ':!output'`.

## 4. Sistemas fuente

| Sistema | Qué representa | Cómo llega la información |
|---|---|---|
| **Core** | sistema bancario central | base de datos propia `CoreBanking` en SQL Server, **solo lectura** |
| **ERP** | contabilidad general; es la referencia | archivo CSV en un bucket S3 (LocalStack) |
| **Cards** | sistema de tarjetas | archivo CSV en un bucket S3 (LocalStack) |

Cada sistema identifica zonas, sucursales y cuentas con **sus propios códigos**. Ningún sistema comparte códigos con otro.

## 5. Catálogos (nuestro modelo común)

Son la única fuente de verdad, y existen una sola vez en la base de datos `Conciliacion`.

```
Department (zona)        Norte, Centro, Sur
 └─ Branch (sucursal)    cada sucursal pertenece a una sola zona
     └─ Account (cuenta) cada cuenta pertenece a una sola sucursal
User                     colaborador: usuario, nombre completo y contraseña (solo como hash); sin login todavía
```

Reglas:
- Los nombres se comparan **sin distinguir mayúsculas ni acentos** (collation `Latin1_General_100_CI_AI`): "León" = "Leon" = "LEÓN". El texto se guarda tal como se escribió.
- Una zona o sucursal tiene un nombre único en toda la tabla. Una cuenta tiene un nombre único **dentro de su sucursal**.
- No se puede borrar un padre que todavía tiene hijos (`Restrict`).
- El dominio aplica las mismas reglas que la base de datos; por ejemplo, `Branch.AddAccount` rechaza nombres repetidos.

## 6. Tablas de mapeo (equivalencias)

Hay una tabla por catálogo: `DepartmentMappings`, `BranchMappings` y `AccountMappings`. En cada fila, un sistema dice qué código usa para una pieza de nuestro catálogo. Hay **una fila por sistema**, en lugar de una columna por sistema: así el diseño queda en BCNF, no hay NULLs y se puede agregar un sistema nuevo sin cambiar el esquema.

| Tabla | Un código es único en… | Una pieza tiene un solo código por… |
|---|---|---|
| DepartmentMappings | (sistema, código) | (sistema, zona) |
| BranchMappings | (sistema, código) | (sistema, sucursal) |
| AccountMappings | (sistema, **sucursal**, código) | (sistema, cuenta) |

- Las cuentas se numeran **por sucursal**: la cuenta `1` puede existir en todas las sucursales de un mismo sistema.
- `AccountMappings` tiene una FK compuesta `(AccountId, BranchId)` hacia `Accounts(Id, BranchId)`, así que la cuenta debe pertenecer a la sucursal del código.
- Un `CHECK` solo acepta `Erp`, `Core` y `Cards`. Se guardan como texto (`varchar(10)`).
- Las tablas de mapeo son la fuente de verdad. **No se importan desde Excel**: en desarrollo se llenan con datos de ejemplo y después se administrarán con endpoints de la API.
- No todas las piezas existen en todos los sistemas: una cuenta solo tiene fila para los sistemas que la usan.

## 7. Reglas de conciliación

1. **Ingesta:** se leen los movimientos de Core (base de datos), ERP (CSV en S3) y Cards (CSV en S3). Core y Cards traen más cuentas de las que conciliamos; el ERP solo trae las que se le piden.
2. **Traducción y filtro:** cada movimiento se traduce con los mapeos. Primero la sucursal y luego la cuenta dentro de esa sucursal. La zona sale de la jerarquía. El mapeo también funciona como filtro: una fila cuyo código no tiene mapeo se descarta, pero queda en un **resumen de filas ignoradas por código**, para detectar un mapeo olvidado.
3. **Agregación:** se agrupa por **(fecha, zona, sucursal, cuenta)** y se calcula el **neto = cargo − abono**.
4. **Comparación:** el ERP es la referencia. Se compara **ERP vs Core** y **ERP vs Cards**, cada uno solo con las cuentas que tienen mapeo en ambos sistemas. Un grupo concilia si los netos son iguales.
5. **Detalle:** para cada grupo que no concilia se muestra el nivel de movimiento, para explicar la diferencia: faltantes, sobrantes o importes distintos.
6. La conciliación se ejecuta **diariamente, por sucursal**.

## 8. Generador de datos (`tools/DataGenerator`)

Es una herramienta fuera de `src/` que simula los sistemas externos:
- crea los movimientos sintéticos con Bogus;
- escribe Core en `CoreBanking`, y ERP y Cards en CSV que sube a S3 (LocalStack);
- Core y Cards incluyen cuentas extra sin mapeo; el ERP solo trae cuentas mapeadas;
- **siembra diferencias conocidas a propósito** y las documenta en `manifest.json`, para comprobar que el motor las encuentra.

## 9. Arquitectura

Clean Architecture con .NET 10. Las dependencias apuntan hacia adentro:

```
src/
  ProyectoConciliacion.Domain          entidades y reglas; no depende de nada
  ProyectoConciliacion.Application     casos de uso; depende de Domain
  ProyectoConciliacion.Infrastructure  EF Core, SQL Server, S3, CSV; depende de Application
  ProyectoConciliacion.Api             ASP.NET Core; depende de Application e Infrastructure
tools/
  DataGenerator                        simulador de los sistemas fuente
```

- `AddInfrastructure(IConfiguration)` registra el DbContext, el seeding y los health checks.
- El endpoint `/health` revisa la conexión a la base de datos.

## 10. Tecnologías

| Tecnología | Uso |
|---|---|
| .NET 10 / C# | toda la solución |
| ASP.NET Core | API y health checks |
| EF Core 10 (SQL Server) | modelo con Fluent API, migraciones (`dotnet-ef` como herramienta local), seeding con `UseSeeding`/`UseAsyncSeeding` |
| SQL Server 2022 en Docker | bases `Conciliacion` y `CoreBanking` |
| Docker Compose | SQL Server y LocalStack |
| LocalStack (S3) | simula AWS de forma local para los CSV de ERP y Cards |
| AWS SDK for .NET | lectura y escritura en S3 |
| CsvHelper 33.1.0 | lectura y escritura de CSV (fijado: la versión 34 cambia la API) |
| Bogus | datos sintéticos |
| Terraform | infraestructura como código (fase final) |
| GitHub | repositorio y Pull Requests |
| xUnit | pruebas automáticas de las reglas de `Domain` |
| GitHub Actions | CI: compila y corre las pruebas en cada PR y en `master` |

## 11. Entorno local

- SQL Server en `localhost,14333`, contenedor `conciliacion-sqlserver`.
- La contraseña de desarrollo es `Dev_Passw0rd!`; se puede cambiar con `.env`, que está en `.gitignore` (ver `.env.example`).
- `Database:SeedSampleData = true` (en Development) carga 3 zonas, 9 sucursales y 54 cuentas. El seeding es idempotente.

## 12. Estado actual

| Pieza | Estado |
|---|---|
| Estructura Clean Architecture | ✅ hecho |
| Catálogos y seed | ✅ hecho |
| Tablas de mapeo | ✅ hecho (PR #4) |
| Códigos de cuenta por sucursal | ✅ hecho (PR #5) |
| Datos de ejemplo de los mapeos | ✅ hecho |
| Pruebas de `Domain` (xUnit) | ✅ hecho (PR #7) |
| CI con GitHub Actions | ✅ hecho (PR #8) |
| Comando `/siguiente` para trabajar tarjeta por tarjeta | ✅ hecho |
| Generador (rediseño con catálogos y mapeos) | ⏳ pendiente; existe una versión vieja en `feature/data-generator` |
| Base `CoreBanking`, LocalStack y S3 | ⏳ pendiente |
| Ingesta y motor de conciliación | ⏳ pendiente |
| Terraform | ⏳ pendiente |
