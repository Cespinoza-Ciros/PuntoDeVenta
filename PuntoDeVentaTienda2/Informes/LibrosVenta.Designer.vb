<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LibrosVenta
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.BtnAceptar = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.LblSuc = New System.Windows.Forms.Label()
        Me.ListBoxSucursales = New System.Windows.Forms.CheckedListBox()
        Me.CheckExenta = New System.Windows.Forms.CheckBox()
        Me.CmbAnio = New System.Windows.Forms.ComboBox()
        Me.LblAnio = New System.Windows.Forms.Label()
        Me.CmbMes = New System.Windows.Forms.ComboBox()
        Me.LblMes = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout
        Me.SuspendLayout
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.BtnAceptar)
        Me.GroupBox1.Controls.Add(Me.BtnCancelar)
        Me.GroupBox1.Controls.Add(Me.LblSuc)
        Me.GroupBox1.Controls.Add(Me.ListBoxSucursales)
        Me.GroupBox1.Controls.Add(Me.CheckExenta)
        Me.GroupBox1.Controls.Add(Me.CmbAnio)
        Me.GroupBox1.Controls.Add(Me.LblAnio)
        Me.GroupBox1.Controls.Add(Me.CmbMes)
        Me.GroupBox1.Controls.Add(Me.LblMes)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(354, 234)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Periodo"
        '
        'BtnAceptar
        '
        Me.BtnAceptar.BackgroundImage = Global.PuntoDeVentaTienda2.My.Resources.Resources.StatusOK
        Me.BtnAceptar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnAceptar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnAceptar.Location = New System.Drawing.Point(30, 202)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(128, 26)
        Me.BtnAceptar.TabIndex = 33
        Me.BtnAceptar.Text = "Aceptar"
        Me.BtnAceptar.UseVisualStyleBackColor = true
        '
        'BtnCancelar
        '
        Me.BtnCancelar.BackgroundImage = Global.PuntoDeVentaTienda2.My.Resources.Resources.StatusError
        Me.BtnCancelar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCancelar.Location = New System.Drawing.Point(190, 202)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(128, 26)
        Me.BtnCancelar.TabIndex = 32
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.UseVisualStyleBackColor = true
        '
        'LblSuc
        '
        Me.LblSuc.AutoSize = true
        Me.LblSuc.Location = New System.Drawing.Point(47, 60)
        Me.LblSuc.Name = "LblSuc"
        Me.LblSuc.Size = New System.Drawing.Size(48, 13)
        Me.LblSuc.TabIndex = 6
        Me.LblSuc.Text = "Sucursal"
        '
        'ListBoxSucursales
        '
        Me.ListBoxSucursales.FormattingEnabled = true
        Me.ListBoxSucursales.Location = New System.Drawing.Point(50, 89)
        Me.ListBoxSucursales.Name = "ListBoxSucursales"
        Me.ListBoxSucursales.Size = New System.Drawing.Size(159, 94)
        Me.ListBoxSucursales.TabIndex = 5
        '
        'CheckExenta
        '
        Me.CheckExenta.AutoSize = true
        Me.CheckExenta.Location = New System.Drawing.Point(289, 89)
        Me.CheckExenta.Name = "CheckExenta"
        Me.CheckExenta.Size = New System.Drawing.Size(59, 17)
        Me.CheckExenta.TabIndex = 4
        Me.CheckExenta.Text = "Exenta"
        Me.CheckExenta.UseVisualStyleBackColor = true
        '
        'CmbAnio
        '
        Me.CmbAnio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbAnio.FormattingEnabled = true
        Me.CmbAnio.Location = New System.Drawing.Point(256, 29)
        Me.CmbAnio.Name = "CmbAnio"
        Me.CmbAnio.Size = New System.Drawing.Size(92, 21)
        Me.CmbAnio.TabIndex = 3
        '
        'LblAnio
        '
        Me.LblAnio.AutoSize = true
        Me.LblAnio.Location = New System.Drawing.Point(223, 32)
        Me.LblAnio.Name = "LblAnio"
        Me.LblAnio.Size = New System.Drawing.Size(26, 13)
        Me.LblAnio.TabIndex = 2
        Me.LblAnio.Text = "Año"
        '
        'CmbMes
        '
        Me.CmbMes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbMes.FormattingEnabled = true
        Me.CmbMes.Location = New System.Drawing.Point(50, 29)
        Me.CmbMes.Name = "CmbMes"
        Me.CmbMes.Size = New System.Drawing.Size(159, 21)
        Me.CmbMes.TabIndex = 1
        '
        'LblMes
        '
        Me.LblMes.AutoSize = true
        Me.LblMes.Location = New System.Drawing.Point(17, 32)
        Me.LblMes.Name = "LblMes"
        Me.LblMes.Size = New System.Drawing.Size(27, 13)
        Me.LblMes.TabIndex = 0
        Me.LblMes.Text = "Mes"
        '
        'LibrosVenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(377, 258)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "LibrosVenta"
        Me.Text = "LibrosVenta"
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CmbMes As ComboBox
    Friend WithEvents LblMes As Label
    Friend WithEvents CmbAnio As ComboBox
    Friend WithEvents LblAnio As Label
    Friend WithEvents LblSuc As Label
    Friend WithEvents ListBoxSucursales As CheckedListBox
    Friend WithEvents CheckExenta As CheckBox
    Friend WithEvents BtnAceptar As Button
    Friend WithEvents BtnCancelar As Button
End Class
