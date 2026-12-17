Imports System.Data.Odbc

Public Class Clientes
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Private Sub Clientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadComboBoxGiro()
        LoadComboBoxTipoVehículo()
        LoadComboBoxFormaPago()
        LoadComboBoxRepartidor()
        LoadComboBoxCalificacion()
        LoadComboBoxProvincias()
        SwitchTextBoxes(False)
        TxtRut.Select()
    End Sub

    Public Sub SelectedClient(rut)
        FillFieldsByRut(rut)
        FillDvgSucursales(TxtRut.Text)
    End Sub

    Public Sub FillFieldsByRut(cod As String, Optional searching As Boolean = False)
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = ""
                If searching = True Then
                    sql = $"SELECT * FROM Clientes WHERE Rut = '{cod}'"
                Else
                    sql = $"SELECT * FROM Clientes WHERE CONCAT(Rut,'-',Dv) = '{cod}'"
                End If
                Mycon.Open()
                Dim Cmd As New OdbcCommand(sql, Mycon)
                Dim Reader = Cmd.ExecuteReader()
                While Reader.Read()
                    'TextBox
                    TxtRut.Text = If(Not DBNull.Value.Equals(Reader("Rut").ToString), Reader("Rut").ToString, "")
                    TxtDv.Text = If(Not DBNull.Value.Equals(Reader("Dv").ToString), Reader("Dv").ToString, "")
                    TxtRazonSocial.Text = If(Not DBNull.Value.Equals(Reader("RSocial").ToString), Reader("RSocial").ToString, "")
                    TxtDireccion.Text = If(Not DBNull.Value.Equals(Reader("Direccion").ToString), Reader("Direccion").ToString, "")

                    TxtTelefono.Text = If(Not DBNull.Value.Equals(Reader("Telefono").ToString), Reader("Telefono").ToString, "")
                    TxtEmail.Text = If(Not DBNull.Value.Equals(Reader("Mail").ToString), Reader("Mail").ToString, "")
                    TxtDiaPago.Text = If(Not DBNull.Value.Equals(Reader("DiaPago").ToString), Reader("DiaPago").ToString, "")
                    TxtAlias.Text = If(Not DBNull.Value.Equals(Reader("Alias").ToString), Reader("Alias").ToString, "")
                    TxtCodPostal.Text = If(Not DBNull.Value.Equals(Reader("CPostal").ToString), Reader("CPostal").ToString, "")
                    TxtCreditoAprobado.Text = If(Not DBNull.Value.Equals(Reader("MtoApro").ToString), Reader("MtoApro").ToString, "")
                    'MaskedTextBox
                    MtxtInteresMes.Text = If(Reader("InteresMes").ToString <> "0", Format(Reader("InteresMes"), "00.000"), "00,000")
                    MtxtInteresMora.Text = If(Reader("InteresMora").ToString <> "0", Format(Reader("InteresMora"), "00.000"), "00,000")
                    'Combobox
                    CmbProvincia.SelectedValue = If(Not DBNull.Value.Equals(Reader("id_provincia")), Reader("id_provincia"), 0)
                    CmbComunas.SelectedValue = If(Not DBNull.Value.Equals(Reader("id_comuna")), Reader("id_comuna"), 0)
                    CmbGiro.SelectedValue = If(Not DBNull.Value.Equals(Reader("Giro")), Reader("Giro"), 0)
                    CmbTipoVehiculo.SelectedValue = If(Not DBNull.Value.Equals(Reader("Tipo_V")), Reader("Tipo_V"), 0)
                    CmbMensaje.SelectedValue = If(Not DBNull.Value.Equals(Reader("Calificacion")), Reader("Calificacion"), 0)
                    CmbCondPago.SelectedValue = If(Not DBNull.Value.Equals(Reader("CPago")), Reader("CPago"), 0)
                    CmbRepartidor.SelectedValue = If(Not DBNull.Value.Equals(Reader("Vendedor")), Reader("Vendedor"), 0)
                    'Checkbox
                    ChkMoroso.Checked = If(Reader("Moroso").ToString = "1", True, False)
                    ChkVuelta.Checked = If(Reader("Estado").ToString = "1", True, False)

                    If Not DBNull.Value.Equals(Reader("Tipo_Precio")) Then
                        Select Case Reader("Tipo_Precio")
                            Case 1
                                RdVenta.Checked = True
                            Case 2
                                RdDistribucion.Checked = True
                            Case 3
                                RdMayorista.Checked = True
                        End Select
                    End If

                    LblRutCliente.Text = Reader("Rut").ToString & "-" & Reader("Dv").ToString
                End While
                BtnEditar.Visible = True
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub FillFields()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT * FROM Clientes WHERE CONCAT(Rut,'-',Dv) = '{TxtRut}-{TxtDv}'"
                Mycon.Open()
                Dim Cmd As New OdbcCommand(Sql, Mycon)
                Dim Reader = Cmd.ExecuteReader()
                While Reader.Read()
                    'TextBox
                    TxtRut.Text = If(Not DBNull.Value.Equals(Reader("Rut")), Reader("Rut"), "")
                    TxtDv.Text = If(Not DBNull.Value.Equals(Reader("Dv")), Reader("Dv"), "")
                    TxtRazonSocial.Text = If(Not DBNull.Value.Equals(Reader("RSocial")), Reader("RSocial"), "")
                    TxtDireccion.Text = If(Not DBNull.Value.Equals(Reader("Direccion")), Reader("Direccion"), "")
                    TxtTelefono.Text = If(Not DBNull.Value.Equals(Reader("Telefono")), Reader("Telefono"), "")
                    TxtEmail.Text = If(Not DBNull.Value.Equals(Reader("Mail")), Reader("Mail"), "")
                    TxtDiaPago.Text = If(Not DBNull.Value.Equals(Reader("DiaPago")), Reader("DiaPago"), "")
                    TxtAlias.Text = If(Not DBNull.Value.Equals(Reader("Alias")), Reader("Alias"), "")
                    TxtCodPostal.Text = If(Not DBNull.Value.Equals(Reader("CPostal")), Reader("CPostal"), "")
                    TxtCreditoAprobado.Text = If(Not DBNull.Value.Equals(Reader("MtoApro")), Reader("MtoApro"), "")
                    'MaskedTextBox
                    MtxtInteresMes.Text = If(Reader("InteresMes") <> "0", Reader("InteresMes"), "00,000")
                    MtxtInteresMora.Text = If(Reader("InteresMora") <> "0", Reader("InteresMora"), "00,000")
                    'Combobox
                    CmbProvincia.SelectedValue = If(Not DBNull.Value.Equals(Reader("id_provincia")), Reader("id_provincia"), 0)
                    CmbComunas.SelectedValue = If(Not DBNull.Value.Equals(Reader("id_comuna")), Reader("id_comuna"), "")
                    CmbGiro.SelectedValue = If(Not DBNull.Value.Equals(Reader("Giro")), Reader("Giro"), 0)
                    CmbTipoVehiculo.SelectedValue = If(Not DBNull.Value.Equals(Reader("Tipo_V")), Reader("Tipo_V"), 0)
                    CmbMensaje.SelectedValue = If(Not DBNull.Value.Equals(Reader("Calificacion")), Reader("Calificacion"), 0)
                    CmbCondPago.SelectedValue = If(Not DBNull.Value.Equals(Reader("CPago")), Reader("CPago"), 0)
                    CmbRepartidor.SelectedValue = If(Not DBNull.Value.Equals(Reader("Vendedor")), Reader("Vendedor"), 0)
                    'Checkbox
                    ChkMoroso.Checked = If(Reader("Moroso") = "1", True, False)
                    ChkVuelta.Checked = If(Reader("Estado") = "1", True, False)

                    If Not DBNull.Value.Equals(Reader("Tipo_Precio")) Then
                        Select Case Reader("Tipo_Precio")
                            Case 1
                                RdVenta.Checked = True
                            Case 2
                                RdDistribucion.Checked = True
                            Case 3
                                RdMayorista.Checked = True
                        End Select
                    End If

                End While
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub SwitchTextBoxes(Enable As Boolean)
        For Each myTxtBox As Control In Me.GroupBox1.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.Panel1.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next

        TxtRut.Enabled = True
        TxtDv.Enabled = False

        If Enable = False Then
            MtxtInteresMes.Text = "00,000"
            MtxtInteresMora.Text = "00,000"
            BtnEliminar.Visible = True
        End If

        If Enable = True Then
            BtnEliminar.Visible = False
        End If

        CmbProvincia.Enabled = Enable
        CmbComunas.Enabled = Enable
        CmbGiro.Enabled = Enable
        CmbTipoVehiculo.Enabled = Enable
        CmbCondPago.Enabled = Enable
        CmbRepartidor.Enabled = Enable
        CmbMensaje.Enabled = Enable

        ChkMoroso.Enabled = Enable
        ChkVuelta.Enabled = Enable

        MtxtInteresMes.Enabled = Enable
        MtxtInteresMora.Enabled = Enable

        RdDistribucion.Enabled = Enable
        RdMayorista.Enabled = Enable
        RdVenta.Enabled = Enable

        BtnGuardar.Visible = Enable
        BtnCancelar.Visible = Enable
    End Sub

    Private Sub LoadComboBoxGiro()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Giro FROM Clientes GROUP BY Giro"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbGiro.ValueMember = "Giro"
                CmbGiro.DisplayMember = "Giro"
                CmbGiro.DataSource = dt
                CmbGiro.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxTipoVehículo()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Tipo_V FROM Clientes GROUP BY Tipo_V"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbTipoVehiculo.ValueMember = "Tipo_V"
                CmbTipoVehiculo.DisplayMember = "Tipo_V"
                CmbTipoVehiculo.DataSource = dt
                CmbTipoVehiculo.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxFormaPago()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Codigo, Descripcion FROM CondPagos ORDER BY Descripcion"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbCondPago.ValueMember = "Codigo"
                CmbCondPago.DisplayMember = "Descripcion"
                CmbCondPago.DataSource = dt
                CmbCondPago.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxRepartidor()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Vendedor, Nombre FROM Vendedor ORDER BY Nombre"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbRepartidor.ValueMember = "Vendedor"
                CmbRepartidor.DisplayMember = "Nombre"
                CmbRepartidor.DataSource = dt
                CmbRepartidor.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxCalificacion()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Calificacion FROM Clientes GROUP BY Calificacion"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbMensaje.ValueMember = "Calificacion"
                CmbMensaje.DisplayMember = "Calificacion"
                CmbMensaje.DataSource = dt
                CmbMensaje.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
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

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Dim rut = TxtRut.Text & "-" & TxtDv.Text
        FillFieldsByRut(rut)
        SwitchTextBoxes(False)
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchTextBoxes(True)
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidateMandatoryFields() Then
            Try
                Dim existe = ExisteCliente()
                If existe Then
                    Dim actualizada = ActualizarCliente()
                    If actualizada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Actualizado")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                Else
                    Dim registrada = RegistrarCliente()
                    If registrada Then
                        MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Registrada")
                    Else
                        MsgBox("Error al intentar guardar los cambios.", vbCritical, "Error")
                    End If
                End If
                SwitchTextBoxes(False)
            Catch ex As Exception
                SwitchTextBoxes(False)
                MsgBox(ex, vbCritical, "Error")
            End Try
        Else
            MsgBox("Faltan campos obligatorios.", vbEmpty, "Campos vacíos")
        End If
    End Sub

    Private Function ExisteCliente()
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

    Private Function RegistrarCliente()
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

    Private Function ActualizarCliente()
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

    Private ReadOnly Property SqlSearch()
        Get
            Dim Sql = $"SELECT * FROM Clientes WHERE Rut='{TxtRut.Text}' And Dv='{TxtDv.Text}'"
            Return Sql
        End Get
    End Property

    Private ReadOnly Property SqlUpdate
        Get
            Dim Moroso = If(ChkMoroso.Checked, 1, 0)
            Dim Vuelta = If(ChkVuelta.Checked, "'1'", "'0'")
            Dim TipoPrecio As Integer

            If RdVenta.Checked Then
                TipoPrecio = 1
            ElseIf RdDistribucion.Checked Then
                TipoPrecio = 2
            ElseIf RdMayorista.Checked Then
                TipoPrecio = 3
            End If

            Dim RSocial = If(TxtRazonSocial.Text <> "", "'" & TxtRazonSocial.Text & "'", "NULL")
            Dim Direccion = If(TxtDireccion.Text <> "", "'" & TxtDireccion.Text & "'", "NULL")
            Dim Comuna = If(CmbComunas.SelectedIndex <> -1, "'" & CmbComunas.SelectedValue & "'", "NULL")
            Dim Telefono = If(TxtTelefono.Text <> "", "'" & TxtTelefono.Text & "'", "NULL")
            Dim Mail = If(TxtEmail.Text <> "", "'" & TxtEmail.Text & "'", "NULL")
            Dim DiaPago = If(TxtDiaPago.Text <> "", TxtDiaPago.Text, "'0'")
            Dim Alias1 = If(TxtAlias.Text <> "", "'" & TxtAlias.Text & "'", "''")
            Dim CPostal = If(TxtCodPostal.Text <> "", "'" & TxtCodPostal.Text & "'", "''")
            Dim MtoApro = If(TxtCreditoAprobado.Text <> "", "'" & TxtCreditoAprobado.Text & "'", "'0'")

            Dim InteresMes = If(MtxtInteresMes.Text <> "", "'" & MtxtInteresMes.Text & "'", "'0'")
            Dim InteresMora = If(MtxtInteresMora.Text <> "", "'" & MtxtInteresMora.Text & "'", "'0'")

            Dim SqlIdProvincia = If(CType(CmbProvincia.SelectedValue, String) <> "", "id_provincia=" & CmbProvincia.SelectedValue & ",", "")
            Dim SqlGiro = If(CType(CmbGiro.Text, String) <> "", "Giro='" & CmbGiro.Text & "',", "")
            Dim SqlTipo_V = If(CType(CmbTipoVehiculo.SelectedValue, String) <> "", "Tipo_V='" & CmbTipoVehiculo.SelectedValue & "',", "")
            Dim SqlCalificacion = If(CType(CmbMensaje.Text, String) <> "", "Calificacion='" & CmbMensaje.Text & "',", "")
            Dim SqlCPago = If(CType(CmbCondPago.SelectedValue, String) <> "", "CPago=" & CmbCondPago.SelectedValue & ",", "")
            Dim SqlVendedor = If(CType(CmbRepartidor.SelectedValue, String) <> "", "Vendedor=" & CmbRepartidor.SelectedValue & ",", "")

            Return $"UPDATE Clientes SET 
                RSocial = {RSocial},
                Direccion = {Direccion},
                id_comuna = {Comuna},
                Telefono = {Telefono},
                Mail = {Mail},
                DiaPago = {DiaPago},
                Alias = {Alias1},
                CPostal = {CPostal},
                MtoApro = {MtoApro},
                InteresMes = {InteresMes},
                InteresMora = {InteresMora},
                {SqlIdProvincia}
                {SqlGiro}
                {SqlTipo_V}
                {SqlCalificacion}
                {SqlCPago}
                {SqlVendedor}
                Moroso = {Moroso},
                Estado = {Vuelta},
                Tipo = 'J',
                Comuna = '{CmbComunas.Text}',
                Ciudad = '{CmbProvincia.Text}',
                Fax = '',
                [Desc] = '0',
                Desc_Comb = '0',
                Tipo_Precio = {TipoPrecio} 
                WHERE Rut='{TxtRut.Text}' AND Dv='{TxtDv.Text}'"
        End Get
    End Property

    Private ReadOnly Property SqlInsert
        Get
            Dim Moroso = If(ChkMoroso.Checked, 1, 0)
            Dim Vuelta = If(ChkVuelta.Checked, "'1'", "'0'")
            Dim TipoPrecio As Integer

            If RdVenta.Checked Then
                TipoPrecio = 1
            ElseIf RdDistribucion.Checked Then
                TipoPrecio = 2
            ElseIf RdMayorista.Checked Then
                TipoPrecio = 3
            End If

            Dim Rut = If(TxtRut.Text <> "", "'" & TxtRut.Text & "'", "NULL")
            Dim Dv = If(TxtDv.Text <> "", "'" & TxtDv.Text & "'", "NULL")
            Dim RSocial = If(TxtRazonSocial.Text <> "", "'" & TxtRazonSocial.Text & "'", "NULL")
            Dim Direccion = If(TxtDireccion.Text <> "", "'" & TxtDireccion.Text & "'", "NULL")
            Dim Comuna = If(CmbComunas.SelectedIndex <> -1, "'" & CmbComunas.SelectedValue & "'", "NULL")
            Dim Telefono = If(TxtTelefono.Text <> "", "'" & TxtTelefono.Text & "'", "NULL")
            Dim Mail = If(TxtEmail.Text <> "", "'" & TxtEmail.Text & "'", "NULL")
            Dim DiaPago = If(TxtDiaPago.Text <> "", TxtDiaPago.Text, "'0'")
            Dim Alias1 = If(TxtAlias.Text <> "", "'" & TxtAlias.Text & "'", "''")
            Dim CPostal = If(TxtCodPostal.Text <> "", "'" & TxtCodPostal.Text & "'", "''")
            Dim MtoApro = If(TxtCreditoAprobado.Text <> "", "'" & TxtCreditoAprobado.Text & "'", "'0'")

            Dim InteresMes = If(MtxtInteresMes.Text <> "", "'" & MtxtInteresMes.Text & "'", "'0'")
            Dim InteresMora = If(MtxtInteresMora.Text <> "", "'" & MtxtInteresMora.Text & "'", "'0'")

            Dim SqlIdProvincia = If(CType(CmbProvincia.SelectedValue, String) <> "", "'" & CmbProvincia.SelectedValue & "'", "''")
            Dim SqlGiro = If(CType(CmbGiro.Text, String) <> "", "'" & CmbGiro.Text & "'", "''")
            Dim SqlTipo_V = If(CType(CmbTipoVehiculo.SelectedValue, String) <> "", "'" & CmbTipoVehiculo.SelectedValue & "'", "''")
            Dim SqlCalificacion = If(CType(CmbMensaje.Text, String) <> "", "'" & CmbMensaje.Text & "'", "''")
            Dim SqlCPago = If(CType(CmbCondPago.SelectedValue, String) <> "", "'" & CmbCondPago.SelectedValue & "'", "")
            Dim SqlVendedor = If(CType(CmbRepartidor.SelectedValue, String) <> "", "'" & CmbRepartidor.SelectedValue & "'", "''")

            Dim Sql =
                $"INSERT INTO Clientes (Rut, Dv, Tipo, RSocial, Direccion, id_comuna, Telefono, Mail, DiaPago, 
                Alias, CPostal, MtoApro, InteresMes, InteresMora, id_provincia,
                    Giro, Tipo_V, Calificacion, CPago, Vendedor, Moroso, Estado, Tipo_Precio,Comuna,Ciudad,Fax,[Desc],Desc_Comb)
                VALUES({Rut},{Dv}, 'J', {RSocial}, {Direccion}, {Comuna}, {Telefono}, {Mail}, {DiaPago},
                {Alias1}, {CPostal}, {MtoApro}, {InteresMes}, {InteresMora}, {SqlIdProvincia},
                {SqlGiro}, {SqlTipo_V}, {SqlCalificacion}, {SqlCPago}, {SqlVendedor}, {Moroso}, {Vuelta}, '{TipoPrecio}', '{CmbComunas.Text}', '{CmbProvincia.Text}','','0','0')"
            Return Sql
        End Get
    End Property

    Private Function ValidateMandatoryFields() As Boolean
        ' Validar textos obligatorios
        If String.IsNullOrWhiteSpace(TxtRazonSocial.Text) OrElse
           String.IsNullOrWhiteSpace(TxtDireccion.Text) OrElse
           String.IsNullOrWhiteSpace(CmbGiro.Text) Then
            Return False
        End If

        ' Validar combos (asumiendo que índice 0 es "Seleccione...")
        If String.IsNullOrWhiteSpace(CmbProvincia.Text) OrElse
           String.IsNullOrWhiteSpace(CmbComunas.Text) OrElse
           String.IsNullOrWhiteSpace(CmbCondPago.Text) OrElse
           String.IsNullOrWhiteSpace(CmbTipoVehiculo.Text) OrElse
           String.IsNullOrWhiteSpace(CmbRepartidor.Text) Then
            Return False
        End If
        ' Validar radios (al menos uno seleccionado)
        If Not (RdVenta.Checked Or RdMayorista.Checked Or RdDistribucion.Checked) Then
            Return False
        End If

        Return True
    End Function

    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        CleanFields()
    End Sub

    Private Sub CleanFields()
        TxtRut.Text = ""
        TxtDv.Text = ""
        TxtRazonSocial.Text = ""
        TxtDireccion.Text = ""
        TxtAlias.Text = ""
        TxtTelefono.Text = ""
        TxtEmail.Text = ""
        TxtDiaPago.Text = ""
        TxtCreditoAprobado.Text = ""
        CmbComunas.SelectedIndex = -1

        MtxtInteresMes.Text = "00,000"
        MtxtInteresMora.Text = "00,000"

        CmbProvincia.SelectedIndex = -1
        CmbGiro.SelectedIndex = -1
        CmbTipoVehiculo.SelectedIndex = -1
        CmbCondPago.SelectedIndex = -1
        CmbRepartidor.SelectedIndex = -1
        CmbMensaje.SelectedIndex = -1

        RdDistribucion.Checked = False
        RdMayorista.Checked = False
        RdVenta.Checked = False

        ChkMoroso.Checked = False
        ChkVuelta.Checked = False

        BtnEditar.Visible = False
        SwitchTextBoxes(True)
    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs) Handles BtnEliminar.Click
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "DELETE FROM Clientes WHERE Rut = '" & TxtRut.Text & "' AND Dv = '" & TxtDv.Text & "'"
                Dim Response = MsgBox("¿Seguro que desea eliminar el cliente " & TxtRut.Text & " - " & TxtDv.Text & "?", vbYesNo)
                If Response = vbYes Then
                    mycon.Open()
                    Dim Cmd As New OdbcCommand(sql, mycon)
                    Cmd.ExecuteNonQuery()
                    MsgBox("Registro eliminado exitosamente.")
                End If
            Catch ex As Exception
                MsgBox("Error", vbCritical, "Error")
            End Try
        End Using
    End Sub

    Private Sub CmbProvincia_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbProvincia.SelectedValueChanged
        LoadComboBoxComunasByProvincia(CmbProvincia.SelectedValue)
    End Sub

    Public Sub FillDvgSucursales(rutCli)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM SucursalCli WHERE RutCli = '{rutCli}'"

                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    DgvSucursales.Rows.Clear()
                    While reader.Read()
                        DgvSucursales.Rows.Add(
                            reader("NSucCli").ToString,
                            reader("RSocialSuc").ToString,
                            reader("DireccionSuc").ToString,
                            reader("CiudadSuc").ToString
                            )
                    End While
                End If
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub BtnSucGuardar_Click(sender As Object, e As EventArgs) Handles BtnSucGuardar.Click
        Dim sucursalExiste = ValidateCodigoBarra(TxtSucNumero.Text, TxtRut.Text)
        If sucursalExiste = True Then
            Dim sucursalActualizado = ActualizarSucursal(TxtSucRazonSocial.Text, TxtSucDireccion.Text, TxtSucCIudad.Text)
            If sucursalActualizado = True Then
                FillDvgSucursales(TxtRut.Text)
                TxtSucNumero.Text = ""
                TxtSucRazonSocial.Text = ""
                TxtSucDireccion.Text = ""
                TxtSucCIudad.Text = ""
                MsgBox("Sucursal actualizada.")
            End If
        Else
            If RegistrarSucursal() = True Then
                FillDvgSucursales(TxtRut.Text)
                MsgBox("Sucursal registrada.")
            Else
                MsgBox("Error al intentar registrar la sucursal.")
            End If
        End If
    End Sub

    Private Function ValidateCodigoBarra(numeroSucursal As String, rutCliente As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM SucursalCli WHERE NSucCli = '{numeroSucursal}' And RutCli='{rutCliente}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Return True
            End Try
        End Using
    End Function

    Private Function ActualizarSucursal(socialSuc As String, direccionSuc As String, ciudadSuc As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE SucursalCli SET RSocialSuc='{socialSuc}', DireccionSuc='{direccionSuc}', CiudadSuc='{ciudadSuc}' WHERE NSucCli='{TxtSucNumero.Text}' AND RutCli = '{TxtRut.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function RegistrarSucursal()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"INSERT INTO SucursalCli(NSucCli, RutCli, RSocialSuc, DireccionSuc, CiudadSuc) VALUES({TxtSucNumero.Text}, '{TxtRut.Text}', '{TxtSucRazonSocial.Text}', '{TxtSucDireccion.Text}', '{TxtSucCIudad.Text}')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function BorrarSucursal()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM SucursalCli WHERE NSucCli = '{TxtSucNumero.Text}' And RutCli='{TxtRut.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub DgvSucursales_Click(sender As Object, e As EventArgs) Handles DgvSucursales.Click
        Dim Row = DgvSucursales.CurrentRow()
        TxtSucNumero.Text = Row.Cells(0).Value()
        TxtSucRazonSocial.Text = Row.Cells(1).Value()
        TxtSucDireccion.Text = Row.Cells(2).Value()
        TxtSucCIudad.Text = Row.Cells(3).Value()
    End Sub

    Private Sub BtnSucEliminar_Click(sender As Object, e As EventArgs) Handles BtnSucEliminar.Click
        Dim response = MsgBox("¿Seguro que desea eliminar esta sucursal?", vbYesNoCancel, "Eliminar sucursal")

        If response = vbYes Then
            Dim codigoBarraEliminado = BorrarSucursal()
            If codigoBarraEliminado = True Then
                FillDvgSucursales(TxtRut.Text)
                TxtSucNumero.Text = ""
                TxtSucRazonSocial.Text = ""
                TxtSucDireccion.Text = ""
                TxtSucCIudad.Text = ""
                MsgBox("Sucursal eliminada.", vbOKOnly, "Eliminar sucursal")
            Else
                MsgBox("Hubo un problema al intentar eliminar la sucursal seleccionada.", vbOKOnly, "Eliminar sucursal")
            End If
        End If
    End Sub

    Private Sub TxtRut_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtRut.KeyDown
        If e.KeyCode = Keys.F1 Then
            ListadoClientes.ShowDialog()
        End If
        If e.KeyCode = Keys.Enter Then
            FillFieldsByRut(TxtRut.Text, True)
            FillDvgSucursales(TxtRut.Text)
        End If
    End Sub

    Private Sub BtnVerClientes_Click(sender As Object, e As EventArgs) Handles BtnVerClientes.Click
        Dim frm = ListadoClientes
        frm.ShowDialog()
        SelectedClient(frm.rutCliente)
    End Sub

    Private Sub TxtTelefono_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtTelefono.KeyPress
        Helpers.SoloNumerico(e)
    End Sub

    Private Sub TxtRut_LostFocus(sender As Object, e As EventArgs) Handles TxtRut.LostFocus
        TxtDv.Text = Helpers.GetDigitoRut(TxtRut.Text)
    End Sub

    Private Sub TxtRut_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtRut.KeyPress
        Helpers.SoloNumerico(e)
    End Sub
End Class