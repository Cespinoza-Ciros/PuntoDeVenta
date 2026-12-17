<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Vendedores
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
        Me.GrupoVendedores = New System.Windows.Forms.GroupBox()
        Me.LblCodVendedor = New System.Windows.Forms.Label()
        Me.LblVendedor = New System.Windows.Forms.Label()
        Me.SuspendLayout
        '
        'GrupoVendedores
        '
        Me.GrupoVendedores.Location = New System.Drawing.Point(12, 12)
        Me.GrupoVendedores.Name = "GrupoVendedores"
        Me.GrupoVendedores.Size = New System.Drawing.Size(761, 293)
        Me.GrupoVendedores.TabIndex = 0
        Me.GrupoVendedores.TabStop = false
        Me.GrupoVendedores.Text = "SELECCIONE VENDEDOR"
        '
        'LblCodVendedor
        '
        Me.LblCodVendedor.AutoSize = true
        Me.LblCodVendedor.Location = New System.Drawing.Point(47, 319)
        Me.LblCodVendedor.Name = "LblCodVendedor"
        Me.LblCodVendedor.Size = New System.Drawing.Size(39, 13)
        Me.LblCodVendedor.TabIndex = 1
        Me.LblCodVendedor.Text = "Label1"
        Me.LblCodVendedor.Visible = false
        '
        'LblVendedor
        '
        Me.LblVendedor.AutoSize = true
        Me.LblVendedor.Location = New System.Drawing.Point(205, 319)
        Me.LblVendedor.Name = "LblVendedor"
        Me.LblVendedor.Size = New System.Drawing.Size(39, 13)
        Me.LblVendedor.TabIndex = 2
        Me.LblVendedor.Text = "Label2"
        Me.LblVendedor.Visible = false
        '
        'Vendedores
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(780, 316)
        Me.Controls.Add(Me.LblVendedor)
        Me.Controls.Add(Me.LblCodVendedor)
        Me.Controls.Add(Me.GrupoVendedores)
        Me.Name = "Vendedores"
        Me.Text = "Vendedores"
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents GrupoVendedores As GroupBox
    Friend WithEvents LblCodVendedor As Label
    Friend WithEvents LblVendedor As Label
End Class
