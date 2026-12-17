Imports System.Data.Odbc
Public Class Impuestos

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
    End Sub

    Private Sub Impuestos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToParent()
        BuscarImpuestos()
    End Sub

    Private Sub TxtCodigo_LostFocus(sender As Object, e As EventArgs) Handles TxtCodigo.LostFocus
        Try
            Dim Codigo = TxtCodigo.Text
            Dim Sql = "SELECT * FROM Impuesto WHERE Codigo = '" & Codigo & "'"
            If Codigo <> "" Then
                Dim Impuestos = FillFieldsImpuesto(Sql)
                If Impuestos = False Then
                    Dim Functions = New Functions
                    Functions.LimpiarCampos("Impuestos", True)
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
        Dim Functions = New Functions
        Functions.LimpiarCampos("Impuestos")
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Try
            If Trim(TxtCodigo.Text) <> "" And Trim(TxtDescripcion.Text) <> "" Then
                Dim existe = ExisteImpuesto()
                If existe Then
                    Dim actualizada = ActualizarImpuesto()
                    If actualizada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Actualizado")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                Else
                    Dim registrada = RegistrarImpuesto()
                    If registrada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Registrada")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                End If
            Else
                MsgBox("Campos vacíos.", vbExclamation, "Advertencia")
            End If
            BuscarImpuestos()
        Catch ex As Exception
            MsgBox(ex, vbCritical, "Error")
        End Try
    End Sub

    Private Function ExisteImpuesto()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Impuesto WHERE Codigo = '{TxtCodigo.Text}'"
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

    Private Function RegistrarImpuesto()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"INSERT INTO Impuesto (Codigo, Descripcion, Tasa) VALUES('{TxtCodigo.Text}','{TxtDescripcion.Text}', '{TxtTasa.Text}')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function ActualizarImpuesto()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE Impuesto SET Descripcion = '{TxtDescripcion.Text}', Tasa = '{TxtTasa.Text}' WHERE Codigo = '{TxtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function FillFieldsImpuesto(sql)
        Try
            myConnection.Open()
            Dim Comando As New OdbcCommand(sql, myConnection)
            Dim Impuesto = Comando.ExecuteReader()
            If Impuesto.HasRows Then
                While Impuesto.Read()
                    TxtCodigo.Text = Impuesto("Codigo")
                    TxtDescripcion.Text = Impuesto("Descripcion")
                    TxtTasa.Text = Impuesto("Tasa")
                End While
                myConnection.Close()
            Else
                Return False
            End If
            Return True
        Catch ex As Exception
            myConnection.Close()
            Return False
        End Try
    End Function

    Private Sub ShiftImpuesto(Optional Operation = "next")
        Try
            Dim Sql = ""
            Select Case Operation
                Case "next"
                    Sql = $"SELECT TOP 1 * FROM Impuesto WHERE Codigo > '{TxtCodigo.Text}' ORDER BY 1 ASC"
                Case "prev"
                    Sql = $"SELECT TOP 1 * FROM Impuesto WHERE Codigo < '{TxtCodigo.Text}' ORDER BY 1 DESC"
                Case "first"
                    Sql = $"SELECT TOP 1 * FROM Impuesto ORDER BY 1 ASC"
                Case "last"
                    Sql = $"SELECT TOP 1 * FROM Impuesto ORDER BY 1 DESC"
                Case Else
                    Sql = $"SELECT TOP 1 * FROM Impuesto WHERE Codigo = 1 ORDER BY 1 ASC"
            End Select
            FillFieldsImpuesto(Sql)
        Catch ex As Exception
            MsgBox(ex)
        End Try
    End Sub

    Private Sub BtnFirst_Click(sender As Object, e As EventArgs) Handles BtnFirst.Click
        ShiftImpuesto("first")
    End Sub

    Private Sub BtnPrevious_Click(sender As Object, e As EventArgs) Handles BtnPrevious.Click
        ShiftImpuesto("prev")
    End Sub

    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        ShiftImpuesto("next")
    End Sub

    Private Sub BtnLast_Click(sender As Object, e As EventArgs) Handles BtnLast.Click
        ShiftImpuesto("last")
    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        Dim Sql = $"DELETE FROM Impuesto WHERE Codigo = '{TxtCodigo.Text}'"
        Try
            Dim Response = MsgBox("¿Seguro que desea eliminar el impuesto " & TxtDescripcion.Text & "?", vbYesNo)
            If Response = vbYes Then
                myConnection.Open()
                Dim comando As New OdbcCommand(Sql, myConnection)
                comando.ExecuteNonQuery()
                myConnection.Close()
                TxtCodigo.Text = ""
                TxtDescripcion.Text = ""
                TxtTasa.Text = ""
                MsgBox("Impuesto eliminado exitosamente.")
            End If
        Catch ex As Exception
            MsgBox("Error", vbCritical, "Error")
        End Try
    End Sub

    Private Sub TxtTasa_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtTasa.KeyPress
        Dim Func = New Functions
        Func.SoloNumerico(e)
    End Sub

    Private Sub BuscarImpuestos(Optional filter = "")
        Dim cadena
        If filter = "" Then
            cadena = "SELECT Codigo,Descripcion FROM Impuesto ORDER BY Codigo"
        Else
            cadena = "SELECT Codigo,Descripcion FROM Impuesto WHERE Codigo LIKE '%" & filter & "%' OR Descripcion LIKE '%" & filter & "%'"
        End If
        Try
            myConnection.Open()
            Dim Comando As New OdbcCommand(cadena, myConnection)
            Dim reader = Comando.ExecuteReader()
            DataGVImpuestos.Rows.Clear()
            While reader.Read()
                DataGVImpuestos.Rows.Add(
                    reader("Codigo").ToString,
                    reader("Descripcion").ToString)
            End While
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs)
        Dim filter = txtBusqueda.Text
        BuscarImpuestos(filter)
    End Sub

    Private Sub DataGVImpuestos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGVImpuestos.CellClick
        Dim Row = DataGVImpuestos.CurrentRow()
        Dim CodSelected = Row.Cells(0).Value()
        Dim Sql = $"SELECT * FROM Impuesto WHERE Codigo = '{CodSelected}'"
        Try
            myConnection.Open()
            Dim Comando As New OdbcCommand(Sql, myConnection)
            Dim reader = Comando.ExecuteReader()
            While reader.Read()
                TxtCodigo.Text = reader("Codigo")
                TxtDescripcion.Text = reader("Descripcion")
                TxtTasa.Text = reader("Tasa")
            End While
            myConnection.Close()
            BtnEliminar.Enabled = True
            BtnLimpiar.Enabled = True
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Private Sub txtBusqueda_KeyUp(sender As Object, e As KeyEventArgs) Handles txtBusqueda.KeyUp
        Dim filter = txtBusqueda.Text
        BuscarImpuestos(filter)
    End Sub
End Class