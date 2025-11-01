# ?? Estructura de la Base de Datos SQLite

## Tablas

### ?? **Users** (Usuarios)
| Columna | Tipo | Descripción |
|---------|------|-------------|
| Id | INTEGER | ID único (Primary Key) |
| Username | TEXT | Nombre de usuario (único) |
| Email | TEXT | Email (único) |
| PasswordHash | TEXT | Contraseña hasheada con BCrypt |
| Avatar | TEXT | URL del avatar |
| CreatedAt | DATETIME | Fecha de creación |

### ?? **Posts** (Publicaciones)
| Columna | Tipo | Descripción |
|---------|------|-------------|
| Id | INTEGER | ID único (Primary Key) |
| Content | TEXT | Contenido del post (max 500 chars) |
| CreatedAt | DATETIME | Fecha de creación |
| UserId | INTEGER | ID del usuario (Foreign Key) |

### ?? **Comments** (Comentarios)
| Columna | Tipo | Descripción |
|---------|------|-------------|
| Id | INTEGER | ID único (Primary Key) |
| Content | TEXT | Contenido del comentario (max 300 chars) |
| CreatedAt | DATETIME | Fecha de creación |
| UserId | INTEGER | ID del usuario (Foreign Key) |
| PostId | INTEGER | ID del post (Foreign Key) |

### ?? **Likes** (Me gusta)
| Columna | Tipo | Descripción |
|---------|------|-------------|
| Id | INTEGER | ID único (Primary Key) |
| UserId | INTEGER | ID del usuario (Foreign Key) |
| PostId | INTEGER | ID del post (Foreign Key) |
| CreatedAt | DATETIME | Fecha del like |

**Nota**: Un usuario solo puede dar 1 like por publicación (índice único en UserId + PostId)

## Relaciones

```
User (1) ??? (N) Posts
User (1) ??? (N) Comments
User (1) ??? (N) Likes
Post (1) ??? (N) Comments
Post (1) ??? (N) Likes
```

## Ver la Base de Datos

### Opción 1: SQLite Browser (Recomendado)
1. Descarga [DB Browser for SQLite](https://sqlitebrowser.org/)
2. Abre el archivo: `RedSocial.Api/redsocial.db`

### Opción 2: Desde Visual Studio
1. Instala la extensión "SQLite and SQL Server Compact Toolbox"
2. View ? Other Windows ? SQLite/SQL Server Compact Toolbox
3. Agrega la conexión a `redsocial.db`

### Opción 3: Comando SQLite
```bash
# Instala SQLite CLI primero
sqlite3 RedSocial.Api/redsocial.db

# Comandos útiles:
.tables                 # Ver todas las tablas
.schema Users          # Ver estructura de tabla Users
SELECT * FROM Users;   # Ver todos los usuarios
SELECT * FROM Posts;   # Ver todas las publicaciones
```

## Queries Útiles

### Ver usuarios con cantidad de posts:
```sql
SELECT u.Username, COUNT(p.Id) as TotalPosts
FROM Users u
LEFT JOIN Posts p ON u.Id = p.UserId
GROUP BY u.Id;
```

### Ver posts con cantidad de likes y comentarios:
```sql
SELECT 
    p.Id,
    p.Content,
    u.Username,
    (SELECT COUNT(*) FROM Likes WHERE PostId = p.Id) as Likes,
    (SELECT COUNT(*) FROM Comments WHERE PostId = p.Id) as Comments
FROM Posts p
JOIN Users u ON p.UserId = u.Id
ORDER BY p.CreatedAt DESC;
```

### Ver comentarios de un post específico:
```sql
SELECT 
    c.Content,
    u.Username,
    c.CreatedAt
FROM Comments c
JOIN Users u ON c.UserId = u.Id
WHERE c.PostId = 1
ORDER BY c.CreatedAt ASC;
```

## Resetear Base de Datos

Si quieres empezar de cero:

1. Detén la aplicación
2. Elimina el archivo: `RedSocial.Api/redsocial.db`
3. Reinicia la aplicación (se creará automáticamente)

## Backup de Base de Datos

```bash
# Copia el archivo redsocial.db
cp RedSocial.Api/redsocial.db RedSocial.Api/redsocial.backup.db

# O usa SQLite
sqlite3 RedSocial.Api/redsocial.db ".backup 'backup.db'"
```

## Migración (Para cambios en el modelo)

Si modificas los modelos en `Models/Models.cs`:

```bash
cd RedSocial.Api

# Crear migración
dotnet ef migrations add NombreMigracion

# Aplicar migración
dotnet ef database update
```

**Nota**: Para usar migraciones, necesitas instalar:
```bash
dotnet tool install --global dotnet-ef
```

## Conexión desde otras herramientas

**Connection String**:
```
Data Source=./redsocial.db
```

**Provider**: Microsoft.Data.Sqlite

---

La base de datos se encuentra en: `RedSocial.Api/redsocial.db`
