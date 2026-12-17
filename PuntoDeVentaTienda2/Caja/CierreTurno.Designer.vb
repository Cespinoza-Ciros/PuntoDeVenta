<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CierreTurno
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CierreTurno))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TxtTurno = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.TxtFecha = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.CmbCaja = New System.Windows.Forms.ComboBox()
        Me.Txt_Apertura = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.BtnFecha = New System.Windows.Forms.Button()
        Me.LblCajero = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.TxtNCreditoDesde = New System.Windows.Forms.TextBox()
        Me.TxtNCreditoHasta = New System.Windows.Forms.TextBox()
        Me.TxtNDebitoHasta = New System.Windows.Forms.TextBox()
        Me.TxtNDebitoDesde = New System.Windows.Forms.TextBox()
        Me.TxtGuiasCredHasta = New System.Windows.Forms.TextBox()
        Me.TxtGuiasCredDesde = New System.Windows.Forms.TextBox()
        Me.TxtGuiasContHasta = New System.Windows.Forms.TextBox()
        Me.TxtGuiasContDesde = New System.Windows.Forms.TextBox()
        Me.TxtFactExCredHasta = New System.Windows.Forms.TextBox()
        Me.TxtFactExCredDesde = New System.Windows.Forms.TextBox()
        Me.TxtFactExContHasta = New System.Windows.Forms.TextBox()
        Me.TxtFactExContDesde = New System.Windows.Forms.TextBox()
        Me.TxtFactCredHasta = New System.Windows.Forms.TextBox()
        Me.TxtFactCredDesde = New System.Windows.Forms.TextBox()
        Me.TxtFactContHasta = New System.Windows.Forms.TextBox()
        Me.TxtFactContDesde = New System.Windows.Forms.TextBox()
        Me.TxtBolExHasta = New System.Windows.Forms.TextBox()
        Me.TxtBolExDesde = New System.Windows.Forms.TextBox()
        Me.TxtBolHasta = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.TxtBolDesde = New System.Windows.Forms.TextBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.TxtTotal = New System.Windows.Forms.TextBox()
        Me.DgvFormaPago = New System.Windows.Forms.DataGridView()
        Me.id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.formaPago = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pago = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.TxtObservacion = New System.Windows.Forms.TextBox()
        Me.BtnAceptar = New System.Windows.Forms.Button()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.PrintDocument = New System.Drawing.Printing.PrintDocument()
        Me.Panel1.SuspendLayout
        Me.TableLayoutPanel1.SuspendLayout
        Me.Panel2.SuspendLayout
        Me.TableLayoutPanel4.SuspendLayout
        CType(Me.DgvFormaPago,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.TxtTurno)
        Me.Panel1.Controls.Add(Me.Label15)
        Me.Panel1.Controls.Add(Me.Label14)
        Me.Panel1.Controls.Add(Me.TxtFecha)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.CmbCaja)
        Me.Panel1.Controls.Add(Me.Txt_Apertura)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.BtnFecha)
        Me.Panel1.Controls.Add(Me.LblCajero)
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(337, 462)
        Me.Panel1.TabIndex = 0
        '
        'TxtTurno
        '
        Me.TxtTurno.Enabled = false
        Me.TxtTurno.Location = New System.Drawing.Point(239, 54)
        Me.TxtTurno.Name = "TxtTurno"
        Me.TxtTurno.Size = New System.Drawing.Size(82, 20)
        Me.TxtTurno.TabIndex = 9
        '
        'Label15
        '
        Me.Label15.AutoSize = true
        Me.Label15.Location = New System.Drawing.Point(198, 57)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(35, 13)
        Me.Label15.TabIndex = 1
        Me.Label15.Text = "Turno"
        '
        'Label14
        '
        Me.Label14.AutoSize = true
        Me.Label14.Location = New System.Drawing.Point(12, 93)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(28, 13)
        Me.Label14.TabIndex = 3
        Me.Label14.Text = "Caja"
        '
        'TxtFecha
        '
        Me.TxtFecha.Location = New System.Drawing.Point(52, 54)
        Me.TxtFecha.Name = "TxtFecha"
        Me.TxtFecha.Size = New System.Drawing.Size(98, 20)
        Me.TxtFecha.TabIndex = 7
        Me.TxtFecha.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = true
        Me.Label17.Location = New System.Drawing.Point(186, 93)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(47, 13)
        Me.Label17.TabIndex = 2
        Me.Label17.Text = "Apertura"
        '
        'CmbCaja
        '
        Me.CmbCaja.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCaja.FormattingEnabled = true
        Me.CmbCaja.Location = New System.Drawing.Point(52, 90)
        Me.CmbCaja.Name = "CmbCaja"
        Me.CmbCaja.Size = New System.Drawing.Size(130, 21)
        Me.CmbCaja.TabIndex = 4
        '
        'Txt_Apertura
        '
        Me.Txt_Apertura.Location = New System.Drawing.Point(239, 90)
        Me.Txt_Apertura.Name = "Txt_Apertura"
        Me.Txt_Apertura.Size = New System.Drawing.Size(82, 20)
        Me.Txt_Apertura.TabIndex = 6
        '
        'Label13
        '
        Me.Label13.AutoSize = true
        Me.Label13.Location = New System.Drawing.Point(12, 57)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(37, 13)
        Me.Label13.TabIndex = 2
        Me.Label13.Text = "Fecha"
        '
        'BtnFecha
        '
        Me.BtnFecha.BackgroundImage = CType(resources.GetObject("BtnFecha.BackgroundImage"),System.Drawing.Image)
        Me.BtnFecha.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.BtnFecha.Location = New System.Drawing.Point(156, 51)
        Me.BtnFecha.Name = "BtnFecha"
        Me.BtnFecha.Size = New System.Drawing.Size(26, 25)
        Me.BtnFecha.TabIndex = 8
        Me.BtnFecha.UseVisualStyleBackColor = true
        '
        'LblCajero
        '
        Me.LblCajero.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblCajero.Location = New System.Drawing.Point(52, 9)
        Me.LblCajero.Name = "LblCajero"
        Me.LblCajero.Size = New System.Drawing.Size(255, 24)
        Me.LblCajero.TabIndex = 7
        Me.LblCajero.Text = "DEVELOPER"
        Me.LblCajero.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(6, 14)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(40, 13)
        Me.Label12.TabIndex = 6
        Me.Label12.Text = "Cajero:"
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 131!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 96!))
        Me.TableLayoutPanel1.Controls.Add(Me.TxtNCreditoDesde, 2, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtNCreditoHasta, 1, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtNDebitoHasta, 2, 8)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtNDebitoDesde, 1, 8)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtGuiasCredHasta, 2, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtGuiasCredDesde, 1, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtGuiasContHasta, 2, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtGuiasContDesde, 1, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactExCredHasta, 2, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactExCredDesde, 1, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactExContHasta, 2, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactExContDesde, 1, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactCredHasta, 2, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactCredDesde, 1, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactContHasta, 2, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtFactContDesde, 1, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtBolExHasta, 2, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtBolExDesde, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtBolHasta, 2, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label3, 0, 2)
        Me.TableLayoutPanel1.Controls.Add(Me.Label4, 0, 3)
        Me.TableLayoutPanel1.Controls.Add(Me.Label5, 0, 4)
        Me.TableLayoutPanel1.Controls.Add(Me.Label6, 0, 5)
        Me.TableLayoutPanel1.Controls.Add(Me.Label7, 0, 6)
        Me.TableLayoutPanel1.Controls.Add(Me.Label8, 0, 7)
        Me.TableLayoutPanel1.Controls.Add(Me.Label9, 0, 8)
        Me.TableLayoutPanel1.Controls.Add(Me.Label10, 0, 9)
        Me.TableLayoutPanel1.Controls.Add(Me.TxtBolDesde, 1, 0)
        Me.TableLayoutPanel1.Enabled = false
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 140)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 11
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(331, 239)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'TxtNCreditoDesde
        '
        Me.TxtNCreditoDesde.Location = New System.Drawing.Point(238, 210)
        Me.TxtNCreditoDesde.Name = "TxtNCreditoDesde"
        Me.TxtNCreditoDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtNCreditoDesde.TabIndex = 30
        Me.TxtNCreditoDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtNCreditoHasta
        '
        Me.TxtNCreditoHasta.Location = New System.Drawing.Point(134, 210)
        Me.TxtNCreditoHasta.Name = "TxtNCreditoHasta"
        Me.TxtNCreditoHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtNCreditoHasta.TabIndex = 29
        Me.TxtNCreditoHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtNDebitoHasta
        '
        Me.TxtNDebitoHasta.Location = New System.Drawing.Point(238, 187)
        Me.TxtNDebitoHasta.Name = "TxtNDebitoHasta"
        Me.TxtNDebitoHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtNDebitoHasta.TabIndex = 28
        Me.TxtNDebitoHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtNDebitoDesde
        '
        Me.TxtNDebitoDesde.Location = New System.Drawing.Point(134, 187)
        Me.TxtNDebitoDesde.Name = "TxtNDebitoDesde"
        Me.TxtNDebitoDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtNDebitoDesde.TabIndex = 27
        Me.TxtNDebitoDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtGuiasCredHasta
        '
        Me.TxtGuiasCredHasta.Location = New System.Drawing.Point(238, 164)
        Me.TxtGuiasCredHasta.Name = "TxtGuiasCredHasta"
        Me.TxtGuiasCredHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtGuiasCredHasta.TabIndex = 26
        Me.TxtGuiasCredHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtGuiasCredDesde
        '
        Me.TxtGuiasCredDesde.Location = New System.Drawing.Point(134, 164)
        Me.TxtGuiasCredDesde.Name = "TxtGuiasCredDesde"
        Me.TxtGuiasCredDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtGuiasCredDesde.TabIndex = 25
        Me.TxtGuiasCredDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtGuiasContHasta
        '
        Me.TxtGuiasContHasta.Location = New System.Drawing.Point(238, 141)
        Me.TxtGuiasContHasta.Name = "TxtGuiasContHasta"
        Me.TxtGuiasContHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtGuiasContHasta.TabIndex = 24
        Me.TxtGuiasContHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtGuiasContDesde
        '
        Me.TxtGuiasContDesde.Location = New System.Drawing.Point(134, 141)
        Me.TxtGuiasContDesde.Name = "TxtGuiasContDesde"
        Me.TxtGuiasContDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtGuiasContDesde.TabIndex = 23
        Me.TxtGuiasContDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactExCredHasta
        '
        Me.TxtFactExCredHasta.Location = New System.Drawing.Point(238, 118)
        Me.TxtFactExCredHasta.Name = "TxtFactExCredHasta"
        Me.TxtFactExCredHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactExCredHasta.TabIndex = 22
        Me.TxtFactExCredHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactExCredDesde
        '
        Me.TxtFactExCredDesde.Location = New System.Drawing.Point(134, 118)
        Me.TxtFactExCredDesde.Name = "TxtFactExCredDesde"
        Me.TxtFactExCredDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactExCredDesde.TabIndex = 21
        Me.TxtFactExCredDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactExContHasta
        '
        Me.TxtFactExContHasta.Location = New System.Drawing.Point(238, 95)
        Me.TxtFactExContHasta.Name = "TxtFactExContHasta"
        Me.TxtFactExContHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactExContHasta.TabIndex = 20
        Me.TxtFactExContHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactExContDesde
        '
        Me.TxtFactExContDesde.Location = New System.Drawing.Point(134, 95)
        Me.TxtFactExContDesde.Name = "TxtFactExContDesde"
        Me.TxtFactExContDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactExContDesde.TabIndex = 19
        Me.TxtFactExContDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactCredHasta
        '
        Me.TxtFactCredHasta.Location = New System.Drawing.Point(238, 72)
        Me.TxtFactCredHasta.Name = "TxtFactCredHasta"
        Me.TxtFactCredHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactCredHasta.TabIndex = 18
        Me.TxtFactCredHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactCredDesde
        '
        Me.TxtFactCredDesde.Location = New System.Drawing.Point(134, 72)
        Me.TxtFactCredDesde.Name = "TxtFactCredDesde"
        Me.TxtFactCredDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactCredDesde.TabIndex = 17
        Me.TxtFactCredDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactContHasta
        '
        Me.TxtFactContHasta.Location = New System.Drawing.Point(238, 49)
        Me.TxtFactContHasta.Name = "TxtFactContHasta"
        Me.TxtFactContHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactContHasta.TabIndex = 16
        Me.TxtFactContHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFactContDesde
        '
        Me.TxtFactContDesde.Location = New System.Drawing.Point(134, 49)
        Me.TxtFactContDesde.Name = "TxtFactContDesde"
        Me.TxtFactContDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtFactContDesde.TabIndex = 15
        Me.TxtFactContDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtBolExHasta
        '
        Me.TxtBolExHasta.Location = New System.Drawing.Point(238, 26)
        Me.TxtBolExHasta.Name = "TxtBolExHasta"
        Me.TxtBolExHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtBolExHasta.TabIndex = 14
        Me.TxtBolExHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtBolExDesde
        '
        Me.TxtBolExDesde.Location = New System.Drawing.Point(134, 26)
        Me.TxtBolExDesde.Name = "TxtBolExDesde"
        Me.TxtBolExDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtBolExDesde.TabIndex = 13
        Me.TxtBolExDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtBolHasta
        '
        Me.TxtBolHasta.Location = New System.Drawing.Point(238, 3)
        Me.TxtBolHasta.Name = "TxtBolHasta"
        Me.TxtBolHasta.Size = New System.Drawing.Size(80, 20)
        Me.TxtBolHasta.TabIndex = 12
        Me.TxtBolHasta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(3, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(42, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Boletas"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(3, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Boletas Ex."
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(3, 46)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(76, 13)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Facturas Cont."
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(3, 69)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Facturas Cred."
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(3, 92)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(97, 13)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "Facturas  Ex. Cont."
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(3, 115)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(94, 13)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Facturas Ex. Cred."
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(3, 138)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 13)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Guias Ctdo."
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(3, 161)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(62, 13)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "Guias Cred."
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(3, 184)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(69, 13)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Notas Debito"
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(3, 207)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(71, 13)
        Me.Label10.TabIndex = 9
        Me.Label10.Text = "Notas Credito"
        '
        'TxtBolDesde
        '
        Me.TxtBolDesde.Location = New System.Drawing.Point(134, 3)
        Me.TxtBolDesde.Name = "TxtBolDesde"
        Me.TxtBolDesde.Size = New System.Drawing.Size(80, 20)
        Me.TxtBolDesde.TabIndex = 11
        Me.TxtBolDesde.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel2
        '
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.TableLayoutPanel4)
        Me.Panel2.Controls.Add(Me.DgvFormaPago)
        Me.Panel2.Controls.Add(Me.Label18)
        Me.Panel2.Controls.Add(Me.TxtObservacion)
        Me.Panel2.Location = New System.Drawing.Point(352, 12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(367, 462)
        Me.Panel2.TabIndex = 1
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel4.ColumnCount = 2
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel4.Controls.Add(Me.Label19, 0, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.TxtTotal, 1, 0)
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(167, 430)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 1
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(200, 29)
        Me.TableLayoutPanel4.TabIndex = 9
        '
        'Label19
        '
        Me.Label19.Location = New System.Drawing.Point(4, 1)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(92, 21)
        Me.Label19.TabIndex = 8
        Me.Label19.Text = "TOTAL"
        Me.Label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TxtTotal
        '
        Me.TxtTotal.Location = New System.Drawing.Point(103, 4)
        Me.TxtTotal.Name = "TxtTotal"
        Me.TxtTotal.Size = New System.Drawing.Size(93, 20)
        Me.TxtTotal.TabIndex = 9
        '
        'DgvFormaPago
        '
        Me.DgvFormaPago.AllowUserToAddRows = false
        Me.DgvFormaPago.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvFormaPago.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id, Me.formaPago, Me.pago})
        Me.DgvFormaPago.Location = New System.Drawing.Point(3, 149)
        Me.DgvFormaPago.Name = "DgvFormaPago"
        Me.DgvFormaPago.RowHeadersVisible = false
        Me.DgvFormaPago.Size = New System.Drawing.Size(361, 275)
        Me.DgvFormaPago.TabIndex = 6
        '
        'id
        '
        Me.id.HeaderText = ""
        Me.id.Name = "id"
        Me.id.ReadOnly = true
        Me.id.Visible = false
        '
        'formaPago
        '
        Me.formaPago.HeaderText = "Forma Pago"
        Me.formaPago.Name = "formaPago"
        Me.formaPago.ReadOnly = true
        Me.formaPago.Width = 200
        '
        'pago
        '
        Me.pago.HeaderText = "Pago"
        Me.pago.Name = "pago"
        '
        'Label18
        '
        Me.Label18.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label18.Location = New System.Drawing.Point(3, 3)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(361, 24)
        Me.Label18.TabIndex = 5
        Me.Label18.Text = "OBSERVACIONES"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TxtObservacion
        '
        Me.TxtObservacion.Location = New System.Drawing.Point(3, 28)
        Me.TxtObservacion.MaxLength = 200
        Me.TxtObservacion.Multiline = true
        Me.TxtObservacion.Name = "TxtObservacion"
        Me.TxtObservacion.Size = New System.Drawing.Size(361, 118)
        Me.TxtObservacion.TabIndex = 0
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(626, 480)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(93, 29)
        Me.BtnAceptar.TabIndex = 11
        Me.BtnAceptar.Text = "Aceptar"
        Me.BtnAceptar.UseVisualStyleBackColor = true
        '
        'BtnCerrar
        '
        Me.BtnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCerrar.Location = New System.Drawing.Point(527, 480)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(93, 29)
        Me.BtnCerrar.TabIndex = 10
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = true
        '
        'PrintDocument
        '
        '
        'CierreTurno
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCerrar
        Me.ClientSize = New System.Drawing.Size(726, 521)
        Me.Controls.Add(Me.BtnAceptar)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "CierreTurno"
        Me.Text = "CierreTurno"
        Me.TopMost = true
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.TableLayoutPanel1.PerformLayout
        Me.Panel2.ResumeLayout(false)
        Me.Panel2.PerformLayout
        Me.TableLayoutPanel4.ResumeLayout(false)
        Me.TableLayoutPanel4.PerformLayout
        CType(Me.DgvFormaPago,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents TxtNCreditoDesde As TextBox
    Friend WithEvents TxtNCreditoHasta As TextBox
    Friend WithEvents TxtNDebitoHasta As TextBox
    Friend WithEvents TxtNDebitoDesde As TextBox
    Friend WithEvents TxtGuiasCredHasta As TextBox
    Friend WithEvents TxtGuiasCredDesde As TextBox
    Friend WithEvents TxtGuiasContHasta As TextBox
    Friend WithEvents TxtGuiasContDesde As TextBox
    Friend WithEvents TxtFactExCredHasta As TextBox
    Friend WithEvents TxtFactExCredDesde As TextBox
    Friend WithEvents TxtFactExContHasta As TextBox
    Friend WithEvents TxtFactExContDesde As TextBox
    Friend WithEvents TxtFactCredHasta As TextBox
    Friend WithEvents TxtFactCredDesde As TextBox
    Friend WithEvents TxtFactContHasta As TextBox
    Friend WithEvents TxtFactContDesde As TextBox
    Friend WithEvents TxtBolExHasta As TextBox
    Friend WithEvents TxtBolExDesde As TextBox
    Friend WithEvents TxtBolHasta As TextBox
    Friend WithEvents TxtBolDesde As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents TxtObservacion As TextBox
    Friend WithEvents LblCajero As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents DgvFormaPago As DataGridView
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Label19 As Label
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents TxtTotal As TextBox
    Friend WithEvents Txt_Apertura As TextBox
    Friend WithEvents TxtFecha As TextBox
    Friend WithEvents CmbCaja As ComboBox
    Friend WithEvents BtnAceptar As Button
    Friend WithEvents PrintDocument As Printing.PrintDocument
    Friend WithEvents BtnFecha As Button
    Friend WithEvents id As DataGridViewTextBoxColumn
    Friend WithEvents formaPago As DataGridViewTextBoxColumn
    Friend WithEvents pago As DataGridViewTextBoxColumn
    Friend WithEvents TxtTurno As TextBox
End Class
