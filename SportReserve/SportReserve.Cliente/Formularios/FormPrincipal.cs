using System.ComponentModel;
using System.Net.Http;
using SportReserve.Cliente.Api;

namespace SportReserve.Cliente.Formularios
{
    /// <summary>
    /// Ventana principal del cliente.
    ///
    /// El DISEÑO está en FormPrincipal.Designer.cs (doble clic en este fichero → diseñador visual).
    /// Aquí está la LÓGICA. Toda la comunicación con el servidor pasa por la clase
    /// <see cref="SportReserveApi"/>, que NO hemos escrito nosotros: la genera NSwag a partir de
    /// OpenAPI\swagger.json (la especificación que publica el servidor con Swagger).
    ///
    /// Todas las llamadas son asíncronas (await): la ventana nunca se congela mientras
    /// se espera la respuesta del servidor.
    /// </summary>
    public partial class FormPrincipal : Form
    {
        private const int HoraApertura = 9;
        private const int HoraCierre = 21;

        private HttpClient? http;
        private SportReserveApi? api;                       // ← cliente generado desde OpenAPI
        private List<Instalacion> instalaciones = new();
        private List<Reserva> misReservas = new();
        private List<Reserva> todasReservas = new();

        // Paleta de la interfaz (la misma que usa el diseñador)
        private static readonly Color Tinta = Color.FromArgb(24, 43, 56);
        private static readonly Color Fondo = Color.FromArgb(241, 246, 248);
        private static readonly Color Verde = Color.FromArgb(15, 112, 89);
        private int? horaSeleccionada;
        private bool ocupado;
        private bool creandoInstalacion;
        private int? instalacionMostrada;          // para no recargar si no ha cambiado nada
        private DateTime fechaMostrada;
        private CancellationTokenSource? ctsRefresco;

        public FormPrincipal()
        {
            InitializeComponent();   // crea los controles del diseñador

            // Valores que dependen de la fecha / del sistema
            dtpFecha.MinDate = DateTime.Today;
            dtpFecha.Value = DateTime.Today.AddDays(1);
            dtpNuevaFecha.MinDate = DateTime.Today;
            txtUsuario.Text = Environment.UserName;
            cmbTipo.DataSource = Enum.GetValues(typeof(TipoInstalacion));

            foreach (DataGridView tabla in new[] { dgvMisReservas, dgvInstalaciones, dgvTodasReservas })
                EstilarTabla(tabla);
        }

        // ==================================================================
        //  Conexión y refresco automático
        // ==================================================================

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            await ConectarAsync();

            // Bucle asíncrono: cada 5 s actualiza la disponibilidad (si está activado).
            // Task.Delay no bloquea la ventana, al contrario que Thread.Sleep.
            ctsRefresco = new CancellationTokenSource();
            _ = BucleRefrescoAsync(ctsRefresco.Token);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ctsRefresco?.Cancel();
            http?.Dispose();
            base.OnFormClosed(e);
        }

        private async Task BucleRefrescoAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try { await Task.Delay(5000, ct); }
                catch (OperationCanceledException) { break; }

                if (api != null && !ocupado && chkAutoRefresco.Checked && tabs.SelectedTab == tabReservar)
                    await CargarDisponibilidadAsync(silencioso: true);
            }
        }

        private async void btnConectar_Click(object? sender, EventArgs e) => await ConectarAsync();

        /// <summary>Crea el cliente generado y carga las instalaciones.</summary>
        private async Task ConectarAsync()
        {
            bool conectado = false;
            await EjecutarAsync("Conectando con el servidor...", async () =>
            {
                string url = txtServidor.Text.Trim().TrimEnd('/');
                if (!Uri.TryCreate(url, UriKind.Absolute, out _))
                    throw new InvalidOperationException("La dirección del servidor no es válida (ejemplo: http://localhost:5068).");

                http?.Dispose();
                // 5 minutos: así se puede parar el servidor en un punto de interrupción e ir con F10
                // sin que el cliente corte la petición. Si el servidor está apagado, el error llega al instante.
                http = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
                api = new SportReserveApi(url, http);            // ← así se usa la clase generada

                await CargarInstalacionesAsync();
                conectado = true;
                lblEstado.Text = $"Conectado a {url} · {instalaciones.Count} instalaciones";
            });
            MostrarConexion(conectado);
            if (!conectado) return;
            await CargarDisponibilidadAsync(silencioso: true);
            await CargarMisReservasAsync();
        }

        private void MostrarConexion(bool conectado)
        {
            lblConexion.Text = conectado ? "●  Conectado" : "●  Sin conexión";
            lblConexion.ForeColor = conectado ? Color.FromArgb(46, 125, 50) : Color.FromArgb(211, 47, 47);
        }

        private string Usuario => txtUsuario.Text.Trim();

        private void txtUsuario_TextChanged(object? sender, EventArgs e) =>
            lblMisReservas.Text = $"Reservas de: {(Usuario.Length == 0 ? "—" : Usuario)}";

        private async void tabs_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (api == null) return;
            if (tabs.SelectedTab == tabMisReservas) await CargarMisReservasAsync();
            else if (tabs.SelectedTab == tabReservar) await CargarDisponibilidadAsync(silencioso: true);
            else if (tabs.SelectedTab == tabAdmin) await CargarTodasReservasAsync();
        }

        // ==================================================================
        //  Instalaciones (combo de reservas + tabla de administración)
        // ==================================================================

        private async Task CargarInstalacionesAsync()
        {
            // GET /api/instalaciones
            instalaciones = (await Api.ConsultarInstalacionesAsync()).ToList();

            int? seleccionada = (cmbInstalaciones.SelectedItem as Instalacion)?.Id;
            cmbInstalaciones.SelectedIndexChanged -= cmbInstalaciones_SelectedIndexChanged;
            cmbInstalaciones.DataSource = null;
            cmbInstalaciones.DisplayMember = nameof(Instalacion.Nombre);
            cmbInstalaciones.DataSource = instalaciones.ToList();
            int indice = instalaciones.FindIndex(i => i.Id == seleccionada);
            cmbInstalaciones.SelectedIndex = instalaciones.Count == 0 ? -1 : Math.Max(0, indice);
            cmbInstalaciones.SelectedIndexChanged += cmbInstalaciones_SelectedIndexChanged;
            MostrarInfoInstalacion();

            int? filaAdmin = InstalacionSeleccionadaAdmin()?.Id;
            dgvInstalaciones.DataSource = instalaciones.Select(i => new FilaInstalacion(i)).ToList();
            SeleccionarFila(dgvInstalaciones, filaAdmin);
            // Al cambiar el DataSource la rejilla lanza SelectionChanged con la fila 0;
            // volvemos a pintar el panel con la fila que de verdad queda seleccionada.
            if (!creandoInstalacion) MostrarInstalacionAdmin();
        }

        private void MostrarInfoInstalacion()
        {
            lblInfoInstalacion.Text = cmbInstalaciones.SelectedItem is Instalacion i
                ? $"{i.Tipo} · {i.PrecioHora:0.00} € la hora{(i.Activa ? "" : " · CERRADA (no admite reservas)")}"
                : "No hay instalaciones.";
        }

        // ==================================================================
        //  Pestaña RESERVAR
        // ==================================================================

        private async void cmbInstalaciones_SelectedIndexChanged(object? sender, EventArgs e)
        {
            MostrarInfoInstalacion();
            // Windows a veces lanza este evento sin que cambie la selección: solo recargamos si cambia de verdad
            if ((cmbInstalaciones.SelectedItem as Instalacion)?.Id == instalacionMostrada) return;
            horaSeleccionada = null;
            await CargarDisponibilidadAsync(silencioso: false);
        }

        private async void dtpFecha_ValueChanged(object? sender, EventArgs e)
        {
            if (dtpFecha.Value.Date == fechaMostrada) return;
            horaSeleccionada = null;
            await CargarDisponibilidadAsync(silencioso: false);
        }

        private async void btnActualizar_Click(object? sender, EventArgs e) =>
            await CargarDisponibilidadAsync(silencioso: false);

        /// <summary>Pide al servidor las horas libres y pinta un botón por hora.</summary>
        private async Task CargarDisponibilidadAsync(bool silencioso)
        {
            if (api == null || cmbInstalaciones.SelectedItem is not Instalacion instalacion) return;

            async Task Cargar()
            {
                // GET /api/reservas/disponibilidad?instalacionId=..&fecha=..
                var franjas = await Api.ConsultarDisponibilidadAsync(instalacion.Id, FechaApi(dtpFecha.Value), null);
                PintarHoras(instalacion, franjas.ToList());
                lblEstado.Text = $"Disponibilidad actualizada a las {DateTime.Now:HH:mm:ss}";
            }

            if (silencioso)
            {
                try { await Cargar(); }
                catch (Exception ex) { lblEstado.Text = "Error: " + MensajeError(ex); }
            }
            else
            {
                await EjecutarAsync("Consultando disponibilidad...", Cargar);
            }
        }

        private void PintarHoras(Instalacion instalacion, List<Franja> franjas)
        {
            instalacionMostrada = instalacion.Id;
            fechaMostrada = dtpFecha.Value.Date;
            flpHoras.SuspendLayout();
            flpHoras.Controls.Clear();
            foreach (Franja franja in franjas)
            {
                bool pasada = dtpFecha.Value.Date.AddHours(franja.Hora) <= DateTime.Now;
                string estado = franja.Disponible ? "Libre" : pasada || !instalacion.Activa ? "No disponible" : "Ocupada";

                var boton = new Button
                {
                    Text = $"{franja.Hora:00}:00 - {franja.Hora + 1:00}:00{Environment.NewLine}{estado}",
                    Tag = franja.Hora,
                    // LogicalToDeviceUnits: tamaño ajustado al zoom de la pantalla (125 %, 150 %...)
                    Size = new Size(LogicalToDeviceUnits(122), LogicalToDeviceUnits(64)),
                    Margin = new Padding(LogicalToDeviceUnits(5)),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Enabled = franja.Disponible,
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false
                };
                PintarBotonHora(boton, franja.Disponible, pasada || !instalacion.Activa, horaSeleccionada == franja.Hora);
                boton.Click += (_, _) => SeleccionarHora(franja.Hora);
                flpHoras.Controls.Add(boton);
            }
            flpHoras.ResumeLayout();

            if (horaSeleccionada is int h && !franjas.Any(f => f.Hora == h && f.Disponible))
                horaSeleccionada = null;   // alguien la ha reservado mientras tanto
            MostrarSeleccion();
        }

        /// <summary>Colores de cada hora: verde claro = libre, rojo claro = ocupada, gris = pasada o cerrada, verde = elegida.</summary>
        private static void PintarBotonHora(Button boton, bool libre, bool noDisponible, bool elegida)
        {
            (Color fondo, Color texto, Color borde) =
                elegida      ? (Verde, Color.White, Verde) :
                libre        ? (Color.FromArgb(218, 240, 230), Tinta, Color.FromArgb(160, 208, 185)) :
                noDisponible ? (Color.FromArgb(230, 233, 237), Color.FromArgb(120, 130, 140), Color.FromArgb(200, 207, 214)) :
                               (Color.FromArgb(248, 220, 216), Color.FromArgb(150, 40, 30), Color.FromArgb(230, 170, 160));
            boton.BackColor = fondo;
            boton.ForeColor = texto;
            boton.FlatAppearance.BorderColor = borde;
            boton.FlatAppearance.BorderSize = elegida ? 2 : 1;
        }

        /// <summary>Texto de la hora elegida con su precio.</summary>
        private void MostrarSeleccion()
        {
            decimal precio = (decimal)((cmbInstalaciones.SelectedItem as Instalacion)?.PrecioHora ?? 0);
            lblSeleccion.Text = horaSeleccionada is int h
                ? $"Hora seleccionada: {h:00}:00 - {h + 1:00}:00  ·  {precio:0.00} €"
                : "Hora seleccionada: ninguna";
            btnReservar.Enabled = horaSeleccionada != null;
        }

        private void SeleccionarHora(int hora)
        {
            horaSeleccionada = hora;
            foreach (Button b in flpHoras.Controls.OfType<Button>().Where(b => b.Enabled))
                PintarBotonHora(b, libre: true, noDisponible: false, elegida: (int)b.Tag! == hora);
            MostrarSeleccion();
        }

        private async void btnReservar_Click(object? sender, EventArgs e)
        {
            if (cmbInstalaciones.SelectedItem is not Instalacion instalacion || horaSeleccionada is not int hora) return;
            if (!ValidarUsuario()) return;

            await EjecutarAsync("Reservando...", async () =>
            {
                // POST /api/reservas → 201 Created (o ApiException con 409 si ya está ocupada)
                Reserva creada = await Api.CrearReservaAsync(new Reserva
                {
                    InstalacionId = instalacion.Id,
                    Usuario = Usuario,
                    Fecha = FechaApi(dtpFecha.Value),
                    Hora = hora
                });

                MessageBox.Show(this,
                    $"Reserva confirmada (nº {creada.Id}).\n\n{instalacion.Nombre}\n{creada.Fecha:dddd d 'de' MMMM} a las {creada.Hora:00}:00\nPrecio: {creada.Precio:0.00} €",
                    "Reserva confirmada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });

            horaSeleccionada = null;
            await CargarDisponibilidadAsync(silencioso: true);
        }

        /// <summary>
        /// DEMO DEL RECURSO COMPARTIDO: 20 reservas de la MISMA instalación, día y hora lanzadas A LA VEZ.
        /// El servidor solo debe aceptar UNA (201); las demás reciben 409 Conflict.
        /// </summary>
        private async void btnConcurrencia_Click(object? sender, EventArgs e)
        {
            if (cmbInstalaciones.SelectedItem is not Instalacion instalacion) return;
            int? hora = horaSeleccionada ?? flpHoras.Controls.OfType<Button>().Where(b => b.Enabled).Select(b => (int?)b.Tag).FirstOrDefault();
            if (hora is null)
            {
                MessageBox.Show(this, "No hay ninguna hora libre ese día. Elige otro día.", "Prueba de concurrencia");
                return;
            }

            await EjecutarAsync("Lanzando 20 reservas a la vez...", async () =>
            {
                DateTimeOffset fecha = FechaApi(dtpFecha.Value);

                // 1) Lanzamos las 20 peticiones SIN esperar a ninguna...
                var tareas = Enumerable.Range(1, 20).Select(async i =>
                {
                    try
                    {
                        await Api.CrearReservaAsync(new Reserva
                        {
                            InstalacionId = instalacion.Id,
                            Usuario = $"Demo-{i:00}",
                            Fecha = fecha,
                            Hora = hora.Value
                        });
                        return (Usuario: $"Demo-{i:00}", Codigo: 201);
                    }
                    catch (ApiException ex)
                    {
                        return (Usuario: $"Demo-{i:00}", Codigo: ex.StatusCode);
                    }
                }).ToList();

                // 2) ...y esperamos a que terminen TODAS (Task.WhenAll)
                var resultados = await Task.WhenAll(tareas);

                int aceptadas = resultados.Count(r => r.Codigo == 201);
                int rechazadas = resultados.Count(r => r.Codigo == 409);
                string ganador = resultados.FirstOrDefault(r => r.Codigo == 201).Usuario ?? "-";

                MessageBox.Show(this,
                    $"Se han enviado 20 reservas A LA VEZ para:\n{instalacion.Nombre} · {fecha:dd/MM/yyyy} · {hora:00}:00\n\n" +
                    $"Aceptadas (201 Created):   {aceptadas}   ← se la ha llevado {ganador}\n" +
                    $"Rechazadas (409 Conflict): {rechazadas}\n" +
                    $"Otros errores:             {20 - aceptadas - rechazadas}\n\n" +
                    (aceptadas == 1
                        ? "✔ Correcto: el acceso al recurso compartido (la base de datos) está bien controlado.\nNunca hay dos reservas de la misma hora."
                        : "✘ Resultado inesperado: revisa el servidor."),
                    "Prueba de concurrencia", MessageBoxButtons.OK,
                    aceptadas == 1 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            });

            horaSeleccionada = null;
            await CargarDisponibilidadAsync(silencioso: true);
        }

        // ==================================================================
        //  Pestaña MIS RESERVAS
        // ==================================================================

        private async void btnRefrescarMis_Click(object? sender, EventArgs e) => await CargarMisReservasAsync();

        private async Task CargarMisReservasAsync()
        {
            if (api == null) return;
            if (Usuario.Length == 0)
            {
                misReservas = new();
                dgvMisReservas.DataSource = null;
                return;
            }

            await EjecutarAsync("Cargando tus reservas...", async () =>
            {
                // GET /api/reservas?usuario=...
                int? seleccionada = ReservaSeleccionada()?.Id;
                misReservas = (await Api.ConsultarReservasAsync(Usuario)).ToList();
                var nombres = instalaciones.ToDictionary(i => i.Id, i => i.Nombre);
                dgvMisReservas.DataSource = misReservas
                    .Select(r => new FilaReserva(r, nombres.TryGetValue(r.InstalacionId, out var n) ? n : $"#{r.InstalacionId}"))
                    .ToList();
                SeleccionarFila(dgvMisReservas, seleccionada);
                lblEstado.Text = $"{misReservas.Count} reserva(s) de {Usuario}";
            });
            ActualizarPanelModificar();
        }

        private Reserva? ReservaSeleccionada()
        {
            if (dgvMisReservas.CurrentRow?.DataBoundItem is not FilaReserva fila) return null;
            return misReservas.FirstOrDefault(r => r.Id == fila.Id);
        }

        private async void dgvMisReservas_SelectionChanged(object? sender, EventArgs e) => await ActualizarPanelModificarAsync();

        private void ActualizarPanelModificar() => _ = ActualizarPanelModificarAsync();

        private async Task ActualizarPanelModificarAsync()
        {
            Reserva? r = ReservaSeleccionada();
            grpModificar.Enabled = r != null;
            if (r == null) { grpModificar.Text = "Reserva seleccionada: ninguna"; cmbNuevaHora.DataSource = null; return; }

            grpModificar.Text = $"Reserva seleccionada: nº {r.Id}";
            DateTime fecha = r.Fecha.Date < DateTime.Today ? DateTime.Today : r.Fecha.Date;
            dtpNuevaFecha.ValueChanged -= dtpNuevaFecha_ValueChanged;
            dtpNuevaFecha.Value = fecha;
            dtpNuevaFecha.ValueChanged += dtpNuevaFecha_ValueChanged;
            await CargarHorasNuevasAsync(r);
        }

        private async void dtpNuevaFecha_ValueChanged(object? sender, EventArgs e)
        {
            if (ReservaSeleccionada() is Reserva r) await CargarHorasNuevasAsync(r);
        }

        /// <summary>Horas libres para mover la reserva (la propia reserva no cuenta como ocupada).</summary>
        private async Task CargarHorasNuevasAsync(Reserva r)
        {
            try
            {
                var franjas = await Api.ConsultarDisponibilidadAsync(r.InstalacionId, FechaApi(dtpNuevaFecha.Value), r.Id);
                var libres = franjas.Where(f => f.Disponible).Select(f => f.Hora).ToList();
                cmbNuevaHora.DataSource = libres.Select(h => $"{h:00}:00").ToList();
                int actual = libres.IndexOf(r.Hora);
                if (actual >= 0 && dtpNuevaFecha.Value.Date == r.Fecha.Date) cmbNuevaHora.SelectedIndex = actual;
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Error: " + MensajeError(ex);
            }
        }

        private async void btnGuardarCambio_Click(object? sender, EventArgs e)
        {
            if (ReservaSeleccionada() is not Reserva r || cmbNuevaHora.SelectedItem is not string textoHora) return;
            int nuevaHora = int.Parse(textoHora[..2]);

            await EjecutarAsync("Guardando el cambio...", async () =>
            {
                // PUT /api/reservas/{id}
                await Api.ModificarReservaAsync(r.Id, new Reserva
                {
                    InstalacionId = r.InstalacionId,
                    Usuario = r.Usuario,
                    Fecha = FechaApi(dtpNuevaFecha.Value),
                    Hora = nuevaHora
                });
                lblEstado.Text = $"Reserva nº {r.Id} cambiada al {dtpNuevaFecha.Value:dd/MM/yyyy} a las {nuevaHora:00}:00";
            });
            await CargarMisReservasAsync();
        }

        private async void btnCancelarReserva_Click(object? sender, EventArgs e)
        {
            if (ReservaSeleccionada() is not Reserva r) return;
            if (MessageBox.Show(this, $"¿Cancelar la reserva nº {r.Id} del {r.Fecha:dd/MM/yyyy} a las {r.Hora:00}:00?",
                    "Cancelar reserva", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            // DELETE /api/reservas/{id}
            await EjecutarAsync("Cancelando...", () => Api.EliminarReservaAsync(r.Id));
            await CargarMisReservasAsync();
        }

        // ==================================================================
        //  Pestaña ADMINISTRACIÓN (CRUD de instalaciones)
        // ==================================================================

        private Instalacion? InstalacionSeleccionadaAdmin()
        {
            if (dgvInstalaciones.CurrentRow?.DataBoundItem is not FilaInstalacion fila) return null;
            return instalaciones.FirstOrDefault(i => i.Id == fila.Id);
        }

        private void dgvInstalaciones_SelectionChanged(object? sender, EventArgs e) => MostrarInstalacionAdmin();

        /// <summary>Copia la instalación de la fila seleccionada al panel de edición.</summary>
        private void MostrarInstalacionAdmin()
        {
            if (InstalacionSeleccionadaAdmin() is not Instalacion i) return;
            creandoInstalacion = false;
            txtNombreInst.Text = i.Nombre;
            cmbTipo.SelectedItem = i.Tipo;
            numPrecio.Value = Math.Min(numPrecio.Maximum, (decimal)i.PrecioHora);
            chkActiva.Checked = i.Activa;
            grpInstalacion.Text = $"Instalación nº {i.Id}";
        }

        private void btnNuevaInst_Click(object? sender, EventArgs e)
        {
            dgvInstalaciones.ClearSelection();
            dgvInstalaciones.CurrentCell = null;
            txtNombreInst.Clear();
            cmbTipo.SelectedIndex = 0;
            numPrecio.Value = 10;
            chkActiva.Checked = true;
            grpInstalacion.Text = "Nueva instalación";
            creandoInstalacion = true;
            txtNombreInst.Focus();
        }

        private async void btnGuardarInst_Click(object? sender, EventArgs e)
        {
            var datos = new Instalacion
            {
                Nombre = txtNombreInst.Text.Trim(),
                Tipo = (TipoInstalacion)cmbTipo.SelectedItem!,
                PrecioHora = (double)Math.Round(numPrecio.Value, 2),   // € con 2 decimales
                Activa = chkActiva.Checked
            };
            Instalacion? seleccionada = creandoInstalacion ? null : InstalacionSeleccionadaAdmin();

            await EjecutarAsync("Guardando instalación...", async () =>
            {
                if (seleccionada == null)
                {
                    Instalacion nueva = await Api.CrearInstalacionAsync(datos);                 // POST
                    lblEstado.Text = $"Instalación creada con el nº {nueva.Id}";
                    creandoInstalacion = false;
                }
                else
                {
                    datos.Id = seleccionada.Id;
                    await Api.ModificarInstalacionAsync(seleccionada.Id, datos);              // PUT
                    lblEstado.Text = $"Instalación nº {seleccionada.Id} modificada";
                }
                await CargarInstalacionesAsync();
            });
        }

        private async void btnEliminarInst_Click(object? sender, EventArgs e)
        {
            if (InstalacionSeleccionadaAdmin() is not Instalacion i) return;
            if (MessageBox.Show(this, $"¿Eliminar «{i.Nombre}»?", "Eliminar instalación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            await EjecutarAsync("Eliminando...", async () =>
            {
                await Api.EliminarInstalacionAsync(i.Id);                                     // DELETE
                await CargarInstalacionesAsync();
                btnNuevaInst_Click(this, EventArgs.Empty);
            });
        }

        // ==================================================================
        //  Administración: TODAS las reservas (de cualquier usuario)
        // ==================================================================

        private async void btnRefrescarTodas_Click(object? sender, EventArgs e) => await CargarTodasReservasAsync();

        private async Task CargarTodasReservasAsync()
        {
            if (api == null) return;
            await EjecutarAsync("Cargando todas las reservas...", async () =>
            {
                // GET /api/reservas  (sin ?usuario= → devuelve las de todos)
                int? seleccionada = ReservaSeleccionadaAdmin()?.Id;
                todasReservas = (await Api.ConsultarReservasAsync(null)).ToList();
                var nombres = instalaciones.ToDictionary(i => i.Id, i => i.Nombre);
                dgvTodasReservas.DataSource = todasReservas
                    .Select(r => new FilaReservaAdmin(r, nombres.TryGetValue(r.InstalacionId, out var n) ? n : $"#{r.InstalacionId}"))
                    .ToList();
                SeleccionarFila(dgvTodasReservas, seleccionada);
                lblTodas.Text = $"TODAS LAS RESERVAS ({todasReservas.Count})";
            });
            btnCancelarTodas.Enabled = ReservaSeleccionadaAdmin() != null;
        }

        private Reserva? ReservaSeleccionadaAdmin()
        {
            if (dgvTodasReservas.CurrentRow?.DataBoundItem is not FilaReservaAdmin fila) return null;
            return todasReservas.FirstOrDefault(r => r.Id == fila.Id);
        }

        private void dgvTodasReservas_SelectionChanged(object? sender, EventArgs e) =>
            btnCancelarTodas.Enabled = ReservaSeleccionadaAdmin() != null;

        private async void btnCancelarTodas_Click(object? sender, EventArgs e)
        {
            if (ReservaSeleccionadaAdmin() is not Reserva r) return;
            if (MessageBox.Show(this, $"¿Cancelar la reserva nº {r.Id} de {r.Usuario} ({r.Fecha:dd/MM/yyyy}, {r.Hora:00}:00)?",
                    "Cancelar reserva (administración)", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            // DELETE /api/reservas/{id}
            await EjecutarAsync("Cancelando...", () => Api.EliminarReservaAsync(r.Id));
            await CargarTodasReservasAsync();
        }

        // ==================================================================
        //  Utilidades
        // ==================================================================

        private SportReserveApi Api => api ?? throw new InvalidOperationException("Primero conecta con el servidor.");

        /// <summary>Las fechas de tipo "date" del OpenAPI se generan como DateTimeOffset (solo cuenta el día).</summary>
        private static DateTimeOffset FechaApi(DateTime fecha) => new DateTimeOffset(fecha.Date);

        private bool ValidarUsuario()
        {
            if (Usuario.Length > 0) return true;
            MessageBox.Show(this, "Escribe tu nombre de usuario arriba.", "Usuario", MessageBoxButtons.OK, MessageBoxIcon.Information);
            txtUsuario.Focus();
            return false;
        }

        /// <summary>Aspecto común de las tablas: cabecera oscura, filas alternas y altura cómoda.</summary>
        private void EstilarTabla(DataGridView tabla)
        {
            tabla.EnableHeadersVisualStyles = false;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Tinta;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tinta;
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = LogicalToDeviceUnits(36);
            tabla.RowTemplate.Height = LogicalToDeviceUnits(30);
            tabla.AlternatingRowsDefaultCellStyle.BackColor = Fondo;
            tabla.DefaultCellStyle.SelectionBackColor = Verde;
            tabla.DefaultCellStyle.SelectionForeColor = Color.White;
            tabla.GridColor = Color.FromArgb(220, 226, 230);
        }

        private static void SeleccionarFila(DataGridView grid, int? id)
        {
            if (id == null) return;
            foreach (DataGridViewRow fila in grid.Rows)
            {
                if (fila.DataBoundItem is IConId c && c.Id == id)
                {
                    grid.CurrentCell = fila.Cells[0];
                    return;
                }
            }
        }

        /// <summary>
        /// Ejecuta una operación contra la API mostrando el estado, el cursor de espera
        /// y los errores. Los errores HTTP llegan como ApiException (generada por NSwag).
        /// </summary>
        private async Task EjecutarAsync(string mensaje, Func<Task> accion)
        {
            ocupado = true;
            UseWaitCursor = true;
            lblEstado.Text = mensaje;
            try
            {
                await accion();
                if (lblEstado.Text == mensaje) lblEstado.Text = "Listo";
            }
            catch (Exception ex)
            {
                string texto = MensajeError(ex);
                lblEstado.Text = "Error: " + texto;
                if (ex is HttpRequestException || ex is TaskCanceledException) MostrarConexion(false);
                MessageBox.Show(this, texto, "No se ha podido completar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                UseWaitCursor = false;
                ocupado = false;
            }
        }

        /// <summary>Convierte cualquier error en un texto para el usuario.</summary>
        private static string MensajeError(Exception ex) => ex switch
        {
            // El servidor devuelve ProblemDetails: el mensaje está en "detail"
            ApiException<ProblemDetails> api when !string.IsNullOrEmpty(api.Result?.Detail) =>
                $"{api.Result!.Detail} (HTTP {api.StatusCode})",
            ApiException api => $"El servidor respondió HTTP {api.StatusCode}.",
            HttpRequestException => "No se puede conectar con el servidor. ¿Está arrancado?",
            TaskCanceledException => "El servidor tarda demasiado en responder.",
            _ => ex.Message
        };

        // ==================================================================
        //  Filas que se muestran en las tablas (DataGridView)
        // ==================================================================

        internal interface IConId { int Id { get; } }

        internal sealed class FilaReserva : IConId
        {
            public FilaReserva(Reserva r, string instalacion)
            {
                Id = r.Id;
                Instalacion = instalacion;
                Fecha = r.Fecha.ToString("ddd dd/MM/yyyy");
                Hora = $"{r.Hora:00}:00 - {r.Hora + 1:00}:00";
                Precio = $"{r.Precio:0.00} €";
                Estado = r.Fecha.Date.AddHours(r.Hora) <= DateTime.Now ? "Pasada" : "Próxima";
            }

            [DisplayName("Nº")] public int Id { get; }
            [DisplayName("Instalación")] public string Instalacion { get; }
            [DisplayName("Día")] public string Fecha { get; }
            [DisplayName("Hora")] public string Hora { get; }
            [DisplayName("Precio")] public string Precio { get; }
            [DisplayName("Estado")] public string Estado { get; }
        }

        internal sealed class FilaReservaAdmin : IConId
        {
            public FilaReservaAdmin(Reserva r, string instalacion)
            {
                Id = r.Id;
                Usuario = r.Usuario;
                Instalacion = instalacion;
                Fecha = r.Fecha.ToString("ddd dd/MM/yyyy");
                Hora = $"{r.Hora:00}:00 - {r.Hora + 1:00}:00";
                Precio = $"{r.Precio:0.00} €";
            }

            [DisplayName("Nº")] public int Id { get; }
            [DisplayName("Usuario")] public string Usuario { get; }
            [DisplayName("Instalación")] public string Instalacion { get; }
            [DisplayName("Día")] public string Fecha { get; }
            [DisplayName("Hora")] public string Hora { get; }
            [DisplayName("Importe")] public string Precio { get; }
        }

        internal sealed class FilaInstalacion : IConId
        {
            public FilaInstalacion(Instalacion i)
            {
                Id = i.Id;
                Nombre = i.Nombre;
                Tipo = i.Tipo.ToString();
                Precio = $"{i.PrecioHora:0.00} €";
                Activa = i.Activa ? "Sí" : "No";
            }

            [DisplayName("Nº")] public int Id { get; }
            [DisplayName("Nombre")] public string Nombre { get; }
            [DisplayName("Deporte")] public string Tipo { get; }
            [DisplayName("Precio/hora")] public string Precio { get; }
            [DisplayName("Activa")] public string Activa { get; }
        }
    }
}
