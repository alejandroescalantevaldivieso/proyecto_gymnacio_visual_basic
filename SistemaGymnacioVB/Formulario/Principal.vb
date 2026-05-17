Imports System.Data
Imports System.Data.SqlClient
Public Class Principal

    ' Variables para conexion a la bd
    Dim cn As SqlConnection
    Dim schistorialUsuario As SqlCommand



    Private Sub Principal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' conectarse a la base de datos
        cn = New SqlConnection(cCadenaBdGym)
        ' Agrandar
        Me.WindowState = FormWindowState.Maximized
        ' Fecha y hora
        lbeFecha.Text = "Fecha: " + Today
        lbeHora.Text = "Hora: " + Format(Now, "hh:mm:ss tt")
    End Sub

    Private Sub TimerHora_Tick(sender As Object, e As EventArgs) Handles TimerHora.Tick
        lbeHora.Text = "Hora: " + Format(Now, "hh:mm:ss tt")
    End Sub

#Region "Movimientos de menú"
    Private Sub Movimientos_Click(sender As Object, e As EventArgs) _
    Handles mnuRegistrarCliente.Click, mnuAcercaNosotros.Click, mnuAsignarPermisos.Click,
            mnuGestionarDatosFisicos.Click, mnuRegistrarLesiones.Click, mnuTipoObjetivos.Click,
            mnuObjetivosCliente.Click, mnuProgresoCliente.Click, mnuHistorialRutina.Click,
            mnuHistorialRegistroCliente.Click, mnuGestionarPlanes.Click, mnuCrearMembresia.Click,
            mnuGestionarContratos.Click, mnuContratoPlan.Click, mnuContratoMembresia.Click,
            mnuRegistroAsistencia.Click, mnuMetodoPago.Click, mnuPagoContratoPlan.Click,
            mnuPagoContratoMembresia.Click, mnuHistorialPago.Click, mnuGestionarRol.Click,
            mnuRegistrarEmpleado.Click, mnuCrearUsuario.Click, mnuHistorialUsuario.Click

        If sender Is mnuRegistrarCliente Then
            RegistrarCliente()
        ElseIf sender Is mnuAcercaNosotros Then
            AcercaNosotros()
        ElseIf sender Is mnuAsignarPermisos Then
            AsignarPermisos()
        ElseIf sender Is mnuGestionarDatosFisicos Then
            GestionarDatosFisicos()
        ElseIf sender Is mnuRegistrarLesiones Then
            RegistrarLesiones()
        ElseIf sender Is mnuTipoObjetivos Then
            TipoObjetivos()
        ElseIf sender Is mnuObjetivosCliente Then
            ObjetivosCliente()
        ElseIf sender Is mnuProgresoCliente Then
            ProgresoCliente()
        ElseIf sender Is mnuHistorialRutina Then
            HistorialRutina()
        ElseIf sender Is mnuHistorialRegistroCliente Then
            HistorialRegistroCliente()
        ElseIf sender Is mnuGestionarPlanes Then
            GestionarPlanes()
        ElseIf sender Is mnuCrearMembresia Then
            CrearMembresia()
        ElseIf sender Is mnuGestionarContratos Then
            GestionarContratos()
        ElseIf sender Is mnuContratoPlan Then
            ContratoPlan()
        ElseIf sender Is mnuContratoMembresia Then
            ContratoMembresia()
        ElseIf sender Is mnuRegistroAsistencia Then
            RegistroAsistencia()
        ElseIf sender Is mnuMetodoPago Then
            MetodoPago()
        ElseIf sender Is mnuPagoContratoPlan Then
            PagoContratoPlan()
        ElseIf sender Is mnuPagoContratoMembresia Then
            PagoContratoMembresia()
        ElseIf sender Is mnuHistorialPago Then
            HistorialPago()
        ElseIf sender Is mnuGestionarRol Then
            GestionarRol()
        ElseIf sender Is mnuRegistrarEmpleado Then
            RegistrarEmpleado()
        ElseIf sender Is mnuCrearUsuario Then
            CrearUsuario()
        ElseIf sender Is mnuHistorialUsuario Then
            HistorialUsuario()
        End If
    End Sub

    Private Sub AcercaNosotros()
        Dim facercaNostros As New frmAcercaNosotros
        facercaNostros.ShowDialog()
    End Sub

    Private Sub AsignarPermisos()
        Dim asignarPermisos As New frmAsignarPermisos
        asignarPermisos.MdiParent = Me
        asignarPermisos.Show()
    End Sub

    ' MÉTODOS EXISTENTES (ya los tienes)
    Private Sub RegistrarCliente()
        Dim fregistrarCliente As New frmRegistrarCliente()
        fregistrarCliente.MdiParent = Me 'Principal es el contenedor
        fregistrarCliente.Show()
    End Sub

    Private Sub GestionarDatosFisicos()
        Dim fgestionarDatosFisicos As New frmGestionarDatosFisicos()
        fgestionarDatosFisicos.MdiParent = Me
        fgestionarDatosFisicos.Show()
    End Sub

    Private Sub RegistrarLesiones()
        Dim fregistrarLesiones As New frmRegistrarLesiones()
        fregistrarLesiones.MdiParent = Me
        fregistrarLesiones.Show()
    End Sub

    Private Sub TipoObjetivos()
        Dim ftipoObjetivos As New frmTipoObjetivo()
        ftipoObjetivos.MdiParent = Me
        ftipoObjetivos.Show()
    End Sub

    Private Sub ObjetivosCliente()
        Dim fobjetivosCliente As New frmObjetivoCliente()
        fobjetivosCliente.MdiParent = Me
        fobjetivosCliente.Show()
    End Sub

    Private Sub ProgresoCliente()
        Dim fprogresoCliente As New frmProgresoCliente()
        fprogresoCliente.MdiParent = Me
        fprogresoCliente.Show()
    End Sub

    Private Sub HistorialRutina()
        Dim fhistorialRutina As New frmHistorialRutina()
        fhistorialRutina.MdiParent = Me
        fhistorialRutina.Show()
    End Sub

    Private Sub HistorialRegistroCliente()
        Dim fhistorialRegistroCliente As New frmHistorialRegistroCliente()
        fhistorialRegistroCliente.MdiParent = Me
        fhistorialRegistroCliente.Show()
    End Sub

    Private Sub GestionarPlanes()
        Dim fgestionarPlanes As New frmGestionarPlanes()
        fgestionarPlanes.MdiParent = Me
        fgestionarPlanes.Show()
    End Sub

    Private Sub CrearMembresia()
        Dim fcrearMembresia As New frmCrearMembresia()
        fcrearMembresia.MdiParent = Me
        fcrearMembresia.Show()
    End Sub

    Private Sub GestionarContratos()
        Dim fgestionarContratos As New frmGestionarContratos()
        fgestionarContratos.MdiParent = Me
        fgestionarContratos.Show()
    End Sub

    Private Sub ContratoPlan()
        Dim fcontratoPlan As New frmContratoPlan()
        fcontratoPlan.MdiParent = Me
        fcontratoPlan.Show()
    End Sub

    Private Sub ContratoMembresia()
        Dim fcontratoMembresia As New frmContratoMembresia()
        fcontratoMembresia.MdiParent = Me
        fcontratoMembresia.Show()
    End Sub

    Private Sub RegistroAsistencia()
        Dim fregistroAsistencia As New frmRegistroAsistencia()
        fregistroAsistencia.MdiParent = Me
        fregistroAsistencia.Show()
    End Sub

    Private Sub MetodoPago()
        Dim fmetodoPago As New frmMetodoPago()
        fmetodoPago.MdiParent = Me
        fmetodoPago.Show()
    End Sub

    Private Sub PagoContratoPlan()
        Dim fpagoContratoPlan As New frmPagoContratoPlan()
        fpagoContratoPlan.MdiParent = Me
        fpagoContratoPlan.Show()
    End Sub

    Private Sub PagoContratoMembresia()
        Dim fpagoContratoMembresia As New frmPagoContratoMembresia()
        fpagoContratoMembresia.MdiParent = Me
        fpagoContratoMembresia.Show()
    End Sub

    Private Sub HistorialPago()
        Dim fhistorialPago As New frmHistorialPago()
        fhistorialPago.MdiParent = Me
        fhistorialPago.Show()
    End Sub

    Private Sub GestionarRol()
        Dim fgestionarRol As New frmGestionarRoles()
        fgestionarRol.MdiParent = Me
        fgestionarRol.Show()
    End Sub

    Private Sub RegistrarEmpleado()
        Dim fregistrarEmpleado As New frmRegistrarEmpleado()
        fregistrarEmpleado.MdiParent = Me
        fregistrarEmpleado.Show()
    End Sub

    Private Sub CrearUsuario()
        Dim fcrearUsuario As New frmCrearUsuario()
        fcrearUsuario.MdiParent = Me
        fcrearUsuario.Show()
    End Sub

    Private Sub HistorialUsuario()
        Dim fhistorialUsuario As New frmHistorialUsuarios()
        fhistorialUsuario.MdiParent = Me
        fhistorialUsuario.Show()

    End Sub
#End Region


    Private Sub tsbRegistrarAsistencia_Click(sender As Object, e As EventArgs) Handles tsbRegistrarAsistencia.Click
        RegistroAsistencia()
    End Sub

    Private Sub tsbRegistrarCliente_Click(sender As Object, e As EventArgs) Handles tsbRegistrarCliente.Click
        RegistrarCliente()
    End Sub



End Class