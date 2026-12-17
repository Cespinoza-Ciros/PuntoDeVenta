Imports System.Data.Odbc

Public Class Usuarios
    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub Usuarios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadTable()
        LoadComboBoxPerfiles()
        LoadComboBoxCajas()
        SwitchFields("Inicial")
    End Sub

    Private Sub LoadComboBoxPerfiles()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT * FROM Perfiles ORDER BY PerfDes"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbPerfiles.ValueMember = "PerfCod"
                CmbPerfiles.DisplayMember = "PerfDes"
                CmbPerfiles.DataSource = dt
                CmbPerfiles.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxCajas()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT * FROM Cajas ORDER BY desCaja"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbCajas.ValueMember = "idCaja"
                CmbCajas.DisplayMember = "desCaja"
                CmbCajas.DataSource = dt
                CmbCajas.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadTable()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = "SELECT * FROM Usuarios ORDER BY UsrNombre"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DataGridView1.Rows.Clear()
                While reader.Read()
                    DataGridView1.Rows.Add(
                        reader("UsrCod").ToString,
                        reader("UsrNombre").ToString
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
                Dim Sql = $"SELECT * FROM Usuarios LEFT JOIN AccesosEmp ae ON ae.UsrCod = Usuarios.UsrCod WHERE Usuarios.UsrCod = '{a}'"
                Mycon.Open()
                Dim Cmd As New OdbcCommand(Sql, Mycon)
                Dim Reader = Cmd.ExecuteReader()
                If Reader.HasRows Then
                    While Reader.Read()
                        'TextBox
                        TxtCodigo.Text = Reader("UsrCod")
                        TxtNombre.Text = Reader("UsrNombre")
                        TxtPass.Text = Reader("UsrPass")
                        TxtPassConfirm.Text = Reader("UsrPass")
                        'Combobox
                        CmbPerfiles.SelectedValue = Reader("PerfCod")
                        CmbCajas.SelectedValue = Reader("Caja")
                        'Checkbox
                        ChkAdministrador.Checked = If(Reader("UsrAdmin") = "1", True, False)
                        'RadioButton
                        If Reader("UsrAdmin") <> "1" Then
                            RdLectura.Checked = If(Reader("Modifica") = "0", True, False)
                            RdLecturaEscritura.Checked = If(Reader("Modifica") = "1", True, False)
                        Else
                            RdLectura.Checked = False
                            RdLecturaEscritura.Checked = False
                        End If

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

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If TxtPass.Text = TxtPassConfirm.Text Then
            SaveTableUsuarios()
            If ChkAdministrador.Checked = False Then
                SaveTableAccesosEmp()
            End If
            LoadTable()
        Else
            MsgBox("Las contraseñas no coinciden.", vbOKOnly, "Error")
        End If
    End Sub

    Private Sub SaveTableUsuarios()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim isAdmin As Integer

                isAdmin = If(ChkAdministrador.Checked, 1, 0)

                Dim sql = $"INSERT INTO Usuarios(UsrCod, UsrNombre, UsrPass, UsrAdmin)
                    VALUES('{TxtCodigo.Text}', '{TxtNombre.Text}', '{TxtPass.Text}',{isAdmin})"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                MsgBox("Usuario registrado correctamente", vbOK, "Registro Nuevo Usuario")
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub SaveTableAccesosEmp()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim perfil As Integer
                Dim Modifica As String = "NULL"
                If CType(CmbPerfiles.SelectedValue, String) <> "" Then
                    perfil = CmbPerfiles.SelectedValue
                End If
                Modifica = If(RdLecturaEscritura.Checked, "1", "0")
                Dim sql = $"INSERT INTO AccesosEmp(UsrCod, EmpCodigo, PerfCod, Modifica, Sistema, Caja)
                            VALUES('{TxtCodigo.Text}', '{Gl_CODEMPRESA}', {perfil}, {Modifica}, '{Gl_CODSISTEMA}', {Gl_Caja})"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click

        Dim response = MsgBox("¿Seguro que desea eliminar este registro?", vbYesNoCancel, "Eliminación de usuarios")

        If response = vbYes Then
            If DataExistUsuarios(TxtCodigo.Text) Then
                If DeleteFromAccesosEmp(TxtCodigo.Text) = True Then
                    If DeleteFromUsuarios(TxtCodigo.Text) = True Then
                        MsgBox("Registro eliminado exitosamente.", vbOKOnly, "Registro eliminado")
                    End If
                End If
                LoadTable()
            Else
                MsgBox("El usuario no se ha encontrado.")
            End If
        End If

    End Sub

    Private Function DeleteFromAccesosEmp(UsrCod As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM AccesosEmp Where UsrCod = '{UsrCod}'"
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

    Private Function DeleteFromUsuarios(UsrCod As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM Usuarios Where UsrCod = '{UsrCod}'"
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

    Private Function DataExistUsuarios(UsrCod As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Usuarios WHERE UsrCod = '{UsrCod}'"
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

    Private Function UpdateUsuarios(UsrCod As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim isAdmin = If(ChkAdministrador.Checked, 1, 0)
                Dim sql = $"UPDATE Usuarios SET UsrNombre='{TxtNombre.Text}', UsrPass='{TxtPass.Text}', UsrAdmin={isAdmin} WHERE UsrCod='{UsrCod}' "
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

    Private Function UpdateAccesosEmp(UsrCod As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim perfil As Integer
                Dim Modifica As String = "NULL"
                If CType(CmbPerfiles.SelectedValue, String) <> "" Then
                    perfil = CmbPerfiles.SelectedValue
                End If
                Modifica = If(RdLecturaEscritura.Checked, "1", "0")

                Dim isAdmin = If(ChkAdministrador.Checked, 1, 0)
                Dim sql = $"UPDATE AccesosEmp SET PerfCod={perfil}, Modifica={Modifica} WHERE UsrCod='{UsrCod}' "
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

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        SwitchFields("Nuevo")
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        SwitchFields("Inicial")
    End Sub

    Private Sub SwitchFields(Action As String)
        Select Case Action
            Case "Nuevo"
                TxtCodigo.Enabled = True
                TxtCodigo.Text = ""
                TxtNombre.Enabled = True
                TxtNombre.Text = ""
                TxtPass.Enabled = True
                TxtPass.Text = ""
                TxtPassConfirm.Enabled = True
                TxtPassConfirm.Text = ""

                CmbPerfiles.SelectedIndex = -1
                CmbPerfiles.Enabled = True
                CmbCajas.SelectedIndex = -1
                CmbCajas.Enabled = True

                ChkAdministrador.Checked = False
                ChkAdministrador.Enabled = True

                RdLectura.Checked = False
                RdLectura.Enabled = True

                RdLecturaEscritura.Checked = False
                RdLecturaEscritura.Enabled = True

                BtnGuardar.Visible = True
                BtnCancelar.Visible = True
                BtnNuevo.Visible = False
                BtnEditar.Visible = False
                BtnEliminar.Visible = False

            Case "Inicial"
                TxtCodigo.Enabled = False
                TxtCodigo.Text = ""
                TxtNombre.Enabled = False
                TxtNombre.Text = ""
                TxtPass.Enabled = False
                TxtPass.Text = ""
                TxtPassConfirm.Enabled = False
                TxtPassConfirm.Text = ""

                CmbPerfiles.SelectedIndex = -1
                CmbPerfiles.Enabled = False
                CmbCajas.SelectedIndex = -1
                CmbCajas.Enabled = False

                ChkAdministrador.Checked = False
                ChkAdministrador.Enabled = False

                RdLectura.Checked = False
                RdLectura.Enabled = False
                RdLecturaEscritura.Checked = False
                RdLecturaEscritura.Enabled = False

                BtnGuardar.Visible = False
                BtnCancelar.Visible = False
                BtnCancelar.Visible = False
                BtnConfirmar.Visible = False
                BtnNuevo.Visible = True
                BtnEditar.Visible = False

            Case "Editar"
                TxtCodigo.Enabled = False
                TxtNombre.Enabled = True
                TxtPass.Enabled = True
                TxtPassConfirm.Enabled = True

                CmbPerfiles.Enabled = True
                CmbCajas.Enabled = True

                ChkAdministrador.Enabled = True

                RdLectura.Enabled = True
                RdLecturaEscritura.Enabled = True

                BtnGuardar.Visible = False
                BtnCancelar.Visible = True
                BtnConfirmar.Visible = True
                BtnNuevo.Visible = False
                BtnEliminar.Visible = False
                BtnEditar.Visible = False
        End Select
    End Sub

    Private Sub ChkAdministrador_Click(sender As Object, e As EventArgs) Handles ChkAdministrador.Click
        If ChkAdministrador.Checked Then
            RdLectura.Checked = False
            RdLecturaEscritura.Checked = False
            RdLectura.Enabled = False
            RdLecturaEscritura.Enabled = False
        Else
            RdLectura.Enabled = True
            RdLecturaEscritura.Enabled = True
        End If
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchFields("Editar")
    End Sub

    Private Sub BtnConfirmar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        If TxtPass.Text = TxtPassConfirm.Text Then
            Dim codUsr = TxtCodigo.Text
            If UpdateUsuarios(codUsr) = True Then
                If ChkAdministrador.Checked = False Then
                    If UpdateAccesosEmp(codUsr) = True Then
                        MsgBox("Usuario actualizado correctamente.", vbOKOnly, "Registro de usuarios")
                    Else
                        MsgBox("Error al intentar registrar los permisos del usuario.", vbCritical, "Registro de usuarios")
                    End If
                Else
                    MsgBox("Usuario actualizado correctamente.", vbOKOnly, "Registro de usuarios")
                End If
            Else
                MsgBox("Error al intentar registrar los usuarios.", vbCritical, "Registro de usuarios")
            End If
            SwitchFields("Inicial")
            LoadTable()
        Else
            MsgBox("Las contraseñas no coinciden.", vbOKOnly, "Error")
        End If
    End Sub
End Class