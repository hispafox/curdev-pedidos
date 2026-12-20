export const ESTADOS = ['Pendiente', 'Confirmado', 'Enviado', 'Entregado', 'Devuelto', 'Cancelado'] as const

export type EstadoPedido = (typeof ESTADOS)[number]

export interface LineaPedido {
  productoId: number
  productoNombre: string
  cantidad: number
  precioUnitario: number
}

export interface Pedido {
  id: number
  clienteId: number
  clienteNombre: string
  fechaCreacion: string
  estado: EstadoPedido
  codigoDescuento: string | null
  total: number | null
  fechaConfirmacion: string | null
  fechaEnvio: string | null
  fechaEntrega: string | null
  fechaDevolucion: string | null
  motivoDevolucion: string | null
  fechaCancelacion: string | null
  motivoCancelacion: string | null
  lineas: LineaPedido[]
}

export interface Factura {
  id: number
  serie: string
  numero: string
  fechaEmision: string
  importe: number
}
