<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Impuestos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Impuestos))
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        TxtCodigo = New TextBox()
        TxtDescripcion = New TextBox()
        TxtTasa = New TextBox()
        Panel1 = New Panel()
        BtnImprimir = New Button()
        BtnLimpiar = New Button()
        BtnEliminar = New Button()
        BtnGuardar = New Button()
        Button2 = New Button()
        Panel2 = New Panel()
        Panel3 = New Panel()
        BtnLast = New Button()
        BtnNext = New Button()
        BtnFirst = New Button()
        BtnPrevious = New Button()
        txtBusqueda = New TextBox()
        DataGVImpuestos = New DataGridView()
        codigo = New DataGridViewTextBoxColumn()
        descripcion = New DataGridViewTextBoxColumn()
        Panel4 = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        Panel3.SuspendLayout()
        CType(DataGVImpuestos, ComponentModel.ISupportInitialize).BeginInit()
        Panel4.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = SystemColors.ButtonHighlight
        Label1.Location = New Point(24, 78)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 15)
        Label1.TabIndex = 0
        Label1.Text = "Código"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = SystemColors.ButtonHighlight
        Label2.Location = New Point(24, 110)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 15)
        Label2.TabIndex = 1
        Label2.Text = "Descripción"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = SystemColors.ButtonHighlight
        Label3.Location = New Point(24, 141)
        Label3.Name = "Label3"
        Label3.Size = New Size(29, 15)
        Label3.TabIndex = 2
        Label3.Text = "Tasa"
        ' 
        ' TxtCodigo
        ' 
        TxtCodigo.CharacterCasing = CharacterCasing.Upper
        TxtCodigo.Location = New Point(104, 75)
        TxtCodigo.Name = "TxtCodigo"
        TxtCodigo.Size = New Size(79, 23)
        TxtCodigo.TabIndex = 3
        ' 
        ' TxtDescripcion
        ' 
        TxtDescripcion.CharacterCasing = CharacterCasing.Upper
        TxtDescripcion.Location = New Point(104, 107)
        TxtDescripcion.Name = "TxtDescripcion"
        TxtDescripcion.Size = New Size(209, 23)
        TxtDescripcion.TabIndex = 4
        ' 
        ' TxtTasa
        ' 
        TxtTasa.Location = New Point(104, 138)
        TxtTasa.Name = "TxtTasa"
        TxtTasa.Size = New Size(79, 23)
        TxtTasa.TabIndex = 5
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlLight
        Panel1.Controls.Add(BtnImprimir)
        Panel1.Controls.Add(BtnLimpiar)
        Panel1.Controls.Add(BtnEliminar)
        Panel1.Controls.Add(BtnGuardar)
        Panel1.Location = New Point(8, 199)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(483, 40)
        Panel1.TabIndex = 7
        ' 
        ' BtnImprimir
        ' 
        BtnImprimir.BackColor = SystemColors.ButtonHighlight
        BtnImprimir.BackgroundImage = CType(resources.GetObject("BtnImprimir.BackgroundImage"), Image)
        BtnImprimir.BackgroundImageLayout = ImageLayout.None
        BtnImprimir.Location = New Point(101, 8)
        BtnImprimir.Name = "BtnImprimir"
        BtnImprimir.Size = New Size(89, 24)
        BtnImprimir.TabIndex = 7
        BtnImprimir.Text = "Imprimir"
        BtnImprimir.UseVisualStyleBackColor = False
        ' 
        ' BtnLimpiar
        ' 
        BtnLimpiar.BackColor = SystemColors.ButtonHighlight
        BtnLimpiar.BackgroundImage = CType(resources.GetObject("BtnLimpiar.BackgroundImage"), Image)
        BtnLimpiar.BackgroundImageLayout = ImageLayout.None
        BtnLimpiar.Location = New Point(199, 8)
        BtnLimpiar.Name = "BtnLimpiar"
        BtnLimpiar.Size = New Size(89, 24)
        BtnLimpiar.TabIndex = 6
        BtnLimpiar.Text = "Limpiar"
        BtnLimpiar.UseVisualStyleBackColor = False
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.BackColor = SystemColors.ButtonHighlight
        BtnEliminar.BackgroundImage = CType(resources.GetObject("BtnEliminar.BackgroundImage"), Image)
        BtnEliminar.BackgroundImageLayout = ImageLayout.None
        BtnEliminar.Location = New Point(294, 8)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(89, 24)
        BtnEliminar.TabIndex = 5
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = False
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.BackColor = SystemColors.ButtonHighlight
        BtnGuardar.BackgroundImage = CType(resources.GetObject("BtnGuardar.BackgroundImage"), Image)
        BtnGuardar.BackgroundImageLayout = ImageLayout.None
        BtnGuardar.Location = New Point(6, 8)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(89, 24)
        BtnGuardar.TabIndex = 4
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(416, 416)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 8
        Button2.Text = "Cerrar"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.ButtonHighlight
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(Panel3)
        Panel2.Controls.Add(TxtTasa)
        Panel2.Controls.Add(TxtDescripcion)
        Panel2.Controls.Add(Label1)
        Panel2.Controls.Add(TxtCodigo)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(Label3)
        Panel2.ForeColor = SystemColors.ControlText
        Panel2.Location = New Point(8, 12)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(483, 181)
        Panel2.TabIndex = 18
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = SystemColors.ButtonFace
        Panel3.Controls.Add(BtnLast)
        Panel3.Controls.Add(BtnNext)
        Panel3.Controls.Add(BtnFirst)
        Panel3.Controls.Add(BtnPrevious)
        Panel3.ForeColor = SystemColors.ControlText
        Panel3.Location = New Point(-1, 1)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(483, 38)
        Panel3.TabIndex = 18
        ' 
        ' BtnLast
        ' 
        BtnLast.BackColor = SystemColors.ButtonHighlight
        BtnLast.BackgroundImage = CType(resources.GetObject("BtnLast.BackgroundImage"), Image)
        BtnLast.BackgroundImageLayout = ImageLayout.None
        BtnLast.Cursor = Cursors.Hand
        BtnLast.Location = New Point(125, 6)
        BtnLast.Name = "BtnLast"
        BtnLast.Size = New Size(25, 25)
        BtnLast.TabIndex = 13
        BtnLast.UseVisualStyleBackColor = False
        ' 
        ' BtnNext
        ' 
        BtnNext.BackColor = SystemColors.ButtonHighlight
        BtnNext.BackgroundImage = CType(resources.GetObject("BtnNext.BackgroundImage"), Image)
        BtnNext.BackgroundImageLayout = ImageLayout.None
        BtnNext.Cursor = Cursors.Hand
        BtnNext.Location = New Point(94, 6)
        BtnNext.Name = "BtnNext"
        BtnNext.Size = New Size(25, 25)
        BtnNext.TabIndex = 10
        BtnNext.UseVisualStyleBackColor = False
        ' 
        ' BtnFirst
        ' 
        BtnFirst.BackColor = SystemColors.ButtonHighlight
        BtnFirst.BackgroundImage = CType(resources.GetObject("BtnFirst.BackgroundImage"), Image)
        BtnFirst.BackgroundImageLayout = ImageLayout.None
        BtnFirst.Cursor = Cursors.Hand
        BtnFirst.Location = New Point(32, 6)
        BtnFirst.Name = "BtnFirst"
        BtnFirst.Size = New Size(25, 25)
        BtnFirst.TabIndex = 12
        BtnFirst.UseVisualStyleBackColor = False
        ' 
        ' BtnPrevious
        ' 
        BtnPrevious.BackColor = SystemColors.ButtonHighlight
        BtnPrevious.BackgroundImage = CType(resources.GetObject("BtnPrevious.BackgroundImage"), Image)
        BtnPrevious.BackgroundImageLayout = ImageLayout.None
        BtnPrevious.Cursor = Cursors.Hand
        BtnPrevious.Location = New Point(63, 6)
        BtnPrevious.Name = "BtnPrevious"
        BtnPrevious.Size = New Size(25, 25)
        BtnPrevious.TabIndex = 11
        BtnPrevious.UseVisualStyleBackColor = False
        ' 
        ' txtBusqueda
        ' 
        txtBusqueda.Location = New Point(4, 6)
        txtBusqueda.Name = "txtBusqueda"
        txtBusqueda.Size = New Size(334, 23)
        txtBusqueda.TabIndex = 20
        ' 
        ' DataGVImpuestos
        ' 
        DataGVImpuestos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGVImpuestos.Columns.AddRange(New DataGridViewColumn() {codigo, descripcion})
        DataGVImpuestos.Location = New Point(8, 287)
        DataGVImpuestos.Name = "DataGVImpuestos"
        DataGVImpuestos.RowHeadersVisible = False
        DataGVImpuestos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGVImpuestos.Size = New Size(483, 123)
        DataGVImpuestos.TabIndex = 19
        ' 
        ' codigo
        ' 
        codigo.Frozen = True
        codigo.HeaderText = "Código"
        codigo.Name = "codigo"
        codigo.ReadOnly = True
        codigo.Width = 120
        ' 
        ' descripcion
        ' 
        descripcion.Frozen = True
        descripcion.HeaderText = "Descripción"
        descripcion.Name = "descripcion"
        descripcion.ReadOnly = True
        descripcion.Width = 350
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = SystemColors.ActiveCaption
        Panel4.Controls.Add(txtBusqueda)
        Panel4.Location = New Point(8, 245)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(483, 36)
        Panel4.TabIndex = 21
        ' 
        ' Impuestos
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(507, 448)
        Controls.Add(Panel4)
        Controls.Add(DataGVImpuestos)
        Controls.Add(Panel1)
        Controls.Add(Button2)
        Controls.Add(Panel2)
        Name = "Impuestos"
        Text = "Mantención de impuestos"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel3.ResumeLayout(False)
        CType(DataGVImpuestos, ComponentModel.ISupportInitialize).EndInit()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtCodigo As TextBox
    Friend WithEvents TxtDescripcion As TextBox
    Friend WithEvents TxtTasa As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button2 As Button
    Friend WithEvents BtnImprimir As Button
    Friend WithEvents BtnLimpiar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents BtnLast As Button
    Friend WithEvents BtnNext As Button
    Friend WithEvents BtnFirst As Button
    Friend WithEvents BtnPrevious As Button
    Friend WithEvents txtBusqueda As TextBox
    Friend WithEvents DataGVImpuestos As DataGridView
    Friend WithEvents Panel4 As Panel
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents descripcion As DataGridViewTextBoxColumn
End Class
