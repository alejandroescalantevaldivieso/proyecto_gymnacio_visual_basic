Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerDatosFisicosEliminados

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daDatoFisicoEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0
    Private Sub frmVerDatosFisicosEliminados_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los datos físicos inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los datos físicos inactivos
        daDatoFisicoEliminado = New SqlDataAdapter("Administracion.spDatoFisicoListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.DatoFisico"
        daDatoFisicoEliminado.Fill(dsDatos, "Administracion.DatoFisico")

        ' Si hay registros en la tabla de datos físicos, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Administracion.DatoFisico").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvDatosFisicosEliminados.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de datos físicos en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.DatoFisico").Rows.Count - 1
            ' Agrega el código del dato físico como el primer elemento del ListViewItem
            lvDatosFisicosEliminados.Items.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoCodigo").ToString)
            ' Agrega los subelementos correspondientes a las columnas del ListView
            lvDatosFisicosEliminados.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoPeso").ToString)
            lvDatosFisicosEliminados.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoAltura").ToString)
            lvDatosFisicosEliminados.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoImc").ToString)
            lvDatosFisicosEliminados.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoEstado").ToString)
            lvDatosFisicosEliminados.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoClienteCodigo").ToString)

        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvDatosFisicosEliminados.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un dato físico para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Dato Físico con código: " & vbCrLf & lvDatosFisicosEliminados.SelectedItems(0).Text & "?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarDatoFisico As New SqlCommand("Administracion.spDatoFisicoRecuperar", cn)
                coRecuperarDatoFisico.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del dato físico a recuperar
                coRecuperarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvDatosFisicosEliminados.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarDatoFisico.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Dato Físico recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                vDatoFisicoRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el dato físico: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvDatosFisicosEliminados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvDatosFisicosEliminados.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvDatosFisicosEliminados.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class