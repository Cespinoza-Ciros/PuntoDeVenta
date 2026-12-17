Imports System.Data.Odbc


Public Class FormasDePago
    Private Sub FormasDePago_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        Dim Sql = $"SELECT * FROM CondPagos"
        myConnection.Open()
        myCommand.CommandText = Sql
        myCommand.ExecuteReader()
        Dim dt As New DataTable()
        myConnection.Close()
        myAdapter.Fill(dt)
        ComboCPago.ValueMember = "Codigo"
        ComboCPago.DisplayMember = "Descripcion"
        ComboCPago.DataSource = dt
        ComboCPago.SelectedIndex = -1
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub TxtCodigo_LostFocus(sender As Object, e As EventArgs) Handles TxtCodigo.LostFocus
        Dim sql = $"SELECT * FROM FormaPago WHERE Codigo = '{TxtCodigo.Text}'"
        If TxtCodigo.Text <> "" Then
            Try
                myConnection.Open()
                myCommand.CommandText = sql
                Dim Rows = myCommand.ExecuteReader()
                If Rows.HasRows Then
                    While Rows.Read()
                        TxtDescripcion.Text = Rows("Descripcion")
                        ComboCPago.SelectedIndex = Rows("CPago")
                    End While
                Else
                    Dim Functions = New Functions
                    Functions.LimpiarCampos("FormasDePagos", True)
                End If
                myConnection.Close()
            Catch ex As Exception
                myConnection.Close()
                MsgBox(ex, vbCritical, "Error")
            End Try
        End If
    End Sub

    Private Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
        Dim Functions = New Functions
        Functions.LimpiarCampos("FormasDePagos", False)
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Try
            If Trim(TxtCodigo.Text) <> "" And Trim(TxtDescripcion.Text) <> "" Then
                Dim existe = ExisteFormaDePago()
                If existe Then
                    Dim actualizada = ActualizarFormaPago()
                    If actualizada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Actualizado")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                Else
                    Dim registrada = RegistrarFormaPago()
                    If registrada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Registrada")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                End If
                FillDatagridFormaPago()
            Else
                MsgBox("Campos vacíos.", vbExclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex, vbCritical, "Error")
        End Try
    End Sub

    Private Function ExisteFormaDePago()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM FormaPago WHERE Codigo = '{TxtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function RegistrarFormaPago()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"INSERT INTO FormaPago (Codigo, Descripcion, CPago) VALUES('{TxtCodigo.Text}','{TxtDescripcion.Text}', {ComboCPago.SelectedValue})"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function ActualizarFormaPago()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Activo As Integer = 0
                If CheckActivo.Checked Then
                    Activo = 1
                End If
                Dim sql = $"UPDATE FormaPago SET Descripcion = '{TxtDescripcion.Text}', CPago = '{ComboCPago.SelectedValue}', Activo = '{Activo}' WHERE Codigo = '{TxtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub ShiftFormaPago(Optional Operation = "next")
        Try
            Dim Sql = ""
            Select Case Operation
                Case "next"
                    Sql = $"SELECT TOP 1 * FROM FormaPago WHERE Codigo > '{TxtCodigo.Text}' ORDER BY 1 ASC"
                Case "prev"
                    Sql = $"SELECT TOP 1 * FROM FormaPago WHERE Codigo < '{TxtCodigo.Text}' ORDER BY 1 DESC"
                Case "first"
                    Sql = $"SELECT TOP 1 * FROM FormaPago ORDER BY 1 ASC"
                Case "last"
                    Sql = $"SELECT TOP 1 * FROM FormaPago ORDER BY 1 DESC"
                Case Else
                    Sql = $"SELECT TOP 1 * FROM FormaPago WHERE Codigo = 1 ORDER BY 1 ASC"
            End Select
            FillFieldsFormaPago(Sql)
        Catch ex As Exception
            MsgBox(ex)
        End Try
    End Sub
    Private Sub BtnPrevious_Click(sender As Object, e As EventArgs) Handles BtnPrevious.Click
        ShiftFormaPago("prev")
    End Sub
    Private Sub BtnFirst_Click(sender As Object, e As EventArgs) Handles BtnFirst.Click
        ShiftFormaPago("first")
    End Sub
    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        ShiftFormaPago("next")
    End Sub
    Private Sub BtnLast_Click(sender As Object, e As EventArgs) Handles BtnLast.Click
        ShiftFormaPago("last")
    End Sub
    Private Sub FillFieldsFormaPago(sql)
        Try
            myConnection.Open()
            myCommand.CommandText = sql
            Dim Impuesto = myCommand.ExecuteReader()
            If Impuesto.HasRows Then
                While Impuesto.Read()
                    TxtCodigo.Text = Impuesto("Codigo")
                    TxtDescripcion.Text = Impuesto("Descripcion")
                    ComboCPago.SelectedValue = Impuesto("CPago")
                End While
            End If
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Private Sub ListaFormasDePago_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Me.CenterToScreen()
        FillDatagridFormaPago()
    End Sub

    Public Sub FillDatagridFormaPago()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT Codigo, Descripcion FROM FormaPago ORDER BY Codigo"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    DataGridView1.Rows.Clear()
                    While reader.Read()
                        DataGridView1.Rows.Add(
                            reader("Codigo").ToString,
                            reader("Descripcion").ToString
                            )
                    End While
                End If
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim Row = DataGridView1.CurrentRow()
        Dim Sql = $"SELECT * FROM FormaPago WHERE Codigo = {DataGridView1.Rows(e.RowIndex).Cells(0).Value}"
        Try
            myConnection.Open()
            myCommand.CommandText = Sql
            Dim Rows = myCommand.ExecuteReader()
            While Rows.Read()
                TxtCodigo.Text = Rows("Codigo")
                TxtDescripcion.Text = Rows("Descripcion")
                If DBNull.Value.Equals(Rows("CPago")) Then
                    ComboCPago.SelectedIndex = -1
                Else
                    ComboCPago.SelectedValue = Rows("CPago")
                End If
                If Rows("activo") = 1 Then
                    CheckActivo.Checked = True
                Else
                    CheckActivo.Checked = False
                End If
            End While
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Private Sub BuscarFormaDePago()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM FormaPago WHERE Codigo LIKE '%{txtBusqueda.Text}%' OR Descripcion LIKE '%{txtBusqueda.Text}%'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DataGridView1.Rows.Clear()
                While reader.Read()
                    DataGridView1.Rows.Add(
                    reader("Codigo").ToString,
                    reader("Descripcion").ToString)
                End While
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub txtBusqueda_KeyUp(sender As Object, e As KeyEventArgs) Handles txtBusqueda.KeyUp
        BuscarFormaDePago()
    End Sub
End Class