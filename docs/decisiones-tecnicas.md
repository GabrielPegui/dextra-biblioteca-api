# Decisiones técnicas

## Persistencia

Se utiliza Entity Framework Core Code First con SQL Server. Las migraciones permiten reproducir la base de datos y versionar sus cambios.

## Modelo y relaciones

- Un autor puede tener muchos libros.
- Un libro pertenece a un autor.
- Un libro puede tener muchos préstamos.
- Un préstamo corresponde a un libro.

Las claves foráneas evitan libros sin autor y se configuró eliminación en cascada desde libros hacia préstamos.

## Seguridad

La API utiliza JWT Bearer. Las credenciales se validan contra la tabla `Usuarios`, las contraseñas se almacenan como hash PBKDF2 y los roles incluidos en el token protegen las operaciones de escritura.

## Validación y SQL Injection

Los DTOs aplican validaciones de longitud, rangos y campos obligatorios. Las consultas se construyen mediante LINQ y parámetros de Entity Framework Core, sin concatenar valores recibidos del cliente en SQL.

## Optimización

Se creó un índice sobre `Prestamos.fecha_devolucion` para la consulta de préstamos no devueltos y otro sobre `Prestamos.libro_id` para las relaciones con libros. También existe un índice único sobre `Usuarios.nombre_usuario`.

Para los extras se agregaron índices compuestos sobre `Prestamos.fecha_prestamo, libro_id` y `Libros.genero, año_publicacion, autor_id`, alineados con las consultas de popularidad y filtros combinados.

Las consultas de solo lectura utilizan `AsNoTracking()`. El plan de ejecución y las estadísticas de SQL Server se revisaron durante la fase de diagnóstico.

## Extras implementados

Se implementó `GET /libros/populares`, que agrupa los préstamos de los últimos seis meses y ordena los libros por cantidad de préstamos.

También se agregaron estadísticas públicas por género y autor, además de `GET /libros/filtrar`, que acepta género, rango de años y autor como filtros opcionales. La consulta conserva composición LINQ, parámetros generados por Entity Framework Core y proyección directa a DTOs.

## Pruebas

Se eligió xUnit con Entity Framework Core InMemory para aislar las pruebas del servidor SQL. Se cubrieron casos exitosos y de validación para los endpoints solicitados.
