Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerContratoMembresiaEliminada

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daContratoMembresiaEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0

    Private Sub frmVerContratoMembresiaEliminada_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los contratos de membresía inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los contratos de membresía inactivos
        daContratoMembresiaEliminado = New SqlDataAdapter("Operacion.spContratoMembresiaListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.ContratoMembresia"
        daContratoMembresiaEliminado.Fill(dsDatos, "Operacion.ContratoMembresia")

        ' Si hay registros en la tabla de contratos de membresía, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvVerContratoMembresiaEliminada.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de contratos de membresía en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvVerContratoMembresiaEliminada.Items.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaCodigo").ToString)
            lvVerContratoMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaEstado").ToString)
            lvVerContratoMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaContratoCodigo").ToString)
            lvVerContratoMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaMembresiaCodigo").ToString)
            lvVerContratoMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaClienteCodigo").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvVerContratoMembresiaEliminada.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un contrato de membresía para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Contrato de Membresía con código: " & vbCrLf & lvVerContratoMembresiaEliminada.SelectedItems(0).Text & "?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarContratoMembresia As New SqlCommand("Operacion.spContratoMembresiaRecuperar", cn)
                coRecuperarContratoMembresia.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del contrato de membresía a recuperar
                coRecuperarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvVerContratoMembresiaEliminada.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarContratoMembresia.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Contrato de Membresía recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmContratoMembresia para indicar que se recuperó un registro
                vContratoMembresiaRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el contrato de membresía: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvVerContratoMembresiaEliminada_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvVerContratoMembresiaEliminada.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvVerContratoMembresiaEliminada.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class