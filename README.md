# SportReserve

Sistema distribuido de reservas de instalaciones deportivas. Proyecto final de **Sistemas Distribuidos y Programación en Paralelo**.

**Integrantes:** Alejandro De La Peña y Daniel Cotarelo.

Un **servidor** ASP.NET Core Web API (con Swagger) guarda las instalaciones y reservas en una base de datos **SQLite**. Un **cliente** Windows Forms consume la API mediante código generado desde el contrato **OpenAPI**. Cliente y servidor **no comparten ninguna librería**: solo se comunican por HTTP + JSON.

## Requisitos para ejecutar

- Windows y Visual Studio 2022 (17.8 o posterior) o Visual Studio 2026, con las cargas de trabajo *Desarrollo de escritorio de .NET* y *Desarrollo de ASP.NET y web*.
- SDK de .NET 8. Los paquetes NuGet (EF Core SQLite, Swashbuckle, NSwag) se restauran solos al compilar. No hace falta instalar ningún servidor de bases de datos.

## Arranque rápido

1. Ejecutar **`IniciarDemo.bat`**, en la raíz del repositorio. Compila, arranca el servidor en `http://localhost:5068`, abre Swagger en el navegador y abre **dos clientes**.
2. En uno de los clientes, cambiar el usuario (por ejemplo `Daniel`) y pulsar **Conectar**.
3. Elegir una instalación y un día, pulsar una hora libre (verde) y **Confirmar reserva**. En menos de 5 segundos, el otro cliente la ve ocupada (roja).

**Con Visual Studio:** abrir `SportReserve/SportReserve.slnx` → clic derecho en la solución → *Configurar proyectos de inicio* → *Varios proyectos de inicio* → `SportReserve.Servidor` y `SportReserve.Cliente` en **Iniciar** (servidor primero) → **F5**. Con F5 los puntos de interrupción funcionan en los dos proyectos. Para abrir otro cliente: clic derecho en `SportReserve.Cliente` → *Depurar* → *Iniciar nueva instancia*.

## Funciones

- **Reservar:** instalaciones y franjas de un día (verde libre, rojo ocupada, gris pasada o cerrada) con refresco automático cada 5 s. Se crea la reserva y se muestra el importe.
- **Mis reservas:** reservas del usuario. Se puede cambiar el día o la hora (se vuelve a comprobar la disponibilidad) o cancelar.
- **Administración:** alta, edición (incluida la activación/desactivación) y baja de instalaciones (solo sin reservas). Tabla con **todas las reservas** de todos los usuarios, con opción de cancelarlas.
- **Prueba de concurrencia:** botón que lanza 20 reservas simultáneas de la misma franja (`Task.WhenAll`). Solo una se acepta; las otras 19 reciben **409 Conflict**.
- Franjas de una hora con inicios de 09:00 a 20:00. No se admiten reservas pasadas ni dobles reservas de una misma pista y franja. El precio es informativo: no hay pagos ni autenticación real.

## Arquitectura

| Proyecto | Responsabilidad |
|---|---|
| `SportReserve.Servidor` | API REST (controladores), Swagger, reglas de negocio (`AlmacenDatos`) y acceso a datos con EF Core + SQLite |
| `SportReserve.Cliente` | Windows Forms (editable en el diseñador). La clase `SportReserveApi` la genera NSwag desde `OpenAPI/swagger.json` |

- **Recurso compartido:** la base de datos `SportReserve.Servidor/Datos/sportreserve.db`. Se crea sola en el primer arranque con 4 instalaciones de ejemplo y se conserva al reiniciar. Para empezar de cero: parar el servidor y borrar `sportreserve.db*`.
- **Exclusión mutua:** `SemaphoreSlim(1,1)` estático en `AlmacenDatos`. *Comprobar disponibilidad + guardar* se ejecuta como sección crítica; el resto de peticiones espera con `WaitAsync`, sin bloquear hilos.
- **Segunda barrera:** índice único `IX_Reserva_Unica (InstalacionId, Fecha, Hora)` en la base de datos. Aunque se desactive el semáforo (perfil **«Demo SIN semaforo»**), SQLite rechaza la doble reserva.
- **Asincronía:** `async`/`await` en todo el acceso a datos y en las llamadas HTTP del cliente, refresco con `Task.Delay` y prueba de carga con `Task.WhenAll`.
- La consola del servidor muestra cada petición a la API (`GET /api/reservas/disponibilidad?... -> 200 (3 ms)`).

### API REST

Documentación interactiva: **http://localhost:5068/swagger** · Contrato: **http://localhost:5068/swagger/v1/swagger.json**

| Método | Ruta | Función |
|---|---|---|
| GET | `/api/instalaciones` | Listar instalaciones |
| GET | `/api/instalaciones/{id}` | Consultar una instalación |
| POST | `/api/instalaciones` | Crear instalación |
| PUT | `/api/instalaciones/{id}` | Modificar instalación |
| DELETE | `/api/instalaciones/{id}` | Eliminar instalación (409 si tiene reservas) |
| GET | `/api/reservas?usuario=Ana` | Reservas de un usuario (sin parámetro: todas) |
| GET | `/api/reservas/{id}` | Consultar una reserva |
| GET | `/api/reservas/disponibilidad?instalacionId=1&fecha=2026-12-15` | Franjas de un día |
| POST | `/api/reservas` | Crear reserva (409 si la franja está ocupada) |
| PUT | `/api/reservas/{id}` | Modificar reserva |
| DELETE | `/api/reservas/{id}` | Cancelar reserva |

Códigos: 200 OK, 201 Created, 204 No Content, 400 Bad Request, 404 Not Found y 409 Conflict. Los errores llevan el motivo en `detail` (ProblemDetails).

**Si cambia la API:** con el servidor arrancado, guardar el contenido de `/swagger/v1/swagger.json` sobre `SportReserve.Cliente/OpenAPI/swagger.json` y recompilar el cliente.

## Documentación

- [`docs/Requisitos_y_arquitectura.pdf`](docs/Requisitos_y_arquitectura.pdf): requisitos y diagrama de arquitectura (entregable).
- [`docs/RECORRIDO.md`](docs/RECORRIDO.md): cómo funciona cada parte y cómo probarla.
- [`docs/GUIA_PRESENTACION.md`](docs/GUIA_PRESENTACION.md): guía para la presentación (endpoints, puntos de interrupción, recurso compartido).
