<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AgregarCliente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AgregarCliente))
        Me.TxtBusqueda = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.BtnCambiarClienteSeleccionado = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.BtnSeleccionar = New System.Windows.Forms.Button()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.LblClienteRSocial = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LblClienteRut = New System.Windows.Forms.Label()
        Me.DgvClientes = New System.Windows.Forms.DataGridView()
        Me.idrut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.rut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.rsocial = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Panel1.SuspendLayout
        Me.TableLayoutPanel1.SuspendLayout
        CType(Me.DgvClientes,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'TxtBusqueda
        '
        Me.TxtBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtBusqueda.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtBusqueda.ForeColor = System.Drawing.Color.DimGray
        Me.TxtBusqueda.Location = New System.Drawing.Point(133, 5)
        Me.TxtBusqueda.Margin = New System.Windows.Forms.Padding(5)
        Me.TxtBusqueda.Name = "TxtBusqueda"
        Me.TxtBusqueda.Size = New System.Drawing.Size(289, 23)
        Me.TxtBusqueda.TabIndex = 1
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.BtnCambiarClienteSeleccionado)
        Me.Panel1.Controls.Add(Me.BtnCancelar)
        Me.Panel1.Controls.Add(Me.BtnSeleccionar)
        Me.Panel1.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel1.Controls.Add(Me.DgvClientes)
        Me.Panel1.Controls.Add(Me.TxtBusqueda)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(472, 337)
        Me.Panel1.TabIndex = 8
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(10, 10)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 13)
        Me.Label3.TabIndex = 26
        Me.Label3.Text = "Buscar Clientes:"
        '
        'BtnCambiarClienteSeleccionado
        '
        Me.BtnCambiarClienteSeleccionado.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.BtnCambiarClienteSeleccionado.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.BtnCambiarClienteSeleccionado.BackgroundImage = CType(resources.GetObject("BtnCambiarClienteSeleccionado.BackgroundImage"),System.Drawing.Image)
        Me.BtnCambiarClienteSeleccionado.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.BtnCambiarClienteSeleccionado.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCambiarClienteSeleccionado.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.BtnCambiarClienteSeleccionado.FlatAppearance.BorderSize = 0
        Me.BtnCambiarClienteSeleccionado.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCambiarClienteSeleccionado.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCambiarClienteSeleccionado.ForeColor = System.Drawing.Color.White
        Me.BtnCambiarClienteSeleccionado.Location = New System.Drawing.Point(430, 5)
        Me.BtnCambiarClienteSeleccionado.Name = "BtnCambiarClienteSeleccionado"
        Me.BtnCambiarClienteSeleccionado.Size = New System.Drawing.Size(37, 23)
        Me.BtnCambiarClienteSeleccionado.TabIndex = 25
        Me.BtnCambiarClienteSeleccionado.UseVisualStyleBackColor = false
        '
        'BtnCancelar
        '
        Me.BtnCancelar.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.BtnCancelar.FlatAppearance.BorderSize = 0
        Me.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCancelar.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCancelar.ForeColor = System.Drawing.Color.White
        Me.BtnCancelar.Location = New System.Drawing.Point(235, 301)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(232, 28)
        Me.BtnCancelar.TabIndex = 11
        Me.BtnCancelar.Text = "CANCELAR"
        Me.BtnCancelar.UseVisualStyleBackColor = false
        '
        'BtnSeleccionar
        '
        Me.BtnSeleccionar.BackColor = System.Drawing.Color.DodgerBlue
        Me.BtnSeleccionar.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.BtnSeleccionar.FlatAppearance.BorderSize = 0
        Me.BtnSeleccionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSeleccionar.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnSeleccionar.ForeColor = System.Drawing.Color.White
        Me.BtnSeleccionar.Location = New System.Drawing.Point(5, 301)
        Me.BtnSeleccionar.Name = "BtnSeleccionar"
        Me.BtnSeleccionar.Size = New System.Drawing.Size(224, 28)
        Me.BtnSeleccionar.TabIndex = 10
        Me.BtnSeleccionar.Text = "SELECCIONAR"
        Me.BtnSeleccionar.UseVisualStyleBackColor = false
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Outset
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.55682!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 72.44318!))
        Me.TableLayoutPanel1.Controls.Add(Me.LblClienteRSocial, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Label2, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.LblClienteRut, 1, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(5, 32)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(464, 51)
        Me.TableLayoutPanel1.TabIndex = 9
        '
        'LblClienteRSocial
        '
        Me.LblClienteRSocial.Location = New System.Drawing.Point(133, 26)
        Me.LblClienteRSocial.Name = "LblClienteRSocial"
        Me.LblClienteRSocial.Size = New System.Drawing.Size(326, 23)
        Me.LblClienteRSocial.TabIndex = 3
        Me.LblClienteRSocial.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(5, 2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(24, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Rut"
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(5, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Razón Social"
        '
        'LblClienteRut
        '
        Me.LblClienteRut.Location = New System.Drawing.Point(133, 2)
        Me.LblClienteRut.Name = "LblClienteRut"
        Me.LblClienteRut.Size = New System.Drawing.Size(326, 22)
        Me.LblClienteRut.TabIndex = 2
        Me.LblClienteRut.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DgvClientes
        '
        Me.DgvClientes.AllowUserToAddRows = false
        Me.DgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvClientes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.idrut, Me.rut, Me.rsocial})
        Me.DgvClientes.Location = New System.Drawing.Point(5, 89)
        Me.DgvClientes.Name = "DgvClientes"
        Me.DgvClientes.RowHeadersVisible = false
        Me.DgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvClientes.Size = New System.Drawing.Size(464, 206)
        Me.DgvClientes.TabIndex = 8
        '
        'idrut
        '
        Me.idrut.Frozen = true
        Me.idrut.HeaderText = "idrut"
        Me.idrut.Name = "idrut"
        Me.idrut.ReadOnly = true
        Me.idrut.Visible = false
        '
        'rut
        '
        Me.rut.Frozen = true
        Me.rut.HeaderText = "Rut"
        Me.rut.Name = "rut"
        Me.rut.ReadOnly = true
        '
        'rsocial
        '
        Me.rsocial.Frozen = true
        Me.rsocial.HeaderText = "Razón Social"
        Me.rsocial.Name = "rsocial"
        Me.rsocial.ReadOnly = true
        Me.rsocial.Width = 360
        '
        'AgregarCliente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(472, 337)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "AgregarCliente"
        Me.Text = "Sistema Cajero - Selección de Clientes"
        Me.TopMost = true
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.TableLayoutPanel1.PerformLayout
        CType(Me.DgvClientes,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents TxtBusqueda As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents DgvClientes As DataGridView
    Friend WithEvents BtnSeleccionar As Button
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents idrut As DataGridViewTextBoxColumn
    Friend WithEvents rut As DataGridViewTextBoxColumn
    Friend WithEvents rsocial As DataGridViewTextBoxColumn
    Friend WithEvents LblClienteRSocial As Label
    Friend WithEvents LblClienteRut As Label
    Friend WithEvents BtnCambiarClienteSeleccionado As Button
    Friend WithEvents Label3 As Label
End Class
