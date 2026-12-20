import { useEffect, useState } from 'react'
import { formatearFecha, formatearImporte } from '../formato'
import {
  cancelarPedido,
  confirmarPedido,
  devolverPedido,
  entregarPedido,
  enviarPedido,
  obtenerFacturas
} from '../services/pedidosService'
import type { Factura, Pedido } from '../types'

interface Props {
  pedido: Pedido
  onCambio: (pedido: Pedido) => void
}

export default function DetallePedido({ pedido, onCambio }: Props) {
  const [facturas, setFacturas] = useState<Factura[]>([])
  const [motivo, setMotivo] = useState('')
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    setError(null)
    setMotivo('')
    obtenerFacturas(pedido.id)
      .then(setFacturas)
      .catch((e: Error) => setError(e.message))
  }, [pedido.id, pedido.estado])

  async function ejecutar(accion: () => Promise<Pedido>) {
    try {
      setError(null)
      onCambio(await accion())
    } catch (e) {
      setError((e as Error).message)
    }
  }

  return (
    <section className="detalle">
      <h2>Pedido {pedido.id} · {pedido.clienteNombre}</h2>
      <p>
        <span className={`estado estado-${pedido.estado.toLowerCase()}`}>{pedido.estado}</span>
        {pedido.codigoDescuento && <> · Código de descuento: <code>{pedido.codigoDescuento}</code></>}
      </p>

      <table>
        <thead>
          <tr>
            <th>Producto</th>
            <th className="numero">Cantidad</th>
            <th className="numero">Precio</th>
          </tr>
        </thead>
        <tbody>
          {pedido.lineas.map(l => (
            <tr key={l.productoId}>
              <td>{l.productoNombre}</td>
              <td className="numero">{l.cantidad}</td>
              <td className="numero">{formatearImporte(l.precioUnitario)}</td>
            </tr>
          ))}
        </tbody>
      </table>
      <p className="total">Total: {formatearImporte(pedido.total)}</p>

      <dl className="fechas">
        <dt>Creado</dt><dd>{formatearFecha(pedido.fechaCreacion)}</dd>
        <dt>Confirmado</dt><dd>{formatearFecha(pedido.fechaConfirmacion)}</dd>
        <dt>Enviado</dt><dd>{formatearFecha(pedido.fechaEnvio)}</dd>
        <dt>Entregado</dt><dd>{formatearFecha(pedido.fechaEntrega)}</dd>
        {pedido.fechaDevolucion && <><dt>Devuelto</dt><dd>{formatearFecha(pedido.fechaDevolucion)} · {pedido.motivoDevolucion}</dd></>}
        {pedido.fechaCancelacion && <><dt>Cancelado</dt><dd>{formatearFecha(pedido.fechaCancelacion)} · {pedido.motivoCancelacion}</dd></>}
      </dl>

      {facturas.length > 0 && (
        <>
          <h3>Facturas</h3>
          <ul className="facturas">
            {facturas.map(f => (
              <li key={f.id}>{f.numero} · {formatearFecha(f.fechaEmision)} · {formatearImporte(f.importe)}</li>
            ))}
          </ul>
        </>
      )}

      <div className="acciones">
        {pedido.estado === 'Pendiente' && (
          <button onClick={() => ejecutar(() => confirmarPedido(pedido.id))}>Confirmar</button>
        )}
        {pedido.estado === 'Confirmado' && (
          <button onClick={() => ejecutar(() => enviarPedido(pedido.id))}>Enviar</button>
        )}
        {pedido.estado === 'Enviado' && (
          <button onClick={() => ejecutar(() => entregarPedido(pedido.id))}>Marcar como entregado</button>
        )}
        {(pedido.estado === 'Pendiente' || pedido.estado === 'Confirmado') && (
          <>
            <input
              placeholder="Motivo de la cancelación"
              value={motivo}
              onChange={e => setMotivo(e.target.value)}
            />
            <button onClick={() => ejecutar(() => cancelarPedido(pedido.id, motivo))}>Cancelar pedido</button>
          </>
        )}
        {pedido.estado === 'Entregado' && (
          <>
            <input
              placeholder="Motivo de la devolución"
              value={motivo}
              onChange={e => setMotivo(e.target.value)}
            />
            <button onClick={() => ejecutar(() => devolverPedido(pedido.id, motivo))}>Devolver</button>
          </>
        )}
      </div>

      {error && <p className="error">{error}</p>}
    </section>
  )
}
