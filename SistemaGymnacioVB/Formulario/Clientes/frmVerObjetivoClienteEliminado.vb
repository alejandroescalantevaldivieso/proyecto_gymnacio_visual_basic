Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerObjetivoClienteEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daObjetivoEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerObjetivoClienteEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los objetivos inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los objetivos inactivos
        daObjetivoEliminado = New SqlDataAdapter("Administracion.spObjetivoListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Objetivo"
        daObjetivoEliminado.Fill(dsDatos, "Administracion.Objetivo")

        ' Si hay registros en la tabla de objetivos, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Administracion.Objetivo").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvObjetivoClienteEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de objetivos en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Objetivo").Rows.Count - 1
            ' Agrega el código del objetivo como el primer elemento del ListViewItem
            lvObjetivoClienteEliminado.Items.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoCodigo").ToString)
            ' Agrega los subelementos correspondientes a las columnas del ListView
            lvObjetivoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoDescripcion").ToString)
            lvObjetivoClienteEliminado.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoFechaInicio"), Date).ToShortDateString())
            lvObjetivoClienteEliminado.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoFechaFin"), Date).ToShortDateString())
            lvObjetivoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoEstado").ToString)
            lvObjetivoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoTipoObjetivoCodigo").ToString)
            lvObjetivoClienteEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoClienteCodigo").ToString)
            ' Puedes añadir más SubItems si deseas mostrar más detalles del objetivo eliminado
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvObjetivoClienteEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un objetivo para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Objetivo: " & vbCrLf & lvObjetivoClienteEliminado.SelectedItems(0).SubItems(1).Text & " (" & lvObjetivoClienteEliminado.SelectedItems(0).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarObjetivo As New SqlCommand("Administracion.spObjetivoRecuperar", cn)
                coRecuperarObjetivo.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del objetivo a recuperar
                coRecuperarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvObjetivoClienteEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarObjetivo.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Objetivo recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmObjetivoCliente para indicar que se recuperó un registro
                vObjetivoRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el objetivo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvObjetivoClienteEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvObjetivoClienteEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvObjetivoClienteEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class