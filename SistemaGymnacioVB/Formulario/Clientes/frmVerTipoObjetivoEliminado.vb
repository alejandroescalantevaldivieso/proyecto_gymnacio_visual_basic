Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerTipoObjetivoEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daTipoObjetivoEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerTipoObjetivoEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los tipos de objetivo inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los tipos de objetivo inactivos
        daTipoObjetivoEliminado = New SqlDataAdapter("Administracion.spTipoObjetivoListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.TipoObjetivo"
        daTipoObjetivoEliminado.Fill(dsDatos, "Administracion.TipoObjetivo")

        ' Si hay registros en la tabla de tipos de objetivo, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Administracion.TipoObjetivo").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvTipoObjetivoEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de tipos de objetivo en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.TipoObjetivo").Rows.Count - 1
            ' Agrega el código del tipo de objetivo como el primer elemento del ListViewItem
            lvTipoObjetivoEliminado.Items.Add(dsDatos.Tables("Administracion.TipoObjetivo").Rows(i).Item("TipoObjetivoCodigo").ToString)
            ' Agrega los subelementos correspondientes a las columnas del ListView
            lvTipoObjetivoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.TipoObjetivo").Rows(i).Item("TipoObjetivoNombre").ToString) ' Nuevo campo
            lvTipoObjetivoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.TipoObjetivo").Rows(i).Item("TipoObjetivoDescripcion").ToString)
            lvTipoObjetivoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.TipoObjetivo").Rows(i).Item("TipoObjetivoEstado").ToString)
            ' Puedes añadir más SubItems si deseas mostrar más detalles del tipo de objetivo eliminado
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvTipoObjetivoEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un tipo de objetivo para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Tipo de Objetivo: " & vbCrLf & lvTipoObjetivoEliminado.SelectedItems(0).SubItems(1).Text & " (" & lvTipoObjetivoEliminado.SelectedItems(0).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarTipoObjetivo As New SqlCommand("Administracion.spTipoObjetivoRecuperar", cn)
                coRecuperarTipoObjetivo.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del tipo de objetivo a recuperar
                coRecuperarTipoObjetivo.Parameters.Add(New SqlParameter("@TipoObjetivoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvTipoObjetivoEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarTipoObjetivo.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Tipo de Objetivo recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmTipoObjetivo para indicar que se recuperó un registro
                vTipoObjetivoRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el tipo de objetivo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvTipoObjetivoEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvTipoObjetivoEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvTipoObjetivoEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class