# Guía para la presentación · SportReserve

Preparada a partir de lo que el profesor ha preguntado a otros grupos. Para cada cosa: **qué decir, dónde está en el código y cómo enseñarlo en directo**.

> Los números de línea son de la versión actual del repositorio. Si cambian, buscad el método con **Ctrl+T** (Ir a todo) en Visual Studio: escribís `CrearReservaAsync` y salta directo.

---

## 0. Preparación (antes de que os toque)

| ✔ | Qué | Cómo |
|---|---|---|
| ☐ | **Arrancar los dos proyectos CON depuración** | Clic derecho en la solución → *Configurar proyectos de inicio* → *Varios proyectos de inicio* → `SportReserve.Servidor` = **Iniciar** (primero) y `SportReserve.Cliente` = **Iniciar**. Luego **F5**. Si usáis *Iniciar sin depurar* (Ctrl+F5), los puntos de interrupción **no paran**. |
| ☐ | (Ya hecho) Timeout del cliente a 5 min | `FormPrincipal.cs → ConectarAsync` (línea ~104): `Timeout = TimeSpan.FromMinutes(5)`. Así, si os paráis en un punto de interrupción del servidor, el cliente espera en lugar de dar error de conexión. |
| ☐ | No usar `IniciarDemo.bat` para depurar | El `.bat` arranca todo **sin depurador**: sirve para enseñar la aplicación, pero los puntos de interrupción no paran. Para la parte de depuración, F5 desde Visual Studio. |
| ☐ | Swagger abierto | Se abre solo al arrancar el servidor: http://localhost:5068/swagger |
| ☐ | Base de datos abierta en **DB Browser for SQLite** | Abrir `SportReserve.Servidor/Datos/sportreserve.db` **en solo lectura** (*Abrir base de datos de solo lectura*), para no bloquearla mientras el servidor escribe. |
| ☐ | Un segundo cliente | Clic derecho en `SportReserve.Cliente` → *Depurar* → *Iniciar nueva instancia*. Poned otro usuario (p. ej. `Daniel`). |
| ☐ | Una reserva de mañana ya hecha | Para tener algo que enseñar en *Mis reservas* y en la base de datos. |
| ☐ | **Windows + P** | Si el proyector deja de verse: *Duplicar*. |
| ☐ | Los dos sabemos todo | Cada uno debe poder hacer cualquier demo de esta guía. |

**Truco:** el cliente refresca la disponibilidad **cada 5 segundos**. Si ponéis un punto de interrupción en el GET de disponibilidad, parará cada 5 s. Para trabajar tranquilos, desmarcad *Actualizar automáticamente* en el cliente; para demostrar el refresco, dejadlo marcado.

---

## 1. Explicar el proyecto (≈1 minuto)

> SportReserve es un gestor de reservas de instalaciones deportivas: pistas de pádel, tenis, fútbol y baloncesto. Hay dos programas separados. Un **servidor**, que es una API REST hecha en ASP.NET Core con Swagger y guarda los datos en una base de datos SQLite. Y un **cliente** de escritorio en Windows Forms que se comunica con el servidor solo por HTTP. No comparten ninguna librería: el cliente se ha generado a partir del contrato OpenAPI que publica el servidor.
>
> El usuario elige instalación y día, ve las horas libres (verde) y ocupadas (rojo), reserva, y puede modificar o cancelar sus reservas. También hay una pestaña de administración para dar de alta, editar y borrar instalaciones, y para ver y cancelar las reservas de todos los usuarios.
>
> El **recurso compartido** es la base de datos: todos los clientes reservan sobre la misma tabla. Lo protegemos con un **semáforo** en el servidor y con un **índice único** en la base de datos, para que nunca haya dos reservas de la misma pista a la misma hora.

---

## 2. Qué hace el cliente y qué hace el servidor

| | Cliente (`SportReserve.Cliente`) | Servidor (`SportReserve.Servidor`) |
|---|---|---|
| Tecnología | Windows Forms, .NET 8 | ASP.NET Core Web API, .NET 8 |
| Hace | Muestra la interfaz, recoge lo que pide el usuario y llama a la API | Recibe las peticiones, aplica las reglas (horario, pasado, ocupado), guarda en la base de datos y responde |
| Envía / recibe | Envía JSON (`{"instalacionId":1,"usuario":"Ana","fecha":"2026-12-15","hora":10}`) y recibe JSON + código HTTP | Recibe JSON, devuelve JSON con **200/201/204** o un error **400/404/409** en formato ProblemDetails |
| Guarda datos | **No** (solo lo que muestra en pantalla) | **Sí**, en `Datos/sportreserve.db` |

**¿Cómo construimos el frontend?** Con Windows Forms: un único formulario `FormPrincipal` con tres pestañas (*Reservar*, *Mis reservas*, *Administración*). El diseño está en `FormPrincipal.Designer.cs` y se abre en el diseñador visual; la lógica está en `FormPrincipal.cs`. Los botones de las horas se crean por código según la respuesta del servidor (`PintarHoras`). Todo lo que habla con el servidor es `async/await`, así que la ventana nunca se congela.

**¿Es web? ¿Se puede usar en móvil? ¿En qué plataformas?**
- El **cliente** es de escritorio y solo funciona en **Windows** (Windows Forms).
- El **servidor** es una API web multiplataforma (ASP.NET Core corre en Windows, Linux y macOS). Cualquier programa que hable HTTP + JSON puede usarla: un navegador (Swagger es la prueba), Postman, una app móvil o una web. Para tener una versión móvil solo habría que hacer otro cliente; el servidor no cambia. Esa es la ventaja de separar cliente y servidor con una API.

**Datos que llegan al cliente:** no hay imágenes. El servidor manda JSON (por ejemplo, la lista de franjas `{"hora":10,"disponible":true}`) y el cliente decide los colores: verde si `disponible`, rojo si no.

---

## 3. Swagger (imprescindible)

- **Dónde se activa:** `SportReserve.Servidor/Program.cs` → `AddSwaggerGen(...)` (registra el generador y lee los comentarios `///`) y `UseSwagger()` + `UseSwaggerUI()` (publican el JSON y la página).
- **Interfaz:** http://localhost:5068/swagger
- **Contrato OpenAPI:** http://localhost:5068/swagger/v1/swagger.json ← el cliente se genera a partir de este fichero.

### Crear una reserva desde Swagger, sin el cliente
1. Desplegad **POST /api/reservas** → **Try it out**.
2. Cuerpo (fecha **futura**, hora entre 9 y 20):
   ```json
   { "instalacionId": 2, "usuario": "Profesor", "fecha": "2026-12-15", "hora": 11 }
   ```
3. **Execute** → se ve **201 Created**, el JSON de la reserva con su `id` y su `precio`, y la cabecera `location` con la URL de la nueva reserva (`.../api/reservas/{id}`).
4. Pulsad **Execute** otra vez → **409 Conflict** con `"detail": "La instalación ya está reservada."`.
5. En el cliente, elegid *Pista de tenis 1* y ese día: las 11:00 aparecen **en rojo** en ≤ 5 s. ⇒ El cliente y Swagger comparten los mismos datos.

**Qué explicar:** enviamos un JSON con instalación, usuario, fecha y hora. El servidor responde con el código HTTP y el JSON de la reserva creada, o un ProblemDetails con el motivo del error. El `id` y el `precio` los pone el servidor, no el cliente.

---

## 4. Endpoints: dónde están y quién los llama

**Dónde se crea la API:** en el servidor. `Program.cs` registra los controladores (`AddControllers`, `MapControllers`) y los endpoints están en `SportReserve.Servidor/Controllers/`. La lógica que usan está en `Datos/AlmacenDatos.cs`.
**Dónde se usa la API:** en el cliente. `FormPrincipal.cs → ConectarAsync`, línea ~105: `api = new SportReserveApi(url, http);`. Esa clase la genera NSwag a partir de `OpenAPI/swagger.json` (está en `obj/swaggerClient.cs`).

### Reservas — `ReservasController.cs` (ruta base `api/reservas`)

| Endpoint | Método del controlador (línea) | Lógica en `AlmacenDatos.cs` | Quién lo llama en el cliente (`FormPrincipal.cs`) |
|---|---|---|---|
| **GET** `/api/reservas/disponibilidad?instalacionId=&fecha=` | `Disponibilidad` (53, llamada en 60) | `ObtenerDisponibilidadAsync` (144) | `CargarDisponibilidadAsync` (194, llamada en **201**). Lo usan el **refresco cada 5 s**, *Actualizar ahora*, cambiar de pista o de día y después de reservar |
| **GET** `/api/reservas?usuario=` | `Get` (29) | `ObtenerReservasAsync` (128) | `CargarMisReservasAsync` (376, llamada en **390**). Pestaña *Mis reservas* y botón *Actualizar*. **Sin `?usuario=`** lo usa `CargarTodasReservasAsync` (564, llamada en **571**): tabla *Todas las reservas* de Administración |
| **GET** `/api/reservas/{id}` | `GetPorId` (38) | `ObtenerReservaAsync` (141) | No lo usa el cliente (sí Swagger y la cabecera `location` del POST) |
| **POST** `/api/reservas` | `Post` (74, llamada en **78**) | `CrearReservaAsync` (169) | `btnReservar_Click` (284, llamada en **292**) y la demo de 20 (`btnConcurrencia_Click`, 332) |
| **PUT** `/api/reservas/{id}` | `Put` (101, llamada en **105**) | `ModificarReservaAsync` (187) | `btnGuardarCambio_Click` (447, llamada en **455**) |
| **DELETE** `/api/reservas/{id}` | `Delete` (125, llamada en **129**) | `EliminarReservaAsync` (209) | `btnCancelarReserva_Click` (467, llamada en **474**) y, en Administración, `btnCancelarTodas_Click` (591, llamada en **598**) |

### Instalaciones — `InstalacionesController.cs` (ruta base `api/instalaciones`)

| Endpoint | Controlador (línea) | Quién lo llama en el cliente |
|---|---|---|
| **GET** `/api/instalaciones` | `Get` (27) | `CargarInstalacionesAsync` (llamada en 143), al conectar |
| **GET** `/api/instalaciones/{id}` | `GetPorId` (36) | Solo Swagger |
| **POST** `/api/instalaciones` | `Post` (48) | `btnGuardarInst_Click` (530), botón *Nueva* + *Guardar* |
| **PUT** `/api/instalaciones/{id}` | `Put` (66) | `btnGuardarInst_Click` (537), editar + *Guardar* |
| **DELETE** `/api/instalaciones/{id}` | `Delete` (87) | `btnEliminarInst_Click` (552). Da **409** si tiene reservas |

**Cómo se traducen los errores a HTTP** (en cada controlador): `ArgumentException` → **400**, `KeyNotFoundException` → **404**, `InvalidOperationException` → **409**. En el cliente llegan como `ApiException<ProblemDetails>` y `MensajeError` (línea 678) muestra el `detail`.

---

## 5. El recorrido completo de una reserva (tenerlo clarísimo)

```
CLIENTE (FormPrincipal.cs)
 1. El usuario pulsa una hora verde y luego "Reservar"  → btnReservar_Click (284)
 2. Llama a la clase generada                            → Api.CrearReservaAsync(...) (292)
 3. La clase generada (obj/swaggerClient.cs) convierte la Reserva a JSON y hace
    POST http://localhost:5068/api/reservas
                    │  HTTP + JSON
                    ▼
SERVIDOR
 4. ASP.NET enruta a ReservasController.Post (74)        → almacen.CrearReservaAsync (78)
 5. AlmacenDatos.CrearReservaAsync (169) → EnExclusionAsync (50): semaforo.WaitAsync()  ← solo uno a la vez
 6. ValidarReservaAsync (237): horario, no en el pasado, instalación existe y activa,
    y ¿ocupada? → db.Reservas.AnyAsync(...) (255)        → SELECT a la base de datos
 7. Si está libre: db.Reservas.Add + GuardarReservaAsync (180) → SaveChangesAsync → INSERT
    (si el índice único la rechaza → DbUpdateException → 409)
 8. finally: semaforo.Release()
 9. El controlador devuelve 201 Created + JSON de la reserva (o 400/404/409)
                    │
                    ▼
CLIENTE
10. CrearReservaAsync devuelve el objeto Reserva (o lanza ApiException)
11. MessageBox "Reserva confirmada (nº X)" y CargarDisponibilidadAsync → la hora sale en rojo
```

---

## 6. Puntos de interrupción: demostraciones preparadas

Atajos: **F9** poner/quitar · **F5** continuar · **F10** siguiente línea · **F11** entrar en el método · **Shift+F11** salir del método · **F12** o clic derecho → *Ir a definición*. Pasad el ratón por encima de una variable para ver su valor, o usad la ventana *Variables locales*.

### A. «¿Qué endpoint se usa cuando refrescas?»
1. Respuesta: **GET `/api/reservas/disponibilidad`**.
2. F9 en `ReservasController.cs`, línea **60** (`return Ok(await almacen.ObtenerDisponibilidadAsync(...))`).
3. Con *Actualizar automáticamente* marcado, en menos de 5 s **para solo**. Si no, pulsad *Actualizar ahora*.
   - Sin punto de interrupción también se ve: la **consola del servidor** escribe cada 5 s `GET /api/reservas/disponibilidad?instalacionId=…&fecha=… -> 200`.
4. Enseñad `instalacionId` y `fecha` (los ha mandado el cliente en la URL). F11 entra en `ObtenerDisponibilidadAsync`; con F10 se ve la consulta de horas `ocupadas` y el bucle que crea una `Franja` por hora.
5. Para enseñar el lado del cliente: F9 en `FormPrincipal.cs` línea **201**, y explicad el bucle `BucleRefrescoAsync` (77): `Task.Delay(5000)` y llamada.
6. **Quitad los puntos (F9)** antes de seguir, o no parará de detenerse.

### B. «Pon un punto de interrupción en la creación de la reserva y haz una reserva»
1. F9 en `ReservasController.cs` línea **78** (`Reserva nueva = await almacen.CrearReservaAsync(reserva);`).
2. Opcional: F9 también en `FormPrincipal.cs` línea **292**, para empezar desde el cliente.
3. En el cliente: hora verde → **Reservar**.
4. Para en el cliente (si pusisteis el punto): enseñad el objeto `Reserva` que se va a enviar → **F5**.
5. Para en el servidor: pasad el ratón por `reserva` → el JSON ya convertido en objeto (instalación, usuario, fecha, hora; `Id` = 0 y `Precio` = 0).
6. **F11** → entra en `CrearReservaAsync` → `EnExclusionAsync` (semáforo) → **F10** línea a línea:
   - `ValidarReservaAsync` → comprueba las reglas y si está `ocupada` (consulta a la base de datos).
   - `reserva.Precio = instalacion.PrecioHora` → el precio lo pone el servidor.
   - `GuardarReservaAsync` → `SaveChangesAsync` = **INSERT**. Después, `reserva.Id` ya tiene valor (lo da SQLite).
7. **F5** → el cliente muestra *Reserva confirmada*.
8. En DB Browser → *Hojear datos* → tabla `Reservas` → **F5** (refrescar): aparece la fila nueva.

### C. «Ejecútalo desde Swagger con el punto de interrupción puesto»
Mismo punto que en B (línea 78) → en Swagger **POST /api/reservas** → *Execute*. Visual Studio para; Swagger se queda esperando hasta que pulséis F5.

### D. «Si modifico / cancelo una reserva, ¿qué endpoint uso?»
- **Modificar** → **PUT `/api/reservas/{id}`**: F9 en `ReservasController.cs` línea **105**. En el cliente: *Mis reservas* → elegir nueva hora → *Guardar cambio*. Con F11 se entra en `ModificarReservaAsync` (187): comprueba que la reserva es de ese usuario, que no es pasada y que la nueva hora está libre (excluyendo la propia reserva).
- **Cancelar** → **DELETE `/api/reservas/{id}`**: F9 en la línea **129** → *Cancelar reserva*. `EliminarReservaAsync` hace `Remove` + `SaveChangesAsync` = DELETE.
- **Ver mis reservas** → **GET `/api/reservas?usuario=`**: F9 en la línea **31**.

### E. «Click derecho, ir a la definición»
- En `FormPrincipal.cs` línea 292, clic derecho en `CrearReservaAsync` → **Ir a definición** (F12): se abre `obj/swaggerClient.cs`, el código **generado** por NSwag, donde se construye la URL `api/reservas`, se serializa a JSON y se hace el POST con `HttpClient`. ⇒ «Esto no lo hemos escrito: sale del OpenAPI».
- En `ReservasController.cs`, F12 sobre `CrearReservaAsync` → `AlmacenDatos.cs`. F12 sobre `Reserva` → `Models/Reserva.cs`.

---

## 7. Recurso compartido (muy importante)

**Qué es:** la base de datos SQLite `sportreserve.db`, y en concreto la tabla `Reservas`. Todos los clientes leen y escriben ahí a través del servidor.

**El problema:** dos clientes piden la misma pista, día y hora a la vez. Ambos comprueban «¿está libre?», ambos ven que sí, y los dos guardan → **doble reserva**. Es una condición de carrera.

**Cómo lo evitamos (dos niveles):**
1. **Semáforo** — `AlmacenDatos.cs` línea 33: `private static readonly SemaphoreSlim semaforo = new SemaphoreSlim(1, 1);`
   - `EnExclusionAsync` (50): `await semaforo.WaitAsync()` → *comprobar + guardar* → `finally { semaforo.Release(); }`.
   - **(1, 1)** = solo una petición dentro a la vez (exclusión mutua). Es `WaitAsync`: la petición espera **sin bloquear el hilo**.
   - Es **`static`** porque `AlmacenDatos` se crea **una vez por petición** (Scoped); si no fuera estático, cada petición tendría su propio semáforo y no protegería nada.
2. **Índice único** — `SportReserveContext.cs` línea 58: `HasIndex(InstalacionId, Fecha, Hora).IsUnique()` → `IX_Reserva_Unica`. Aunque se desactive el semáforo o hubiera varios servidores, la base de datos rechaza la segunda fila. `GuardarReservaAsync` (222) captura `DbUpdateException` y lo convierte en **409**.

### Demostración 1 · El botón «Lanzar 20 reservas a la vez»
- Código: `btnConcurrencia_Click` (313). Crea 20 tareas `CrearReservaAsync` con usuarios `Demo-01…20` para la misma hora, sin esperar ninguna, y luego `await Task.WhenAll(tareas)`.
- Resultado: **1 × 201 y 19 × 409**. En la consola del servidor salen las 20 peticiones `POST /api/reservas`: una con `-> 201` y diecinueve con `-> 409`, y una sola línea «Reserva N: Demo-XX…».

### Demostración 2 · En directo, con dos clientes y un punto de interrupción (la más visual)
1. F9 en `AlmacenDatos.cs` línea **173** (`ValidarReservaAsync` dentro de `CrearReservaAsync`; está **después** del `WaitAsync`).
2. **Cliente 1** (Apky2): pista de pádel 1, mañana, 12:00 → *Reservar* → VS para. Pasad el ratón por `semaforo` → `CurrentCount = 0`: **la petición del cliente 1 tiene el semáforo** y nadie más puede entrar.
3. **Cliente 2** (Daniel): la misma pista, día y hora → *Reservar*. Su petición se queda esperando. Su ventana sigue respondiendo (async).
4. **F5** → la petición 1 guarda la reserva y hace `Release()`. Mientras tanto, la petición 2 esperaba en `WaitAsync`; solo ahora entra y para en la línea 173.
5. **F10** hasta `ocupada` → vale **true** (la reserva 1 ya está en la base de datos) → **F5** → el cliente 2 recibe **409 «La instalación ya está reservada.»**.

> Matiz si os lo preguntan: mientras VS está parado en un punto de interrupción, se congela **todo** el servidor. Por eso la petición 2 no avanza durante la pausa; al pulsar F5 llega al `WaitAsync` y espera a que la 1 libere el semáforo.

### Demostración 3 · Sin semáforo (si preguntan «¿y si quitas el semáforo?»)
Parad todo. Poned `SportReserve.Servidor` como **proyecto de inicio único** → en el desplegable junto al botón ▶ elegid el perfil **Demo SIN semaforo** (pone `Concurrencia:UsarSemaforo = false`) → F5. Abrid el cliente con clic derecho en `SportReserve.Cliente` → *Depurar* → *Iniciar nueva instancia* → botón de 20. Debe seguir saliendo 1 aceptada y 19 rechazadas, pero la consola muestra avisos **«Conflicto detectado por la BASE DE DATOS (índice único)»**: las peticiones se han pisado y ha sido la base de datos la que ha parado la doble reserva.

---

## 8. Almacenamiento y base de datos

- **Dónde:** `SportReserve.Servidor/Datos/sportreserve.db`. La ruta se imprime al arrancar en la consola: «Base de datos SQLite en: …». Junto a él están `-wal` y `-shm` (el diario de SQLite).
- **Cómo se crea:** `Program.cs` → `EnsureCreatedAsync()`. Si no existe, crea las tablas a partir de `SportReserveContext` con las 4 instalaciones iniciales (`HasData`, línea 64).
- **Cómo se accede:** Entity Framework Core. `db.Reservas.AnyAsync(...)` = SELECT, `Add` + `SaveChangesAsync` = INSERT, `Remove` = DELETE. El contexto es **Scoped**: uno nuevo por petición.
- **¿Qué pasa al cerrar y volver a abrir el servidor?** **Las reservas se mantienen**: están en el fichero, no en memoria. `EnsureCreated` no borra nada si la base de datos ya existe. (Para empezar de cero: parar el servidor y borrar `sportreserve.db*`.)
- **Cómo comparten datos varios clientes:** ningún cliente guarda nada; todos piden los datos al servidor, que lee la misma base de datos. Por eso lo que reserva uno lo ve el otro en el siguiente refresco (5 s).

### Enseñar la base de datos («Browse table»)
- **DB Browser for SQLite:** *Abrir base de datos* (solo lectura) → pestaña **Hojear datos** / *Browse Data* → tabla `Reservas`. Ahí se ven las columnas `Id, InstalacionId, Usuario, Fecha, Hora, Precio`. Pulsad F5 para recargar después de reservar.
- Pestaña **Estructura de la base de datos** → tablas `Instalaciones` y `Reservas`, y el índice `IX_Reserva_Unica`. Así demostráis que el índice único existe de verdad.
- Pestaña **Ejecutar SQL**, por si os lo piden: `SELECT * FROM Reservas WHERE Fecha = '2026-12-15';`
- Si el profesor quiere verlo **dentro de Visual Studio** (el «clic derecho → Browse table» de otros grupos): VS no abre SQLite de serie. Hay que instalar la extensión **SQLite and SQL Server Compact Toolbox** (Extensiones → Administrar extensiones), conectar el `.db` y usar el clic derecho sobre la tabla. Si no os da tiempo a probarlo antes, usad DB Browser y explicad que es la misma base de datos.

---

## 9. Respuestas rápidas

| Pregunta | Respuesta corta | Dónde enseñarlo |
|---|---|---|
| ¿Qué endpoint se usa al refrescar? | GET `/api/reservas/disponibilidad` cada 5 s | `ReservasController.cs:60`, `FormPrincipal.cs:201` |
| ¿Y al crear una reserva? | POST `/api/reservas` | `ReservasController.cs:78`, `FormPrincipal.cs:292` |
| ¿Modificar / eliminar? | PUT / DELETE `/api/reservas/{id}` | `ReservasController.cs:105` y `:129` |
| ¿Cómo sabe el servidor si está libre? | Consulta si existe una reserva con esa instalación, fecha y hora (`AnyAsync`) | `AlmacenDatos.cs:255` |
| ¿Y si dos reservan a la vez? | Semáforo (uno a la vez) + índice único; el segundo recibe 409 | `AlmacenDatos.cs:33/50`, `SportReserveContext.cs:58` |
| ¿Qué programa hace el GET/POST? | El cliente, con la clase `SportReserveApi` generada por NSwag | `FormPrincipal.cs:105`, F12 → `obj/swaggerClient.cs` |
| ¿Dónde se crea la API? | En el servidor: `Program.cs` + `Controllers/` | |
| ¿Cómo llega el resultado al cliente? | JSON en la respuesta HTTP → la clase generada lo convierte en objetos `Reserva`/`Franja` → el formulario los pinta | `PintarHoras` |
| ¿Por qué no hay librería común? | El contrato es el OpenAPI. Los modelos del cliente se generan desde `swagger.json` | `SportReserve.Cliente.csproj` → `<OpenApiReference>` |
| ¿Qué es asíncrono / paralelo? | async/await en todo, `WaitAsync` del semáforo, refresco con `Task.Delay`, 20 peticiones con `Task.WhenAll` | |
| ¿Por qué SQLite y no un JSON? | Transacciones e índice único; un JSON se reescribe entero y no protege de escrituras simultáneas | |
| ¿Se pierden las reservas al reiniciar? | No: están en `sportreserve.db` | Reiniciar el servidor y enseñar *Mis reservas* |
| ¿Funciona en móvil o web? | El cliente solo en Windows; la API sirve a cualquier cliente HTTP | Swagger en el navegador |

---

## 10. Ensayo final (hacedlo los dos, por turnos)

1. F5 con los dos proyectos → Swagger y cliente abiertos, «● Conectado».
2. Reservar desde el cliente con punto de interrupción en el POST, ir con F10 y luego F5.
3. Ver la fila en DB Browser.
4. Reservar la misma hora desde Swagger → 409.
5. Punto de interrupción en el GET de disponibilidad → que pare con el refresco.
6. Modificar y cancelar desde *Mis reservas* con punto de interrupción en PUT/DELETE.
7. Dos clientes → demo 2 del semáforo.
8. Botón de 20 → 1 aceptada y 19 rechazadas.
9. Cerrar el servidor, volver a abrirlo → las reservas siguen ahí.
10. Explicar de memoria el recorrido de la sección 5.
