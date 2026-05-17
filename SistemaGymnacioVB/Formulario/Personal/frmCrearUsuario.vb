''hacemos las importaciones que vamos usar
Imports System.Data
Imports System.Data.SqlClient
Public Class frmCrearUsuario

    ''variables que usaremos
    Dim cn As SqlConnection
    Dim daCrearUsuario As SqlDataAdapter
    Dim daEmpleado As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPsicion As Integer = 0
    Private Sub frmCrearUsuario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  'Extrea los datos para el formulario
        MostrarRegistro()
        LlenarLista()
        MostrarRegistrosEnCbxEmpleado()  'Llenar combobox de empleados
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym)
        dsDatos = New DataSet
        daCrearUsuario = New SqlDataAdapter("Administracion.spUsuarioListarActivos", cn)
        daCrearUsuario.Fill(dsDatos, "Administracion.Usuario")

        'Llenar datos de empleados para el combobox
        daEmpleado = New SqlDataAdapter("Administracion.spEmpleadoListarActivos", cn)
        daEmpleado.Fill(dsDatos, "Empleado")

        Controles(False, False, False, False, False, True)
        If dsDatos.Tables("Administracion.Usuario").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else 'no existen registros
            Botones(True, False, False, False, False)
        End If
    End Sub

    Private Sub MostrarRegistro()
        'Mostrar el registro si existen
        If dsDatos.Tables("Administracion.Usuario").Rows.Count > 0 Then
            'Mostrar los datos del primer registro en las cajas texto
            txtCodigo.Text = dsDatos.Tables("Administracion.Usuario").Rows(vPsicion).Item("UsuarioCodigo").ToString
            txtNombre.Text = dsDatos.Tables("Administracion.Usuario").Rows(vPsicion).Item("UsuarioNombre").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.Usuario").Rows(vPsicion).Item("UsuarioEstado").ToString
            txtContraseña.Text = dsDatos.Tables("Administracion.Usuario").Rows(vPsicion).Item("UsuarioContraseña").ToString
            'Seleccionar el empleado correspondiente en el combobox
            Dim codigoEmpleado As String = dsDatos.Tables("Administracion.Usuario").Rows(vPsicion).Item("UsuarioEmpleadoCodigo").ToString
            For i As Integer = 0 To cbxEmpleado.Items.Count - 1
                If cbxEmpleado.Items(i).ToString.StartsWith(codigoEmpleado & " - ") Then
                    cbxEmpleado.SelectedIndex = i
                    Exit For
                End If
            Next
        End If


    End Sub

    Private Sub LlenarLista()
        lvCrearUsuario.Items.Clear()
        For i As Integer = 0 To dsDatos.Tables("Administracion.Usuario").Rows.Count - 1
            lvCrearUsuario.Items.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioCodigo").ToString)
            lvCrearUsuario.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioNombre").ToString)
            lvCrearUsuario.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioContraseña").ToString)
            lvCrearUsuario.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioEstado").ToString)
            lvCrearUsuario.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioEmpleadoCodigo").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEnCbxEmpleado()
        'Llenar el combobox de empleados con formato: Código - Nombre Completo
        cbxEmpleado.Items.Clear()
        If dsDatos.Tables("Empleado").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Empleado").Rows.Count - 1
                Dim codigoEmpleado As String = dsDatos.Tables("Empleado").Rows(i).Item("EmpleadoCodigo").ToString
                Dim nombreCompleto As String = dsDatos.Tables("Empleado").Rows(i).Item("NombreCompleto").ToString
                Dim textoCombobox As String = codigoEmpleado & " - " & nombreCompleto
                cbxEmpleado.Items.Add(textoCombobox)
            Next
        End If
    End Sub




    Private Sub Controles(Codigo As Boolean, Nombre As Boolean, Empleado As Boolean,
                          Estado As Boolean, Contraseña As Boolean, Vista As Boolean)
        txtCodigo.Enabled = Codigo
        txtNombre.Enabled = Nombre
        cbxEmpleado.Enabled = Empleado
        cbxEstado.Enabled = Estado
        txtContraseña.Enabled = Contraseña
        lvCrearUsuario.Enabled = Vista
    End Sub

    Private Sub Botones(Agregar As Boolean, Actualizar As Boolean,
                        Cancelar As Boolean,
                        Eliminar As Boolean, Buscar As Boolean)
        btnAgregar.Enabled = Agregar
        btnActualizar.Enabled = Actualizar
        btnCancelar.Enabled = Cancelar
        btnEliminar.Enabled = Eliminar
        btnBuscar.Enabled = Buscar

    End Sub

    Private Sub lvCrearUsuario_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvCrearUsuario.SelectedIndexChanged
        If lvCrearUsuario.SelectedItems.Count = 0 Then
            Exit Sub
        End If
        For i As Integer = 0 To dsDatos.Tables("Administracion.Usuario").Rows.Count - 1
            If lvCrearUsuario.SelectedItems(0).Text = dsDatos.Tables("Administracion.Usuario").Rows(i).Item("UsuarioCodigo").ToString Then
                vPsicion = i
                Exit For
            End If
        Next
        MostrarRegistro()
    End Sub

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If btnAgregar.Text = "AGREGAR" Then
            btnAgregar.Text = "GUARDAR"
            Controles(True, True, True, True, True, False)
            Botones(True, False, True, False, False)
            txtCodigo.Clear() : txtNombre.Clear() : txtContraseña.Clear()
            cbxEstado.SelectedIndex = 0
            cbxEmpleado.SelectedIndex = -1


        Else 'guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            'Consistencia a los datos

            '1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            '2. Validar Nombre de Usuario (obligatorio, máximo 50 caracteres)
            If Len(Trim(txtNombre.Text)) = 0 Then
                MessageBox.Show("El nombre de usuario es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
                Exit Sub
            End If

            If Len(Trim(txtNombre.Text)) > 50 Then
                MessageBox.Show("El nombre de usuario no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
                Exit Sub
            End If

            '3. Validar Contraseña (obligatorio, máximo 50 caracteres)
            If Len(Trim(txtContraseña.Text)) = 0 Then
                MessageBox.Show("La contraseña es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtContraseña.Focus()
                Exit Sub
            End If

            If Len(Trim(txtContraseña.Text)) > 50 Then
                MessageBox.Show("La contraseña no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtContraseña.Focus()
                Exit Sub
            End If

            '4. Validar longitud mínima de contraseña (recomendado al menos 6 caracteres)
            If Len(Trim(txtContraseña.Text)) < 6 Then
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtContraseña.Focus()
                Exit Sub
            End If

            '5. Validar Estado (solo A o I)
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

            '6. Validar Empleado (obligatorio)
            If cbxEmpleado.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxEmpleado.Text) Then
                MessageBox.Show("Debe seleccionar un empleado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEmpleado.Focus()
                Exit Sub
            End If

            '7. Validar que el código del empleado tenga 7 caracteres
            Dim codigoEmpleadoValidacion As String = cbxEmpleado.Text.Split("-"c)(0).Trim()
            If Len(codigoEmpleadoValidacion) <> 7 Then
                MessageBox.Show("El código del empleado debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEmpleado.Focus()
                Exit Sub
            End If
#End Region

            'consumir el procedimiento almacenado: Administracion.spUsuarioInsertar
            '1.crear un comando: texto, conexion, tipo(StoreProcedure)
            Dim coRegistrarUsuario As New SqlCommand("Administracion.spUsuarioInsertar", cn)
            coRegistrarUsuario.CommandType = CommandType.StoredProcedure

            '2. parametros : Nombre, tipo de datos, tamaño (texto), direccion , valor(input)
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = txtNombre.Text
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioContraseña", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = EncriptarTexto(txtContraseña.Text)
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del empleado (antes del guión)
            Dim codigoEmpleado As String = cbxEmpleado.Text.Split("-"c)(0).Trim()
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioEmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoEmpleado

            '3. abrir conexion, ejecutar el comando , cerrar la conexion, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close()
            End If

            Try
                cn.Open()
                coRegistrarUsuario.ExecuteNonQuery()
                MessageBox.Show("Usuario Guardado")
            Catch ex As Exception
                MessageBox.Show("No se guardo el usuario" & vbCrLf & " verifique si hay duplicidad de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            Finally
                cn.Close()
            End Try

            CrearDataSet()
            LlenarLista()

            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Usuario").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else 'no existen registros
                Botones(True, False, False, True, False)
            End If

        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If btnActualizar.Text = "ACTUALIZAR" Then
            btnActualizar.Text = "GUARDAR"
            Controles(False, True, True, False, True, False)
            Botones(False, True, True, False, False)

        Else 'guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            'Consistencia a los datos

            '2. Validar Nombre de Usuario (obligatorio, máximo 50 caracteres)
            If Len(Trim(txtNombre.Text)) = 0 Then
                MessageBox.Show("El nombre de usuario es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
                Exit Sub
            End If

            If Len(Trim(txtNombre.Text)) > 50 Then
                MessageBox.Show("El nombre de usuario no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
                Exit Sub
            End If

            '3. Validar Contraseña (obligatorio, máximo 50 caracteres)
            If Len(Trim(txtContraseña.Text)) = 0 Then
                MessageBox.Show("La contraseña es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtContraseña.Focus()
                Exit Sub
            End If

            If Len(Trim(txtContraseña.Text)) > 50 Then
                MessageBox.Show("La contraseña no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtContraseña.Focus()
                Exit Sub
            End If

            '4. Validar longitud mínima de contraseña (recomendado al menos 6 caracteres)
            If Len(Trim(txtContraseña.Text)) < 6 Then
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtContraseña.Focus()
                Exit Sub
            End If

            '5. Validar Estado (solo A o I)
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

            '6. Validar Empleado (obligatorio)
            If cbxEmpleado.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxEmpleado.Text) Then
                MessageBox.Show("Debe seleccionar un empleado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEmpleado.Focus()
                Exit Sub
            End If

            '7. Validar que el código del empleado tenga 7 caracteres
            Dim codigoEmpleadoValidacion As String = cbxEmpleado.Text.Split("-"c)(0).Trim()
            If Len(codigoEmpleadoValidacion) <> 7 Then
                MessageBox.Show("El código del empleado debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxEmpleado.Focus()
                Exit Sub
            End If
#End Region

            'consumir el procedimiento almacenado: Administracion.spUsuarioInsertar
            '1.crear un comando: texto, conexion, tipo(StoreProcedure)
            Dim coRegistrarUsuario As New SqlCommand("Administracion.spUsuarioActualizar", cn)
            coRegistrarUsuario.CommandType = CommandType.StoredProcedure

            '2. parametros : Nombre, tipo de datos, tamaño (texto), direccion , valor(input)
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioNombre", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = txtNombre.Text
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioContraseña", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = EncriptarTexto(txtContraseña.Text)
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del empleado (antes del guión)
            Dim codigoEmpleado As String = cbxEmpleado.Text.Split("-"c)(0).Trim()
            coRegistrarUsuario.Parameters.Add(New SqlParameter("@UsuarioEmpleadoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoEmpleado

            '3. abrir conexion, ejecutar el comando , cerrar la conexion, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close()
            End If

            Try
                cn.Open()
                coRegistrarUsuario.ExecuteNonQuery()
                MessageBox.Show("Usuario Guardado")
            Catch ex As Exception
                MessageBox.Show("No se guardo el usuario" & vbCrLf & " verifique si hay duplicidad de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            Finally
                cn.Close()
            End Try

            CrearDataSet()
            LlenarLista()

            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Usuario").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else 'no existen registros
                Botones(True, False, False, False, False)
            End If

        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        btnAgregar.Text = "AGREGAR"
        btnActualizar.Text = "ACTUALIZAR"
        Controles(False, False, False, False, False, True)
        If dsDatos.Tables("Administracion.Usuario").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else 'no existen registros
            Botones(True, False, False, False, False)
        End If
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If MessageBox.Show("¿Desea eliminar el Usuario: " & vbCrLf & Trim(txtNombre.Text) & "?",
                           "Eliminacion de registros", MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            'comando
            Dim coUsuarioEliminar As New SqlCommand("Administracion.spUsuarioEliminar", cn)
            coUsuarioEliminar.CommandType = CommandType.StoredProcedure
            'parametro
            coUsuarioEliminar.Parameters.Add(New SqlParameter("@UsuarioCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            'ejecutar
            cn.Open()
            coUsuarioEliminar.ExecuteNonQuery()
            MessageBox.Show("Registro eliminado")
            vPsicion = 0
            CrearDataSet()
            MostrarRegistro()
            LlenarLista()
        End If
    End Sub

    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        vUsuarioRecuperado = 0
        Dim fUsuarioEliminado As New frmVerUsuarioEliminados
        fUsuarioEliminado.ShowDialog()
        If vUsuarioRecuperado = 1 Then
            CrearDataSet()
            LlenarLista()
        End If
    End Sub
End Class