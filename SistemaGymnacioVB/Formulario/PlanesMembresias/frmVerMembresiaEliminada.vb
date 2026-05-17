Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerMembresiaEliminada

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daMembresiaEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0

    Private Sub frmVerMembresiaEliminada_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con las membresías inactivas
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar las membresías inactivas
        daMembresiaEliminado = New SqlDataAdapter("Operacion.spMembresiaListarInactivas", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.Membresia"
        daMembresiaEliminado.Fill(dsDatos, "Operacion.Membresia")

        ' Si hay registros en la tabla de membresías, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Operacion.Membresia").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvVerMembresiaEliminada.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de membresías en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.Membresia").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvVerMembresiaEliminada.Items.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaCodigo").ToString)
            lvVerMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaPrecioFinal").ToString)
            lvVerMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaEstado").ToString)
            lvVerMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaPlanesCodigo").ToString)
            lvVerMembresiaEliminada.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaEmpleadoCodigo").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvVerMembresiaEliminada.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione una membresía para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar la Membresía: " & vbCrLf & lvVerMembresiaEliminada.SelectedItems(0).Text & " (Precio: " & lvVerMembresiaEliminada.SelectedItems(0).SubItems(1).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarMembresia As New SqlCommand("Operacion.spMembresiaRecuperar", cn)
                coRecuperarMembresia.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código de la membresía a recuperar
                coRecuperarMembresia.Parameters.Add(New SqlParameter("@MembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvVerMembresiaEliminada.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarMembresia.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Membresía recuperada exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmCrearMembresia para indicar que se recuperó un registro
                vMembresiaRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar la membresía: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvVerMembresiaEliminada_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvVerMembresiaEliminada.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvVerMembresiaEliminada.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class