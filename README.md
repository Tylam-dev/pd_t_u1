# Ambiensa S.A – CRUD de Proyectos de vivienda (ORM con Entity Framework Core)

Aplicación web **Blazor (.NET 8, Interactive Server)** en un **solo proyecto**: la interfaz (componentes Razor) y el backend (servicio + Entity Framework Core + SQLite) conviven en el mismo proyecto. Fue creada para la **Tarea 1 de Persistencia de Datos (Unidad 1: Asociación objeto-relacional)**.

Empresa: Ambiensa S.A – gestor inmobiliario (https://www.ambiensa.com/).

## Funcionalidades (CRUD)

| Operación | Qué hace | Código EF Core |
|---|---|---|
| Crear | Registra un proyecto inmobiliario | `db.Proyectos.Add(...)` + `SaveChangesAsync()` → `INSERT` |
| Leer | Lista los proyectos | `db.Proyectos.ToListAsync()` → `SELECT` |
| Actualizar | Modifica nombre, ubicación, fecha de apertura de ventas y villas disponibles | `FindAsync` + cambiar propiedades + `SaveChangesAsync()` → `UPDATE` |
| Eliminar | Quita un proyecto | `db.Proyectos.Remove(...)` + `SaveChangesAsync()` → `DELETE` |

## 1. Requisitos

- **.NET SDK 8.0** (o superior). El SDK incluye el compilador y el comando `dotnet`.
- **Git** (solo si va a clonar el repositorio).
- **Conexión a internet** la primera vez, para que `dotnet` descargue el paquete NuGet `Microsoft.EntityFrameworkCore.Sqlite`.
- **No** necesita instalar ninguna base de datos: SQLite crea el archivo `ambiensa.db` automáticamente.

## 2. Instalar el SDK de .NET 8

Primero compruebe si ya lo tiene:

```bash
dotnet --version
```

Si muestra `8.x.x` (o mayor), salte al paso 3. Si el comando no existe, instálelo según su sistema operativo.

### macOS

Con Homebrew:

```bash
brew install --cask dotnet-sdk@8
```

Alternativa: descargar el instalador `.pkg` desde https://dotnet.microsoft.com/download/dotnet/8.0 (elegir "SDK", macOS Arm64 o x64 según el equipo).

### Windows

En PowerShell o CMD:

```powershell
winget install Microsoft.DotNet.SDK.8
```

Alternativa: descargar el instalador `.exe` desde https://dotnet.microsoft.com/download/dotnet/8.0.

### Linux (Ubuntu / Debian)

```bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-8.0
```

Si su distribución no tiene el paquete, use el script oficial:

```bash
curl -sSL https://dot.net/v1/dotnet-install.sh -o dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh --channel 8.0
export PATH="$HOME/.dotnet:$PATH"
```

### Verificar la instalación

Cierre y vuelva a abrir la terminal y ejecute:

```bash
dotnet --version     # debe mostrar 8.x.x
dotnet --list-sdks   # debe listar un SDK 8.0.xxx
```

## 3. Obtener el proyecto

Si lo recibe como repositorio de GitHub:

```bash
git clone <URL-DEL-REPOSITORIO>
cd <carpeta-del-repositorio>
```

Si lo recibe como carpeta o `.zip`, descomprímalo y entre a la carpeta que contiene el archivo `AmbiensaProyectos.csproj`.

## 4. Ejecutar el proyecto

Desde esa carpeta:

```bash
dotnet restore    # descarga los paquetes NuGet (opcional: dotnet run lo hace solo)
dotnet run
```

Cuando en la terminal aparezca `Now listening on: http://localhost:5080`, abra en el navegador:

**http://localhost:5080**

Para detener la aplicación, presione `Ctrl + C` en la terminal.

## 5. Usar la aplicación

1. **Crear:** llene el formulario (nombre, ubicación, fecha de apertura de ventas, villas disponibles) y presione **Crear**.
2. **Leer:** la tabla inferior muestra todos los proyectos registrados.
3. **Actualizar:** presione **Editar** en una fila, cambie los datos y presione **Guardar cambios**.
4. **Eliminar:** presione **Eliminar** en la fila del proyecto.

## 6. Ver el SQL generado por el ORM

En la terminal donde corre `dotnet run` se imprimen las sentencias SQL que EF Core genera (`INSERT`, `SELECT`, `UPDATE`, `DELETE`) cada vez que se usa la página. Así se comprueba qué hace el ORM por debajo de `SaveChangesAsync()`.

## 7. Solución de problemas

| Problema | Solución |
|---|---|
| `dotnet: command not found` | El SDK no está instalado o la terminal no se reinició. Repita el paso 2. |
| El puerto 5080 ya está en uso | Cierre el otro programa, o ejecute `dotnet run --urls http://localhost:5090` y abra ese puerto. |
| Error al restaurar paquetes (NuGet) | Verifique la conexión a internet o el proxy; luego `dotnet restore`. |
| Tengo otro SDK instalado (por ejemplo .NET 9 o 10) | Instale también el SDK 8.0 con el paso 2; pueden convivir. |
| Quiero empezar con la base de datos vacía | Detenga la aplicación y borre `ambiensa.db` (y `ambiensa.db-shm` / `ambiensa.db-wal` si existen); se crea de nuevo al iniciar. |

## Estructura

```
├── Program.cs                      Configuración, EF Core y arranque
├── appsettings.json                Cadena de conexión (SQLite)
├── Models/ProyectoVivienda.cs      Entidad (se mapea a la tabla Proyectos)
├── Data/AppDbContext.cs            DbContext con DbSet<ProyectoVivienda>
├── Services/ProyectoService.cs     CRUD con EF Core (backend)
├── Components/
│   ├── App.razor, Routes.razor
│   ├── Layout/MainLayout.razor
│   └── Pages/Proyectos.razor       Formulario + tabla (UI)
└── capturas/                       Capturas de pantalla para la tarea
```

## Autor

Tyrone Elam Vera Castro – Persistencia de Datos, Unidad 1.
