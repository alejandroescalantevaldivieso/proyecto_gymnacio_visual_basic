Imports System.Data
Imports System.Data.SqlClient

Public Class frmContratoMembresia

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daContratoMembresia As SqlDataAdapter
    Dim daContrato As SqlDataAdapter
    Dim daMembresia As SqlDataAdapter
    Dim daCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmContratoMembresia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistrosEnCbxContrato()  ' Llenar combobox de contratos
        MostrarRegistrosEnCbxMembresia() ' Llenar combobox de membresías
        MostrarRegistrosEnCbxCliente()   ' Llenar combobox de clientes
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar los contratos de membresía activos
        daContratoMembresia = New SqlDataAdapter("Operacion.spContratoMembresiaListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.ContratoMembresia"
        daContratoMembresia.Fill(dsDatos, "Operacion.ContratoMembresia")

        ' Llena datos de contratos para el combobox
        daContrato = New SqlDataAdapter("Operacion.spContratoListarActivos", cn)
        daContrato.Fill(dsDatos, "Contrato")

        ' Llena datos de membresías para el combobox
        daMembresia = New SqlDataAdapter("Operacion.spMembresiaListarActivas", cn)
        daMembresia.Fill(dsDatos, "Membresia")

        ' Llena datos de clientes para el combobox
        daCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daCliente.Fill(dsDatos, "Cliente")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Operacion.ContratoMembresia").Rows(vPosicion).Item("ContratoMembresiaCodigo").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Operacion.ContratoMembresia").Rows(vPosicion).Item("ContratoMembresiaEstado").ToString

            ' Seleccionar el contrato correspondiente en el combobox
            Dim codigoContrato As String = dsDatos.Tables("Operacion.ContratoMembresia").Rows(vPosicion).Item("ContratoMembresiaContratoCodigo").ToString
            For i As Integer = 0 To cbxContrato.Items.Count - 1
                If cbxContrato.Items(i).ToString.StartsWith(codigoContrato & " - ") Then
                    cbxContrato.SelectedIndex = i
                    Exit For
                End If
            Next

            ' Seleccionar la membresía correspondiente en el combobox
            Dim codigoMembresia As String = dsDatos.Tables("Operacion.ContratoMembresia").Rows(vPosicion).Item("ContratoMembresiaMembresiaCodigo").ToString
            For i As Integer = 0 To cbxMembresia.Items.Count - 1
                If cbxMembresia.Items(i).ToString.StartsWith(codigoMembresia & " - ") Then
                    cbxMembresia.SelectedIndex = i
                    Exit For
                End If
            Next

            ' Seleccionar el cliente correspondiente en el combobox
            Dim codigoCliente As String = dsDatos.Tables("Operacion.ContratoMembresia").Rows(vPosicion).Item("ContratoMembresiaClienteCodigo").ToString
            For i As Integer = 0 To cbxCliente.Items.Count - 1
                If cbxCliente.Items(i).ToString.StartsWith(codigoCliente & " - ") Then
                    cbxCliente.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
            cbxEstado.SelectedIndex = -1
            cbxContrato.SelectedIndex = -1
            cbxMembresia.SelectedIndex = -1
            cbxCliente.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvContratoMembresia.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Operacion.ContratoMembresia" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count - 1
            ' Agrega el código del contrato de membresía como el primer elemento (texto principal) del ListViewItem
            lvContratoMembresia.Items.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaEstado").ToString)
            lvContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaContratoCodigo").ToString)
            lvContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaMembresiaCodigo").ToString)
            lvContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaClienteCodigo").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEnCbxContrato()
        ' Llenar el combobox de contratos con formato: Código - Descripción
        cbxContrato.Items.Clear()
        If dsDatos.Tables("Contrato").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Contrato").Rows.Count - 1
                Dim codigoContrato As String = dsDatos.Tables("Contrato").Rows(i).Item("ContratoCodigo").ToString
                Dim descripcionContrato As String = dsDatos.Tables("Contrato").Rows(i).Item("ContratoDescripcion").ToString
                Dim textoCombobox As String = codigoContrato & " - " & descripcionContrato
                cbxContrato.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub MostrarRegistrosEnCbxMembresia()
        ' Llenar el combobox de membresías con formato: Código - PrecioFinal
        cbxMembresia.Items.Clear()
        If dsDatos.Tables("Membresia").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Membresia").Rows.Count - 1
                Dim codigoMembresia As String = dsDatos.Tables("Membresia").Rows(i).Item("MembresiaCodigo").ToString
                Dim precioFinalMembresia As String = dsDatos.Tables("Membresia").Rows(i).Item("MembresiaPrecioFinal").ToString
                Dim textoCombobox As String = codigoMembresia & " - " & precioFinalMembresia
                cbxMembresia.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub MostrarRegistrosEnCbxCliente()
        ' Llenar el combobox de clientes con formato: Código - Nombre Completo
        cbxCliente.Items.Clear()
        If dsDatos.Tables("Cliente").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Cliente").Rows.Count - 1
                Dim codigoCliente As String = dsDatos.Tables("Cliente").Rows(i).Item("ClienteCodigo").ToString
                Dim nombreCompleto As String = dsDatos.Tables("Cliente").Rows(i).Item("ClienteNombres").ToString & " " &
                                               dsDatos.Tables("Cliente").Rows(i).Item("ClienteApellidoPaterno").ToString & " " &
                                               dsDatos.Tables("Cliente").Rows(i).Item("ClienteApellidoMaterno").ToString
                Dim textoCombobox As String = codigoCliente & " - " & nombreCompleto
                cbxCliente.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub Controles(Codigo As Boolean, Estado As Boolean, Contrato As Boolean, Membresia As Boolean,
                          Cliente As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        cbxEstado.Enabled = Estado
        cbxContrato.Enabled = Contrato
        cbxMembresia.Enabled = Membresia
        cbxCliente.Enabled = Cliente
        lvContratoMembresia.Enabled = Vista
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

    Private Sub lvContratoMembresia_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvContratoMembresia.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvContratoMembresia.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de contrato de membresía) con el código en el DataSet
            If lvContratoMembresia.SelectedItems(0).Text = dsDatos.Tables("Operacion.ContratoMembresia").Rows(i).Item("ContratoMembresiaCodigo").ToString Then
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
            cbxEstado.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'A' (Activo)
            cbxContrato.SelectedIndex = -1 ' Sin selección inicial
            cbxMembresia.SelectedIndex = -1 ' Sin selección inicial
            cbxCliente.SelectedIndex = -1 ' Sin selección inicial

        Else ' Guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            ' 1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            ' 2. Validar Estado (solo A o I)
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

            ' 3. Validar Contrato (obligatorio)
            If cbxContrato.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxContrato.Text) Then
                MessageBox.Show("Debe seleccionar un contrato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContrato.Focus()
                Exit Sub
            End If
            ' Validar que el código del contrato tenga 7 caracteres
            Dim codigoContratoValidacion As String = cbxContrato.Text.Split("-"c)(0).Trim()
            If Len(codigoContratoValidacion) <> 7 Then
                MessageBox.Show("El código del contrato debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContrato.Focus()
                Exit Sub
            End If

            ' 4. Validar Membresía (obligatoria)
            If cbxMembresia.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxMembresia.Text) Then
                MessageBox.Show("Debe seleccionar una membresía", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMembresia.Focus()
                Exit Sub
            End If
            ' Validar que el código de la membresía tenga 7 caracteres
            Dim codigoMembresiaValidacion As String = cbxMembresia.Text.Split("-"c)(0).Trim()
            If Len(codigoMembresiaValidacion) <> 7 Then
                MessageBox.Show("El código de la membresía debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMembresia.Focus()
                Exit Sub
            End If

            ' 5. Validar Cliente (obligatorio)
            If cbxCliente.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxCliente.Text) Then
                MessageBox.Show("Debe seleccionar un cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If
            ' Validar que el código del cliente tenga 8 caracteres
            Dim codigoClienteValidacion As String = cbxCliente.Text.Split("-"c)(0).Trim()
            If Len(codigoClienteValidacion) <> 8 Then
                MessageBox.Show("El código del cliente debe tener exactamente 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Operacion.spContratoMembresiaInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarContratoMembresia As New SqlCommand("Operacion.spContratoMembresiaInsertar", cn)
            coRegistrarContratoMembresia.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del contrato (antes del guión)
            Dim codigoContrato As String = cbxContrato.Text.Split("-"c)(0).Trim()
            coRegistrarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaContratoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoContrato
            ' Extraer solo el código de la membresía (antes del guión)
            Dim codigoMembresia As String = cbxMembresia.Text.Split("-"c)(0).Trim()
            coRegistrarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoMembresia
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coRegistrarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarContratoMembresia.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Contrato de Membresía Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar el contrato de membresía." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count > 0 Then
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
            Controles(False, False, True, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Estado (solo A o I)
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

            ' 3. Validar Contrato (obligatorio)
            If cbxContrato.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxContrato.Text) Then
                MessageBox.Show("Debe seleccionar un contrato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContrato.Focus()
                Exit Sub
            End If
            ' Validar que el código del contrato tenga 7 caracteres
            Dim codigoContratoValidacion As String = cbxContrato.Text.Split("-"c)(0).Trim()
            If Len(codigoContratoValidacion) <> 7 Then
                MessageBox.Show("El código del contrato debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContrato.Focus()
                Exit Sub
            End If

            ' 4. Validar Membresía (obligatoria)
            If cbxMembresia.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxMembresia.Text) Then
                MessageBox.Show("Debe seleccionar una membresía", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMembresia.Focus()
                Exit Sub
            End If
            ' Validar que el código de la membresía tenga 7 caracteres
            Dim codigoMembresiaValidacion As String = cbxMembresia.Text.Split("-"c)(0).Trim()
            If Len(codigoMembresiaValidacion) <> 7 Then
                MessageBox.Show("El código de la membresía debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMembresia.Focus()
                Exit Sub
            End If

            ' 5. Validar Cliente (obligatorio)
            If cbxCliente.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxCliente.Text) Then
                MessageBox.Show("Debe seleccionar un cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If
            ' Validar que el código del cliente tenga 8 caracteres
            Dim codigoClienteValidacion As String = cbxCliente.Text.Split("-"c)(0).Trim()
            If Len(codigoClienteValidacion) <> 8 Then
                MessageBox.Show("El código del cliente debe tener exactamente 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Operacion.spContratoMembresiaActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarContratoMembresia As New SqlCommand("Operacion.spContratoMembresiaActualizar", cn)
            coActualizarContratoMembresia.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del contrato (antes del guión)
            Dim codigoContrato As String = cbxContrato.Text.Split("-"c)(0).Trim()
            coActualizarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaContratoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoContrato
            ' Extraer solo el código de la membresía (antes del guión)
            Dim codigoMembresia As String = cbxMembresia.Text.Split("-"c)(0).Trim()
            coActualizarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoMembresia
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coActualizarContratoMembresia.Parameters.Add(New SqlParameter("@ContratoMembresiaClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarContratoMembresia.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Contrato de Membresía Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el contrato de membresía." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count > 0 Then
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
        If dsDatos.Tables("Operacion.ContratoMembresia").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Contrato de Membresía con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coContratoMembresiaEliminar As New SqlCommand("Operacion.spContratoMembresiaEliminar", cn)
                coContratoMembresiaEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del contrato de membresía a eliminar
                coContratoMembresiaEliminar.Parameters.Add(New SqlParameter("@ContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coContratoMembresiaEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Contrato de Membresía eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de contrato de membresía: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub


    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de contrato de membresía
        vContratoMembresiaRecuperado = 0
        ' Crea una nueva instancia del formulario para ver contratos de membresía eliminados
        Dim fContratoMembresiaEliminada As New frmVerContratoMembresiaEliminada ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fContratoMembresiaEliminada.ShowDialog()
        ' Si un contrato de membresía fue recuperado en el formulario de eliminados
        If vContratoMembresiaRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el contrato de membresía recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class