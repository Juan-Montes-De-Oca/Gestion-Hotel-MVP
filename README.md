# Sistema de Gestión y Registro de Habitaciones de Hotel

## 1. Idea del proyecto y requerimientos base

Este proyecto es un sistema para gestionar y registrar las habitaciones de un hotel. Lo desarrollé en C# y .NET, y guarda la información en SQL Server, en una base de datos llamada `HotelDB`.

Con el sistema se pueden administrar habitaciones estándar y suites. También se calcula el subtotal de la estadía y los cargos extra según el tipo de habitación. Tambien, es posible actualizar estados o tarifas, buscar habitaciones por número o palabra clave y eliminar registros.

### Requerimientos funcionales

- **Registrar habitación:** permite agregar habitaciones estándar (`StandardRoom`) o suites (`SuiteRoom`). Cada una tiene un número único, tipo, precio por noche, días, estado, detalles y atributos propios.
- **Listar habitaciones:** muestra el catálogo completo, con el total de la estadía y las características de cada habitación.
- **Buscar habitación:** permite encontrar una habitación por su número exacto o por una palabra clave, como el tipo, el estado o algún detalle.
- **Modificar habitación:** permite cambiar el precio por noche, los días y el estado. También se puede actualizar solamente el estado.
- **Eliminar habitación:** elimina un registro existente usando el número de la habitación.

### Requerimientos técnicos y de arquitectura

- **Base de datos:** la conexión con SQL Server (`HotelDB`, tabla `Rooms`) se hace con `Microsoft.Data.SqlClient`, usando consultas parametrizadas.
- **Separación de capas:** organicé el proyecto en `Hotel.Domain` para las entidades y la POO, `Hotel.Data` para el acceso a datos y `Hotel.Application` para la lógica de negocio y la caché. También incluye los nodos `Hotel.Api` y `Hotel.Client`.
- **Arquitectura distribuida:** `Hotel.Client`, que funciona en consola, se comunica con `Hotel.Api` (ASP.NET Core) mediante HTTP/JSON. La API, a su vez, se conecta con SQL Server.
- **POO:** utilicé una clase abstracta (`Room`) y herencia con `StandardRoom` y `SuiteRoom`. También incluí constructores parametrizados y encadenados, además de sobrecarga de métodos en `Matches`, `Search` y `UpdateRoom`.
- **Optimización:** `RoomService` usa una caché en memoria con TTL de 30 segundos, que se invalida automáticamente cuando hay cambios. Además, las consultas especifican las columnas necesarias y los recursos se liberan con `using`.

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
```