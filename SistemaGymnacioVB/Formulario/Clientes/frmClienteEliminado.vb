Imports System.Data
Imports System.Data.SqlClient
Public Class frmClienteEliminado

    Dim cn As SqlConnection
    Dim daClienteEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPsicion As Integer = 0
    Private Sub frmClienteEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  'Extrea los datos para el formulario
        LlenarEliminados()
        btnRecuperar.Enabled = False
    End Sub

    Private Sub LlenarEliminados()
        lvClienteEliminado.Items.Clear()
        For i As Integer = 0 To dsDatos.Tables("Cliente").Rows.Count - 1
            lvClienteEliminado.Items.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteCodigo").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteNombres").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteApellidoPaterno").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteApellidoMaterno").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("NombreCompleto").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteTipoDocumento").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteNumeroDocumento").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteGenero").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteFechaNacimiento").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("Edad").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteTelefono").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteDireccion").ToString)
            lvClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteEstado").ToString)
        Next
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym)
        dsDatos = New DataSet
        daClienteEliminado = New SqlDataAdapter("Administracion.spClienteListarInactivos", cn)
        daClienteEliminado.Fill(dsDatos, "Cliente")

        If dsDatos.Tables("Cliente").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        End If
    End Sub

    Private Sub lvClienteEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvClienteEliminado.SelectedIndexChanged
        If lvClienteEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If

    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        If MessageBox.Show("¿Desea recuperar el Cliente  " & vbCrLf & lvClienteEliminado.SelectedItems(0).SubItems(4).Text & "?",
                            "Recuperacion de registros", MessageBoxButtons.OKCancel,
                             MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            'comando
            Dim coRecuperarCliente As New SqlCommand("Administracion.spClienteRecuperar", cn)
            coRecuperarCliente.CommandType = CommandType.StoredProcedure
            'parametro
            coRecuperarCliente.Parameters.Add(New SqlParameter("@ClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = lvClienteEliminado.SelectedItems(0).Text
            'ejecutar
            cn.Open()
            coRecuperarCliente.ExecuteNonQuery()
            cn.Close()
            CrearDataSet()
            LlenarEliminados()
            MessageBox.Show("Cliente recuperado", "Recuperacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            vClienteRecuperado = 1
            btnRecuperar.Enabled = False

        End If
    End Sub
End Class