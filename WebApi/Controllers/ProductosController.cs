using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AccesoDatos.Context;
using AccesoDatos.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class ProductoController : ControllerBase

    {
        private readonly ProyectoContext _ctx;
        public ProductoController(ProyectoContext ctx) => _ctx = ctx;

        // GET api/getProductos
        [HttpGet("getProductos")]
        public IActionResult getProductos()
        {
            try
            {
                var result = _ctx.Productos.AsNoTracking().ToList();
                if (result == null || result.Count == 0)
                    return NotFound("No se encontraron productos.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error interno del servidor: {ex.Message}");
            }
        }

       
        [HttpGet("getProductoId")]
        public IActionResult getProductoId(int id)
        {
            try
            {
                var p = _ctx.Productos.AsNoTracking().FirstOrDefault(x => x.IdProducto == id);
                if (p == null)
                    return NotFound($"No se encontró ningún producto con el ID: {id}.");
                return Ok(p);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error interno del servidor: {ex.Message}");
            }
        }

        // POST api/insertarProducto
        [HttpPost("insertarProducto")]
        public IActionResult insertarProducto([FromBody] Producto producto)
        {
            try
            {
                if (producto == null)
                    return BadRequest("El producto no es válido.");

                _ctx.Productos.Add(producto);
                _ctx.SaveChanges();
                return Ok("Producto insertado exitosamente.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error de base de datos al insertar el producto: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al insertar el producto: {ex.Message}");
            }
        }

        // PUT api/actualizarProducto
        [HttpPut("actualizarProducto")]
        public IActionResult actualizarProducto([FromBody] Producto producto)
        {
            try
            {
                if (producto == null || producto.IdProducto <= 0)
                    return BadRequest("El producto no es válido o su ID es incorrecto.");

                var existe = _ctx.Productos.Any(x => x.IdProducto == producto.IdProducto);
                if (!existe)
                    return NotFound($"No existe un producto con ID {producto.IdProducto}.");

                _ctx.Entry(producto).State = EntityState.Modified;
                _ctx.SaveChanges();
                return Ok("Producto actualizado exitosamente.");
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Conflicto de concurrencia: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error al actualizar el producto: {ex.Message}");
            }
        }

        // DELETE api/eliminarProducto?id=123
        [HttpDelete("eliminarProducto")]
        public IActionResult eliminarProducto(int id)
        {
            try
            {
                var p = _ctx.Productos.FirstOrDefault(x => x.IdProducto == id);
                if (p == null)
                    return NotFound($"No existe un producto con ID {id}.");

                _ctx.Productos.Remove(p);
                _ctx.SaveChanges();
                return Ok($"Producto con ID {id} eliminado exitosamente.");
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error de base de datos al eliminar el producto: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error inesperado al eliminar el producto: {ex.Message}");
            }
        }
    }
}
