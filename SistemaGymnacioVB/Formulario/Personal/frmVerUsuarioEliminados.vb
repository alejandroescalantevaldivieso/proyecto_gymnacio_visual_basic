
Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerUsuarioEliminados

    Dim cn As SqlConnection
    Dim daUsuarioEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPsicion As Integer = 0
    Private Sub frmVerUsuarioEliminados_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  'Extrea los datos para el formulario
        LlenarEliminados()
        btnRecuperar.Enabled = False
    End Sub

    Private Sub LlenarEliminados()
        lvUsuarioEliminado.Items.Clear()
        For i As Integer = 0 To dsDatos.Tables("Administracion.Usuario").Rows.Count - 1
            lvUsuarioEliminado.Items.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioCodigo").ToString)
            lvUsuarioEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioNombre").ToString)
            lvUsuarioEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioContraseña").ToString)
            lvUsuarioEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioEstado").ToString)
            lvUsuarioEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioEmpleadoCodigo").ToString)
        Next

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym)
        dsDatos = New DataSet
        daUsuarioEliminado = New SqlDataAdapter("Administracion.spUsuarioListarInactivos", cn)
        daUsuarioEliminado.Fill(dsDatos, "Administracion.Usuario")

        If dsDatos.Tables("Administracion.Usuario").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        End If
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        If MessageBox.Show("¿Desea recuperar el Usuario  " & vbCrLf & lvUsuarioEliminado.SelectedItems(0).SubItems(1).Text & "?",
                           "Recuperacion de registros", MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            'comando
            Dim coRecuperarUsuario As New SqlCommand("Administracion.spUsuarioRecuperar", cn)
            coRecuperarUsuario.CommandType = CommandType.StoredProcedure
            'parametro
            coRecuperarUsuario.Parameters.Add(New SqlParameter("@UsuarioCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = lvUsuarioEliminado.SelectedItems(0).Text
            'ejecutar
            cn.Open()
            coRecuperarUsuario.ExecuteNonQuery()
            cn.Close()
            CrearDataSet()
            LlenarEliminados()
            MessageBox.Show("Usuario recuperado", "Recuperacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            vUsuarioRecuperado = 1
            btnRecuperar.Enabled = False

        End If
    End Sub

    Private Sub lvUsuarioEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvUsuarioEliminado.SelectedIndexChanged
        If lvUsuarioEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub


End Class