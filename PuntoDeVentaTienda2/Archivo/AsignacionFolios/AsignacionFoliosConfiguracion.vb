Imports System.Data.Odbc

Public Class AsignacionFoliosConfiguracion
    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub AsignacionFoliosConfiguracion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        FillFields()
        SwitchTextBoxes(False)
    End Sub

    Private Sub SwitchTextBoxes(Enable As Boolean)
        For Each myTxtBox As Control In GrpFe.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In GrpFee.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In GrpBe.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In GrpBee.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In GrpNde.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In GrpNce.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In GrpGde.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        BtnGuardar.Visible = Enable
        BtnCancelar.Visible = Enable
    End Sub

    Private Function FillFields()
        Dim Sql = "SELECT Variable, Parametro FROM PAM_Config"
        Try
            myConnection.Open()
            myCommand.CommandText = Sql
            Dim Row = myCommand.ExecuteReader()
            If Row.HasRows Then
                While Row.Read()
                    'GroupBox: Factura Electrónica
                    GetField(Row("Variable"), "FolioAuto33", Row("Parametro"), TxtFeCantSolic)
                    GetField(Row("Variable"), "Minimo33", Row("Parametro"), TxtFeCantMin)
                    'GroupBox: Factura Electrónica Exenta
                    GetField(Row("Variable"), "FolioAuto34", Row("Parametro"), TxtFeeCantSolic)
                    GetField(Row("Variable"), "Minimo34", Row("Parametro"), TxtFeeCantMin)
                    'GroupBox: Boleta electrónica
                    GetField(Row("Variable"), "FolioAuto39", Row("Parametro"), TxtBeCantSolic)
                    GetField(Row("Variable"), "Minimo39", Row("Parametro"), TxtBeCantMin)
                    'GroupBox: Boleta Electrónica Exenta
                    GetField(Row("Variable"), "FolioAuto41", Row("Parametro"), TxtBeeCantSolic)
                    GetField(Row("Variable"), "Minimo41", Row("Parametro"), TxtBeeCantMin)
                    'GroupBox: Notas de débito electrónica
                    GetField(Row("Variable"), "FolioAuto56", Row("Parametro"), TxtNdeCantSolic)
                    GetField(Row("Variable"), "Minimo56", Row("Parametro"), TxtNdeCantMin)
                    'GroupBox: Nota de crédito electrónica
                    GetField(Row("Variable"), "FolioAuto61", Row("Parametro"), TxtNceCantSolic)
                    GetField(Row("Variable"), "Minimo61", Row("Parametro"), TxtNceCantMin)
                    'GroupBox: Guía de despacho electrónica
                    GetField(Row("Variable"), "FolioAuto52", Row("Parametro"), TxtGdeCantSolic)
                    GetField(Row("Variable"), "Minimo52", Row("Parametro"), TxtGdeCantMin)
                End While
                myConnection.Close()
            Else
                myConnection.Close()
                Return False
            End If
            Return True
        Catch ex As Exception
            myConnection.Close()
            Return False
        End Try
    End Function

    'Tabla: Pam_Config ; Columnas: Variable, Parametro
    'En la columna Parametro está el valor que se quiere buscar para setear a Textbox indicado.
    'El parametro que se busca es el que cuyo campo Variale sea el definido, por ejemplo: FolioAuto33 tiene el valor de TxtFeCantSolic
    Private Sub GetField(FieldName As String, FieldValue As String, Value As String, Box As TextBox)
        If FieldName = FieldValue Then
            Box.Text = Value
        End If
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchTextBoxes(True)
    End Sub

    Private ReadOnly Property SqlUpdate(Variable As String, NewValue As String)
        Get
            Return $"UPDATE PAM_Config SET 
                Parametro = '{NewValue}'
                WHERE Variable = '{Variable}'"
        End Get
    End Property

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidateMandatoryFields() Then
            Try
                Dim Response = MsgBox("¿Seguro que desea guardar esta configuración?", vbYesNo, "Actualizando registros")
                If Response = vbYes Then
                    'Factura Electrónica
                    UpdatePam_config("FolioAuto33", TxtFeCantSolic.Text)
                    UpdatePam_config("Minimo33", TxtFeCantMin.Text)
                    'Factura Electrónica Exenta
                    UpdatePam_config("FolioAuto34", TxtFeeCantSolic.Text)
                    UpdatePam_config("Minimo34", TxtFeeCantMin.Text)
                    'Boleta electrónica
                    UpdatePam_config("FolioAuto39", TxtBeCantSolic.Text)
                    UpdatePam_config("Minimo39", TxtBeCantMin.Text)
                    'Boleta electrónica exenta
                    UpdatePam_config("FolioAuto41", TxtBeeCantSolic.Text)
                    UpdatePam_config("Minimo41", TxtBeeCantMin.Text)
                    'Notas de débito electrónica
                    UpdatePam_config("FolioAuto56", TxtNdeCantSolic.Text)
                    UpdatePam_config("Minimo56", TxtNdeCantMin.Text)
                    'Notas de crédito electrónica
                    UpdatePam_config("FolioAuto61", TxtNceCantSolic.Text)
                    UpdatePam_config("Minimo61", TxtNceCantMin.Text)
                    'Guía de despacho electrónica
                    UpdatePam_config("FolioAuto52", TxtGdeCantSolic.Text)
                    UpdatePam_config("Minimo52", TxtGdeCantMin.Text)
                    FillFields()
                    SwitchTextBoxes(False)
                End If
            Catch ex As Exception
                SwitchTextBoxes(False)
                MsgBox(ex, vbCritical, "Error")
            End Try
        Else
            MsgBox("Faltan campos obligatorios.", vbEmpty, "Campos vacíos")
        End If
    End Sub

    Private Function UpdatePam_config(variable As String, parametro As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE PAM_Config SET Parametro = '{parametro}' WHERE Variable = '{variable}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        FillFields()
        SwitchTextBoxes(False)
    End Sub

    Private Function ValidateMandatoryFields() 'Desarrollo pendiente
        Return True
    End Function
    Private ReadOnly Property SqlSearch()
        Get
            Dim Sql = $"SELECT * FROM PAM_Config"
            Return Sql
        End Get
    End Property
End Class