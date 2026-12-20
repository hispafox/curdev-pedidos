import { test } from 'node:test'
import assert from 'node:assert/strict'
import { mensajeDeError } from './api.ts'

test('un 409 enseña el detail del ProblemDetails', () => {
  const cuerpo = JSON.stringify({
    title: 'No se puede hacer la operación',
    status: 409,
    detail: 'El plazo de devolución es de 30 días desde la entrega.'
  })

  assert.equal(mensajeDeError(cuerpo, 409, 'Conflict'), 'El plazo de devolución es de 30 días desde la entrega.')
})

test('un 400 de validación enseña el primer error', () => {
  const cuerpo = JSON.stringify({
    title: 'One or more validation errors occurred.',
    status: 400,
    errors: { Motivo: ['El motivo de la devolución es obligatorio'] }
  })

  assert.equal(mensajeDeError(cuerpo, 400, 'Bad Request'), 'El motivo de la devolución es obligatorio')
})

test('una respuesta vacía enseña el código de estado', () => {
  assert.equal(mensajeDeError('', 500, 'Internal Server Error'), 'Error 500: Internal Server Error')
})

test('un cuerpo que no es JSON se enseña tal cual', () => {
  assert.equal(mensajeDeError('Servicio no disponible', 503, 'Service Unavailable'), 'Servicio no disponible')
})
