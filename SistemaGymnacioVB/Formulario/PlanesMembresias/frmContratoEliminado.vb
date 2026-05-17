Imports System.Data
Imports System.Data.SqlClient

Public Class frmContratoEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daContratoEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0

    Private Sub frmContratoEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los contratos inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los contratos inactivos
        daContratoEliminado = New SqlDataAdapter("Operacion.spContratoListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.Contrato"
        daContratoEliminado.Fill(dsDatos, "Operacion.Contrato")

        ' Si hay registros en la tabla de contratos, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Operacion.Contrato").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvContratoEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de contratos en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.Contrato").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvContratoEliminado.Items.Add(dsDatos.Tables("Operacion.Contrato").Rows(i).Item("ContratoCodigo").ToString)
            lvContratoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Contrato").Rows(i).Item("ContratoDescripcion").ToString)
            lvContratoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Contrato").Rows(i).Item("ContratoTipo").ToString)
            lvContratoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Contrato").Rows(i).Item("ContratoEstado").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvContratoEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un contrato para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Contrato: " & vbCrLf & lvContratoEliminado.SelectedItems(0).SubItems(1).Text & " (" & lvContratoEliminado.SelectedItems(0).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarContrato As New SqlCommand("Operacion.spContratoRecuperar", cn)
                coRecuperarContrato.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del contrato a recuperar
                coRecuperarContrato.Parameters.Add(New SqlParameter("@ContratoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvContratoEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarContrato.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Contrato recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmGestionarContratos para indicar que se recuperó un registro
                vContratoRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el contrato: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvContratoEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvContratoEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvContratoEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class
