<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmVerDatosFisicosEliminados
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
        Me.lvDatosFisicosEliminados = New System.Windows.Forms.ListView()
        Me.ColumnHeader1 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader2 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader3 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader4 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader12 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.ColumnHeader13 = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.SuspendLayout()
        '
        'btnRecuperar
        '
        Me.btnRecuperar.Location = New System.Drawing.Point(12, 29)
        Me.btnRecuperar.Name = "btnRecuperar"
        Me.btnRecuperar.Size = New System.Drawing.Size(75, 23)
        Me.btnRecuperar.TabIndex = 25
        Me.btnRecuperar.Text = "Recuperar"
        Me.btnRecuperar.UseVisualStyleBackColor = True
        '
        'lvDatosFisicosEliminados
        '
        Me.lvDatosFisicosEliminados.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lvDatosFisicosEliminados.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.ColumnHeader1, Me.ColumnHeader2, Me.ColumnHeader3, Me.ColumnHeader4, Me.ColumnHeader12, Me.ColumnHeader13})
        Me.lvDatosFisicosEliminados.FullRowSelect = True
        Me.lvDatosFisicosEliminados.HideSelection = False
        Me.lvDatosFisicosEliminados.Location = New System.Drawing.Point(12, 70)
        Me.lvDatosFisicosEliminados.Name = "lvDatosFisicosEliminados"
        Me.lvDatosFisicosEliminados.Size = New System.Drawing.Size(536, 201)
        Me.lvDatosFisicosEliminados.TabIndex = 28
        Me.lvDatosFisicosEliminados.UseCompatibleStateImageBehavior = False
        Me.lvDatosFisicosEliminados.View = System.Windows.Forms.View.Details
        '
        'ColumnHeader1
        '
        Me.ColumnHeader1.Text = "Codigo"
        Me.ColumnHeader1.Width = 94
        '
        'ColumnHeader2
        '
        Me.ColumnHeader2.Text = "Peso"
        '
        'ColumnHeader3
        '
        Me.ColumnHeader3.Text = "Altura"
        '
        'ColumnHeader4
        '
        Me.ColumnHeader4.Text = "Imc"
        '
        'ColumnHeader12
        '
        Me.ColumnHeader12.Text = "Estado"
        Me.ColumnHeader12.Width = 118
        '
        'ColumnHeader13
        '
        Me.ColumnHeader13.Text = "Cliente Codigo"
        Me.ColumnHeader13.Width = 136
        '
        'frmVerDatosFisicosEliminados
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(566, 306)
        Me.Controls.Add(Me.lvDatosFisicosEliminados)
        Me.Controls.Add(Me.btnRecuperar)
        Me.Name = "frmVerDatosFisicosEliminados"
        Me.Text = "frmVerDatosFisicosEliminados"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnRecuperar As Button
    Friend WithEvents lvDatosFisicosEliminados As ListView
    Friend WithEvents ColumnHeader1 As ColumnHeader
    Friend WithEvents ColumnHeader2 As ColumnHeader
    Friend WithEvents ColumnHeader3 As ColumnHeader
    Friend WithEvents ColumnHeader4 As ColumnHeader
    Friend WithEvents ColumnHeader12 As ColumnHeader
    Friend WithEvents ColumnHeader13 As ColumnHeader
End Class
