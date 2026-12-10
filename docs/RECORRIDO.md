# SportReserve · Recorrido por el proyecto

Gestor de instalaciones deportivas. Hay dos programas independientes que **no comparten ninguna librería**:

```
┌──────────────────────────┐   HTTP + JSON (REST)   ┌──────────────────────────┐      EF Core      ┌───────────────────┐
│  SportReserve.Cliente    │ ─────────────────────► │  SportReserve.Servidor   │ ────────────────► │  SQLite           │
│  Windows Forms           │ ◄───────────────────── │  ASP.NET Core Web API    │ ◄──────────────── │  sportreserve.db  │
│  (clase generada desde   │                        │  + Swagger (OpenAPI)     │                   │  (recurso         │
│   el OpenAPI del server) │                        │                          │                   │   compartido)     │
└──────────────────────────┘                        └──────────────────────────┘                   └───────────────────┘
```

El único contrato entre ambos es el documento **OpenAPI** (`swagger.json`): el servidor lo publica y el cliente genera su código a partir de él.

---

## 1. Dónde está cada cosa

```
proyecto_final_sistemas/
└─ SportReserve/
   ├─ SportReserve.slnx                      ← solución (abre los dos proyectos)
   │
   ├─ SportReserve.Servidor/                 ← LA API
   │  ├─ Program.cs                          ← arranque: Swagger, base de datos, controladores
   │  ├─ appsettings.json                    ← cadena de conexión y semáforo on/off
   │  ├─ Properties/launchSettings.json      ← puerto 5068 y perfil "Demo SIN semaforo"
   │  ├─ SportReserve.Servidor.http          ← peticiones de ejemplo para probar desde VS
   │  ├─ Controllers/
   │  │  ├─ InstalacionesController.cs       ← /api/instalaciones  (endpoints)
   │  │  └─ ReservasController.cs            ← /api/reservas       (endpoints)
   │  ├─ Models/                             ← Instalacion, Reserva, Franja, TipoInstalacion
   │  └─ Datos/
   │     ├─ SportReserveContext.cs           ← tablas, índice único, datos iniciales
   │     ├─ AlmacenDatos.cs                  ← reglas de negocio + SEMÁFORO (recurso compartido)
   │     └─ sportreserve.db                  ← la base de datos (se crea sola, no se sube a git)
   │
   └─ SportReserve.Cliente/                  ← EL CLIENTE
      ├─ SportReserve.Cliente.csproj         ← <OpenApiReference> → genera el cliente
      ├─ OpenAPI/swagger.json                ← copia del contrato del servidor
      ├─ Program.cs
      └─ Formularios/
         ├─ FormPrincipal.cs                 ← lógica: llama a la API con la clase generada
         └─ FormPrincipal.Designer.cs        ← diseño (se abre en el diseñador visual)
```

Código generado (no se edita a mano, se regenera en cada compilación):
`SportReserve.Cliente/obj/swaggerClient.cs` → clase `SportReserveApi` y los modelos `Instalacion`, `Reserva`, `Franja`…

---

## 2. El servidor y la API

### Cómo se atiende una petición

```
Petición HTTP ─► Controller ─► AlmacenDatos ─► SportReserveContext (EF Core) ─► SQLite
                   │                │
                   │                └─ valida reglas, usa el semáforo, lanza excepciones
                   └─ traduce excepciones a códigos HTTP:
                        ArgumentException         → 400 Bad Request
                        KeyNotFoundException      → 404 Not Found
                        InvalidOperationException → 409 Conflict
```

Los errores se devuelven como **ProblemDetails** (`{ "status": 409, "detail": "La instalación ya está reservada." }`), y el cliente muestra el `detail` al usuario.

### Endpoints

| Método | Ruta | operationId (nombre en el cliente) | Respuestas |
|---|---|---|---|
| GET | `/api/instalaciones` | ConsultarInstalaciones | 200 |
| GET | `/api/instalaciones/{id}` | ConsultarInstalacion | 200, 404 |
| POST | `/api/instalaciones` | CrearInstalacion | 201, 400 |
| PUT | `/api/instalaciones/{id}` | ModificarInstalacion | 200, 400, 404 |
| DELETE | `/api/instalaciones/{id}` | EliminarInstalacion | 204, 404, **409** si tiene reservas |
| GET | `/api/reservas?usuario=Ana` | ConsultarReservas | 200 |
| GET | `/api/reservas/{id}` | ConsultarReserva | 200, 404 |
| GET | `/api/reservas/disponibilidad?instalacionId=1&fecha=2026-12-01` | ConsultarDisponibilidad | 200 (franjas 9:00–20:00) |
| POST | `/api/reservas` | CrearReserva | 201, 400, 404, **409** si ya está ocupada |
| PUT | `/api/reservas/{id}` | ModificarReserva | 200, 400, 404, 409 |
| DELETE | `/api/reservas/{id}` | EliminarReserva | 204, 404 |

El `Name` de cada `[HttpGet(Name = "...")]` es el **operationId** de OpenAPI, y por eso el método del cliente se llama igual (`CrearReserva` → `CrearReservaAsync`).

### Reglas de negocio (en `AlmacenDatos.cs`)

- Horario de 9:00 a 20:00, una hora por reserva.
- No se puede reservar en el pasado ni una instalación cerrada (`Activa = false`).
- Una instalación + día + hora solo puede tener **una** reserva.
- El precio de la reserva se copia del precio/hora de la instalación en ese momento.
- No se puede borrar una instalación que tenga reservas.

---

## 3. Swagger

`Program.cs` registra Swashbuckle (`AddSwaggerGen`, `UseSwagger`, `UseSwaggerUI`) e incluye los comentarios `///` de los controladores, así que cada endpoint sale documentado.

- **Interfaz web:** http://localhost:5068/swagger (la raíz `/` redirige aquí).
- **Documento OpenAPI (JSON):** http://localhost:5068/swagger/v1/swagger.json

En la interfaz: despliega un endpoint → **Try it out** → rellena → **Execute**. Abajo se ven la URL, el código HTTP y el JSON de respuesta.

---

## 4. La base de datos (el recurso compartido)

**Motor:** SQLite, un único fichero: `SportReserve.Servidor/Datos/sportreserve.db`. Mientras el servidor está en marcha también existen `sportreserve.db-wal` y `-shm`, el diario de escritura de SQLite.

**Cómo se crea:** al arrancar, `Program.cs` llama a `EnsureCreatedAsync()`. Si el fichero no existe, EF Core crea las tablas a partir de `SportReserveContext` y mete las 4 instalaciones iniciales (`HasData`). **Para empezar de cero, para el servidor y borra los tres ficheros `sportreserve.db*`.**

**Tablas:**

| Instalaciones | Reservas |
|---|---|
| Id (PK, autoincremento) | Id (PK, autoincremento) |
| Nombre (máx. 60) | InstalacionId (FK → Instalaciones, sin borrado en cascada) |
| Tipo (texto: Padel, Tenis…) | Usuario (máx. 40) |
| PrecioHora | Fecha, Hora, Precio |
| Activa | **Índice único `IX_Reserva_Unica` (InstalacionId, Fecha, Hora)** |

**Por qué es un recurso compartido:** todos los clientes leen y escriben la misma tabla `Reservas` a la vez. Si dos personas reservan la misma pista, día y hora al mismo tiempo, solo una debe conseguirlo. Hay dos defensas:

1. **Semáforo** (`AlmacenDatos.cs`): `static SemaphoreSlim(1, 1)`. Crear o modificar una reserva se hace en exclusión mutua: comprobar que está libre y guardar es una sola operación, y las demás peticiones esperan su turno (`WaitAsync`, sin bloquear hilos).
2. **Índice único** en la base de datos: aunque el semáforo esté desactivado, SQLite rechaza el segundo INSERT. EF Core lanza `DbUpdateException`, que se convierte en 409 y deja en el log *"Conflicto detectado por la BASE DE DATOS (índice único)"*.

`appsettings.json → Concurrencia:UsarSemaforo` activa o desactiva el semáforo, para poder enseñar las dos defensas.

**Ver la base de datos:** instala *DB Browser for SQLite* (gratis) y abre `sportreserve.db` → pestaña *Examinar datos*. Puedes tenerlo abierto con el servidor en marcha, pero no edites datos ahí mientras se ejecuta.

---

## 5. El cliente y OpenAPI

1. `OpenAPI/swagger.json` es una copia del contrato que publica el servidor.
2. En `SportReserve.Cliente.csproj`:
   ```xml
   <OpenApiReference Include="OpenAPI\swagger.json" CodeGenerator="NSwagCSharp"
                     Namespace="SportReserve.Cliente.Api" ClassName="SportReserveApi" />
   ```
   Al compilar, NSwag lee ese JSON y genera `obj/swaggerClient.cs` con la clase `SportReserveApi` (un método por operationId) y los modelos.
3. `FormPrincipal.cs` solo usa esa clase:
   ```csharp
   api = new SportReserveApi("http://localhost:5068", http);
   Reserva creada = await api.CrearReservaAsync(new Reserva { InstalacionId = 1, Usuario = "Ana", Fecha = ..., Hora = 17 });
   ```
   Si el servidor responde con un error, la clase lanza `ApiException<ProblemDetails>` y el formulario muestra `ex.Result.Detail`.

El cliente **no** tiene ninguna referencia al proyecto del servidor: lo único que conoce es el JSON.

**Si cambiáis la API** (nuevo endpoint, nuevo campo):
1. Arrancad el servidor y abrid http://localhost:5068/swagger/v1/swagger.json.
2. Guardad su contenido sobre `SportReserve.Cliente/OpenAPI/swagger.json`.
3. Recompilad el cliente; la clase generada se actualiza sola.

### Pantallas

- **Reservar:** elegir instalación y día; las horas se pintan en verde (libre), rojo (ocupada) o gris (pasada o cerrada). Se refresca cada 5 s (`Task.Delay`, asíncrono). Incluye el botón **Lanzar 20 reservas a la vez**.
- **Mis reservas:** reservas del usuario escrito arriba. Se puede cambiar el día y la hora, o cancelar.
- **Administración:** alta, edición y baja de instalaciones (CRUD completo), y tabla con **todas las reservas** de todos los usuarios (`GET /api/reservas` sin `?usuario=`) con botón para cancelarlas.

---

## 6. Cómo arrancarlo

En Visual Studio, con `SportReserve.slnx` abierto:

1. **Servidor:** en la barra, elige `SportReserve.Servidor` como proyecto de inicio y pulsa *Depurar → Iniciar sin depurar* (Ctrl+F5). Se abre una consola con *Now listening on: http://localhost:5068* y el navegador en Swagger.
2. **Cliente:** cambia el proyecto de inicio a `SportReserve.Cliente` y vuelve a pulsar Ctrl+F5. El servidor sigue en marcha.
3. En el cliente: servidor `http://localhost:5068`, escribe un usuario y pulsa **Conectar**.

Atajo: clic derecho en la solución → *Configurar proyectos de inicio* → *Varios proyectos de inicio* → ambos en "Iniciar" (servidor primero).

> Si al compilar sale **MSB3027 / "bloqueado por SportReserve.Cliente"**, es que queda una ventana del cliente abierta. Ciérrala y vuelve a compilar.

---

## 7. Guion de pruebas

Fecha de ejemplo: mañana (por ejemplo `2026-12-01`).

### A. Desde Swagger

| # | Qué hacer | Resultado esperado |
|---|---|---|
| 1 | GET `/api/instalaciones` | 200 con 4 instalaciones |
| 2 | GET `/api/reservas/disponibilidad` (instalacionId 1, fecha mañana) | 12 franjas, todas `disponible: true` |
| 3 | POST `/api/reservas` con `{"instalacionId":1,"usuario":"Ana","fecha":"2026-12-01","hora":10}` | **201** con el id y el precio |
| 4 | Repetir el mismo POST | **409** "La instalación ya está reservada." |
| 5 | POST con una fecha de ayer | **400** |
| 6 | POST con `"hora": 22` | **400** |
| 7 | POST con `"instalacionId": 99` | **404** |
| 8 | DELETE `/api/instalaciones/1` (tiene reservas) | **409** |
| 9 | GET `/api/reservas?usuario=Ana` | La reserva del paso 3 |

### B. Desde el cliente

1. **Conectar** → "● Conectado" en verde.
2. Reservar: elige una hora verde → se marca con borde dorado → **Reservar** → mensaje con el nº de reserva; la hora pasa a roja.
3. Abre un **segundo cliente** con otro usuario: en ≤ 5 s ve la hora en rojo (datos compartidos).
4. Mis reservas: cambia la hora → **Guardar cambio**; después **Cancelar reserva**.
5. Administración: **Nueva** → nombre y precio → **Guardar**; edita el precio; **Eliminar**. Eliminar una instalación con reservas muestra el 409.

### C. Demostración de concurrencia (la parte clave para la defensa)

1. Con el servidor normal (semáforo activado), en el cliente pulsa **Lanzar 20 reservas a la vez**.
   Resultado: **1 aceptada y 19 rechazadas (409)**. En la consola del servidor se ve una sola línea "Reserva N: …".
2. Para el servidor y arráncalo con el perfil **"Demo SIN semaforo"** (desplegable junto al botón ▶ del servidor).
   Repite la prueba: debe seguir habiendo **1 aceptada y 19 rechazadas**, pero ahora en la consola aparecen avisos *"Conflicto detectado por la BASE DE DATOS (índice único)"*. Las peticiones se han pisado y ha sido la base de datos la que ha evitado la doble reserva.

Conclusión para explicar: **el semáforo ordena el acceso en la aplicación, y el índice único garantiza la integridad en la base de datos.** Son dos niveles de protección del mismo recurso compartido.

---

## 8. Preguntas típicas del profesor

- **¿Por qué no hay librería común?** Porque el contrato es el OpenAPI. El cliente se genera desde `swagger.json`, así que podría estar escrito en otro lenguaje.
- **¿Dónde está la API?** En `SportReserve.Servidor/Controllers` (las rutas). La lógica está en `Datos/AlmacenDatos.cs`.
- **¿Qué es asíncrono?** Todo el acceso a datos (`await …Async`), el semáforo (`WaitAsync`), las llamadas HTTP del cliente, el refresco cada 5 s y las 20 peticiones simultáneas (`Task.WhenAll`).
- **¿Por qué SQLite y no JSON?** Un JSON hay que leerlo y reescribirlo entero en cada cambio, y no garantiza nada si dos procesos escriben a la vez. SQLite tiene transacciones, claves ajenas e índices únicos.
- **¿Por qué el semáforo es `static`?** `AlmacenDatos` se crea una vez por petición (Scoped), y el semáforo tiene que ser el mismo para todas.
