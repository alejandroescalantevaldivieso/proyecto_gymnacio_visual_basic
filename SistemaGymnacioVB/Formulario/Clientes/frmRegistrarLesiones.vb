Imports System.Data
Imports System.Data.SqlClient

Public Class frmRegistrarLesiones

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daLesion As SqlDataAdapter
    Dim daCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0

    Private Sub frmRegistrarLesiones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistro()
        LlenarLista()
        MostrarRegistrosEnCbxCliente()  ' Llenar combobox de clientes
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar las lesiones activas
        daLesion = New SqlDataAdapter("Administracion.spLesionListarActivas", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Lesion"
        daLesion.Fill(dsDatos, "Administracion.Lesion")

        ' Llena datos de clientes para el combobox
        daCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daCliente.Fill(dsDatos, "Cliente")

        ' Configura los controles del formulario a su estado inicial (deshabilitados para edición, ListView habilitado)
        Controles(False, False, False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Administracion.Lesion").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Administracion.Lesion").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion) en las cajas de texto y ComboBoxes
            txtCodigo.Text = dsDatos.Tables("Administracion.Lesion").Rows(vPosicion).Item("LesionCodigo").ToString
            txaDescripcion.Text = dsDatos.Tables("Administracion.Lesion").Rows(vPosicion).Item("LesionDescripcion").ToString
            dtpFechaLesion.Value = dsDatos.Tables("Administracion.Lesion").Rows(vPosicion).Item("LesionFecha").ToString
            cbxGravedad.SelectedItem = dsDatos.Tables("Administracion.Lesion").Rows(vPosicion).Item("LesionGravedad").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.Lesion").Rows(vPosicion).Item("LesionEstado").ToString

            ' Seleccionar el cliente correspondiente en el combobox
            Dim codigoCliente As String = dsDatos.Tables("Administracion.Lesion").Rows(vPosicion).Item("LesionClienteCodigo").ToString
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
            dtpFechaLesion.Value = DateTime.Now ' Establecer la fecha actual
            cbxGravedad.SelectedIndex = -1
            cbxEstado.SelectedIndex = -1
            cbxCliente.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvRegistrarLesiones.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Administracion.Lesion" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Lesion").Rows.Count - 1
            ' Agrega el código de la lesión como el primer elemento (texto principal) del ListViewItem
            lvRegistrarLesiones.Items.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvRegistrarLesiones.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionDescripcion").ToString)
            lvRegistrarLesiones.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionFecha").ToShortDateString())
            lvRegistrarLesiones.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionGravedad").ToString)
            lvRegistrarLesiones.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionEstado").ToString)
            lvRegistrarLesiones.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionClienteCodigo").ToString)
        Next
    End Sub

    Private Sub MostrarRegistrosEnCbxCliente()
        ' Llenar el combobox de clientes con formato: Código - Nombre Completo
        cbxCliente.Items.Clear()
        If dsDatos.Tables("Cliente").Rows.Count > 0 Then
            For i As Integer = 0 To dsDatos.Tables("Cliente").Rows.Count - 1
                Dim codigoCliente As String = dsDatos.Tables("Cliente").Rows(i).Item("ClienteCodigo").ToString
                ' Asumiendo que "NombreCompleto" es una columna existente o una concatenación de Nombres y Apellidos
                Dim nombreCompleto As String = dsDatos.Tables("Cliente").Rows(i).Item("NombreCompleto").ToString
                Dim textoCombobox As String = codigoCliente & " - " & nombreCompleto
                cbxCliente.Items.Add(textoCombobox)
            Next
        End If
    End Sub

    Private Sub Controles(Codigo As Boolean, Descripcion As Boolean, Fecha As Boolean, Gravedad As Boolean,
                          Estado As Boolean, Cliente As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        txaDescripcion.Enabled = Descripcion
        dtpFechaLesion.Enabled = Fecha
        cbxGravedad.Enabled = Gravedad
        cbxEstado.Enabled = Estado
        cbxCliente.Enabled = Cliente
        lvRegistrarLesiones.Enabled = Vista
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

    Private Sub lvRegistrarLesiones_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvRegistrarLesiones.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvRegistrarLesiones.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Administracion.Lesion").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de lesión) con el código en el DataSet
            If lvRegistrarLesiones.SelectedItems(0).Text = dsDatos.Tables("Administracion.Lesion").Rows(i).Item("LesionCodigo").ToString Then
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
            ' Limpia todas las cajas de texto y establece valores predeterminados para ComboBoxes y DatePicker
            txtCodigo.Clear()
            txaDescripcion.Clear()
            dtpFechaLesion.Value = DateTime.Now ' Fecha actual
            cbxGravedad.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'Leve'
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

            ' 3. Validar Fecha (no futura)
            If dtpFechaLesion.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de la lesión no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaLesion.Focus()
                Exit Sub
            End If

            ' 4. Validar Gravedad (obligatorio, debe ser 'Leve', 'Moderada' o 'Grave')
            If cbxGravedad.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxGravedad.Text) Then
                MessageBox.Show("Debe seleccionar la gravedad de la lesión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGravedad.Focus()
                Exit Sub
            End If
            If Not (cbxGravedad.Text = "Leve" OrElse cbxGravedad.Text = "Moderada" OrElse cbxGravedad.Text = "Grave") Then
                MessageBox.Show("La gravedad debe ser 'Leve', 'Moderada' o 'Grave'", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGravedad.Focus()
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
                MessageBox.Show("Debe seleccionar un cliente asociado a la lesión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If

            ' 7. Validar que el código del cliente tenga 8 caracteres
            Dim codigoClienteValidacion As String = cbxCliente.Text.Split("-"c)(0).Trim()
            If Len(codigoClienteValidacion) <> 8 Then
                MessageBox.Show("El código del cliente debe tener exactamente 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Administracion.spLesionInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarLesion As New SqlCommand("Administracion.spLesionInsertar", cn)
            coRegistrarLesion.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarLesion.Parameters.Add(New SqlParameter("@LesionCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarLesion.Parameters.Add(New SqlParameter("@LesionDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coRegistrarLesion.Parameters.Add(New SqlParameter("@LesionFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaLesion.Value.Date
            coRegistrarLesion.Parameters.Add(New SqlParameter("@LesionGravedad", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxGravedad.Text
            coRegistrarLesion.Parameters.Add(New SqlParameter("@LesionEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coRegistrarLesion.Parameters.Add(New SqlParameter("@LesionClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarLesion.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Lesión Guardada Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código)
                MessageBox.Show("No se pudo guardar la lesión." & vbCrLf & "Verifique si el código ya existe o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Administracion.Lesion").Rows.Count > 0 Then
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

            ' 3. Validar Fecha (no futura)
            If dtpFechaLesion.Value.Date > DateTime.Now.Date Then
                MessageBox.Show("La fecha de la lesión no puede ser en el futuro", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                dtpFechaLesion.Focus()
                Exit Sub
            End If

            ' 4. Validar Gravedad (obligatorio, debe ser 'Leve', 'Moderada' o 'Grave')
            If cbxGravedad.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxGravedad.Text) Then
                MessageBox.Show("Debe seleccionar la gravedad de la lesión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGravedad.Focus()
                Exit Sub
            End If
            If Not (cbxGravedad.Text = "Leve" OrElse cbxGravedad.Text = "Moderada" OrElse cbxGravedad.Text = "Grave") Then
                MessageBox.Show("La gravedad debe ser 'Leve', 'Moderada' o 'Grave'", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxGravedad.Focus()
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
                MessageBox.Show("Debe seleccionar un cliente asociado a la lesión", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If

            ' 7. Validar que el código del cliente tenga 8 caracteres
            Dim codigoClienteValidacion As String = cbxCliente.Text.Split("-"c)(0).Trim()
            If Len(codigoClienteValidacion) <> 8 Then
                MessageBox.Show("El código del cliente debe tener exactamente 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Administracion.spLesionActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarLesion As New SqlCommand("Administracion.spLesionActualizar", cn)
            coActualizarLesion.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarLesion.Parameters.Add(New SqlParameter("@LesionCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarLesion.Parameters.Add(New SqlParameter("@LesionDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coActualizarLesion.Parameters.Add(New SqlParameter("@LesionFecha", SqlDbType.Date, ParameterDirection.Input)).Value = dtpFechaLesion.Value.Date
            coActualizarLesion.Parameters.Add(New SqlParameter("@LesionGravedad", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = cbxGravedad.Text
            coActualizarLesion.Parameters.Add(New SqlParameter("@LesionEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coActualizarLesion.Parameters.Add(New SqlParameter("@LesionClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarLesion.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Lesión Actualizada Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar la lesión." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
            If dsDatos.Tables("Administracion.Lesion").Rows.Count > 0 Then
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
        If dsDatos.Tables("Administracion.Lesion").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar la Lesión con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coLesionEliminar As New SqlCommand("Administracion.spLesionEliminar", cn)
                coLesionEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código de la lesión a eliminar
                coLesionEliminar.Parameters.Add(New SqlParameter("@LesionCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coLesionEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Lesión eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de lesión: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub


    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de lesión
        vLesionRecuperada = 0
        ' Crea una nueva instancia del formulario para ver lesiones eliminadas
        Dim fLesionEliminado As New frmVerLesionesEliminadas
        ' Muestra el formulario como un diálogo (modal)
        fLesionEliminado.ShowDialog()
        ' Si una lesión fue recuperada en el formulario de eliminados
        If vLesionRecuperada = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir la lesión recuperada
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class