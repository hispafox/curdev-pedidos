// La API responde los errores con ProblemDetails: a la persona se le enseña la frase, nunca el JSON
export function mensajeDeError(cuerpo: string, estado: number, textoEstado: string): string {
  try {
    const problema = JSON.parse(cuerpo)
    if (typeof problema.detail === 'string') return problema.detail
    if (problema.errors) {
      const primero = Object.values(problema.errors).flat()[0]
      if (typeof primero === 'string') return primero
    }
    if (typeof problema.title === 'string') return problema.title
  } catch {
    // El cuerpo no es JSON: se enseña tal cual
  }
  return cuerpo || `Error ${estado}: ${textoEstado}`
}

export async function fetchApi<T>(url: string, options?: RequestInit): Promise<T> {
  const response = await fetch(url, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...options?.headers
    }
  })

  if (!response.ok) {
    throw new Error(mensajeDeError(await response.text(), response.status, response.statusText))
  }

  if (response.status === 204) {
    return undefined as T
  }

  return response.json()
}
