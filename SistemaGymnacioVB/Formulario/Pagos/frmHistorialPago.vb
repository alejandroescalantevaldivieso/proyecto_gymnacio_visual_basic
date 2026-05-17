Imports System.Data
Imports System.Data.SqlClient

Public Class frmHistorialPago

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daHistorialPago As SqlDataAdapter
    Dim dsDatos As DataSet

    Private Sub frmHistorialPago_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        ' Extrae los datos para el formulario
        CrearDataSet()
        ' Llena el ListView con los datos del historial de pagos
        LlenarLista()
    End Sub

    Private Sub CrearDataSet()
        ' Inicializa la conexión a la base de datos
        cn = New SqlConnection(cCadenaBdGym)
        ' Inicializa el DataSet
        dsDatos = New DataSet
        ' Crea un SqlDataAdapter para listar el historial de pagos utilizando el procedimiento almacenado
        daHistorialPago = New SqlDataAdapter("Finanza.spHistorialPago", cn)
        ' Llena el DataSet con los datos del historial de pagos
        daHistorialPago.Fill(dsDatos, "HistorialPagos") ' Se le da un nombre a la tabla en el DataSet
    End Sub

    Private Sub LlenarLista()
        ' Limpia el ListView antes de llenarlo
        lvHistorialPago.Items.Clear()
        ' Verifica si hay registros en la tabla "HistorialPagos" del DataSet
        If dsDatos.Tables("HistorialPagos").Rows.Count > 0 Then
            ' Itera sobre cada fila de la tabla en el DataSet
            For i As Integer = 0 To dsDatos.Tables("HistorialPagos").Rows.Count - 1
                ' Crea un nuevo ListViewItem con la fecha formateada
                Dim item As New ListViewItem(CType(dsDatos.Tables("HistorialPagos").Rows(i).Item("FECHA"), Date).ToShortDateString())
                ' Agrega los subelementos (columnas adicionales) al ListViewItem
                item.SubItems.Add(dsDatos.Tables("HistorialPagos").Rows(i).Item("MONTO").ToString)
                item.SubItems.Add(dsDatos.Tables("HistorialPagos").Rows(i).Item("CODIGO DE CONTRATOS").ToString)
                ' Agrega el ListViewItem al ListView
                lvHistorialPago.Items.Add(item)
            Next
        End If
    End Sub

End Class