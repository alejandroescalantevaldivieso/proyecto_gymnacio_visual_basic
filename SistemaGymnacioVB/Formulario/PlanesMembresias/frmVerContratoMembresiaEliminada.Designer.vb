<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerContratoMembresiaEliminada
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
        Me.lvVerContratoMembresiaEliminada = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnRecuperar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lvVerContratoMembresiaEliminada
        '
        Me.lvVerContratoMembresiaEliminada.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5})
        Me.lvVerContratoMembresiaEliminada.FullRowSelect = True
        Me.lvVerContratoMembresiaEliminada.HideSelection = False
        Me.lvVerContratoMembresiaEliminada.Location = New System.Drawing.Point(12, 56)
        Me.lvVerContratoMembresiaEliminada.Name = "lvVerContratoMembresiaEliminada"
        Me.lvVerContratoMembresiaEliminada.Size = New System.Drawing.Size(543, 142)
        Me.lvVerContratoMembresiaEliminada.TabIndex = 68
        Me.lvVerContratoMembresiaEliminada.UseCompatibleStateImageBehavior = False
        Me.lvVerContratoMembresiaEliminada.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "CODIGO"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "ESTADO"
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "CODIGO CONTRATO"
        Me.ColumnHeader3.Width = 129
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "CODIGO MEMBRESIA"
        Me.ColumnHeader4.Width = 143
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "CODIGO CLIENTE"
        Me.ColumnHeader5.Width = 185
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 27)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(93, 23)
        Me.btnRecuperar.TabIndex = 69
        Me.btnRecuperar.Text = "RECUPERAR"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'frmVerContratoMembresiaEliminada
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(578, 210)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Controls.Add(Me.lvVerContratoMembresiaEliminada)
        Me.Name = "frmVerContratoMembresiaEliminada"
        Me.Text = "frmVerContratoMembresiaEliminada"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lvVerContratoMembresiaEliminada As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents btnRecuperar As Button
End Class
