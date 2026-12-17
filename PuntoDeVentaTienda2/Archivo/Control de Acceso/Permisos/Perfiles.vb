Imports System.Data.Odbc


Public Class Perfiles
    Private Sub Perfiles_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        FillTree() 'llena de items el arbol de permisos disponibles
        FillDataGrid() 'llena datagrid
        SwitchEnable("Inicial") 'config inicial para disponibilizar los elementos del formulario
    End Sub

    Private Sub FillTree()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim ndRaiz As TreeNode = Nothing
            Dim ndPrincipal As TreeNode = Nothing
            Dim ndHijo As TreeNode = Nothing

            Dim nombrePrincipal As String = String.Empty
            Try
                Dim sql = $"SELECT * FROM menu WHERE MenuSistema='{Gl_CODSISTEMA}' ORDER BY MenuCod, MenuSub, MenuOpc ASC"
                Dim cmd As New OdbcCommand(sql, mycon)
                mycon.Open()
                Dim reader = cmd.ExecuteReader()
                Dim item As String
                Dim menuCod = -1
                Dim node1 As New TreeNode
                Dim node2 As New TreeNode

                TrvPerfiles.Nodes.Add("Menús del Sistema")
                While reader.Read()
                    Dim key = reader("MenuCod") & "," & reader("MenuSub") & "," & reader("MenuOpc")
                    item = reader.Item("MenuDes")

                    If menuCod = reader("MenuCod") Then
                        If reader("MenuOpc") = 0 Then 'Menu level 2
                            TrvPerfiles.SelectedNode = node1
                            node2 = TrvPerfiles.SelectedNode.Nodes.Add(key, item)
                        ElseIf reader("MenuOpc") > 0 Then 'Menu level 3
                            TrvPerfiles.SelectedNode = node2
                            TrvPerfiles.SelectedNode.Nodes.Add(key, item)
                        End If
                    Else 'Menu level 1
                        menuCod = reader("MenuCod")
                        node1 = TrvPerfiles.Nodes.Add(key, item)
                    End If
                End While

                TrvPerfiles.ExpandAll()
                TrvPerfiles.SelectedNode = TrvPerfiles.Nodes(0)
                TrvPerfiles.Select()
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub TrvPerfiles_AfterCheck(sender As Object, e As TreeViewEventArgs) Handles TrvPerfiles.AfterCheck
        If e.Action <> TreeViewAction.Unknown Then 'se evita error al hacer check mediante actualización de estados
            Dim enable = False
            If e.Node.Checked = True Then
                enable = True
            End If
            Try
                For Each node In e.Node.Nodes
                    node.Checked = enable
                    If node.Nodes.Count > 0 Then
                        For Each node2 In node.Nodes
                            node2.Checked = enable
                        Next
                    End If
                Next
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub FillDataGrid()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT PerfCod, PerfDes FROM perfiles"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DgvPerfiles.Rows.Clear()
                While reader.Read()
                    DgvPerfiles.Rows.Add(
                        reader("perfcod").ToString,
                        reader("perfdes").ToString
                    )
                End While
                DgvPerfiles.ClearSelection()
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub DgvPerfiles_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPerfiles.CellClick
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Row = DgvPerfiles.CurrentRow()
                Dim a = Row.Cells(0).Value()
                Dim sql = $"SELECT MenuCod, MenuSub, MenuOpc FROM AccesosPerf WHERE MenuSist='{Gl_CODSISTEMA}' AND PerfCod = {a} ORDER BY MenuCod, MenuSub, MenuOpc ASC"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                Dim node As TreeNode
                Dim node2 As TreeNode
                Dim node3 As TreeNode

                For Each node In TrvPerfiles.Nodes
                    node.Checked = False
                    For Each node2 In node.Nodes
                        node2.Checked = False
                        For Each node3 In node2.Nodes
                            node3.Checked = False
                        Next
                    Next
                Next
                txtCodigo.Text = Row.Cells(0).Value()
                TxtDescripcion.Text = Row.Cells(1).Value()
                While reader.Read
                    For Each node In TrvPerfiles.Nodes
                        For Each node2 In node.Nodes
                            If node2.Name = reader("MenuCod") & "," & reader("MenuSub") & "," & reader("MenuOpc") Then
                                node2.Checked = True
                            End If
                        Next
                    Next
                End While
                SwitchEnable("itemSeleccionado")
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Public Function UpdatePermissions()
        For Each node In TrvPerfiles.Nodes
            For Each node2 In node.Nodes
                If node2.checked = True Then
                    Using mycon As New OdbcConnection(myStringConnection) 'se registran permisos hijos
                        Try
                            Dim sql = $"INSERT INTO AccesosPerf(PerfCod, MenuCod, MenuSub, MenuOpc, MenuSist) VALUES({txtCodigo.Text}, {node2.Name}, '{Gl_CODSISTEMA}')"
                            mycon.Open()
                            Dim cmd As New OdbcCommand(sql, mycon)
                            cmd.ExecuteNonQuery()
                        Catch ex As Exception
                            Return False
                        End Try
                    End Using
                End If
                For Each node3 In node2.Nodes
                    If node3.checked = True Then
                        Using mycon As New OdbcConnection(myStringConnection) 'se registran permisos nietos
                            Try
                                Dim sql = $"INSERT INTO AccesosPerf(PerfCod, MenuCod, MenuSub, MenuOpc, MenuSist) VALUES({txtCodigo.Text}, {node3.Name}, '{Gl_CODSISTEMA}')"
                                mycon.Open()
                                Dim cmd As New OdbcCommand(sql, mycon)
                                cmd.ExecuteNonQuery()
                            Catch ex As Exception
                                Return False
                            End Try
                        End Using
                    End If
                Next
            Next
        Next
        Return True
    End Function

    Public Function UpdateDescriptionProfile()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE Perfiles SET PerfDesc='{TxtDescripcion.Text}' WHERE PerfCod={txtCodigo.Text})"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function DeletePermissions()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM AccesosPerf WHERE MenuSist='{Gl_CODSISTEMA}' AND PerfCod={txtCodigo.Text}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function DeleteProfile()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM Perfiles WHERE PerfCod='{txtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function InsertProfile()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"INSERT INTO Perfiles(PerfCod, PerfDes) VALUES({txtCodigo.Text}, '{TxtDescripcion.Text}')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If DeletePermissions() = True Then 'se eliminan todos los permisos asociados al perfil
            If UpdatePermissions() = True Then 'se registran todos los permisos seleccionados
                UpdateDescriptionProfile() 'se actualiza la descripción del perfil
                MsgBox("Perfil Actualizado correctamente", vbOKOnly, "Actualización Perfil")
            Else
                MsgBox("No se han podido actualizar los permisos.", vbOKOnly, "Error")
            End If
        Else
            MsgBox("No se han podido actualizar los permisos.", vbOKOnly, "Error")
        End If
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        SwitchEnable("Inicial")
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchEnable("Edicion")
    End Sub

    Private Sub SwitchEnable(Action As String)
        Select Case Action
            Case "Inicial"
                BtnGuardar.Visible = False
                BtnCancelar.Visible = False
                BtnEditar.Visible = False
                BtnEliminar.Visible = False
                BtnNuevo.Visible = True
                BtnRegistrar.Visible = False
            Case "Edicion"
                BtnGuardar.Visible = True
                BtnCancelar.Visible = True
                BtnEditar.Visible = False
                TxtDescripcion.Enabled = True
                BtnEliminar.Visible = False
                BtnNuevo.Visible = False
                BtnRegistrar.Visible = False
            Case "Nuevo"
                txtCodigo.Enabled = True
                txtCodigo.Text = ""
                TxtDescripcion.Enabled = True
                TxtDescripcion.Text = ""
                BtnEditar.Visible = False
                BtnEliminar.Visible = False
                BtnCancelar.Visible = False
                BtnNuevo.Visible = False
                BtnRegistrar.Visible = True

                For Each node In TrvPerfiles.Nodes
                    node.Checked = False
                    If node.Nodes.Count > 0 Then
                        For Each node2 In node.Nodes
                            node2.Checked = False
                        Next
                    End If
                Next
            Case "itemSeleccionado"
                BtnEditar.Visible = True
                BtnEliminar.Visible = True
                BtnNuevo.Visible = True
                BtnRegistrar.Visible = False
        End Select
    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        Dim response = MsgBox("¿Desea eliminar el registro selccionado?", vbYesNoCancel, "Confirmación")
        If response = vbYes Then
            If DeleteProfile() = True Then
                If DeletePermissions() = True Then
                    SwitchEnable("Inicial")
                    FillDataGrid()
                    MsgBox("Perfil eliminado correctamente")
                End If
            End If
        End If
    End Sub

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        SwitchEnable("Nuevo")
    End Sub

    Private Sub BtnRegistrar_Click(sender As Object, e As EventArgs) Handles BtnRegistrar.Click
        Dim response = MsgBox("¿Seguro que desea registrar este perfil '" & TxtDescripcion.Text & "'?", vbYesNoCancel, "Registro de usuario")
        If response = vbYes Then
            If InsertProfile() = True Then
                If UpdatePermissions() = True Then
                    FillDataGrid()
                    MsgBox("El perfil se ha registrado correctamente.", vbOKOnly, "Perfil Registrado")
                End If
            End If
        End If
    End Sub
End Class