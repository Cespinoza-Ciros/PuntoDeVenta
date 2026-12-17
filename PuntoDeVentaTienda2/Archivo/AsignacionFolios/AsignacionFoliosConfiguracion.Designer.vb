<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AsignacionFoliosConfiguracion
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AsignacionFoliosConfiguracion))
        BtnCerrar = New Button()
        GrpFe = New GroupBox()
        Label2 = New Label()
        TxtFeCantMin = New TextBox()
        TxtFeCantSolic = New TextBox()
        Label1 = New Label()
        GrpFee = New GroupBox()
        Label3 = New Label()
        TxtFeeCantMin = New TextBox()
        TxtFeeCantSolic = New TextBox()
        Label4 = New Label()
        GrpBe = New GroupBox()
        Label5 = New Label()
        TxtBeCantMin = New TextBox()
        TxtBeCantSolic = New TextBox()
        Label6 = New Label()
        GrpBee = New GroupBox()
        Label7 = New Label()
        TxtBeeCantMin = New TextBox()
        TxtBeeCantSolic = New TextBox()
        Label8 = New Label()
        GrpGde = New GroupBox()
        Label9 = New Label()
        TxtGdeCantMin = New TextBox()
        TxtGdeCantSolic = New TextBox()
        Label10 = New Label()
        GrpNce = New GroupBox()
        Label11 = New Label()
        TxtNceCantMin = New TextBox()
        TxtNceCantSolic = New TextBox()
        Label12 = New Label()
        GrpNde = New GroupBox()
        Label13 = New Label()
        TxtNdeCantMin = New TextBox()
        TxtNdeCantSolic = New TextBox()
        Label14 = New Label()
        BtnEditar = New Button()
        BtnGuardar = New Button()
        BtnCancelar = New Button()
        GrpFe.SuspendLayout()
        GrpFee.SuspendLayout()
        GrpBe.SuspendLayout()
        GrpBee.SuspendLayout()
        GrpGde.SuspendLayout()
        GrpNce.SuspendLayout()
        GrpNde.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Location = New Point(426, 505)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(75, 23)
        BtnCerrar.TabIndex = 0
        BtnCerrar.Text = "Cerrar"
        BtnCerrar.UseVisualStyleBackColor = True
        ' 
        ' GrpFe
        ' 
        GrpFe.Controls.Add(Label2)
        GrpFe.Controls.Add(TxtFeCantMin)
        GrpFe.Controls.Add(TxtFeCantSolic)
        GrpFe.Controls.Add(Label1)
        GrpFe.Location = New Point(12, 42)
        GrpFe.Name = "GrpFe"
        GrpFe.Size = New Size(253, 109)
        GrpFe.TabIndex = 1
        GrpFe.TabStop = False
        GrpFe.Text = "Factura Electrónica"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(6, 67)
        Label2.Name = "Label2"
        Label2.Size = New Size(99, 15)
        Label2.TabIndex = 3
        Label2.Text = "Cantidad Mínima"
        ' 
        ' TxtFeCantMin
        ' 
        TxtFeCantMin.Location = New Point(140, 64)
        TxtFeCantMin.Name = "TxtFeCantMin"
        TxtFeCantMin.Size = New Size(100, 23)
        TxtFeCantMin.TabIndex = 2
        TxtFeCantMin.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtFeCantSolic
        ' 
        TxtFeCantSolic.Location = New Point(140, 35)
        TxtFeCantSolic.Name = "TxtFeCantSolic"
        TxtFeCantSolic.Size = New Size(100, 23)
        TxtFeCantSolic.TabIndex = 1
        TxtFeCantSolic.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(6, 38)
        Label1.Name = "Label1"
        Label1.Size = New Size(108, 15)
        Label1.TabIndex = 0
        Label1.Text = "Cantidad a solicitar"
        ' 
        ' GrpFee
        ' 
        GrpFee.Controls.Add(Label3)
        GrpFee.Controls.Add(TxtFeeCantMin)
        GrpFee.Controls.Add(TxtFeeCantSolic)
        GrpFee.Controls.Add(Label4)
        GrpFee.Location = New Point(271, 42)
        GrpFee.Name = "GrpFee"
        GrpFee.Size = New Size(253, 109)
        GrpFee.TabIndex = 2
        GrpFee.TabStop = False
        GrpFee.Text = "Factura Electrónica Exenta"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 67)
        Label3.Name = "Label3"
        Label3.Size = New Size(99, 15)
        Label3.TabIndex = 3
        Label3.Text = "Cantidad Mínima"
        ' 
        ' TxtFeeCantMin
        ' 
        TxtFeeCantMin.Location = New Point(140, 64)
        TxtFeeCantMin.Name = "TxtFeeCantMin"
        TxtFeeCantMin.Size = New Size(100, 23)
        TxtFeeCantMin.TabIndex = 2
        TxtFeeCantMin.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtFeeCantSolic
        ' 
        TxtFeeCantSolic.Location = New Point(140, 35)
        TxtFeeCantSolic.Name = "TxtFeeCantSolic"
        TxtFeeCantSolic.Size = New Size(100, 23)
        TxtFeeCantSolic.TabIndex = 1
        TxtFeeCantSolic.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(6, 38)
        Label4.Name = "Label4"
        Label4.Size = New Size(108, 15)
        Label4.TabIndex = 0
        Label4.Text = "Cantidad a solicitar"
        ' 
        ' GrpBe
        ' 
        GrpBe.Controls.Add(Label5)
        GrpBe.Controls.Add(TxtBeCantMin)
        GrpBe.Controls.Add(TxtBeCantSolic)
        GrpBe.Controls.Add(Label6)
        GrpBe.Location = New Point(12, 157)
        GrpBe.Name = "GrpBe"
        GrpBe.Size = New Size(253, 109)
        GrpBe.TabIndex = 3
        GrpBe.TabStop = False
        GrpBe.Text = "Boleta Electrónica"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(6, 67)
        Label5.Name = "Label5"
        Label5.Size = New Size(99, 15)
        Label5.TabIndex = 3
        Label5.Text = "Cantidad Mínima"
        ' 
        ' TxtBeCantMin
        ' 
        TxtBeCantMin.Location = New Point(140, 64)
        TxtBeCantMin.Name = "TxtBeCantMin"
        TxtBeCantMin.Size = New Size(100, 23)
        TxtBeCantMin.TabIndex = 2
        TxtBeCantMin.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtBeCantSolic
        ' 
        TxtBeCantSolic.Location = New Point(140, 35)
        TxtBeCantSolic.Name = "TxtBeCantSolic"
        TxtBeCantSolic.Size = New Size(100, 23)
        TxtBeCantSolic.TabIndex = 1
        TxtBeCantSolic.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(6, 38)
        Label6.Name = "Label6"
        Label6.Size = New Size(108, 15)
        Label6.TabIndex = 0
        Label6.Text = "Cantidad a solicitar"
        ' 
        ' GrpBee
        ' 
        GrpBee.Controls.Add(Label7)
        GrpBee.Controls.Add(TxtBeeCantMin)
        GrpBee.Controls.Add(TxtBeeCantSolic)
        GrpBee.Controls.Add(Label8)
        GrpBee.Location = New Point(271, 157)
        GrpBee.Name = "GrpBee"
        GrpBee.Size = New Size(253, 109)
        GrpBee.TabIndex = 4
        GrpBee.TabStop = False
        GrpBee.Text = "Boleta Electrónica Exenta"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(6, 67)
        Label7.Name = "Label7"
        Label7.Size = New Size(99, 15)
        Label7.TabIndex = 3
        Label7.Text = "Cantidad Mínima"
        ' 
        ' TxtBeeCantMin
        ' 
        TxtBeeCantMin.Location = New Point(140, 64)
        TxtBeeCantMin.Name = "TxtBeeCantMin"
        TxtBeeCantMin.Size = New Size(100, 23)
        TxtBeeCantMin.TabIndex = 2
        TxtBeeCantMin.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtBeeCantSolic
        ' 
        TxtBeeCantSolic.Location = New Point(140, 35)
        TxtBeeCantSolic.Name = "TxtBeeCantSolic"
        TxtBeeCantSolic.Size = New Size(100, 23)
        TxtBeeCantSolic.TabIndex = 1
        TxtBeeCantSolic.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(6, 38)
        Label8.Name = "Label8"
        Label8.Size = New Size(108, 15)
        Label8.TabIndex = 0
        Label8.Text = "Cantidad a solicitar"
        ' 
        ' GrpGde
        ' 
        GrpGde.Controls.Add(Label9)
        GrpGde.Controls.Add(TxtGdeCantMin)
        GrpGde.Controls.Add(TxtGdeCantSolic)
        GrpGde.Controls.Add(Label10)
        GrpGde.Location = New Point(12, 390)
        GrpGde.Name = "GrpGde"
        GrpGde.Size = New Size(253, 109)
        GrpGde.TabIndex = 5
        GrpGde.TabStop = False
        GrpGde.Text = "Guía de despacho electrónica"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(6, 67)
        Label9.Name = "Label9"
        Label9.Size = New Size(99, 15)
        Label9.TabIndex = 3
        Label9.Text = "Cantidad Mínima"
        ' 
        ' TxtGdeCantMin
        ' 
        TxtGdeCantMin.Location = New Point(140, 64)
        TxtGdeCantMin.Name = "TxtGdeCantMin"
        TxtGdeCantMin.Size = New Size(100, 23)
        TxtGdeCantMin.TabIndex = 2
        TxtGdeCantMin.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtGdeCantSolic
        ' 
        TxtGdeCantSolic.Location = New Point(140, 35)
        TxtGdeCantSolic.Name = "TxtGdeCantSolic"
        TxtGdeCantSolic.Size = New Size(100, 23)
        TxtGdeCantSolic.TabIndex = 1
        TxtGdeCantSolic.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(6, 38)
        Label10.Name = "Label10"
        Label10.Size = New Size(108, 15)
        Label10.TabIndex = 0
        Label10.Text = "Cantidad a solicitar"
        ' 
        ' GrpNce
        ' 
        GrpNce.Controls.Add(Label11)
        GrpNce.Controls.Add(TxtNceCantMin)
        GrpNce.Controls.Add(TxtNceCantSolic)
        GrpNce.Controls.Add(Label12)
        GrpNce.Location = New Point(271, 272)
        GrpNce.Name = "GrpNce"
        GrpNce.Size = New Size(253, 109)
        GrpNce.TabIndex = 6
        GrpNce.TabStop = False
        GrpNce.Text = "Nota de crédito electrónica"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(6, 67)
        Label11.Name = "Label11"
        Label11.Size = New Size(99, 15)
        Label11.TabIndex = 3
        Label11.Text = "Cantidad Mínima"
        ' 
        ' TxtNceCantMin
        ' 
        TxtNceCantMin.Location = New Point(140, 64)
        TxtNceCantMin.Name = "TxtNceCantMin"
        TxtNceCantMin.Size = New Size(100, 23)
        TxtNceCantMin.TabIndex = 2
        TxtNceCantMin.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtNceCantSolic
        ' 
        TxtNceCantSolic.Location = New Point(140, 35)
        TxtNceCantSolic.Name = "TxtNceCantSolic"
        TxtNceCantSolic.Size = New Size(100, 23)
        TxtNceCantSolic.TabIndex = 1
        TxtNceCantSolic.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(6, 38)
        Label12.Name = "Label12"
        Label12.Size = New Size(108, 15)
        Label12.TabIndex = 0
        Label12.Text = "Cantidad a solicitar"
        ' 
        ' GrpNde
        ' 
        GrpNde.Controls.Add(Label13)
        GrpNde.Controls.Add(TxtNdeCantMin)
        GrpNde.Controls.Add(TxtNdeCantSolic)
        GrpNde.Controls.Add(Label14)
        GrpNde.Location = New Point(12, 272)
        GrpNde.Name = "GrpNde"
        GrpNde.Size = New Size(253, 109)
        GrpNde.TabIndex = 7
        GrpNde.TabStop = False
        GrpNde.Text = "Nota de débito electrónica"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(6, 67)
        Label13.Name = "Label13"
        Label13.Size = New Size(99, 15)
        Label13.TabIndex = 3
        Label13.Text = "Cantidad Mínima"
        ' 
        ' TxtNdeCantMin
        ' 
        TxtNdeCantMin.Location = New Point(140, 64)
        TxtNdeCantMin.Name = "TxtNdeCantMin"
        TxtNdeCantMin.Size = New Size(100, 23)
        TxtNdeCantMin.TabIndex = 2
        TxtNdeCantMin.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtNdeCantSolic
        ' 
        TxtNdeCantSolic.Location = New Point(140, 35)
        TxtNdeCantSolic.Name = "TxtNdeCantSolic"
        TxtNdeCantSolic.Size = New Size(100, 23)
        TxtNdeCantSolic.TabIndex = 1
        TxtNdeCantSolic.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(6, 38)
        Label14.Name = "Label14"
        Label14.Size = New Size(108, 15)
        Label14.TabIndex = 0
        Label14.Text = "Cantidad a solicitar"
        ' 
        ' BtnEditar
        ' 
        BtnEditar.BackgroundImage = CType(resources.GetObject("BtnEditar.BackgroundImage"), Image)
        BtnEditar.BackgroundImageLayout = ImageLayout.None
        BtnEditar.Location = New Point(31, 12)
        BtnEditar.Name = "BtnEditar"
        BtnEditar.Size = New Size(75, 23)
        BtnEditar.TabIndex = 8
        BtnEditar.Text = "Editar"
        BtnEditar.UseVisualStyleBackColor = True
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(31, 505)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(75, 23)
        BtnGuardar.TabIndex = 9
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Location = New Point(112, 505)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(75, 23)
        BtnCancelar.TabIndex = 10
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        ' 
        ' AsignacionFoliosConfiguracion
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(537, 548)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnGuardar)
        Controls.Add(BtnEditar)
        Controls.Add(GrpNde)
        Controls.Add(GrpNce)
        Controls.Add(GrpGde)
        Controls.Add(GrpBee)
        Controls.Add(GrpBe)
        Controls.Add(GrpFee)
        Controls.Add(GrpFe)
        Controls.Add(BtnCerrar)
        Name = "AsignacionFoliosConfiguracion"
        Text = "Configuracion de asignación de folios"
        GrpFe.ResumeLayout(False)
        GrpFe.PerformLayout()
        GrpFee.ResumeLayout(False)
        GrpFee.PerformLayout()
        GrpBe.ResumeLayout(False)
        GrpBe.PerformLayout()
        GrpBee.ResumeLayout(False)
        GrpBee.PerformLayout()
        GrpGde.ResumeLayout(False)
        GrpGde.PerformLayout()
        GrpNce.ResumeLayout(False)
        GrpNce.PerformLayout()
        GrpNde.ResumeLayout(False)
        GrpNde.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents BtnCerrar As Button
    Friend WithEvents GrpFe As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtFeCantMin As TextBox
    Friend WithEvents TxtFeCantSolic As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents GrpFee As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtFeeCantMin As TextBox
    Friend WithEvents TxtFeeCantSolic As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents GrpBe As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtBeCantMin As TextBox
    Friend WithEvents TxtBeCantSolic As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents GrpBee As GroupBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtBeeCantMin As TextBox
    Friend WithEvents TxtBeeCantSolic As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents GrpGde As GroupBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TxtGdeCantMin As TextBox
    Friend WithEvents TxtGdeCantSolic As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents GrpNce As GroupBox
    Friend WithEvents Label11 As Label
    Friend WithEvents TxtNceCantMin As TextBox
    Friend WithEvents TxtNceCantSolic As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents GrpNde As GroupBox
    Friend WithEvents Label13 As Label
    Friend WithEvents TxtNdeCantMin As TextBox
    Friend WithEvents TxtNdeCantSolic As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCancelar As Button
End Class
