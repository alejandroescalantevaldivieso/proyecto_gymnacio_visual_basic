<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHistorialUsuarios
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lvHistorialUsuarios = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.checkFecha = New System.Windows.Forms.CheckBox()
        Me.checkUsuario = New System.Windows.Forms.CheckBox()
        Me.dtpFechaUno = New System.Windows.Forms.DateTimePicker()
        Me.btnFiltrar = New System.Windows.Forms.Button()
        Me.btnCancelar = New System.Windows.Forms.Button()
        Me.txtUsuario = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lvHistorialUsuarios
        '
        Me.lvHistorialUsuarios.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2})
        Me.lvHistorialUsuarios.FullRowSelect = True
        Me.lvHistorialUsuarios.HideSelection = False
        Me.lvHistorialUsuarios.Location = New System.Drawing.Point(12, 90)
        Me.lvHistorialUsuarios.Name = "lvHistorialUsuarios"
        Me.lvHistorialUsuarios.Size = New System.Drawing.Size(420, 293)
        Me.lvHistorialUsuarios.TabIndex = 13
        Me.lvHistorialUsuarios.UseCompatibleStateImageBehavior = False
        Me.lvHistorialUsuarios.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "FECHA"
        Me.ColumnHeader1.Width = 165
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "CODIGO USUARIO"
        Me.ColumnHeader2.Width = 206
        '
        'checkFecha
        '
        Me.checkFecha.AutoSize = True
        Me.checkFecha.Location = New System.Drawing.Point(12, 16)
        Me.checkFecha.Name = "checkFecha"
        Me.checkFecha.Size = New System.Drawing.Size(56, 17)
        Me.checkFecha.TabIndex = 14
        Me.checkFecha.Text = "Fecha"
        Me.checkFecha.UseVisualStyleBackColor = True
        '
        'checkUsuario
        '
        Me.checkUsuario.AutoSize = True
        Me.checkUsuario.Location = New System.Drawing.Point(12, 58)
        Me.checkUsuario.Name = "checkUsuario"
        Me.checkUsuario.Size = New System.Drawing.Size(62, 17)
        Me.checkUsuario.TabIndex = 15
        Me.checkUsuario.Text = "Usuario"
        Me.checkUsuario.UseVisualStyleBackColor = True
        '
        'dtpFechaUno
        '
        Me.dtpFechaUno.Location = New System.Drawing.Point(109, 14)
        Me.dtpFechaUno.Name = "dtpFechaUno"
        Me.dtpFechaUno.Size = New System.Drawing.Size(211, 20)
        Me.dtpFechaUno.TabIndex = 16
        '
        'btnFiltrar
        '
        Me.btnFiltrar.Location = New System.Drawing.Point(339, 13)
        Me.btnFiltrar.Name = "btnFiltrar"
        Me.btnFiltrar.Size = New System.Drawing.Size(93, 32)
        Me.btnFiltrar.TabIndex = 18
        Me.btnFiltrar.Text = "FILTRAR"
        Me.btnFiltrar.UseVisualStyleBackColor = True
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(339, 48)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(93, 32)
        Me.btnCancelar.TabIndex = 20
        Me.btnCancelar.Text = "CANCELAR"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'txtUsuario
        '
        Me.txtUsuario.Location = New System.Drawing.Point(166, 55)
        Me.txtUsuario.MaxLength = 7
        Me.txtUsuario.Name = "txtUsuario"
        Me.txtUsuario.Size = New System.Drawing.Size(154, 20)
        Me.txtUsuario.TabIndex = 21
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(104, 58)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 13)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "USUARIO:"
        '
        'frmHistorialUsuarios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(447, 393)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtUsuario)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.btnFiltrar)
        Me.Controls.Add(Me.dtpFechaUno)
        Me.Controls.Add(Me.checkUsuario)
        Me.Controls.Add(Me.checkFecha)
        Me.Controls.Add(Me.lvHistorialUsuarios)
        Me.Name = "frmHistorialUsuarios"
        Me.Text = "frmHistorialUsuarios"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lvHistorialUsuarios As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents checkFecha As CheckBox
    Friend WithEvents checkUsuario As CheckBox
    Friend WithEvents dtpFechaUno As DateTimePicker
    Friend WithEvents btnFiltrar As Button
    Friend WithEvents btnCancelar As Button
    Friend WithEvents txtUsuario As TextBox
    Friend WithEvents Label1 As Label
End Class
