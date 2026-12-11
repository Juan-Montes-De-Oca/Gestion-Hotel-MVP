# StayCore — Sistema de Gestión y Registro de Habitaciones de Hotel (MVP)

## 1. Idea del proyecto y requerimientos base

Este proyecto es un sistema distribuido para gestionar y registrar las habitaciones de un hotel, desarrollado en **C# / .NET** con persistencia en **SQL Server** (`HotelDB`). Permite administrar habitaciones estándar y suites, calcular el subtotal de la estadía y los cargos extra según el tipo de habitación, actualizar estados o tarifas, buscar habitaciones por número o palabra clave y eliminar registros, ofreciendo tanto una interfaz gráfica de escritorio (**WinForms**) como una interfaz de consola.

### Requerimientos funcionales

- **Registrar habitación:** permite dar de alta habitaciones estándar (`StandardRoom`) o suites (`SuiteRoom`) con número único, tipo, precio por noche, días, estado, detalles y atributos específicos (piso y cantidad de camas para estándar; jacuzzi y balcón para suite).
- **Listar habitaciones:** muestra el catálogo completo desde SQL Server con el subtotal, cargos extra, total de estadía y características de cada habitación.
- **Buscar habitación:** permite localizar habitaciones por su número exacto o por palabra clave (tipo, estado o detalle).
- **Modificar habitación:** permite actualizar precio por noche, días y estado, o cambiar únicamente el estado.
- **Eliminar habitación:** elimina un registro existente mediante el número de habitación.

### Requerimientos técnicos y de arquitectura

- **Base de datos:** conexión a SQL Server (`HotelDB`, tabla `Rooms`) mediante `Microsoft.Data.SqlClient` utilizando consultas SQL parametrizadas.
- **Separación de capas:**
  - `Hotel.Domain`: entidades, reglas de negocio base y contratos de POO.
  - `Hotel.Data`: acceso a datos y repositorio sobre SQL Server.
  - `Hotel.Application`: lógica de negocio, validaciones, sobrecargas y gestión de caché.
- **Arquitectura distribuida:**
  - `Hotel.Api`: servicio REST en ASP.NET Core (`http://localhost:5055`) que expone los endpoints HTTP/JSON y se comunica con SQL Server.
  - `Hotel.WinForms`: cliente gráfico de escritorio en Windows Forms que consume `Hotel.Api` vía `HttpClient`.
  - `Hotel.Client`: cliente alternativo en consola que consume la misma API REST.
- **Programación Orientada a Objetos (POO):**
  - Clase abstracta (`Room`) con métodos abstractos (`CalculateExtraCharge()`, `GetFeatures()`).
  - Herencia y polimorfismo (`StandardRoom`, `SuiteRoom`).
  - Constructores por defecto y parametrizados encadenados (`: base(...)`).
  - Sobrecarga de métodos (`Matches`, `Search`, `UpdateRoom`).
- **Optimización:** caché en memoria con TTL de 30 segundos e invalidación automática al registrar, modificar o eliminar datos en `RoomService`; consultas SQL con columnas explícitas y liberación de recursos mediante `using`.

## 2. Diseño preliminar (diagrama de clases)

```mermaid
classDiagram
    class Room {
        <<abstract>>
        +int Id
        +int Number
        +string Type
        +decimal PricePerNight
        +int Days
        +string Status
        +string Details
        +CalculateExtraCharge()* decimal
        +GetFeatures()* string
        +CalculateTotal() decimal
        +Matches(int roomNumber) bool
        +Matches(string keyword) bool
    }
    class StandardRoom {
        +int FloorLevel
        +int BedCount
        +CalculateExtraCharge() decimal
        +GetFeatures() string
    }
    class SuiteRoom {
        +bool HasJacuzzi
        +bool HasBalcony
        +CalculateExtraCharge() decimal
        +GetFeatures() string
    }
    Room <|-- StandardRoom
    Room <|-- SuiteRoom
