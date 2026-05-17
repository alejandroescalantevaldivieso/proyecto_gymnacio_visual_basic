Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerHistorialRutinaEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daHistorialRutinaEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerHistorialRutinaEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los historiales de rutina inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los historiales de rutina inactivos
        daHistorialRutinaEliminado = New SqlDataAdapter("Administracion.spHistorialRutinaListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.HistorialRutina"
        daHistorialRutinaEliminado.Fill(dsDatos, "Administracion.HistorialRutina")

        ' Si hay registros en la tabla de historiales de rutina, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Administracion.HistorialRutina").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvHistorialRutinaEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de historiales de rutina en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.HistorialRutina").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvHistorialRutinaEliminado.Items.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaCodigo").ToString)
            lvHistorialRutinaEliminado.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaFecha"), Date).ToShortDateString())
            lvHistorialRutinaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaParteCuerpo").ToString)
            lvHistorialRutinaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaTiempo").ToString)
            lvHistorialRutinaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaEstado").ToString)
            lvHistorialRutinaEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaClienteCodigo").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvHistorialRutinaEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un historial de rutina para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Historial de Rutina: " & vbCrLf & lvHistorialRutinaEliminado.SelectedItems(0).SubItems(2).Text & " (" & lvHistorialRutinaEliminado.SelectedItems(0).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarHistorialRutina As New SqlCommand("Administracion.spHistorialRutinaRecuperar", cn)
                coRecuperarHistorialRutina.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del historial de rutina a recuperar
                coRecuperarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvHistorialRutinaEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarHistorialRutina.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Historial de Rutina recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmHistorialRutina para indicar que se recuperó un registro
                vHistorialRutinaRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el historial de rutina: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvHistorialRutinaEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvHistorialRutinaEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvHistorialRutinaEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class