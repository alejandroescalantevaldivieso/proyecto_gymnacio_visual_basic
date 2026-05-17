Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerContratoPlanEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daContratoPlanEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0

    Private Sub frmVerContratoPlanEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los contratos de plan inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los contratos de plan inactivos
        daContratoPlanEliminado = New SqlDataAdapter("Operacion.spContratoPlanListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.ContratoPlan"
        daContratoPlanEliminado.Fill(dsDatos, "Operacion.ContratoPlan")

        ' Si hay registros en la tabla de contratos de plan, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Operacion.ContratoPlan").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvVerContratoPlanEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de contratos de plan en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.ContratoPlan").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvVerContratoPlanEliminado.Items.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanCodigo").ToString)
            lvVerContratoPlanEliminado.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanEstado").ToString)
            lvVerContratoPlanEliminado.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanContratoCodigo").ToString)
            lvVerContratoPlanEliminado.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanPlanesCodigo").ToString)
            lvVerContratoPlanEliminado.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanClienteCodigo").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvVerContratoPlanEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un contrato de plan para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Contrato de Plan con código: " & vbCrLf & lvVerContratoPlanEliminado.SelectedItems(0).Text & "?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarContratoPlan As New SqlCommand("Operacion.spContratoPlanRecuperar", cn)
                coRecuperarContratoPlan.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del contrato de plan a recuperar
                coRecuperarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvVerContratoPlanEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarContratoPlan.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Contrato de Plan recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmContratoPlan para indicar que se recuperó un registro
                vContratoPlanRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el contrato de plan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvVerContratoPlanEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvVerContratoPlanEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvVerContratoPlanEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class