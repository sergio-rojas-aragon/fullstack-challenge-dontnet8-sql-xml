# Fullstack Challenge: .NET 8 API + SQL Merge + XML Data Handling

Este proyecto es una demostración técnica de una arquitectura en capas (N-Tier) diseñada para gestionar la división política administrativa de Chile (Regiones y Comunas). El desafío principal radica en la integración de lógica de negocio persistida 100% en **Stored Procedures** y el manejo de datos semi-estructurados mediante **XML** dentro de SQL Server.

---

## Tecnologías y Stack Técnico

- **Backend:** .NET 8 (Web API)
- **Frontend:** Blazor / MVC (Integración con servicios REST)
- **Base de Datos:** SQL Server 2019+
- **ORM:** Entity Framework Core (Database-First para ejecución de SPs)
- **Logging:** Serilog v4.3.0
- **Herramientas:** Docker Support, Middleware personalizado, Exception Handling.

Desarrollado en Visual Studio 2022

---

## Arquitectura de la Solución

La solución se divide en tres proyectos principales para garantizar la separación de responsabilidades:

1.  **GeoData.Data (Class Library):** Capa de acceso a datos que encapsula la comunicación con SQL Server.
2.  **GeoData.API (Web API):** Expone los endpoints REST y gestiona la lógica de servicios, validaciones y control de errores global.
3.  **GeoData.Web (Blazor/MVC):** Interfaz de usuario que consume la API, permitiendo la visualización y edición de datos.

---

## Características Destacadas (Bonus)

### 1. Manejo de Datos Híbridos (SQL + XML)
La información de **Superficie, Población y Densidad** se almacena en un campo de tipo `XML` en la tabla `Comuna`. La aplicación procesa este XML tanto en lectura como en escritura mediante T-SQL.

### 2. Persistencia Avanzada con SQL MERGE
Para la actualización de comunas, se implementó la instrucción `MERGE`. Esto permite sincronizar los datos de entrada con la tabla existente en una sola operación atómica, mejorando el rendimiento y la consistencia.

### 3. Middleware de Control de Excepciones
Se desarrolló un `ExceptionHandleMiddleware` que captura excepciones de tipo `SqlException` y errores generales, devolviendo una respuesta JSON estandarizada y registrando el detalle en los logs vía **Serilog**.

### 4. Ejecución 100% vía Stored Procedures
Cumpliendo con requisitos de alta seguridad y rendimiento, no se utiliza SQL embebido. Toda la interacción con los datos se realiza mediante procedimientos almacenados parametrizados.

---

## Estructura del Repositorio

- `/src`: Código fuente de los proyectos .NET.
- `/database`: Lo requerido para levantar la base de datos. `docker-compose.yml` para Sql Server y los scripts de base de datos organizados por orden de ejecución.

---

## Instalación y Uso

1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/TU_USUARIO/Fullstack-Challenge-DotNet8-SQL.git](https://github.com/TU_USUARIO/Fullstack-Challenge-DotNet8-SQL.git)
   ```

2. Levantar la infraestructura (requiere Docker):

docker-compose up -d

3. La API estará disponible en `http://localhost:5000` y el cliente Web en `http://localhost:5001`.