Imports System.Data.Odbc

Public Class Cajeros
    Private Sub Cajeros_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadTable()
        SwitchFields("Inicial")
    End Sub

    Private Sub LoadTable()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = "SELECT CONCAT(Rut,'-',Dv) AS Rut, UsrCod, NombreCompleto FROM Personal ORDER BY NombreCompleto"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DataGridView1.Rows.Clear()
                While reader.Read()
                    DataGridView1.Rows.Add(
                        reader("Rut").ToString,
                        reader("UsrCod").ToString,
                        reader("NombreCompleto").ToString
                        )
                End While
                DataGridView1.ClearSelection()
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs
                                        ) Handles DataGridView1.CellClick
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Row = DataGridView1.CurrentRow()
                Dim a = Row.Cells(0).Value()
                Dim Sql = $"SELECT Rut, Dv, UsrCod, NombreCompleto FROM Personal WHERE CONCAT(Rut,'-',Dv) = '{a}'"
                Mycon.Open()
                Dim Cmd As New OdbcCommand(Sql, Mycon)
                Dim Reader = Cmd.ExecuteReader()
                If Reader.HasRows Then
                    While Reader.Read()
                        'TextBox
                        TxtRut.Text = Reader("Rut")
                        TxtDv.Text = Reader("Dv")
                        TxtUsuario.Text = Reader("UsrCod")
                        TxtNombreCompleto.Text = Reader("NombreCompleto")
                    End While
                    BtnEditar.Visible = True
                    BtnEliminar.Visible = True
                Else
                    MsgBox("Registro no encontrado.")
                End If
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub SwitchFields(Action As String)
        Select Case Action
            Case "Nuevo"
                TxtRut.Enabled = True
                TxtRut.Text = ""
                TxtDv.Enabled = True
                TxtDv.Text = ""
                TxtUsuario.Enabled = True
                TxtUsuario.Text = ""
                TxtNombreCompleto.Enabled = True
                TxtNombreCompleto.Text = ""

                BtnGuardar.Visible = True
                BtnCancelar.Visible = True
                BtnNuevo.Visible = False
                BtnEditar.Visible = False
                BtnEliminar.Visible = False

            Case "Inicial"
                TxtRut.Enabled = False
                TxtRut.Text = ""
                TxtDv.Enabled = False
                TxtDv.Text = ""
                TxtUsuario.Enabled = False
                TxtUsuario.Text = ""
                TxtNombreCompleto.Enabled = False
                TxtNombreCompleto.Text = ""

                BtnGuardar.Visible = False
                BtnCancelar.Visible = False
                BtnCancelar.Visible = False
                BtnConfirmar.Visible = False
                BtnNuevo.Visible = True
                BtnEditar.Visible = False

            Case "Editar"
                TxtRut.Enabled = False
                TxtDv.Enabled = False
                TxtUsuario.Enabled = True
                TxtNombreCompleto.Enabled = True

                BtnGuardar.Visible = False
                BtnCancelar.Visible = True
                BtnConfirmar.Visible = True
                BtnNuevo.Visible = False
                BtnEliminar.Visible = False
                BtnEditar.Visible = False
        End Select
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        SwitchFields("Nuevo")
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchFields("Editar")
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        SwitchFields("Inicial")
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If TxtRut.Text <> "" And TxtDv.Text <> "" And TxtUsuario.Text <> "" Then
            If SavePersonal() = True Then
                LoadTable()
                SwitchFields("Inicial")
                MsgBox("Cajero registrado correctamente", vbOKOnly, "Registro Nuevo Cajero")
            End If
        Else
            MsgBox("Se detectaron campos vacíos.", vbOKOnly, "Error")
        End If
    End Sub

    Private Function SavePersonal()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"INSERT INTO Personal(Rut, Dv, UsrCod, NombreCompleto)
                    VALUES('{TxtRut.Text}', '{TxtDv.Text}', '{TxtUsuario.Text}', '{TxtNombreCompleto.Text}')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
            Return False
        End Using
    End Function

    Private Sub BtnConfirmar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        If TxtRut.Text <> "" And TxtDv.Text <> "" And TxtUsuario.Text <> "" Then
            Dim rut = TxtRut.Text & "-" & TxtDv.Text

            If UpdatePersonal(rut) = True Then
                MsgBox("Usuario actualizado correctamente.", vbOKOnly, "Registro de usuarios")
            Else
                MsgBox("Error al intentar registrar al personal.", vbCritical, "Registro de personal")
            End If

            SwitchFields("Inicial")
            LoadTable()
        Else
            MsgBox("Se detectaron campos vacíos.", vbOKOnly, "Error")
        End If
        SwitchFields("Inicial")
    End Sub

    Private Function UpdatePersonal(Rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE Personal SET Rut='{TxtRut.Text}', Dv='{TxtDv.Text}', UsrCod='{TxtUsuario.Text}', NombreCompleto='{TxtNombreCompleto.Text}' WHERE CONCAT(Rut,'-',Dv)='{Rut}' "
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
            Return False
        End Using
    End Function

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        Dim response = MsgBox("¿Seguro que desea eliminar este registro?", vbYesNoCancel, "Eliminación de cajeros")
        Dim Rut = TxtRut.Text & "-" & TxtDv.Text

        If response = vbYes Then
            If DataExistPersonal(Rut) Then
                If DeleteFromPersonal(Rut) = True Then
                    MsgBox("Registro eliminado exitosamente.", vbOKOnly, "Registro eliminado")
                End If
                LoadTable()
            Else
                MsgBox("El usuario no se ha encontrado.")
            End If
        End If
    End Sub

    Private Function DataExistPersonal(Rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Personal WHERE CONCAT(Rut,'-',Dv) = '{Rut}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
                Return False
            End Try
        End Using
    End Function

    Private Function DeleteFromPersonal(Rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM Personal WHERE CONCAT(Rut,'-',Dv) = '{Rut}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End Using
        Return False
    End Function
End Class