<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ReportFacturacion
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
        Me.ReportViewer1 = New Microsoft.Reporting.WinForms.ReportViewer()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.BtnCedible = New System.Windows.Forms.Button()
        Me.BtnPDF = New System.Windows.Forms.Button()
        Me.SuspendLayout
        '
        'ReportViewer1
        '
        Me.ReportViewer1.AutoSize = true
        Me.ReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.ReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ReportViewer1.KeepSessionAlive = false
        Me.ReportViewer1.LocalReport.ReportEmbeddedResource = "PuntoDeVentaTienda2.Report1.rdlc"
        Me.ReportViewer1.Location = New System.Drawing.Point(0, 0)
        Me.ReportViewer1.Name = "ReportViewer1"
        Me.ReportViewer1.PromptAreaCollapsed = true
        Me.ReportViewer1.ServerReport.BearerToken = Nothing
        Me.ReportViewer1.Size = New System.Drawing.Size(868, 564)
        Me.ReportViewer1.TabIndex = 0
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.BtnCerrar.Location = New System.Drawing.Point(751, 520)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(105, 32)
        Me.BtnCerrar.TabIndex = 1
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = true
        '
        'BtnCedible
        '
        Me.BtnCedible.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.BtnCedible.Location = New System.Drawing.Point(751, 482)
        Me.BtnCedible.Name = "BtnCedible"
        Me.BtnCedible.Size = New System.Drawing.Size(105, 32)
        Me.BtnCedible.TabIndex = 2
        Me.BtnCedible.Text = "Cedible"
        Me.BtnCedible.UseVisualStyleBackColor = true
        '
        'BtnPDF
        '
        Me.BtnPDF.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.BtnPDF.Location = New System.Drawing.Point(751, 444)
        Me.BtnPDF.Name = "BtnPDF"
        Me.BtnPDF.Size = New System.Drawing.Size(105, 32)
        Me.BtnPDF.TabIndex = 3
        Me.BtnPDF.Text = "PDF"
        Me.BtnPDF.UseVisualStyleBackColor = true
        '
        'ReportFacturacion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.ClientSize = New System.Drawing.Size(868, 564)
        Me.Controls.Add(Me.BtnPDF)
        Me.Controls.Add(Me.BtnCedible)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.ReportViewer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "ReportFacturacion"
        Me.Text = "Reporte Facturación"
        Me.TopMost = true
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents ReportViewer1 As Microsoft.Reporting.WinForms.ReportViewer
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents BtnCedible As Button
    Friend WithEvents BtnPDF As Button
End Class
