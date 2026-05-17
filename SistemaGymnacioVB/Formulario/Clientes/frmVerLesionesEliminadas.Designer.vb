<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerLesionesEliminadas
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
        Me.lvLesionesEliminadas = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnRecuperar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lvLesionesEliminadas
        '
        Me.lvLesionesEliminadas.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5, Me.ColumnHeader6})
        Me.lvLesionesEliminadas.FullRowSelect = True
        Me.lvLesionesEliminadas.HideSelection = False
        Me.lvLesionesEliminadas.Location = New System.Drawing.Point(12, 57)
        Me.lvLesionesEliminadas.Name = "lvLesionesEliminadas"
        Me.lvLesionesEliminadas.Size = New System.Drawing.Size(581, 184)
        Me.lvLesionesEliminadas.TabIndex = 32
        Me.lvLesionesEliminadas.UseCompatibleStateImageBehavior = False
        Me.lvLesionesEliminadas.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "CODIGO"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "DESCRIPCIÓN"
        Me.ColumnHeader2.Width = 112
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "FECHA"
        Me.ColumnHeader3.Width = 104
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "GRAVEDAD"
        Me.ColumnHeader4.Width = 88
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "ESTADO"
        Me.ColumnHeader5.Width = 80
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Text = "CODIGO CLIENTE"
        Me.ColumnHeader6.Width = 126
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 12)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(90, 29)
        Me.btnRecuperar.TabIndex = 33
        Me.btnRecuperar.Text = "RECUPERAR"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'frmVerLesionesEliminadas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(605, 259)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Controls.Add(Me.lvLesionesEliminadas)
        Me.Name = "frmVerLesionesEliminadas"
        Me.Text = "frmVerLesionesEliminadas"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lvLesionesEliminadas As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents btnRecuperar As Button
End Class
