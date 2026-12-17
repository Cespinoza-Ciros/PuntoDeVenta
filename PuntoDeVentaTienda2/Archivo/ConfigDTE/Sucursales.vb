Imports System.Data.Odbc

Public Class Sucursales
    Private Sub Cerrar_Click(sender As Object, e As EventArgs) Handles Cerrar.Click
        Close()
    End Sub

    Private Sub Sucursales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        FillFields()
        SwitchTextBoxes(False)
    End Sub

    Private Sub FillFields()
        Try
            Dim sql = "SELECT * FROM SucEmpresa"
            myConnection.Open()
            myCommand.CommandText = sql
            Dim reader = myCommand.ExecuteReader()
            If reader.HasRows Then
                While reader.Read()
                    'Formulario principal
                    TxtSuc1Direccion.Text = reader("Direccion1")
                    TxtSuc1Telefono.Text = reader("Fono1")
                    TxtSuc2Direccion.Text = reader("Direccion2")
                    TxtSuc2Telefono.Text = reader("Fono2")
                    TxtSuc3Direccion.Text = reader("Direccion3")
                    TxtSuc3Telefono.Text = reader("Fono3")
                    TxtSuc4Direccion.Text = reader("Direccion4")
                    TxtSuc4Telefono.Text = reader("Fono4")
                    TxtSuc5Direccion.Text = reader("Direccion5")
                    TxtSuc5Telefono.Text = reader("Fono5")
                End While
            End If
            myConnection.Close()
        Catch ex As Exception
            MsgBox(ex, vbCritical, "Error")
            myConnection.Close()
        End Try
    End Sub

    Private Sub SwitchTextBoxes(Enable As Boolean)
        For Each myTxtBox As Control In Me.Group1.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.Group2.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.Group3.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.Group4.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.Group5.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        If Enable Then
            BtnGuardar.Show()
            BtnCancelar.Show()
            BtnEditar.Hide()
        Else
            BtnGuardar.Hide()
            BtnCancelar.Hide()
            BtnEditar.Show()
        End If
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchTextBoxes(True)
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        FillFields()
        SwitchTextBoxes(False)
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Try
            If Trim(TxtSuc1Direccion.Text) <> "" Then
                UpdateData(SqlUpdate) 'Actualiza departamento indicado en el formulario
                SwitchTextBoxes(False)
            Else
                MsgBox("Campos vacíos.", vbExclamation, "Advertencia")
            End If
        Catch ex As Exception
            SwitchTextBoxes(False)
            MsgBox(ex, vbCritical, "Error")
        End Try
    End Sub

    Public Sub UpdateData(SqlUpdate As String)
        'Primero busca el registro. Si lo encuentra, lo actualiza y si no lo registra.
        Try
            Dim Response = MsgBox("¿Seguro que desea actualizar este registro?", vbYesNo, "Actualización de registro")
            If Response = vbYes Then
                myConnection.Open()
                myCommand.CommandText = SqlUpdate
                myCommand.ExecuteNonQuery()
                myConnection.Close()
                MsgBox("Operación Realizada con éxito.", vbOKOnly, "Operación exitosa")
            End If
        Catch ex As Exception
            myConnection.Close()
            MsgBox(ex)
        End Try
    End Sub

    Private ReadOnly Property SqlUpdate
        Get
            Return $"UPDATE SucEmpresa SET 
                Direccion1 = '{TxtSuc1Direccion.Text}', 
                Fono1 = '{TxtSuc1Telefono.Text}',
                Direccion2 = '{TxtSuc2Direccion.Text}', 
                Fono2 = '{TxtSuc2Telefono.Text}',
                Direccion3 = '{TxtSuc3Direccion.Text}', 
                Fono3 = '{TxtSuc3Telefono.Text}',
                Direccion4 = '{TxtSuc4Direccion.Text}', 
                Fono4 = '{TxtSuc4Telefono.Text}',
                Direccion5 = '{TxtSuc5Direccion.Text}', 
                Fono5 = '{TxtSuc5Telefono.Text}'"
        End Get
    End Property
End Class