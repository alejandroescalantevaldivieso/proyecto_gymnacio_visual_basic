<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerContratoPlanEliminado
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
        Me.lvVerContratoPlanEliminado = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnRecuperar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lvVerContratoPlanEliminado
        '
        Me.lvVerContratoPlanEliminado.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5})
        Me.lvVerContratoPlanEliminado.HideSelection = False
        Me.lvVerContratoPlanEliminado.Location = New System.Drawing.Point(12, 52)
        Me.lvVerContratoPlanEliminado.Name = "lvVerContratoPlanEliminado"
        Me.lvVerContratoPlanEliminado.Size = New System.Drawing.Size(543, 142)
        Me.lvVerContratoPlanEliminado.TabIndex = 60
        Me.lvVerContratoPlanEliminado.UseCompatibleStateImageBehavior = False
        Me.lvVerContratoPlanEliminado.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "CODIGO"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "ESTADO"
        Me.ColumnHeader2.Width = 86
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "CODIGO CONTRATO"
        Me.ColumnHeader3.Width = 149
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "CODIGO PLANES"
        Me.ColumnHeader4.Width = 119
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "CODIGO CLIENTE"
        Me.ColumnHeader5.Width = 123
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 12)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(100, 34)
        Me.btnRecuperar.TabIndex = 61
        Me.btnRecuperar.Text = "RECUPERAR"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'frmVerContratoPlanEliminado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(567, 210)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Controls.Add(Me.lvVerContratoPlanEliminado)
        Me.Name = "frmVerContratoPlanEliminado"
        Me.Text = "frmVerContratoPlanEliminado"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lvVerContratoPlanEliminado As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents btnRecuperar As Button
End Class
