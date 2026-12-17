<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InformeRecaudacion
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
        Me.LblTitulo = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtTotalVentas = New System.Windows.Forms.TextBox()
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'LblTitulo
        '
        Me.LblTitulo.AutoSize = true
        Me.LblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTitulo.Location = New System.Drawing.Point(286, 9)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(179, 17)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Informe de Cierre de Turno"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TxtTotalVentas)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(13, 38)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(763, 100)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(25, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(67, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total Ventas"
        '
        'TxtTotalVentas
        '
        Me.TxtTotalVentas.Location = New System.Drawing.Point(110, 17)
        Me.TxtTotalVentas.Name = "TxtTotalVentas"
        Me.TxtTotalVentas.Size = New System.Drawing.Size(147, 20)
        Me.TxtTotalVentas.TabIndex = 1
        '
        'InformeRecaudacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.LblTitulo)
        Me.Name = "InformeRecaudacion"
        Me.Text = "Informe de Recaudación"
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents LblTitulo As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TxtTotalVentas As TextBox
    Friend WithEvents Label1 As Label
End Class
