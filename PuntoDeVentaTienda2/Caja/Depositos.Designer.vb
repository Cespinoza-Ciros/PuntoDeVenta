<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Depositos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Depositos))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TxtTotalDepositos = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmbVendedor = New System.Windows.Forms.ComboBox()
        Me.BtnAceptar = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtCnt500 = New System.Windows.Forms.TextBox()
        Me.TxtCnt100 = New System.Windows.Forms.TextBox()
        Me.TxtCnt50 = New System.Windows.Forms.TextBox()
        Me.TxtCnt10 = New System.Windows.Forms.TextBox()
        Me.TxtCnt1000 = New System.Windows.Forms.TextBox()
        Me.TxtCnt20000 = New System.Windows.Forms.TextBox()
        Me.TxtCnt10000 = New System.Windows.Forms.TextBox()
        Me.TxtCnt5000 = New System.Windows.Forms.TextBox()
        Me.TxtCnt2000 = New System.Windows.Forms.TextBox()
        Me.TxtMnt1000 = New System.Windows.Forms.TextBox()
        Me.Btn20000 = New System.Windows.Forms.Button()
        Me.TxtMnt20000 = New System.Windows.Forms.TextBox()
        Me.Btn10000 = New System.Windows.Forms.Button()
        Me.Btn5000 = New System.Windows.Forms.Button()
        Me.Btn2000 = New System.Windows.Forms.Button()
        Me.Btn1000 = New System.Windows.Forms.Button()
        Me.TxtMnt10000 = New System.Windows.Forms.TextBox()
        Me.TxtMnt10 = New System.Windows.Forms.TextBox()
        Me.TxtMnt5000 = New System.Windows.Forms.TextBox()
        Me.TxtMnt50 = New System.Windows.Forms.TextBox()
        Me.TxtMnt2000 = New System.Windows.Forms.TextBox()
        Me.TxtMnt100 = New System.Windows.Forms.TextBox()
        Me.Btn100 = New System.Windows.Forms.Button()
        Me.Btn10 = New System.Windows.Forms.Button()
        Me.Btn500 = New System.Windows.Forms.Button()
        Me.Btn50 = New System.Windows.Forms.Button()
        Me.TxtMnt500 = New System.Windows.Forms.TextBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.TxtCredito = New System.Windows.Forms.TextBox()
        Me.TxtCheque = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtDebito = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtTransferencia = New System.Windows.Forms.TextBox()
        Me.PrintDocument = New System.Drawing.Printing.PrintDocument()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.Panel1.Controls.Add(Me.TxtTotalDepositos)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.BtnCancelar)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.CmbVendedor)
        Me.Panel1.Controls.Add(Me.BtnAceptar)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(872, 428)
        Me.Panel1.TabIndex = 0
        '
        'TxtTotalDepositos
        '
        Me.TxtTotalDepositos.Enabled = False
        Me.TxtTotalDepositos.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTotalDepositos.Location = New System.Drawing.Point(625, 313)
        Me.TxtTotalDepositos.Name = "TxtTotalDepositos"
        Me.TxtTotalDepositos.Size = New System.Drawing.Size(153, 29)
        Me.TxtTotalDepositos.TabIndex = 37
        Me.TxtTotalDepositos.Text = "0"
        Me.TxtTotalDepositos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(649, 292)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(107, 17)
        Me.Label10.TabIndex = 36
        Me.Label10.Text = "Total Depósitos"
        '
        'BtnCancelar
        '
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCancelar.Location = New System.Drawing.Point(164, 371)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(134, 40)
        Me.BtnCancelar.TabIndex = 35
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(30, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(70, 17)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Vendedor"
        '
        'CmbVendedor
        '
        Me.CmbVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbVendedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbVendedor.FormattingEnabled = True
        Me.CmbVendedor.Location = New System.Drawing.Point(125, 27)
        Me.CmbVendedor.Name = "CmbVendedor"
        Me.CmbVendedor.Size = New System.Drawing.Size(144, 24)
        Me.CmbVendedor.TabIndex = 15
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnAceptar.Location = New System.Drawing.Point(24, 371)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(134, 40)
        Me.BtnAceptar.TabIndex = 14
        Me.BtnAceptar.Text = "Aceptar"
        Me.BtnAceptar.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.TxtCnt500)
        Me.GroupBox1.Controls.Add(Me.TxtCnt100)
        Me.GroupBox1.Controls.Add(Me.TxtCnt50)
        Me.GroupBox1.Controls.Add(Me.TxtCnt10)
        Me.GroupBox1.Controls.Add(Me.TxtCnt1000)
        Me.GroupBox1.Controls.Add(Me.TxtCnt20000)
        Me.GroupBox1.Controls.Add(Me.TxtCnt10000)
        Me.GroupBox1.Controls.Add(Me.TxtCnt5000)
        Me.GroupBox1.Controls.Add(Me.TxtCnt2000)
        Me.GroupBox1.Controls.Add(Me.TxtMnt1000)
        Me.GroupBox1.Controls.Add(Me.Btn20000)
        Me.GroupBox1.Controls.Add(Me.TxtMnt20000)
        Me.GroupBox1.Controls.Add(Me.Btn10000)
        Me.GroupBox1.Controls.Add(Me.Btn5000)
        Me.GroupBox1.Controls.Add(Me.Btn2000)
        Me.GroupBox1.Controls.Add(Me.Btn1000)
        Me.GroupBox1.Controls.Add(Me.TxtMnt10000)
        Me.GroupBox1.Controls.Add(Me.TxtMnt10)
        Me.GroupBox1.Controls.Add(Me.TxtMnt5000)
        Me.GroupBox1.Controls.Add(Me.TxtMnt50)
        Me.GroupBox1.Controls.Add(Me.TxtMnt2000)
        Me.GroupBox1.Controls.Add(Me.TxtMnt100)
        Me.GroupBox1.Controls.Add(Me.Btn100)
        Me.GroupBox1.Controls.Add(Me.Btn10)
        Me.GroupBox1.Controls.Add(Me.Btn500)
        Me.GroupBox1.Controls.Add(Me.Btn50)
        Me.GroupBox1.Controls.Add(Me.TxtMnt500)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(24, 71)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(526, 294)
        Me.GroupBox1.TabIndex = 33
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Efectivo"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(441, 29)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(47, 17)
        Me.Label8.TabIndex = 39
        Me.Label8.Text = "Monto"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(363, 29)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(64, 17)
        Me.Label9.TabIndex = 38
        Me.Label9.Text = "Cantidad"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(176, 29)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(47, 17)
        Me.Label7.TabIndex = 37
        Me.Label7.Text = "Monto"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(98, 29)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(64, 17)
        Me.Label6.TabIndex = 36
        Me.Label6.Text = "Cantidad"
        '
        'TxtCnt500
        '
        Me.TxtCnt500.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt500.Location = New System.Drawing.Point(365, 63)
        Me.TxtCnt500.Name = "TxtCnt500"
        Me.TxtCnt500.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt500.TabIndex = 30
        Me.TxtCnt500.Text = "0"
        Me.TxtCnt500.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt100
        '
        Me.TxtCnt100.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt100.Location = New System.Drawing.Point(365, 110)
        Me.TxtCnt100.Name = "TxtCnt100"
        Me.TxtCnt100.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt100.TabIndex = 31
        Me.TxtCnt100.Text = "0"
        Me.TxtCnt100.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt50
        '
        Me.TxtCnt50.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt50.Location = New System.Drawing.Point(365, 156)
        Me.TxtCnt50.Name = "TxtCnt50"
        Me.TxtCnt50.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt50.TabIndex = 32
        Me.TxtCnt50.Text = "0"
        Me.TxtCnt50.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt10
        '
        Me.TxtCnt10.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt10.Location = New System.Drawing.Point(365, 201)
        Me.TxtCnt10.Name = "TxtCnt10"
        Me.TxtCnt10.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt10.TabIndex = 33
        Me.TxtCnt10.Text = " 0"
        Me.TxtCnt10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt1000
        '
        Me.TxtCnt1000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt1000.Location = New System.Drawing.Point(101, 247)
        Me.TxtCnt1000.Name = "TxtCnt1000"
        Me.TxtCnt1000.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt1000.TabIndex = 29
        Me.TxtCnt1000.Text = "0"
        Me.TxtCnt1000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt20000
        '
        Me.TxtCnt20000.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt20000.Location = New System.Drawing.Point(101, 63)
        Me.TxtCnt20000.Name = "TxtCnt20000"
        Me.TxtCnt20000.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt20000.TabIndex = 25
        Me.TxtCnt20000.Text = "0"
        Me.TxtCnt20000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt10000
        '
        Me.TxtCnt10000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt10000.Location = New System.Drawing.Point(101, 110)
        Me.TxtCnt10000.Name = "TxtCnt10000"
        Me.TxtCnt10000.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt10000.TabIndex = 26
        Me.TxtCnt10000.Text = "0"
        Me.TxtCnt10000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt5000
        '
        Me.TxtCnt5000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt5000.Location = New System.Drawing.Point(101, 156)
        Me.TxtCnt5000.Name = "TxtCnt5000"
        Me.TxtCnt5000.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt5000.TabIndex = 27
        Me.TxtCnt5000.Text = "0"
        Me.TxtCnt5000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCnt2000
        '
        Me.TxtCnt2000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCnt2000.Location = New System.Drawing.Point(101, 201)
        Me.TxtCnt2000.Name = "TxtCnt2000"
        Me.TxtCnt2000.Size = New System.Drawing.Size(51, 29)
        Me.TxtCnt2000.TabIndex = 28
        Me.TxtCnt2000.Text = " 0"
        Me.TxtCnt2000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtMnt1000
        '
        Me.TxtMnt1000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt1000.Location = New System.Drawing.Point(159, 248)
        Me.TxtMnt1000.Name = "TxtMnt1000"
        Me.TxtMnt1000.Size = New System.Drawing.Size(84, 29)
        Me.TxtMnt1000.TabIndex = 13
        Me.TxtMnt1000.Text = "0"
        Me.TxtMnt1000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Btn20000
        '
        Me.Btn20000.BackgroundImage = CType(resources.GetObject("Btn20000.BackgroundImage"), System.Drawing.Image)
        Me.Btn20000.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn20000.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn20000.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn20000.Location = New System.Drawing.Point(10, 58)
        Me.Btn20000.Name = "Btn20000"
        Me.Btn20000.Size = New System.Drawing.Size(85, 40)
        Me.Btn20000.TabIndex = 0
        Me.Btn20000.UseVisualStyleBackColor = True
        '
        'TxtMnt20000
        '
        Me.TxtMnt20000.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt20000.Location = New System.Drawing.Point(158, 63)
        Me.TxtMnt20000.Name = "TxtMnt20000"
        Me.TxtMnt20000.Size = New System.Drawing.Size(85, 29)
        Me.TxtMnt20000.TabIndex = 5
        Me.TxtMnt20000.Text = "0"
        Me.TxtMnt20000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Btn10000
        '
        Me.Btn10000.BackgroundImage = CType(resources.GetObject("Btn10000.BackgroundImage"), System.Drawing.Image)
        Me.Btn10000.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn10000.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn10000.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn10000.Location = New System.Drawing.Point(10, 106)
        Me.Btn10000.Name = "Btn10000"
        Me.Btn10000.Size = New System.Drawing.Size(85, 40)
        Me.Btn10000.TabIndex = 6
        Me.Btn10000.UseVisualStyleBackColor = True
        '
        'Btn5000
        '
        Me.Btn5000.BackgroundImage = CType(resources.GetObject("Btn5000.BackgroundImage"), System.Drawing.Image)
        Me.Btn5000.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn5000.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn5000.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn5000.Location = New System.Drawing.Point(10, 152)
        Me.Btn5000.Name = "Btn5000"
        Me.Btn5000.Size = New System.Drawing.Size(85, 40)
        Me.Btn5000.TabIndex = 7
        Me.Btn5000.UseVisualStyleBackColor = True
        '
        'Btn2000
        '
        Me.Btn2000.BackgroundImage = CType(resources.GetObject("Btn2000.BackgroundImage"), System.Drawing.Image)
        Me.Btn2000.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn2000.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn2000.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn2000.Location = New System.Drawing.Point(10, 198)
        Me.Btn2000.Name = "Btn2000"
        Me.Btn2000.Size = New System.Drawing.Size(85, 40)
        Me.Btn2000.TabIndex = 8
        Me.Btn2000.UseVisualStyleBackColor = True
        '
        'Btn1000
        '
        Me.Btn1000.BackgroundImage = CType(resources.GetObject("Btn1000.BackgroundImage"), System.Drawing.Image)
        Me.Btn1000.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.Btn1000.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn1000.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn1000.Location = New System.Drawing.Point(10, 244)
        Me.Btn1000.Name = "Btn1000"
        Me.Btn1000.Size = New System.Drawing.Size(85, 40)
        Me.Btn1000.TabIndex = 9
        Me.Btn1000.UseVisualStyleBackColor = True
        '
        'TxtMnt10000
        '
        Me.TxtMnt10000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt10000.Location = New System.Drawing.Point(158, 110)
        Me.TxtMnt10000.Name = "TxtMnt10000"
        Me.TxtMnt10000.Size = New System.Drawing.Size(85, 29)
        Me.TxtMnt10000.TabIndex = 10
        Me.TxtMnt10000.Text = "0"
        Me.TxtMnt10000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtMnt10
        '
        Me.TxtMnt10.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt10.Location = New System.Drawing.Point(422, 202)
        Me.TxtMnt10.Name = "TxtMnt10"
        Me.TxtMnt10.Size = New System.Drawing.Size(85, 29)
        Me.TxtMnt10.TabIndex = 24
        Me.TxtMnt10.Text = " 0"
        Me.TxtMnt10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtMnt5000
        '
        Me.TxtMnt5000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt5000.Location = New System.Drawing.Point(159, 156)
        Me.TxtMnt5000.Name = "TxtMnt5000"
        Me.TxtMnt5000.Size = New System.Drawing.Size(84, 29)
        Me.TxtMnt5000.TabIndex = 11
        Me.TxtMnt5000.Text = "0"
        Me.TxtMnt5000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtMnt50
        '
        Me.TxtMnt50.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt50.Location = New System.Drawing.Point(422, 156)
        Me.TxtMnt50.Name = "TxtMnt50"
        Me.TxtMnt50.Size = New System.Drawing.Size(85, 29)
        Me.TxtMnt50.TabIndex = 23
        Me.TxtMnt50.Text = "0"
        Me.TxtMnt50.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtMnt2000
        '
        Me.TxtMnt2000.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt2000.Location = New System.Drawing.Point(159, 202)
        Me.TxtMnt2000.Name = "TxtMnt2000"
        Me.TxtMnt2000.Size = New System.Drawing.Size(84, 29)
        Me.TxtMnt2000.TabIndex = 12
        Me.TxtMnt2000.Text = " 0"
        Me.TxtMnt2000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtMnt100
        '
        Me.TxtMnt100.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt100.Location = New System.Drawing.Point(422, 110)
        Me.TxtMnt100.Name = "TxtMnt100"
        Me.TxtMnt100.Size = New System.Drawing.Size(85, 29)
        Me.TxtMnt100.TabIndex = 22
        Me.TxtMnt100.Text = "0"
        Me.TxtMnt100.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Btn100
        '
        Me.Btn100.BackgroundImage = CType(resources.GetObject("Btn100.BackgroundImage"), System.Drawing.Image)
        Me.Btn100.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Btn100.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn100.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn100.Location = New System.Drawing.Point(274, 107)
        Me.Btn100.Name = "Btn100"
        Me.Btn100.Size = New System.Drawing.Size(85, 40)
        Me.Btn100.TabIndex = 19
        Me.Btn100.UseVisualStyleBackColor = True
        '
        'Btn10
        '
        Me.Btn10.BackgroundImage = CType(resources.GetObject("Btn10.BackgroundImage"), System.Drawing.Image)
        Me.Btn10.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Btn10.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn10.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn10.Location = New System.Drawing.Point(274, 199)
        Me.Btn10.Name = "Btn10"
        Me.Btn10.Size = New System.Drawing.Size(85, 40)
        Me.Btn10.TabIndex = 21
        Me.Btn10.UseVisualStyleBackColor = True
        '
        'Btn500
        '
        Me.Btn500.BackgroundImage = CType(resources.GetObject("Btn500.BackgroundImage"), System.Drawing.Image)
        Me.Btn500.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Btn500.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn500.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn500.Location = New System.Drawing.Point(274, 58)
        Me.Btn500.Name = "Btn500"
        Me.Btn500.Size = New System.Drawing.Size(85, 40)
        Me.Btn500.TabIndex = 17
        Me.Btn500.UseVisualStyleBackColor = True
        '
        'Btn50
        '
        Me.Btn50.BackgroundImage = CType(resources.GetObject("Btn50.BackgroundImage"), System.Drawing.Image)
        Me.Btn50.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Btn50.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Btn50.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Btn50.Location = New System.Drawing.Point(274, 153)
        Me.Btn50.Name = "Btn50"
        Me.Btn50.Size = New System.Drawing.Size(85, 40)
        Me.Btn50.TabIndex = 20
        Me.Btn50.UseVisualStyleBackColor = True
        '
        'TxtMnt500
        '
        Me.TxtMnt500.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtMnt500.Location = New System.Drawing.Point(422, 63)
        Me.TxtMnt500.Name = "TxtMnt500"
        Me.TxtMnt500.Size = New System.Drawing.Size(85, 29)
        Me.TxtMnt500.TabIndex = 18
        Me.TxtMnt500.Text = "0"
        Me.TxtMnt500.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.TxtCredito)
        Me.GroupBox2.Controls.Add(Me.TxtCheque)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.TxtDebito)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.TxtTransferencia)
        Me.GroupBox2.Location = New System.Drawing.Point(556, 71)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(303, 166)
        Me.GroupBox2.TabIndex = 34
        Me.GroupBox2.TabStop = False
        '
        'TxtCredito
        '
        Me.TxtCredito.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCredito.Location = New System.Drawing.Point(189, 126)
        Me.TxtCredito.Name = "TxtCredito"
        Me.TxtCredito.Size = New System.Drawing.Size(108, 29)
        Me.TxtCredito.TabIndex = 32
        Me.TxtCredito.Text = "0"
        Me.TxtCredito.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCheque
        '
        Me.TxtCheque.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtCheque.Location = New System.Drawing.Point(189, 21)
        Me.TxtCheque.Name = "TxtCheque"
        Me.TxtCheque.Size = New System.Drawing.Size(108, 29)
        Me.TxtCheque.TabIndex = 26
        Me.TxtCheque.Text = "0"
        Me.TxtCheque.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(33, 131)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(86, 17)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "T. CREDITO"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(33, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(66, 17)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "CHEQUE"
        '
        'TxtDebito
        '
        Me.TxtDebito.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtDebito.Location = New System.Drawing.Point(189, 91)
        Me.TxtDebito.Name = "TxtDebito"
        Me.TxtDebito.Size = New System.Drawing.Size(108, 29)
        Me.TxtDebito.TabIndex = 30
        Me.TxtDebito.Text = "0"
        Me.TxtDebito.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(33, 61)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(122, 17)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = "TRANSFERENCIA"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(33, 96)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(76, 17)
        Me.Label4.TabIndex = 29
        Me.Label4.Text = "T. DEBITO"
        '
        'TxtTransferencia
        '
        Me.TxtTransferencia.Font = New System.Drawing.Font("Arial", 14.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtTransferencia.Location = New System.Drawing.Point(189, 56)
        Me.TxtTransferencia.Name = "TxtTransferencia"
        Me.TxtTransferencia.Size = New System.Drawing.Size(108, 29)
        Me.TxtTransferencia.TabIndex = 28
        Me.TxtTransferencia.Text = "0"
        Me.TxtTransferencia.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'PrintDocument
        '
        '
        'Depositos
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(895, 455)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "Depositos"
        Me.Text = "Depositos"
        Me.TopMost = True
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TxtMnt20000 As TextBox
    Friend WithEvents Btn20000 As Button
    Friend WithEvents TxtMnt1000 As TextBox
    Friend WithEvents TxtMnt2000 As TextBox
    Friend WithEvents TxtMnt5000 As TextBox
    Friend WithEvents TxtMnt10000 As TextBox
    Friend WithEvents Btn1000 As Button
    Friend WithEvents Btn2000 As Button
    Friend WithEvents Btn5000 As Button
    Friend WithEvents Btn10000 As Button
    Friend WithEvents BtnAceptar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents CmbVendedor As ComboBox
    Friend WithEvents TxtMnt10 As TextBox
    Friend WithEvents TxtMnt50 As TextBox
    Friend WithEvents TxtMnt100 As TextBox
    Friend WithEvents Btn10 As Button
    Friend WithEvents Btn50 As Button
    Friend WithEvents Btn100 As Button
    Friend WithEvents TxtMnt500 As TextBox
    Friend WithEvents Btn500 As Button
    Friend WithEvents TxtCredito As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtDebito As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtTransferencia As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtCheque As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents TxtCnt1000 As TextBox
    Friend WithEvents TxtCnt20000 As TextBox
    Friend WithEvents TxtCnt10000 As TextBox
    Friend WithEvents TxtCnt5000 As TextBox
    Friend WithEvents TxtCnt2000 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtCnt500 As TextBox
    Friend WithEvents TxtCnt100 As TextBox
    Friend WithEvents TxtCnt50 As TextBox
    Friend WithEvents TxtCnt10 As TextBox
    Friend WithEvents TxtTotalDepositos As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents PrintDocument As Printing.PrintDocument
End Class
