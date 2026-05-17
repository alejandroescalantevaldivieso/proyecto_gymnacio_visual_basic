Imports System.Data
Imports System.Data.SqlClient

Public Class frmContratoPlan

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daContratoPlan As SqlDataAdapter
    Dim daContrato As SqlDataAdapter
    Dim daPlanes As SqlDataAdapter
    Dim daCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmContratoPlan_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistrosEnCbxPlanes()  ' Llenar combobox de planes
        MostrarRegistrosEnCbxCliente()  ' Llenar combobox de clientes
        MostrarRegistrosEnCbxContrato() ' Llenar combobox de contratos
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar los contratos de planes activos
        daContratoPlan = New SqlDataAdapter("Operacion.spContratoPlanListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Operacion.ContratoPlan"
        daContratoPlan.Fill(dsDatos, "Operacion.ContratoPlan")

        ' Llena datos de contratos para el combobox
        daContrato = New SqlDataAdapter("Operacion.spContratoListarActivos", cn)
        daContrato.Fill(dsDatos, "Operacion.Contrato")

        ' Llena datos de planes para el combobox
        daPlanes = New SqlDataAdapter("Operacion.spPlanesListarActivos", cn)
        daPlanes.Fill(dsDatos, "Planes")

        ' Llena datos de clientes para el combobox
        daCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daCliente.Fill(dsDatos, "Cliente")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Operacion.ContratoPlan").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Operacion.ContratoPlan").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Operacion.ContratoPlan").Rows(vPosicion).Item("ContratoPlanCodigo").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Operacion.ContratoPlan").Rows(vPosicion).Item("ContratoPlanEstado").ToString

            ' Seleccionar el contrato correspondiente en el combobox
            Dim codigoContrato As String = dsDatos.Tables("Operacion.ContratoPlan").Rows(vPosicion).Item("ContratoPlanContratoCodigo").ToString
            For i As Integer = 0 To cbxContrato.Items.Count - 1
                If cbxContrato.Items(i).ToString.StartsWith(codigoContrato & " - ") Then
                    cbxContrato.SelectedIndex = i
                    Exit For
                End If
            Next

            ' Seleccionar el plan correspondiente en el combobox
            Dim codigoPlan As String = dsDatos.Tables("Operacion.ContratoPlan").Rows(vPosicion).Item("ContratoPlanPlanesCodigo").ToString
            For i As Integer = 0 To cbxPlanes.Items.Count - 1
                If cbxPlanes.Items(i).ToString.StartsWith(codigoPlan & " - ") Then
                    cbxPlanes.SelectedIndex = i
                    Exit For
                End If
            Next

            ' Seleccionar el cliente correspondiente en el combobox
            Dim codigoCliente As String = dsDatos.Tables("Operacion.ContratoPlan").Rows(vPosicion).Item("ContratoPlanClienteCodigo").ToString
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
            cbxPlanes.SelectedIndex = -1
            cbxCliente.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvContratoPlan.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Operacion.ContratoPlan" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Operacion.ContratoPlan").Rows.Count - 1
            ' Agrega el código del contrato de plan como el primer elemento (texto principal) del ListViewItem
            lvContratoPlan.Items.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvContratoPlan.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanEstado").ToString)
            lvContratoPlan.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanContratoCodigo").ToString)
            lvContratoPlan.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanPlanesCodigo").ToString)
            lvContratoPlan.Items(i).SubItems.Add(dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanClienteCodigo").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEnCbxContrato()
        ' Llenar el combobox de contratos con formato: Código - tipo
        cbxContrato.Items.Clear()
        If dsDatos.Tables("Operacion.Contrato").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Operacion.Contrato").Rows.Count - 1
                Dim codigoContrato As String = dsDatos.Tables("Operacion.Contrato").Rows(i).Item("ContratoCodigo").ToString
                Dim contratoTipo As String = dsDatos.Tables("Operacion.Contrato").Rows(i).Item("ContratoTipo").ToString
                Dim textoCombobox As String = codigoContrato & " - " & contratoTipo
                cbxContrato.Items.Add(textoCombobox)
            Next
        End If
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

    Private Sub Controles(Codigo As Boolean, Estado As Boolean, Contrato As Boolean, Planes As Boolean,
                          Cliente As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        cbxEstado.Enabled = Estado
        cbxContrato.Enabled = Contrato
        cbxPlanes.Enabled = Planes
        cbxCliente.Enabled = Cliente
        lvContratoPlan.Enabled = Vista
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

    Private Sub lvContratoPlan_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvContratoPlan.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvContratoPlan.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Operacion.ContratoPlan").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de contrato de plan) con el código en el DataSet
            If lvContratoPlan.SelectedItems(0).Text = dsDatos.Tables("Operacion.ContratoPlan").Rows(i).Item("ContratoPlanCodigo").ToString Then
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
            cbxPlanes.SelectedIndex = -1 ' Sin selección inicial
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

            ' Consumir el procedimiento almacenado: Operacion.spContratoPlanInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarContratoPlan As New SqlCommand("Operacion.spContratoPlanInsertar", cn)
            coRegistrarContratoPlan.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del contrato (antes del guión)
            Dim codigoContrato As String = cbxContrato.Text.Split("-"c)(0).Trim()
            coRegistrarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanContratoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoContrato
            ' Extraer solo el código del plan (antes del guión)
            Dim codigoPlan As String = cbxPlanes.Text.Split("-"c)(0).Trim()
            coRegistrarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanPlanesCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoPlan
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coRegistrarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarContratoPlan.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Contrato de Plan Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar el contrato de plan." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Operacion.ContratoPlan").Rows.Count > 0 Then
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

            ' Consumir el procedimiento almacenado: Operacion.spContratoPlanActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarContratoPlan As New SqlCommand("Operacion.spContratoPlanActualizar", cn)
            coActualizarContratoPlan.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del contrato (antes del guión)
            Dim codigoContrato As String = cbxContrato.Text.Split("-"c)(0).Trim()
            coActualizarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanContratoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoContrato
            ' Extraer solo el código del plan (antes del guión)
            Dim codigoPlan As String = cbxPlanes.Text.Split("-"c)(0).Trim()
            coActualizarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanPlanesCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoPlan
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coActualizarContratoPlan.Parameters.Add(New SqlParameter("@ContratoPlanClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarContratoPlan.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Contrato de Plan Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el contrato de plan." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Operacion.ContratoPlan").Rows.Count > 0 Then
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
        If dsDatos.Tables("Operacion.ContratoPlan").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Contrato de Plan con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coContratoPlanEliminar As New SqlCommand("Operacion.spContratoPlanEliminar", cn)
                coContratoPlanEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del contrato de plan a eliminar
                coContratoPlanEliminar.Parameters.Add(New SqlParameter("@ContratoPlanCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coContratoPlanEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Contrato de Plan eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de contrato de plan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub



    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de contrato de plan
        vContratoPlanRecuperado = 0
        ' Crea una nueva instancia del formulario para ver contratos de plan eliminados
        Dim fContratoPlanEliminado As New frmVerContratoPlanEliminado ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fContratoPlanEliminado.ShowDialog()
        ' Si un contrato de plan fue recuperado en el formulario de eliminados
        If vContratoPlanRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el contrato de plan recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class