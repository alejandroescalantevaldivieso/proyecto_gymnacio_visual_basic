Imports System.Data.SqlClient
Imports System.Net.Http
Imports Microsoft.VisualBasic.FileIO

Public Class Login
    ' variables para la conexion
    Dim cn As SqlConnection
    Dim scVerificarUsuario As SqlCommand
    Dim scHistorial As SqlCommand
    Dim schistorialUsuario As SqlCommand
    Dim dsData As DataSet
    Dim daIdentificarUsuario As SqlDataAdapter
    Dim Posicion As Integer = 0


    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        ' abrimos la conexion
        cn = New SqlConnection(cCadenaBdGym)
    End Sub

    Private Sub btnInciar_Click(sender As Object, e As EventArgs) Handles btnIniciar.Click
        verificarUsuario()
    End Sub

    ' metodo para verificar a los usuario que ingresan
    Private Sub verificarUsuario()
        ' creamos el comando scVerificarUsuario
        scVerificarUsuario = New SqlCommand("Administracion.spVerificarUsuario", cn)
        ' asignamos un tipo al comando scVerificarUsuario
        scVerificarUsuario.CommandType = CommandType.StoredProcedure
        ' parametros de entrada para el comando scVerificarUsuario
        scVerificarUsuario.Parameters.Add(New SqlParameter("@Nombre", SqlDbType.NVarChar, 200, ParameterDirection.Input)).Value = txtUsuario.Text
        scVerificarUsuario.Parameters.Add(New SqlParameter("@Contraseña", SqlDbType.NVarChar, 200, ParameterDirection.Input)).Value = EncriptarTexto(txtContraseña.Text)
        ' parametro de salida para el comando scVerificarUsuario
        Dim paResultado As New SqlParameter
        paResultado.ParameterName = "@Resultado"
        paResultado.Direction = ParameterDirection.ReturnValue
        paResultado.SqlDbType = SqlDbType.Int
        scVerificarUsuario.Parameters.Add(paResultado)
        ' verificamos que la conexion este cerrada
        If cn.State <> ConnectionState.Closed Then
            cn.Close()
        End If
        ' abrimos la conexion
        cn.Open()
        ' variable para obtener el resultado de comando scVerificarUsuario
        Dim vResultado As Integer
        ' ejecutamos el comando scVerificarUsuario
        scVerificarUsuario.ExecuteNonQuery()
        ' obtener el resultado del comando scVerificarUsuario
        vResultado = scVerificarUsuario.Parameters("@Resultado").Value
        ' verificar resultado
        If vResultado = 1 Then
            ' instanciamos el formulario principal
            Dim principal As New Principal()
            ' obtenemos datos del usuario para mostrar en el formulario
            ' que usuario ingreso
            ObtenerDatoUsuario(principal)
            ' abrimos formulario
            principal.Show()
            ' limpiamos campos
            txtUsuario.Clear() : txtContraseña.Clear()
        Else
            MessageBox.Show("Credenciales Invalidas")
            txtUsuario.Clear() : txtContraseña.Clear() : txtUsuario.Focus()
        End If
    End Sub

    ' metodo para obtener datos del usuario 
    Private Sub ObtenerDatoUsuario(Principal As Principal)
        ' Identificar el usuario que ingresa
        dsData = New DataSet
        daIdentificarUsuario = New SqlDataAdapter("Administracion.spIdentificarUsuario", cn)
        daIdentificarUsuario.SelectCommand.CommandType = CommandType.StoredProcedure
        ' Agregar parametros al data adapter
        daIdentificarUsuario.SelectCommand.Parameters.Add(New SqlParameter("@Nombre", SqlDbType.NVarChar, 200, ParameterDirection.Input)).Value = txtUsuario.Text
        daIdentificarUsuario.SelectCommand.Parameters.Add(New SqlParameter("@Contraseña", SqlDbType.NVarChar, 200, ParameterDirection.Input)).Value = EncriptarTexto(txtContraseña.Text)
        daIdentificarUsuario.Fill(dsData, "IdentificarUsuario")
        ' Variables para almacenar informacion necesaria del comando daIdentificarUsuario
        Dim UsuarioCodigo As String
        Dim UsuarioNombre As String
        Dim RolNombre As String
        ' Almacenar Datos
        UsuarioCodigo = dsData.Tables("IdentificarUsuario").Rows(Posicion).Item("Codigo del Usuario").ToString
        UsuarioNombre = dsData.Tables("IdentificarUsuario").Rows(Posicion).Item("Nombre del Usuario").ToString
        RolNombre = dsData.Tables("IdentificarUsuario").Rows(Posicion).Item("Nombre del Rol").ToString
        ' metodo para registrar que usuarios ingresan a la aplicacion
        RegistroInicioSesion(UsuarioCodigo)
        ' mostramos el usuario con su codigo en el formulario principal
        Principal.lbeCodigo.Text = UsuarioCodigo
        Principal.lbeUsuario.Text = UsuarioNombre
    End Sub


    ' metodo para registrar todos los usuario que ingresan
    Private Sub RegistroInicioSesion(UsuarioCodigo As String)
        ' crear el comando
        schistorialUsuario = New SqlCommand("Administracion.spHistorialUsuario", cn)
        ' colocar el tipo de comando
        schistorialUsuario.CommandType = CommandType.StoredProcedure
        ' dar parametos al comando
        schistorialUsuario.Parameters.Add(New SqlParameter("@UsuarioCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = UsuarioCodigo
        ' verificamos la conexion
        If cn.State <> ConnectionState.Closed Then
            cn.Close()
        End If
        Try
            cn.Open()
            ' ejecutamos el comando
            schistorialUsuario.ExecuteNonQuery()
            ' cerramos la conexion
            cn.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.ToString, "ERROR")
        Finally
            cn.Close()
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) 
        Dim principal As New Principal()
        principal.Show()
    End Sub


End Class