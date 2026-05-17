Imports System.Data
Imports System.Data.SqlClient

Public Class frmVerEmpleadoEliminado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daEmpleadoEliminado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0 ' Se mantiene por consistencia, aunque no se usa para navegación aquí

    Private Sub frmVerEmpleadoEliminado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        LlenarEliminados() ' Llena el ListView con los empleados inactivos
        btnRecuperar.Enabled = False ' Deshabilita el botón de recuperar al inicio
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los empleados inactivos
        daEmpleadoEliminado = New SqlDataAdapter("Administracion.spEmpleadoListarInactivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Empleado"
        daEmpleadoEliminado.Fill(dsDatos, "Administracion.Empleado")

        ' Si hay registros en la tabla de empleados, el botón de recuperar se mantiene deshabilitado
        ' hasta que se seleccione un elemento en el ListView.
        If dsDatos.Tables("Administracion.Empleado").Rows.Count > 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = False ' Si no hay registros, asegurar que el botón esté deshabilitado
        End If
    End Sub

    Private Sub LlenarEliminados()
        lvVerEmpleadoEliminado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla de empleados en el DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Empleado").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvVerEmpleadoEliminado.Items.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoCodigo").ToString)
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("NombreCompleto").ToString) ' Campo calculado
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoTipoDocumento").ToString) ' Nuevo: Tipo Documento
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoNumeroDocumento").ToString)
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoGenero").ToString) ' Nuevo: Género
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("Edad").ToString) ' Nuevo: Edad (campo calculado)
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoTelefono").ToString)
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoDireccion").ToString) ' Nuevo: Dirección
            lvVerEmpleadoEliminado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoEstado").ToString)
        Next
    End Sub

    Private Sub btnRecuperar_Click(sender As Object, e As EventArgs) Handles btnRecuperar.Click
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvVerEmpleadoEliminado.SelectedItems.Count = 0 Then
            MessageBox.Show("Por favor, seleccione un empleado para recuperar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        ' Muestra un cuadro de diálogo de confirmación antes de recuperar
        If MessageBox.Show("¿Desea recuperar el Empleado: " & vbCrLf & lvVerEmpleadoEliminado.SelectedItems(0).SubItems(1).Text & " (" & lvVerEmpleadoEliminado.SelectedItems(0).Text & ")?",
                           "Recuperación de Registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de recuperación
                Dim coRecuperarEmpleado As New SqlCommand("Administracion.spEmpleadoRecuperar", cn)
                coRecuperarEmpleado.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del empleado a recuperar
                coRecuperarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = lvVerEmpleadoEliminado.SelectedItems(0).Text

                cn.Open() ' Abre la conexión
                coRecuperarEmpleado.ExecuteNonQuery() ' Ejecuta el comando de recuperación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Empleado recuperado exitosamente", "Recuperación", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Actualiza el DataSet y el ListView para reflejar el cambio
                CrearDataSet()
                LlenarEliminados()

                ' Establece la variable compartida en frmRegistrarEmpleado para indicar que se recuperó un registro
                vEmpleadoRecuperado = 1
                btnRecuperar.Enabled = False ' Deshabilita el botón después de la recuperación
            Catch ex As Exception
                MessageBox.Show("Error al recuperar el empleado: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub

    Private Sub lvVerEmpleadoEliminado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvVerEmpleadoEliminado.SelectedIndexChanged
        ' Habilita o deshabilita el botón de recuperar según si hay un elemento seleccionado en el ListView
        If lvVerEmpleadoEliminado.SelectedItems.Count = 0 Then
            btnRecuperar.Enabled = False
        Else
            btnRecuperar.Enabled = True
        End If
    End Sub

End Class