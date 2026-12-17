<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AgregarIngredientes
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
        Me.TxtCantidad = New System.Windows.Forms.NumericUpDown()
        Me.LblCodArti = New System.Windows.Forms.Label()
        Me.LblDescripcion = New System.Windows.Forms.Label()
        Me.LblTipoMed = New System.Windows.Forms.Label()
        Me.BtnEditar = New System.Windows.Forms.Button()
        CType(Me.TxtCantidad,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'TxtCantidad
        '
        Me.TxtCantidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtCantidad.Location = New System.Drawing.Point(12, 98)
        Me.TxtCantidad.Maximum = New Decimal(New Integer() {10000, 0, 0, 0})
        Me.TxtCantidad.Name = "TxtCantidad"
        Me.TxtCantidad.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.TxtCantidad.Size = New System.Drawing.Size(104, 30)
        Me.TxtCantidad.TabIndex = 0
        Me.TxtCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LblCodArti
        '
        Me.LblCodArti.AutoSize = true
        Me.LblCodArti.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblCodArti.Location = New System.Drawing.Point(12, 18)
        Me.LblCodArti.Name = "LblCodArti"
        Me.LblCodArti.Size = New System.Drawing.Size(71, 25)
        Me.LblCodArti.TabIndex = 1
        Me.LblCodArti.Text = "Label1"
        '
        'LblDescripcion
        '
        Me.LblDescripcion.AutoSize = true
        Me.LblDescripcion.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblDescripcion.Location = New System.Drawing.Point(12, 52)
        Me.LblDescripcion.Name = "LblDescripcion"
        Me.LblDescripcion.Size = New System.Drawing.Size(71, 25)
        Me.LblDescripcion.TabIndex = 2
        Me.LblDescripcion.Text = "Label2"
        '
        'LblTipoMed
        '
        Me.LblTipoMed.AutoSize = true
        Me.LblTipoMed.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTipoMed.Location = New System.Drawing.Point(122, 100)
        Me.LblTipoMed.Name = "LblTipoMed"
        Me.LblTipoMed.Size = New System.Drawing.Size(40, 25)
        Me.LblTipoMed.TabIndex = 3
        Me.LblTipoMed.Text = "GR"
        '
        'BtnEditar
        '
        Me.BtnEditar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnEditar.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnEditar.Location = New System.Drawing.Point(31, 134)
        Me.BtnEditar.Name = "BtnEditar"
        Me.BtnEditar.Size = New System.Drawing.Size(109, 40)
        Me.BtnEditar.TabIndex = 37
        Me.BtnEditar.Text = "Agregar"
        Me.BtnEditar.UseVisualStyleBackColor = true
        '
        'AgregarIngredientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(174, 178)
        Me.Controls.Add(Me.BtnEditar)
        Me.Controls.Add(Me.LblTipoMed)
        Me.Controls.Add(Me.LblDescripcion)
        Me.Controls.Add(Me.LblCodArti)
        Me.Controls.Add(Me.TxtCantidad)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "AgregarIngredientes"
        Me.Text = "Agregar Ingredientes"
        CType(Me.TxtCantidad,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents TxtCantidad As NumericUpDown
    Friend WithEvents LblCodArti As Label
    Friend WithEvents LblDescripcion As Label
    Friend WithEvents LblTipoMed As Label
    Friend WithEvents BtnEditar As Button
End Class
