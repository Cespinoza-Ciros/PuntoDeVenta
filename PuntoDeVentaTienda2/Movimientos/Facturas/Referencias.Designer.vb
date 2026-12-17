<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Referencias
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
        Me.components = New System.ComponentModel.Container()
        Me.DgvReferencias = New System.Windows.Forms.DataGridView()
        Me.tipodocumento = New System.Windows.Forms.DataGridViewComboBoxColumn()
        Me.folio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.BtnLimpiar = New System.Windows.Forms.Button()
        Me.BSComboValues = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.DgvReferencias,System.ComponentModel.ISupportInitialize).BeginInit
        CType(Me.BSComboValues,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'DgvReferencias
        '
        Me.DgvReferencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvReferencias.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.tipodocumento, Me.folio, Me.fecha})
        Me.DgvReferencias.Location = New System.Drawing.Point(10, 10)
        Me.DgvReferencias.Name = "DgvReferencias"
        Me.DgvReferencias.Size = New System.Drawing.Size(484, 292)
        Me.DgvReferencias.TabIndex = 0
        '
        'tipodocumento
        '
        Me.tipodocumento.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox
        Me.tipodocumento.Frozen = true
        Me.tipodocumento.HeaderText = "Tipo Documento"
        Me.tipodocumento.Name = "tipodocumento"
        Me.tipodocumento.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.tipodocumento.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.tipodocumento.Width = 200
        '
        'folio
        '
        Me.folio.Frozen = true
        Me.folio.HeaderText = "Folio"
        Me.folio.Name = "folio"
        Me.folio.Width = 120
        '
        'fecha
        '
        Me.fecha.Frozen = true
        Me.fecha.HeaderText = "Fecha"
        Me.fecha.Name = "fecha"
        Me.fecha.Width = 120
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(408, 308)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(86, 26)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Cerrar"
        Me.Button1.UseVisualStyleBackColor = true
        '
        'BtnLimpiar
        '
        Me.BtnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BtnLimpiar.Location = New System.Drawing.Point(12, 308)
        Me.BtnLimpiar.Name = "BtnLimpiar"
        Me.BtnLimpiar.Size = New System.Drawing.Size(111, 26)
        Me.BtnLimpiar.TabIndex = 2
        Me.BtnLimpiar.Text = "Limpiar Todo"
        Me.BtnLimpiar.UseVisualStyleBackColor = true
        '
        'Referencias
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(506, 343)
        Me.Controls.Add(Me.BtnLimpiar)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.DgvReferencias)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = false
        Me.MinimizeBox = false
        Me.Name = "Referencias"
        Me.Text = "Referencias"
        CType(Me.DgvReferencias,System.ComponentModel.ISupportInitialize).EndInit
        CType(Me.BSComboValues,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents DgvReferencias As DataGridView
    Friend WithEvents Button1 As Button
    Friend WithEvents BtnLimpiar As Button
    Friend WithEvents BSComboValues As BindingSource
    Friend WithEvents tipodocumento As DataGridViewComboBoxColumn
    Friend WithEvents folio As DataGridViewTextBoxColumn
    Friend WithEvents fecha As DataGridViewTextBoxColumn
End Class
