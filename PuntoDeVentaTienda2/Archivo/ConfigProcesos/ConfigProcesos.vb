Imports System.Data.Odbc

Public Class ConfigProcesos

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Private Sub ConfigProcesos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        FillFieldsConfig()
        SwitchTextBoxes(False)
    End Sub

    Private Sub FillFieldsConfig()
        Dim Sql = "SELECT * FROM CONFIGUR"
        Try
            myConnection.Open()
            myCommand.CommandText = Sql
            Dim Row = myCommand.ExecuteReader()
            If Row.HasRows Then
                While Row.Read()
                    'textbox
                    If Not IsDBNull(Row("MesProceso")) Then
                        TxtMesProceso.Text = Row("MesProceso")
                    End If
                    If Not IsDBNull(Row("Hdesde")) Then
                        TxtDesde.Text = Row("Hdesde")
                    End If
                    If Not IsDBNull(Row("HHAsta")) Then
                        TxtHasta.Text = Row("HHAsta")
                    End If
                    If Not IsDBNull(Row("NItems")) Then
                        TxtMaxItems.Text = Row("NItems")
                    End If
                    If Not IsDBNull(Row("cantboleta")) Then
                        TxtMaxCantBoletas.Text = Row("cantboleta")
                    End If
                    If Not IsDBNull(Row("MontoMaximoVenta")) Then
                        TxtMaxMontoVenta.Text = Row("MontoMaximoVenta")
                    End If
                    If Not IsDBNull(Row("Mandato")) Then
                        TxtPorMandatoDe.Text = Row("Mandato")
                    End If
                    If Not IsDBNull(Row("Sucursal")) Then
                        TxtCodSucursal.Text = Row("Sucursal")
                    End If
                    If Not IsDBNull(Row("Caja")) Then
                        TxtNroCaja.Text = Row("Caja")
                    End If
                    If Not IsDBNull(Row("MaxGuia")) Then
                        TxtNroGuiasFactura.Text = Row("MaxGuia")
                    End If
                    'checkbox
                    ChkPrecioBrutoFact.Checked = Val(Row("Pventa"))
                    ChkImpGuiaDespacho.Checked = Val(Row("ImprimeGuia"))
                    ChkPrecioGuiaDesp.Checked = Val(Row("cambiaprecio"))
                    ChkImpBoleta.Checked = Val(Row("ImpContinua"))
                    ChkFactPorDetalle.Checked = Val(Row("detalleFact"))
                    ChkSaltoAuto.Checked = Val(Row("SaltoAuto"))
                    ChkArqueoCaja.Checked = Val(Row("CierreTurno"))
                    ChkInvPorTurno.Checked = Val(Row("CierreHab"))
                    ChkVentaNocturna.Checked = Val(Row("Nocturno"))
                    'combobox
                    ComboTurnos.Text = Val(Row("MaxTurno"))
                End While
            End If
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Private Sub SwitchTextBoxes(Enable As Boolean)
        For Each myTxtBox As Control In Me.Panel1.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        ChkImpGuiaDespacho.Enabled = Enable
        ChkPrecioGuiaDesp.Enabled = Enable
        ChkImpBoleta.Enabled = Enable
        ChkSaltoAuto.Enabled = Enable
        ChkArqueoCaja.Enabled = Enable
        ChkInvPorTurno.Enabled = Enable
        ChkPrecioBrutoFact.Enabled = Enable
        ChkFactPorDetalle.Enabled = Enable
        ComboTurnos.Enabled = Enable

        ChkVentaNocturna.Enabled = Enable
        TxtDesde.Enabled = Enable
        TxtHasta.Enabled = Enable

        BtnGuardar.Visible = Enable
        BtnCancelar.Visible = Enable
    End Sub

    Private Sub ChkVentaNocturna_CheckedChanged(sender As Object, e As EventArgs) Handles ChkVentaNocturna.CheckedChanged
        SwitchChkVentaNocturna()
    End Sub

    Private Sub SwitchChkVentaNocturna()
        If ChkVentaNocturna.Checked Then
            TxtDesde.Enabled = True
            TxtHasta.Enabled = True
        Else
            TxtDesde.Enabled = False
            TxtHasta.Enabled = False
        End If
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchTextBoxes(True)

    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        FillFieldsConfig()
        SwitchTextBoxes(False)
    End Sub

    Private Sub TxtMesProceso_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMesProceso.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub TxtMaxItems_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMaxItems.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub TxtMaxCantBoletas_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMaxCantBoletas.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub TxtMaxMontoVenta_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMaxMontoVenta.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub TxtNroCaja_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNroCaja.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub TxtNroGuiasFactura_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNroGuiasFactura.KeyPress
        Dim fn = New Functions
        fn.SoloNumerico(e)
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidateMandatoryFields() Then
            Try
                Dim existe = ExisteConfig()
                If existe Then
                    Dim actualizada = ActualizarConfig()
                    If actualizada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Actualizado")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                End If
                SwitchTextBoxes(False)
                FillFieldsConfig()
            Catch ex As Exception
                SwitchTextBoxes(False)
                MsgBox(ex, vbCritical, "Error")
            End Try
        Else
            MsgBox("Faltan campos obligatorios.", vbEmpty, "Campos vacíos")
        End If
    End Sub

    Private Function ExisteConfig()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = SqlSearch()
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

    Private Function ActualizarConfig()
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

    Private Function ValidateMandatoryFields() 'Desarrollo pendiente
        Return True
    End Function

    Private ReadOnly Property SqlSearch()
        Get
            Dim Sql = $"SELECT * FROM CONFIGUR"
            Return Sql
        End Get
    End Property

    Private ReadOnly Property SqlUpdate
        Get
            TxtDesde.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals
            TxtHasta.TextMaskFormat = MaskFormat.ExcludePromptAndLiterals
            Dim Desde = Nothing
            Dim Hasta = Nothing
            Dim resDesde = If(TxtDesde.Text <> "", Desde = TxtDesde.Text, "")
            Dim resHasta = If(TxtHasta.Text <> "", Hasta = TxtHasta.Text, "")
            Return $"UPDATE CONFIGUR SET 
                MesProceso = '{TxtMesProceso.Text}',
                Hdesde = '{Desde}',
                HHAsta = '{Hasta}',
                NItems = '{TxtMaxItems.Text}',
                cantboleta = '{TxtMaxCantBoletas.Text}',
                MontoMaximoVenta = '{TxtMaxMontoVenta.Text}',
                Mandato = '{TxtPorMandatoDe.Text}',
                Sucursal = '{TxtCodSucursal.Text}',
                Caja = '{TxtNroCaja.Text}',
                MaxGuia = '{TxtNroGuiasFactura.Text}',
                Pventa = {If(ChkPrecioBrutoFact.Checked, 1, 0)},
                ImprimeGuia = {If(ChkImpGuiaDespacho.Checked, 1, 0)},
                CambiaPrecio = {If(ChkPrecioGuiaDesp.Checked, 1, 0)},
                ImpContinua = {If(ChkImpBoleta.Checked, 1, 0)},
                detalleFact = {If(ChkFactPorDetalle.Checked, 1, 0)},
                SaltoAuto = {If(ChkSaltoAuto.Checked, 1, 0)},
                CierreTurno = {If(ChkArqueoCaja.Checked, 1, 0)},
                CierreHab = {If(ChkInvPorTurno.Checked, 1, 0)},
                Nocturno = {If(ChkVentaNocturna.Checked, 1, 0)},
                Maxturno = {ComboTurnos.Text}"
        End Get
    End Property
End Class