Imports System.Data.Odbc

Public Class ReferenciasOnlyRead
    Private frmFacturas As Facturas
    Private Sub ReferenciasOnlyRead_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        LoadDatagridReferencias(frmFacturas.TxtNroFactura.Text,frmFacturas.LblTpdoc.Text)
    End Sub

    Private Sub LoadDatagridReferencias(NroFactura As String,Tpdoc As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim dgvRef = DgvReferencias
                Dim sql = $"SELECT CodigoReferencias.Descripcion,Facturadas.TpDocGuia, Facturadas.NroGuia, FORMAT(Facturadas.fecha, 'dd/MM/yyyy') AS FECHA " &
                    "FROM Facturadas " &
                    "LEFT JOIN CodigoReferencias ON Facturadas.TpDocGuia= CodigoReferencias.Codigo " &
                    $"WHERE Facturadas.NroFact = {NroFactura} and Facturadas.Tpdoc = {Tpdoc}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                dgvRef.Rows.Clear()
                While reader.Read
                    dgvRef.Rows.Add(
                        reader("Descripcion"),
                        reader("NroGuia"),
                        reader("FECHA").ToString
                    )
                End While
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub
End Class