# ?? API Endpoints - Documentación

## Base URL
```
http://localhost:5000/api
```

## ?? Autenticación

### Registrar Usuario
**POST** `/auth/register`

**Request Body:**
```json
{
  "username": "juan",
  "email": "juan@email.com",
  "password": "123456"
}
```

**Response:** `200 OK`
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "username": "juan",
    "email": "juan@email.com",
    "avatar": "https://ui-avatars.com/api/?name=juan&background=random",
    "createdAt": "2025-01-11T10:00:00Z"
  }
}
```

**Errores:**
- `400 Bad Request` - Usuario o email ya existe

---

### Iniciar Sesión
**POST** `/auth/login`

**Request Body:**
```json
{
  "username": "juan",
  "password": "123456"
}
```

**Response:** `200 OK`
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "user": {
    "id": 1,
    "username": "juan",
    "email": "juan@email.com",
    "avatar": "https://ui-avatars.com/api/?name=juan&background=random",
    "createdAt": "2025-01-11T10:00:00Z"
  }
}
```

**Errores:**
- `401 Unauthorized` - Usuario o contraseña incorrectos

---

## ?? Publicaciones

> **Nota:** Todos los endpoints de publicaciones requieren autenticación (Header: `Authorization: Bearer {token}`)

### Obtener Todas las Publicaciones
**GET** `/posts`

**Headers:**
```
Authorization: Bearer {tu_token_jwt}
```

**Response:** `200 OK`
```json
[
  {
    "id": 1,
    "content": "¡Mi primera publicación en la red social!",
    "createdAt": "2025-01-11T10:30:00Z",
    "user": {
      "id": 1,
      "username": "juan",
      "email": "juan@email.com",
      "avatar": "https://ui-avatars.com/api/?name=juan&background=random",
      "createdAt": "2025-01-11T10:00:00Z"
    },
    "likesCount": 5,
    "commentsCount": 2,
    "isLikedByCurrentUser": true,
    "comments": [
      {
        "id": 1,
        "content": "¡Excelente post!",
        "createdAt": "2025-01-11T10:35:00Z",
        "user": {
          "id": 2,
          "username": "maria",
          "email": "maria@email.com",
          "avatar": "https://ui-avatars.com/api/?name=maria&background=random",
          "createdAt": "2025-01-11T09:00:00Z"
        }
      }
    ]
  }
]
```

---

### Crear Publicación
**POST** `/posts`

**Headers:**
```
Authorization: Bearer {tu_token_jwt}
Content-Type: application/json
```

**Request Body:**
```json
{
  "content": "¡Hola mundo! Esta es mi nueva publicación."
}
```

**Response:** `200 OK`
```json
{
  "id": 2,
  "content": "¡Hola mundo! Esta es mi nueva publicación.",
  "createdAt": "2025-01-11T11:00:00Z",
  "user": {
    "id": 1,
    "username": "juan",
    "email": "juan@email.com",
    "avatar": "https://ui-avatars.com/api/?name=juan&background=random",
    "createdAt": "2025-01-11T10:00:00Z"
  },
  "likesCount": 0,
  "commentsCount": 0,
  "isLikedByCurrentUser": false,
  "comments": []
}
```

**Validaciones:**
- Máximo 500 caracteres
- Contenido no puede estar vacío

---

### Dar/Quitar Like
**POST** `/posts/{postId}/like`

**Headers:**
```
Authorization: Bearer {tu_token_jwt}
```

**Ejemplo:**
```
POST /api/posts/1/like
```

**Response:** `200 OK`

**Comportamiento:**
- Si el usuario NO ha dado like ? Se agrega el like
- Si el usuario YA dio like ? Se quita el like (toggle)

---

### Agregar Comentario
**POST** `/posts/{postId}/comment`

**Headers:**
```
Authorization: Bearer {tu_token_jwt}
Content-Type: application/json
```

**Request Body:**
```json
{
  "content": "¡Excelente publicación!",
  "postId": 1
}
```

**Response:** `200 OK`
```json
{
  "id": 3,
  "content": "¡Excelente publicación!",
  "createdAt": "2025-01-11T11:15:00Z",
  "user": {
    "id": 1,
    "username": "juan",
    "email": "juan@email.com",
    "avatar": "https://ui-avatars.com/api/?name=juan&background=random",
    "createdAt": "2025-01-11T10:00:00Z"
  }
}
```

**Validaciones:**
- Máximo 300 caracteres
- Contenido no puede estar vacío
- El post debe existir

---

### Eliminar Publicación
**DELETE** `/posts/{postId}`

**Headers:**
```
Authorization: Bearer {tu_token_jwt}
```

**Ejemplo:**
```
DELETE /api/posts/1
```

**Response:** `200 OK`

**Restricciones:**
- Solo puedes eliminar tus propias publicaciones
- Si intentas eliminar un post de otro usuario ? `404 Not Found`

---

## ?? Autenticación JWT

### Obtener Token
El token se obtiene al hacer login o registro exitoso.

### Usar Token
Incluye el token en el header de cada petición:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Duración del Token
- **7 días** de validez
- Después debes hacer login nuevamente

### Información en el Token
El token contiene:
- `UserId` - ID del usuario
- `Username` - Nombre de usuario

---

## ?? Códigos de Estado HTTP

| Código | Descripción |
|--------|-------------|
| 200 OK | Petición exitosa |
| 400 Bad Request | Datos inválidos |
| 401 Unauthorized | No autenticado o token inválido |
| 404 Not Found | Recurso no encontrado |
| 500 Internal Server Error | Error del servidor |

---

## ?? Probar la API

### Con Swagger (Recomendado)
1. Inicia el backend
2. Ve a: http://localhost:5000/swagger
3. Haz clic en "Authorize"
4. Ingresa: `Bearer {tu_token}`
5. Prueba los endpoints

### Con Postman
1. Crea una nueva colección "Red Social"
2. Agrega los endpoints
3. En Headers agrega:
   - `Authorization: Bearer {token}`
   - `Content-Type: application/json`

### Con cURL
```bash
# Login
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"juan","password":"123456"}'

# Obtener posts (reemplaza {TOKEN})
curl -X GET http://localhost:5000/api/posts \
  -H "Authorization: Bearer {TOKEN}"

# Crear post
curl -X POST http://localhost:5000/api/posts \
  -H "Authorization: Bearer {TOKEN}" \
  -H "Content-Type: application/json" \
  -d '{"content":"Mi nuevo post desde cURL"}'
```

---

## ?? Configuración

### Cambiar Puerto
Edita `RedSocial.Api/Properties/launchSettings.json`:
```json
{
  "applicationUrl": "http://localhost:5000"
}
```

### Cambiar JWT Secret
Edita `RedSocial.Api/appsettings.json`:
```json
{
  "Jwt": {
    "Key": "TuNuevaClaveSecretaMuySegura"
  }
}
```

### Cambiar Base de Datos
Edita `RedSocial.Api/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=mi_base_datos.db"
  }
}
```

---

## ?? Diagrama de Flujo

```
1. Usuario ? Register/Login ? Obtiene Token JWT
2. Usuario ? Usa Token en cada petición ? API valida Token
3. Si Token válido ? Procesa petición
4. Si Token inválido ? Retorna 401 Unauthorized
```

---

Para más información, consulta el [README.md](README.md) principal.
