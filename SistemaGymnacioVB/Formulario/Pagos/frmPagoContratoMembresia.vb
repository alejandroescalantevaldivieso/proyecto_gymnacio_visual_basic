Imports System.Data
Imports System.Data.SqlClient

Public Class frmPagoContratoMembresia

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daPagoContratoMembresia As SqlDataAdapter
    Dim daContratoMembresia As SqlDataAdapter
    Dim daMetodoPago As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmPagoContratoMembresia_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistrosEnCbxContratoMembresia() ' Llenar combobox de contratos de membresía
        MostrarRegistrosEnCbxMetodoPago()        ' Llenar combobox de métodos de pago
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar los pagos de contratos de membresía activos
        daPagoContratoMembresia = New SqlDataAdapter("Finanza.spPagoContratoMembresiaListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Finanza.PagoContratoMembresia"
        daPagoContratoMembresia.Fill(dsDatos, "Finanza.PagoContratoMembresia")

        ' Llena datos de contratos de membresía para el combobox
        daContratoMembresia = New SqlDataAdapter("Operacion.spContratoMembresiaListarActivos", cn)
        daContratoMembresia.Fill(dsDatos, "ContratoMembresia")

        ' Llena datos de métodos de pago para el combobox
        daMetodoPago = New SqlDataAdapter("Finanza.spMetodoPagoListarActivos", cn)
        daMetodoPago.Fill(dsDatos, "MetodoPago")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(vPosicion).Item("PagoContratoMembresiaCodigo").ToString
            dtpFecha.Value = CType(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(vPosicion).Item("PagoContratoMembresiaFecha"), Date)
            txtMonto.Text = dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(vPosicion).Item("PagoContratoMembresiaMonto").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(vPosicion).Item("PagoContratoMembresiaEstado").ToString

            ' Seleccionar el contrato de membresía correspondiente en el combobox
            Dim codigoContratoMembresia As String = dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(vPosicion).Item("PagoContratoMembresiaContratoMembresiaCodigo").ToString
            For i As Integer = 0 To cbxContratoMembresia.Items.Count - 1
                If cbxContratoMembresia.Items(i).ToString.StartsWith(codigoContratoMembresia & " - ") Then
                    cbxContratoMembresia.SelectedIndex = i
                    Exit For
                End If
            Next

            ' Seleccionar el método de pago correspondiente en el combobox
            Dim codigoMetodoPago As String = dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(vPosicion).Item("PagoContratoMembresiaMetodoPagoCodigo").ToString
            For i As Integer = 0 To cbxMetodoPago.Items.Count - 1
                If cbxMetodoPago.Items(i).ToString.StartsWith(codigoMetodoPago & " - ") Then
                    cbxMetodoPago.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
            dtpFecha.Value = DateTime.Now
            txtMonto.Clear()
            cbxEstado.SelectedIndex = -1
            cbxContratoMembresia.SelectedIndex = -1
            cbxMetodoPago.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvPagoContratoMembresia.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Finanza.PagoContratoMembresia" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count - 1
            ' Agrega el código del pago de contrato de membresía como el primer elemento (texto principal) del ListViewItem
            lvPagoContratoMembresia.Items.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvPagoContratoMembresia.Items(i).SubItems.Add(CType(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaFecha"), Date).ToShortDateString())
            lvPagoContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaMonto").ToString)
            lvPagoContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaEstado").ToString)
            lvPagoContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaContratoMembresiaCodigo").ToString)
            lvPagoContratoMembresia.Items(i).SubItems.Add(dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaMetodoPagoCodigo").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEnCbxContratoMembresia()
        ' Llenar el combobox de contratos de membresía con formato: Código - Estado (o descripción si la tuviera)
        cbxContratoMembresia.Items.Clear()
        If dsDatos.Tables("ContratoMembresia").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("ContratoMembresia").Rows.Count - 1
                Dim codigoContratoMembresia As String = dsDatos.Tables("ContratoMembresia").Rows(i).Item("ContratoMembresiaCodigo").ToString
                Dim estadoContratoMembresia As String = dsDatos.Tables("ContratoMembresia").Rows(i).Item("ContratoMembresiaEstado").ToString
                Dim textoCombobox As String = codigoContratoMembresia & " - " & estadoContratoMembresia
                cbxContratoMembresia.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub MostrarRegistrosEnCbxMetodoPago()
        ' Llenar el combobox de métodos de pago con formato: Código - Nombre
        cbxMetodoPago.Items.Clear()
        If dsDatos.Tables("MetodoPago").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("MetodoPago").Rows.Count - 1
                Dim codigoMetodoPago As String = dsDatos.Tables("MetodoPago").Rows(i).Item("MetodoPagoCodigo").ToString
                Dim nombreMetodoPago As String = dsDatos.Tables("MetodoPago").Rows(i).Item("MetodoPagoNombre").ToString
                Dim textoCombobox As String = codigoMetodoPago & " - " & nombreMetodoPago
                cbxMetodoPago.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub Controles(Codigo As Boolean, Fecha As Boolean, Monto As Boolean, Estado As Boolean,
                          ContratoMembresia As Boolean, MetodoPago As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        dtpFecha.Enabled = Fecha
        txtMonto.Enabled = Monto
        cbxEstado.Enabled = Estado
        cbxContratoMembresia.Enabled = ContratoMembresia
        cbxMetodoPago.Enabled = MetodoPago
        lvPagoContratoMembresia.Enabled = Vista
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

    Private Sub lvPagoContratoMembresia_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvPagoContratoMembresia.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvPagoContratoMembresia.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de pago de contrato de membresía) con el código en el DataSet
            If lvPagoContratoMembresia.SelectedItems(0).Text = dsDatos.Tables("Finanza.PagoContratoMembresia").Rows(i).Item("PagoContratoMembresiaCodigo").ToString Then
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
            Controles(True, True, True, True, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(True, False, True, False, False)
            ' Limpia todas las cajas de texto y establece valores predeterminados para ComboBoxes y DatePickers
            txtCodigo.Clear()
            dtpFecha.Value = DateTime.Now ' Fecha actual
            txtMonto.Text = "0.00" ' Valor predeterminado
            cbxEstado.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'A' (Activo)
            cbxContratoMembresia.SelectedIndex = -1 ' Sin selección inicial
            cbxMetodoPago.SelectedIndex = -1 ' Sin selección inicial

        Else ' Guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            ' 1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            ' 2. Validar Fecha (no futura)
            If dtpFecha.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha del pago no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFecha.Focus()
                Exit Sub
            End If

            ' 3. Validar Monto (obligatorio, numérico, >= 0)
            If Len(Trim(txtMonto.Text)) = 0 Then
                MessageBox.Show("El monto es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtMonto.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtMonto.Text) Then
                MessageBox.Show("El monto debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtMonto.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtMonto.Text) < 0 Then
                MessageBox.Show("El monto debe ser mayor o igual a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtMonto.Focus()
                Exit Sub
            End If

            ' 4. Validar Estado (solo A o I)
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

            ' 5. Validar Contrato de Membresía (obligatorio)
            If cbxContratoMembresia.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxContratoMembresia.Text) Then
                MessageBox.Show("Debe seleccionar un contrato de membresía", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContratoMembresia.Focus()
                Exit Sub
            End If
            ' Validar que el código del contrato de membresía tenga 7 caracteres
            Dim codigoContratoMembresiaValidacion As String = cbxContratoMembresia.Text.Split("-"c)(0).Trim()
            If Len(codigoContratoMembresiaValidacion) <> 7 Then
                MessageBox.Show("El código del contrato de membresía debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContratoMembresia.Focus()
                Exit Sub
            End If

            ' 6. Validar Método de Pago (obligatorio)
            If cbxMetodoPago.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxMetodoPago.Text) Then
                MessageBox.Show("Debe seleccionar un método de pago", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMetodoPago.Focus()
                Exit Sub
            End If
            ' Validar que el código del método de pago tenga 7 caracteres
            Dim codigoMetodoPagoValidacion As String = cbxMetodoPago.Text.Split("-"c)(0).Trim()
            If Len(codigoMetodoPagoValidacion) <> 7 Then
                MessageBox.Show("El código del método de pago debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMetodoPago.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Finanza.spPagoContratoMembresiaInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarPagoContratoMembresia As New SqlCommand("Finanza.spPagoContratoMembresiaInsertar", cn)
            coRegistrarPagoContratoMembresia.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFecha.Value.Date
            coRegistrarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaMonto", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtMonto.Text)
            coRegistrarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del contrato de membresía (antes del guión)
            Dim codigoContratoMembresia As String = cbxContratoMembresia.Text.Split("-"c)(0).Trim()
            coRegistrarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoContratoMembresia
            ' Extraer solo el código del método de pago (antes del guión)
            Dim codigoMetodoPago As String = cbxMetodoPago.Text.Split("-"c)(0).Trim()
            coRegistrarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaMetodoPagoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoMetodoPago

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarPagoContratoMembresia.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Pago de Contrato de Membresía Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar el pago de contrato de membresía." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, False, True)
            If dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count > 0 Then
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
            Controles(False, True, True, False, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Fecha (no futura)
            If dtpFecha.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha del pago no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFecha.Focus()
                Exit Sub
            End If

            ' 3. Validar Monto (obligatorio, numérico, >= 0)
            If Len(Trim(txtMonto.Text)) = 0 Then
                MessageBox.Show("El monto es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtMonto.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtMonto.Text) Then
                MessageBox.Show("El monto debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtMonto.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtMonto.Text) < 0 Then
                MessageBox.Show("El monto debe ser mayor o igual a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtMonto.Focus()
                Exit Sub
            End If

            ' 4. Validar Estado (solo A o I)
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

            ' 5. Validar Contrato de Membresía (obligatorio)
            If cbxContratoMembresia.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxContratoMembresia.Text) Then
                MessageBox.Show("Debe seleccionar un contrato de membresía", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContratoMembresia.Focus()
                Exit Sub
            End If
            ' Validar que el código del contrato de membresía tenga 7 caracteres
            Dim codigoContratoMembresiaValidacion As String = cbxContratoMembresia.Text.Split("-"c)(0).Trim()
            If Len(codigoContratoMembresiaValidacion) <> 7 Then
                MessageBox.Show("El código del contrato de membresía debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxContratoMembresia.Focus()
                Exit Sub
            End If

            ' 6. Validar Método de Pago (obligatorio)
            If cbxMetodoPago.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxMetodoPago.Text) Then
                MessageBox.Show("Debe seleccionar un método de pago", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMetodoPago.Focus()
                Exit Sub
            End If
            ' Validar que el código del método de pago tenga 7 caracteres
            Dim codigoMetodoPagoValidacion As String = cbxMetodoPago.Text.Split("-"c)(0).Trim()
            If Len(codigoMetodoPagoValidacion) <> 7 Then
                MessageBox.Show("El código del método de pago debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxMetodoPago.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Finanza.spPagoContratoMembresiaActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarPagoContratoMembresia As New SqlCommand("Finanza.spPagoContratoMembresiaActualizar", cn)
            coActualizarPagoContratoMembresia.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFecha.Value.Date
            coActualizarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaMonto", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtMonto.Text)
            coActualizarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del contrato de membresía (antes del guión)
            Dim codigoContratoMembresia As String = cbxContratoMembresia.Text.Split("-"c)(0).Trim()
            coActualizarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoContratoMembresia
            ' Extraer solo el código del método de pago (antes del guión)
            Dim codigoMetodoPago As String = cbxMetodoPago.Text.Split("-"c)(0).Trim()
            coActualizarPagoContratoMembresia.Parameters.Add(New SqlParameter("@PagoContratoMembresiaMetodoPagoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoMetodoPago

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarPagoContratoMembresia.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Pago de Contrato de Membresía Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el pago de contrato de membresía." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, False, True)
            If dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count > 0 Then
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
        Controles(False, False, False, False, False, False, True)
        ' Configura los botones a su estado inicial (según si hay registros)
        If dsDatos.Tables("Finanza.PagoContratoMembresia").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Pago de Contrato de Membresía con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coPagoContratoMembresiaEliminar As New SqlCommand("Finanza.spPagoContratoMembresiaEliminar", cn)
                coPagoContratoMembresiaEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del pago de contrato de membresía a eliminar
                coPagoContratoMembresiaEliminar.Parameters.Add(New SqlParameter("@PagoContratoMembresiaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coPagoContratoMembresiaEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Pago de Contrato de Membresía eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de pago de contrato de membresía: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub



    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de pago de contrato de membresía
        vPagoContratoMembresiaRecuperado = 0
        ' Crea una nueva instancia del formulario para ver pagos de contratos de membresía eliminados
        Dim fPagoContratoMembresiaEliminada As New frmVerPagoContratoMembresiaEliminado ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fPagoContratoMembresiaEliminada.ShowDialog()
        ' Si un pago de contrato de membresía fue recuperado en el formulario de eliminados
        If vPagoContratoMembresiaRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el pago de contrato de membresía recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class