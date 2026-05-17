Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerPagoContratoMembresiaEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daPagoContratoMembresiaEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerPagoContratoMembresiaEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los pagos de contratos de membresía inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los pagos de contratos de membresía inactivos
        daPagoContratoMembresiaEliminado = New SqlDataAdapter("Finanza.spPagoContratoMembresiaListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Finanza.PagoContratoMembresia"
        daPagoContratoMembresiaEliminado.Fill(dsDatos, "Finanza.PagoContratoMembresia")

        ' Si hay registros en la tabla de pagos de contratos de membresía, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvVerPagoContratoMembresiaEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de pagos de contratos de membresía en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvVerPagoContratoMembresiaEliminado.Items.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaCodigo").ToString)
            lvVerPagoContratoMembresiaEliminado.Items(i).SubItems.Add(CType(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaFecha"), Date).ToShortDateString())
            lvVerPagoContratoMembresiaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaMonto").ToString)
            lvVerPagoContratoMembresiaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaEstado").ToString)
            lvVerPagoContratoMembresiaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaContratoMembresiaCodigo").ToString)
            lvVerPagoContratoMembresiaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaMetodoPagoCodigo").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvVerPagoContratoMembresiaEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un pago de contrato de membresía para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Pago de Contrato de Membresía con código: " & vbCrLf & lvVerPagoContratoMembresiaEliminado.SelectedItems(0).Text & "?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarPagoContratoMembresia As New SqlCommand("Finanza.spPagoContratoMembresiaRecuperar", cn)
                coRecuperarPagoContratoMembresia.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del pago de contrato de membresía a recuperar
                coRecuperarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvVerPagoContratoMembresiaEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarPagoContratoMembresia.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Pago de Contrato de Membresía recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmPagoContratoMembresia para indicar que se recuperó un registro
                vPagoContratoMembresiaRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el pago de contrato de membresía: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvVerPagoContratoMembresiaEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvVerPagoContratoMembresiaEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvVerPagoContratoMembresiaEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class
