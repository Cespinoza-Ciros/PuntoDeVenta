<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Solicitante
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmbSolicitantes = New System.Windows.Forms.ComboBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.TxtSolicitanteRut = New System.Windows.Forms.TextBox()
        Me.TxtSolicitanteDv = New System.Windows.Forms.TextBox()
        Me.BtnAceptar = New System.Windows.Forms.Button()
        Me.BtnSalir = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.DgvSolicitantes = New System.Windows.Forms.DataGridView()
        Me.rut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dv = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.nombre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DgvSolicitantes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(32, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(56, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Solicitante"
        '
        'CmbSolicitantes
        '
        Me.CmbSolicitantes.FormattingEnabled = True
        Me.CmbSolicitantes.Location = New System.Drawing.Point(90, 19)
        Me.CmbSolicitantes.Name = "CmbSolicitantes"
        Me.CmbSolicitantes.Size = New System.Drawing.Size(123, 21)
        Me.CmbSolicitantes.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(32, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(39, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "R.U.T."
        '
        'TxtSolicitanteRut
        '
        Me.TxtSolicitanteRut.Location = New System.Drawing.Point(90, 43)
        Me.TxtSolicitanteRut.Name = "TxtSolicitanteRut"
        Me.TxtSolicitanteRut.Size = New System.Drawing.Size(86, 20)
        Me.TxtSolicitanteRut.TabIndex = 3
        '
        'TxtSolicitanteDv
        '
        Me.TxtSolicitanteDv.Location = New System.Drawing.Point(181, 43)
        Me.TxtSolicitanteDv.Name = "TxtSolicitanteDv"
        Me.TxtSolicitanteDv.Size = New System.Drawing.Size(32, 20)
        Me.TxtSolicitanteDv.TabIndex = 4
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(173, 238)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(64, 20)
        Me.BtnAceptar.TabIndex = 5
        Me.BtnAceptar.Text = "Aceptar"
        Me.BtnAceptar.UseVisualStyleBackColor = True
        '
        'BtnSalir
        '
        Me.BtnSalir.Location = New System.Drawing.Point(243, 238)
        Me.BtnSalir.Name = "BtnSalir"
        Me.BtnSalir.Size = New System.Drawing.Size(64, 20)
        Me.BtnSalir.TabIndex = 6
        Me.BtnSalir.Text = "Salir"
        Me.BtnSalir.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TxtSolicitanteRut)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.CmbSolicitantes)
        Me.GroupBox1.Controls.Add(Me.TxtSolicitanteDv)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Location = New System.Drawing.Point(10, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(305, 78)
        Me.GroupBox1.TabIndex = 7
        Me.GroupBox1.TabStop = False
        '
        'DgvSolicitantes
        '
        Me.DgvSolicitantes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvSolicitantes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.rut, Me.dv, Me.nombre})
        Me.DgvSolicitantes.Location = New System.Drawing.Point(10, 94)
        Me.DgvSolicitantes.Name = "DgvSolicitantes"
        Me.DgvSolicitantes.RowHeadersVisible = False
        Me.DgvSolicitantes.Size = New System.Drawing.Size(305, 138)
        Me.DgvSolicitantes.TabIndex = 8
        '
        'rut
        '
        Me.rut.Frozen = True
        Me.rut.HeaderText = "Rut"
        Me.rut.Name = "rut"
        Me.rut.ReadOnly = True
        '
        'dv
        '
        Me.dv.Frozen = True
        Me.dv.HeaderText = "DV"
        Me.dv.Name = "dv"
        Me.dv.ReadOnly = True
        Me.dv.Width = 50
        '
        'nombre
        '
        Me.nombre.Frozen = True
        Me.nombre.HeaderText = "Nombre"
        Me.nombre.Name = "nombre"
        Me.nombre.ReadOnly = True
        Me.nombre.Width = 200
        '
        'Solicitante
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(319, 266)
        Me.Controls.Add(Me.DgvSolicitantes)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.BtnSalir)
        Me.Controls.Add(Me.BtnAceptar)
        Me.Name = "Solicitante"
        Me.Text = "Registro Solicitante"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DgvSolicitantes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents CmbSolicitantes As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtSolicitanteRut As TextBox
    Friend WithEvents TxtSolicitanteDv As TextBox
    Friend WithEvents BtnAceptar As Button
    Friend WithEvents BtnSalir As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DgvSolicitantes As DataGridView
    Friend WithEvents rut As DataGridViewTextBoxColumn
    Friend WithEvents dv As DataGridViewTextBoxColumn
    Friend WithEvents nombre As DataGridViewTextBoxColumn
End Class
