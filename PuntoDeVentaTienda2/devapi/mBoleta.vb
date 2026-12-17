Imports System.ComponentModel

Module mBoleta

    Public Class Root
        Public Property Rut As String
        Public Property boletas As New List(Of ListaBoletas)
    End Class

    Public Class ListaBoletas
        Public Property Dte As BoletaDte
    End Class

    Public Class BoletaDte
        Public Property Encabezado As DteEncabezado
        Public Property Cliente As DteCliente
        Public Property Facturadas As New List(Of DteFacturadas)
        Public Property Solicitante As DteSolicitante
        Public Property Detalle As New List(Of DteDetalle)
        Public Property Articulos As New List(Of DteArticulos)
        Public Property Departamentos As New List(Of DteDepartamentos)
    End Class

    Public Class DteEncabezado
        Public Property NroFact As Integer
        Public Property FechaEmi As String
        Public Property HoraEmi As String
        Public Property NombreCajero As String
        Public Property CodCajero As String
        Public Property Total As Integer
        Public Property Efectivo As Integer
        Public Property Vuelto As Integer
        Public Property Descuento As Integer
        Public Property Observ As String
        Public Property Vendedor As Integer
        Public Property CodImp1 As String
        Public Property MontoImp1 As Integer
        Public Property CodImp2 As String
        Public Property MontoImp2 As Integer
        Public Property CodImp3 As String
        Public Property MontoImp3 As Integer
        Public Property CodImp4 As String
        Public Property MontoImp4 As Integer
        Public Property CodImp5 As String
        Public Property MontoImp5 As Integer
        Public Property CodImp6 As String
        Public Property MontoImp6 As Integer
        Public Property FormaPago As String
        Public Property NroDoc As String
        Public Property BncCodigo As Integer
        Public Property fecha_cheque As String
        Public Property nulo As Integer
        Public Property fechacierre As String
        Public Property idturno As Integer
        Public Property rutcli As String
        Public Property Cancelada As Integer
        Public Property Estacion As String
        Public Property Emitida As Integer
        Public Property NewReg As Integer
        Public Property FechaTurno As String
        Public Property CCosto As String
        Public Property Bodega As Integer
        Public Property Isla As Integer
        Public Property accion As Integer
        Public Property EstadoEnvi As Integer
        Public Property ted As String
        Public Property tpdoc As Integer
        Public Property FPago As Integer
        Public Property Exento As Integer
        Public Property rutempresa As Integer
    End Class

    Public Class DteDetalle
        Public Property NroFact As Integer
        Public Property Item As Integer
        Public Property CodArticulo As Integer
        Public Property Cantidad As Integer
        Public Property Unitario As Integer
        Public Property CodBarra As Integer
        Public Property Desc As Integer
        Public Property TotReal As Integer
        Public Property um As String
        Public Property CodDepto As Integer
        Public Property Costo As Integer
        Public Property CodCajero As Integer
        Public Property diferencia As Integer
        Public Property tpdoc As Integer
        Public Property CodImp As Integer
        Public Property MontoImp As Integer
        Public Property MontoNeto As Integer
        Public Property MontoIva As Integer
        Public Property TasaIVA As Integer
        Public Property MontoExento As Integer
        Public Property rutempresa As Integer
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

    Public Class DteFacturadas
        Public Property NroFact As Integer
        Public Property NroGuia As Integer
        Public Property TpDocGuia As Integer
        Public Property TpDocFact As Integer
        Public Property fecha As Date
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

End Module
