<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AperturaCaja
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
        Me.PnlVendedores = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.CmbTurnos = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtFecha = New System.Windows.Forms.TextBox()
        Me.TxtMontoApertura = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CmbAtendedorInicial = New System.Windows.Forms.ComboBox()
        Me.BtnAceptar = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout
        Me.TableLayoutPanel1.SuspendLayout
        Me.SuspendLayout
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.PnlVendedores)
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(317, 329)
        Me.Panel1.TabIndex = 0
        '
        'PnlVendedores
        '
        Me.PnlVendedores.Location = New System.Drawing.Point(3, 120)
        Me.PnlVendedores.Name = "PnlVendedores"
        Me.PnlVendedores.Size = New System.Drawing.Size(309, 206)
        Me.PnlVendedores.TabIndex = 5
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100!))
        Me.TableLayoutPanel1.Controls.Add(Me.CmbTurnos, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label4, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFecha, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtMontoApertura, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Label5, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.CmbAtendedorInicial, 1, 3)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 3)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 4
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(309, 111)
        Me.TableLayoutPanel1.TabIndex = 2
        '
        'CmbTurnos
        '
        Me.CmbTurnos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTurnos.Enabled = false
        Me.CmbTurnos.FormattingEnabled = true
        Me.CmbTurnos.Location = New System.Drawing.Point(155, 30)
        Me.CmbTurnos.Name = "CmbTurnos"
        Me.CmbTurnos.Size = New System.Drawing.Size(100, 21)
        Me.CmbTurnos.TabIndex = 10
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(4, 53)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(80, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Monto Apertura"
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(4, 1)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(37, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Fecha"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(4, 27)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(35, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Turno"
        '
        'TxtFecha
        '
        Me.TxtFecha.Enabled = false
        Me.TxtFecha.Location = New System.Drawing.Point(155, 4)
        Me.TxtFecha.Name = "TxtFecha"
        Me.TxtFecha.Size = New System.Drawing.Size(100, 20)
        Me.TxtFecha.TabIndex = 3
        '
        'TxtMontoApertura
        '
        Me.TxtMontoApertura.Location = New System.Drawing.Point(155, 56)
        Me.TxtMontoApertura.Name = "TxtMontoApertura"
        Me.TxtMontoApertura.Size = New System.Drawing.Size(100, 20)
        Me.TxtMontoApertura.TabIndex = 5
        Me.TxtMontoApertura.Text = "0"
        Me.TxtMontoApertura.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(4, 79)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Atendedor Inicial"
        '
        'CmbAtendedorInicial
        '
        Me.CmbAtendedorInicial.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbAtendedorInicial.FormattingEnabled = true
        Me.CmbAtendedorInicial.Location = New System.Drawing.Point(155, 82)
        Me.CmbAtendedorInicial.Name = "CmbAtendedorInicial"
        Me.CmbAtendedorInicial.Size = New System.Drawing.Size(100, 21)
        Me.CmbAtendedorInicial.TabIndex = 9
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(236, 347)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(75, 23)
        Me.BtnAceptar.TabIndex = 4
        Me.BtnAceptar.Text = "Aceptar"
        Me.BtnAceptar.UseVisualStyleBackColor = true
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(155, 347)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "Cerrar"
        Me.Button1.UseVisualStyleBackColor = true
        '
        'AperturaCaja
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(337, 382)
        Me.Controls.Add(Me.BtnAceptar)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button1)
        Me.Name = "AperturaCaja"
        Me.Text = "AperturaCaja"
        Me.TopMost = true
        Me.Panel1.ResumeLayout(false)
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.TableLayoutPanel1.PerformLayout
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnAceptar As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtFecha As TextBox
    Friend WithEvents TxtMontoApertura As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents PnlVendedores As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents CmbAtendedorInicial As ComboBox
    Friend WithEvents CmbTurnos As ComboBox
End Class
