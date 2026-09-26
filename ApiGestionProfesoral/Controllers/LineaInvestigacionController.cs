<<<<<<< HEAD
using ApiGestionProfesoral.Excepciones;
using ApiGestionProfesoral.Modelos;
=======
>>>>>>> main
using ApiGestionProfesoral.Peticiones;
using ApiGestionProfesoral.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace ApiGestionProfesoral.Controllers;

[ApiController]
[Route("api/linea_investigacion")]
public class LineaInvestigacionController : ControllerBase
{
    private readonly ILineaInvestigacionServicio _servicio;

<<<<<<< HEAD
    public LineaInvestigacionController(ILineaInvestigacionServicio servicio)
=======
    public LineaInvestigacionController(
        ILineaInvestigacionServicio servicio)
>>>>>>> main
    {
        _servicio = servicio;
    }

    [HttpGet]
<<<<<<< HEAD
    public async Task<IActionResult> Listar([FromQuery] int limite = 1000)
    {
        try
        {
            var lineas = await _servicio.ListarAsync(limite);

            if (lineas.Count == 0)
            {
                return NoContent();
            }

            return Ok(new
            {
                tabla = "linea_investigacion",
                limite,
                total = lineas.Count,
                datos = lineas,
            });
        }
        catch (ArgumentException e)
        {
            return StatusCode(400, new { estado = 400, mensaje = "Parámetros inválidos.", detalle = e.Message });
        }
        catch (Exception e)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = e.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Obtener(int id)
    {
        try
        {
            var linea = await _servicio.ObtenerAsync(id);
            return Ok(linea);
        }
        catch (ArgumentException e)
        {
            return StatusCode(400, new { estado = 400, mensaje = "Parámetros inválidos.", detalle = e.Message });
        }
        catch (NoEncontradoExcepcion e)
        {
            return StatusCode(404, new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = e.Message });
        }
        catch (Exception e)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = e.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] LineaInvestigacionCrear body)
    {
        try
        {
            var linea = new LineaInvestigacion
            {
                Nombre = body.Nombre!,
                Descripcion = body.Descripcion ?? string.Empty,
                Activo = true,
            };

            var id = await _servicio.CrearAsync(linea);
            return StatusCode(201, new { estado = 201, mensaje = "Línea de investigación creada exitosamente.", id });
        }
        catch (ArgumentException e)
        {
            return StatusCode(400, new { estado = 400, mensaje = "Parámetros inválidos.", detalle = e.Message });
        }
        catch (Exception e)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = e.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Reemplazar(int id, [FromBody] LineaInvestigacionReemplazo body)
    {
        try
        {
            var datos = new Dictionary<string, object>
            {
                ["nombre"] = body.Nombre!,
                ["descripcion"] = body.Descripcion!,
                ["activo"] = body.Activo,
            };

            var filas = await _servicio.ActualizarAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Línea de investigación reemplazada exitosamente.", filasAfectadas = filas });
        }
        catch (ArgumentException e)
        {
            return StatusCode(400, new { estado = 400, mensaje = "Parámetros inválidos.", detalle = e.Message });
        }
        catch (NoEncontradoExcepcion e)
        {
            return StatusCode(404, new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = e.Message });
        }
        catch (Exception e)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = e.Message });
        }
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] LineaInvestigacionActualizar body)
    {
        try
        {
            var datos = new Dictionary<string, object>();
            if (body.Nombre != null) { datos["nombre"] = body.Nombre; }
            if (body.Descripcion != null) { datos["descripcion"] = body.Descripcion; }
            if (body.Activo != null) { datos["activo"] = body.Activo.Value; }

            var filas = await _servicio.ActualizarAsync(id, datos);
            return Ok(new { estado = 200, mensaje = "Línea de investigación actualizada exitosamente.", filasAfectadas = filas });
        }
        catch (ArgumentException e)
        {
            return StatusCode(400, new { estado = 400, mensaje = "Parámetros inválidos.", detalle = e.Message });
        }
        catch (NoEncontradoExcepcion e)
        {
            return StatusCode(404, new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = e.Message });
        }
        catch (Exception e)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = e.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            var filas = await _servicio.EliminarAsync(id);
            return Ok(new { estado = 200, mensaje = "Línea de investigación eliminada exitosamente.", filasEliminadas = filas });
        }
        catch (ArgumentException e)
        {
            return StatusCode(400, new { estado = 400, mensaje = "Parámetros inválidos.", detalle = e.Message });
        }
        catch (NoEncontradoExcepcion e)
        {
            return StatusCode(404, new { estado = 404, mensaje = "Línea de investigación no encontrada.", detalle = e.Message });
        }
        catch (Exception e)
        {
            return StatusCode(500, new { estado = 500, mensaje = "Error interno.", detalle = e.Message });
        }
=======
    public async Task<IActionResult> ObtenerTodos()
    {
        var lineas = await _servicio.ObtenerTodosAsync();

        return Ok(lineas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var linea = await _servicio.ObtenerPorIdAsync(id);

        return Ok(linea);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        [FromBody] LineaInvestigacionCrear peticion)
    {
        var id = await _servicio.CrearAsync(peticion);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id },
            new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Reemplazar(
        int id,
        [FromBody] LineaInvestigacionReemplazo peticion)
    {
        await _servicio.ReemplazarAsync(id, peticion);

        return Ok();
    }

    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        [FromBody] LineaInvestigacionActualizar peticion)
    {
        await _servicio.ActualizarAsync(id, peticion);

        return Ok();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _servicio.EliminarLogicoAsync(id);

        return NoContent();
>>>>>>> main
    }
}