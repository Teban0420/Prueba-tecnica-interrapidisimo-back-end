
Proyecto base en **.NET** siguiendo los principios de **Clean Architecture**

# Estructura del proyecto

La solución está organizada en capas, separando responsabilidades:

- **ArgBase.API**  
  Contiene la API REST, controladores y configuración de inicio.

- **ArgBase.Application**  
  Casos de uso, lógica de aplicación, DTOs y validaciones.

- **ArgBase.Domain**  
  Entidades, value objects y reglas de negocio puras.

- **ArgBase.Infrastructure**  
  Acceso a datos, implementaciones de repositorios y servicios externos.

# Tecnologías utilizadas

- .NET
- ASP.NET Core
- Entity Framework Core
- Clean Architecture

# ejecutar el proyecto

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/Teban0420/Prueba-tecnica-interrapidisimo-back-end
