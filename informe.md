# Informe EC4

1
## 1. Riesgos revisados y correcciones

| Riesgo identificado | Impacto | Corrección aplicada |
| --- | --- | --- |
| Un jugador podía consultar el perfil de cualquier otro jugador conociendo solamente su id | Exposición de informacion sensible que peude ir encontra de logica de negocio | `GET /api/jugadores/{id}` compara el token del JWT con el id solicitado. Solamente el `Administrador` recibe `200`, todos los demas 403 |
| Las rutas que modifican personajes, cartas y eventos pueden accedeser sin token ni rol asiganado | Un visitante podía alterar datos y romper la bd | Las operaciones de escritura requieren autenticación y rol `Administrador` |
| Un correo inexistente y una contraseña falsa, errpmea podia revelar informacion confusa durante el login | Facilitaba ele enumeracion y anonimato de usuarios | `AuthService` usa un hash ficticio cuando el jugador no existe y responde el mismo `401` con un mensaje predeterminado |

## 2. Recurso con dueño

El recurso elegido es el perfil del jugador. Su dueño es el jugador cuyo id coincide con el claim `sub` del token.

- Un jugador consulta su propio perfil: `GET /api/jugadores/{su-id}` → `200`.
- Un jugador intenta consultar otro perfil: `GET /api/jugadores/{otro-id}` → `403`.
- Un administrador consulta cualquier perfil: `GET /api/jugadores/{id}` → `200`.

## 3. Autenticación y autorización

El login recibe correo y contraseña, verifica una contraseña almacenada con `IPasswordHasher<Jugador>` y devuelve un JWT firmado. El token contiene los claims `sub`, `email`, `name` y `role`.

| Prueba | Resultado esperado | Resultado observado |
| --- | --- | --- |
| Perfil sin token | `401 Unauthorized` | [01:04:06 INF] GET /api/jugadores/1 respondió 401 en 33 ms (usuario anonimo) |
| Perfil propio con token de jugador | `200 OK` | [01:04:38 INF] GET /api/jugadores/1 respondió 200 en 1145 ms (usuario 4) |
| Perfil ajeno con token de jugador | `403 Forbidden` | [01:12:23 INF] GET /api/jugadores/1 respondió 403 en 7 ms (usuario 5) |
| Perfil ajeno con token de administrador | `200 OK` | 01:13:08 INF] GET /api/jugadores/1 respondió 200 en 13 ms (usuario 4) |
| Escritura del catálogo con token de jugador | `403 Forbidden` | [01:15:30 INF] POST /api/personajes respondió 403 en 1 ms (usuario 5) |
| Escritura del catálogo con token de administrador | Respuesta propia de la operación | [01:17:26 INF] POST /api/personajes respondió 201 en 12 ms (usuario 4) |

## 4. Logs y manejo de errores

Serilog registra en consola y en archivos diarios dentro de `logs/`. El middleware agrega `X-Correlation-Id`, IP, agente de usuario, huella y duración de cada petición. El manejador global responde `ProblemDetails` sin incluir la pila de llamadas; el detalle de la excepción queda en el log.

```text
[00:45:34 INF] POST /api/auth/login respondió 200 en 1313 ms (usuario anonimo)
[00:46:15 INF] POST /api/jugadores/1 respondió 405 en 10 ms (usuario 4)
[00:46:18 INF] GET /api/jugadores/1 respondió 200 en 189 ms (usuario 4)
```

- `cid`: correlaciona todos los mensajes de una misma petición.
- `ip`, `ua` y `huella`: identifican el cliente sin guardar la información completa como dato de negocio.
- Método, ruta, estado y duración: permiten reconstruir qué se pidió, qué respondió la API y cuánto tardó.

