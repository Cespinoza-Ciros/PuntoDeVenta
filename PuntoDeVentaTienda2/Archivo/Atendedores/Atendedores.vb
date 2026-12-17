Imports System.Data.Odbc
Imports System.Drawing.Drawing2D
Public Class Atendedores
    Private Sub Atendedores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Me.CenterToScreen()
        TxtGanancia.MaxLength = 2
        TxtGanancia.Text = 0
        LoadTable()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub
    Private Sub TxtCodigo_LostFocus(sender As Object, e As EventArgs) Handles TxtCodigo.LostFocus
        If TxtCodigo.Text <> "" Then
            Dim sql = $"SELECT * FROM Vendedor WHERE Vendedor = '{TxtCodigo.Text}'"
            FillFields(sql, True)
        End If
    End Sub
    Private Sub LoadTable(Optional filter = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim cadena
                If filter = "" Then
                    cadena = "SELECT Vendedor,Nombre FROM Vendedor ORDER BY Vendedor"
                Else
                    cadena = "SELECT Vendedor,Nombre FROM Vendedor WHERE Vendedor LIKE '%" & filter & "%' OR Nombre LIKE '%" & filter & "%'"
                End If
                mycon.Open()
                Dim cmd As New OdbcCommand(cadena, mycon)
                Dim reader = cmd.ExecuteReader()
                DataGridView1.Rows.Clear()
                While reader.Read()
                    DataGridView1.Rows.Add(
                        reader("Vendedor").ToString,
                        reader("Nombre").ToString
                    )
                End While
            Catch ex As Exception
            End Try
        End Using
    End Sub
    Private Sub FillFields(sql As String, lostFocus As Boolean)
        Try
            myConnection.Open()
            myCommand.CommandText = sql
            Dim reader = myCommand.ExecuteReader()
            If reader.HasRows Then
                While reader.Read()
                    TxtCodigo.Text = reader("Vendedor")
                    TxtNombre.Text = reader("Nombre")
                    TxtGanancia.Text = reader("Comision")
                    If DBNull.Value.Equals(reader("Tipo")) Then
                        ComboTipo.SelectedIndex = -1
                    Else
                        ComboTipo.SelectedItem = reader("Tipo")
                    End If
                End While
            Else
                Dim fc = New Functions
                fc.LimpiarCampos("Atendedores", lostFocus)
            End If
            myConnection.Close()
        Catch ex As Exception
            MsgBox(ex, vbCritical, "Error")
        End Try
    End Sub
    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Try
            If Val(TxtCodigo.Text) > 0 Or Trim(TxtNombre.Text) <> "" Then
                Dim existe = ExisteAtendedor()
                If existe Then
                    Dim actualizado = UpdateAtendedor()
                    If actualizado Then
                        MsgBox("Registro actualizado")
                    Else
                        MsgBox("Error al intentar actualizar el registro")
                    End If
                Else
                    RegistrarAtendedor()
                End If
                LoadTable()
            Else
                MsgBox("Campos vacíos.", vbExclamation, "Advertencia")
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Atendedores", "BtnGuardar_Click")
            MsgBox(ex.Message, vbCritical, "Error")
        End Try
    End Sub

    Private Function ExisteAtendedor()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Vendedor WHERE Vendedor = {TxtCodigo.Text}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Return True
            End Try
        End Using
    End Function

    Private Function UpdateAtendedor()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE Vendedor SET Nombre = '{TxtNombre.Text}', Tipo = '{ComboTipo.SelectedIndex}', Comision = '{TxtGanancia.Text}' WHERE Vendedor = '{TxtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function RegistrarAtendedor()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"INSERT INTO Vendedor (Vendedor, Nombre, Tipo, Comision) VALUES('{TxtCodigo.Text}','{TxtNombre.Text}', '{ComboTipo.SelectedIndex}', '{TxtGanancia.Text}')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub TxtCodigo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCodigo.KeyPress
        Dim fc = New Functions
        fc.SoloNumerico(e)
    End Sub
    Private Sub TxtGanancia_LostFocus(sender As Object, e As EventArgs) Handles TxtGanancia.LostFocus
        If Val(TxtGanancia.Text) > 0 Then
            TxtGanancia.Text = Format(Val(TxtGanancia.Text), "00")
        End If
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim sql = "DELETE FROM Vendedor WHERE Vendedor = " & TxtCodigo.Text
        Try
            Dim Response = MsgBox("¿Seguro que desea eliminar el vendedor " & TxtNombre.Text & "?", vbYesNo)
            If Response = vbYes Then
                myConnection.Open()
                Dim comando As New OdbcCommand(sql, myConnection)
                comando.ExecuteNonQuery()
                myConnection.Close()
                TxtCodigo.Text = ""
                TxtNombre.Text = ""
                TxtGanancia.Text = ""
                ComboTipo.SelectedIndex = -1
                LoadTable()
                MsgBox("Vendedor eliminado exitosamente.")
            End If
        Catch ex As Exception
            MsgBox("Error", vbCritical, "Error")
        End Try
    End Sub

    Private Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
        Dim fn = New Functions
        fn.LimpiarCampos("Atendedores", False)
    End Sub
    Private Sub BtnFirst_Click(sender As Object, e As EventArgs) Handles BtnFirst.Click
        ShiftAtendedores("first")
    End Sub

    Private Sub BtnPrevious_Click(sender As Object, e As EventArgs) Handles BtnPrevious.Click
        ShiftAtendedores("prev")
    End Sub

    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        ShiftAtendedores("next")
    End Sub

    Private Sub BtnLast_Click(sender As Object, e As EventArgs) Handles BtnLast.Click
        ShiftAtendedores("last")
    End Sub
    Private Sub ShiftAtendedores(Optional Operation = "next")
        Try
            Dim Sql = ""
            Select Case Operation
                Case "next"
                    Sql = $"SELECT TOP 1 * FROM Vendedor WHERE Vendedor > '{TxtCodigo.Text}' ORDER BY 1 ASC"
                Case "prev"
                    Sql = $"SELECT TOP 1 * FROM Vendedor WHERE Vendedor < '{TxtCodigo.Text}' ORDER BY 1 DESC"
                Case "first"
                    Sql = $"SELECT TOP 1 * FROM Vendedor ORDER BY 1 ASC"
                Case "last"
                    Sql = $"SELECT TOP 1 * FROM Vendedor ORDER BY 1 DESC"
                Case Else
                    Sql = $"SELECT TOP 1 * FROM Vendedor WHERE Vendedor = 1 ORDER BY 1 ASC"
            End Select
            FillFields(Sql, False)
        Catch ex As Exception
            MsgBox(ex)
        End Try
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim Row = DataGridView1.CurrentRow()
        Dim a = Row.Cells(0).Value()
        Dim Sql = $"SELECT * FROM Vendedor WHERE Vendedor = {a}"
        Try
            myConnection.Open()
            Dim Comando As New OdbcCommand(Sql, myConnection)
            Dim Rows = Comando.ExecuteReader()
            While Rows.Read()
                TxtCodigo.Text = Rows("Vendedor")
                TxtNombre.Text = Rows("Nombre")
                TxtGanancia.Text = Rows("Comision")
                If DBNull.Value.Equals(Rows("Tipo")) Then
                    ComboTipo.SelectedIndex = -1
                Else
                    ComboTipo.SelectedIndex = Rows("Tipo")
                End If
            End While
            myConnection.Close()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub txtBusqueda_KeyUp(sender As Object, e As KeyEventArgs) Handles txtBusqueda.KeyUp
        Dim filter = txtBusqueda.Text
        LoadTable(filter)
    End Sub
End Class