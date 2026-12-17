Imports System.Data.Odbc

Public Class ConfigDTE
    Private Sub ConfigDTE_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        For Each myTxtBox As Control In Me.GroupBox4.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = False 'or myTxtBox.Enabled = False
        Next
        LoadComboBoxProvincias()
        LoadComboBoxActividadEconomica()
        FillFields()
        SwitchTextBoxes(False)
    End Sub

    Private Sub SwitchTextBoxes(Enable As Boolean)
        For Each myTxtBox As Control In Me.GroupBox1.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.GroupBox2.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.GroupBox3.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.GroupBox4.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        CmbActividadEconomica.Enabled = Enable
        CmbProvincia.Enabled = Enable
        CmbComunas.Enabled = Enable
        If Enable Then
            BtnEditar.Hide()
            BtnGuardar.Show()
            BtnCancelar.Show()
        Else
            BtnGuardar.Hide()
            BtnCancelar.Hide()
            BtnEditar.Show()
        End If
    End Sub

    Private Sub LoadComboBoxProvincias()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT * FROM Provincias ORDER BY Nombre"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbProvincia.ValueMember = "IdProvincia"
                CmbProvincia.DisplayMember = "Nombre"
                CmbProvincia.DataSource = dt
                CmbProvincia.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxComunasByProvincia(idProvincia As Integer)
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT * FROM Comunas WHERE idProvincia = {idProvincia} ORDER BY Nombre"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbComunas.ValueMember = "IdComuna"
                CmbComunas.DisplayMember = "Nombre"
                CmbComunas.DataSource = dt
                CmbComunas.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub CmbProvincia_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbProvincia.SelectedValueChanged
        LoadComboBoxComunasByProvincia(CmbProvincia.SelectedValue)
    End Sub

    Private Sub FillFields()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT * FROM ParamBasicos"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    'Formulario principal
                    TxtRut.Text = reader("Rut")
                    TxtRutDv.Text = reader("Dv")
                    TxtRazonSocial.Text = reader("RazonSocial")
                    TxtGiro.Text = reader("Giro")
                    TxtDireccion.Text = reader("Direccion")
                    CmbProvincia.SelectedValue = reader("id_provincia")
                    CmbComunas.SelectedValue = reader("id_comuna")
                    CmbActividadEconomica.SelectedValue = reader("ActEconomica")
                    TxtTelefono.Text = reader("Telefono")
                    TxtWeb.Text = reader("DireccionWEB")
                    'Representante legal
                    TxtRepRut.Text = reader("RutRepLegal")
                    TxtRepRutDv.Text = reader("DvRepLegal")
                    TxtRepNombre.Text = reader("NombreRepLegal")
                    'DTE
                    TxtDteNResolucion.Text = reader("Resolucion")
                    TxtDteAnio.Text = reader("AnoResolucion")
                    TxtDteOficinas.Text = reader("OficinaSII")
                End While
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxActividadEconomica()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT Codigo, descripcion, CONCAT(Codigo,' ',descripcion) AS alias FROM ActEconomica ORDER BY Descripcion"
                mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                CmbActividadEconomica.ValueMember = "Codigo"
                CmbActividadEconomica.DisplayMember = "alias"
                CmbActividadEconomica.DataSource = dt
                CmbActividadEconomica.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchTextBoxes(True)
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        SwitchTextBoxes(False)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Sucursales.Show()
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidateMandatoryFields() Then
            Try
                Dim existe = ExisteParamBasicos()
                If existe Then
                    Dim actualizada = ActualizarParamBasicos()
                    If actualizada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Actualizado")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                Else
                    MsgBox("No se ha encontrado la configuración para actualizar.", vbOKOnly, "Error")
                End If
                FillFields()
                SwitchTextBoxes(False)
            Catch ex As Exception
                SwitchTextBoxes(False)
                MsgBox(ex, vbCritical, "Error")
            End Try
        Else
            MsgBox("Faltan campos obligatorios.", vbEmpty, "Campos vacíos")
        End If
    End Sub

    Private Function ExisteParamBasicos()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = SqlSearch(TxtRut.Text)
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

    Private Function ActualizarParamBasicos()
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

    Private ReadOnly Property SqlUpdate
        Get
            Return $"UPDATE ParamBasicos SET 
                Rut = '{TxtRut.Text}', 
                Dv = '{TxtRazonSocial.Text}',
                RazonSocial = '{TxtRazonSocial.Text}',
                ActEconomica = '{CmbActividadEconomica.SelectedValue}',
                Giro = '{TxtGiro.Text}',
                Direccion = '{TxtDireccion.Text}',
                Comuna = '{CmbComunas.SelectedValue}',
                Ciudad = '{CmbProvincia.SelectedValue}',
                RutRepLegal = '{TxtRepRut.Text}',
                DvRepLegal = '{TxtRepRutDv.Text}',
                NombreRepLegal = '{TxtRepNombre.Text}',
                Telefono = '{TxtTelefono.Text}',
                DireccionWEB = '{TxtUrl.Text}',
                Resolucion = '{TxtDteNResolucion.Text}',
                AnoResolucion = '{TxtDteAnio.Text}',
                OficinaSII = '{TxtDteOficinas.Text}'
            WHERE Rut = '{TxtRut.Text}'"
        End Get
    End Property

    Private ReadOnly Property SqlSearch(Id)
        Get
            Dim Sql = $"SELECT * FROM ParamBasicos WHERE Rut = '{Id}'"
            Return Sql
        End Get
    End Property

    Private Function ValidateMandatoryFields()
        If Trim(TxtRut.Text) = "" Or
            Trim(TxtRutDv.Text) = "" Or
            Trim(TxtRazonSocial.Text) = "" Or
            Trim(TxtGiro.Text) = "" Or
            Trim(TxtDireccion.Text) = "" Or
            Trim(CmbComunas.SelectedIndex) = -1 Or
            Trim(TxtDteNResolucion.Text) = "" Or
            Trim(TxtDteAnio.Text) = "" Or
            Trim(TxtDteOficinas.Text) = "" Or
            Trim(TxtRepRut.Text) = "" Or
            Trim(TxtRepRutDv.Text) = "" Or
            Trim(TxtRepNombre.Text) = "" Then
            Return False
        End If
        Return True
    End Function
End Class