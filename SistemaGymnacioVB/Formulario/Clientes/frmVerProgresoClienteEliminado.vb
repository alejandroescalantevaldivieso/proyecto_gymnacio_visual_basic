Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerProgresoClienteEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daProgresoEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerProgresoClienteEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los progresos inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los progresos inactivos
        daProgresoEliminado = New SqlDataAdapter("Administracion.spProgresoListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Progreso"
        daProgresoEliminado.Fill(dsDatos, "Administracion.Progreso")

        ' Si hay registros en la tabla de progresos, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Administracion.Progreso").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvProgresoClienteEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de progresos en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Progreso").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvProgresoClienteEliminado.Items.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoCodigo").ToString)
            lvProgresoClienteEliminado.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoFecha"), Date).ToShortDateString())
            lvProgresoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoDescripcion").ToString)
            lvProgresoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoPeso").ToString)
            lvProgresoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoAltura").ToString)
            lvProgresoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoImc").ToString)
            lvProgresoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoEstado").ToString)
            lvProgresoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoClienteCodigo").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvProgresoClienteEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un progreso para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Progreso: " & vbCrLf & lvProgresoClienteEliminado.SelectedItems(0).SubItems(2).Text & " (" & lvProgresoClienteEliminado.SelectedItems(0).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarProgreso As New SqlCommand("Administracion.spProgresoRecuperar", cn)
                coRecuperarProgreso.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del progreso a recuperar
                coRecuperarProgreso.Parameters.Add(New SqlParameter("@ProgresoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvProgresoClienteEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarProgreso.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Progreso recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmProgresoCliente para indicar que se recuperó un registro
                vProgresoRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el progreso: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvProgresoClienteEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvProgresoClienteEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvProgresoClienteEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class
