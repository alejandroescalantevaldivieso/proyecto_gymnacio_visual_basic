Imports System.Data
Imports System.Data.SqlClient

Public Class frmRegistroAsistencia

    ' Variables que usaremos
    Dim cn As SqlConnection

    Private Sub frmRegistroAsistencia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Centra el formulario en la pantalla al cargarse
        Me.CenterToScreen()
        ' Inicializa la conexión a la base de datos
        cn = New SqlConnection(cCadenaBdGym)
    End Sub

    Private Sub btnVerificarAsistencia_Click(sender As Object, e As EventArgs) Handles btnVerificarAsistencia.Click
        ' Obtiene el número de documento ingresado por el usuario
        Dim numeroDocumento As String = Trim(txtNumeroDocumento.Text)

        ' --- Consistencia de Datos ---
        ' 1. Validar que el campo de número de documento no esté vacío
        If String.IsNullOrEmpty(numeroDocumento) Then
            MessageBox.Show("Por favor, ingrese el número de documento del cliente.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNumeroDocumento.Focus()
            Exit Sub
        End If

        ' --- Ejecutar el procedimiento almacenado para registrar asistencia ---
        Dim coRegistrarAsistencia As New SqlCommand("Operacion.spAsistencia", cn)
        coRegistrarAsistencia.CommandType = CommandType.StoredProcedure

        ' Agrega el parámetro para el número de documento del cliente
        coRegistrarAsistencia.Parameters.Add(New SqlParameter("@ClienteNumeroDocumento", SqlDbType.NChar, 12, ParameterDirection.Input)).Value = numeroDocumento

        ' Agrega un parámetro de retorno para capturar el valor devuelto por el procedimiento almacenado
        Dim returnParameter As New SqlParameter()
        returnParameter.ParameterName = "@ReturnVal"
        returnParameter.Direction = ParameterDirection.ReturnValue
        coRegistrarAsistencia.Parameters.Add(returnParameter)

        ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
        If cn.State <> ConnectionState.Closed Then
            cn.Close()
        End If

        Try
            cn.Open() ' Abre la conexión a la base de datos
            coRegistrarAsistencia.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado

            ' Obtiene el valor de retorno del procedimiento almacenado
            Dim resultadoSP As Integer = CType(returnParameter.Value, Integer)

            If resultadoSP = 1 Then
                MessageBox.Show("Asistencia registrada exitosamente para el cliente con documento: " & numeroDocumento, "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                txtNumeroDocumento.Clear() ' Limpia el campo después de un registro exitoso
                txtNumeroDocumento.Focus() ' Vuelve a enfocar el campo para el siguiente registro
            Else ' resultadoSP = 0
                MessageBox.Show("No se pudo registrar la asistencia. El cliente con documento: " & numeroDocumento & " no fue encontrado o no está activo.", "Error de Registro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNumeroDocumento.Focus()
            End If

        Catch ex As Exception
            ' Muestra un mensaje de error si ocurre una excepción
            MessageBox.Show("Ocurrió un error al intentar registrar la asistencia: " & vbCrLf & ex.Message, "Error Inesperado", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            cn.Close() ' Siempre cierra la conexión, incluso si hay un error
        End Try
    End Sub

End Class