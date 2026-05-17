Imports System.Data
Imports System.Data.SqlClient

Public Class frmRegistrarEmpleado

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daEmpleado As SqlDataAdapter
    Dim daRol As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmRegistrarEmpleado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistro()
        LlenarLista()
        MostrarRegistrosEnCbxRol() ' Llenar combobox de roles
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar los empleados activos
        daEmpleado = New SqlDataAdapter("Administracion.spEmpleadoListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Empleado"
        daEmpleado.Fill(dsDatos, "Administracion.Empleado")

        ' Llena datos de roles para el combobox
        daRol = New SqlDataAdapter("Administracion.spRolListarActivos", cn)
        daRol.Fill(dsDatos, "Rol")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, False, False, False, False, False, False, False, True) ' Se ajustó el número de parámetros
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Administracion.Empleado").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Administracion.Empleado").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoCodigo").ToString
            txtNombres.Text = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoNombres").ToString
            txtApellidoPaterno.Text = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoApellidoPaterno").ToString
            txtApellidoMaterno.Text = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoApellidoMaterno").ToString
            cbxTipoDocumento.SelectedItem = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoTipoDocumento").ToString
            txtNumeroDocumento.Text = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoNumeroDocumento").ToString
            cbxGenero.SelectedItem = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoGenero").ToString
            dtpFechaNacimiento.Value = CType(dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoFechaNacimiento"), Date)
            txttelefono.Text = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoTelefono").ToString
            txtDireccion.Text = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoDireccion").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoEstado").ToString

            ' Seleccionar el rol correspondiente en el combobox
            Dim codigoRol As String = dsDatos.Tables("Administracion.Empleado").Rows(vPosicion).Item("EmpleadoRolCodigo").ToString
            For i As Integer = 0 To cbxRol.Items.Count - 1
                If cbxRol.Items(i).ToString.StartsWith(codigoRol & " - ") Then
                    cbxRol.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
            txtNombres.Clear()
            txtApellidoPaterno.Clear()
            txtApellidoMaterno.Clear()
            cbxTipoDocumento.SelectedIndex = -1
            txtNumeroDocumento.Clear()
            cbxGenero.SelectedIndex = -1
            dtpFechaNacimiento.Value = DateTime.Now
            txttelefono.Clear()
            txtDireccion.Clear()
            cbxEstado.SelectedIndex = -1
            cbxRol.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvRegistrarEmpleado.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Administracion.Empleado" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Empleado").Rows.Count - 1
            ' Agrega el código del empleado como el primer elemento (texto principal) del ListViewItem
            lvRegistrarEmpleado.Items.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("NombreCompleto").ToString) ' Campo calculado
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoTipoDocumento").ToString) ' Nuevo: Tipo Documento
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoNumeroDocumento").ToString)
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoGenero").ToString) ' Nuevo: Género
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("Edad").ToString) ' Nuevo: Edad (campo calculado)
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoTelefono").ToString)
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoDireccion").ToString) ' Nuevo: Dirección
            lvRegistrarEmpleado.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoEstado").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEnCbxRol()
        ' Llenar el combobox de roles con formato: Código - Nombre
        cbxRol.Items.Clear()
        If dsDatos.Tables("Rol").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Rol").Rows.Count - 1
                Dim codigoRol As String = dsDatos.Tables("Rol").Rows(i).Item("RolCodigo").ToString
                Dim nombreRol As String = dsDatos.Tables("Rol").Rows(i).Item("RolNombre").ToString
                Dim textoCombobox As String = codigoRol & " - " & nombreRol
                cbxRol.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub Controles(Codigo As Boolean, Nombres As Boolean, ApellidoPaterno As Boolean, ApellidoMaterno As Boolean,
                          TipoDocumento As Boolean, NumeroDocumento As Boolean, Genero As Boolean, FechaNacimiento As Boolean,
                          Telefono As Boolean, Direccion As Boolean, Estado As Boolean, Rol As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        txtNombres.Enabled = Nombres
        txtApellidoPaterno.Enabled = ApellidoPaterno
        txtApellidoMaterno.Enabled = ApellidoMaterno
        cbxTipoDocumento.Enabled = TipoDocumento
        txtNumeroDocumento.Enabled = NumeroDocumento
        cbxGenero.Enabled = Genero
        dtpFechaNacimiento.Enabled = FechaNacimiento
        txttelefono.Enabled = Telefono
        txtDireccion.Enabled = Direccion
        cbxEstado.Enabled = Estado
        cbxRol.Enabled = Rol
        lvRegistrarEmpleado.Enabled = Vista
    End Sub

    Private Sub Botones(Agregar As Boolean, Actualizar As Boolean,
                        Cancelar As Boolean, Eliminar As Boolean, Buscar As Boolean)
        ' Habilita o deshabilita los botones del formulario según los parámetros booleanos
        btnAgregar.Enabled = Agregar
        btnActualizar.Enabled = Actualizar
        btnCancelar.Enabled = Cancelar
        btnEliminar.Enabled = Eliminar
        '' btnBuscar.Enabled = Buscar
    End Sub

    Private Sub lvRegistrarEmpleado_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvRegistrarEmpleado.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvRegistrarEmpleado.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Administracion.Empleado").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de empleado) con el código en el DataSet
            If lvRegistrarEmpleado.SelectedItems(0).Text = dsDatos.Tables("Administracion.Empleado").Rows(i).Item("EmpleadoCodigo").ToString Then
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
            Controles(True, True, True, True, True, True, True, True, True, True, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(True, False, True, False, False)
            ' Limpia todas las cajas de texto y establece valores predeterminados para ComboBoxes y DatePicker
            txtCodigo.Clear()
            txtNombres.Clear()
            txtApellidoPaterno.Clear()
            txtApellidoMaterno.Clear()
            cbxTipoDocumento.SelectedIndex = -1 ' Sin selección inicial
            txtNumeroDocumento.Clear()
            cbxGenero.SelectedIndex = -1 ' Sin selección inicial
            dtpFechaNacimiento.Value = DateTime.Now.AddYears(-18) ' Sugerir una edad mínima de 18 años
            txttelefono.Clear()
            txtDireccion.Text = "SIN DIRECCION" ' Valor predeterminado
            cbxEstado.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'A' (Activo)
            cbxRol.SelectedIndex = -1 ' Sin selección inicial

        Else ' Guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            ' 1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            ' 2. Validar Nombres (obligatorio, máximo 100 caracteres)
            If Len(Trim(txtNombres.Text)) = 0 Then
                MessageBox.Show("Los nombres son obligatorios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombres.Focus()
                Exit Sub
            End If
            If Len(Trim(txtNombres.Text)) > 100 Then
                MessageBox.Show("Los nombres no pueden exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombres.Focus()
                Exit Sub
            End If

            ' 3. Validar Apellido Paterno (obligatorio, máximo 100 caracteres)
            If Len(Trim(txtApellidoPaterno.Text)) = 0 Then
                MessageBox.Show("El apellido paterno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoPaterno.Focus()
                Exit Sub
            End If
            If Len(Trim(txtApellidoPaterno.Text)) > 100 Then
                MessageBox.Show("El apellido paterno no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoPaterno.Focus()
                Exit Sub
            End If

            ' 4. Validar Apellido Materno (obligatorio, máximo 100 caracteres)
            If Len(Trim(txtApellidoMaterno.Text)) = 0 Then
                MessageBox.Show("El apellido materno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoMaterno.Focus()
                Exit Sub
            End If
            If Len(Trim(txtApellidoMaterno.Text)) > 100 Then
                MessageBox.Show("El apellido materno no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoMaterno.Focus()
                Exit Sub
            End If

            ' 5. Validar Tipo de Documento (obligatorio)
            If cbxTipoDocumento.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxTipoDocumento.Text) Then
                MessageBox.Show("Debe seleccionar un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxTipoDocumento.Focus()
                Exit Sub
            End If

            ' 6. Validar Número de Documento (obligatorio, exactamente 12 caracteres)
            If Len(Trim(txtNumeroDocumento.Text)) = 0 Then
                MessageBox.Show("El número de documento debe esta completo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNumeroDocumento.Focus()
                Exit Sub
            End If

            ' 7. Validar Género (obligatorio, 'M' o 'F')
            If cbxGenero.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxGenero.Text) Then
                MessageBox.Show("Debe seleccionar un género (M: Masculino, F: Femenino)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If
            If cbxGenero.Text.ToUpper() <> "M" AndAlso cbxGenero.Text.ToUpper() <> "F" Then
                MessageBox.Show("El género debe ser M (Masculino) o F (Femenino)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If

            ' 8. Validar Fecha de Nacimiento (no futura)
            If dtpFechaNacimiento.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de nacimiento no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                lvRegistrarEmpleado.Focus()
                Exit Sub
            End If

            ' 9. Validar Teléfono (obligatorio, exactamente 9 caracteres)
            If Len(Trim(txttelefono.Text)) = 0 Or Len(Trim(txttelefono.Text)) <> 9 Then
                MessageBox.Show("El teléfono debe tener exactamente 9 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txttelefono.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txttelefono.Text) Then
                MessageBox.Show("El teléfono debe contener solo números", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txttelefono.Focus()
                Exit Sub
            End If

            ' 10. Validar Dirección (máximo 100 caracteres)
            If Len(Trim(txtDireccion.Text)) > 100 Then
                MessageBox.Show("La dirección no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtDireccion.Focus()
                Exit Sub
            End If

            ' 11. Validar Estado (solo A o I)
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

            ' 12. Validar Rol (obligatorio)
            If cbxRol.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxRol.Text) Then
                MessageBox.Show("Debe seleccionar un rol", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxRol.Focus()
                Exit Sub
            End If
            ' Validar que el código del rol tenga 7 caracteres
            Dim codigoRolValidacion As String = cbxRol.Text.Split("-"c)(0).Trim()
            If Len(codigoRolValidacion) <> 7 Then
                MessageBox.Show("El código del rol debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxRol.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Administracion.spEmpleadoInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarEmpleado As New SqlCommand("Administracion.spEmpleadoInsertar", cn)
            coRegistrarEmpleado.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoNombres", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtNombres.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoApellidoPaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoPaterno.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoApellidoMaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoMaterno.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoTipoDocumento", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxTipoDocumento.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoNumeroDocumento", SqlDbType.NChar, 12, ParameterDirection.Input)).Value = txtNumeroDocumento.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoGenero", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxGenero.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoFechaNacimiento", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaNacimiento.Value.Date
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoTelefono", SqlDbType.NChar, 9, ParameterDirection.Input)).Value = txttelefono.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoDireccion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtDireccion.Text
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del rol (antes del guión)
            Dim codigoRol As String = cbxRol.Text.Split("-"c)(0).Trim()
            coRegistrarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoRolCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoRol

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarEmpleado.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Empleado Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código, documento o teléfono)
                MessageBox.Show("No se pudo guardar el empleado." & vbCrLf & "Verifique si el código, número de documento o teléfono ya existen o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Empleado").Rows.Count > 0 Then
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
            Controles(False, True, True, True, True, True, True, True, True, True, False, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Nombres (obligatorio, máximo 100 caracteres)
            If Len(Trim(txtNombres.Text)) = 0 Then
                MessageBox.Show("Los nombres son obligatorios", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombres.Focus()
                Exit Sub
            End If
            If Len(Trim(txtNombres.Text)) > 100 Then
                MessageBox.Show("Los nombres no pueden exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombres.Focus()
                Exit Sub
            End If

            ' 3. Validar Apellido Paterno (obligatorio, máximo 100 caracteres)
            If Len(Trim(txtApellidoPaterno.Text)) = 0 Then
                MessageBox.Show("El apellido paterno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoPaterno.Focus()
                Exit Sub
            End If
            If Len(Trim(txtApellidoPaterno.Text)) > 100 Then
                MessageBox.Show("El apellido paterno no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoPaterno.Focus()
                Exit Sub
            End If

            ' 4. Validar Apellido Materno (obligatorio, máximo 100 caracteres)
            If Len(Trim(txtApellidoMaterno.Text)) = 0 Then
                MessageBox.Show("El apellido materno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoMaterno.Focus()
                Exit Sub
            End If
            If Len(Trim(txtApellidoMaterno.Text)) > 100 Then
                MessageBox.Show("El apellido materno no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoMaterno.Focus()
                Exit Sub
            End If

            ' 5. Validar Tipo de Documento (obligatorio)
            If cbxTipoDocumento.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxTipoDocumento.Text) Then
                MessageBox.Show("Debe seleccionar un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxTipoDocumento.Focus()
                Exit Sub
            End If

            ' 6. Validar Número de Documento (obligatorio, exactamente 12 caracteres)
            If Len(Trim(txtNumeroDocumento.Text)) = 0 Then
                MessageBox.Show("El número de documento debe esta completo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNumeroDocumento.Focus()
                Exit Sub
            End If

            ' 7. Validar Género (obligatorio, 'M' o 'F')
            If cbxGenero.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxGenero.Text) Then
                MessageBox.Show("Debe seleccionar un género (M: Masculino, F: Femenino)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If
            If cbxGenero.Text.ToUpper() <> "M" AndAlso cbxGenero.Text.ToUpper() <> "F" Then
                MessageBox.Show("El género debe ser M (Masculino) o F (Femenino)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If

            ' 8. Validar Fecha de Nacimiento (no futura)
            If dtpFechaNacimiento.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de nacimiento no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                lvRegistrarEmpleado.Focus()
                Exit Sub
            End If

            ' 9. Validar Teléfono (obligatorio, exactamente 9 caracteres)
            If Len(Trim(txttelefono.Text)) = 0 Or Len(Trim(txttelefono.Text)) <> 9 Then
                MessageBox.Show("El teléfono debe tener exactamente 9 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txttelefono.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txttelefono.Text) Then
                MessageBox.Show("El teléfono debe contener solo números", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txttelefono.Focus()
                Exit Sub
            End If

            ' 10. Validar Dirección (máximo 100 caracteres)
            If Len(Trim(txtDireccion.Text)) > 100 Then
                MessageBox.Show("La dirección no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtDireccion.Focus()
                Exit Sub
            End If

            ' 11. Validar Estado (solo A o I)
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

            ' 12. Validar Rol (obligatorio)
            If cbxRol.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxRol.Text) Then
                MessageBox.Show("Debe seleccionar un rol", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxRol.Focus()
                Exit Sub
            End If
            ' Validar que el código del rol tenga 7 caracteres
            Dim codigoRolValidacion As String = cbxRol.Text.Split("-"c)(0).Trim()
            If Len(codigoRolValidacion) <> 7 Then
                MessageBox.Show("El código del rol debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxRol.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Administracion.spEmpleadoActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarEmpleado As New SqlCommand("Administracion.spEmpleadoActualizar", cn)
            coActualizarEmpleado.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoNombres", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtNombres.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoApellidoPaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoPaterno.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoApellidoMaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoMaterno.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoTipoDocumento", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxTipoDocumento.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoNumeroDocumento", SqlDbType.NChar, 12, ParameterDirection.Input)).Value = txtNumeroDocumento.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoGenero", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxGenero.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoFechaNacimiento", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaNacimiento.Value.Date
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoTelefono", SqlDbType.NChar, 9, ParameterDirection.Input)).Value = txttelefono.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoDireccion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtDireccion.Text
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del rol (antes del guión)
            Dim codigoRol As String = cbxRol.Text.Split("-"c)(0).Trim()
            coActualizarEmpleado.Parameters.Add(New SqlParameter("@EmpleadoRolCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoRol

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarEmpleado.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Empleado Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el empleado." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Empleado").Rows.Count > 0 Then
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
        Controles(False, False, False, False, False, False, False, False, False, False, False, False, True)
        ' Configura los botones a su estado inicial (según si hay registros)
        If dsDatos.Tables("Administracion.Empleado").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Empleado con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coEmpleadoEliminar As New SqlCommand("Administracion.spEmpleadoEliminar", cn)
                coEmpleadoEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del empleado a eliminar
                coEmpleadoEliminar.Parameters.Add(New SqlParameter("@EmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coEmpleadoEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Empleado eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de empleado: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub



    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de empleado
        vEmpleadoRecuperado = 0
        ' Crea una nueva instancia del formulario para ver empleados eliminados
        Dim fEmpleadoEliminado As New frmVerEmpleadoEliminado ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fEmpleadoEliminado.ShowDialog()
        ' Si un empleado fue recuperado en el formulario de eliminados
        If vEmpleadoRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el empleado recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class