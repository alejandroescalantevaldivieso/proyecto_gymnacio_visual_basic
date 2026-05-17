Imports System.Data
Imports System.Data.SqlClient

Public Class frmCrearMembresia

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daMembresia As SqlDataAdapter
    Dim daPlanes As SqlDataAdapter
    Dim daEmpleado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmCrearMembresia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistrosEnCbxPlanes()  ' Llenar combobox de planes
        MostrarRegistrosEncbxEntrenador() ' Llenar combobox de empleados
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar las membresías activas
        daMembresia = New SqlDataAdapter("Operacion.spMembresiaListarActivas", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.Membresia"
        daMembresia.Fill(dsDatos, "Operacion.Membresia")

        ' Llena datos de planes para el combobox
        daPlanes = New SqlDataAdapter("Operacion.spPlanesListarActivos", cn)
        daPlanes.Fill(dsDatos, "Planes")

        ' Llena datos de empleados para el combobox
        daEmpleado = New SqlDataAdapter("Administracion.spEmpleadoListarActivos", cn)
        daEmpleado.Fill(dsDatos, "Empleado")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Operacion.Membresia").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Operacion.Membresia").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Operacion.Membresia").Rows(vPosicion).Item("MembresiaCodigo").ToString
            txtPrecioFinal.Text = dsDatos.Tables("Operacion.Membresia").Rows(vPosicion).Item("MembresiaPrecioFinal").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Operacion.Membresia").Rows(vPosicion).Item("MembresiaEstado").ToString

            ' Seleccionar el plan correspondiente en el combobox
            Dim codigoPlan As String = dsDatos.Tables("Operacion.Membresia").Rows(vPosicion).Item("MembresiaPlanesCodigo").ToString
            For i As Integer = 0 To cbxPlanes.Items.Count - 1
                If cbxPlanes.Items(i).ToString.StartsWith(codigoPlan & " - ") Then
                    cbxPlanes.SelectedIndex = i
                    Exit For
                End If
            Next

            ' Seleccionar el empleado correspondiente en el combobox
            Dim codigoEmpleado As String = dsDatos.Tables("Operacion.Membresia").Rows(vPosicion).Item("MembresiaEmpleadoCodigo").ToString
            For i As Integer = 0 To cbxEntrenador.Items.Count - 1
                If cbxEntrenador.Items(i).ToString.StartsWith(codigoEmpleado & " - ") Then
                    cbxEntrenador.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
            txtPrecioFinal.Clear()
            cbxEstado.SelectedIndex = -1
            cbxPlanes.SelectedIndex = -1
            cbxEntrenador.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvCrearMembresia.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Operacion.Membresia" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.Membresia").Rows.Count - 1
            ' Agrega el código de la membresía como el primer elemento (texto principal) del ListViewItem
            lvCrearMembresia.Items.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvCrearMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaPrecioFinal").ToString)
            lvCrearMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaEstado").ToString)
            lvCrearMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaPlanesCodigo").ToString)
            lvCrearMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaEmpleadoCodigo").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEnCbxPlanes()
        ' Llenar el combobox de planes con formato: Código - Nombre
        cbxPlanes.Items.Clear()
        If dsDatos.Tables("Planes").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Planes").Rows.Count - 1
                Dim codigoPlan As String = dsDatos.Tables("Planes").Rows(i).Item("PlanesCodigo").ToString
                Dim nombrePlan As String = dsDatos.Tables("Planes").Rows(i).Item("PlanesNombre").ToString
                Dim textoCombobox As String = codigoPlan & " - " & nombrePlan
                cbxPlanes.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub MostrarRegistrosEncbxEntrenador()
        ' Llenar el combobox de empleados con formato: Código - Nombre Completo
        cbxEntrenador.Items.Clear()
        If dsDatos.Tables("Empleado").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Empleado").Rows.Count - 1
                Dim codigoEmpleado As String = dsDatos.Tables("Empleado").Rows(i).Item("EmpleadoCodigo").ToString
                Dim nombreCompleto As String = dsDatos.Tables("Empleado").Rows(i).Item("EmpleadoNombres").ToString & " " &
                                               dsDatos.Tables("Empleado").Rows(i).Item("EmpleadoApellidoPaterno").ToString & " " &
                                               dsDatos.Tables("Empleado").Rows(i).Item("EmpleadoApellidoMaterno").ToString
                Dim textoCombobox As String = codigoEmpleado & " - " & nombreCompleto
                cbxEntrenador.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub Controles(Codigo As Boolean, PrecioFinal As Boolean, Estado As Boolean,
                          Planes As Boolean, Empleado As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        txtPrecioFinal.Enabled = PrecioFinal
        cbxEstado.Enabled = Estado
        cbxPlanes.Enabled = Planes
        cbxEntrenador.Enabled = Empleado
        lvCrearMembresia.Enabled = Vista
    End Sub

    Private Sub Botones(Agregar As Boolean, Actualizar As Boolean,
                        Cancelar As Boolean, Eliminar As Boolean, Buscar As Boolean)
        ' Habilita o deshabilita los botones del formulario según los parámetros booleanos
        btnAgregar.Enabled = Agregar
        btnActualizar.Enabled = Actualizar
        btnCancelar.Enabled = Cancelar
        btnEliminar.Enabled = Eliminar
        ''btnBuscar.Enabled = Buscar
    End Sub

    Private Sub lvCrearMembresia_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvCrearMembresia.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvCrearMembresia.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Operacion.Membresia").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de membresía) con el código en el DataSet
            If lvCrearMembresia.SelectedItems(0).Text = dsDatos.Tables("Operacion.Membresia").Rows(i).Item("MembresiaCodigo").ToString Then
                vPosicion = i ' Establece la posición actual al índice de la fila encontrada
                Exit For     ' Sale del bucle una vez que se encuentra la fila
            End If
        Next
        ' Muestra el registro correspondiente a la nueva posición
        MostrarRegistro()
    End Sub

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If btnAgregar.Text = "AGREGAR" Then
            ' Cambia el texto del botón a "GUARDAR" para indicar el modo de inserción
            btnAgregar.Text = "GUARDAR"
            ' Habilita los controles para la entrada de datos y deshabilita el ListView
            Controles(True, True, True, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(True, False, True, False, False)
            ' Limpia todas las cajas de texto y establece valores predeterminados para ComboBoxes
            txtCodigo.Clear()
            txtPrecioFinal.Text = "0.00" ' Valor predeterminado
            cbxEstado.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'A' (Activo)
            cbxPlanes.SelectedIndex = -1 ' Sin selección inicial
            cbxEntrenador.SelectedIndex = -1 ' Sin selección inicial

        Else ' Guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            ' 1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            ' 2. Validar Precio Final (obligatorio, numérico, >= 0)
            If Len(Trim(txtPrecioFinal.Text)) = 0 Then
                MessageBox.Show("El precio final es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPrecioFinal.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtPrecioFinal.Text) Then
                MessageBox.Show("El precio final debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPrecioFinal.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtPrecioFinal.Text) < 0 Then
                MessageBox.Show("El precio final debe ser mayor o igual a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPrecioFinal.Focus()
                Exit Sub
            End If

            ' 3. Validar Estado (solo A o I)
            If cbxEstado.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxEstado.Text) Then
                MessageBox.Show("Debe seleccionar un estado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEstado.Focus()
                Exit Sub
            End If
            If cbxEstado.Text.ToUpper() <> "A" AndAlso cbxEstado.Text.ToUpper() <> "I" Then
                MessageBox.Show("El estado debe ser A (Activo) o I (Inactivo)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEstado.Focus()
                Exit Sub
            End If

            ' 4. Validar Plan (obligatorio)
            If cbxPlanes.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxPlanes.Text) Then
                MessageBox.Show("Debe seleccionar un plan", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxPlanes.Focus()
                Exit Sub
            End If
            ' Validar que el código del plan tenga 7 caracteres
            Dim codigoPlanValidacion As String = cbxPlanes.Text.Split("-"c)(0).Trim()
            If Len(codigoPlanValidacion) <> 7 Then
                MessageBox.Show("El código del plan debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxPlanes.Focus()
                Exit Sub
            End If

            ' 5. Validar Empleado (obligatorio)
            If cbxEntrenador.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxEntrenador.Text) Then
                MessageBox.Show("Debe seleccionar un empleado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEntrenador.Focus()
                Exit Sub
            End If
            ' Validar que el código del empleado tenga 7 caracteres
            Dim codigoEmpleadoValidacion As String = cbxEntrenador.Text.Split("-"c)(0).Trim()
            If Len(codigoEmpleadoValidacion) <> 7 Then
                MessageBox.Show("El código del empleado debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEntrenador.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Operacion.spMembresiaInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarMembresia As New SqlCommand("Operacion.spMembresiaInsertar", cn)
            coRegistrarMembresia.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarMembresia.Parameters.Add(New SqlParameter("@MembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarMembresia.Parameters.Add(New SqlParameter("@MembresiaPrecioFinal", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPrecioFinal.Text)
            coRegistrarMembresia.Parameters.Add(New SqlParameter("@MembresiaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del plan (antes del guión)
            Dim codigoPlan As String = cbxPlanes.Text.Split("-"c)(0).Trim()
            coRegistrarMembresia.Parameters.Add(New SqlParameter("@MembresiaPlanesCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoPlan
            ' Extraer solo el código del empleado (antes del guión)
            Dim codigoEmpleado As String = cbxEntrenador.Text.Split("-"c)(0).Trim()
            coRegistrarMembresia.Parameters.Add(New SqlParameter("@MembresiaEmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoEmpleado

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarMembresia.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Membresía Guardada Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar la membresía." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, True)
            If dsDatos.Tables("Operacion.Membresia").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else ' No existen registros
                Botones(True, False, False, False, False)
            End If

        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If btnActualizar.Text = "ACTUALIZAR" Then
            ' Cambia el texto del botón a "GUARDAR" para indicar el modo de actualización
            btnActualizar.Text = "GUARDAR"
            ' Habilita los controles para la edición (excepto el código) y deshabilita el ListView
            Controles(False, True, False, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Precio Final (obligatorio, numérico, >= 0)
            If Len(Trim(txtPrecioFinal.Text)) = 0 Then
                MessageBox.Show("El precio final es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPrecioFinal.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtPrecioFinal.Text) Then
                MessageBox.Show("El precio final debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPrecioFinal.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtPrecioFinal.Text) < 0 Then
                MessageBox.Show("El precio final debe ser mayor o igual a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPrecioFinal.Focus()
                Exit Sub
            End If

            ' 3. Validar Estado (solo A o I)
            If cbxEstado.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxEstado.Text) Then
                MessageBox.Show("Debe seleccionar un estado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEstado.Focus()
                Exit Sub
            End If
            If cbxEstado.Text.ToUpper() <> "A" AndAlso cbxEstado.Text.ToUpper() <> "I" Then
                MessageBox.Show("El estado debe ser A (Activo) o I (Inactivo)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEstado.Focus()
                Exit Sub
            End If

            ' 4. Validar Plan (obligatorio)
            If cbxPlanes.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxPlanes.Text) Then
                MessageBox.Show("Debe seleccionar un plan", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxPlanes.Focus()
                Exit Sub
            End If
            ' Validar que el código del plan tenga 7 caracteres
            Dim codigoPlanValidacion As String = cbxPlanes.Text.Split("-"c)(0).Trim()
            If Len(codigoPlanValidacion) <> 7 Then
                MessageBox.Show("El código del plan debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxPlanes.Focus()
                Exit Sub
            End If

            ' 5. Validar Empleado (obligatorio)
            If cbxEntrenador.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxEntrenador.Text) Then
                MessageBox.Show("Debe seleccionar un empleado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEntrenador.Focus()
                Exit Sub
            End If
            ' Validar que el código del empleado tenga 7 caracteres
            Dim codigoEmpleadoValidacion As String = cbxEntrenador.Text.Split("-"c)(0).Trim()
            If Len(codigoEmpleadoValidacion) <> 7 Then
                MessageBox.Show("El código del empleado debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEntrenador.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Operacion.spMembresiaActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarMembresia As New SqlCommand("Operacion.spMembresiaActualizar", cn)
            coActualizarMembresia.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarMembresia.Parameters.Add(New SqlParameter("@MembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarMembresia.Parameters.Add(New SqlParameter("@MembresiaPrecioFinal", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPrecioFinal.Text)
            coActualizarMembresia.Parameters.Add(New SqlParameter("@MembresiaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del plan (antes del guión)
            Dim codigoPlan As String = cbxPlanes.Text.Split("-"c)(0).Trim()
            coActualizarMembresia.Parameters.Add(New SqlParameter("@MembresiaPlanesCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoPlan
            ' Extraer solo el código del empleado (antes del guión)
            Dim codigoEmpleado As String = cbxEntrenador.Text.Split("-"c)(0).Trim()
            coActualizarMembresia.Parameters.Add(New SqlParameter("@MembresiaEmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoEmpleado

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarMembresia.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Membresía Actualizada Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar la membresía." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, True)
            If dsDatos.Tables("Operacion.Membresia").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else ' No existen registros
                Botones(True, False, False, False, False)
            End If

        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        ' Restablece el texto de los botones "Agregar" y "Actualizar" a su estado original
        btnAgregar.Text = "AGREGAR"
        btnActualizar.Text = "ACTUALIZAR"
        ' Deshabilita los controles de edición y habilita el ListView
        Controles(False, False, False, False, False, True)
        ' Configura los botones a su estado inicial (según si hay registros)
        If dsDatos.Tables("Operacion.Membresia").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar la Membresía con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coMembresiaEliminar As New SqlCommand("Operacion.spMembresiaEliminar", cn)
                coMembresiaEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código de la membresía a eliminar
                coMembresiaEliminar.Parameters.Add(New SqlParameter("@MembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coMembresiaEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Membresía eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de membresía: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub


    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de membresía
        vMembresiaRecuperado = 0
        ' Crea una nueva instancia del formulario para ver membresías eliminadas
        Dim fMembresiaEliminada As New frmVerMembresiaEliminada ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fMembresiaEliminada.ShowDialog()
        ' Si una membresía fue recuperada en el formulario de eliminados
        If vMembresiaRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir la membresía recuperada
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class