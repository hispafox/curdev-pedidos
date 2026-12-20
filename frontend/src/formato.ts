// Las fechas llegan en UTC y se convierten a la hora local solo al mostrarlas
export const formatearFecha = (iso: string | null) =>
  iso ? new Date(iso).toLocaleString('es-ES', { dateStyle: 'short', timeStyle: 'short' }) : '—'

export const formatearImporte = (importe: number | null) =>
  importe === null ? '—' : importe.toLocaleString('es-ES', { style: 'currency', currency: 'EUR' })
