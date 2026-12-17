<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class PagosTarjeta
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
        Me.Logo = New System.Windows.Forms.PictureBox()
        Me.PanelPOS = New System.Windows.Forms.Panel()
        Me.ImgStatus = New System.Windows.Forms.PictureBox()
        Me.LblDescripcion = New System.Windows.Forms.Label()
        Me.LblPOS = New System.Windows.Forms.Label()
        Me.TxtMensaje = New System.Windows.Forms.TextBox()
        Me.LblTitulo = New System.Windows.Forms.Label()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.BtnConfirmar = New System.Windows.Forms.Button()
        Me.LblFechaTurno = New System.Windows.Forms.Label()
        Me.LblTurno = New System.Windows.Forms.Label()
        Me.LblNroTransaccion = New System.Windows.Forms.Label()
        CType(Me.Logo,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.ImgStatus,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'Logo
        '
        Me.Logo.Location = New System.Drawing.Point(123, 12)
        Me.Logo.Name = "Logo"
        Me.Logo.Size = New System.Drawing.Size(382, 97)
        Me.Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Logo.TabIndex = 0
        Me.Logo.TabStop = false
        '
        'PanelPOS
        '
        Me.PanelPOS.AutoScroll = true
        Me.PanelPOS.Location = New System.Drawing.Point(12, 128)
        Me.PanelPOS.Name = "PanelPOS"
        Me.PanelPOS.Size = New System.Drawing.Size(588, 122)
        Me.PanelPOS.TabIndex = 1007
        '
        'ImgStatus
        '
        Me.ImgStatus.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ImgStatus.Location = New System.Drawing.Point(20, 277)
        Me.ImgStatus.Name = "ImgStatus"
        Me.ImgStatus.Size = New System.Drawing.Size(72, 72)
        Me.ImgStatus.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ImgStatus.TabIndex = 1018
        Me.ImgStatus.TabStop = false
        '
        'LblDescripcion
        '
        Me.LblDescripcion.AutoSize = true
        Me.LblDescripcion.Location = New System.Drawing.Point(534, 511)
        Me.LblDescripcion.Name = "LblDescripcion"
        Me.LblDescripcion.Size = New System.Drawing.Size(39, 13)
        Me.LblDescripcion.TabIndex = 1017
        Me.LblDescripcion.Text = "Label2"
        Me.LblDescripcion.Visible = false
        '
        'LblPOS
        '
        Me.LblPOS.AutoSize = true
        Me.LblPOS.Location = New System.Drawing.Point(452, 511)
        Me.LblPOS.Name = "LblPOS"
        Me.LblPOS.Size = New System.Drawing.Size(39, 13)
        Me.LblPOS.TabIndex = 1016
        Me.LblPOS.Text = "Label2"
        Me.LblPOS.Visible = false
        '
        'TxtMensaje
        '
        Me.TxtMensaje.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtMensaje.Location = New System.Drawing.Point(12, 373)
        Me.TxtMensaje.Multiline = true
        Me.TxtMensaje.Name = "TxtMensaje"
        Me.TxtMensaje.ReadOnly = true
        Me.TxtMensaje.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TxtMensaje.Size = New System.Drawing.Size(588, 92)
        Me.TxtMensaje.TabIndex = 1014
        Me.TxtMensaje.Visible = false
        '
        'LblTitulo
        '
        Me.LblTitulo.Font = New System.Drawing.Font("Segoe UI", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(100, 181, 246)
        Me.LblTitulo.Location = New System.Drawing.Point(108, 256)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(492, 114)
        Me.LblTitulo.TabIndex = 1013
        Me.LblTitulo.Text = "Enviando Datos..."
        Me.LblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnCerrar.BackColor = System.Drawing.Color.White
        Me.BtnCerrar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnCerrar.FlatAppearance.BorderSize = 0
        Me.BtnCerrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCerrar.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCerrar.ForeColor = System.Drawing.Color.Black
        Me.BtnCerrar.Location = New System.Drawing.Point(12, 498)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(193, 37)
        Me.BtnCerrar.TabIndex = 1019
        Me.BtnCerrar.Text = "CERRAR"
        Me.BtnCerrar.UseVisualStyleBackColor = false
        '
        'BtnConfirmar
        '
        Me.BtnConfirmar.BackColor = System.Drawing.Color.Firebrick
        Me.BtnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnConfirmar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnConfirmar.ForeColor = System.Drawing.Color.White
        Me.BtnConfirmar.Location = New System.Drawing.Point(211, 497)
        Me.BtnConfirmar.Name = "BtnConfirmar"
        Me.BtnConfirmar.Size = New System.Drawing.Size(193, 37)
        Me.BtnConfirmar.TabIndex = 1020
        Me.BtnConfirmar.Text = "Enviar Pago"
        Me.BtnConfirmar.UseVisualStyleBackColor = false
        '
        'LblFechaTurno
        '
        Me.LblFechaTurno.AutoSize = true
        Me.LblFechaTurno.Location = New System.Drawing.Point(534, 480)
        Me.LblFechaTurno.Name = "LblFechaTurno"
        Me.LblFechaTurno.Size = New System.Drawing.Size(39, 13)
        Me.LblFechaTurno.TabIndex = 1022
        Me.LblFechaTurno.Text = "Label2"
        Me.LblFechaTurno.Visible = false
        '
        'LblTurno
        '
        Me.LblTurno.AutoSize = true
        Me.LblTurno.Location = New System.Drawing.Point(452, 480)
        Me.LblTurno.Name = "LblTurno"
        Me.LblTurno.Size = New System.Drawing.Size(39, 13)
        Me.LblTurno.TabIndex = 1021
        Me.LblTurno.Text = "Label2"
        Me.LblTurno.Visible = false
        '
        'LblNroTransaccion
        '
        Me.LblNroTransaccion.AutoSize = true
        Me.LblNroTransaccion.Location = New System.Drawing.Point(489, 525)
        Me.LblNroTransaccion.Name = "LblNroTransaccion"
        Me.LblNroTransaccion.Size = New System.Drawing.Size(39, 13)
        Me.LblNroTransaccion.TabIndex = 1023
        Me.LblNroTransaccion.Text = "Label2"
        Me.LblNroTransaccion.Visible = false
        '
        'PagosTarjeta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(615, 547)
        Me.Controls.Add(Me.LblNroTransaccion)
        Me.Controls.Add(Me.LblFechaTurno)
        Me.Controls.Add(Me.LblTurno)
        Me.Controls.Add(Me.BtnConfirmar)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.ImgStatus)
        Me.Controls.Add(Me.LblDescripcion)
        Me.Controls.Add(Me.LblPOS)
        Me.Controls.Add(Me.TxtMensaje)
        Me.Controls.Add(Me.LblTitulo)
        Me.Controls.Add(Me.PanelPOS)
        Me.Controls.Add(Me.Logo)
        Me.Name = "PagosTarjeta"
        Me.Text = "PagosTarjeta"
        CType(Me.Logo,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.ImgStatus,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents Logo As PictureBox
    Friend WithEvents PanelPOS As Panel
    Friend WithEvents ImgStatus As PictureBox
    Friend WithEvents LblDescripcion As Label
    Friend WithEvents LblPOS As Label
    Friend WithEvents TxtMensaje As TextBox
    Friend WithEvents LblTitulo As Label
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents BtnConfirmar As Button
    Friend WithEvents LblFechaTurno As Label
    Friend WithEvents LblTurno As Label
    Friend WithEvents LblNroTransaccion As Label
End Class
