import { fetchApi } from './api'
import type { EstadoPedido, Factura, Pedido } from '../types'

const BASE = '/api/pedidos'

export const obtenerPedidos = (estado?: EstadoPedido) =>
  fetchApi<Pedido[]>(estado ? `${BASE}?estado=${estado}` : BASE)

export const obtenerFacturas = (id: number) =>
  fetchApi<Factura[]>(`${BASE}/${id}/facturas`)

export const confirmarPedido = (id: number) =>
  fetchApi<Pedido>(`${BASE}/${id}/confirmar`, { method: 'POST' })

export const enviarPedido = (id: number) =>
  fetchApi<Pedido>(`${BASE}/${id}/enviar`, { method: 'POST' })

export const entregarPedido = (id: number) =>
  fetchApi<Pedido>(`${BASE}/${id}/entregar`, { method: 'POST' })

export const devolverPedido = (id: number, motivo: string) =>
  fetchApi<Pedido>(`${BASE}/${id}/devolver`, { method: 'POST', body: JSON.stringify({ motivo }) })

export const cancelarPedido = (id: number, motivo: string) =>
  fetchApi<Pedido>(`${BASE}/${id}/cancelar`, { method: 'POST', body: JSON.stringify({ motivo }) })
