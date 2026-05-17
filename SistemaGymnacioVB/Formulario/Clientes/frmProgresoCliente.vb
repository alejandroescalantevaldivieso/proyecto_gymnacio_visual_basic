Imports System.Data
Imports System.Data.SqlClient

Public Class frmProgresoCliente

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daProgreso As SqlDataAdapter
    Dim daCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmProgresoCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistrosEnCbxCliente()  ' Llenar combobox de clientes
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar los progresos activos
        daProgreso = New SqlDataAdapter("Administracion.spProgresoListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Progreso"
        daProgreso.Fill(dsDatos, "Administracion.Progreso")

        ' Llena datos de clientes para el combobox
        daCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daCliente.Fill(dsDatos, "Cliente")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Administracion.Progreso").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Administracion.Progreso").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoCodigo").ToString
            dtpFecha.Value = CType(dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoFecha"), Date)
            txaDescripcion.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoDescripcion").ToString
            txtPeso.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoPeso").ToString
            txtAltura.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoAltura").ToString
            txtImc.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoImc").ToString
            txtCintura.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoCintura").ToString
            txtCadera.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoCadera").ToString
            txtPecho.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoPecho").ToString
            txtBicep.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoBicep").ToString
            txtTricep.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoTricep").ToString
            txtMuslo.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoMuslo").ToString
            txtPantorrilla.Text = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoPantorrilla").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoEstado").ToString

            ' Seleccionar el cliente correspondiente en el combobox
            Dim codigoCliente As String = dsDatos.Tables("Administracion.Progreso").Rows(vPosicion).Item("ProgresoClienteCodigo").ToString
            For i As Integer = 0 To cbxCliente.Items.Count - 1
                If cbxCliente.Items(i).ToString.StartsWith(codigoCliente & " - ") Then
                    cbxCliente.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
            dtpFecha.Value = DateTime.Now
            txaDescripcion.Clear()
            txtPeso.Clear()
            txtAltura.Clear()
            txtImc.Clear()
            txtCintura.Clear()
            txtCadera.Clear()
            txtPecho.Clear()
            txtBicep.Clear()
            txtTricep.Clear()
            txtMuslo.Clear()
            txtPantorrilla.Clear()
            cbxEstado.SelectedIndex = -1
            cbxCliente.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvProgresoCliente.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Administracion.Progreso" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Progreso").Rows.Count - 1
            ' Agrega los campos solicitados al ListViewItem
            lvProgresoCliente.Items.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoCodigo").ToString)
            lvProgresoCliente.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoFecha"), Date).ToShortDateString())
            lvProgresoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoDescripcion").ToString)
            lvProgresoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoPeso").ToString)
            lvProgresoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoAltura").ToString)
            lvProgresoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoImc").ToString)
            lvProgresoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoEstado").ToString)
            lvProgresoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoClienteCodigo").ToString)
        Next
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

    Private Sub CalcularIMC()
        ' Calcular IMC automáticamente cuando se ingresen peso y altura
        If IsNumeric(txtPeso.Text) AndAlso IsNumeric(txtAltura.Text) Then
            Dim peso As Decimal = Convert.ToDecimal(txtPeso.Text)
            Dim altura As Decimal = Convert.ToDecimal(txtAltura.Text)
            If altura > 0 Then
                Dim imc As Decimal = peso / (altura * altura)
                txtImc.Text = Math.Round(imc, 2).ToString()
            End If
        End If
    End Sub

    Private Sub txtPeso_TextChanged(sender As Object, e As EventArgs) Handles txtPeso.TextChanged
        CalcularIMC()
    End Sub

    Private Sub txtAltura_TextChanged(sender As Object, e As EventArgs) Handles txtAltura.TextChanged
        CalcularIMC()
    End Sub

    Private Sub Controles(Codigo As Boolean, Fecha As Boolean, Descripcion As Boolean, Peso As Boolean, Altura As Boolean, IMC As Boolean,
                          Cintura As Boolean, Cadera As Boolean, Pecho As Boolean, Bicep As Boolean, Tricep As Boolean, Muslo As Boolean,
                          Pantorilla As Boolean, Estado As Boolean, Cliente As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        dtpFecha.Enabled = Fecha
        txaDescripcion.Enabled = Descripcion
        txtPeso.Enabled = Peso
        txtAltura.Enabled = Altura
        txtImc.Enabled = IMC
        txtCintura.Enabled = Cintura
        txtCadera.Enabled = Cadera
        txtPecho.Enabled = Pecho
        txtBicep.Enabled = Bicep
        txtTricep.Enabled = Tricep
        txtMuslo.Enabled = Muslo
        txtPantorrilla.Enabled = Pantorilla
        cbxEstado.Enabled = Estado
        cbxCliente.Enabled = Cliente
        lvProgresoCliente.Enabled = Vista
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

    Private Sub lvProgresoCliente_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvProgresoCliente.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvProgresoCliente.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Administracion.Progreso").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de progreso) con el código en el DataSet
            If lvProgresoCliente.SelectedItems(0).Text = dsDatos.Tables("Administracion.Progreso").Rows(i).Item("ProgresoCodigo").ToString Then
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
            Controles(True, True, True, True, True, False, True, True, True, True, True, True, True, True, True, False) ' IMC es False porque se calcula
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(True, False, True, False, False)
            ' Limpia todas las cajas de texto y establece valores predeterminados para ComboBoxes y DatePickers
            txtCodigo.Clear()
            dtpFecha.Value = DateTime.Now ' Fecha actual
            txaDescripcion.Clear()
            txtPeso.Clear()
            txtAltura.Clear()
            txtImc.Clear() ' Limpiar IMC
            txtCintura.Clear()
            txtCadera.Clear()
            txtPecho.Clear()
            txtBicep.Clear()
            txtTricep.Clear()
            txtMuslo.Clear()
            txtPantorrilla.Clear()
            cbxEstado.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'A' (Activo)
            cbxCliente.SelectedIndex = -1 ' Sin selección inicial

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
                MessageBox.Show("La fecha de progreso no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFecha.Focus()
                Exit Sub
            End If

            ' 3. Validar Descripción (obligatorio, máximo 100 caracteres)
            If Len(Trim(txaDescripcion.Text)) = 0 Then
                MessageBox.Show("La descripción es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txaDescripcion.Focus()
                Exit Sub
            End If
            If Len(Trim(txaDescripcion.Text)) > 100 Then
                MessageBox.Show("La descripción no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txaDescripcion.Focus()
                Exit Sub
            End If

            ' 4. Validar Peso (obligatorio, numérico, mayor a 0)
            If Len(Trim(txtPeso.Text)) = 0 Then
                MessageBox.Show("El peso es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPeso.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtPeso.Text) Then
                MessageBox.Show("El peso debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPeso.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtPeso.Text) <= 0 Then
                MessageBox.Show("El peso debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPeso.Focus()
                Exit Sub
            End If

            ' 5. Validar Altura (obligatoria, numérico, mayor a 0)
            If Len(Trim(txtAltura.Text)) = 0 Then
                MessageBox.Show("La altura es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtAltura.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtAltura.Text) Then
                MessageBox.Show("La altura debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtAltura.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtAltura.Text) <= 0 Then
                MessageBox.Show("La altura debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtAltura.Focus()
                Exit Sub
            End If

            ' 6. Validar medidas corporales (numéricas y >= 0)
            Dim medidas() As TextBox = {txtCintura, txtCadera, txtPecho, txtBicep, txtTricep, txtMuslo, txtPantorrilla}
            Dim nombresMedidas() As String = {"Cintura", "Cadera", "Pecho", "Bícep", "Trícep", "Muslo", "Pantorrilla"}

            For i As Integer = 0 To medidas.Length - 1
                If Len(Trim(medidas(i).Text)) = 0 Then
                    MessageBox.Show($"La medida de {nombresMedidas(i)} es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    medidas(i).Focus()
                    Exit Sub
                End If

                If Not IsNumeric(medidas(i).Text) Then
                    MessageBox.Show($"La medida de {nombresMedidas(i)} debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    medidas(i).Focus()
                    Exit Sub
                End If

                If Convert.ToDecimal(medidas(i).Text) < 0 Then
                    MessageBox.Show($"La medida de {nombresMedidas(i)} debe ser mayor o igual a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    medidas(i).Focus()
                    Exit Sub
                End If
            Next

            ' 7. Validar Estado (solo A o I)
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

            ' 8. Validar Cliente (obligatorio)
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

            ' Consumir el procedimiento almacenado: Administracion.spProgresoInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarProgreso As New SqlCommand("Administracion.spProgresoInsertar", cn)
            coRegistrarProgreso.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFecha.Value.Date
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoPeso", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPeso.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoAltura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtAltura.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoImc", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtImc.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoCintura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCintura.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoCadera", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCadera.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoPecho", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPecho.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoBicep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtBicep.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoTricep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtTricep.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoMuslo", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtMuslo.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoPantorrilla", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPantorrilla.Text)
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coRegistrarProgreso.Parameters.Add(New SqlParameter("@ProgresoClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarProgreso.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Progreso Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar el progreso." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Progreso").Rows.Count > 0 Then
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
            Controles(False, True, True, True, True, False, True, True, True, True, True, True, True, False, True, False) ' IMC es False porque se calcula
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Fecha (no futura)
            If dtpFecha.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de progreso no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFecha.Focus()
                Exit Sub
            End If

            ' 3. Validar Descripción (obligatorio, máximo 100 caracteres)
            If Len(Trim(txaDescripcion.Text)) = 0 Then
                MessageBox.Show("La descripción es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txaDescripcion.Focus()
                Exit Sub
            End If
            If Len(Trim(txaDescripcion.Text)) > 100 Then
                MessageBox.Show("La descripción no puede exceder 100 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txaDescripcion.Focus()
                Exit Sub
            End If

            ' 4. Validar Peso (obligatorio, numérico, mayor a 0)
            If Len(Trim(txtPeso.Text)) = 0 Then
                MessageBox.Show("El peso es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPeso.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtPeso.Text) Then
                MessageBox.Show("El peso debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPeso.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtPeso.Text) <= 0 Then
                MessageBox.Show("El peso debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPeso.Focus()
                Exit Sub
            End If

            ' 5. Validar Altura (obligatoria, numérico, mayor a 0)
            If Len(Trim(txtAltura.Text)) = 0 Then
                MessageBox.Show("La altura es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtAltura.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtAltura.Text) Then
                MessageBox.Show("La altura debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtAltura.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtAltura.Text) <= 0 Then
                MessageBox.Show("La altura debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtAltura.Focus()
                Exit Sub
            End If

            ' 6. Validar medidas corporales (numéricas y >= 0)
            Dim medidas() As TextBox = {txtCintura, txtCadera, txtPecho, txtBicep, txtTricep, txtMuslo, txtPantorrilla}
            Dim nombresMedidas() As String = {"Cintura", "Cadera", "Pecho", "Bícep", "Trícep", "Muslo", "Pantorrilla"}

            For i As Integer = 0 To medidas.Length - 1
                If Len(Trim(medidas(i).Text)) = 0 Then
                    MessageBox.Show($"La medida de {nombresMedidas(i)} es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    medidas(i).Focus()
                    Exit Sub
                End If

                If Not IsNumeric(medidas(i).Text) Then
                    MessageBox.Show($"La medida de {nombresMedidas(i)} debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    medidas(i).Focus()
                    Exit Sub
                End If

                If Convert.ToDecimal(medidas(i).Text) < 0 Then
                    MessageBox.Show($"La medida de {nombresMedidas(i)} debe ser mayor o igual a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    medidas(i).Focus()
                    Exit Sub
                End If
            Next

            ' 7. Validar Estado (solo A o I)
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

            ' 8. Validar Cliente (obligatorio)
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

            ' Consumir el procedimiento almacenado: Administracion.spProgresoActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarProgreso As New SqlCommand("Administracion.spProgresoActualizar", cn)
            coActualizarProgreso.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFecha.Value.Date
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoPeso", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPeso.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoAltura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtAltura.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoImc", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtImc.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoCintura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCintura.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoCadera", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCadera.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoPecho", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPecho.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoBicep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtBicep.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoTricep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtTricep.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoMuslo", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtMuslo.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoPantorrilla", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPantorrilla.Text)
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coActualizarProgreso.Parameters.Add(New SqlParameter("@ProgresoClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarProgreso.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Progreso Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el progreso." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Progreso").Rows.Count > 0 Then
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
        Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, False, False, True)
        ' Configura los botones a su estado inicial (según si hay registros)
        If dsDatos.Tables("Administracion.Progreso").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Progreso con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coProgresoEliminar As New SqlCommand("Administracion.spProgresoEliminar", cn)
                coProgresoEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del progreso a eliminar
                coProgresoEliminar.Parameters.Add(New SqlParameter("@ProgresoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coProgresoEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Progreso eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de progreso: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub


    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de progreso
        vProgresoRecuperado = 0
        ' Crea una nueva instancia del formulario para ver progresos eliminados
        Dim fProgresoEliminado As New frmVerProgresoClienteEliminado ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fProgresoEliminado.ShowDialog()
        ' Si un progreso fue recuperado en el formulario de eliminados
        If vProgresoRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el progreso recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class