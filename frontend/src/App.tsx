import { useEffect, useState } from 'react'
import DetallePedido from './components/DetallePedido'
import { formatearFecha, formatearImporte } from './formato'
import { obtenerPedidos } from './services/pedidosService'
import { ESTADOS, type EstadoPedido, type Pedido } from './types'

export default function App() {
  const [pedidos, setPedidos] = useState<Pedido[]>([])
  const [estado, setEstado] = useState<EstadoPedido | ''>('')
  const [seleccionadoId, setSeleccionadoId] = useState<number | null>(null)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    obtenerPedidos(estado || undefined)
      .then(datos => {
        setPedidos(datos)
        setError(null)
      })
      .catch((e: Error) => setError(e.message))
  }, [estado])

  const seleccionado = pedidos.find(p => p.id === seleccionadoId)

  function actualizar(pedido: Pedido) {
    setPedidos(lista => lista.map(p => (p.id === pedido.id ? pedido : p)))
  }

  return (
    <main className="pagina">
      <header className="cabecera">
        <h1>Pedidos</h1>
        <label>
          Estado{' '}
          <select value={estado} onChange={e => setEstado(e.target.value as EstadoPedido | '')}>
            <option value="">Todos</option>
            {ESTADOS.map(e => (
              <option key={e} value={e}>{e}</option>
            ))}
          </select>
        </label>
      </header>

      {error && <p className="error">{error}</p>}

      <div className="columnas">
        <table className="lista">
          <thead>
            <tr>
              <th>Nº</th>
              <th>Cliente</th>
              <th>Fecha</th>
              <th>Estado</th>
              <th className="numero">Total</th>
            </tr>
          </thead>
          <tbody>
            {pedidos.map(p => (
              <tr
                key={p.id}
                className={p.id === seleccionadoId ? 'seleccionado' : undefined}
                onClick={() => setSeleccionadoId(p.id)}
              >
                <td>{p.id}</td>
                <td>{p.clienteNombre}</td>
                <td>{formatearFecha(p.fechaCreacion)}</td>
                <td><span className={`estado estado-${p.estado.toLowerCase()}`}>{p.estado}</span></td>
                <td className="numero">{formatearImporte(p.total)}</td>
              </tr>
            ))}
          </tbody>
        </table>

        {seleccionado
          ? <DetallePedido pedido={seleccionado} onCambio={actualizar} />
          : <p className="vacio">Elige un pedido de la lista.</p>}
      </div>
    </main>
  )
}
