Imports System.Data.Odbc
Imports System.Reflection

Public Class Referencias

    Public OnlyRead = False
    Private NroFact As String
    Private TDocumento As String
    Sub New(ByVal Nrodoc As String,ByVal Tpdoc As String,ByVal Lectura As Boolean)

        InitializeComponent() 'es necesario que lleve esta linea
        TDocumento = Tpdoc 
        NroFact = Nrodoc
        OnlyRead = Lectura
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Private Sub Referencias_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Try
            CenterToScreen()
            LoadComboDatagrid()
            If OnlyRead = True Then
                LoadDatagridReferencias(NroFact, TDocumento)
                DgvReferencias.AllowUserToDeleteRows = False
                DgvReferencias.ReadOnly = True
                DgvReferencias.AllowUserToAddRows = False
                BtnLimpiar.Enabled = False
            Else
                DgvReferencias.AllowUserToDeleteRows = True
                DgvReferencias.ReadOnly = False
                DgvReferencias.AllowUserToAddRows = True
                BtnLimpiar.Enabled = True
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Referencias", "Referencias_Load")
        End Try
        
    End Sub

    Private Sub DgvReferencias_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles DgvReferencias.CellMouseDoubleClick
        If OnlyRead = True Then
        Else
            If e.RowIndex <> -1 Then
                If e.ColumnIndex = 2 Then
                    DgvReferencias.Rows(e.RowIndex).Cells(2).Value = Format(Date.Today, "dd/MM/yyyy")
                Else
                    Dim response = MsgBox("¿Seguro que desea eliminar el item seleccionado?", vbYesNo, "Referencias")
                    If response = vbYes Then
                        DgvReferencias.Rows.Remove(DgvReferencias.Rows(e.RowIndex))
                    End If
                End If
            End If
        End If
        
    End Sub

    Public Sub LoadComboDatagrid()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = "SELECT Codigo, Descripcion FROM CodigoReferencias WHERE Activo = 1"
            If TDocumento = 61 Then
                sql = "SELECT Codigo, Descripcion
                FROM CodigoReferencias
                WHERE Codigo IN ('33','34','39','41')
                   OR Activo = 1;"
            End If
            mycon.Open()
            Dim adapter As New OdbcDataAdapter(sql, mycon)
            Dim ds As New DataSet
            adapter.Fill(ds, "ComboValues")

            BSComboValues.DataSource = ds
            BSComboValues.DataMember = "ComboValues"

            Dim cmb As DataGridViewComboBoxColumn = DgvReferencias.Columns("tipodocumento")
            cmb.DataSource = BSComboValues
            cmb.ValueMember = "Codigo"
            cmb.DisplayMember = "Descripcion"
        End Using
    End Sub

    Private Sub LoadDatagridReferencias(NroFactura As String,Tpdoc As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim dgvRef = DgvReferencias
                dgvRef.Rows.Clear()

                Dim sql = "SELECT CodigoReferencias.Descripcion, Facturadas.TpDocGuia, Facturadas.NroGuia, Facturadas.fecha " &
                          "FROM Facturadas " &
                          "LEFT JOIN CodigoReferencias ON Facturadas.TpDocGuia = CodigoReferencias.Codigo " &
                          "WHERE Facturadas.NroFact = ? AND Facturadas.tpDocFact = ? " &
                          "ORDER BY CodigoReferencias.Codigo ASC"
                If Tpdoc = 61 Then
                    sql =  " select c.Descripcion AS Descripcion, e.TipoDocReferen as TpDocGuia,Factura as NroGuia, CASE 
                        WHEN e.TipoDocReferen = 33 THEN FORMAT(EncF.FechaEmi, 'dd/MM/yyyy')
                        ELSE FORMAT(EncB.fechaBoleta , 'dd/MM/yyyy')
                    END AS fecha from Enc_Credito e LEFT join CodigoReferencias c on e.TipoDocReferen = c.Codigo
                    left join EncFactura EncF on e.TipoDocReferen = encF.TpDoc and e.Factura = encF.NroFact
                    left join NC_BoletaElectronica EncB on e.TpDoc = encB.TpDoc and e.NroCred = encB.NroCred  WHERE e.NroCred = ? AND e.TpDoc = ? ORDER BY c.Codigo ASC"
                End If
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@NroFact", NroFactura)
                    cmd.Parameters.AddWithValue("@Tpdoc", Tpdoc)

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            dgvRef.Rows.Add(
                                reader("TpDocGuia").ToString(),
                                reader("NroGuia").ToString(),
                                CDate(reader("fecha")).ToString("dd/MM/yyyy")
                            )
                            dgvRef.ReadOnly = True
                        End While
                    End Using
                End Using
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
        DgvReferencias.Rows.Clear()
    End Sub
End Class