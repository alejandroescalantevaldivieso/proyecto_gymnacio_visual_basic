<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerPagoContratoPlanEliminado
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
        Me.lvVerPagoContratoPlanEliminado = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnRecuperar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lvVerPagoContratoPlanEliminado
        '
        Me.lvVerPagoContratoPlanEliminado.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5, Me.ColumnHeader6})
        Me.lvVerPagoContratoPlanEliminado.FullRowSelect = True
        Me.lvVerPagoContratoPlanEliminado.HideSelection = False
        Me.lvVerPagoContratoPlanEliminado.Location = New System.Drawing.Point(12, 43)
        Me.lvVerPagoContratoPlanEliminado.Name = "lvVerPagoContratoPlanEliminado"
        Me.lvVerPagoContratoPlanEliminado.Size = New System.Drawing.Size(542, 195)
        Me.lvVerPagoContratoPlanEliminado.TabIndex = 55
        Me.lvVerPagoContratoPlanEliminado.UseCompatibleStateImageBehavior = False
        Me.lvVerPagoContratoPlanEliminado.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "CODIGO"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "FECHA"
        Me.ColumnHeader2.Width = 68
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "MONTO"
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "ESTADO"
        '
        'ColumnHeader5
        '
        Me.ColumnHeader5.Text = "CODIGO CONTRATO PLAN"
        Me.ColumnHeader5.Width = 155
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Text = "CODIGO METODO PAGO"
        Me.ColumnHeader6.Width = 144
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 14)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(88, 23)
        Me.btnRecuperar.TabIndex = 56
        Me.btnRecuperar.Text = "RECUPERAR"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'frmVerPagoContratoPlanEliminado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(566, 257)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Controls.Add(Me.lvVerPagoContratoPlanEliminado)
        Me.Name = "frmVerPagoContratoPlanEliminado"
        Me.Text = "frmVerPagoContratoPlanEliminado"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lvVerPagoContratoPlanEliminado As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents btnRecuperar As Button
End Class
