Imports System.Data.Odbc
Public Class Cajas
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Private Sub Cajas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        CenterToScreen()
        LoadTale() 'Se cargan los datos de cajas a DataGridView
    End Sub

    Private Sub LoadTale()
        Dim Sql = "SELECT * FROM Cajas"
        Try
            Dim NotaVBoleta = False
            Dim NotaVPendiente = False
            myConnection.Open()
            myCommand.CommandText = Sql
            Dim reader = myCommand.ExecuteReader()
            DataGridView1.Rows.Clear()
            While reader.Read()
                If reader("NotaVBoleta") = 1 Then
                    NotaVBoleta = True
                End If
                If reader("NotaVPendiente") = 1 Then
                    NotaVPendiente = True
                End If
                DataGridView1.Rows.Add(reader("idCaja").ToString,
                                       reader("desCaja").ToString,
                                       reader("nFactura").ToString,
                                       reader("nGuia").ToString,
                                       reader("nBoleta").ToString,
                                       NotaVBoleta,
                                       NotaVPendiente)
            End While
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Private Sub TxtCodigo_LostFocus(sender As Object, e As EventArgs) Handles TxtCodigo.LostFocus
        If TxtCodigo.Text <> "" Then
            FillFields(SqlSearch(TxtCodigo.Text), True)
        End If
    End Sub

    Private Sub FillFields(sql As String, lostFocus As Boolean)
        Try
            myConnection.Open()
            myCommand.CommandText = sql
            Dim reader = myCommand.ExecuteReader()
            If reader.HasRows Then
                While reader.Read()
                    TxtCodigo.Text = reader("idCaja")
                    TxtDescripcion.Text = reader("desCaja")
                    TxtNFactura.Text = reader("nFactura")
                    TxtNGuia.Text = reader("nGuia")
                    TxtNBoleta.Text = reader("nBoleta")
                    If Val(reader("NotaVBoleta")) = 1 Then
                        CheckBoleta.Checked = True
                    Else
                        CheckBoleta.Checked = False
                    End If
                    If Val(reader("NotaVPendiente")) = 1 Then
                        CheckNVP.Checked = True
                    Else
                        CheckNVP.Checked = False
                    End If
                End While
            Else
                Dim fc = New Functions
                fc.LimpiarCampos("Cajas", lostFocus)
            End If
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
            MsgBox(ex, vbCritical, "Error")
        End Try
    End Sub
    Private Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
        Dim fc = New Functions
        fc.LimpiarCampos("Cajas", False)
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim Row = DataGridView1.CurrentRow()
        If e.RowIndex <> -1 Then
            Dim Id = DataGridView1.Rows(e.RowIndex) _
                .Cells(0).Value
            FillFields(SqlSearch(Id), False)
        End If
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Try
            If Trim(TxtCodigo.Text) <> "" And Trim(TxtDescripcion.Text) <> "" Then
                Dim existe = ExisteCaja()
                If existe Then
                    Dim actualizada = ActualizarCaja()
                    If actualizada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Actualizado")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                Else
                    Dim registrada = RegistrarCaja()
                    If registrada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Registrada")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                End If
                LoadTale()
            Else
                MsgBox("Campos vacíos.", vbExclamation, "Advertencia")
            End If
        Catch ex As Exception
            MsgBox(ex, vbCritical, "Error")
        End Try
    End Sub

    Private Function ExisteCaja()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = SqlSearch(TxtCodigo.Text)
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

    Private Function RegistrarCaja()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = SqlInsert
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function ActualizarCaja()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = SqlUpdate
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        Dim Response = MsgBox("¿Seguro que desea eliminar la caja " & TxtDescripcion.Text & "?", vbYesNo)
        If Response = vbYes Then
            DeleteData()
        End If
    End Sub

    Private Sub DeleteData()
        Try
            Dim Sql = $"DELETE FROM Cajas WHERE idCaja = '{TxtCodigo.Text}'"
            myConnection.Open()
            myCommand.CommandText = Sql
            myCommand.ExecuteNonQuery()
            myConnection.Close()
            Dim fn = New Functions
            fn.LimpiarCampos("Cajas", False)
            LoadTale()
            MsgBox("Registro eliminado exitosamente.")
        Catch ex As Exception
            MsgBox("Error", vbCritical, "Error")
        End Try
    End Sub

    Private Sub TxtNBoleta_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNBoleta.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub TxtNFactura_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNFactura.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub TxtNGuia_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNGuia.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private ReadOnly Property SqlSearch(Id)
        Get
            Dim Sql = $"SELECT * FROM Cajas WHERE idCaja = {Id}"
            Return Sql
        End Get
    End Property

    Private ReadOnly Property SqlUpdate
        Get
            Dim BoletaEspera = If(CheckBoleta.Checked, 1, 0)
            Dim NotaVenta = If(CheckNVP.Checked, 1, 0)
            Dim Sql =
                $"UPDATE Cajas SET 
                desCaja = '{TxtDescripcion.Text}', 
                nFactura = '{TxtNFactura.Text}',
                nBoleta = '{TxtNBoleta.Text}',
                nGuia = '{TxtNGuia.Text}',
                NotaVBoleta = '{BoletaEspera}',
                NotaVPendiente = '{NotaVenta}'
            WHERE idCaja = '{TxtCodigo.Text}'"
            Return Sql
        End Get
    End Property

    Private ReadOnly Property SqlInsert
        Get
            Dim BoletaEspera = If(CheckBoleta.Checked, 1, 0)
            Dim NotaVenta = If(CheckNVP.Checked, 1, 0)
            Dim Sql =
                $"INSERT INTO Cajas (idCaja, desCaja, nFactura, nGuia, nBoleta, NotaVBoleta, NotaVPendiente)
            VALUES('{TxtCodigo.Text}','{TxtDescripcion.Text}','{TxtNFactura.Text}','{TxtNGuia.Text}','{TxtNBoleta.Text}','{BoletaEspera}','{NotaVenta}')"
            Return Sql
        End Get
    End Property
End Class