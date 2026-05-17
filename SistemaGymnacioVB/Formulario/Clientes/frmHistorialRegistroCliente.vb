Imports System.Data
Imports System.Data.SqlClient

Public Class frmHistorialRegistroCliente

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daHistorialRegistroCliente As SqlDataAdapter
    Dim dsDatos As DataSet

    Private Sub frmHistorialRegistroCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        ' Extrae los datos para el formulario
        CrearDataSet()
        ' Llena el ListView con los datos del historial de registro de cliente
        LlenarLista()
    End Sub

    Private Sub CrearDataSet()
        ' Inicializa la conexión a la base de datos
        cn = New SqlConnection(cCadenaBdGym)
        ' Inicializa el DataSet
        dsDatos = New DataSet
        ' Crea un SqlDataAdapter para listar el historial de registro de cliente
        ' Se asume que "Administracion.spListarHistorialRegistroClient" no necesita parámetros de entrada
        daHistorialRegistroCliente = New SqlDataAdapter("Administracion.spListarHistorialRegistroClient", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.HistorialRegistroCliente"
        daHistorialRegistroCliente.Fill(dsDatos, "Administracion.HistorialRegistroCliente")
    End Sub

    Private Sub LlenarLista()
        ' Limpia el ListView antes de llenarlo
        lvHistorialRegistroCliente.Items.Clear()
        ' Verifica si hay registros en la tabla "Administracion.HistorialRegistroCliente"
        If dsDatos.Tables("Administracion.HistorialRegistroCliente").Rows.Count > 0 Then
            ' Itera sobre cada fila de la tabla en el DataSet
            For i As Integer = 0 To dsDatos.Tables("Administracion.HistorialRegistroCliente").Rows.Count - 1
                ' Crea un nuevo ListViewItem con la fecha formateada
                Dim item As New ListViewItem(CType(dsDatos.Tables("Administracion.HistorialRegistroCliente").Rows(i).Item("HistorialRegistroClienteFecha"), Date).ToString("dd/MM/yyyy HH:mm:ss"))
                ' Agrega los subelementos (columnas adicionales) al ListViewItem
                item.SubItems.Add(dsDatos.Tables("Administracion.HistorialRegistroCliente").Rows(i).Item("HistorialRegistroClienteClienteCodigo").ToString)
                item.SubItems.Add(dsDatos.Tables("Administracion.HistorialRegistroCliente").Rows(i).Item("HistorialRegistroClienteUsuarioCodigo").ToString)
                ' Agrega el ListViewItem al ListView
                lvHistorialRegistroCliente.Items.Add(item)
            Next
        End If
    End Sub

End Class