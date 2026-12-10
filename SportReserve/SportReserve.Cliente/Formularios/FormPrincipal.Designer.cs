#nullable disable

namespace SportReserve.Cliente.Formularios
{
    partial class FormPrincipal
    {
        /// <summary>Variable del diseñador necesaria.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Limpiar los recursos que se estén usando.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>Método necesario para admitir el Diseñador (doble clic en FormPrincipal.cs para abrirlo).</summary>
        private void InitializeComponent()
        {
            this.panelCabecera = new System.Windows.Forms.Panel();
            this.panelConexion = new System.Windows.Forms.FlowLayoutPanel();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabReservar = new System.Windows.Forms.TabPage();
            this.tabMisReservas = new System.Windows.Forms.TabPage();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblEstado = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblServidor = new System.Windows.Forms.Label();
            this.txtServidor = new System.Windows.Forms.TextBox();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.btnConectar = new System.Windows.Forms.Button();
            this.lblConexion = new System.Windows.Forms.Label();
            this.tlpReservar = new System.Windows.Forms.TableLayoutPanel();
            this.grpEleccion = new System.Windows.Forms.GroupBox();
            this.grpHoras = new System.Windows.Forms.GroupBox();
            this.lblInstalacion = new System.Windows.Forms.Label();
            this.cmbInstalaciones = new System.Windows.Forms.ComboBox();
            this.lblInfoInstalacion = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.chkAutoRefresco = new System.Windows.Forms.CheckBox();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.grpConcurrencia = new System.Windows.Forms.GroupBox();
            this.lblDemo = new System.Windows.Forms.Label();
            this.btnConcurrencia = new System.Windows.Forms.Button();
            this.flpHoras = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLeyenda = new System.Windows.Forms.Label();
            this.panelReservar = new System.Windows.Forms.Panel();
            this.lblSeleccion = new System.Windows.Forms.Label();
            this.btnReservar = new System.Windows.Forms.Button();
            this.panelMisArriba = new System.Windows.Forms.Panel();
            this.lblMisReservas = new System.Windows.Forms.Label();
            this.btnRefrescarMis = new System.Windows.Forms.Button();
            this.dgvMisReservas = new System.Windows.Forms.DataGridView();
            this.grpModificar = new System.Windows.Forms.GroupBox();
            this.lblNuevaFecha = new System.Windows.Forms.Label();
            this.dtpNuevaFecha = new System.Windows.Forms.DateTimePicker();
            this.lblNuevaHora = new System.Windows.Forms.Label();
            this.cmbNuevaHora = new System.Windows.Forms.ComboBox();
            this.btnGuardarCambio = new System.Windows.Forms.Button();
            this.btnCancelarReserva = new System.Windows.Forms.Button();
            this.tlpAdmin = new System.Windows.Forms.TableLayoutPanel();
            this.panelInst = new System.Windows.Forms.Panel();
            this.lblTituloInst = new System.Windows.Forms.Label();
            this.dgvInstalaciones = new System.Windows.Forms.DataGridView();
            this.grpInstalacion = new System.Windows.Forms.GroupBox();
            this.panelTodas = new System.Windows.Forms.Panel();
            this.panelTodasArriba = new System.Windows.Forms.Panel();
            this.lblTodas = new System.Windows.Forms.Label();
            this.dgvTodasReservas = new System.Windows.Forms.DataGridView();
            this.btnRefrescarTodas = new System.Windows.Forms.Button();
            this.btnCancelarTodas = new System.Windows.Forms.Button();
            this.lblNombreInst = new System.Windows.Forms.Label();
            this.txtNombreInst = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.lblPrecio = new System.Windows.Forms.Label();
            this.numPrecio = new System.Windows.Forms.NumericUpDown();
            this.chkActiva = new System.Windows.Forms.CheckBox();
            this.btnNuevaInst = new System.Windows.Forms.Button();
            this.btnGuardarInst = new System.Windows.Forms.Button();
            this.btnEliminarInst = new System.Windows.Forms.Button();
            this.lblAdminAyuda = new System.Windows.Forms.Label();
            this.panelCabecera.SuspendLayout();
            this.panelConexion.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabReservar.SuspendLayout();
            this.tabMisReservas.SuspendLayout();
            this.tabAdmin.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.tlpReservar.SuspendLayout();
            this.grpEleccion.SuspendLayout();
            this.grpHoras.SuspendLayout();
            this.grpConcurrencia.SuspendLayout();
            this.panelReservar.SuspendLayout();
            this.panelMisArriba.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMisReservas)).BeginInit();
            this.grpModificar.SuspendLayout();
            this.tlpAdmin.SuspendLayout();
            this.panelInst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstalaciones)).BeginInit();
            this.grpInstalacion.SuspendLayout();
            this.panelTodas.SuspendLayout();
            this.panelTodasArriba.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodasReservas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).BeginInit();
            this.SuspendLayout();
            //
            // panelCabecera
            //
            this.panelCabecera.BackColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.panelCabecera.Controls.Add(this.lblTitulo);
            this.panelCabecera.Controls.Add(this.lblSubtitulo);
            this.panelCabecera.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelCabecera.Location = new System.Drawing.Point(0, 0);
            this.panelCabecera.Name = "panelCabecera";
            this.panelCabecera.Size = new System.Drawing.Size(1120, 72);
            this.panelCabecera.TabIndex = 1;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(18, 6);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "SPORTRESERVE";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(170, 195, 205);
            this.lblSubtitulo.Location = new System.Drawing.Point(21, 45);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.TabIndex = 3;
            this.lblSubtitulo.Text = "Gestión de instalaciones deportivas  ·  Cliente Windows Forms que consume la API REST mediante OpenAPI";
            //
            // panelConexion
            //
            this.panelConexion.BackColor = System.Drawing.Color.FromArgb(226, 234, 238);
            this.panelConexion.Controls.Add(this.lblServidor);
            this.panelConexion.Controls.Add(this.txtServidor);
            this.panelConexion.Controls.Add(this.lblUsuario);
            this.panelConexion.Controls.Add(this.txtUsuario);
            this.panelConexion.Controls.Add(this.btnConectar);
            this.panelConexion.Controls.Add(this.lblConexion);
            this.panelConexion.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelConexion.Location = new System.Drawing.Point(0, 72);
            this.panelConexion.Name = "panelConexion";
            this.panelConexion.Padding = new System.Windows.Forms.Padding(12, 9, 12, 6);
            this.panelConexion.Size = new System.Drawing.Size(1120, 50);
            this.panelConexion.TabIndex = 4;
            //
            // lblServidor
            //
            this.lblServidor.AutoSize = true;
            this.lblServidor.Location = new System.Drawing.Point(15, 15);
            this.lblServidor.Name = "lblServidor";
            this.lblServidor.TabIndex = 5;
            this.lblServidor.Text = "Servidor:";
            this.lblServidor.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            //
            // txtServidor
            //
            this.txtServidor.Location = new System.Drawing.Point(85, 12);
            this.txtServidor.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.txtServidor.Name = "txtServidor";
            this.txtServidor.Size = new System.Drawing.Size(230, 25);
            this.txtServidor.TabIndex = 6;
            this.txtServidor.Text = "http://localhost:5068";
            //
            // lblUsuario
            //
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(336, 15);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.TabIndex = 7;
            this.lblUsuario.Text = "Usuario:";
            this.lblUsuario.Margin = new System.Windows.Forms.Padding(3, 6, 3, 0);
            //
            // txtUsuario
            //
            this.txtUsuario.Location = new System.Drawing.Point(402, 12);
            this.txtUsuario.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.txtUsuario.MaxLength = 40;
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(170, 25);
            this.txtUsuario.TabIndex = 8;
            this.txtUsuario.TextChanged += new System.EventHandler(this.txtUsuario_TextChanged);
            //
            // btnConectar
            //
            this.btnConectar.BackColor = System.Drawing.Color.FromArgb(15, 112, 89);
            this.btnConectar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConectar.FlatAppearance.BorderSize = 0;
            this.btnConectar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConectar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnConectar.ForeColor = System.Drawing.Color.White;
            this.btnConectar.Location = new System.Drawing.Point(593, 10);
            this.btnConectar.Name = "btnConectar";
            this.btnConectar.Size = new System.Drawing.Size(120, 30);
            this.btnConectar.TabIndex = 9;
            this.btnConectar.Text = "Conectar";
            this.btnConectar.UseVisualStyleBackColor = false;
            this.btnConectar.Click += new System.EventHandler(this.btnConectar_Click);
            //
            // lblConexion
            //
            this.lblConexion.AutoSize = true;
            this.lblConexion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblConexion.ForeColor = System.Drawing.Color.FromArgb(96, 110, 128);
            this.lblConexion.Location = new System.Drawing.Point(734, 15);
            this.lblConexion.Name = "lblConexion";
            this.lblConexion.TabIndex = 10;
            this.lblConexion.Text = "●  Sin conectar";
            this.lblConexion.Margin = new System.Windows.Forms.Padding(12, 6, 3, 0);
            //
            // tabs
            //
            this.tabs.Controls.Add(this.tabReservar);
            this.tabs.Controls.Add(this.tabMisReservas);
            this.tabs.Controls.Add(this.tabAdmin);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabs.Location = new System.Drawing.Point(0, 122);
            this.tabs.Name = "tabs";
            this.tabs.Padding = new System.Drawing.Point(16, 6);
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(1120, 576);
            this.tabs.TabIndex = 11;
            this.tabs.SelectedIndexChanged += new System.EventHandler(this.tabs_SelectedIndexChanged);
            //
            // tabReservar
            //
            this.tabReservar.BackColor = System.Drawing.Color.FromArgb(241, 246, 248);
            this.tabReservar.Controls.Add(this.tlpReservar);
            this.tabReservar.Location = new System.Drawing.Point(4, 32);
            this.tabReservar.Name = "tabReservar";
            this.tabReservar.Padding = new System.Windows.Forms.Padding(10);
            this.tabReservar.Size = new System.Drawing.Size(1112, 540);
            this.tabReservar.TabIndex = 12;
            this.tabReservar.Text = "Reservar";
            //
            // tlpReservar
            //
            this.tlpReservar.ColumnCount = 2;
            this.tlpReservar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpReservar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.tlpReservar.Controls.Add(this.grpEleccion, 0, 0);
            this.tlpReservar.Controls.Add(this.grpHoras, 1, 0);
            this.tlpReservar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpReservar.Location = new System.Drawing.Point(10, 10);
            this.tlpReservar.Name = "tlpReservar";
            this.tlpReservar.RowCount = 1;
            this.tlpReservar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpReservar.Size = new System.Drawing.Size(1092, 520);
            this.tlpReservar.TabIndex = 13;
            //
            // grpEleccion
            //
            this.grpEleccion.Controls.Add(this.lblInstalacion);
            this.grpEleccion.Controls.Add(this.cmbInstalaciones);
            this.grpEleccion.Controls.Add(this.lblInfoInstalacion);
            this.grpEleccion.Controls.Add(this.lblFecha);
            this.grpEleccion.Controls.Add(this.dtpFecha);
            this.grpEleccion.Controls.Add(this.chkAutoRefresco);
            this.grpEleccion.Controls.Add(this.btnActualizar);
            this.grpEleccion.Controls.Add(this.grpConcurrencia);
            this.grpEleccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEleccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpEleccion.Name = "grpEleccion";
            this.grpEleccion.Padding = new System.Windows.Forms.Padding(12);
            this.grpEleccion.Size = new System.Drawing.Size(387, 514);
            this.grpEleccion.TabIndex = 14;
            this.grpEleccion.Text = "1. Instalación y día";
            //
            // lblInstalacion
            //
            this.lblInstalacion.AutoSize = true;
            this.lblInstalacion.Location = new System.Drawing.Point(16, 30);
            this.lblInstalacion.Name = "lblInstalacion";
            this.lblInstalacion.TabIndex = 15;
            this.lblInstalacion.Text = "Instalación";
            //
            // cmbInstalaciones
            //
            this.cmbInstalaciones.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.cmbInstalaciones.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInstalaciones.FormattingEnabled = true;
            this.cmbInstalaciones.Location = new System.Drawing.Point(16, 54);
            this.cmbInstalaciones.Name = "cmbInstalaciones";
            this.cmbInstalaciones.Size = new System.Drawing.Size(352, 25);
            this.cmbInstalaciones.TabIndex = 16;
            this.cmbInstalaciones.SelectedIndexChanged += new System.EventHandler(this.cmbInstalaciones_SelectedIndexChanged);
            //
            // lblInfoInstalacion
            //
            this.lblInfoInstalacion.ForeColor = System.Drawing.Color.FromArgb(96, 110, 128);
            this.lblInfoInstalacion.Location = new System.Drawing.Point(16, 88);
            this.lblInfoInstalacion.Name = "lblInfoInstalacion";
            this.lblInfoInstalacion.Size = new System.Drawing.Size(352, 44);
            this.lblInfoInstalacion.TabIndex = 17;
            this.lblInfoInstalacion.Text = "";
            this.lblInfoInstalacion.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            //
            // lblFecha
            //
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(16, 140);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.TabIndex = 18;
            this.lblFecha.Text = "Día";
            //
            // dtpFecha
            //
            this.dtpFecha.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpFecha.Location = new System.Drawing.Point(16, 164);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(352, 25);
            this.dtpFecha.TabIndex = 19;
            this.dtpFecha.ValueChanged += new System.EventHandler(this.dtpFecha_ValueChanged);
            //
            // chkAutoRefresco
            //
            this.chkAutoRefresco.AutoSize = true;
            this.chkAutoRefresco.Checked = true;
            this.chkAutoRefresco.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRefresco.Location = new System.Drawing.Point(16, 204);
            this.chkAutoRefresco.Name = "chkAutoRefresco";
            this.chkAutoRefresco.TabIndex = 20;
            this.chkAutoRefresco.Text = "Actualizar automáticamente cada 5 segundos";
            this.chkAutoRefresco.UseVisualStyleBackColor = true;
            //
            // btnActualizar
            //
            this.btnActualizar.Location = new System.Drawing.Point(16, 236);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(170, 34);
            this.btnActualizar.TabIndex = 21;
            this.btnActualizar.Text = "Actualizar ahora";
            this.btnActualizar.BackColor = System.Drawing.Color.White;
            this.btnActualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 207, 214);
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.ForeColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            //
            // grpConcurrencia
            //
            this.grpConcurrencia.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.grpConcurrencia.Controls.Add(this.lblDemo);
            this.grpConcurrencia.Controls.Add(this.btnConcurrencia);
            this.grpConcurrencia.Location = new System.Drawing.Point(16, 292);
            this.grpConcurrencia.Name = "grpConcurrencia";
            this.grpConcurrencia.Size = new System.Drawing.Size(352, 176);
            this.grpConcurrencia.TabIndex = 22;
            this.grpConcurrencia.Text = "Prueba de concurrencia (recurso compartido)";
            //
            // lblDemo
            //
            this.lblDemo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.lblDemo.ForeColor = System.Drawing.Color.FromArgb(96, 110, 128);
            this.lblDemo.Location = new System.Drawing.Point(12, 26);
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.Size = new System.Drawing.Size(326, 84);
            this.lblDemo.TabIndex = 23;
            this.lblDemo.Text = "Lanza 20 reservas A LA VEZ (Task.WhenAll) de la misma instalación, día y hora. Solo una debe conseguirlo: las demás reciben 409 Conflict.";
            //
            // btnConcurrencia
            //
            this.btnConcurrencia.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.btnConcurrencia.BackColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.btnConcurrencia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConcurrencia.FlatAppearance.BorderSize = 0;
            this.btnConcurrencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConcurrencia.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnConcurrencia.ForeColor = System.Drawing.Color.White;
            this.btnConcurrencia.Location = new System.Drawing.Point(12, 116);
            this.btnConcurrencia.Name = "btnConcurrencia";
            this.btnConcurrencia.Size = new System.Drawing.Size(326, 42);
            this.btnConcurrencia.TabIndex = 24;
            this.btnConcurrencia.Text = "Lanzar 20 reservas a la vez";
            this.btnConcurrencia.UseVisualStyleBackColor = false;
            this.btnConcurrencia.Click += new System.EventHandler(this.btnConcurrencia_Click);
            //
            // grpHoras
            //
            this.grpHoras.Controls.Add(this.flpHoras);
            this.grpHoras.Controls.Add(this.lblLeyenda);
            this.grpHoras.Controls.Add(this.panelReservar);
            this.grpHoras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpHoras.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.grpHoras.Name = "grpHoras";
            this.grpHoras.Padding = new System.Windows.Forms.Padding(12, 6, 12, 8);
            this.grpHoras.Size = new System.Drawing.Size(693, 514);
            this.grpHoras.TabIndex = 25;
            this.grpHoras.Text = "2. Elige una hora";
            //
            // flpHoras
            //
            this.flpHoras.AutoScroll = true;
            this.flpHoras.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpHoras.Name = "flpHoras";
            this.flpHoras.Padding = new System.Windows.Forms.Padding(4);
            this.flpHoras.Size = new System.Drawing.Size(669, 392);
            this.flpHoras.TabIndex = 26;
            //
            // lblLeyenda
            //
            this.lblLeyenda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLeyenda.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblLeyenda.ForeColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.lblLeyenda.Name = "lblLeyenda";
            this.lblLeyenda.Size = new System.Drawing.Size(669, 30);
            this.lblLeyenda.TabIndex = 27;
            this.lblLeyenda.Text = "HORARIOS  ·  09:00 a 21:00, sesiones de 1 hora  ·  Verde = libre  ·  Rojo = ocupada  ·  Gris = pasada o cerrada";
            this.lblLeyenda.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelReservar
            //
            this.panelReservar.Controls.Add(this.lblSeleccion);
            this.panelReservar.Controls.Add(this.btnReservar);
            this.panelReservar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelReservar.Name = "panelReservar";
            this.panelReservar.Size = new System.Drawing.Size(669, 66);
            this.panelReservar.TabIndex = 28;
            //
            // lblSeleccion
            //
            this.lblSeleccion.AutoSize = true;
            this.lblSeleccion.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblSeleccion.Location = new System.Drawing.Point(4, 22);
            this.lblSeleccion.Name = "lblSeleccion";
            this.lblSeleccion.TabIndex = 29;
            this.lblSeleccion.Text = "Hora seleccionada: ninguna";
            //
            // btnReservar
            //
            this.btnReservar.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnReservar.BackColor = System.Drawing.Color.FromArgb(15, 112, 89);
            this.btnReservar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReservar.FlatAppearance.BorderSize = 0;
            this.btnReservar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReservar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnReservar.ForeColor = System.Drawing.Color.White;
            this.btnReservar.Location = new System.Drawing.Point(479, 12);
            this.btnReservar.Name = "btnReservar";
            this.btnReservar.Size = new System.Drawing.Size(190, 44);
            this.btnReservar.TabIndex = 30;
            this.btnReservar.Text = "Confirmar reserva";
            this.btnReservar.UseVisualStyleBackColor = false;
            this.btnReservar.Click += new System.EventHandler(this.btnReservar_Click);
            //
            // dgvMisReservas
            //
            this.dgvMisReservas.AllowUserToAddRows = false;
            this.dgvMisReservas.AllowUserToDeleteRows = false;
            this.dgvMisReservas.AllowUserToResizeRows = false;
            this.dgvMisReservas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMisReservas.BackgroundColor = System.Drawing.Color.White;
            this.dgvMisReservas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMisReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMisReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMisReservas.MultiSelect = false;
            this.dgvMisReservas.Name = "dgvMisReservas";
            this.dgvMisReservas.ReadOnly = true;
            this.dgvMisReservas.RowHeadersVisible = false;
            this.dgvMisReservas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMisReservas.TabIndex = 31;
            this.dgvMisReservas.SelectionChanged += new System.EventHandler(this.dgvMisReservas_SelectionChanged);
            //
            // tabMisReservas
            //
            this.tabMisReservas.BackColor = System.Drawing.Color.FromArgb(241, 246, 248);
            this.tabMisReservas.Controls.Add(this.dgvMisReservas);
            this.tabMisReservas.Controls.Add(this.panelMisArriba);
            this.tabMisReservas.Controls.Add(this.grpModificar);
            this.tabMisReservas.Location = new System.Drawing.Point(4, 32);
            this.tabMisReservas.Name = "tabMisReservas";
            this.tabMisReservas.Padding = new System.Windows.Forms.Padding(10);
            this.tabMisReservas.Size = new System.Drawing.Size(1112, 540);
            this.tabMisReservas.TabIndex = 32;
            this.tabMisReservas.Text = "Mis reservas";
            //
            // panelMisArriba
            //
            this.panelMisArriba.Controls.Add(this.lblMisReservas);
            this.panelMisArriba.Controls.Add(this.btnRefrescarMis);
            this.panelMisArriba.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelMisArriba.Name = "panelMisArriba";
            this.panelMisArriba.Size = new System.Drawing.Size(1092, 50);
            this.panelMisArriba.TabIndex = 33;
            //
            // lblMisReservas
            //
            this.lblMisReservas.AutoSize = true;
            this.lblMisReservas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMisReservas.Location = new System.Drawing.Point(0, 14);
            this.lblMisReservas.Name = "lblMisReservas";
            this.lblMisReservas.TabIndex = 34;
            this.lblMisReservas.Text = "Reservas de: —";
            //
            // btnRefrescarMis
            //
            this.btnRefrescarMis.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnRefrescarMis.Location = new System.Drawing.Point(942, 8);
            this.btnRefrescarMis.Name = "btnRefrescarMis";
            this.btnRefrescarMis.Size = new System.Drawing.Size(150, 34);
            this.btnRefrescarMis.TabIndex = 35;
            this.btnRefrescarMis.Text = "Actualizar";
            this.btnRefrescarMis.BackColor = System.Drawing.Color.White;
            this.btnRefrescarMis.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 207, 214);
            this.btnRefrescarMis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefrescarMis.ForeColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.btnRefrescarMis.UseVisualStyleBackColor = false;
            this.btnRefrescarMis.Click += new System.EventHandler(this.btnRefrescarMis_Click);
            //
            // grpModificar
            //
            this.grpModificar.Controls.Add(this.lblNuevaFecha);
            this.grpModificar.Controls.Add(this.dtpNuevaFecha);
            this.grpModificar.Controls.Add(this.lblNuevaHora);
            this.grpModificar.Controls.Add(this.cmbNuevaHora);
            this.grpModificar.Controls.Add(this.btnGuardarCambio);
            this.grpModificar.Controls.Add(this.btnCancelarReserva);
            this.grpModificar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpModificar.Enabled = false;
            this.grpModificar.Name = "grpModificar";
            this.grpModificar.Size = new System.Drawing.Size(1092, 112);
            this.grpModificar.TabIndex = 36;
            this.grpModificar.Text = "Reserva seleccionada";
            //
            // lblNuevaFecha
            //
            this.lblNuevaFecha.AutoSize = true;
            this.lblNuevaFecha.Location = new System.Drawing.Point(16, 30);
            this.lblNuevaFecha.Name = "lblNuevaFecha";
            this.lblNuevaFecha.TabIndex = 37;
            this.lblNuevaFecha.Text = "Nuevo día";
            //
            // dtpNuevaFecha
            //
            this.dtpNuevaFecha.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtpNuevaFecha.Location = new System.Drawing.Point(16, 54);
            this.dtpNuevaFecha.Name = "dtpNuevaFecha";
            this.dtpNuevaFecha.Size = new System.Drawing.Size(300, 25);
            this.dtpNuevaFecha.TabIndex = 38;
            this.dtpNuevaFecha.ValueChanged += new System.EventHandler(this.dtpNuevaFecha_ValueChanged);
            //
            // lblNuevaHora
            //
            this.lblNuevaHora.AutoSize = true;
            this.lblNuevaHora.Location = new System.Drawing.Point(336, 30);
            this.lblNuevaHora.Name = "lblNuevaHora";
            this.lblNuevaHora.TabIndex = 39;
            this.lblNuevaHora.Text = "Nueva hora";
            //
            // cmbNuevaHora
            //
            this.cmbNuevaHora.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNuevaHora.FormattingEnabled = true;
            this.cmbNuevaHora.Location = new System.Drawing.Point(336, 54);
            this.cmbNuevaHora.Name = "cmbNuevaHora";
            this.cmbNuevaHora.Size = new System.Drawing.Size(120, 25);
            this.cmbNuevaHora.TabIndex = 40;
            //
            // btnGuardarCambio
            //
            this.btnGuardarCambio.BackColor = System.Drawing.Color.FromArgb(15, 112, 89);
            this.btnGuardarCambio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarCambio.FlatAppearance.BorderSize = 0;
            this.btnGuardarCambio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarCambio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGuardarCambio.ForeColor = System.Drawing.Color.White;
            this.btnGuardarCambio.Location = new System.Drawing.Point(480, 48);
            this.btnGuardarCambio.Name = "btnGuardarCambio";
            this.btnGuardarCambio.Size = new System.Drawing.Size(180, 38);
            this.btnGuardarCambio.TabIndex = 41;
            this.btnGuardarCambio.Text = "Guardar cambio";
            this.btnGuardarCambio.UseVisualStyleBackColor = false;
            this.btnGuardarCambio.Click += new System.EventHandler(this.btnGuardarCambio_Click);
            //
            // btnCancelarReserva
            //
            this.btnCancelarReserva.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnCancelarReserva.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarReserva.FlatAppearance.BorderSize = 0;
            this.btnCancelarReserva.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarReserva.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancelarReserva.ForeColor = System.Drawing.Color.White;
            this.btnCancelarReserva.Location = new System.Drawing.Point(676, 48);
            this.btnCancelarReserva.Name = "btnCancelarReserva";
            this.btnCancelarReserva.Size = new System.Drawing.Size(180, 38);
            this.btnCancelarReserva.TabIndex = 42;
            this.btnCancelarReserva.Text = "Cancelar reserva";
            this.btnCancelarReserva.UseVisualStyleBackColor = false;
            this.btnCancelarReserva.Click += new System.EventHandler(this.btnCancelarReserva_Click);
            //
            // dgvInstalaciones
            //
            this.dgvInstalaciones.AllowUserToAddRows = false;
            this.dgvInstalaciones.AllowUserToDeleteRows = false;
            this.dgvInstalaciones.AllowUserToResizeRows = false;
            this.dgvInstalaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvInstalaciones.BackgroundColor = System.Drawing.Color.White;
            this.dgvInstalaciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvInstalaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInstalaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvInstalaciones.MultiSelect = false;
            this.dgvInstalaciones.Name = "dgvInstalaciones";
            this.dgvInstalaciones.ReadOnly = true;
            this.dgvInstalaciones.RowHeadersVisible = false;
            this.dgvInstalaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvInstalaciones.TabIndex = 43;
            this.dgvInstalaciones.SelectionChanged += new System.EventHandler(this.dgvInstalaciones_SelectionChanged);
            //
            // dgvTodasReservas
            //
            this.dgvTodasReservas.AllowUserToAddRows = false;
            this.dgvTodasReservas.AllowUserToDeleteRows = false;
            this.dgvTodasReservas.AllowUserToResizeRows = false;
            this.dgvTodasReservas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTodasReservas.BackgroundColor = System.Drawing.Color.White;
            this.dgvTodasReservas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTodasReservas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTodasReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTodasReservas.MultiSelect = false;
            this.dgvTodasReservas.Name = "dgvTodasReservas";
            this.dgvTodasReservas.ReadOnly = true;
            this.dgvTodasReservas.RowHeadersVisible = false;
            this.dgvTodasReservas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTodasReservas.TabIndex = 44;
            this.dgvTodasReservas.SelectionChanged += new System.EventHandler(this.dgvTodasReservas_SelectionChanged);
            //
            // tabAdmin
            //
            this.tabAdmin.BackColor = System.Drawing.Color.FromArgb(241, 246, 248);
            this.tabAdmin.Controls.Add(this.tlpAdmin);
            this.tabAdmin.Location = new System.Drawing.Point(4, 32);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Padding = new System.Windows.Forms.Padding(10);
            this.tabAdmin.Size = new System.Drawing.Size(1112, 540);
            this.tabAdmin.TabIndex = 45;
            this.tabAdmin.Text = "Administración";
            //
            // tlpAdmin
            //
            this.tlpAdmin.ColumnCount = 2;
            this.tlpAdmin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.tlpAdmin.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.tlpAdmin.Controls.Add(this.panelInst, 0, 0);
            this.tlpAdmin.Controls.Add(this.panelTodas, 0, 1);
            this.tlpAdmin.Controls.Add(this.grpInstalacion, 1, 0);
            this.tlpAdmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAdmin.Name = "tlpAdmin";
            this.tlpAdmin.RowCount = 2;
            this.tlpAdmin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAdmin.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpAdmin.Size = new System.Drawing.Size(1092, 520);
            this.tlpAdmin.TabIndex = 46;
            this.tlpAdmin.SetRowSpan(this.grpInstalacion, 2);
            //
            // panelInst
            //
            this.panelInst.Controls.Add(this.dgvInstalaciones);
            this.panelInst.Controls.Add(this.lblTituloInst);
            this.panelInst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelInst.Name = "panelInst";
            this.panelInst.Padding = new System.Windows.Forms.Padding(0, 0, 8, 6);
            this.panelInst.Size = new System.Drawing.Size(692, 254);
            this.panelInst.TabIndex = 47;
            //
            // lblTituloInst
            //
            this.lblTituloInst.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloInst.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTituloInst.ForeColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.lblTituloInst.Name = "lblTituloInst";
            this.lblTituloInst.Size = new System.Drawing.Size(684, 32);
            this.lblTituloInst.TabIndex = 48;
            this.lblTituloInst.Text = "INSTALACIONES";
            this.lblTituloInst.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // panelTodas
            //
            this.panelTodas.Controls.Add(this.dgvTodasReservas);
            this.panelTodas.Controls.Add(this.panelTodasArriba);
            this.panelTodas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelTodas.Name = "panelTodas";
            this.panelTodas.Padding = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.panelTodas.Size = new System.Drawing.Size(692, 254);
            this.panelTodas.TabIndex = 49;
            //
            // panelTodasArriba
            //
            this.panelTodasArriba.Controls.Add(this.lblTodas);
            this.panelTodasArriba.Controls.Add(this.btnRefrescarTodas);
            this.panelTodasArriba.Controls.Add(this.btnCancelarTodas);
            this.panelTodasArriba.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTodasArriba.Name = "panelTodasArriba";
            this.panelTodasArriba.Size = new System.Drawing.Size(684, 44);
            this.panelTodasArriba.TabIndex = 50;
            //
            // lblTodas
            //
            this.lblTodas.AutoSize = true;
            this.lblTodas.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTodas.ForeColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.lblTodas.Location = new System.Drawing.Point(0, 10);
            this.lblTodas.Name = "lblTodas";
            this.lblTodas.TabIndex = 51;
            this.lblTodas.Text = "TODAS LAS RESERVAS";
            //
            // btnRefrescarTodas
            //
            this.btnRefrescarTodas.Location = new System.Drawing.Point(364, 4);
            this.btnRefrescarTodas.Name = "btnRefrescarTodas";
            this.btnRefrescarTodas.Size = new System.Drawing.Size(120, 34);
            this.btnRefrescarTodas.TabIndex = 52;
            this.btnRefrescarTodas.Text = "Actualizar";
            this.btnRefrescarTodas.BackColor = System.Drawing.Color.White;
            this.btnRefrescarTodas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefrescarTodas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 207, 214);
            this.btnRefrescarTodas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefrescarTodas.ForeColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.btnRefrescarTodas.UseVisualStyleBackColor = false;
            this.btnRefrescarTodas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnRefrescarTodas.Click += new System.EventHandler(this.btnRefrescarTodas_Click);
            //
            // btnCancelarTodas
            //
            this.btnCancelarTodas.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnCancelarTodas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarTodas.FlatAppearance.BorderSize = 0;
            this.btnCancelarTodas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarTodas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCancelarTodas.ForeColor = System.Drawing.Color.White;
            this.btnCancelarTodas.Location = new System.Drawing.Point(494, 4);
            this.btnCancelarTodas.Name = "btnCancelarTodas";
            this.btnCancelarTodas.Size = new System.Drawing.Size(190, 34);
            this.btnCancelarTodas.TabIndex = 53;
            this.btnCancelarTodas.Text = "Cancelar seleccionada";
            this.btnCancelarTodas.UseVisualStyleBackColor = false;
            this.btnCancelarTodas.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnCancelarTodas.Enabled = false;
            this.btnCancelarTodas.Click += new System.EventHandler(this.btnCancelarTodas_Click);
            //
            // grpInstalacion
            //
            this.grpInstalacion.Controls.Add(this.lblNombreInst);
            this.grpInstalacion.Controls.Add(this.txtNombreInst);
            this.grpInstalacion.Controls.Add(this.lblTipo);
            this.grpInstalacion.Controls.Add(this.cmbTipo);
            this.grpInstalacion.Controls.Add(this.lblPrecio);
            this.grpInstalacion.Controls.Add(this.numPrecio);
            this.grpInstalacion.Controls.Add(this.chkActiva);
            this.grpInstalacion.Controls.Add(this.btnNuevaInst);
            this.grpInstalacion.Controls.Add(this.btnGuardarInst);
            this.grpInstalacion.Controls.Add(this.btnEliminarInst);
            this.grpInstalacion.Controls.Add(this.lblAdminAyuda);
            this.grpInstalacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpInstalacion.Name = "grpInstalacion";
            this.grpInstalacion.Size = new System.Drawing.Size(408, 514);
            this.grpInstalacion.TabIndex = 54;
            this.grpInstalacion.Text = "Ficha de la instalación";
            //
            // lblNombreInst
            //
            this.lblNombreInst.AutoSize = true;
            this.lblNombreInst.Location = new System.Drawing.Point(16, 30);
            this.lblNombreInst.Name = "lblNombreInst";
            this.lblNombreInst.TabIndex = 55;
            this.lblNombreInst.Text = "Nombre";
            //
            // txtNombreInst
            //
            this.txtNombreInst.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            this.txtNombreInst.Location = new System.Drawing.Point(16, 54);
            this.txtNombreInst.MaxLength = 60;
            this.txtNombreInst.Name = "txtNombreInst";
            this.txtNombreInst.Size = new System.Drawing.Size(374, 25);
            this.txtNombreInst.TabIndex = 56;
            //
            // lblTipo
            //
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(16, 94);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.TabIndex = 57;
            this.lblTipo.Text = "Deporte";
            //
            // cmbTipo
            //
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(16, 118);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(200, 25);
            this.cmbTipo.TabIndex = 58;
            //
            // lblPrecio
            //
            this.lblPrecio.AutoSize = true;
            this.lblPrecio.Location = new System.Drawing.Point(16, 158);
            this.lblPrecio.Name = "lblPrecio";
            this.lblPrecio.TabIndex = 59;
            this.lblPrecio.Text = "Precio por hora (€)";
            //
            // numPrecio
            //
            this.numPrecio.DecimalPlaces = 2;
            this.numPrecio.Location = new System.Drawing.Point(16, 182);
            this.numPrecio.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numPrecio.Name = "numPrecio";
            this.numPrecio.Size = new System.Drawing.Size(120, 25);
            this.numPrecio.TabIndex = 60;
            //
            // chkActiva
            //
            this.chkActiva.AutoSize = true;
            this.chkActiva.Checked = true;
            this.chkActiva.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiva.Location = new System.Drawing.Point(16, 222);
            this.chkActiva.Name = "chkActiva";
            this.chkActiva.TabIndex = 61;
            this.chkActiva.Text = "Activa (admite reservas)";
            this.chkActiva.UseVisualStyleBackColor = true;
            //
            // btnNuevaInst
            //
            this.btnNuevaInst.Location = new System.Drawing.Point(16, 266);
            this.btnNuevaInst.Name = "btnNuevaInst";
            this.btnNuevaInst.Size = new System.Drawing.Size(140, 38);
            this.btnNuevaInst.TabIndex = 62;
            this.btnNuevaInst.Text = "Nueva";
            this.btnNuevaInst.BackColor = System.Drawing.Color.White;
            this.btnNuevaInst.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNuevaInst.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 207, 214);
            this.btnNuevaInst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevaInst.ForeColor = System.Drawing.Color.FromArgb(24, 43, 56);
            this.btnNuevaInst.UseVisualStyleBackColor = false;
            this.btnNuevaInst.Click += new System.EventHandler(this.btnNuevaInst_Click);
            //
            // btnGuardarInst
            //
            this.btnGuardarInst.BackColor = System.Drawing.Color.FromArgb(15, 112, 89);
            this.btnGuardarInst.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarInst.FlatAppearance.BorderSize = 0;
            this.btnGuardarInst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarInst.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnGuardarInst.ForeColor = System.Drawing.Color.White;
            this.btnGuardarInst.Location = new System.Drawing.Point(170, 266);
            this.btnGuardarInst.Name = "btnGuardarInst";
            this.btnGuardarInst.Size = new System.Drawing.Size(140, 38);
            this.btnGuardarInst.TabIndex = 63;
            this.btnGuardarInst.Text = "Guardar";
            this.btnGuardarInst.UseVisualStyleBackColor = false;
            this.btnGuardarInst.Click += new System.EventHandler(this.btnGuardarInst_Click);
            //
            // btnEliminarInst
            //
            this.btnEliminarInst.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnEliminarInst.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminarInst.FlatAppearance.BorderSize = 0;
            this.btnEliminarInst.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminarInst.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEliminarInst.ForeColor = System.Drawing.Color.White;
            this.btnEliminarInst.Location = new System.Drawing.Point(16, 314);
            this.btnEliminarInst.Name = "btnEliminarInst";
            this.btnEliminarInst.Size = new System.Drawing.Size(294, 38);
            this.btnEliminarInst.TabIndex = 64;
            this.btnEliminarInst.Text = "Eliminar instalación";
            this.btnEliminarInst.UseVisualStyleBackColor = false;
            this.btnEliminarInst.Click += new System.EventHandler(this.btnEliminarInst_Click);
            //
            // lblAdminAyuda
            //
            this.lblAdminAyuda.ForeColor = System.Drawing.Color.FromArgb(96, 110, 128);
            this.lblAdminAyuda.Location = new System.Drawing.Point(16, 368);
            this.lblAdminAyuda.Name = "lblAdminAyuda";
            this.lblAdminAyuda.Size = new System.Drawing.Size(374, 90);
            this.lblAdminAyuda.TabIndex = 65;
            this.lblAdminAyuda.Text = "Selecciona una fila para editarla, o pulsa «Nueva» para crear una instalación. No se puede eliminar una instalación que tenga reservas (409 Conflict).";
            this.lblAdminAyuda.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right));
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblEstado });
            this.statusStrip.Location = new System.Drawing.Point(0, 698);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1120, 22);
            this.statusStrip.TabIndex = 66;
            this.statusStrip.Text = "statusStrip";
            //
            // lblEstado
            //
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(1105, 17);
            this.lblEstado.Spring = true;
            this.lblEstado.Text = "Listo";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // FormPrincipal
            //
            this.AcceptButton = this.btnConectar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 246, 248);
            this.ClientSize = new System.Drawing.Size(1120, 720);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.panelConexion);
            this.Controls.Add(this.panelCabecera);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.MinimumSize = new System.Drawing.Size(1020, 700);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SportReserve · Gestión de instalaciones deportivas";
            ((System.ComponentModel.ISupportInitialize)(this.numPrecio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTodasReservas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInstalaciones)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMisReservas)).EndInit();
            this.panelCabecera.ResumeLayout(false);
            this.panelConexion.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tabReservar.ResumeLayout(false);
            this.tabMisReservas.ResumeLayout(false);
            this.tabAdmin.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.tlpReservar.ResumeLayout(false);
            this.grpEleccion.ResumeLayout(false);
            this.grpHoras.ResumeLayout(false);
            this.grpConcurrencia.ResumeLayout(false);
            this.panelReservar.ResumeLayout(false);
            this.panelMisArriba.ResumeLayout(false);
            this.grpModificar.ResumeLayout(false);
            this.tlpAdmin.ResumeLayout(false);
            this.panelInst.ResumeLayout(false);
            this.grpInstalacion.ResumeLayout(false);
            this.panelTodas.ResumeLayout(false);
            this.panelTodasArriba.ResumeLayout(false);
            this.panelTodasArriba.PerformLayout();
            this.panelCabecera.PerformLayout();
            this.panelConexion.PerformLayout();
            this.statusStrip.PerformLayout();
            this.grpEleccion.PerformLayout();
            this.panelReservar.PerformLayout();
            this.panelMisArriba.PerformLayout();
            this.grpModificar.PerformLayout();
            this.grpInstalacion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelCabecera;
        private System.Windows.Forms.FlowLayoutPanel panelConexion;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabReservar;
        private System.Windows.Forms.TabPage tabMisReservas;
        private System.Windows.Forms.TabPage tabAdmin;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblEstado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblServidor;
        private System.Windows.Forms.TextBox txtServidor;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Button btnConectar;
        private System.Windows.Forms.Label lblConexion;
        private System.Windows.Forms.TableLayoutPanel tlpReservar;
        private System.Windows.Forms.GroupBox grpEleccion;
        private System.Windows.Forms.GroupBox grpHoras;
        private System.Windows.Forms.Label lblInstalacion;
        private System.Windows.Forms.ComboBox cmbInstalaciones;
        private System.Windows.Forms.Label lblInfoInstalacion;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.CheckBox chkAutoRefresco;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.GroupBox grpConcurrencia;
        private System.Windows.Forms.Label lblDemo;
        private System.Windows.Forms.Button btnConcurrencia;
        private System.Windows.Forms.FlowLayoutPanel flpHoras;
        private System.Windows.Forms.Label lblLeyenda;
        private System.Windows.Forms.Panel panelReservar;
        private System.Windows.Forms.Label lblSeleccion;
        private System.Windows.Forms.Button btnReservar;
        private System.Windows.Forms.Panel panelMisArriba;
        private System.Windows.Forms.Label lblMisReservas;
        private System.Windows.Forms.Button btnRefrescarMis;
        private System.Windows.Forms.DataGridView dgvMisReservas;
        private System.Windows.Forms.GroupBox grpModificar;
        private System.Windows.Forms.Label lblNuevaFecha;
        private System.Windows.Forms.DateTimePicker dtpNuevaFecha;
        private System.Windows.Forms.Label lblNuevaHora;
        private System.Windows.Forms.ComboBox cmbNuevaHora;
        private System.Windows.Forms.Button btnGuardarCambio;
        private System.Windows.Forms.Button btnCancelarReserva;
        private System.Windows.Forms.TableLayoutPanel tlpAdmin;
        private System.Windows.Forms.Panel panelInst;
        private System.Windows.Forms.Label lblTituloInst;
        private System.Windows.Forms.DataGridView dgvInstalaciones;
        private System.Windows.Forms.GroupBox grpInstalacion;
        private System.Windows.Forms.Panel panelTodas;
        private System.Windows.Forms.Panel panelTodasArriba;
        private System.Windows.Forms.Label lblTodas;
        private System.Windows.Forms.DataGridView dgvTodasReservas;
        private System.Windows.Forms.Button btnRefrescarTodas;
        private System.Windows.Forms.Button btnCancelarTodas;
        private System.Windows.Forms.Label lblNombreInst;
        private System.Windows.Forms.TextBox txtNombreInst;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.NumericUpDown numPrecio;
        private System.Windows.Forms.CheckBox chkActiva;
        private System.Windows.Forms.Button btnNuevaInst;
        private System.Windows.Forms.Button btnGuardarInst;
        private System.Windows.Forms.Button btnEliminarInst;
        private System.Windows.Forms.Label lblAdminAyuda;
    }
}
