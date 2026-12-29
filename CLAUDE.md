# ProyectoConciliacion

Motor de conciliación financiera en .NET 10. Es un proyecto de portafolio: sirve para aprender y para mostrarlo en entrevistas.

Las reglas de negocio, los sistemas y el estado de cada pieza están en `docs/PROJECT_CONTEXT.md`. Léelo antes de planear un cambio y actualízalo si el cambio lo deja desfasado.

## Confidencialidad

- Solo datos sintéticos, generados con Bogus o inventados.
- Los sistemas se llaman `Core`, `ERP` y `Cards`. Nunca uses nombres, estructuras, reglas ni código de un empleador anterior.

## Forma de trabajo

1. Explica la siguiente pieza en palabras sencillas: qué se hará, por qué y cómo se comprobará.
2. Espera el OK. Después escribe solo esa pieza.
3. Trabaja en una rama `feature/...` creada desde `master` actualizado. No hay rama `dev`.
4. Compila y corre las pruebas antes del commit.
5. Abre un PR a `master` y haz el merge cuando el CI pase.

Las tarjetas pendientes están en Jira (proyecto `SCRUM`, etiqueta `plan`). El comando `/siguiente` hace este ciclo con la primera de la lista.

Conversa en español. El código, los commits y los PR van en inglés.

Cada herramienta nueva debe resolver un problema real del proyecto y poder justificarse en una entrevista.

## Arquitectura

Clean Architecture. Las dependencias apuntan hacia `Domain`:

- `Domain`: entidades y reglas. No referencia otros proyectos ni paquetes.
- `Application`: los pasos de cada operación. No conoce SQL, archivos ni AWS.
- `Infrastructure`: EF Core, SQL Server y las demás tecnologías externas.
- `Api`: endpoints y arranque.

## Reglas de código

- Una regla de datos se protege en la base de datos (índice, llave o `CHECK`). Si además se valida en `Domain`, ambas deben comportarse igual.
- Toda regla nueva en `Domain` lleva su prueba en `tests/`.
- Los cambios de esquema van en una migración nueva. No edites una que ya esté en `master`.
- Los warnings rompen el CI.
- CsvHelper se queda en la versión 33.1.0: la 34 cambia la API.

## Comandos

```powershell
dotnet build -warnaserror          # compilar igual que el CI
dotnet test                        # pruebas; no necesitan Docker
docker compose up -d --wait        # SQL Server en localhost,14333
dotnet tool restore                # instala dotnet-ef (una sola vez)
dotnet ef database update -p src/ProyectoConciliacion.Infrastructure -s src/ProyectoConciliacion.Api
dotnet ef migrations add <Nombre> -p src/ProyectoConciliacion.Infrastructure -s src/ProyectoConciliacion.Api
dotnet run --project src/ProyectoConciliacion.Api
```

`database update` también carga los datos de ejemplo. Compila antes de generar un script de una migración nueva: con `--no-build` puede salir vacío.
