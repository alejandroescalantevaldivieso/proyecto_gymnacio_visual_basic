<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAsignarPermisos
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
        Me.clbCliente = New System.Windows.Forms.CheckedListBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.clbPlanMembresia = New System.Windows.Forms.CheckedListBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.clbPago = New System.Windows.Forms.CheckedListBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.clbPersonal = New System.Windows.Forms.CheckedListBox()
        Me.cbxRol = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnAsignar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'clbCliente
        '
        Me.clbCliente.FormattingEnabled = True
        Me.clbCliente.Items.AddRange(New Object() {"Registrar Cliente", "Gestionar Datos Fisicos", "Registrar Lesiones", "Tipo de Objetivos", "Objetivos del Cliente", "Progreso del Cliente", "Historial de Rutinas", "Historial Registro Cliente"})
        Me.clbCliente.Location = New System.Drawing.Point(16, 53)
        Me.clbCliente.Margin = New System.Windows.Forms.Padding(4)
        Me.clbCliente.Name = "clbCliente"
        Me.clbCliente.Size = New System.Drawing.Size(189, 157)
        Me.clbCliente.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 33)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "CLIENTES"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(211, 33)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(164, 16)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "PLANES Y MEMBRESIAS"
        '
        'clbPlanMembresia
        '
        Me.clbPlanMembresia.FormattingEnabled = True
        Me.clbPlanMembresia.Items.AddRange(New Object() {"Gestionar Planes", "Crear Membresias", "Gestionar Contratos", "Contrato Plan", "Contrato Membresia", "Registro de Asistencia"})
        Me.clbPlanMembresia.Location = New System.Drawing.Point(215, 53)
        Me.clbPlanMembresia.Margin = New System.Windows.Forms.Padding(4)
        Me.clbPlanMembresia.Name = "clbPlanMembresia"
        Me.clbPlanMembresia.Size = New System.Drawing.Size(191, 157)
        Me.clbPlanMembresia.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(411, 33)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(54, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "PAGOS"
        '
        'clbPago
        '
        Me.clbPago.FormattingEnabled = True
        Me.clbPago.Items.AddRange(New Object() {"Metodo Pago", "Pago C ontrato Plan", "Pago Contrato Membresia", "Historial de Pagos"})
        Me.clbPago.Location = New System.Drawing.Point(415, 53)
        Me.clbPago.Margin = New System.Windows.Forms.Padding(4)
        Me.clbPago.Name = "clbPago"
        Me.clbPago.Size = New System.Drawing.Size(168, 157)
        Me.clbPago.TabIndex = 4
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(588, 33)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 16)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "PERSONAL"
        '
        'clbPersonal
        '
        Me.clbPersonal.FormattingEnabled = True
        Me.clbPersonal.Items.AddRange(New Object() {"Gestionar Roles", "Registrar Empleado", "Crear Usuario", "Historial de Usuarios"})
        Me.clbPersonal.Location = New System.Drawing.Point(592, 53)
        Me.clbPersonal.Margin = New System.Windows.Forms.Padding(4)
        Me.clbPersonal.Name = "clbPersonal"
        Me.clbPersonal.Size = New System.Drawing.Size(168, 157)
        Me.clbPersonal.TabIndex = 6
        '
        'cbxRol
        '
        Me.cbxRol.FormattingEnabled = True
        Me.cbxRol.Location = New System.Drawing.Point(67, 252)
        Me.cbxRol.Margin = New System.Windows.Forms.Padding(4)
        Me.cbxRol.Name = "cbxRol"
        Me.cbxRol.Size = New System.Drawing.Size(247, 24)
        Me.cbxRol.TabIndex = 8
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(16, 256)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(37, 16)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "ROL:"
        '
        'btnAsignar
        '
        Me.btnAsignar.Location = New System.Drawing.Point(347, 250)
        Me.btnAsignar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnAsignar.Name = "btnAsignar"
        Me.btnAsignar.Size = New System.Drawing.Size(100, 28)
        Me.btnAsignar.TabIndex = 10
        Me.btnAsignar.Text = "ASIGNAR"
        Me.btnAsignar.UseVisualStyleBackColor = True
        '
        'frmAsignarPermisos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(777, 561)
        Me.Controls.Add(Me.btnAsignar)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cbxRol)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.clbPersonal)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.clbPago)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.clbPlanMembresia)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.clbCliente)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmAsignarPermisos"
        Me.Text = "frmAsignarPermisos"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents clbCliente As CheckedListBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents clbPlanMembresia As CheckedListBox
    Friend WithEvents Label3 As Label
    Friend WithEvents clbPago As CheckedListBox
    Friend WithEvents Label4 As Label
    Friend WithEvents clbPersonal As CheckedListBox
    Friend WithEvents cbxRol As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents btnAsignar As Button
End Class
