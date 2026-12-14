# Sistema de Gestión de Mensajes

Aplicación de escritorio desarrollada con **C#**, **Windows Forms** y **.NET 8** para administrar registros telefónicos mediante **MongoDB Atlas**. Cada registro se identifica por un ID telefónico y puede contener varios números asociados a distintas compañías.

El proyecto demuestra la integración de una aplicación .NET con una base de datos NoSQL, el modelado de documentos con arreglos de subdocumentos y la implementación de operaciones CRUD desde una interfaz gráfica.

## Características

- Registrar un ID telefónico con un número y una compañía.
- Consultar todos los registros almacenados.
- Buscar registros por ID telefónico.
- Actualizar los detalles de un registro.
- Agregar nuevos detalles a un registro existente.
- Eliminar un documento por ID telefónico.
- Mostrar los resultados en un `DataGridView`.
- Validar el formato numérico del ID y los campos obligatorios al crear un registro.

## Tecnologías

| Componente | Tecnología |
|---|---|
| Lenguaje | C# |
| Framework | .NET 8.0 para Windows |
| Interfaz gráfica | Windows Forms |
| Base de datos | MongoDB Atlas |
| Driver | MongoDB.Driver 2.25.0 |
| Configuración | Microsoft.Extensions.Configuration 10.0.8 |
| IDE | Visual Studio 2022 |
| Control de versiones | Git y GitHub |

## Modelo de datos

La colección utilizada por defecto es `mensajes`, dentro de la base de datos `BDMensajes`.

El modelo está compuesto por dos clases:

- **Mensaje:** contiene el identificador interno de MongoDB, el campo `idtelefono` y una lista de `detalles`.
- **Detalle:** contiene `numtelefono` y `compañia`.

Un documento puede tener varios detalles asociados al mismo ID telefónico:

```json
{
  "idtelefono": 33,
  "detalles": [
    {
      "numtelefono": "8787878787",
      "compañia": "telcel"
    },
    {
      "numtelefono": "1234567890",
      "compañia": "movistar"
    }
  ]
}
```

Este es un ejemplo ilustrativo de la estructura; no corresponde a datos de producción.

## Requisitos previos

Para ejecutar el proyecto necesitas:

- Windows, ya que la aplicación utiliza Windows Forms.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- [Visual Studio 2022](https://visualstudio.microsoft.com/) con la carga de trabajo **Desarrollo de escritorio de .NET**, o bien el SDK para ejecutar los comandos desde PowerShell.
- Una cuenta de [MongoDB Atlas](https://www.mongodb.com/atlas) con un clúster disponible.
- Un usuario de base de datos de MongoDB Atlas con permisos de lectura y escritura sobre la base de datos que utilizará la aplicación.

## Configuración de MongoDB Atlas

1. Crea o selecciona un proyecto y un clúster en MongoDB Atlas.
2. En **Database Access**, crea un usuario de base de datos y asigna permisos adecuados para la base de datos `BDMensajes` (por ejemplo, lectura y escritura).
3. En **Network Access**, autoriza la dirección IP desde la que ejecutarás la aplicación. Para pruebas locales, agrega tu IP pública actual.
4. En la opción **Connect** del clúster, selecciona el método de conexión para aplicación y copia la cadena de conexión que proporciona Atlas.
5. Conserva el usuario, contraseña y cadena de conexión de forma privada.

Los nombres predeterminados configurados para la aplicación son:

| Clave | Valor |
|---|---|
| DatabaseName | `BDMensajes` |
| CollectionName | `mensajes` |

## Configuración local

El repositorio incluye `appsettings.example.json` como plantilla. La aplicación busca obligatoriamente un archivo llamado `appsettings.json` en el directorio de ejecución.

Desde PowerShell, en la carpeta raíz del proyecto, crea una copia de la plantilla:

```powershell
Copy-Item .\appsettings.example.json .\appsettings.json
```

Abre el archivo `appsettings.json` y sustituye `TU_CADENA_DE_CONEXION` por la cadena generada en MongoDB Atlas:

```json
{
  "MongoDB": {
    "ConnectionString": "PEGA_AQUI_TU_CADENA_DE_CONEXION",
    "DatabaseName": "BDMensajes",
    "CollectionName": "mensajes"
  }
}
```

No escribas la cadena real en este README ni la compartas en capturas de pantalla.

> **Seguridad:** `appsettings.json` está excluido del control de versiones mediante `.gitignore`. Mantén ese archivo únicamente en tu entorno local. No agregues credenciales al repositorio. Si alguna credencial real se publicó anteriormente, revócala o rótala en MongoDB Atlas.

## Descargar y ejecutar

Clona el repositorio:

```powershell
git clone https://github.com/RikaAndrade/Sistema-Mensajes-MongoDB.git
cd Sistema-Mensajes-MongoDB
```

Crea y completa la configuración local siguiendo el apartado anterior. Después restaura las dependencias y compila la solución:

```powershell
dotnet restore .\Mensajes.sln
dotnet build .\Mensajes.sln
```

Ejecuta la aplicación:

```powershell
dotnet run --project .\Mensajes.csproj
```

También puedes abrir `Mensajes.sln` en Visual Studio 2022, restaurar los paquetes NuGet y ejecutar el proyecto desde el IDE. Antes de iniciarlo, asegúrate de que `appsettings.json` exista y tenga una cadena de conexión válida.

## Cómo funciona cada operación

| Acción en la interfaz | Operación de MongoDB | Comportamiento |
|---|---|---|
| Añadir | `InsertOne` | Inserta un documento con un primer elemento en `detalles`. |
| Consulta | `Find(_ => true)` | Recupera todos los documentos de la colección. |
| Consulta por ID | `Find` | Recupera documentos cuyo `idtelefono` coincide con el ID ingresado. |
| Actualizar | `Update.Set` | Reemplaza el arreglo `detalles` del documento encontrado por la nueva lista capturada. |
| Nuevo detalle | `Update.Push` | Agrega un elemento al arreglo `detalles` sin sustituir los elementos anteriores. |
| Eliminar | `DeleteOne` | Elimina un documento que coincide con el ID telefónico. |

**Importante:** las acciones *Actualizar* y *Nuevo detalle* no son equivalentes. La primera reemplaza el arreglo completo; la segunda agrega un elemento. Además, el código utiliza `DeleteOne` y no define un índice único para `idtelefono`, por lo que no debe asumirse que ese campo impide documentos duplicados.

## Estructura del repositorio

```text
Sistema-Mensajes-MongoDB/
├── Models/
│   └── Mensajes.cs
├── Properties/
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Program.cs
├── Mensajes.csproj
├── Mensajes.sln
├── appsettings.example.json
└── .gitignore
```

- `Form1.cs`: interfaz principal y operaciones contra MongoDB.
- `Models/Mensajes.cs`: modelos `Mensaje` y `Detalle`, con atributos de mapeo BSON.
- `Program.cs`: punto de entrada de la aplicación Windows Forms.
- `appsettings.example.json`: plantilla para la configuración de conexión.
- `.gitignore`: excluye archivos locales y artefactos de compilación.

## Posibles mejoras

Estas mejoras no forman parte de la implementación actual; son ideas para una versión posterior:

- Separar el acceso a datos en una capa de servicio o repositorio.
- Ejecutar operaciones de MongoDB de forma asíncrona para evitar bloquear la interfaz.
- Validar el formato y la longitud de los números telefónicos.
- Permitir editar o eliminar un detalle individual.
- Definir una regla de unicidad para `idtelefono`, si corresponde al dominio del problema.
- Centralizar el manejo de errores y mejorar los mensajes de diagnóstico.

## Alcance de la demostración

Es una aplicación de escritorio para Windows, no una aplicación web. La demostración está pensada para ejecutarse localmente con una configuración propia de MongoDB Atlas; no se proporciona una instancia pública ni credenciales compartidas.

## Autor y código fuente

**Ricardo Andrade**  
[Repositorio en GitHub](https://github.com/RikaAndrade/Sistema-Mensajes-MongoDB)
