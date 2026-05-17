Imports System.Data
Imports System.Data.SqlClient

Public Class frmGestionarDatosFisicos

    ' Variables que usaremos
    Dim cn As SqlConnection
    Dim daDatoFisico As SqlDataAdapter
    Dim daCliente As SqlDataAdapter
    Dim dsDatos As DataSet
    Dim vPosicion As Integer = 0

    Private Sub frmGestionarDatosFisicos_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Me.CenterToScreen()
        CrearDataSet()  ' Extrae los datos para el formulario
        MostrarRegistro()
        LlenarLista()
        MostrarRegistrosEnCbxCliente()  ' Llenar combobox de clientes
    End Sub

    Private Sub CrearDataSet()
        cn = New SqlConnection(cCadenaBdGym)
        dsDatos = New DataSet
        daDatoFisico = New SqlDataAdapter("Administracion.spDatoFisicoListarActivos", cn)
        daDatoFisico.Fill(dsDatos, "Administracion.DatoFisico")

        ' Llenar datos de clientes para el combobox
        daCliente = New SqlDataAdapter("Administracion.spClienteListarActivos", cn)
        daCliente.Fill(dsDatos, "Cliente")

        Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, True)
        If dsDatos.Tables("Administracion.DatoFisico").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' no existen registros
            Botones(True, False, False, False, False)
        End If
    End Sub

    Private Sub MostrarRegistro()
        ' Mostrar el registro si existen
        If dsDatos.Tables("Administracion.DatoFisico").Rows.Count > 0 Then
            ' Mostrar los datos del primer registro en las cajas texto
            txtCodigo.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoCodigo").ToString
            txtPeso.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoPeso").ToString
            txtAltura.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoAltura").ToString
            txtImc.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoImc").ToString
            txtCintura.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoCintura").ToString
            txtCadera.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoCadera").ToString
            txtPecho.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoPecho").ToString
            txtBicep.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoBicep").ToString
            txtTricep.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoTricep").ToString
            txtMuslo.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoMuslo").ToString
            txtPantorrilla.Text = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoPantorilla").ToString
            cbxEstado.SelectedItem = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoEstado").ToString

            ' Seleccionar el cliente correspondiente en el combobox
            Dim codigoCliente As String = dsDatos.Tables("Administracion.DatoFisico").Rows(vPosicion).Item("DatoFisicoClienteCodigo").ToString
            For i As Integer = 0 To cbxCliente.Items.Count - 1
                If cbxCliente.Items(i).ToString.StartsWith(codigoCliente & " - ") Then
                    cbxCliente.SelectedIndex = i
                    Exit For
                End If
            Next
        Else
            ' Si no hay registros, limpiar los controles
            txtCodigo.Clear()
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
        lvGestionarDatosFisicos.Items.Clear()
        For i As Integer = 0 To dsDatos.Tables("Administracion.DatoFisico").Rows.Count - 1
            lvGestionarDatosFisicos.Items.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoCodigo").ToString)
            lvGestionarDatosFisicos.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoPeso").ToString)
            lvGestionarDatosFisicos.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoAltura").ToString)
            lvGestionarDatosFisicos.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoImc").ToString)
            lvGestionarDatosFisicos.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoEstado").ToString)
            lvGestionarDatosFisicos.Items(i).SubItems.Add(dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoClienteCodigo").ToString)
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

    Private Sub Controles(Codigo As Boolean, Peso As Boolean, Altura As Boolean, IMC As Boolean,
                          Cintura As Boolean, Cadera As Boolean, Pecho As Boolean, Bicep As Boolean,
                          Tricep As Boolean, Muslo As Boolean, Pantorilla As Boolean,
                          Estado As Boolean, Cliente As Boolean, Vista As Boolean)
        txtCodigo.Enabled = Codigo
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
        lvGestionarDatosFisicos.Enabled = Vista
    End Sub

    Private Sub Botones(Agregar As Boolean, Actualizar As Boolean,
                        Cancelar As Boolean, Eliminar As Boolean, Buscar As Boolean)
        btnAgregar.Enabled = Agregar
        btnActualizar.Enabled = Actualizar
        btnCancelar.Enabled = Cancelar
        btnEliminar.Enabled = Eliminar
        btnBuscar.Enabled = Buscar
    End Sub

    Private Sub lvGestionarDatosFisicos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lvGestionarDatosFisicos.SelectedIndexChanged
        If lvGestionarDatosFisicos.SelectedItems.Count = 0 Then
            Exit Sub
        End If
        For i As Integer = 0 To dsDatos.Tables("Administracion.DatoFisico").Rows.Count - 1
            If lvGestionarDatosFisicos.SelectedItems(0).Text = dsDatos.Tables("Administracion.DatoFisico").Rows(i).Item("DatoFisicoCodigo").ToString Then
                vPosicion = i
                Exit For
            End If
        Next
        MostrarRegistro()
    End Sub

    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If btnAgregar.Text = "AGREGAR" Then
            btnAgregar.Text = "GUARDAR"
            Controles(True, True, True, False, True, True, True, True, True, True, True, True, True, False)
            Botones(True, False, True, False, False)
            txtCodigo.Clear() : txtPeso.Clear() : txtAltura.Clear() : txtImc.Clear()
            txtCintura.Clear() : txtCadera.Clear() : txtPecho.Clear() : txtBicep.Clear()
            txtTricep.Clear() : txtMuslo.Clear() : txtPantorrilla.Clear()
            cbxEstado.SelectedIndex = 0
            cbxCliente.SelectedIndex = -1

        Else ' guardar el registro nuevo

#Region "CONSISTENCIA DE DATOS"
            ' Consistencia a los datos

            ' 1. Validar Código (obligatorio, exactamente 7 caracteres)
            If Len(Trim(txtCodigo.Text)) = 0 Or Len(Trim(txtCodigo.Text)) <> 7 Then
                MessageBox.Show("El código debe tener exactamente 7 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtCodigo.Focus()
                Exit Sub
            End If

            ' 2. Validar Peso (obligatorio, numérico, mayor a 0)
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

            ' 3. Validar Altura (obligatorio, numérico, mayor a 0)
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

            ' 4. Validar medidas corporales (numéricas y >= 0)
            Dim medidas() As TextBox = {txtCintura, txtCadera, txtPecho, txtBicep, txtTricep, txtMuslo, txtPantorrilla}
            Dim nombresMedidas() As String = {"Cintura", "Cadera", "Pecho", "Bícep", "Trícep", "Muslo", "Pantorilla"}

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

            ' 7. Validar que el código del cliente tenga 8 caracteres
            Dim codigoClienteValidacion As String = cbxCliente.Text.Split("-"c)(0).Trim()
            If Len(codigoClienteValidacion) <> 8 Then
                MessageBox.Show("El código del cliente debe tener exactamente 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cbxCliente.Focus()
                Exit Sub
            End If
#End Region

            ' Consumir el procedimiento almacenado: Administracion.spDatoFisicoInsertar
            ' 1. Crear un comando: texto, conexion, tipo(StoreProcedure)
            Dim coRegistrarDatoFisico As New SqlCommand("Administracion.spDatoFisicoInsertar", cn)
            coRegistrarDatoFisico.CommandType = CommandType.StoredProcedure

            ' 2. Parametros : Nombre, tipo de datos, tamaño (texto), direccion , valor(input)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoPeso", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPeso.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoAltura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtAltura.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoImc", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtImc.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoCintura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCintura.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoCadera", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCadera.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoPecho", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPecho.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoBicep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtBicep.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoTricep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtTricep.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoMuslo", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtMuslo.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoPantorilla", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPantorrilla.Text)
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coRegistrarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexion, ejecutar el comando , cerrar la conexion, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close()
            End If

            Try
                cn.Open()
                coRegistrarDatoFisico.ExecuteNonQuery()
                MessageBox.Show("Datos Físicos Guardados", "Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("No se guardaron los datos físicos" & vbCrLf & " verifique si hay duplicidad de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            Finally
                cn.Close()
            End Try

            CrearDataSet()
            LlenarLista()

            btnAgregar.Text = "AGREGAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.DatoFisico").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else ' no existen registros
                Botones(True, False, False, False, False)
            End If

        End If
    End Sub

    Private Sub btnCancelar_Click(sender As Object, e As EventArgs) Handles btnCancelar.Click
        btnAgregar.Text = "AGREGAR"
        btnActualizar.Text = "ACTUALIZAR"
        Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, True)
        If dsDatos.Tables("Administracion.DatoFisico").Rows.Count > 0 Then
            Botones(True, True, False, True, True)
        Else ' no existen registros
            Botones(True, False, False, False, False)
        End If
        MostrarRegistro()
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If MessageBox.Show("¿Desea eliminar los Datos Físicos del Cliente: " & vbCrLf & Trim(cbxCliente.Text) & "?",
                           "Eliminacion de registros", MessageBoxButtons.OKCancel,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.OK Then
            ' comando
            Dim coDatoFisicoEliminar As New SqlCommand("Administracion.spDatoFisicoEliminar", cn)
            coDatoFisicoEliminar.CommandType = CommandType.StoredProcedure
            ' parametro
            coDatoFisicoEliminar.Parameters.Add(New SqlParameter("@DatoFisicoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            ' ejecutar
            Try
                cn.Open()
                coDatoFisicoEliminar.ExecuteNonQuery()
                MessageBox.Show("Registro eliminado", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Information)
                vPosicion = 0
                CrearDataSet()
                MostrarRegistro()
                LlenarLista()
            Catch ex As Exception
                MessageBox.Show("Error al eliminar el registro: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                cn.Close()
            End Try
        End If
    End Sub

    Private Sub btnEliminados_Click(sender As Object, e As EventArgs) Handles btnEliminados.Click
        ' Mostrar formulario de datos físicos eliminados para recuperación
        vDatoFisicoRecuperado = 0
        Dim fDatoFisicoEliminado As New frmVerDatosFisicosEliminados
        fDatoFisicoEliminado.ShowDialog()
        If vDatoFisicoRecuperado = 1 Then
            CrearDataSet()
            LlenarLista()
        End If
    End Sub

    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnActualizar.Click
        If btnActualizar.Text = "ACTUALIZAR" Then
            btnActualizar.Text = "GUARDAR"
            Controles(False, True, True, False, True, True, True, True, True, True, True, False, True, False) ' Habilitar todo excepto código e IMC
            Botones(False, True, True, False, False)

        Else ' guardar el registro actualizado

#Region "CONSISTENCIA DE DATOS"
            ' Misma validación que en agregar (sin validar código ya que no se puede cambiar)
            ' 2. Validar Peso (obligatorio, numérico, mayor a 0)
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

            ' 3. Validar Altura (obligatorio, numérico, mayor a 0)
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

            ' 4. Validar medidas corporales (numéricas y >= 0)
            Dim medidas() As TextBox = {txtCintura, txtCadera, txtPecho, txtBicep, txtTricep, txtMuslo, txtPantorrilla}
            Dim nombresMedidas() As String = {"Cintura", "Cadera", "Pecho", "Bícep", "Trícep", "Muslo", "Pantorilla"}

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

            ' 6. Validar Cliente (obligatorio)
            If cbxCliente.SelectedIndex = -1 OrElse String.IsNullOrEmpty(cbxCliente.Text) Then
                MessageBox.Show("Debe seleccionar un cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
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

            ' Consumir el procedimiento almacenado: Administracion.spDatoFisicoActualizar
            ' 1. Crear un comando: texto, conexion, tipo(StoreProcedure)
            Dim coActualizarDatoFisico As New SqlCommand("Administracion.spDatoFisicoActualizar", cn)
            coActualizarDatoFisico.CommandType = CommandType.StoredProcedure

            ' 2. Parametros : Nombre, tipo de datos, tamaño (texto), direccion , valor(input)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoCodigo", SqlDbType.NChar, 7, ParameterDirection.Input)).Value = txtCodigo.Text
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoPeso", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPeso.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoAltura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtAltura.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoImc", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtImc.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoCintura", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCintura.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoCadera", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtCadera.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoPecho", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPecho.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoBicep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtBicep.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoTricep", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtTricep.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoMuslo", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtMuslo.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoPantorilla", SqlDbType.Decimal, ParameterDirection.Input)).Value = Convert.ToDecimal(txtPantorrilla.Text)
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoEstado", SqlDbType.Char, 1, ParameterDirection.Input)).Value = cbxEstado.Text
            ' Extraer solo el código del cliente (antes del guión)
            Dim codigoCliente As String = cbxCliente.Text.Split("-"c)(0).Trim()
            coActualizarDatoFisico.Parameters.Add(New SqlParameter("@DatoFisicoClienteCodigo", SqlDbType.NChar, 8, ParameterDirection.Input)).Value = codigoCliente

            ' 3. Abrir conexion, ejecutar el comando , cerrar la conexion, actualizar el formulario
            If cn.State <> ConnectionState.Closed Then
                cn.Close()
            End If

            Try
                cn.Open()
                coActualizarDatoFisico.ExecuteNonQuery()
                MessageBox.Show("Datos Físicos Actualizados", "Actualizar", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show("No se actualizaron los datos físicos" & vbCrLf & " verifique si hay duplicidad de datos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            Finally
                cn.Close()
            End Try

            CrearDataSet()
            LlenarLista()

            btnActualizar.Text = "ACTUALIZAR"
            Controles(False, False, False, False, False, False, False, False, False, False, False, False, False, True)
            If dsDatos.Tables("Administracion.DatoFisico").Rows.Count > 0 Then
                Botones(True, True, False, True, True)
            Else ' no existen registros
                Botones(True, False, False, False, False)
            End If

        End If
    End Sub

End Class