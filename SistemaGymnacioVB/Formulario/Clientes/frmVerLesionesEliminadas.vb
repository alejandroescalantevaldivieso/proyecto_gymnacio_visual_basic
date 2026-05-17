Imports System.Data
Imports System.Data.SqlClient
Public Class frmVerLesionesEliminadas

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daLesionEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerLesionesEliminadas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los datos físicos inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar las lesiones inactivas
        daLesionEliminado = New SqlDataAdapter("Administracion.spLesionListarInactivas", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Lesion"
        daLesionEliminado.Fill(dsDatos, "Administracion.Lesion")

        ' Si hay registros en la tabla de datos físicos, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Administracion.Lesion").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvLesionesEliminadas.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de datos físicos en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Lesion").Rows.Count - 1
            ' Agrega el código del dato físico como el primer elemento del ListViewItem
            lvLesionesEliminadas.Items.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionCodigo").ToString)
            ' Agrega los subelementos correspondientes a las columnas del ListView
            lvLesionesEliminadas.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionDescripcion").ToString)
            lvLesionesEliminadas.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionFecha").ToString) ' Formatear fecha
            lvLesionesEliminadas.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionGravedad").ToString)
            lvLesionesEliminadas.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionEstado").ToString)
            lvLesionesEliminadas.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionClienteCodigo").ToString)
            ' Puedes añadir más SubItems si deseas mostrar más detalles del dato físico eliminado
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvLesionesEliminadas.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione una lesión para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar la Lesión con código: " & vbCrLf & lvLesionesEliminadas.SelectedItems(0).Text & "?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarLesion As New SqlCommand("Administracion.spLesionRecuperar", cn)
                coRecuperarLesion.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código de la lesión a recuperar
                coRecuperarLesion.Parameters.Add(New SqlParameter("@LesionCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvLesionesEliminadas.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarLesion.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Lesión recuperada exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmRegistrarLesiones para indicar que se recuperó un registro
                vLesionRecuperada = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar la lesión: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvLesionesEliminadas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvLesionesEliminadas.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvLesionesEliminadas.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class