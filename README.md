## 🔗 Enlace Final

- **URL de la Aplicación:** [https://leandrodho.github.io/ex1-cine-ticket-system-hurtado/](https://leandrodho.github.io/ex1-cine-ticket-system-hurtado/)

# CineTicket System

Sistema de venta de boletos de cine construido con arquitectura en capas y enfoque en buenas practicas de diseno de software.

El backend esta desarrollado en .NET y organiza la solucion en:

- `CineTicket.Domain`: entidades y contratos del dominio.
- `CineTicket.Application`: logica de negocio (casos de uso).
- `CineTicket.Infrastructure`: persistencia con Entity Framework Core.
- `CineTicket.API`: endpoints REST para consumo desde el frontend.

El sistema permite:

- Consultar la cartelera de peliculas.
- Filtrar funciones por fecha.
- Consultar asientos por funcion.
- Comprar entradas validando disponibilidad de asientos.

## Aplicación de Principios SOLID

### S (Single Responsibility)
Las entidades del dominio (`Movie`, `Showtime`, `Seat`, `User`, `Ticket`) se mantienen separadas de la logica de persistencia. Cada entidad representa datos y relaciones del negocio, mientras que el acceso a base de datos vive en repositorios dentro de Infrastructure.

### O (Open/Closed)
El sistema usa interfaces para los repositorios y servicios, lo que permite crear nuevas implementaciones (por ejemplo, otro motor de base de datos o repositorios en memoria para testing) sin modificar el codigo consumidor existente.

### L (Liskov Substitution)
Los repositorios concretos implementan interfaces definidas en el dominio. Cualquier implementacion que respete esos contratos puede sustituir a otra sin romper el comportamiento esperado por la capa de aplicacion.

### I (Interface Segregation)
Se definieron interfaces especificas para cada repositorio (`IMovieRepository`, `IShowtimeRepository`, `ISeatRepository`, `IUserRepository`, `ITicketRepository`) evitando contratos monoliticos y permitiendo que cada componente dependa solo de lo necesario.

### D (Dependency Inversion)
El backend utiliza Inyeccion de Dependencias en `Program.cs`: se registran `DbContext`, repositorios e `IBookingService`, y los controladores/servicios reciben abstracciones por constructor en lugar de depender de implementaciones concretas.

## Ejecución básica del backend

1. Asegurate de tener .NET SDK instalado.
2. Configura la cadena de conexion en `backend/CineTicket.API/appsettings.json` (`ConnectionStrings:DefaultConnection`).
3. Ejecuta la API:

```bash
cd backend/CineTicket.API
dotnet build
dotnet run
```

Endpoints principales:

- `GET /api/movies`
- `GET /api/showtimes?date=YYYY-MM-DD`
- `GET /api/showtimes/{id}/seats`
- `POST /api/tickets/purchase`
