# Dextra Biblioteca API

API REST en .NET para gestionar autores, libros y préstamos de una biblioteca.

## Funcionalidades

- Consultas de libros anteriores a 2000 y préstamos no devueltos.
- Extras: libros populares de los últimos seis meses, estadísticas por género/autor y filtros combinados.
- Creación de libros con validación de autor.
- Actualización y eliminación de préstamos.
- Autenticación JWT con roles `admin` y `user`.
- Swagger UI interactivo.
- Pruebas unitarias con xUnit y Entity Framework Core InMemory.

## Arquitectura

La solución utiliza una arquitectura limpia simplificada dentro de un monolito modular:

- `Domain/Entities`: entidades `Autor`, `Libro`, `Prestamo` y `Usuario`.
- `Application/DTOs`: modelos de entrada y salida.
- `Application/Interfaces`: contratos de los servicios.
- `Application/Services`: reglas de negocio y consultas.
- `Infrastructure/Data`: contexto, relaciones, semillas y migraciones.
- `Infrastructure/Security`: hash seguro de contraseñas.
- `Controllers`: endpoints HTTP.
- `tests/BibliotecaApi.Tests`: pruebas unitarias aisladas.

## Tecnologías

- .NET 10 y ASP.NET Core Web API
- Entity Framework Core Code First
- SQL Server
- JWT Bearer
- Swagger UI con Swashbuckle
- xUnit

## Requisitos

- .NET SDK 10.
- SQL Server con autenticación de Windows.
- Herramientas de Entity Framework Core:

```powershell
dotnet tool install --global dotnet-ef
```

## Configuración y ejecución

Revisa `src/BibliotecaApi/appsettings.json` y ajusta `DefaultConnection` según la instancia local de SQL Server. La configuración usa autenticación de Windows y no guarda credenciales reales en el repositorio.

Desde la raíz del repositorio:

```powershell
dotnet restore
dotnet ef database update --project .\src\BibliotecaApi --startup-project .\src\BibliotecaApi
dotnet run --project .\src\BibliotecaApi --urls "http://127.0.0.1:5055"
```

Swagger UI queda disponible en `http://127.0.0.1:5055/` y también en `http://127.0.0.1:5055/swagger`.

## Usuarios de demostración

La migración crea usuarios locales para demostrar roles:

| Usuario | Clave | Rol |
|---|---|---|
| `admin` | `admin123` | `admin` |
| `usuario` | `usuario123` | `user` |

Son credenciales de demostración local. En producción deben reemplazarse por un proveedor de identidad y secretos administrados.

Para obtener un token, usa `POST /auth/token`:

```json
{
  "usuario": "admin",
  "clave": "admin123"
}
```

En Swagger, pulsa `Authorize` y escribe `Bearer {token}`.

## Endpoints

| Método | Ruta | Acceso |
|---|---|---|
| GET | `/libros/antes-de-2000` | Público |
| GET | `/libros/populares` | Público; extra |
| GET | `/libros/estadisticas/genero` | Público; extra |
| GET | `/libros/estadisticas/autor` | Público; extra |
| GET | `/libros/filtrar` | Público; extra |
| GET | `/libros/{id}` | Público |
| POST | `/libros` | Rol `admin` |
| GET | `/prestamos/no-devueltos` | Público |
| PUT | `/prestamos/{id}` | Roles `admin` o `user` |
| DELETE | `/prestamos/{id}` | Rol `admin` |
| POST | `/auth/token` | Público |

La API maneja respuestas `200`, `201`, `400`, `401`, `403` y `404` según el resultado de la operación.

## Pruebas

```powershell
dotnet test .\tests\BibliotecaApi.Tests\BibliotecaApi.Tests.csproj
```

La suite contiene 8 pruebas y cubre la consulta de libros anteriores a 2000, los libros populares de los últimos seis meses, los filtros combinados, las estadísticas por género y autor, la creación con autor existente, la validación del DTO y el rechazo de un autor inexistente. Se ejecutan sobre una base InMemory aislada.

Ejemplos de filtros:

```text
GET /libros/filtrar?genero=Aventura&anioDesde=1900&anioHasta=2000&autorId=1
```

## Seguridad y calidad

- Las contraseñas se almacenan mediante PBKDF2 y se comparan con tiempo constante.
- Las operaciones de escritura requieren JWT y roles.
- Los DTOs validan entradas mediante Data Annotations.
- Entity Framework Core genera consultas parametrizadas, evitando concatenación de SQL.
- Las lecturas usan `AsNoTracking()` cuando no necesitan modificar entidades.
- Existen índices para préstamos no devueltos, relaciones con libros y unicidad de usuarios.
- Los extras incorporan índices compuestos para préstamos recientes y filtros combinados de libros.

## Evidencias

La carpeta `evidencias/` contiene capturas y videos organizados por fase. El checklist se encuentra en `CONTROL_EVIDENCIAS.md`.
