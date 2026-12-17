<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfigMercadoPago
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.LblTitulo = New System.Windows.Forms.Label()
        Me.LabelToken = New System.Windows.Forms.Label()
        Me.TxtAccessToken = New System.Windows.Forms.TextBox()
        Me.ChkMostrarToken = New System.Windows.Forms.CheckBox()
        Me.BtnBuscarDispositivos = New System.Windows.Forms.Button()
        Me.LabelCaja = New System.Windows.Forms.Label()
        Me.CmbCajas = New System.Windows.Forms.ComboBox()
        Me.LabelDispositivo = New System.Windows.Forms.Label()
        Me.CmbDispositivos = New System.Windows.Forms.ComboBox()
        Me.LabelManual = New System.Windows.Forms.Label()
        Me.TxtDeviceId = New System.Windows.Forms.TextBox()
        Me.LabelMetodoPago = New System.Windows.Forms.Label()
        Me.CmbMetodoPago = New System.Windows.Forms.ComboBox()
        Me.LblEstado = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.BtnVincularMp = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'LblTitulo
        '
        Me.LblTitulo.AutoSize = True
        Me.LblTitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.ForeColor = System.Drawing.Color.Navy
        Me.LblTitulo.Location = New System.Drawing.Point(18, 15)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(326, 20)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Configuración de Mercado Pago Point"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.LabelToken)
        Me.GroupBox1.Controls.Add(Me.TxtAccessToken)
        Me.GroupBox1.Controls.Add(Me.ChkMostrarToken)
        Me.GroupBox1.Controls.Add(Me.BtnBuscarDispositivos)
        Me.GroupBox1.Controls.Add(Me.LabelCaja)
        Me.GroupBox1.Controls.Add(Me.CmbCajas)
        Me.GroupBox1.Controls.Add(Me.LabelDispositivo)
        Me.GroupBox1.Controls.Add(Me.CmbDispositivos)
        Me.GroupBox1.Controls.Add(Me.LabelManual)
        Me.GroupBox1.Controls.Add(Me.TxtDeviceId)
        Me.GroupBox1.Controls.Add(Me.LabelMetodoPago)
        Me.GroupBox1.Controls.Add(Me.CmbMetodoPago)
        Me.GroupBox1.Controls.Add(Me.LblEstado)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(22, 45)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(460, 295)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Credenciales y Terminal"
        '
        'LabelToken
        '
        Me.LabelToken.AutoSize = True
        Me.LabelToken.Location = New System.Drawing.Point(15, 25)
        Me.LabelToken.Name = "LabelToken"
        Me.LabelToken.Size = New System.Drawing.Size(83, 15)
        Me.LabelToken.TabIndex = 0
        Me.LabelToken.Text = "Access Token:"
        '
        'TxtAccessToken
        '
        Me.TxtAccessToken.Location = New System.Drawing.Point(18, 43)
        Me.TxtAccessToken.Name = "TxtAccessToken"
        Me.TxtAccessToken.Size = New System.Drawing.Size(345, 21)
        Me.TxtAccessToken.TabIndex = 1
        Me.TxtAccessToken.UseSystemPasswordChar = True
        '
        'ChkMostrarToken
        '
        Me.ChkMostrarToken.AutoSize = True
        Me.ChkMostrarToken.Location = New System.Drawing.Point(372, 45)
        Me.ChkMostrarToken.Name = "ChkMostrarToken"
        Me.ChkMostrarToken.Size = New System.Drawing.Size(68, 19)
        Me.ChkMostrarToken.TabIndex = 2
        Me.ChkMostrarToken.Text = "Mostrar"
        Me.ChkMostrarToken.UseVisualStyleBackColor = True
        '
        'BtnBuscarDispositivos
        '
        Me.BtnBuscarDispositivos.BackColor = System.Drawing.Color.SteelBlue
        Me.BtnBuscarDispositivos.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnBuscarDispositivos.ForeColor = System.Drawing.Color.White
        Me.BtnBuscarDispositivos.Location = New System.Drawing.Point(18, 72)
        Me.BtnBuscarDispositivos.Name = "BtnBuscarDispositivos"
        Me.BtnBuscarDispositivos.Size = New System.Drawing.Size(160, 28)
        Me.BtnBuscarDispositivos.TabIndex = 3
        Me.BtnBuscarDispositivos.Text = "Buscar Terminales"
        Me.BtnBuscarDispositivos.UseVisualStyleBackColor = False
        '
        'LabelCaja
        '
        Me.LabelCaja.AutoSize = True
        Me.LabelCaja.Location = New System.Drawing.Point(15, 115)
        Me.LabelCaja.Name = "LabelCaja"
        Me.LabelCaja.Size = New System.Drawing.Size(35, 15)
        Me.LabelCaja.TabIndex = 4
        Me.LabelCaja.Text = "Caja:"
        '
        'CmbCajas
        '
        Me.CmbCajas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCajas.FormattingEnabled = True
        Me.CmbCajas.Location = New System.Drawing.Point(18, 133)
        Me.CmbCajas.Name = "CmbCajas"
        Me.CmbCajas.Size = New System.Drawing.Size(120, 23)
        Me.CmbCajas.TabIndex = 5
        '
        'LabelDispositivo
        '
        Me.LabelDispositivo.AutoSize = True
        Me.LabelDispositivo.Location = New System.Drawing.Point(160, 115)
        Me.LabelDispositivo.Name = "LabelDispositivo"
        Me.LabelDispositivo.Size = New System.Drawing.Size(134, 15)
        Me.LabelDispositivo.TabIndex = 6
        Me.LabelDispositivo.Text = "Terminal Point detectado:"
        '
        'CmbDispositivos
        '
        Me.CmbDispositivos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDispositivos.FormattingEnabled = True
        Me.CmbDispositivos.Location = New System.Drawing.Point(163, 133)
        Me.CmbDispositivos.Name = "CmbDispositivos"
        Me.CmbDispositivos.Size = New System.Drawing.Size(275, 23)
        Me.CmbDispositivos.TabIndex = 7
        '
        'LabelManual
        '
        Me.LabelManual.AutoSize = True
        Me.LabelManual.Location = New System.Drawing.Point(15, 168)
        Me.LabelManual.Name = "LabelManual"
        Me.LabelManual.Size = New System.Drawing.Size(188, 15)
        Me.LabelManual.TabIndex = 8
        Me.LabelManual.Text = "Device ID asignado a esta Caja:"
        '
        'TxtDeviceId
        '
        Me.TxtDeviceId.Location = New System.Drawing.Point(18, 186)
        Me.TxtDeviceId.Name = "TxtDeviceId"
        Me.TxtDeviceId.Size = New System.Drawing.Size(420, 21)
        Me.TxtDeviceId.TabIndex = 9
        '
        'LabelMetodoPago
        '
        Me.LabelMetodoPago.AutoSize = True
        Me.LabelMetodoPago.Location = New System.Drawing.Point(15, 220)
        Me.LabelMetodoPago.Name = "LabelMetodoPago"
        Me.LabelMetodoPago.Size = New System.Drawing.Size(172, 15)
        Me.LabelMetodoPago.TabIndex = 10
        Me.LabelMetodoPago.Text = "Método de pago en terminal:"
        '
        'CmbMetodoPago
        '
        Me.CmbMetodoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbMetodoPago.FormattingEnabled = True
        Me.CmbMetodoPago.Location = New System.Drawing.Point(18, 238)
        Me.CmbMetodoPago.Name = "CmbMetodoPago"
        Me.CmbMetodoPago.Size = New System.Drawing.Size(420, 23)
        Me.CmbMetodoPago.TabIndex = 11
        '
        'LblEstado
        '
        Me.LblEstado.AutoSize = True
        Me.LblEstado.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.LblEstado.Location = New System.Drawing.Point(190, 78)
        Me.LblEstado.Name = "LblEstado"
        Me.LblEstado.Size = New System.Drawing.Size(0, 15)
        Me.LblEstado.TabIndex = 12
        '
        'BtnGuardar
        '
        Me.BtnGuardar.BackColor = System.Drawing.Color.ForestGreen
        Me.BtnGuardar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnGuardar.ForeColor = System.Drawing.Color.White
        Me.BtnGuardar.Location = New System.Drawing.Point(280, 353)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(95, 32)
        Me.BtnGuardar.TabIndex = 2
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = False
        '
        'BtnCerrar
        '
        Me.BtnCerrar.BackColor = System.Drawing.Color.Gray
        Me.BtnCerrar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCerrar.ForeColor = System.Drawing.Color.White
        Me.BtnCerrar.Location = New System.Drawing.Point(385, 353)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(95, 32)
        Me.BtnCerrar.TabIndex = 3
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = False
        '
        'BtnVincularMp
        '
        Me.BtnVincularMp.BackColor = System.Drawing.Color.FromArgb(17, 24, 39)
        Me.BtnVincularMp.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnVincularMp.ForeColor = System.Drawing.Color.White
        Me.BtnVincularMp.Location = New System.Drawing.Point(22, 353)
        Me.BtnVincularMp.Name = "BtnVincularMp"
        Me.BtnVincularMp.Size = New System.Drawing.Size(185, 32)
        Me.BtnVincularMp.TabIndex = 4
        Me.BtnVincularMp.Text = "Vincular Mercado Pago"
        Me.BtnVincularMp.UseVisualStyleBackColor = False
        '
        'ConfigMercadoPago
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.WhiteSmoke
        Me.ClientSize = New System.Drawing.Size(505, 400)
        Me.Controls.Add(Me.BtnVincularMp)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.LblTitulo)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ConfigMercadoPago"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Configuración Mercado Pago Point"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LblTitulo As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents LabelToken As System.Windows.Forms.Label
    Friend WithEvents TxtAccessToken As System.Windows.Forms.TextBox
    Friend WithEvents ChkMostrarToken As System.Windows.Forms.CheckBox
    Friend WithEvents BtnBuscarDispositivos As System.Windows.Forms.Button
    Friend WithEvents LabelCaja As System.Windows.Forms.Label
    Friend WithEvents CmbCajas As System.Windows.Forms.ComboBox
    Friend WithEvents LabelDispositivo As System.Windows.Forms.Label
    Friend WithEvents CmbDispositivos As System.Windows.Forms.ComboBox
    Friend WithEvents LabelManual As System.Windows.Forms.Label
    Friend WithEvents TxtDeviceId As System.Windows.Forms.TextBox
    Friend WithEvents LabelMetodoPago As System.Windows.Forms.Label
    Friend WithEvents CmbMetodoPago As System.Windows.Forms.ComboBox
    Friend WithEvents LblEstado As System.Windows.Forms.Label
    Friend WithEvents BtnGuardar As System.Windows.Forms.Button
    Friend WithEvents BtnCerrar As System.Windows.Forms.Button
    Friend WithEvents BtnVincularMp As System.Windows.Forms.Button
End Class
