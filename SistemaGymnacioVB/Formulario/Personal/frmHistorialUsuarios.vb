Imports System.Data
Imports System.Data.SqlClient

Public Class frmHistorialUsuarios

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daHistorialUsuario As SqlDataAdapter
    Dim dsDatos As DataSet

    Private Sub frmHistorialUsuarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        ' Extrae los datos para el formulario
        CrearDataSet()
        ' Llena el ListView con los datos del historial de usuario
        LlenarLista()
        Controles(False, False, True, True)
        Botones(False, False)
    End Sub

    Private Sub CrearDataSet()
        ' Inicializa la conexión a la base de datos
        cn = New SqlConnection(cCadenaBdGym)
        ' Inicializa el DataSet
        dsDatos = New DataSet
        ' Crea un SqlDataAdapter para listar el historial de usuario
        ' Se asume que "Administracion.spListarHistorialUsuario" no necesita parámetros de entrada
        daHistorialUsuario = New SqlDataAdapter("Administracion.spListarHistorialUsuario", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.HistorialUsuario"
        daHistorialUsuario.Fill(dsDatos, "HistorialUsuario")
    End Sub

    Private Sub LlenarLista()
        ' Limpia el ListView antes de llenarlo
        lvHistorialUsuarios.Items.Clear()
        ' Verifica si hay registros en la tabla "Administracion.HistorialUsuario"
        If dsDatos.Tables("HistorialUsuario").Rows.Count > 0 Then
            Dim dv As New DataView(dsDatos.Tables("HistorialUsuario"))
            dv.Sort = "HistorialUsuarioFecha DESC" ' Ordena de más reciente a más antiguo

            For Each fila As DataRowView In dv
                Dim item As New ListViewItem(CType(fila("HistorialUsuarioFecha"), Date).ToString("yyyy-MM-dd HH:mm:ss"))
                item.SubItems.Add(fila("HistorialUsuarioUsuarioCodigo").ToString)
                lvHistorialUsuarios.Items.Add(item)
            Next
        End If
    End Sub

    Private Sub Controles(fechaUno As Boolean, cbUsuario As Boolean, checkBoxFecha As Boolean, checkBoxUsuario As Boolean)
        dtpFechaUno.Enabled = fechaUno
        txtUsuario.Enabled = cbUsuario
        checkFecha.Enabled = checkBoxFecha
        checkUsuario.Enabled = checkBoxUsuario
    End Sub

    Private Sub Botones(filtrar As Boolean, cancelar As Boolean)
        btnFiltrar.Enabled = filtrar
        btnCancelar.Enabled = cancelar
    End Sub

    Private Sub checkFecha_CheckedChanged(sender As Object, e As EventArgs) Handles checkFecha.CheckedChanged
        If checkFecha.Checked Then
            Controles(True, False, True, False)
            Botones(True, True)
        End If
    End Sub

    Private Sub btnFiltrar_Click(sender As Object, e As EventArgs) Handles btnFiltrar.Click
        ' si se selecciona filtrado por fecha
        If checkFecha.Checked Then
            ' limpio filas de la tabla
            lvHistorialUsuarios.Items.Clear()
            ' verificar que haya datos
            If dsDatos.Tables("HistorialUsuario").Rows.Count > 0 Then
                ' creamos un data view 
                Dim dv As New DataView(dsDatos.Tables("HistorialUsuario"))
                ' creamos el filtro
                dv.RowFilter = "HistorialUsuarioFecha >= #" & dtpFechaUno.Value.ToString("yyyy-MM-dd 00:00:00") & "# and HistorialUsuarioFecha <= #" & dtpFechaUno.Value.ToString("yyyy-MM-dd 23:59:59") & "#"
                dv.Sort = "HistorialUsuarioFecha desc"
                If dv.Count > 0 Then
                    For i As Integer = 0 To dv.Count - 1
                        ' obtener la fila 
                        Dim fila As DataRowView = dv(i)
                        ' agregar al list view los datos
                        lvHistorialUsuarios.Items.Add(CType(fila("HistorialUsuarioFecha"), Date).ToString("yyyy-MM-dd HH:mm:ss"))
                        lvHistorialUsuarios.Items(i).SubItems.Add(fila("HistorialUsuarioUsuarioCodigo")).ToString()
                    Next
                End If
            End If
            ' si se selecciona filtrado por usuario
        ElseIf checkUsuario.Checked Then
            ' limpiar filas de la tabla
            lvHistorialUsuarios.Items.Clear()
            ' verificar si hay datos
            If dsDatos.Tables("HistorialUsuario").Rows.Count > 0 Then
                ' creamos un data view
                Dim dv As New DataView(dsDatos.Tables("HistorialUsuario"))
                ' verificar si se coloca un usuario
                If txtUsuario.Text <> "" Then
                    ' crear filtro
                    dv.RowFilter = "HistorialUsuarioUsuarioCodigo = '" & txtUsuario.Text & "'"
                    dv.Sort = "HistorialUsuarioFecha desc"
                    ' verificamos si hay datos con el nuevo filtro
                    If dv.Count > 0 Then
                        ' creacion del for para mostrar datos en el list view
                        For i As Integer = 0 To dv.Count - 1
                            ' obtener la fila del data view
                            Dim fila As DataRowView = dv(i)
                            ' agregamos al list vies los datos de esa fila
                            lvHistorialUsuarios.Items.Add(CType(fila("HistorialUsuarioFecha"), Date).ToString("yyyy-MM-dd HH:mm:ss"))
                            lvHistorialUsuarios.Items(i).SubItems.Add(fila("HistorialUsuarioUsuarioCodigo")).ToString()
                        Next
                    End If
                Else
                    MessageBox.Show("Ingresa el usuario", "ERROR")
                End If
            End If
        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        Controles(False, False, True, True)
        Botones(False, False)
        dtpFechaUno.Value = DateTime.Now
        txtUsuario.Text = ""
        checkFecha.Checked = False
        checkUsuario.Checked = False
        ' Extrae los datos para el formulario
        CrearDataSet()
        ' Llena el ListView con los datos del historial de usuario
        LlenarLista()
    End Sub

    Private Sub checkUsuario_CheckedChanged(sender As Object, e As EventArgs) Handles checkUsuario.CheckedChanged
        If checkUsuario.Checked Then
            Controles(False, True, False, True)
            Botones(True, True)
        End If
    End Sub








End Class
