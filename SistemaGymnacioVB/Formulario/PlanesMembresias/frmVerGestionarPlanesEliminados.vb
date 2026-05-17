Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerGestionarPlanesEliminados

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daPlanesEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerGestionarPlanesEliminados_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los planes inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los planes inactivos
        daPlanesEliminado = New SqlDataAdapter("Operacion.spPlanesListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.Planes"
        daPlanesEliminado.Fill(dsDatos, "Operacion.Planes")

        ' Si hay registros en la tabla de planes, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Operacion.Planes").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvGestionarPlanesEliminados.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de planes en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.Planes").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvGestionarPlanesEliminados.Items.Add(dsDatos.Tables("Operacion.Planes").Rows(i).Item("PlanesCodigo").ToString)
            lvGestionarPlanesEliminados.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Planes").Rows(i).Item("PlanesNombre").ToString)
            lvGestionarPlanesEliminados.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Planes").Rows(i).Item("PlanesPrecioBase").ToString)
            lvGestionarPlanesEliminados.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Planes").Rows(i).Item("PlanesDuracion").ToString)
            lvGestionarPlanesEliminados.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Planes").Rows(i).Item("PlanesEstado").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvGestionarPlanesEliminados.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un plan para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Plan: " & vbCrLf & lvGestionarPlanesEliminados.SelectedItems(0).SubItems(1).Text & " (" & lvGestionarPlanesEliminados.SelectedItems(0).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarPlan As New SqlCommand("Operacion.spPlanesRecuperar", cn)
                coRecuperarPlan.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del plan a recuperar
                coRecuperarPlan.Parameters.Add(New SqlParameter("@PlanesCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvGestionarPlanesEliminados.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarPlan.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Plan recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmGestionarPlanes para indicar que se recuperó un registro
                vPlanesRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el plan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvGestionarPlanesEliminados_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvGestionarPlanesEliminados.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvGestionarPlanesEliminados.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class
