<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AnulaDTE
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AnulaDTE))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtRut = New System.Windows.Forms.TextBox()
        Me.TxtDv = New System.Windows.Forms.TextBox()
        Me.TxtRazonSocial = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtFechaEmitida = New System.Windows.Forms.DateTimePicker()
        Me.CheckCierre = New System.Windows.Forms.CheckBox()
        Me.BtnAnular = New System.Windows.Forms.Button()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.SuspendLayout
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label1.Location = New System.Drawing.Point(32, 32)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(35, 20)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Rut"
        '
        'TxtRut
        '
        Me.TxtRut.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtRut.Location = New System.Drawing.Point(124, 29)
        Me.TxtRut.Margin = New System.Windows.Forms.Padding(1)
        Me.TxtRut.MaxLength = 8
        Me.TxtRut.Name = "TxtRut"
        Me.TxtRut.Size = New System.Drawing.Size(86, 26)
        Me.TxtRut.TabIndex = 9
        '
        'TxtDv
        '
        Me.TxtDv.Enabled = false
        Me.TxtDv.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtDv.Location = New System.Drawing.Point(226, 29)
        Me.TxtDv.Margin = New System.Windows.Forms.Padding(1)
        Me.TxtDv.Name = "TxtDv"
        Me.TxtDv.ReadOnly = true
        Me.TxtDv.Size = New System.Drawing.Size(28, 26)
        Me.TxtDv.TabIndex = 10
        '
        'TxtRazonSocial
        '
        Me.TxtRazonSocial.Enabled = false
        Me.TxtRazonSocial.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtRazonSocial.Location = New System.Drawing.Point(124, 68)
        Me.TxtRazonSocial.Margin = New System.Windows.Forms.Padding(1)
        Me.TxtRazonSocial.MaxLength = 80
        Me.TxtRazonSocial.Name = "TxtRazonSocial"
        Me.TxtRazonSocial.Size = New System.Drawing.Size(272, 26)
        Me.TxtRazonSocial.TabIndex = 12
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label3.Location = New System.Drawing.Point(33, 74)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(72, 20)
        Me.Label3.TabIndex = 11
        Me.Label3.Text = "R. Social"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label2.Location = New System.Drawing.Point(33, 113)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(54, 20)
        Me.Label2.TabIndex = 13
        Me.Label2.Text = "Fecha"
        '
        'TxtFechaEmitida
        '
        Me.TxtFechaEmitida.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtFechaEmitida.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.TxtFechaEmitida.Location = New System.Drawing.Point(124, 110)
        Me.TxtFechaEmitida.Name = "TxtFechaEmitida"
        Me.TxtFechaEmitida.Size = New System.Drawing.Size(145, 26)
        Me.TxtFechaEmitida.TabIndex = 17
        '
        'CheckCierre
        '
        Me.CheckCierre.AutoSize = true
        Me.CheckCierre.Checked = true
        Me.CheckCierre.CheckState = System.Windows.Forms.CheckState.Checked
        Me.CheckCierre.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.CheckCierre.Location = New System.Drawing.Point(275, 112)
        Me.CheckCierre.Name = "CheckCierre"
        Me.CheckCierre.Size = New System.Drawing.Size(121, 24)
        Me.CheckCierre.TabIndex = 18
        Me.CheckCierre.Text = "Afecta Cierre"
        Me.CheckCierre.UseVisualStyleBackColor = true
        '
        'BtnAnular
        '
        Me.BtnAnular.BackgroundImage = Global.PuntoDeVentaTienda2.My.Resources.Resources.StatusError
        Me.BtnAnular.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnAnular.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnAnular.Location = New System.Drawing.Point(238, 176)
        Me.BtnAnular.Name = "BtnAnular"
        Me.BtnAnular.Size = New System.Drawing.Size(128, 26)
        Me.BtnAnular.TabIndex = 31
        Me.BtnAnular.Text = "Cancelar"
        Me.BtnAnular.UseVisualStyleBackColor = true
        '
        'BtnGuardar
        '
        Me.BtnGuardar.BackgroundImage = CType(resources.GetObject("BtnGuardar.BackgroundImage"),System.Drawing.Image)
        Me.BtnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnGuardar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnGuardar.Location = New System.Drawing.Point(47, 176)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(146, 26)
        Me.BtnGuardar.TabIndex = 30
        Me.BtnGuardar.Text = "Generar NC"
        Me.BtnGuardar.UseVisualStyleBackColor = true
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(214, 38)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(10, 13)
        Me.Label4.TabIndex = 32
        Me.Label4.Text = "-"
        '
        'AnulaDTE
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(416, 224)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.BtnAnular)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.CheckCierre)
        Me.Controls.Add(Me.TxtFechaEmitida)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TxtRazonSocial)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtRut)
        Me.Controls.Add(Me.TxtDv)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "AnulaDTE"
        Me.Text = "AnulaDTE"
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TxtRut As TextBox
    Friend WithEvents TxtDv As TextBox
    Friend WithEvents TxtRazonSocial As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtFechaEmitida As DateTimePicker
    Friend WithEvents CheckCierre As CheckBox
    Friend WithEvents BtnAnular As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents Label4 As Label
End Class
