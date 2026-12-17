<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Promociones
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.ChkInactivas = New System.Windows.Forms.CheckBox()
        Me.BtnNuevaPromo = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtBusqueda = New System.Windows.Forms.TextBox()
        Me.DgvPromociones = New System.Windows.Forms.DataGridView()
        Me.id = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Nombre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.precio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.finicio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ftermino = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.activa = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.LblCountFilas = New System.Windows.Forms.Label()
        Me.Panel1.SuspendLayout()
        CType(Me.DgvPromociones, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ChkInactivas)
        Me.Panel1.Controls.Add(Me.BtnNuevaPromo)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.TxtBusqueda)
        Me.Panel1.Controls.Add(Me.DgvPromociones)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(684, 282)
        Me.Panel1.TabIndex = 0
        '
        'ChkInactivas
        '
        Me.ChkInactivas.AutoSize = True
        Me.ChkInactivas.Location = New System.Drawing.Point(359, 16)
        Me.ChkInactivas.Name = "ChkInactivas"
        Me.ChkInactivas.Size = New System.Drawing.Size(107, 17)
        Me.ChkInactivas.TabIndex = 4
        Me.ChkInactivas.Text = "Mostrar Inactivas"
        Me.ChkInactivas.UseVisualStyleBackColor = True
        '
        'BtnNuevaPromo
        '
        Me.BtnNuevaPromo.Location = New System.Drawing.Point(530, 6)
        Me.BtnNuevaPromo.Name = "BtnNuevaPromo"
        Me.BtnNuevaPromo.Size = New System.Drawing.Size(133, 33)
        Me.BtnNuevaPromo.TabIndex = 3
        Me.BtnNuevaPromo.Text = "Nueva Promoción"
        Me.BtnNuevaPromo.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(3, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "Búsqueda"
        '
        'TxtBusqueda
        '
        Me.TxtBusqueda.Location = New System.Drawing.Point(64, 13)
        Me.TxtBusqueda.Name = "TxtBusqueda"
        Me.TxtBusqueda.Size = New System.Drawing.Size(261, 20)
        Me.TxtBusqueda.TabIndex = 1
        '
        'DgvPromociones
        '
        Me.DgvPromociones.AllowUserToAddRows = False
        Me.DgvPromociones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvPromociones.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.id, Me.Nombre, Me.precio, Me.finicio, Me.ftermino, Me.activa})
        Me.DgvPromociones.Location = New System.Drawing.Point(3, 47)
        Me.DgvPromociones.Name = "DgvPromociones"
        Me.DgvPromociones.RowHeadersVisible = False
        Me.DgvPromociones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvPromociones.Size = New System.Drawing.Size(678, 235)
        Me.DgvPromociones.TabIndex = 0
        '
        'id
        '
        Me.id.Frozen = True
        Me.id.HeaderText = "Código"
        Me.id.Name = "id"
        Me.id.ReadOnly = True
        Me.id.Width = 50
        '
        'Nombre
        '
        Me.Nombre.Frozen = True
        Me.Nombre.HeaderText = "Nombre"
        Me.Nombre.Name = "Nombre"
        Me.Nombre.ReadOnly = True
        Me.Nombre.Width = 200
        '
        'precio
        '
        Me.precio.Frozen = True
        Me.precio.HeaderText = "Precio"
        Me.precio.Name = "precio"
        Me.precio.ReadOnly = True
        '
        'finicio
        '
        Me.finicio.Frozen = True
        Me.finicio.HeaderText = "Fecha Inicio"
        Me.finicio.Name = "finicio"
        Me.finicio.Width = 130
        '
        'ftermino
        '
        Me.ftermino.Frozen = True
        Me.ftermino.HeaderText = "Fecha Termino"
        Me.ftermino.Name = "ftermino"
        Me.ftermino.ReadOnly = True
        Me.ftermino.Width = 130
        '
        'activa
        '
        Me.activa.Frozen = True
        Me.activa.HeaderText = "Activa"
        Me.activa.Name = "activa"
        Me.activa.ReadOnly = True
        Me.activa.Width = 50
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Location = New System.Drawing.Point(573, 312)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(120, 26)
        Me.BtnCerrar.TabIndex = 0
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = True
        '
        'LblCountFilas
        '
        Me.LblCountFilas.AutoSize = True
        Me.LblCountFilas.Location = New System.Drawing.Point(12, 297)
        Me.LblCountFilas.Name = "LblCountFilas"
        Me.LblCountFilas.Size = New System.Drawing.Size(130, 13)
        Me.LblCountFilas.TabIndex = 1
        Me.LblCountFilas.Text = "Mostrando X promociones"
        '
        'Promociones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(708, 350)
        Me.ControlBox = False
        Me.Controls.Add(Me.LblCountFilas)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Promociones"
        Me.Text = "Promociones"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.DgvPromociones, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents DgvPromociones As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtBusqueda As TextBox
    Friend WithEvents BtnNuevaPromo As Button
    Friend WithEvents ChkInactivas As CheckBox
    Friend WithEvents LblCountFilas As Label
    Friend WithEvents id As DataGridViewTextBoxColumn
    Friend WithEvents Nombre As DataGridViewTextBoxColumn
    Friend WithEvents precio As DataGridViewTextBoxColumn
    Friend WithEvents finicio As DataGridViewTextBoxColumn
    Friend WithEvents ftermino As DataGridViewTextBoxColumn
    Friend WithEvents activa As DataGridViewTextBoxColumn
End Class
