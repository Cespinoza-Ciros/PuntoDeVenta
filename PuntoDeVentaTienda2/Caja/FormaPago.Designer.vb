<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FormaPago
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.LblFormaPago = New System.Windows.Forms.Label()
        Me.LblTextoPago = New System.Windows.Forms.Label()
        Me.LblFpago = New System.Windows.Forms.Label()
        Me.LblCpago = New System.Windows.Forms.Label()
        Me.PanelFPago = New System.Windows.Forms.Panel()
        Me.PanelCliente = New System.Windows.Forms.Panel()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtDv = New System.Windows.Forms.TextBox()
        Me.TxtNombre = New System.Windows.Forms.TextBox()
        Me.TxtRut = New System.Windows.Forms.TextBox()
        Me.Nombre = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.BtnConfirmar = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PanelEfectivo = New System.Windows.Forms.Panel()
        Me.TxtMontoAPagar = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LblEfectivo = New System.Windows.Forms.Label()
        Me.TxtVuelto = New System.Windows.Forms.TextBox()
        Me.TxtMontoEfectivo = New System.Windows.Forms.TextBox()
        Me.LblVuelto = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout
        Me.PanelCliente.SuspendLayout
        Me.PanelEfectivo.SuspendLayout
        Me.SuspendLayout
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.Controls.Add(Me.LblFormaPago)
        Me.Panel1.Controls.Add(Me.LblTextoPago)
        Me.Panel1.Controls.Add(Me.LblFpago)
        Me.Panel1.Controls.Add(Me.LblCpago)
        Me.Panel1.Controls.Add(Me.PanelFPago)
        Me.Panel1.Controls.Add(Me.PanelCliente)
        Me.Panel1.Controls.Add(Me.BtnConfirmar)
        Me.Panel1.Controls.Add(Me.BtnCancelar)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PanelEfectivo)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(549, 540)
        Me.Panel1.TabIndex = 0
        '
        'LblFormaPago
        '
        Me.LblFormaPago.AutoSize = true
        Me.LblFormaPago.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblFormaPago.Location = New System.Drawing.Point(268, 282)
        Me.LblFormaPago.Name = "LblFormaPago"
        Me.LblFormaPago.Size = New System.Drawing.Size(0, 20)
        Me.LblFormaPago.TabIndex = 16
        Me.LblFormaPago.Visible = false
        '
        'LblTextoPago
        '
        Me.LblTextoPago.AutoSize = true
        Me.LblTextoPago.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTextoPago.Location = New System.Drawing.Point(40, 282)
        Me.LblTextoPago.Name = "LblTextoPago"
        Me.LblTextoPago.Size = New System.Drawing.Size(222, 20)
        Me.LblTextoPago.TabIndex = 15
        Me.LblTextoPago.Text = "Forma de Pago Seleccionada:"
        Me.LblTextoPago.Visible = false
        '
        'LblFpago
        '
        Me.LblFpago.AutoSize = true
        Me.LblFpago.Location = New System.Drawing.Point(476, 494)
        Me.LblFpago.Name = "LblFpago"
        Me.LblFpago.Size = New System.Drawing.Size(39, 13)
        Me.LblFpago.TabIndex = 14
        Me.LblFpago.Text = "Label6"
        Me.LblFpago.Visible = false
        '
        'LblCpago
        '
        Me.LblCpago.AutoSize = true
        Me.LblCpago.Location = New System.Drawing.Point(476, 517)
        Me.LblCpago.Name = "LblCpago"
        Me.LblCpago.Size = New System.Drawing.Size(39, 13)
        Me.LblCpago.TabIndex = 13
        Me.LblCpago.Text = "Label1"
        Me.LblCpago.Visible = false
        '
        'PanelFPago
        '
        Me.PanelFPago.Location = New System.Drawing.Point(26, 35)
        Me.PanelFPago.Name = "PanelFPago"
        Me.PanelFPago.Size = New System.Drawing.Size(511, 244)
        Me.PanelFPago.TabIndex = 12
        '
        'PanelCliente
        '
        Me.PanelCliente.BackColor = System.Drawing.Color.White
        Me.PanelCliente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelCliente.Controls.Add(Me.Label4)
        Me.PanelCliente.Controls.Add(Me.TxtDv)
        Me.PanelCliente.Controls.Add(Me.TxtNombre)
        Me.PanelCliente.Controls.Add(Me.TxtRut)
        Me.PanelCliente.Controls.Add(Me.Nombre)
        Me.PanelCliente.Controls.Add(Me.Label3)
        Me.PanelCliente.Location = New System.Drawing.Point(27, 316)
        Me.PanelCliente.Name = "PanelCliente"
        Me.PanelCliente.Size = New System.Drawing.Size(511, 175)
        Me.PanelCliente.TabIndex = 11
        Me.PanelCliente.Visible = false
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 14!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label4.Location = New System.Drawing.Point(232, 34)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(16, 24)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "-"
        '
        'TxtDv
        '
        Me.TxtDv.Enabled = false
        Me.TxtDv.Font = New System.Drawing.Font("Calibri", 14!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtDv.Location = New System.Drawing.Point(254, 32)
        Me.TxtDv.Name = "TxtDv"
        Me.TxtDv.Size = New System.Drawing.Size(44, 30)
        Me.TxtDv.TabIndex = 4
        Me.TxtDv.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TxtNombre
        '
        Me.TxtNombre.Font = New System.Drawing.Font("Calibri", 14!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtNombre.Location = New System.Drawing.Point(93, 78)
        Me.TxtNombre.Name = "TxtNombre"
        Me.TxtNombre.Size = New System.Drawing.Size(248, 30)
        Me.TxtNombre.TabIndex = 3
        '
        'TxtRut
        '
        Me.TxtRut.Font = New System.Drawing.Font("Calibri", 14!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtRut.Location = New System.Drawing.Point(93, 30)
        Me.TxtRut.MaxLength = 8
        Me.TxtRut.Name = "TxtRut"
        Me.TxtRut.Size = New System.Drawing.Size(132, 30)
        Me.TxtRut.TabIndex = 2
        Me.TxtRut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Nombre
        '
        Me.Nombre.AutoSize = true
        Me.Nombre.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Nombre.Location = New System.Drawing.Point(12, 84)
        Me.Nombre.Name = "Nombre"
        Me.Nombre.Size = New System.Drawing.Size(65, 20)
        Me.Nombre.TabIndex = 1
        Me.Nombre.Text = "Nombre"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 34)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(35, 20)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "Rut"
        '
        'BtnConfirmar
        '
        Me.BtnConfirmar.BackColor = System.Drawing.Color.Firebrick
        Me.BtnConfirmar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnConfirmar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnConfirmar.ForeColor = System.Drawing.Color.White
        Me.BtnConfirmar.Location = New System.Drawing.Point(311, 497)
        Me.BtnConfirmar.Name = "BtnConfirmar"
        Me.BtnConfirmar.Size = New System.Drawing.Size(128, 40)
        Me.BtnConfirmar.TabIndex = 5
        Me.BtnConfirmar.Text = "Confirmar"
        Me.BtnConfirmar.UseVisualStyleBackColor = false
        '
        'BtnCancelar
        '
        Me.BtnCancelar.BackColor = System.Drawing.Color.DarkGray
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.FlatAppearance.BorderSize = 0
        Me.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCancelar.ForeColor = System.Drawing.Color.Black
        Me.BtnCancelar.Location = New System.Drawing.Point(27, 497)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(128, 40)
        Me.BtnCancelar.TabIndex = 4
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.UseVisualStyleBackColor = false
        '
        'Label2
        '
        Me.Label2.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label2.Location = New System.Drawing.Point(23, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(153, 23)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "FORMA DE PAGO"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PanelEfectivo
        '
        Me.PanelEfectivo.BackColor = System.Drawing.Color.White
        Me.PanelEfectivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelEfectivo.Controls.Add(Me.TxtMontoAPagar)
        Me.PanelEfectivo.Controls.Add(Me.Label1)
        Me.PanelEfectivo.Controls.Add(Me.LblEfectivo)
        Me.PanelEfectivo.Controls.Add(Me.TxtVuelto)
        Me.PanelEfectivo.Controls.Add(Me.TxtMontoEfectivo)
        Me.PanelEfectivo.Controls.Add(Me.LblVuelto)
        Me.PanelEfectivo.Location = New System.Drawing.Point(27, 316)
        Me.PanelEfectivo.Name = "PanelEfectivo"
        Me.PanelEfectivo.Size = New System.Drawing.Size(412, 175)
        Me.PanelEfectivo.TabIndex = 10
        Me.PanelEfectivo.Visible = false
        '
        'TxtMontoAPagar
        '
        Me.TxtMontoAPagar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtMontoAPagar.Enabled = false
        Me.TxtMontoAPagar.Font = New System.Drawing.Font("Microsoft Sans Serif", 14!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtMontoAPagar.Location = New System.Drawing.Point(234, 30)
        Me.TxtMontoAPagar.Name = "TxtMontoAPagar"
        Me.TxtMontoAPagar.ReadOnly = true
        Me.TxtMontoAPagar.Size = New System.Drawing.Size(150, 29)
        Me.TxtMontoAPagar.TabIndex = 10
        Me.TxtMontoAPagar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label1.Location = New System.Drawing.Point(25, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(128, 18)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "TOTAL A PAGAR"
        '
        'LblEfectivo
        '
        Me.LblEfectivo.AutoSize = true
        Me.LblEfectivo.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblEfectivo.Location = New System.Drawing.Point(25, 76)
        Me.LblEfectivo.Name = "LblEfectivo"
        Me.LblEfectivo.Size = New System.Drawing.Size(174, 18)
        Me.LblEfectivo.TabIndex = 7
        Me.LblEfectivo.Text = "MONTO EN EFECTIVO"
        '
        'TxtVuelto
        '
        Me.TxtVuelto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtVuelto.Enabled = false
        Me.TxtVuelto.Font = New System.Drawing.Font("Microsoft Sans Serif", 14!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtVuelto.Location = New System.Drawing.Point(234, 106)
        Me.TxtVuelto.Name = "TxtVuelto"
        Me.TxtVuelto.Size = New System.Drawing.Size(150, 29)
        Me.TxtVuelto.TabIndex = 8
        Me.TxtVuelto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtMontoEfectivo
        '
        Me.TxtMontoEfectivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtMontoEfectivo.Font = New System.Drawing.Font("Microsoft Sans Serif", 14!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtMontoEfectivo.Location = New System.Drawing.Point(234, 70)
        Me.TxtMontoEfectivo.Name = "TxtMontoEfectivo"
        Me.TxtMontoEfectivo.Size = New System.Drawing.Size(150, 29)
        Me.TxtMontoEfectivo.TabIndex = 6
        Me.TxtMontoEfectivo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LblVuelto
        '
        Me.LblVuelto.AutoSize = true
        Me.LblVuelto.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblVuelto.Location = New System.Drawing.Point(25, 110)
        Me.LblVuelto.Name = "LblVuelto"
        Me.LblVuelto.Size = New System.Drawing.Size(70, 18)
        Me.LblVuelto.TabIndex = 9
        Me.LblVuelto.Text = "VUELTO"
        '
        'FormaPago
        '
        Me.AcceptButton = Me.BtnConfirmar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DimGray
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(549, 540)
        Me.ControlBox = false
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FormaPago"
        Me.Text = "Forma De Pago"
        Me.TopMost = true
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        Me.PanelCliente.ResumeLayout(false)
        Me.PanelCliente.PerformLayout
        Me.PanelEfectivo.ResumeLayout(false)
        Me.PanelEfectivo.PerformLayout
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnConfirmar As Button
    Friend WithEvents LblEfectivo As Label
    Friend WithEvents TxtMontoEfectivo As TextBox
    Friend WithEvents LblVuelto As Label
    Friend WithEvents TxtVuelto As TextBox
    Friend WithEvents PanelEfectivo As Panel
    Friend WithEvents PanelCliente As Panel
    Friend WithEvents Nombre As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtNombre As TextBox
    Friend WithEvents TxtRut As TextBox
    Friend WithEvents TxtDv As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents PanelFPago As Panel
    Friend WithEvents LblFpago As Label
    Friend WithEvents LblCpago As Label
    Friend WithEvents LblFormaPago As Label
    Friend WithEvents LblTextoPago As Label
    Friend WithEvents TxtMontoAPagar As TextBox
    Friend WithEvents Label1 As Label
End Class
