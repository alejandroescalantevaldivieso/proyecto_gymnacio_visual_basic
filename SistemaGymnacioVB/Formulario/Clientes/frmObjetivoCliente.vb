Imports System.Data
Imports System.Data.SqlClient

Public Class frmObjetivoCliente

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daObjetivo As SqlDataAdapter
    Dim daTipoObjetivo As SqlDataAdapter
    Dim daCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0

    Private Sub frmObjetivoCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistrosEncbxObjetivo() ' Llenar combobox de tipos de objetivo
        MostrarRegistrosEnCbxCliente()      ' Llenar combobox de clientes
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar los objetivos activos
        daObjetivo = New SqlDataAdapter("Administracion.spObjetivoListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Objetivo"
        daObjetivo.Fill(dsDatos, "Administracion.Objetivo")

        ' Llena datos de tipos de objetivo para el combobox
        daTipoObjetivo = New SqlDataAdapter("Administracion.spTipoObjetivoListarActivos", cn)
        daTipoObjetivo.Fill(dsDatos, "TipoObjetivo")

        ' Llena datos de clientes para el combobox
        daCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daCliente.Fill(dsDatos, "Cliente")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Administracion.Objetivo").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Administracion.Objetivo").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Administracion.Objetivo").Rows(vPosicion).Item("ObjetivoCodigo").ToString
            txaDescripcion.Text = dsDatos.Tables("Administracion.Objetivo").Rows(vPosicion).Item("ObjetivoDescripcion").ToString
            dtpFechaInicio.Value = CType(dsDatos.Tables("Administracion.Objetivo").Rows(vPosicion).Item("ObjetivoFechaInicio"), Date)
            dtpFechaFin.Value = CType(dsDatos.Tables("Administracion.Objetivo").Rows(vPosicion).Item("ObjetivoFechaFin"), Date)
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.Objetivo").Rows(vPosicion).Item("ObjetivoEstado").ToString

            ' Seleccionar el tipo de objetivo correspondiente en el combobox
            Dim codigoTipoObjetivo As String = dsDatos.Tables("Administracion.Objetivo").Rows(vPosicion).Item("ObjetivoTipoObjetivoCodigo").ToString
            For i As Integer = 0 To cbxObjetivo.Items.Count - 1
                If cbxObjetivo.Items(i).ToString.StartsWith(codigoTipoObjetivo & " - ") Then
                    cbxObjetivo.SelectedIndex = i
                    Exit For
                End If
            Next

            ' Seleccionar el cliente correspondiente en el combobox
            Dim codigoCliente As String = dsDatos.Tables("Administracion.Objetivo").Rows(vPosicion).Item("ObjetivoClienteCodigo").ToString
            For i As Integer = 0 To cbxCliente.Items.Count - 1
                If cbxCliente.Items(i).ToString.StartsWith(codigoCliente & " - ") Then
                    cbxCliente.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
            txaDescripcion.Clear()
            dtpFechaInicio.Value = DateTime.Now
            dtpFechaFin.Value = DateTime.Now.AddMonths(1) ' Sugerir un mes en el futuro
            cbxEstado.SelectedIndex = -1
            cbxObjetivo.SelectedIndex = -1
            cbxCliente.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvObjetivoCliente.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Administracion.Objetivo" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Objetivo").Rows.Count - 1
            ' Agrega el código del objetivo como el primer elemento (texto principal) del ListViewItem
            lvObjetivoCliente.Items.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvObjetivoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoDescripcion").ToString)
            lvObjetivoCliente.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoFechaInicio"), Date).ToShortDateString())
            lvObjetivoCliente.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoFechaFin"), Date).ToShortDateString())
            lvObjetivoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoEstado").ToString)
            lvObjetivoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoTipoObjetivoCodigo").ToString)
            lvObjetivoCliente.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoClienteCodigo").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEncbxObjetivo()
        ' Llenar el combobox de tipos de objetivo con formato: Código - Nombre
        cbxObjetivo.Items.Clear()
        If dsDatos.Tables("TipoObjetivo").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("TipoObjetivo").Rows.Count - 1
                Dim codigoTipoObjetivo As String = dsDatos.Tables("TipoObjetivo").Rows(i).Item("TipoObjetivoCodigo").ToString
                Dim nombreTipoObjetivo As String = dsDatos.Tables("TipoObjetivo").Rows(i).Item("TipoObjetivoNombre").ToString
                Dim textoCombobox As String = codigoTipoObjetivo & " - " & nombreTipoObjetivo
                cbxObjetivo.Items.Add(textoCombobox)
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

    Private Sub Controles(Codigo As Boolean, Descripcion As Boolean, FechaInicio As Boolean, FechaFin As Boolean,
                          Estado As Boolean, TipoObjetivo As Boolean, Cliente As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        txaDescripcion.Enabled = Descripcion
        dtpFechaInicio.Enabled = FechaInicio
        dtpFechaFin.Enabled = FechaFin
        cbxEstado.Enabled = Estado
        cbxObjetivo.Enabled = TipoObjetivo
        cbxCliente.Enabled = Cliente
        lvObjetivoCliente.Enabled = Vista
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

    Private Sub lvObjetivoCliente_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvObjetivoCliente.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvObjetivoCliente.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Administracion.Objetivo").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de objetivo) con el código en el DataSet
            If lvObjetivoCliente.SelectedItems(0).Text = dsDatos.Tables("Administracion.Objetivo").Rows(i).Item("ObjetivoCodigo").ToString Then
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
            Controles(True, True, True, True, True, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(True, False, True, False, False)
            ' Limpia todas las cajas de texto y establece valores predeterminados para ComboBoxes y DatePickers
            txtCodigo.Clear()
            txaDescripcion.Clear()
            dtpFechaInicio.Value = DateTime.Now ' Fecha actual
            dtpFechaFin.Value = DateTime.Now.AddMonths(1) ' Sugerir un mes en el futuro
            cbxEstado.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'A' (Activo)
            cbxObjetivo.SelectedIndex = -1 ' Sin selección inicial
            cbxCliente.SelectedIndex = -1      ' Sin selección inicial

        Else ' Guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            ' 1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            ' 2. Validar Descripción (obligatorio, máximo 100 caracteres)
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

            ' 3. Validar Fecha de Inicio (no futura)
            If dtpFechaInicio.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de inicio no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaInicio.Focus()
                Exit Sub
            End If

            ' 4. Validar Fecha de Fin (obligatoria, no puede ser anterior a la fecha de inicio)
            If dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date Then
                MessageBox.Show("La fecha de fin no puede ser anterior a la fecha de inicio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaFin.Focus()
                Exit Sub
            End If

            ' 5. Validar Estado (solo A o I)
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

            ' 6. Validar Tipo de Objetivo (obligatorio)
            If cbxObjetivo.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxObjetivo.Text) Then
                MessageBox.Show("Debe seleccionar un tipo de objetivo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxObjetivo.Focus()
                Exit Sub
            End If
            ' Validar que el código del tipo de objetivo tenga 7 caracteres
            Dim codigoTipoObjetivoValidacion As String = cbxObjetivo.Text.Split("-"c)(0).Trim()
            If Len(codigoTipoObjetivoValidacion) <> 7 Then
                MessageBox.Show("El código del tipo de objetivo debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxObjetivo.Focus()
                Exit Sub
            End If

            ' 7. Validar Cliente (obligatorio)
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

            ' Consumir el procedimiento almacenado: Administracion.spObjetivoInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarObjetivo As New SqlCommand("Administracion.spObjetivoInsertar", cn)
            coRegistrarObjetivo.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coRegistrarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoFechaInicio", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaInicio.Value.Date
            coRegistrarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoFechaFin", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaFin.Value.Date
            coRegistrarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del tipo de objetivo (antes del guión)
            Dim codigoTipoObjetivo As String = cbxObjetivo.Text.Split("-"c)(0).Trim()
            coRegistrarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoTipoObjetivoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoTipoObjetivo
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coRegistrarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarObjetivo.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Objetivo Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar el objetivo." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Objetivo").Rows.Count > 0 Then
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
            Controles(False, True, True, True, False, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Descripción (obligatorio, máximo 100 caracteres)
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

            ' 3. Validar Fecha de Inicio (no futura)
            If dtpFechaInicio.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de inicio no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaInicio.Focus()
                Exit Sub
            End If

            ' 4. Validar Fecha de Fin (obligatoria, no puede ser anterior a la fecha de inicio)
            If dtpFechaFin.Value.Date < dtpFechaInicio.Value.Date Then
                MessageBox.Show("La fecha de fin no puede ser anterior a la fecha de inicio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaFin.Focus()
                Exit Sub
            End If

            ' 5. Validar Estado (solo A o I)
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

            ' 6. Validar Tipo de Objetivo (obligatorio)
            If cbxObjetivo.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxObjetivo.Text) Then
                MessageBox.Show("Debe seleccionar un tipo de objetivo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxObjetivo.Focus()
                Exit Sub
            End If
            ' Validar que el código del tipo de objetivo tenga 7 caracteres
            Dim codigoTipoObjetivoValidacion As String = cbxObjetivo.Text.Split("-"c)(0).Trim()
            If Len(codigoTipoObjetivoValidacion) <> 7 Then
                MessageBox.Show("El código del tipo de objetivo debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxObjetivo.Focus()
                Exit Sub
            End If

            ' 7. Validar Cliente (obligatorio)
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

            ' Consumir el procedimiento almacenado: Administracion.spObjetivoActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarObjetivo As New SqlCommand("Administracion.spObjetivoActualizar", cn)
            coActualizarObjetivo.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coActualizarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoFechaInicio", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaInicio.Value.Date
            coActualizarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoFechaFin", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaFin.Value.Date
            coActualizarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del tipo de objetivo (antes del guión)
            Dim codigoTipoObjetivo As String = cbxObjetivo.Text.Split("-"c)(0).Trim()
            coActualizarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoTipoObjetivoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = codigoTipoObjetivo
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coActualizarObjetivo.Parameters.Add(New SqlParameter("@ObjetivoClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarObjetivo.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Objetivo Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el objetivo." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.Objetivo").Rows.Count > 0 Then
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
        Controles(False, False, False, False, False, False, False, True)
        ' Configura los botones a su estado inicial (según si hay registros)
        If dsDatos.Tables("Administracion.Objetivo").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Objetivo con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coObjetivoEliminar As New SqlCommand("Administracion.spObjetivoEliminar", cn)
                coObjetivoEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del objetivo a eliminar
                coObjetivoEliminar.Parameters.Add(New SqlParameter("@ObjetivoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coObjetivoEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Objetivo eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de objetivo: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub


    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de objetivo
        vObjetivoRecuperado = 0
        ' Crea una nueva instancia del formulario para ver objetivos eliminados
        Dim fObjetivoEliminado As New frmVerObjetivoClienteEliminado ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fObjetivoEliminado.ShowDialog()
        ' Si un objetivo fue recuperado en el formulario de eliminados
        If vObjetivoRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el objetivo recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class