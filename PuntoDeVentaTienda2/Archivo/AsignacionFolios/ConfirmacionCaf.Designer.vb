<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfirmacionCaf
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
        GroupBox3 = New GroupBox()
        BtnCafCancelar = New Button()
        BtnCafConfirmar = New Button()
        TxtTd = New TextBox()
        TxtRut = New TextBox()
        LblRut = New Label()
        LblTipoDocumento = New Label()
        BtnCargarXML = New Button()
        OfdUpdateCAF = New OpenFileDialog()
        GroupBox3.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(BtnCafCancelar)
        GroupBox3.Controls.Add(BtnCafConfirmar)
        GroupBox3.Controls.Add(TxtTd)
        GroupBox3.Controls.Add(TxtRut)
        GroupBox3.Controls.Add(LblRut)
        GroupBox3.Controls.Add(LblTipoDocumento)
        GroupBox3.Controls.Add(BtnCargarXML)
        GroupBox3.Location = New Point(12, 12)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(314, 239)
        GroupBox3.TabIndex = 18
        GroupBox3.TabStop = False
        GroupBox3.Text = "Actualización CAF"
        ' 
        ' BtnCafCancelar
        ' 
        BtnCafCancelar.Location = New Point(169, 200)
        BtnCafCancelar.Name = "BtnCafCancelar"
        BtnCafCancelar.Size = New Size(75, 23)
        BtnCafCancelar.TabIndex = 7
        BtnCafCancelar.Text = "Cancelar"
        BtnCafCancelar.UseVisualStyleBackColor = True
        BtnCafCancelar.Visible = False
        ' 
        ' BtnCafConfirmar
        ' 
        BtnCafConfirmar.Location = New Point(41, 200)
        BtnCafConfirmar.Name = "BtnCafConfirmar"
        BtnCafConfirmar.Size = New Size(75, 23)
        BtnCafConfirmar.TabIndex = 6
        BtnCafConfirmar.Text = "Confirmar"
        BtnCafConfirmar.UseVisualStyleBackColor = True
        BtnCafConfirmar.Visible = False
        ' 
        ' TxtTd
        ' 
        TxtTd.Enabled = False
        TxtTd.Location = New Point(136, 113)
        TxtTd.Name = "TxtTd"
        TxtTd.Size = New Size(159, 23)
        TxtTd.TabIndex = 5
        TxtTd.TextAlign = HorizontalAlignment.Right
        TxtTd.Visible = False
        ' 
        ' TxtRut
        ' 
        TxtRut.Enabled = False
        TxtRut.Location = New Point(136, 81)
        TxtRut.Name = "TxtRut"
        TxtRut.Size = New Size(159, 23)
        TxtRut.TabIndex = 4
        TxtRut.TextAlign = HorizontalAlignment.Right
        TxtRut.Visible = False
        ' 
        ' LblRut
        ' 
        LblRut.AutoSize = True
        LblRut.Location = New Point(11, 84)
        LblRut.Name = "LblRut"
        LblRut.Size = New Size(25, 15)
        LblRut.TabIndex = 3
        LblRut.Text = "Rut"
        LblRut.Visible = False
        ' 
        ' LblTipoDocumento
        ' 
        LblTipoDocumento.AutoSize = True
        LblTipoDocumento.Location = New Point(11, 116)
        LblTipoDocumento.Name = "LblTipoDocumento"
        LblTipoDocumento.Size = New Size(96, 15)
        LblTipoDocumento.TabIndex = 2
        LblTipoDocumento.Text = "Tipo Documento"
        LblTipoDocumento.Visible = False
        ' 
        ' BtnCargarXML
        ' 
        BtnCargarXML.Location = New Point(172, 31)
        BtnCargarXML.Name = "BtnCargarXML"
        BtnCargarXML.Size = New Size(123, 23)
        BtnCargarXML.TabIndex = 0
        BtnCargarXML.Text = "Cargar XML"
        BtnCargarXML.UseVisualStyleBackColor = True
        ' 
        ' ConfirmacionCaf
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(338, 265)
        Controls.Add(GroupBox3)
        Name = "ConfirmacionCaf"
        Text = "ConfirmacionCaf"
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents BtnCafCancelar As Button
    Friend WithEvents BtnCafConfirmar As Button
    Friend WithEvents TxtTd As TextBox
    Friend WithEvents TxtRut As TextBox
    Friend WithEvents LblRut As Label
    Friend WithEvents LblTipoDocumento As Label
    Friend WithEvents BtnCargarXML As Button
    Friend WithEvents OfdUpdateCAF As OpenFileDialog
End Class
