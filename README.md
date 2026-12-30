# Sistema de Ventas

Prototipo académico de una aplicación de escritorio para un sistema de ventas. Está hecho con C#, Windows Forms y .NET Framework 4.7.2.

La demo presenta el menú principal y la navegación prevista para usuarios, mantenimiento, compras, ventas, clientes, proveedores y reportes. Los módulos todavía son elementos de interfaz. El proyecto incluye modelos de dominio para productos, proveedores, clientes y transacciones.

## Probar la demo en Windows

1. Instala Visual Studio con la carga **Desarrollo de escritorio de .NET** y el paquete de destino de **.NET Framework 4.7.2**.
2. Abre [SistemaVentas.sln](SistemaVentas-main/SistemaVentas.sln) y restaura los paquetes NuGet. La interfaz usa FontAwesome.Sharp 6.6.0.
3. Selecciona `CapaPresentacion` como proyecto de inicio y presiona **F5**. En la primera pantalla, selecciona **Abrir demo**.

Desde la consola de desarrollador de Visual Studio también puedes compilar desde la raíz del repositorio.

```powershell
MSBuild.exe SistemaVentas-main/SistemaVentas.sln -restore -p:RestorePackagesConfig=true -p:Configuration=Release
```

## Estructura de la solución

| Proyecto | Contenido |
|---|---|
| `CapaPresentacion` | Formularios de entrada y menú principal. |
| `CapaEntidad` | Modelos de productos, clientes, proveedores, usuarios, compras y ventas. |
| `CapaNegocio` | Base para implementar las reglas del negocio. |
| `CapaDatos` | Configuración inicial para una conexión a SQL Server. |

## Estado del proyecto

La demo se puede abrir sin credenciales ni base de datos. Quedan pendientes la autenticación, el esquema SQL, los formularios de mantenimiento y el registro de transacciones. La solución conserva la estructura por capas para incorporar esas funciones.
