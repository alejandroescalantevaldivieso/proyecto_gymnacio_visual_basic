Imports System.Data
Imports System.Data.SqlClient

Public Class frmRegistrarCliente

    Dim cn As SqlConnection
    Dim daRegistrarCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPsicion As Integer = 0
    Private Sub frmRegistrarCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  'Extrea los datos para el formulario
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym)
        dsDatos = New DataSet
        daRegistrarCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daRegistrarCliente.Fill(dsDatos, "Cliente")

        Controles(False, False, False, False, False, False, False, False, False, False, False, True)
        If dsDatos.Tables("Cliente").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else 'no existen registros
            Botones(True, False, False, True, False)
        End If
    End Sub

    Private Sub MostrarRegistro()
        'Mostrar el registro si existen
        If dsDatos.Tables("Cliente").Rows.Count > 0 Then
            'Mostrar los datos del primer registro en las cajas texto
            txtCodigo.Text = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteCodigo").ToString
            txtNombres.Text = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteNombres").ToString
            txtApellidoPaterno.Text = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteApellidoPaterno").ToString
            txtApellidoMaterno.Text = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteApellidoMaterno").ToString
            cbxTipoDocumento.SelectedItem = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteTipoDocumento").ToString
            txtNumeroDocumento.Text = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteNumeroDocumento").ToString
            cbxGenero.SelectedItem = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteGenero").ToString
            dtpFechaNacimiento.Value = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteFechaNacimiento").ToString
            txtTelefono.Text = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteTelefono").ToString
            txtDireccion.Text = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteDireccion").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Cliente").Rows(vPsicion).Item("ClienteEstado").ToString
        End If
    End Sub

    Private Sub LlenarLista()
        lvRegistrarCliente.Items.Clear()
        For i As Integer = 0 To dsDatos.Tables("Cliente").Rows.Count - 1
            lvRegistrarCliente.Items.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteCodigo").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("NombreCompleto").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteTipoDocumento").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteNumeroDocumento").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteGenero").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("Edad").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteTelefono").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteDireccion").ToString)
            lvRegistrarCliente.Items(i).SubItems.Add(dsDatos.Tables("Cliente").Rows(i).Item("ClienteEstado").ToString)
        Next
    End Sub

    Private Sub Controles(Codigo As Boolean, nombres As Boolean, apellidoPaterno As Boolean,
                          apellidoMaterno As Boolean, tipoDocumento As Boolean, numeroDocumento As Boolean,
                          Genero As Boolean, fechaNacimiento As Boolean, telefono As Boolean,
                          direccion As Boolean, estado As Boolean, lista As Boolean)
        txtCodigo.Enabled = Codigo
        txtNombres.Enabled = nombres
        txtApellidoPaterno.Enabled = apellidoPaterno
        txtApellidoMaterno.Enabled = apellidoMaterno
        cbxTipoDocumento.Enabled = tipoDocumento
        txtNumeroDocumento.Enabled = numeroDocumento
        cbxGenero.Enabled = Genero
        dtpFechaNacimiento.Enabled = fechaNacimiento
        txtTelefono.Enabled = telefono
        txtDireccion.Enabled = direccion
        cbxEstado.Enabled = estado
        lvRegistrarCliente.Enabled = lista

    End Sub

    Private Sub lvRegistrarCliente_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvRegistrarCliente.SelectedIndexChanged
        If lvRegistrarCliente.SelectedItems.Count = 0 Then
            Exit Sub
        End If
        For i As Integer = 0 To dsDatos.Tables("Cliente").Rows.Count - 1
            If lvRegistrarCliente.SelectedItems(0).Text = dsDatos.Tables("Cliente").Rows(i).Item("ClienteCodigo").ToString Then
                vPsicion = i
                Exit For
            End If
        Next
        MostrarRegistro()
    End Sub

    Private Sub Botones(Agregar As Boolean, Actualizar As Boolean,
                        Cancelar As Boolean,
                        Eliminar As Boolean, Buscar As Boolean)
        btnAgregar.Enabled = Agregar
        btnActualizar.Enabled = Actualizar
        btnCancelar.Enabled = Cancelar
        btnEliminar.Enabled = Eliminar
        ''btnBuscar.Enabled = Buscar

    End Sub

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If btnAgregar.Text = "AGREGAR" Then
            btnAgregar.Text = "GUARDAR"
            Controles(True, True, True, True, True, True, True, True, True, True, True, False)
            txtCodigo.Clear() : txtNombres.Clear() : txtApellidoPaterno.Clear()
            txtApellidoMaterno.Clear()
            cbxTipoDocumento.SelectedIndex = 0
            txtNumeroDocumento.Clear() : dtpFechaNacimiento.ResetText() : txtTelefono.Clear()
            cbxEstado.SelectedIndex = 0
            cbxGenero.SelectedIndex = 0
            txtDireccion.Clear()
            Botones(True, False, True, True, False)

        Else 'guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            'Consistencia a los datos

            '1. Validar Código (obligatorio, exactamente 8 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 8 Then
                MessageBox.Show("El código debe tener exactamente 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            '2. Validar Nombres (obligatorio)
            If Len(Trim(txtNombres.Text)) = 0 Then
                MessageBox.Show("El nombre es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombres.Focus()
                Exit Sub
            End If

            '3. Validar Apellido Paterno (obligatorio)
            If Len(Trim(txtApellidoPaterno.Text)) = 0 Then
                MessageBox.Show("El apellido paterno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoPaterno.Focus()
                Exit Sub
            End If

            '4. Validar Apellido Materno (obligatorio)
            If Len(Trim(txtApellidoMaterno.Text)) = 0 Then
                MessageBox.Show("El apellido materno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoMaterno.Focus()
                Exit Sub
            End If

            '5. Validar Tipo de Documento (obligatorio, valores específicos)
            If cbxTipoDocumento.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxTipoDocumento.Text) Then
                MessageBox.Show("Debe seleccionar un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxTipoDocumento.Focus()
                Exit Sub
            End If

            Dim tiposValidos As String() = {"DNI", "PASAPORTE", "CARNET DE EXTRANJERIA", "RUC"}
            If Not tiposValidos.Contains(cbxTipoDocumento.Text.ToUpper()) Then
                MessageBox.Show("Tipo de documento no válido. Debe ser: DNI, PASAPORTE, CARNET DE EXTRANJERIA o RUC", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxTipoDocumento.Focus()
                Exit Sub
            End If

            '6. Validar Número de Documento (obligatorio, máximo 12 caracteres)
            If Len(Trim(txtNumeroDocumento.Text)) = 0 Then
                MessageBox.Show("El número de documento es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNumeroDocumento.Focus()
                Exit Sub
            End If

            If Len(Trim(txtNumeroDocumento.Text)) > 12 Then
                MessageBox.Show("El número de documento no puede exceder 12 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNumeroDocumento.Focus()
                Exit Sub
            End If

            '7. Validar DNI específicamente (si es DNI debe tener 8 dígitos)
            If cbxTipoDocumento.Text.ToUpper() = "DNI" Then
                If Len(Trim(txtNumeroDocumento.Text)) <> 8 OrElse Not IsNumeric(txtNumeroDocumento.Text) Then
                    MessageBox.Show("El DNI debe tener exactamente 8 dígitos numéricos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtNumeroDocumento.Focus()
                    Exit Sub
                End If
            End If

            '8. Validar Género (obligatorio, solo M o F)
            If cbxGenero.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxGenero.Text) Then
                MessageBox.Show("Debe seleccionar un género", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If

            If cbxGenero.Text.ToUpper() <> "M" AndAlso cbxGenero.Text.ToUpper() <> "F" Then
                MessageBox.Show("El género debe ser M (Masculino) o F (Femenino)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If

            '9. Validar Fecha de Nacimiento (no puede ser mayor a la fecha actual)
            If dtpFechaNacimiento.Value > DateTime.Now.Date Then
                MessageBox.Show("La fecha de nacimiento no puede ser mayor a la fecha actual", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaNacimiento.Focus()
                Exit Sub
            End If

            '10. Validar Teléfono (obligatorio, exactamente 9 caracteres, solo números)
            If Len(Trim(txtTelefono.Text)) = 0 Then
                MessageBox.Show("El teléfono es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTelefono.Focus()
                Exit Sub
            End If

            If Len(Trim(txtTelefono.Text)) <> 9 OrElse Not IsNumeric(txtTelefono.Text) Then
                MessageBox.Show("El teléfono debe tener exactamente 9 dígitos numéricos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTelefono.Focus()
                Exit Sub
            End If

            '11. Validar Estado (solo A o I)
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
#End Region

            'consumir el procedimiento almacenado: Administracion.spClienteInsertar
            '1.crear un comando: texto, conexion, tipo(StoreProcedure)
            Dim coRegistrarCliente As New SqlCommand("Administracion.spClienteInsertar", cn)
            coRegistrarCliente.CommandType = CommandType.StoredProcedure

            '2. parametros : Nombre, tipo de datos, tamaño (texto), direccion , valor(imput)
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteNombres", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtNombres.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteApellidoPaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoPaterno.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteApellidoMaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoMaterno.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteTipoDocumento", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxTipoDocumento.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteNumeroDocumento", SqlDbType.NChar, 12, ParameterDirection.Input)).Value = txtNumeroDocumento.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteGenero", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxGenero.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteFechaNacimiento", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaNacimiento.Value
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteTelefono", SqlDbType.NChar, 9, ParameterDirection.Input)).Value = txtTelefono.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteDireccion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtDireccion.Text
            coRegistrarCliente.Parameters.Add(New SqlParameter("@ClienteEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text

            '3. abrir conexion, ejecutar el comando , cerrar la conexion, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close()
            End If

            Try
                cn.Open()
                coRegistrarCliente.ExecuteNonQuery()
                MessageBox.Show("Cliente Guardado")
                ''registramos quien registro al cliente
                Dim coHistorialRegistroCliente As New SqlCommand("Administracion.spHistorialRegistroCliente", cn)
                coHistorialRegistroCliente.CommandType = CommandType.StoredProcedure
                coHistorialRegistroCliente.ExecuteNonQuery()
            Catch ex As Exception
                MessageBox.Show("No se pudo registrar al cliente, verifique dupliccidad de campos")
                Exit Sub
            Finally
                cn.Close()
            End Try

            CrearDataSet()
            LlenarLista()

            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Cliente").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else 'no existen registros
                Botones(True, False, False, True, False)
            End If

        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        btnAgregar.Text = "AGREGAR"
        btnActualizar.Text = "ACTUALIZAR"
        Controles(False, False, False, False, False, False, False, False, False, False, False, True)
        If dsDatos.Tables("Cliente").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else 'no existen registros
            Botones(True, False, False, True, False)
        End If
        MostrarRegistro()
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If btnActualizar.Text = "ACTUALIZAR" Then
            btnActualizar.Text = "GUARDAR"
            Controles(False, True, True, True, True, True, True, True, True, True, False, False)
            Botones(False, True, True, True, False)

        Else 'guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            'Consistencia a los datos

            '2. Validar Nombres (obligatorio)
            If Len(Trim(txtNombres.Text)) = 0 Then
                MessageBox.Show("El nombre es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombres.Focus()
                Exit Sub
            End If

            '3. Validar Apellido Paterno (obligatorio)
            If Len(Trim(txtApellidoPaterno.Text)) = 0 Then
                MessageBox.Show("El apellido paterno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoPaterno.Focus()
                Exit Sub
            End If

            '4. Validar Apellido Materno (obligatorio)
            If Len(Trim(txtApellidoMaterno.Text)) = 0 Then
                MessageBox.Show("El apellido materno es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtApellidoMaterno.Focus()
                Exit Sub
            End If

            '5. Validar Tipo de Documento (obligatorio, valores específicos)
            If cbxTipoDocumento.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxTipoDocumento.Text) Then
                MessageBox.Show("Debe seleccionar un tipo de documento", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxTipoDocumento.Focus()
                Exit Sub
            End If

            Dim tiposValidos As String() = {"DNI", "PASAPORTE", "CARNET DE EXTRANJERIA", "RUC"}
            If Not tiposValidos.Contains(cbxTipoDocumento.Text.ToUpper()) Then
                MessageBox.Show("Tipo de documento no válido. Debe ser: DNI, PASAPORTE, CARNET DE EXTRANJERIA o RUC", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxTipoDocumento.Focus()
                Exit Sub
            End If

            '6. Validar Número de Documento (obligatorio, máximo 12 caracteres)
            If Len(Trim(txtNumeroDocumento.Text)) = 0 Then
                MessageBox.Show("El número de documento es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNumeroDocumento.Focus()
                Exit Sub
            End If

            If Len(Trim(txtNumeroDocumento.Text)) > 12 Then
                MessageBox.Show("El número de documento no puede exceder 12 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNumeroDocumento.Focus()
                Exit Sub
            End If

            '7. Validar DNI específicamente (si es DNI debe tener 8 dígitos)
            If cbxTipoDocumento.Text.ToUpper() = "DNI" Then
                If Len(Trim(txtNumeroDocumento.Text)) <> 8 OrElse Not IsNumeric(txtNumeroDocumento.Text) Then
                    MessageBox.Show("El DNI debe tener exactamente 8 dígitos numéricos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtNumeroDocumento.Focus()
                    Exit Sub
                End If
            End If

            '8. Validar Género (obligatorio, solo M o F)
            If cbxGenero.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxGenero.Text) Then
                MessageBox.Show("Debe seleccionar un género", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If

            If cbxGenero.Text.ToUpper() <> "M" AndAlso cbxGenero.Text.ToUpper() <> "F" Then
                MessageBox.Show("El género debe ser M (Masculino) o F (Femenino)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGenero.Focus()
                Exit Sub
            End If

            '9. Validar Fecha de Nacimiento (no puede ser mayor a la fecha actual)
            If dtpFechaNacimiento.Value > DateTime.Now.Date Then
                MessageBox.Show("La fecha de nacimiento no puede ser mayor a la fecha actual", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaNacimiento.Focus()
                Exit Sub
            End If

            '10. Validar Teléfono (obligatorio, exactamente 9 caracteres, solo números)
            If Len(Trim(txtTelefono.Text)) = 0 Then
                MessageBox.Show("El teléfono es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTelefono.Focus()
                Exit Sub
            End If

            If Len(Trim(txtTelefono.Text)) <> 9 OrElse Not IsNumeric(txtTelefono.Text) Then
                MessageBox.Show("El teléfono debe tener exactamente 9 dígitos numéricos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTelefono.Focus()
                Exit Sub
            End If

            '11. Validar Estado (solo A o I)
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
#End Region

            'consumir el procedimiento almacenado: Administracion.spClienteInsertar
            '1.crear un comando: texto, conexion, tipo(StoreProcedure)
            Dim coActualizarCliente As New SqlCommand("Administracion.spClienteActualizar", cn)
            coActualizarCliente.CommandType = CommandType.StoredProcedure

            '2. parametros : Nombre, tipo de datos, tamaño (texto), direccion , valor(imput)
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteNombres", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtNombres.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteApellidoPaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoPaterno.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteApellidoMaterno", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtApellidoMaterno.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteTipoDocumento", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxTipoDocumento.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteNumeroDocumento", SqlDbType.NChar, 12, ParameterDirection.Input)).Value = txtNumeroDocumento.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteGenero", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxGenero.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteFechaNacimiento", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaNacimiento.Value
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteTelefono", SqlDbType.NChar, 9, ParameterDirection.Input)).Value = txtTelefono.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteDireccion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txtDireccion.Text
            coActualizarCliente.Parameters.Add(New SqlParameter("@ClienteEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text

            '3. abrir conexion, ejecutar el comando , cerrar la conexion, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close()
            End If

            Try
                cn.Open()
                coActualizarCliente.ExecuteNonQuery()
                MessageBox.Show("Cliente Guardado")
            Catch ex As Exception
                MessageBox.Show("No se pudo registrar al cliente, verifique dupliccidad de campos")
                Exit Sub
            Finally
                cn.Close()
            End Try

            CrearDataSet()
            LlenarLista()

            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Cliente").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else 'no existen registros
                Botones(True, False, False, True, False)
            End If

        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If MessageBox.Show("¿Desea eliminar el Cliente " & vbCrLf & Trim(txtNombres.Text) & "?",
                            "Eliminacion de registros", MessageBoxButtons.OKCancel,
                             MessageBoxIcon.Error, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            'comando
            Dim coEliminarCliente As New SqlCommand("Administracion.spClienteEliminar", cn)
            coEliminarCliente.CommandType = CommandType.StoredProcedure
            'parametro
            coEliminarCliente.Parameters.Add(New SqlParameter("@ClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = txtCodigo.Text
            'ejecutar
            cn.Open()
            coEliminarCliente.ExecuteNonQuery()
            MessageBox.Show("Registro eliminado")
            vPsicion = 0
            CrearDataSet()
            MostrarRegistro()
            LlenarLista()
        End If
    End Sub

    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        vClienteRecuperado = 0
        Dim fClienteEliminado As New frmClienteEliminado
        fClienteEliminado.ShowDialog()
        If vClienteRecuperado = 1 Then
            CrearDataSet()
            MostrarRegistro()
            LlenarLista()
        End If
    End Sub
End Class