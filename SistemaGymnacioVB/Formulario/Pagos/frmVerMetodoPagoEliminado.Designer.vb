<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerMetodoPagoEliminado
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
        Me.lvVerMetodoPagoEliminado = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnRecuperar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lvVerMetodoPagoEliminado
        '
        Me.lvVerMetodoPagoEliminado.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3})
        Me.lvVerMetodoPagoEliminado.FullRowSelect = True
        Me.lvVerMetodoPagoEliminado.HideSelection = False
        Me.lvVerMetodoPagoEliminado.Location = New System.Drawing.Point(12, 37)
        Me.lvVerMetodoPagoEliminado.Name = "lvVerMetodoPagoEliminado"
        Me.lvVerMetodoPagoEliminado.Size = New System.Drawing.Size(407, 195)
        Me.lvVerMetodoPagoEliminado.TabIndex = 47
        Me.lvVerMetodoPagoEliminado.UseCompatibleStateImageBehavior = False
        Me.lvVerMetodoPagoEliminado.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "CODIGO"
        Me.ColumnHeader1.Width = 111
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "NOMBRE"
        Me.ColumnHeader2.Width = 199
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "ESTADO"
        Me.ColumnHeader3.Width = 95
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 12)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(88, 23)
        Me.btnRecuperar.TabIndex = 48
        Me.btnRecuperar.Text = "RECUPERAR"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'frmVerMetodoPagoEliminado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(439, 253)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Controls.Add(Me.lvVerMetodoPagoEliminado)
        Me.Name = "frmVerMetodoPagoEliminado"
        Me.Text = "frmVerMetodoPagoEliminado"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lvVerMetodoPagoEliminado As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents btnRecuperar As Button
End Class
