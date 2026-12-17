Imports System.Data.Odbc
Imports System.Security.Cryptography.Pkcs

Public Class Solicitante
    Private RutCli As String
    Private Tpdoc As String
    Sub New(ByVal Rut As String,ByRef Tipo As String)

        InitializeComponent() 'es necesario que lleve esta linea
        RutCli = Rut
        Tpdoc = Tipo
    End Sub
    Private Sub Solicitante_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadComboSolicitante()
        FillDataGrid()
        TxtSolicitanteRut.MaxLength = 8
    End Sub

    Private Sub LoadComboSolicitante()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT solicitante, rut FROM Solicitante WHERE tipodoc ='33' AND rutp = '{RutCli}' GROUP BY rut, Solicitante"
                mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                CmbSolicitantes.ValueMember = "rut"
                CmbSolicitantes.DisplayMember = "solicitante"
                CmbSolicitantes.DataSource = dt
                CmbSolicitantes.SelectedIndex = -1
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Solicitante", "LoadComboSolicitante")
        End Try
        
    End Sub

    Private Sub FillDataGrid()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT rut, div, Solicitante FROM Solicitante WHERE tipodoc = '{Tpdoc}' GROUP BY rut, div, solicitante"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            DgvSolicitantes.Rows.Clear()
            While reader.Read
                DgvSolicitantes.Rows.Add(
                    reader("rut").ToString,
                    reader("div").ToString,
                    reader("Solicitante").ToString
                    )
            End While
        End Using
    End Sub

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK

        Close()
    End Sub

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        TxtSolicitanteRut.Text = ""
        TxtSolicitanteDv.Text = ""
        CmbSolicitantes.SelectedIndex = -1
        CmbSolicitantes.Text = ""
        Me.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Close()
    End Sub

    Private Sub TxtSolicitanteRut_LostFocus(sender As Object, e As EventArgs) Handles TxtSolicitanteRut.LostFocus
        TxtSolicitanteDv.Text = GetDigitoRut(TxtSolicitanteRut.Text)
    End Sub

    Private Sub DgvSolicitantes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvSolicitantes.CellClick
        If e.RowIndex <> -1 Then
            Dim row = DgvSolicitantes.CurrentRow
            Dim rut = row.Cells(0).Value()
            Dim div = row.Cells(1).Value()
            Dim nombre = row.Cells(2).Value()

            TxtSolicitanteRut.Text = rut
            TxtSolicitanteDv.Text = div
            CmbSolicitantes.Text = nombre
        End If
    End Sub
End Class