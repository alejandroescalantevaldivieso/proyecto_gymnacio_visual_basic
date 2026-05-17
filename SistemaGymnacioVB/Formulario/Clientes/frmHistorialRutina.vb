Imports System.Data
Imports System.Data.SqlClient

Public Class frmHistorialRutina

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daHistorialRutina As SqlDataAdapter
    Dim daCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmHistorialRutina_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistrosEnCbxCliente()  ' Llenar combobox de clientes
        MostrarRegistro()
        LlenarLista()

    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet

        ' Crea un SqlDataAdapter para listar los historiales de rutina activos
        daHistorialRutina = New SqlDataAdapter("Administracion.spHistorialRutinaListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.HistorialRutina"
        daHistorialRutina.Fill(dsDatos, "Administracion.HistorialRutina")

        ' Llena datos de clientes para el combobox
        daCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daCliente.Fill(dsDatos, "Cliente")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Administracion.HistorialRutina").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Administracion.HistorialRutina").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Administracion.HistorialRutina").Rows(vPosicion).Item("HistorialRutinaCodigo").ToString
            dtpFecha.Value = CType(dsDatos.Tables("Administracion.HistorialRutina").Rows(vPosicion).Item("HistorialRutinaFecha"), Date)
            cbxParteCuerpo.SelectedItem = dsDatos.Tables("Administracion.HistorialRutina").Rows(vPosicion).Item("HistorialRutinaParteCuerpo").ToString
            txtTiempo.Text = dsDatos.Tables("Administracion.HistorialRutina").Rows(vPosicion).Item("HistorialRutinaTiempo").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.HistorialRutina").Rows(vPosicion).Item("HistorialRutinaEstado").ToString

            ' Seleccionar el cliente correspondiente en el combobox
            Dim codigoCliente As String = dsDatos.Tables("Administracion.HistorialRutina").Rows(vPosicion).Item("HistorialRutinaClienteCodigo").ToString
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
            cbxParteCuerpo.SelectedIndex = -1
            txtTiempo.Clear()
            cbxEstado.SelectedIndex = -1
            cbxCliente.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvHistorialRutina.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Administracion.HistorialRutina" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.HistorialRutina").Rows.Count - 1
            ' Agrega el código del historial de rutina como el primer elemento (texto principal) del ListViewItem
            lvHistorialRutina.Items.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvHistorialRutina.Items(i).SubItems.Add(CType(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaFecha"), Date).ToShortDateString())
            lvHistorialRutina.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaParteCuerpo").ToString)
            lvHistorialRutina.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaTiempo").ToString)
            lvHistorialRutina.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaEstado").ToString)
            lvHistorialRutina.Items(i).SubItems.Add(dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaClienteCodigo").ToString)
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

    Private Sub Controles(Codigo As Boolean, Fecha As Boolean, ParteCuerpo As Boolean, Tiempo As Boolean,
                          Estado As Boolean, Cliente As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        dtpFecha.Enabled = Fecha
        cbxParteCuerpo.Enabled = ParteCuerpo
        txtTiempo.Enabled = Tiempo
        cbxEstado.Enabled = Estado
        cbxCliente.Enabled = Cliente
        lvHistorialRutina.Enabled = Vista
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

    Private Sub lvHistorialRutina_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvHistorialRutina.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvHistorialRutina.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Administracion.HistorialRutina").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de historial de rutina) con el código en el DataSet
            If lvHistorialRutina.SelectedItems(0).Text = dsDatos.Tables("Administracion.HistorialRutina").Rows(i).Item("HistorialRutinaCodigo").ToString Then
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
            cbxParteCuerpo.SelectedIndex = 0
            txtTiempo.Clear()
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
                MessageBox.Show("La fecha de la rutina no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFecha.Focus()
                Exit Sub
            End If

            ' 3. Validar Parte del Cuerpo (obligatorio, máximo 50 caracteres)
            If Len(Trim(cbxParteCuerpo.SelectedItem)) = 0 Then
                MessageBox.Show("La parte del cuerpo es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxParteCuerpo.Focus()
                Exit Sub
            End If
            If Len(Trim(cbxParteCuerpo.SelectedItem)) > 50 Then
                MessageBox.Show("La parte del cuerpo no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxParteCuerpo.Focus()
                Exit Sub
            End If

            ' 4. Validar Tiempo (obligatorio, numérico, mayor a 0)
            If Len(Trim(txtTiempo.Text)) = 0 Then
                MessageBox.Show("El tiempo de la rutina es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTiempo.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtTiempo.Text) Then
                MessageBox.Show("El tiempo de la rutina debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTiempo.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtTiempo.Text) <= 0 Then
                MessageBox.Show("El tiempo de la rutina debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTiempo.Focus()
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

            ' 6. Validar Cliente (obligatorio)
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

            ' Consumir el procedimiento almacenado: Administracion.spHistorialRutinaInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarHistorialRutina As New SqlCommand("Administracion.spHistorialRutinaInsertar", cn)
            coRegistrarHistorialRutina.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFecha.Value.Date
            coRegistrarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaParteCuerpo", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxParteCuerpo.SelectedItem
            coRegistrarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaTiempo", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtTiempo.Text)
            coRegistrarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coRegistrarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarHistorialRutina.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Historial de Rutina Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar el historial de rutina." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Administracion.HistorialRutina").Rows.Count > 0 Then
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
            Controles(False, True, True, True, False, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Fecha (no futura)
            If dtpFecha.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de la rutina no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFecha.Focus()
                Exit Sub
            End If

            ' 3. Validar Parte del Cuerpo (obligatorio, máximo 50 caracteres)
            If Len(Trim(cbxParteCuerpo.SelectedItem)) = 0 Then
                MessageBox.Show("La parte del cuerpo es obligatoria", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxParteCuerpo.Focus()
                Exit Sub
            End If
            If Len(Trim(cbxParteCuerpo.SelectedItem)) > 50 Then
                MessageBox.Show("La parte del cuerpo no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxParteCuerpo.Focus()
                Exit Sub
            End If

            ' 4. Validar Tiempo (obligatorio, numérico, mayor a 0)
            If Len(Trim(txtTiempo.Text)) = 0 Then
                MessageBox.Show("El tiempo de la rutina es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTiempo.Focus()
                Exit Sub
            End If
            If Not IsNumeric(txtTiempo.Text) Then
                MessageBox.Show("El tiempo de la rutina debe ser un valor numérico", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTiempo.Focus()
                Exit Sub
            End If
            If Convert.ToDecimal(txtTiempo.Text) <= 0 Then
                MessageBox.Show("El tiempo de la rutina debe ser mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtTiempo.Focus()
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

            ' 6. Validar Cliente (obligatorio)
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

            ' Consumir el procedimiento almacenado: Administracion.spHistorialRutinaActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarHistorialRutina As New SqlCommand("Administracion.spHistorialRutinaActualizar", cn)
            coActualizarHistorialRutina.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFecha.Value.Date
            coActualizarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaParteCuerpo", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxParteCuerpo.SelectedItem
            coActualizarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaTiempo", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtTiempo.Text)
            coActualizarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coActualizarHistorialRutina.Parameters.Add(New SqlParameter("@HistorialRutinaClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarHistorialRutina.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Historial de Rutina Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el historial de rutina." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Administracion.HistorialRutina").Rows.Count > 0 Then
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
        If dsDatos.Tables("Administracion.HistorialRutina").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Historial de Rutina con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coHistorialRutinaEliminar As New SqlCommand("Administracion.spHistorialRutinaEliminar", cn)
                coHistorialRutinaEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del historial de rutina a eliminar
                coHistorialRutinaEliminar.Parameters.Add(New SqlParameter("@HistorialRutinaCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coHistorialRutinaEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Historial de Rutina eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de historial de rutina: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub


    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de historial de rutina
        vHistorialRutinaRecuperado = 0
        ' Crea una nueva instancia del formulario para ver historiales de rutina eliminados
        Dim fHistorialRutinaEliminado As New frmVerHistorialRutinaEliminado ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fHistorialRutinaEliminado.ShowDialog()
        ' Si un historial de rutina fue recuperado en el formulario de eliminados
        If vHistorialRutinaRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el historial de rutina recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class