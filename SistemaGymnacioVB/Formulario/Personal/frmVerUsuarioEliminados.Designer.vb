<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerUsuarioEliminados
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
        Me.btnRecuperar = New System.Windows.Forms.Button()
        Me.lvUsuarioEliminado = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.SuspendLayout()
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 18)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(75, 23)
        Me.btnRecuperar.TabIndex = 56
        Me.btnRecuperar.Text = "RECUPERAR"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'lvUsuarioEliminado
        '
        Me.lvUsuarioEliminado.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5})
        Me.lvUsuarioEliminado.FullRowSelect = True
        Me.lvUsuarioEliminado.HideSelection = False
        Me.lvUsuarioEliminado.Location = New System.Drawing.Point(12, 61)
        Me.lvUsuarioEliminado.Name = "lvUsuarioEliminado"
        Me.lvUsuarioEliminado.Size = New System.Drawing.Size(522, 195)
        Me.lvUsuarioEliminado.TabIndex = 57
        Me.lvUsuarioEliminado.UseCompatibleStateImageBehavior = False
        Me.lvUsuarioEliminado.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Codigo"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Nombre"
        Me.ColumnHeader2.Width = 75
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Contraseña"
        Me.ColumnHeader3.Width = 193
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "Estado"
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "Codigo Empleado"
        Me.ColumnHeader5.Width = 132
        '
        'frmVerUsuarioEliminados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(547, 278)
        Me.Controls.Add(Me.lvUsuarioEliminado)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Name = "frmVerUsuarioEliminados"
        Me.Text = "frmVerUsuarioEliminados"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnRecuperar As Button
    Friend WithEvents lvUsuarioEliminado As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
End Class
