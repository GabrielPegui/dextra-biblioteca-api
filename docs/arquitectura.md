# Arquitectura de la API

La API se implementa como un monolito modular con una arquitectura limpia simplificada. Las responsabilidades se separan para que el dominio y las reglas de negocio no dependan directamente de los controladores HTTP.

## Capas

- **Domain:** entidades de negocio y relaciones.
- **Application:** DTOs, interfaces y servicios con las reglas de negocio.
- **Infrastructure:** Entity Framework Core, SQL Server, migraciones y seguridad de contraseñas.
- **API:** controladores, autenticación JWT, autorización por roles y Swagger.

## Flujo de una petición

El controlador recibe y valida la petición, delega la operación a una interfaz de servicio y el servicio consulta o modifica el contexto de datos. El controlador transforma el resultado en una respuesta HTTP explícita.

## Decisiones de alcance

No se incorporaron CQRS, Mediator ni una separación en múltiples servicios porque no aportan valor proporcional al tamaño de esta prueba. La solución mantiene una estructura preparada para crecer sin añadir complejidad innecesaria.
