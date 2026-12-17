Module mFactura

    Public Class LoginGFlotaAPI
        Public Property rut As String
        Public Property email As String
        Public Property password As String
    End Class


    Public Class ResponseHeader
        Public Property data As List(Of ResponseData)
    End Class

    Public Class ResponseData
        Public Property excepciones As List(Of ResponseDataExcepcion)
    End Class

    Public Class ResponseDataExcepcion
        Public Property NroFact As Integer
        Public Property TpDoc As String
        Public Property SQLCodeError As Integer
        Public Property SQLMsgError As String
    End Class

    Public Class Root
        Public Property facturas As New List(Of FacturaMain)
    End Class

    Public Class FacturaMain
        Public Property Rut As String
        Public Property Dte As FacturaDte
    End Class

    Public Class FacturaDte
        Public Property Encabezado As DteEncabezado
        Public Property Cliente As DteCliente
        Public Property Facturadas As New List(Of DteFacturadas)
        Public Property Solicitante As DteSolicitante
        Public Property Detalle As New List(Of DteDetalle)
    End Class

    Public Class DteEncabezado
        Public Property NroFact As Integer
        Public Property RutCli As String
        Public Property Ocompra As String
        Public Property GDesp As String
        Public Property CPago As String
        Public Property FechaEmi As String
        Public Property FechaVen As String
        Public Property CodCajero As String
        Public Property Base As String
        Public Property Descto As String
        Public Property Flete As String
        Public Property Recargo As String
        Public Property Neto As String
        Public Property Total As String
        Public Property Observ As String
        Public Property MEscrito As String
        Public Property Nula As Integer
        Public Property FechaPag As String
        Public Property Pagada As String
        Public Property NroDoc As String
        Public Property bncCodigo As String
        Public Property Vendedor As String
        Public Property CodImp1 As String
        Public Property MontoImp1 As String
        Public Property CodImp2 As String
        Public Property MontoImp2 As String
        Public Property CodImp3 As String
        Public Property MontoImp3 As String
        Public Property CodImp4 As String
        Public Property MontoImp4 As String
        Public Property CodImp5 As String
        Public Property MontoImp5 As String
        Public Property CodImp6 As String
        Public Property MontoImp6 As String
        Public Property TpDoc As String
        Public Property NSucCli As String
        Public Property FEP As String
        Public Property IE As String
        Public Property Turno As String
        Public Property Patente As String
        Public Property Tipo_V As String
        Public Property Propia As Integer
        Public Property Inventario As String
        Public Property Estacion As String
        Public Property Emitida As String
        Public Property NewReg As String
        Public Property FechaTurno As String
        Public Property CCosto As String
        Public Property Bodega As String
        Public Property Isla As String
        Public Property ted As String
        Public Property accion As String
        Public Property EstadoEnvi As String
        Public Property FPago As String
        Public Property Exento As String
    End Class

    Public Class DteCliente
        Public Property Rut As String
        Public Property Dv As String
        Public Property Tipo As String
        Public Property RSocial As String
        Public Property Direccion As String
        Public Property id_comuna As String
        Public Property id_provincia As String
        Public Property CPostal As String
        Public Property Giro As String
        Public Property Telefono As String
        Public Property Fax As String
        Public Property CPago As String
        Public Property Estado As String
        Public Property Desc As String
        Public Property Moroso As String
        Public Property Tipo_Precio As String
        Public Property MtoApro As Double
        Public Property Vendedor As String
        Public Property Desc_Comb As String
        Public Property Tipo_V As String
        Public Property Mail As String
        Public Property Calificacion As String
        Public Property fechaUcompra As String
        Public Property DiaPago As String
        Public Property InteresMes As String
        Public Property InteresMora As String
        Public Property [Alias] As String
    End Class

    Public Class DteFacturadas
        Public Property NroFact As Integer
        Public Property NroGuia As Integer
        Public Property TpDocGuia As Integer
        Public Property TpDocFact As Integer
        Public Property fecha As Date
    End Class

    Public Class DteSolicitante
        Public Property NroFact As Integer
        Public Property Solicitante As String
        Public Property rut As String
        Public Property div As String
        Public Property Envase As String
        Public Property tipodoc As Integer
        Public Property rutP As String
    End Class

    Public Class DteDetalle
        Public Property NroFact As Integer
        Public Property Item As Integer
        Public Property CodArticulo As Double
        Public Property CodBarra As Integer
        Public Property Cantidad As Integer
        Public Property Unitario As Double
        Public Property TotCDesc As Double
        Public Property Desc As Double
        Public Property TotImp As Double
        Public Property tp As Integer
        Public Property TotBruto As Double
        Public Property Pbruto As Double
        Public Property FEP As Double
        Public Property IE As Double
        Public Property tpdoc As Integer
        Public Property CodImp As Integer
        Public Property MontoImp As Double
        Public Property MontoNeto As Double
        Public Property MontoExento As Double
        Public Property TasaIva As Double
        Public Property MontoIva As Double
    End Class
End Module
