<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Principal
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.MenuPrincipal = New System.Windows.Forms.MenuStrip()
        Me.GestionarClientesToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRegistrarCliente = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGestionarDatosFisicos = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRegistrarLesiones = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem1 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuTipoObjetivos = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuObjetivosCliente = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuProgresoCliente = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuHistorialRutina = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem2 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuHistorialRegistroCliente = New System.Windows.Forms.ToolStripMenuItem()
        Me.PlanesYMembresiasToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGestionarPlanes = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCrearMembresia = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem3 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuGestionarContratos = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuContratoPlan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuContratoMembresia = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem4 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuRegistroAsistencia = New System.Windows.Forms.ToolStripMenuItem()
        Me.PagosToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuMetodoPago = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem5 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuPagoContratoPlan = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuPagoContratoMembresia = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem6 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuHistorialPago = New System.Windows.Forms.ToolStripMenuItem()
        Me.PersonalToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuGestionarRol = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuRegistrarEmpleado = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuCrearUsuario = New System.Windows.Forms.ToolStripMenuItem()
        Me.ToolStripMenuItem7 = New System.Windows.Forms.ToolStripSeparator()
        Me.mnuHistorialUsuario = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAcercaNosotros = New System.Windows.Forms.ToolStripMenuItem()
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.ToolStripStatusLabel1 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lbeUsuario = New System.Windows.Forms.ToolStripStatusLabel()
        Me.ToolStripStatusLabel5 = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lbeCodigo = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lbeFecha = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lbeHora = New System.Windows.Forms.ToolStripStatusLabel()
        Me.TimerHora = New System.Windows.Forms.Timer(Me.components)
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.tsbRegistrarAsistencia = New System.Windows.Forms.ToolStripButton()
        Me.tsbRegistrarCliente = New System.Windows.Forms.ToolStripButton()
        Me.tsbAjustes = New System.Windows.Forms.ToolStripButton()
        Me.CrToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.mnuAsignarPermisos = New System.Windows.Forms.ToolStripMenuItem()
        Me.MenuPrincipal.SuspendLayout()
        Me.StatusStrip1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuPrincipal
        '
        Me.MenuPrincipal.Dock = System.Windows.Forms.DockStyle.None
        Me.MenuPrincipal.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuPrincipal.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.GestionarClientesToolStripMenuItem, Me.PlanesYMembresiasToolStripMenuItem, Me.PagosToolStripMenuItem, Me.PersonalToolStripMenuItem, Me.mnuAcercaNosotros})
        Me.MenuPrincipal.Location = New System.Drawing.Point(4, 4)
        Me.MenuPrincipal.Name = "MenuPrincipal"
        Me.MenuPrincipal.Size = New System.Drawing.Size(549, 28)
        Me.MenuPrincipal.TabIndex = 0
        Me.MenuPrincipal.Text = "MenuStrip1"
        '
        'GestionarClientesToolStripMenuItem
        '
        Me.GestionarClientesToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuRegistrarCliente, Me.mnuGestionarDatosFisicos, Me.mnuRegistrarLesiones, Me.ToolStripMenuItem1, Me.mnuTipoObjetivos, Me.mnuObjetivosCliente, Me.mnuProgresoCliente, Me.mnuHistorialRutina, Me.ToolStripMenuItem2, Me.mnuHistorialRegistroCliente})
        Me.GestionarClientesToolStripMenuItem.Name = "GestionarClientesToolStripMenuItem"
        Me.GestionarClientesToolStripMenuItem.Size = New System.Drawing.Size(75, 24)
        Me.GestionarClientesToolStripMenuItem.Text = "Clientes"
        '
        'mnuRegistrarCliente
        '
        Me.mnuRegistrarCliente.Name = "mnuRegistrarCliente"
        Me.mnuRegistrarCliente.ShortcutKeys = System.Windows.Forms.Keys.F2
        Me.mnuRegistrarCliente.Size = New System.Drawing.Size(263, 26)
        Me.mnuRegistrarCliente.Text = "Registrar Cliente"
        '
        'mnuGestionarDatosFisicos
        '
        Me.mnuGestionarDatosFisicos.Name = "mnuGestionarDatosFisicos"
        Me.mnuGestionarDatosFisicos.Size = New System.Drawing.Size(263, 26)
        Me.mnuGestionarDatosFisicos.Text = "Gestionar Datos Fisicos"
        '
        'mnuRegistrarLesiones
        '
        Me.mnuRegistrarLesiones.Name = "mnuRegistrarLesiones"
        Me.mnuRegistrarLesiones.Size = New System.Drawing.Size(263, 26)
        Me.mnuRegistrarLesiones.Text = "Registrar Lesiones"
        '
        'ToolStripMenuItem1
        '
        Me.ToolStripMenuItem1.Name = "ToolStripMenuItem1"
        Me.ToolStripMenuItem1.Size = New System.Drawing.Size(260, 6)
        '
        'mnuTipoObjetivos
        '
        Me.mnuTipoObjetivos.Name = "mnuTipoObjetivos"
        Me.mnuTipoObjetivos.Size = New System.Drawing.Size(263, 26)
        Me.mnuTipoObjetivos.Text = "Tipo de Objetivos"
        '
        'mnuObjetivosCliente
        '
        Me.mnuObjetivosCliente.Name = "mnuObjetivosCliente"
        Me.mnuObjetivosCliente.Size = New System.Drawing.Size(263, 26)
        Me.mnuObjetivosCliente.Text = "Objetivos del Cliente"
        '
        'mnuProgresoCliente
        '
        Me.mnuProgresoCliente.Name = "mnuProgresoCliente"
        Me.mnuProgresoCliente.Size = New System.Drawing.Size(263, 26)
        Me.mnuProgresoCliente.Text = "Progreso del  Cliente"
        '
        'mnuHistorialRutina
        '
        Me.mnuHistorialRutina.Name = "mnuHistorialRutina"
        Me.mnuHistorialRutina.Size = New System.Drawing.Size(263, 26)
        Me.mnuHistorialRutina.Text = "Historial de Rutinas"
        '
        'ToolStripMenuItem2
        '
        Me.ToolStripMenuItem2.Name = "ToolStripMenuItem2"
        Me.ToolStripMenuItem2.Size = New System.Drawing.Size(260, 6)
        '
        'mnuHistorialRegistroCliente
        '
        Me.mnuHistorialRegistroCliente.Name = "mnuHistorialRegistroCliente"
        Me.mnuHistorialRegistroCliente.Size = New System.Drawing.Size(263, 26)
        Me.mnuHistorialRegistroCliente.Text = "Historial Registro Clientes"
        '
        'PlanesYMembresiasToolStripMenuItem
        '
        Me.PlanesYMembresiasToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGestionarPlanes, Me.mnuCrearMembresia, Me.ToolStripMenuItem3, Me.mnuGestionarContratos, Me.mnuContratoPlan, Me.mnuContratoMembresia, Me.ToolStripMenuItem4, Me.mnuRegistroAsistencia})
        Me.PlanesYMembresiasToolStripMenuItem.Name = "PlanesYMembresiasToolStripMenuItem"
        Me.PlanesYMembresiasToolStripMenuItem.Size = New System.Drawing.Size(160, 24)
        Me.PlanesYMembresiasToolStripMenuItem.Text = "Planes y Membresias"
        '
        'mnuGestionarPlanes
        '
        Me.mnuGestionarPlanes.Name = "mnuGestionarPlanes"
        Me.mnuGestionarPlanes.Size = New System.Drawing.Size(262, 26)
        Me.mnuGestionarPlanes.Text = "Gestionar Planes"
        '
        'mnuCrearMembresia
        '
        Me.mnuCrearMembresia.Name = "mnuCrearMembresia"
        Me.mnuCrearMembresia.Size = New System.Drawing.Size(262, 26)
        Me.mnuCrearMembresia.Text = "Crear Membresias"
        '
        'ToolStripMenuItem3
        '
        Me.ToolStripMenuItem3.Name = "ToolStripMenuItem3"
        Me.ToolStripMenuItem3.Size = New System.Drawing.Size(259, 6)
        '
        'mnuGestionarContratos
        '
        Me.mnuGestionarContratos.Name = "mnuGestionarContratos"
        Me.mnuGestionarContratos.Size = New System.Drawing.Size(262, 26)
        Me.mnuGestionarContratos.Text = "Gestionar Contratos"
        '
        'mnuContratoPlan
        '
        Me.mnuContratoPlan.Name = "mnuContratoPlan"
        Me.mnuContratoPlan.Size = New System.Drawing.Size(262, 26)
        Me.mnuContratoPlan.Text = "Contrato Plan"
        '
        'mnuContratoMembresia
        '
        Me.mnuContratoMembresia.Name = "mnuContratoMembresia"
        Me.mnuContratoMembresia.Size = New System.Drawing.Size(262, 26)
        Me.mnuContratoMembresia.Text = "Contrato Membresia"
        '
        'ToolStripMenuItem4
        '
        Me.ToolStripMenuItem4.Name = "ToolStripMenuItem4"
        Me.ToolStripMenuItem4.Size = New System.Drawing.Size(259, 6)
        '
        'mnuRegistroAsistencia
        '
        Me.mnuRegistroAsistencia.Name = "mnuRegistroAsistencia"
        Me.mnuRegistroAsistencia.ShortcutKeys = System.Windows.Forms.Keys.F1
        Me.mnuRegistroAsistencia.Size = New System.Drawing.Size(262, 26)
        Me.mnuRegistroAsistencia.Text = "Registro de Asistencia"
        '
        'PagosToolStripMenuItem
        '
        Me.PagosToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuMetodoPago, Me.ToolStripMenuItem5, Me.mnuPagoContratoPlan, Me.mnuPagoContratoMembresia, Me.ToolStripMenuItem6, Me.mnuHistorialPago})
        Me.PagosToolStripMenuItem.Name = "PagosToolStripMenuItem"
        Me.PagosToolStripMenuItem.Size = New System.Drawing.Size(62, 24)
        Me.PagosToolStripMenuItem.Text = "Pagos"
        '
        'mnuMetodoPago
        '
        Me.mnuMetodoPago.Name = "mnuMetodoPago"
        Me.mnuMetodoPago.Size = New System.Drawing.Size(265, 26)
        Me.mnuMetodoPago.Text = "Metodo de Pago"
        '
        'ToolStripMenuItem5
        '
        Me.ToolStripMenuItem5.Name = "ToolStripMenuItem5"
        Me.ToolStripMenuItem5.Size = New System.Drawing.Size(262, 6)
        '
        'mnuPagoContratoPlan
        '
        Me.mnuPagoContratoPlan.Name = "mnuPagoContratoPlan"
        Me.mnuPagoContratoPlan.Size = New System.Drawing.Size(265, 26)
        Me.mnuPagoContratoPlan.Text = "Pago Contrato Plan"
        '
        'mnuPagoContratoMembresia
        '
        Me.mnuPagoContratoMembresia.Name = "mnuPagoContratoMembresia"
        Me.mnuPagoContratoMembresia.Size = New System.Drawing.Size(265, 26)
        Me.mnuPagoContratoMembresia.Text = "Pago Contrato Membresia"
        '
        'ToolStripMenuItem6
        '
        Me.ToolStripMenuItem6.Name = "ToolStripMenuItem6"
        Me.ToolStripMenuItem6.Size = New System.Drawing.Size(262, 6)
        '
        'mnuHistorialPago
        '
        Me.mnuHistorialPago.Name = "mnuHistorialPago"
        Me.mnuHistorialPago.Size = New System.Drawing.Size(265, 26)
        Me.mnuHistorialPago.Text = "Historial de Pagos"
        '
        'PersonalToolStripMenuItem
        '
        Me.PersonalToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuGestionarRol, Me.mnuRegistrarEmpleado, Me.mnuCrearUsuario, Me.ToolStripMenuItem7, Me.mnuHistorialUsuario})
        Me.PersonalToolStripMenuItem.Name = "PersonalToolStripMenuItem"
        Me.PersonalToolStripMenuItem.Size = New System.Drawing.Size(78, 24)
        Me.PersonalToolStripMenuItem.Text = "Personal"
        '
        'mnuGestionarRol
        '
        Me.mnuGestionarRol.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAsignarPermisos})
        Me.mnuGestionarRol.Name = "mnuGestionarRol"
        Me.mnuGestionarRol.Size = New System.Drawing.Size(227, 26)
        Me.mnuGestionarRol.Text = "Gestionar Roles"
        '
        'mnuRegistrarEmpleado
        '
        Me.mnuRegistrarEmpleado.Name = "mnuRegistrarEmpleado"
        Me.mnuRegistrarEmpleado.Size = New System.Drawing.Size(227, 26)
        Me.mnuRegistrarEmpleado.Text = "Registrar Empleado"
        '
        'mnuCrearUsuario
        '
        Me.mnuCrearUsuario.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.CrToolStripMenuItem})
        Me.mnuCrearUsuario.Name = "mnuCrearUsuario"
        Me.mnuCrearUsuario.Size = New System.Drawing.Size(227, 26)
        Me.mnuCrearUsuario.Text = "Crear Usuario"
        '
        'ToolStripMenuItem7
        '
        Me.ToolStripMenuItem7.Name = "ToolStripMenuItem7"
        Me.ToolStripMenuItem7.Size = New System.Drawing.Size(224, 6)
        '
        'mnuHistorialUsuario
        '
        Me.mnuHistorialUsuario.Name = "mnuHistorialUsuario"
        Me.mnuHistorialUsuario.Size = New System.Drawing.Size(227, 26)
        Me.mnuHistorialUsuario.Text = "Historial de usuarios"
        '
        'mnuAcercaNosotros
        '
        Me.mnuAcercaNosotros.Name = "mnuAcercaNosotros"
        Me.mnuAcercaNosotros.Size = New System.Drawing.Size(164, 24)
        Me.mnuAcercaNosotros.Text = "Acerca de notosotros"
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.StatusStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripStatusLabel1, Me.lbeUsuario, Me.ToolStripStatusLabel5, Me.lbeCodigo, Me.lbeFecha, Me.lbeHora})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 704)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Padding = New System.Windows.Forms.Padding(1, 0, 19, 0)
        Me.StatusStrip1.Size = New System.Drawing.Size(1325, 38)
        Me.StatusStrip1.TabIndex = 1
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'ToolStripStatusLabel1
        '
        Me.ToolStripStatusLabel1.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.ToolStripStatusLabel1.BorderStyle = System.Windows.Forms.Border3DStyle.Bump
        Me.ToolStripStatusLabel1.Name = "ToolStripStatusLabel1"
        Me.ToolStripStatusLabel1.Size = New System.Drawing.Size(87, 32)
        Me.ToolStripStatusLabel1.Text = "Usuario:"
        '
        'lbeUsuario
        '
        Me.lbeUsuario.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.lbeUsuario.BorderStyle = System.Windows.Forms.Border3DStyle.Bump
        Me.lbeUsuario.Name = "lbeUsuario"
        Me.lbeUsuario.Size = New System.Drawing.Size(401, 32)
        Me.lbeUsuario.Spring = True
        '
        'ToolStripStatusLabel5
        '
        Me.ToolStripStatusLabel5.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.ToolStripStatusLabel5.BorderStyle = System.Windows.Forms.Border3DStyle.Bump
        Me.ToolStripStatusLabel5.Name = "ToolStripStatusLabel5"
        Me.ToolStripStatusLabel5.Size = New System.Drawing.Size(85, 32)
        Me.ToolStripStatusLabel5.Text = "Codigo:"
        '
        'lbeCodigo
        '
        Me.lbeCodigo.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.lbeCodigo.BorderStyle = System.Windows.Forms.Border3DStyle.Bump
        Me.lbeCodigo.Name = "lbeCodigo"
        Me.lbeCodigo.Size = New System.Drawing.Size(401, 32)
        Me.lbeCodigo.Spring = True
        '
        'lbeFecha
        '
        Me.lbeFecha.AutoSize = False
        Me.lbeFecha.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.lbeFecha.BorderStyle = System.Windows.Forms.Border3DStyle.Bump
        Me.lbeFecha.Name = "lbeFecha"
        Me.lbeFecha.Size = New System.Drawing.Size(150, 32)
        '
        'lbeHora
        '
        Me.lbeHora.AutoSize = False
        Me.lbeHora.BorderSides = CType((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) _
            Or System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom), System.Windows.Forms.ToolStripStatusLabelBorderSides)
        Me.lbeHora.BorderStyle = System.Windows.Forms.Border3DStyle.Bump
        Me.lbeHora.Name = "lbeHora"
        Me.lbeHora.Size = New System.Drawing.Size(180, 32)
        '
        'TimerHora
        '
        Me.TimerHora.Enabled = True
        Me.TimerHora.Interval = 1000
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.tsbRegistrarAsistencia, Me.tsbRegistrarCliente, Me.tsbAjustes})
        Me.ToolStrip1.Location = New System.Drawing.Point(4, 33)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(425, 39)
        Me.ToolStrip1.TabIndex = 3
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'tsbRegistrarAsistencia
        '
        Me.tsbRegistrarAsistencia.Image = Global.SistemaGymnacioVB.My.Resources.Resources.registrar_asistencia
        Me.tsbRegistrarAsistencia.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsbRegistrarAsistencia.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbRegistrarAsistencia.Name = "tsbRegistrarAsistencia"
        Me.tsbRegistrarAsistencia.Size = New System.Drawing.Size(174, 36)
        Me.tsbRegistrarAsistencia.Text = "Registrar Asistencia"
        '
        'tsbRegistrarCliente
        '
        Me.tsbRegistrarCliente.Image = Global.SistemaGymnacioVB.My.Resources.Resources.registrar_usuario
        Me.tsbRegistrarCliente.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsbRegistrarCliente.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbRegistrarCliente.Name = "tsbRegistrarCliente"
        Me.tsbRegistrarCliente.Size = New System.Drawing.Size(154, 36)
        Me.tsbRegistrarCliente.Text = "Registrar Cliente"
        '
        'tsbAjustes
        '
        Me.tsbAjustes.Image = Global.SistemaGymnacioVB.My.Resources.Resources.configuraciones
        Me.tsbAjustes.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None
        Me.tsbAjustes.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.tsbAjustes.Name = "tsbAjustes"
        Me.tsbAjustes.Size = New System.Drawing.Size(84, 36)
        Me.tsbAjustes.Text = "Ajustes"
        '
        'CrToolStripMenuItem
        '
        Me.CrToolStripMenuItem.Name = "CrToolStripMenuItem"
        Me.CrToolStripMenuItem.Size = New System.Drawing.Size(224, 26)
        Me.CrToolStripMenuItem.Text = "cr"
        '
        'mnuAsignarPermisos
        '
        Me.mnuAsignarPermisos.Name = "mnuAsignarPermisos"
        Me.mnuAsignarPermisos.Size = New System.Drawing.Size(224, 26)
        Me.mnuAsignarPermisos.Text = "Asignar  permisos "
        '
        'Principal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = Global.SistemaGymnacioVB.My.Resources.Resources.Fondo_gymancio
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1325, 742)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Controls.Add(Me.StatusStrip1)
        Me.Controls.Add(Me.MenuPrincipal)
        Me.DoubleBuffered = True
        Me.IsMdiContainer = True
        Me.MainMenuStrip = Me.MenuPrincipal
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.Name = "Principal"
        Me.Text = "Principal"
        Me.MenuPrincipal.ResumeLayout(False)
        Me.MenuPrincipal.PerformLayout()
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents MenuPrincipal As MenuStrip
    Friend WithEvents GestionarClientesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuRegistrarCliente As ToolStripMenuItem
    Friend WithEvents mnuGestionarDatosFisicos As ToolStripMenuItem
    Friend WithEvents mnuRegistrarLesiones As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem1 As ToolStripSeparator
    Friend WithEvents mnuTipoObjetivos As ToolStripMenuItem
    Friend WithEvents mnuObjetivosCliente As ToolStripMenuItem
    Friend WithEvents mnuProgresoCliente As ToolStripMenuItem
    Friend WithEvents mnuHistorialRutina As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem2 As ToolStripSeparator
    Friend WithEvents mnuHistorialRegistroCliente As ToolStripMenuItem
    Friend WithEvents PlanesYMembresiasToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuGestionarPlanes As ToolStripMenuItem
    Friend WithEvents mnuCrearMembresia As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem3 As ToolStripSeparator
    Friend WithEvents mnuGestionarContratos As ToolStripMenuItem
    Friend WithEvents mnuContratoPlan As ToolStripMenuItem
    Friend WithEvents mnuContratoMembresia As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem4 As ToolStripSeparator
    Friend WithEvents mnuRegistroAsistencia As ToolStripMenuItem
    Friend WithEvents PagosToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuMetodoPago As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem5 As ToolStripSeparator
    Friend WithEvents mnuPagoContratoPlan As ToolStripMenuItem
    Friend WithEvents mnuPagoContratoMembresia As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem6 As ToolStripSeparator
    Friend WithEvents mnuHistorialPago As ToolStripMenuItem
    Friend WithEvents PersonalToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuGestionarRol As ToolStripMenuItem
    Friend WithEvents mnuRegistrarEmpleado As ToolStripMenuItem
    Friend WithEvents mnuCrearUsuario As ToolStripMenuItem
    Friend WithEvents ToolStripMenuItem7 As ToolStripSeparator
    Friend WithEvents mnuHistorialUsuario As ToolStripMenuItem
    Friend WithEvents StatusStrip1 As StatusStrip
    Friend WithEvents ToolStripStatusLabel1 As ToolStripStatusLabel
    Friend WithEvents lbeCodigo As ToolStripStatusLabel
    Friend WithEvents lbeFecha As ToolStripStatusLabel
    Friend WithEvents lbeHora As ToolStripStatusLabel
    Friend WithEvents lbeUsuario As ToolStripStatusLabel
    Friend WithEvents ToolStripStatusLabel5 As ToolStripStatusLabel
    Friend WithEvents TimerHora As Timer
    Friend WithEvents ToolStrip1 As ToolStrip
    Friend WithEvents tsbRegistrarAsistencia As ToolStripButton
    Friend WithEvents tsbRegistrarCliente As ToolStripButton
    Friend WithEvents mnuAcercaNosotros As ToolStripMenuItem
    Friend WithEvents tsbAjustes As ToolStripButton
    Friend WithEvents CrToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents mnuAsignarPermisos As ToolStripMenuItem
End Class
