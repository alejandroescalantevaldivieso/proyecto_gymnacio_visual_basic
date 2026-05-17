<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerPagoContratoMembresiaEliminado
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
        Me.lvVerPagoContratoMembresiaEliminado = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader5 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader6 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.btnRecuperar = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lvVerPagoContratoMembresiaEliminado
        '
        Me.lvVerPagoContratoMembresiaEliminado.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader5, Me.ColumnHeader6})
        Me.lvVerPagoContratoMembresiaEliminado.FullRowSelect = True
        Me.lvVerPagoContratoMembresiaEliminado.HideSelection = False
        Me.lvVerPagoContratoMembresiaEliminado.Location = New System.Drawing.Point(12, 47)
        Me.lvVerPagoContratoMembresiaEliminado.Name = "lvVerPagoContratoMembresiaEliminado"
        Me.lvVerPagoContratoMembresiaEliminado.Size = New System.Drawing.Size(520, 195)
        Me.lvVerPagoContratoMembresiaEliminado.TabIndex = 63
        Me.lvVerPagoContratoMembresiaEliminado.UseCompatibleStateImageBehavior = False
        Me.lvVerPagoContratoMembresiaEliminado.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "CODIGO"
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "FECHA"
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
        Me.ColumnHeader5.Text = "CODIGO CONTRATO MEMBRESIA"
        Me.ColumnHeader5.Width = 191
        '
        'ColumnHeader6
        '
        Me.ColumnHeader6.Text = "CODIGO METODO PAGO"
        Me.ColumnHeader6.Width = 166
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 18)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(88, 23)
        Me.btnRecuperar.TabIndex = 64
        Me.btnRecuperar.Text = "RECUPERAR"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'frmVerPagoContratoMembresiaEliminado
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(557, 265)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Controls.Add(Me.lvVerPagoContratoMembresiaEliminado)
        Me.Name = "frmVerPagoContratoMembresiaEliminado"
        Me.Text = "frmVerPagoContratoMembresiaEliminado"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lvVerPagoContratoMembresiaEliminado As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader5 As ColumnHeader
    Friend WithEvents ColumnHeader6 As ColumnHeader
    Friend WithEvents btnRecuperar As Button
End Class
