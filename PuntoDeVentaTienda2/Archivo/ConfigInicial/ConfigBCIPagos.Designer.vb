<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfigBCIPagos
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
        Me.CheckActiva = New System.Windows.Forms.CheckBox()
        Me.GuardarPOS = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Cajas = New System.Windows.Forms.ComboBox()
        Me.Txt_Descripcion = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Txt_POS_ID = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LblID_POS = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.BtnEnviar = New System.Windows.Forms.Button()
        Me.DataPOS = New System.Windows.Forms.DataGridView()
        Me.id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.POS_ID = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Descripcion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Caja = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Activa = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Txt_Url = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        CType(Me.DataPOS,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'CheckActiva
        '
        Me.CheckActiva.AutoSize = true
        Me.CheckActiva.Location = New System.Drawing.Point(351, 158)
        Me.CheckActiva.Name = "CheckActiva"
        Me.CheckActiva.Size = New System.Drawing.Size(56, 17)
        Me.CheckActiva.TabIndex = 51
        Me.CheckActiva.Text = "Activa"
        Me.CheckActiva.UseVisualStyleBackColor = true
        '
        'GuardarPOS
        '
        Me.GuardarPOS.Location = New System.Drawing.Point(351, 192)
        Me.GuardarPOS.Name = "GuardarPOS"
        Me.GuardarPOS.Size = New System.Drawing.Size(112, 26)
        Me.GuardarPOS.TabIndex = 50
        Me.GuardarPOS.Text = "Agregar POS"
        Me.GuardarPOS.UseVisualStyleBackColor = true
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label6.Location = New System.Drawing.Point(13, 193)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(45, 20)
        Me.Label6.TabIndex = 49
        Me.Label6.Text = "Caja:"
        '
        'Cajas
        '
        Me.Cajas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Cajas.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Cajas.FormattingEnabled = true
        Me.Cajas.Items.AddRange(New Object() {"SI", "NO"})
        Me.Cajas.Location = New System.Drawing.Point(115, 190)
        Me.Cajas.Name = "Cajas"
        Me.Cajas.Size = New System.Drawing.Size(185, 28)
        Me.Cajas.TabIndex = 48
        '
        'Txt_Descripcion
        '
        Me.Txt_Descripcion.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Txt_Descripcion.Location = New System.Drawing.Point(115, 158)
        Me.Txt_Descripcion.Name = "Txt_Descripcion"
        Me.Txt_Descripcion.Size = New System.Drawing.Size(185, 26)
        Me.Txt_Descripcion.TabIndex = 46
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label5.Location = New System.Drawing.Point(13, 164)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 20)
        Me.Label5.TabIndex = 47
        Me.Label5.Text = "Descripción:"
        '
        'Txt_POS_ID
        '
        Me.Txt_POS_ID.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Txt_POS_ID.Location = New System.Drawing.Point(115, 126)
        Me.Txt_POS_ID.Name = "Txt_POS_ID"
        Me.Txt_POS_ID.Size = New System.Drawing.Size(185, 26)
        Me.Txt_POS_ID.TabIndex = 44
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label4.Location = New System.Drawing.Point(13, 132)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 20)
        Me.Label4.TabIndex = 45
        Me.Label4.Text = "POS_ID:"
        '
        'LblID_POS
        '
        Me.LblID_POS.AutoSize = true
        Me.LblID_POS.Location = New System.Drawing.Point(169, 100)
        Me.LblID_POS.Name = "LblID_POS"
        Me.LblID_POS.Size = New System.Drawing.Size(0, 13)
        Me.LblID_POS.TabIndex = 43
        Me.LblID_POS.Visible = false
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 89)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(136, 25)
        Me.Label3.TabIndex = 42
        Me.Label3.Text = "Agregar POS:"
        '
        'BtnEnviar
        '
        Me.BtnEnviar.Location = New System.Drawing.Point(351, 52)
        Me.BtnEnviar.Name = "BtnEnviar"
        Me.BtnEnviar.Size = New System.Drawing.Size(112, 26)
        Me.BtnEnviar.TabIndex = 41
        Me.BtnEnviar.Text = "Guardar"
        Me.BtnEnviar.UseVisualStyleBackColor = true
        '
        'DataPOS
        '
        Me.DataPOS.AllowUserToAddRows = false
        Me.DataPOS.AllowUserToDeleteRows = false
        Me.DataPOS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataPOS.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id, Me.POS_ID, Me.Descripcion, Me.Caja, Me.Activa})
        Me.DataPOS.Location = New System.Drawing.Point(13, 224)
        Me.DataPOS.Name = "DataPOS"
        Me.DataPOS.ReadOnly = true
        Me.DataPOS.Size = New System.Drawing.Size(450, 135)
        Me.DataPOS.TabIndex = 40
        '
        'id
        '
        Me.id.HeaderText = "id"
        Me.id.Name = "id"
        Me.id.ReadOnly = true
        Me.id.Width = 30
        '
        'POS_ID
        '
        Me.POS_ID.HeaderText = "POS_ID"
        Me.POS_ID.Name = "POS_ID"
        Me.POS_ID.ReadOnly = true
        '
        'Descripcion
        '
        Me.Descripcion.HeaderText = "Descripcion"
        Me.Descripcion.Name = "Descripcion"
        Me.Descripcion.ReadOnly = true
        Me.Descripcion.Width = 200
        '
        'Caja
        '
        Me.Caja.HeaderText = "Caja"
        Me.Caja.Name = "Caja"
        Me.Caja.ReadOnly = true
        Me.Caja.Width = 30
        '
        'Activa
        '
        Me.Activa.HeaderText = "Activa"
        Me.Activa.Name = "Activa"
        Me.Activa.ReadOnly = true
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(238, 25)
        Me.Label1.TabIndex = 39
        Me.Label1.Text = "Configuración BCI Pagos:"
        '
        'Txt_Url
        '
        Me.Txt_Url.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Txt_Url.Location = New System.Drawing.Point(115, 52)
        Me.Txt_Url.Name = "Txt_Url"
        Me.Txt_Url.Size = New System.Drawing.Size(185, 26)
        Me.Txt_Url.TabIndex = 37
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label2.Location = New System.Drawing.Point(9, 55)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(33, 20)
        Me.Label2.TabIndex = 38
        Me.Label2.Text = "Url:"
        '
        'ConfigBCIPagos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(474, 373)
        Me.Controls.Add(Me.CheckActiva)
        Me.Controls.Add(Me.GuardarPOS)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Cajas)
        Me.Controls.Add(Me.Txt_Descripcion)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Txt_POS_ID)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.LblID_POS)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.BtnEnviar)
        Me.Controls.Add(Me.DataPOS)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Txt_Url)
        Me.Controls.Add(Me.Label2)
        Me.Name = "ConfigBCIPagos"
        Me.Text = "ConfigBCIPagos"
        CType(Me.DataPOS,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents CheckActiva As CheckBox
    Friend WithEvents GuardarPOS As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Cajas As ComboBox
    Friend WithEvents Txt_Descripcion As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Txt_POS_ID As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents LblID_POS As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnEnviar As Button
    Friend WithEvents DataPOS As DataGridView
    Friend WithEvents id As DataGridViewTextBoxColumn
    Friend WithEvents POS_ID As DataGridViewTextBoxColumn
    Friend WithEvents Descripcion As DataGridViewTextBoxColumn
    Friend WithEvents Caja As DataGridViewTextBoxColumn
    Friend WithEvents Activa As DataGridViewTextBoxColumn
    Friend WithEvents Label1 As Label
    Friend WithEvents Txt_Url As TextBox
    Friend WithEvents Label2 As Label
End Class
