# ?? ideaMe - Red Social en Tiempo Real

Una aplicación de red social moderna con **actualizaciones en tiempo real** desarrollada con **C# .NET 8**, **Blazor WebAssembly**, **SignalR** y **SQLite**.

## ? Características Principales

### ?? **Tiempo Real con SignalR**
- ? Las publicaciones nuevas aparecen automáticamente en todos los navegadores
- ?? Los likes se actualizan instantáneamente sin recargar
- ?? Los comentarios se muestran en tiempo real
- ??? Las eliminaciones se reflejan inmediatamente en todos los clientes
- ?? Reconexión automática si se pierde la conexión

## ?? Estructura del Proyecto

```
redSocial/
??? RedSocial.sln                    # Solución que contiene ambos proyectos
??? start.ps1                        # Script de inicio rápido
??? RedSocial.Api/                   # Backend - Web API REST
?   ??? Controllers/                 # Controladores de la API
?   ??? Data/                        # Contexto de Entity Framework
?   ??? DTOs/                        # Data Transfer Objects
?   ??? Models/                      # Modelos de la base de datos
?   ??? Services/                    # Servicios (JWT, etc.)
?   ??? Hubs/                        # SignalR Hubs para tiempo real
?   ??? redsocial.db                 # Base de datos SQLite (se crea automáticamente)
??? RedSocial.Client/                # Frontend - Blazor WebAssembly
    ??? Pages/                       # Páginas de la aplicación
    ??? Services/                    # Servicios HTTP, autenticación y SignalR
    ??? Models/                      # Modelos del cliente
    ??? wwwroot/                     # Archivos estáticos (CSS, HTML)
```

## ?? Cómo Ejecutar la Aplicación

### **Opción 1: Script de Inicio Rápido (? Recomendado)**

```powershell
.\start.ps1
```

Este script:
- ? Inicia automáticamente el Backend en `http://localhost:5000`
- ? Inicia automáticamente el Frontend en `http://localhost:5001`
- ? Configura SignalR para actualizaciones en tiempo real
- ? Abre dos ventanas de PowerShell separadas

> **Nota:** Si aparece error de política de ejecución:
> ```powershell
> Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
> ```

### **Opción 2: Desde Visual Studio**

1. **Abre el archivo** `RedSocial.sln` en Visual Studio 2022

2. **Configura proyectos de inicio múltiples:**
   - Clic derecho en la **Solución** ? **Propiedades**
   - Selecciona **"Proyectos de inicio múltiples"**
   - Configura:
     - ? **RedSocial.Api** ? Acción: **Iniciar**
     - ? **RedSocial.Client** ? Acción: **Iniciar**
   - Clic en **Aceptar**

3. **Presiona F5** o clic en **? Iniciar**

### **Opción 3: Desde la Terminal**

#### **Terminal 1 - Backend:**
```bash
cd RedSocial.Api
dotnet restore
dotnet run
```
?? API disponible en: `http://localhost:5000`

#### **Terminal 2 - Frontend:**
```bash
cd RedSocial.Client
dotnet restore
dotnet run
```
?? Cliente disponible en: `http://localhost:5001`

## ?? Funcionalidades

### ? **Caracter características Implementadas:**

- ?? **Autenticación y Registro**
  - Sistema de login/registro con JWT
  - Contraseñas hasheadas con BCrypt
  - Almacenamiento seguro en LocalStorage
  
- ?? **Publicaciones en Tiempo Real**
  - Crear posts (máximo 500 caracteres)
  - Ver feed de publicaciones ordenadas por fecha
  - Eliminar tus propias publicaciones
  - ?? **Las publicaciones nuevas aparecen automáticamente**
  
- ?? **Interacciones Sociales en Tiempo Real**
  - Dar/quitar like a publicaciones
  - Comentar en publicaciones
  - Ver contador de likes y comentarios
  - ?? **Actualizaciones instantáneas sin recargar la página**
  - Avatares personalizados automáticos
  
- ?? **Interfaz Moderna**
  - Diseño responsive (móvil y escritorio)
  - Tema oscuro elegante con gradientes
  - Animaciones suaves
  - Indicador visual de conexión en tiempo real (?? En Vivo)
  - Indicadores de tiempo relativo ("hace 5m", "hace 2h")

## ??? Tecnologías Utilizadas

### **Backend:**
- **.NET 8.0** - Framework web
- **ASP.NET Core Web API** - API REST
- **SignalR** - Comunicación en tiempo real
- **Entity Framework Core** - ORM
- **SQLite** - Base de datos
- **JWT Bearer Authentication** - Autenticación
- **BCrypt.Net** - Hash de contraseñas
- **Swagger** - Documentación de API

### **Frontend:**
- **Blazor WebAssembly** - SPA Framework
- **C#** - Lenguaje de programación
- **SignalR Client** - Cliente para tiempo real
- **Blazored.LocalStorage** - Almacenamiento local
- **Font Awesome** - Iconos
- **CSS3** - Estilos personalizados

## ?? Base de Datos

La base de datos **SQLite** se crea automáticamente al iniciar la API por primera vez.

### **Tablas:**
- `Users` - Usuarios de la aplicación
- `Posts` - Publicaciones
- `Comments` - Comentarios en publicaciones
- `Likes` - Likes de usuarios a publicaciones

## ?? Seguridad

- ? Contraseñas hasheadas con BCrypt
- ? Autenticación con tokens JWT
- ? Validación de tokens en cada petición
- ? SignalR con autenticación JWT
- ? CORS configurado correctamente
- ? Autorización por usuario (solo puedes eliminar tus posts)

## ?? Probar las Actualizaciones en Tiempo Real

1. **Registra el primer usuario:**
   - Username: `juan`
   - Email: `juan@email.com`
   - Password: `123456`

2. **Abre otro navegador (modo incógnito) y registra otro usuario:**
   - Username: `maria`
   - Email: `maria@email.com`
   - Password: `123456`

3. **Prueba el tiempo real:**
   - ?? Crea una publicación con un usuario ? verás que aparece instantáneamente en el otro navegador
   - ?? Dale like desde un navegador ? el contador se actualiza en ambos en tiempo real
   - ?? Comenta desde un navegador ? el comentario aparece instantáneamente en el otro
   - ??? Elimina una publicación ? desaparece automáticamente de todos los navegadores

## ?? API Endpoints

### **Autenticación:**
- `POST /api/auth/register` - Registrar usuario
- `POST /api/auth/login` - Iniciar sesión

### **Publicaciones (requiere autenticación):**
- `GET /api/posts` - Obtener todas las publicaciones
- `POST /api/posts` - Crear publicación (notifica en tiempo real)
- `DELETE /api/posts/{id}` - Eliminar publicación (notifica en tiempo real)
- `POST /api/posts/{id}/like` - Dar/quitar like (notifica en tiempo real)
- `POST /api/posts/{id}/comment` - Agregar comentario (notifica en tiempo real)

### **SignalR Hub:**
- `/hubs/posts` - Hub de SignalR para actualizaciones en tiempo real

## ?? Solución de Problemas

### **Error: Puerto en uso**
```bash
# Cambia el puerto en launchSettings.json de cada proyecto
```

### **Error: Política de Ejecución de PowerShell**
```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```

### **Error: CORS**
Verifica que el backend esté en `http://localhost:5000` y el frontend esté configurado para esa URL en `Program.cs`.

### **Error: SignalR no conecta**
1. Verifica que el backend esté ejecutándose
2. Revisa la consola del navegador (F12) para ver mensajes de SignalR
3. Asegúrate de que el token JWT sea válido

### **Error: Base de datos**
Elimina el archivo `redsocial.db` y reinicia la API para recrear la base de datos.

## ?? Paquetes NuGet Instalados

### **Backend (RedSocial.Api):**
- Microsoft.EntityFrameworkCore.Sqlite (8.0.0)
- Microsoft.EntityFrameworkCore.Design (8.0.0)
- Microsoft.AspNetCore.Authentication.JwtBearer (8.0.0)
- System.IdentityModel.Tokens.Jwt (8.0.0)
- BCrypt.Net-Next (4.0.3)
- Swashbuckle.AspNetCore (6.5.0)

### **Frontend (RedSocial.Client):**
- Microsoft.AspNetCore.Components.WebAssembly (8.0.0)
- Microsoft.AspNetCore.Components.WebAssembly.DevServer (8.0.0)
- **Microsoft.AspNetCore.SignalR.Client (8.0.0)** ? Nuevo
- Microsoft.AspNetCore.Components.Authorization (8.0.0)
- Blazored.LocalStorage (4.4.0)
- System.Net.Http.Json (8.0.0)

## ?? Personalización

### **Cambiar colores:**
Edita las variables CSS en `RedSocial.Client/wwwroot/css/app.css`:
```css
:root {
    --primary-color: #6366f1;
    --secondary-color: #8b5cf6;
    /* ... más colores ... */
}
```

### **Cambiar puerto:**
Edita `Properties/launchSettings.json` en cada proyecto.

## ????? Desarrollo

### **Arquitectura SignalR:**

1. **Hub (Backend):** `RedSocial.Api/Hubs/PostHub.cs`
   - Gestiona las conexiones WebSocket
   - Envía notificaciones a todos los clientes conectados

2. **Service (Frontend):** `RedSocial.Client/Services/SignalRService.cs`
   - Se conecta al Hub con autenticación JWT
   - Escucha eventos y notifica a los componentes

3. **Componente (Frontend):** `RedSocial.Client/Pages/Home.razor`
   - Se suscribe a eventos de SignalR
   - Actualiza la UI automáticamente

### **Para agregar nuevas funcionalidades en tiempo real:**

1. Agrega un nuevo método en `PostHub.cs`
2. Emite el evento desde el controlador
3. Escucha el evento en `SignalRService.cs`
4. Maneja la actualización en el componente

## ?? Licencia

Proyecto educativo - Libre uso

## ?? Contribuciones

¡Las contribuciones son bienvenidas! Siéntete libre de hacer un fork y mejorar la aplicación.

---

**¡Disfruta de tu red social en tiempo real!** ???

**ideaMe** - Donde tus ideas cobran vida instantáneamente ??
