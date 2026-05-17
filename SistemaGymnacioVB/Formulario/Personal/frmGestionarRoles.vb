Imports System.Data
Imports System.Data.SqlClient

Public Class frmGestionarRoles

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daRol As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0


    Private Sub frmGestionarRoles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistro()
        LlenarLista()
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym) ' Inicializa la conexión a la base de datos
        dsDatos = New DataSet ' Inicializa el DataSet
        ' Crea un SqlDataAdapter para listar los roles activos
        daRol = New SqlDataAdapter("Administracion.spRolListarActivos", cn)
        ' Llena el DataSet con los datos de la tabla "Administracion.Rol"
        daRol.Fill(dsDatos, "Administracion.Rol")

        ' Configura los controles del formulario a su estado inicial
        Controles(False, False, False, False, True)
        ' Habilita/deshabilita botones según si hay registros en el DataSet
        If dsDatos.Tables("Administracion.Rol").Rows.Count > 0 Then
            Botones(True, True, False, True, True) ' Habilitar Agregar, Actualizar, Eliminar, Buscar
        Else ' No existen registros
            Botones(True, False, False, False, False) ' Habilitar solo Agregar
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Muestra el registro actual en los controles del formulario
        If dsDatos.Tables("Administracion.Rol").Rows.Count > 0 Then
            ' Muestra los datos del registro en la posición actual (vPosicion)
            txtCodigo.Text = dsDatos.Tables("Administracion.Rol").Rows(vPosicion).Item("RolCodigo").ToString
            txtNombre.Text = dsDatos.Tables("Administracion.Rol").Rows(vPosicion).Item("RolNombre").ToString
            txaDescripcion.Text = dsDatos.Tables("Administracion.Rol").Rows(vPosicion).Item("RolDescripcion").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.Rol").Rows(vPosicion).Item("RolEstado").ToString
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
            txtNombre.Clear()
            txaDescripcion.Clear()
            cbxEstado.SelectedIndex = -1
        End If
    End Sub

    Private Sub LlenarLista()
        lvGestionarRoles.Items.Clear() ' Limpia el ListView antes de llenarlo
        ' Itera sobre cada fila de la tabla "Administracion.Rol" del DataSet
        For i As Integer = 0 To dsDatos.Tables("Administracion.Rol").Rows.Count - 1
            ' Agrega el código del rol como el primer elemento (texto principal) del ListViewItem
            lvGestionarRoles.Items.Add(dsDatos.Tables("Administracion.Rol").Rows(i).Item("RolCodigo").ToString)
            ' Agrega los subelementos (columnas adicionales) al ListViewItem
            lvGestionarRoles.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Rol").Rows(i).Item("RolNombre").ToString)
            lvGestionarRoles.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Rol").Rows(i).Item("RolDescripcion").ToString)
            lvGestionarRoles.Items(i).SubItems.Add(dsDatos.Tables("Administracion.Rol").Rows(i).Item("RolEstado").ToString)
        Next
    End Sub

    Private Sub Controles(Codigo As Boolean, Nombre As Boolean, Descripcion As Boolean, Estado As Boolean, Vista As Boolean)
        ' Habilita o deshabilita los controles del formulario según los parámetros booleanos
        txtCodigo.Enabled = Codigo
        txtNombre.Enabled = Nombre
        txaDescripcion.Enabled = Descripcion
        cbxEstado.Enabled = Estado
        lvGestionarRoles.Enabled = Vista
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

    Private Sub lvGestionarRoles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvGestionarRoles.SelectedIndexChanged
        ' Verifica si hay algún elemento seleccionado en el ListView
        If lvGestionarRoles.SelectedItems.Count = 0 Then
            Exit Sub ' Si no hay selección, salir de la subrutina
        End If
        ' Itera sobre las filas del DataSet para encontrar la fila correspondiente al elemento seleccionado
        For i As Integer = 0 To dsDatos.Tables("Administracion.Rol").Rows.Count - 1
            ' Compara el texto del elemento seleccionado (código de rol) con el código en el DataSet
            If lvGestionarRoles.SelectedItems(0).Text = dsDatos.Tables("Administracion.Rol").Rows(i).Item("RolCodigo").ToString Then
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
            Controles(True, True, True, True, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(True, False, True, False, False)
            ' Limpia todas las cajas de texto y establece valores predeterminados para ComboBox
            txtCodigo.Clear()
            txtNombre.Clear()
            txaDescripcion.Clear()
            cbxEstado.SelectedIndex = 0 ' Asumiendo que el primer elemento es 'A' (Activo)

        Else ' Guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            ' 1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            ' 2. Validar Nombre (obligatorio, máximo 50 caracteres)
            If Len(Trim(txtNombre.Text)) = 0 Then
                MessageBox.Show("El nombre del rol es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
                Exit Sub
            End If
            If Len(Trim(txtNombre.Text)) > 50 Then
                MessageBox.Show("El nombre del rol no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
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
#End Region

            ' Consumir el procedimiento almacenado: Administracion.spRolInsertar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coRegistrarRol As New SqlCommand("Administracion.spRolInsertar", cn)
            coRegistrarRol.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coRegistrarRol.Parameters.Add(New SqlParameter("@RolCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarRol.Parameters.Add(New SqlParameter("@RolNombre", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = txtNombre.Text
            coRegistrarRol.Parameters.Add(New SqlParameter("@RolDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coRegistrarRol.Parameters.Add(New SqlParameter("@RolEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coRegistrarRol.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Rol Guardado Exitosamente", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción (ej. duplicidad de código, nombre o descripción)
                MessageBox.Show("No se pudo guardar el rol." & vbCrLf & "Verifique si el código, nombre o descripción ya existen o si hay otros errores.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, True)
            If dsDatos.Tables("Administracion.Rol").Rows.Count > 0 Then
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
            Controles(False, True, True, False, False)
            ' Configura los botones para el modo de guardar (solo "Guardar" y "Cancelar" habilitados)
            Botones(False, True, True, False, False)

        Else ' Guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Las mismas validaciones que en agregar, excepto la del código (ya que no se puede cambiar)

            ' 2. Validar Nombre (obligatorio, máximo 50 caracteres)
            If Len(Trim(txtNombre.Text)) = 0 Then
                MessageBox.Show("El nombre del rol es obligatorio", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
                Exit Sub
            End If
            If Len(Trim(txtNombre.Text)) > 50 Then
                MessageBox.Show("El nombre del rol no puede exceder 50 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtNombre.Focus()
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
#End Region

            ' Consumir el procedimiento almacenado: Administracion.spRolActualizar
            ' 1. Crear un comando: texto, conexión, tipo(StoreProcedure)
            Dim coActualizarRol As New SqlCommand("Administracion.spRolActualizar", cn)
            coActualizarRol.CommandType = CommandType.StoredProcedure

            ' 2. Parámetros: Nombre, tipo de datos, tamaño (texto), dirección, valor (input)
            coActualizarRol.Parameters.Add(New SqlParameter("@RolCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarRol.Parameters.Add(New SqlParameter("@RolNombre", SqlDbType.NVarChar, 50, ParameterDirection.Input)).Value = txtNombre.Text
            coActualizarRol.Parameters.Add(New SqlParameter("@RolDescripcion", SqlDbType.NVarChar, 100, ParameterDirection.Input)).Value = txaDescripcion.Text
            coActualizarRol.Parameters.Add(New SqlParameter("@RolEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text

            ' 3. Abrir conexión, ejecutar el comando, cerrar la conexión, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close() ' Asegurarse de que la conexión esté cerrada antes de intentar abrirla
            End If

            Try
                cn.Open() ' Abre la conexión a la base de datos
                coActualizarRol.ExecuteNonQuery() ' Ejecuta el procedimiento almacenado
                MessageBox.Show("Rol Actualizado Exitosamente", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                ' Muestra un mensaje de error si ocurre una excepción
                MessageBox.Show("No se pudo actualizar el rol." & vbCrLf & "Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub ' Sale de la subrutina si hay un error
            Finally
                cn.Close() ' Siempre cierra la conexión, incluso si hay un error
            End Try

            ' Refresca el DataSet y el ListView para mostrar los cambios
            CrearDataSet()
            LlenarLista()

            ' Restablece el texto del botón y el estado de los controles y botones
            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, True)
            If dsDatos.Tables("Administracion.Rol").Rows.Count > 0 Then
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
        Controles(False, False, False, False, True)
        ' Configura los botones a su estado inicial (según si hay registros)
        If dsDatos.Tables("Administracion.Rol").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' No existen registros
            Botones(True, False, False, False, False)
        End If
        ' Muestra el registro actual (o limpia si no hay)
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        ' Muestra un cuadro de diálogo de confirmación antes de eliminar
        If MessageBox.Show("¿Desea eliminar el Rol con código: " & vbCrLf & Trim(txtCodigo.Text) & "?",
                          "Eliminación de Registros", MessageBoxButtons.OKCancel,
                          MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            Try
                ' Crea un comando para ejecutar el procedimiento almacenado de eliminación
                Dim coRolEliminar As New SqlCommand("Administracion.spRolEliminar", cn)
                coRolEliminar.CommandType = CommandType.StoredProcedure
                ' Agrega el parámetro para el código del rol a eliminar
                coRolEliminar.Parameters.Add(New SqlParameter("@RolCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text

                cn.Open() ' Abre la conexión
                coRolEliminar.ExecuteNonQuery() ' Ejecuta el comando de eliminación
                cn.Close() ' Cierra la conexión

                MessageBox.Show("Registro de Rol eliminado exitosamente", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0 ' Reinicia la posición a 0 para mostrar el primer registro después de la eliminación
                CrearDataSet() ' Vuelve a cargar los datos
                MostrarRegistro() ' Muestra el nuevo primer registro
                LlenarLista() ' Actualiza el ListView
            Catch ex As Exception
                ' Muestra un mensaje de error si la eliminación falla
                MessageBox.Show("Error al eliminar el registro de rol: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                If cn.State <> ConnectionState.Closed Then
                    cn.Close() ' Asegura que la conexión se cierre en caso de error
                End If
            End Try
        End If
    End Sub


    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Reinicia la variable de recuperación de rol
        vRolRecuperado = 0
        ' Crea una nueva instancia del formulario para ver roles eliminados
        Dim fRolEliminado As New frmVerRolEliminado ' Asegúrate de que este formulario exista
        ' Muestra el formulario como un diálogo (modal)
        fRolEliminado.ShowDialog()
        ' Si un rol fue recuperado en el formulario de eliminados
        If vRolRecuperado = 1 Then
            CrearDataSet() ' Vuelve a cargar los datos para incluir el rol recuperado
            LlenarLista() ' Actualiza el ListView
        End If
    End Sub

End Class