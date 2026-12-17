Imports Microsoft.Reporting.WinForms

Public Class Rpt
    Public Sub CargarReporte(rdlcPath As String, ds As DataSet, parametros As List(Of ReportParameter))
        ReportViewer1.Reset()
        ReportViewer1.LocalReport.ReportPath = rdlcPath
        ReportViewer1.LocalReport.DataSources.Clear()
        ' Agregar todas las tablas del DataSet
        For Each tbl As DataTable In ds.Tables
            ReportViewer1.LocalReport.DataSources.Add(
                New ReportDataSource(tbl.TableName, tbl)
            )
        Next

        'ReportViewer1.LocalReport.DataSources.Add(New ReportDataSource(nombreTabla, ds.Tables(nombreTabla)))
        ReportViewer1.LocalReport.SetParameters(parametros)
        Dim pageSettings As New System.Drawing.Printing.PageSettings With {
            .PaperSize = New System.Drawing.Printing.PaperSize("A4", 827, 1169), ' medidas en centésimas de pulgada
            .Margins = New System.Drawing.Printing.Margins(20, 10, 50, 50) ' márgenes en centésimas de pulgada
            }
        ReportViewer1.SetPageSettings(pageSettings)
        ' Configurar modo de visualización
        ReportViewer1.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout)

        ' Ajustar zoom (100% para ver tamaño real)
        ReportViewer1.ZoomMode = Microsoft.Reporting.WinForms.ZoomMode.Percent
        ReportViewer1.ZoomPercent = 100


        ReportViewer1.RefreshReport()
    End Sub

End Class