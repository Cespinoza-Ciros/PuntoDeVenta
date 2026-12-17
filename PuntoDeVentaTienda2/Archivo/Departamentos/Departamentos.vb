Imports System.Data.Odbc
Imports System.IO

<DebuggerDisplay("{GetDebuggerDisplay(),nq}")>
Public Class Departamentos
    Private Sub Departamentos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Me.CenterToParent()
        LoadTable()
        GetImagen()
        btnEliminar.Enabled = False
    End Sub
    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Me.Close()
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles btnGuardar.Click
        Try
            If Val(txtCodigo.Text) > 0 And Trim(txtDescripcion.Text) <> "" Then
                Dim existe = ExisteDepartamento()
                If existe Then
                    Dim actualizada = ActualizarDepartamento()
                    If actualizada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Actualizado")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                Else
                    Dim registrada = RegistrarDepartamento()
                    If registrada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Registrada")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                End If
                LoadTable()
                LimpiarCampos()
            Else
                MsgBox("Campos vacíos.", vbExclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex, vbCritical, "Error")
        End Try
    End Sub

    Private Function ExisteDepartamento()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Departamentos WHERE CodDepto = {txtCodigo.Text}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
                mycon.Close()
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function RegistrarDepartamento()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim menurapido = If(checkMenuRapido.Checked, 1, 0)
                Dim parametro = If(txtParametro.Text = "", 0, txtParametro.Text)
                Dim sql = $"INSERT INTO Departamentos (CodDepto, Descripcion, Margen, Imagen, menuRapido) VALUES('{txtCodigo.Text}','{txtDescripcion.Text}', '{parametro}','{CmbIcono.SelectedValue}', {menurapido})"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                mycon.Close()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function ActualizarDepartamento()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim menurapido = If(checkMenuRapido.Checked, 1, 0)
                Dim parametro = If(txtParametro.Text = "", 0, txtParametro.Text)
                Dim sql = $"UPDATE Departamentos SET Descripcion = '{txtDescripcion.Text}',Imagen = '{CmbIcono.SelectedValue}', Margen = '{parametro}', menuRapido = {menurapido} WHERE CodDepto = '{txtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                mycon.Close()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub LoadTable()
        Dim cadena = "SELECT CodDepto, Descripcion FROM Departamentos ORDER BY Descripcion"
        Try
            myConnection.Open()
            myCommand.CommandText = cadena
            Dim reader = myCommand.ExecuteReader()
            DataGridView1.Rows.Clear()
            While reader.Read()
                DataGridView1.Rows.Add(reader("CodDepto").ToString, reader("Descripcion").ToString)
            End While
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim row = DataGridView1.CurrentRow()
        Dim codSelected = row.Cells(0).Value()
        FillFields(codSelected)
        RetrieveImage(codSelected)
    End Sub

    Private Sub FillFields(codSelected As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Departamentos WHERE CodDepto = {codSelected}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    While reader.Read
                        If reader("menuRapido") = "1" Then
                            checkMenuRapido.Checked = True
                        Else
                            checkMenuRapido.Checked = False
                        End If
                        txtCodigo.Text = reader("CodDepto")
                        txtDescripcion.Text = reader("Descripcion")
                        txtParametro.Text = reader("Margen")
                        CmbIcono.SelectedValue = reader("Imagen")
                        btnEliminar.Enabled = If(DepartamentoEnUso(reader("codDepto")) = True, False, True)
                    End While
                    btnLimpiar.Enabled = True
                Else
                    MsgBox("Registro no encontrado")
                End If
                mycon.Close()
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim enUso = DepartamentoEnUso(txtCodigo.Text)

        If enUso Then
            MsgBox("Este departamento está siendo utilizado por uno o más artículos y no puede ser eliminado")
        Else
            Dim eliminado = EliminarDepartamento(txtCodigo.Text)
            If eliminado = True Then
                LoadTable()
                MsgBox("Registro eliminado exitosamente")
            Else
                MsgBox("Error al intentar eliminar este registro")
            End If
        End If

    End Sub

    Private Function EliminarDepartamento(codDepto)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM Departamentos WHERE CodDepto = {codDepto}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                mycon.Close()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub txtCodigo_LostFocus(sender As Object, e As EventArgs) Handles txtCodigo.LostFocus
        Dim cod = txtCodigo.Text
        Dim sql = $"select * from Departamentos d left join iconos i on d.Imagen = i.id WHERE CodDepto = {cod}"
        If txtCodigo.Text <> "" Then
            Try
                
                If GetDepartamento(sql) Then
                Else
                    LimpiarCampos()
                End If
                myConnection.Close()
            Catch ex As Exception
                MsgBox(ex, vbCritical, "Error")
            End Try
        End If
    End Sub

    Private Sub RetrieveImage(Cod As String)
        Dim path As String = Environment.CurrentDirectory()
        Try
            Dim sql As String = $"SELECT ruta_imagen FROM DEPARTAMENTOS d left join iconos i on d.Imagen = i.id WHERE CodDepto = {cod}"
            
            Dim ruta As String = ""
            Dim result As String = ""
            Dim imageData As String
            Using mycon As New OdbcConnection(myStringConnection)
            Try
                    mycon.Open()
                    Dim cmd As New OdbcCommand(sql, mycon)
                    result = cmd.ExecuteScalar()
                    mycon.Close()
                Catch ex As Exception
                    mycon.Close()
                End Try
            End Using
            If result IsNot DBNull.Value Then
                imageData = result.ToString()
            Else
                imageData = "" ' O algún valor predeterminado
            End If
            If Not imageData Is Nothing Then
                
                ruta = path & "\iconos\" & imageData
                If File.Exists(ruta) Then
                    PictureBox1.Image = Image.FromFile(ruta)
                Else
                    ruta = path & "\iconos\NO_EXISTE_ICONO.png"
                    PictureBox1.Image = Image.FromFile(ruta)
                End If
            Else
                PictureBox1.Image = Image.FromFile(path & "\iconos\NO_EXISTE_ICONO.png")
                MessageBox.Show("No se encontró la imagen en la ruta: " & ruta)
            End If
            
        Catch ex As Exception
            PictureBox1.Image = Image.FromFile(path & "\iconos\NO_EXISTE_ICONO.png")
            MessageBox.Show("No se encontró la imagen en la ruta: " & ex.Message)
        End Try
    End Sub

    Private Function GetDepartamento(sql)
        Try
            myConnection.Open()
            myCommand.CommandText = sql
            Dim reader = myCommand.ExecuteReader()
            If reader.HasRows Then
                While reader.Read()
                    txtCodigo.Text = reader("CodDepto").ToString
                    FillFields(txtCodigo.Text)
                    RetrieveImage(txtCodigo.Text)

                End While
            End If
            myConnection.Close()
            Return True
        Catch ex As Exception
            myConnection.Close()
            Return False
        End Try
    End Function

    Private Sub LimpiarCampos(Optional BotonLimpiar = False)
        If BotonLimpiar Then
            txtCodigo.Text = ""
        End If
        txtDescripcion.Text = ""
        txtParametro.Text = ""
        checkMenuRapido.Checked = False
        btnEliminar.Enabled = False
        PictureBox1.Image = Nothing
        CmbIcono.SelectedIndex = 0
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        LimpiarCampos(True)
    End Sub

    Private Sub txtCodigo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCodigo.KeyPress
        Dim Func = New Functions
        Func.SoloNumerico(e)
        If e.KeyChar = Chr(13) Then
            If txtCodigo.Text <> "" Then
                FillFields(txtCodigo.Text)
                BuscarImpuestos(txtDescripcion.Text)
            End If
        End If
    End Sub

    Private Sub txtParametro_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtParametro.KeyPress
        Dim Func = New Functions
        Func.SoloNumerico(e)
    End Sub

    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        If txtCodigo.Text <> "" Then
            ShiftDepto("next")
        End If
    End Sub

    Private Sub BtnPrevious_Click(sender As Object, e As EventArgs) Handles BtnPrevious.Click
        If txtCodigo.Text <> "" Then
            ShiftDepto("prev")
        End If
    End Sub

    Private Sub BtnFirst_Click(sender As Object, e As EventArgs) Handles BtnFirst.Click
        ShiftDepto("first")
    End Sub

    Private Sub BtnLast_Click(sender As Object, e As EventArgs) Handles BtnLast.Click
        ShiftDepto("last")
    End Sub

    Private Sub ShiftDepto(Optional operation = "next")
        Try
            Dim sql = ""
            Select Case operation
                Case "next"
                    sql = $"SELECT TOP 1 * FROM Departamentos WHERE CodDepto > {txtCodigo.Text} ORDER BY 1 ASC"
                Case "prev"
                    sql = $"SELECT TOP 1 * FROM Departamentos WHERE CodDepto < {txtCodigo.Text} ORDER BY 1 DESC"
                Case "first"
                    sql = $"SELECT TOP 1 * FROM Departamentos ORDER BY 1 ASC"
                Case "last"
                    sql = $"SELECT TOP 1 * FROM Departamentos ORDER BY 1 DESC"
                Case Else
                    sql = $"SELECT TOP 1 * FROM Departamentos WHERE CodDepto = 1 ORDER BY 1 ASC"
            End Select
            If GetDepartamento(sql) Then
            Else
                'LimpiarCampos()
            End If
            'myConnection.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
    Private Sub BtnImprimir_Click(sender As Object, e As EventArgs) Handles BtnImprimir.Click
        MsgBox("Función no disponible")
    End Sub

    Private Sub BuscarImpuestos(Optional filter = "")
        Dim cadena
        If filter = "" Then
            cadena = "SELECT CodDepto,Descripcion FROM Departamentos ORDER BY CodDepto"
        Else
            cadena = "SELECT CodDepto,Descripcion FROM Departamentos WHERE CodDepto LIKE '%" & filter & "%' OR Descripcion LIKE '%" & filter & "%'"
        End If
        Try
            myConnection.Open()
            'Dim Comando As New OdbcCommand(cadena, myConnection)
            myCommand.CommandText = cadena
            Dim reader = myCommand.ExecuteReader()
            DataGridView1.Rows.Clear()
            While reader.Read()
                DataGridView1.Rows.Add(
                    reader("CodDepto").ToString,
                    reader("Descripcion").ToString)
            End While
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Private Sub txtBusqueda_KeyUp(sender As Object, e As KeyEventArgs) Handles txtBusqueda.KeyUp
        Dim filter = txtBusqueda.Text
        BuscarImpuestos(filter)
    End Sub

    Private Function DepartamentoEnUso(codDepto As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Articulos WHERE CodDepto = {codDepto}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
                mycon.Close()
            Catch ex As Exception
                Return False
            End Try
        End Using
        Return False
    End Function
    Private Sub GetImagen()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT * FROM iconos"
                mycon.Open()
                Dim dt As New DataTable
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                CmbIcono.DisplayMember = "nombre"
                CmbIcono.ValueMember = "id"
                CmbIcono.DataSource = dt
                mycon.Close()
            End Using
            CmbIcono.SelectedIndex = 0
        Catch ex As Exception

        End Try
    End Sub
    Private Sub CmbIcono_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbIcono.SelectedIndexChanged
        Dim path As String = Environment.CurrentDirectory()
        Try
            If CmbIcono.SelectedValue Is Nothing Then
                PictureBox1.Image = Image.FromFile(path & "\iconos\NO_EXISTE_ICONO.png")
                Exit Sub
            End If
            Dim Sql As String = "SELECT ruta_imagen FROM iconos WHERE id = " & CmbIcono.SelectedValue.ToString() & ""
            myConnection.Open()
            Dim comando As New OdbcCommand(Sql, myConnection)
            Dim result = comando.ExecuteScalar()
            Dim imageData As String
            If result IsNot DBNull.Value And result IsNot Nothing Then
                imageData = result.ToString()
            Else
                imageData = "" ' O algún valor predeterminado
            End If
            myConnection.Close()
            Dim ruta As String = path & "\iconos\" & imageData
            If File.Exists(ruta) Then
                PictureBox1.Image = Image.FromFile(ruta)
            Else
                PictureBox1.Image = Image.FromFile(path & "\iconos\NO_EXISTE_ICONO.png")
                'MessageBox.Show("No se encontró la imagen en la ruta: " & ruta)
            End If
        Catch ex As Exception
            myConnection.Close()
            PictureBox1.Image = Image.FromFile(path & "\iconos\NO_EXISTE_ICONO.png")
        End Try
        
        
    End Sub

End Class