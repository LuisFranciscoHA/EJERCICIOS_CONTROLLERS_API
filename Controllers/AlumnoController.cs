using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProgramasFacpya.Api.Models;
using ProgramasFacpya.Api.Servicios;
using ProgramasFacpya.Api.Features.Alumnos;
using ProgramasFacpya.Api.Features.Alumnos.Dominio.Dto;

namespace ProgramasFacpya.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AlumnoController(AlumnoService service) : ControllerBase // <-- Cambiado de "Controller" a "AlumnoController"
{
    private readonly AlumnoService _service = service;

    [HttpGet("ObtenerTodos")]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _service.ObtenerTodos());
    }

    [HttpGet("ObtenerPorId/{idAlumno:int}")] // <- Quitamos también el espacio después de [HttpGet
    public async Task<IActionResult> ObtenerPorId(int idAlumno)
    {
        return Ok(await _service.ObtenerPorId(idAlumno));
    }

    [HttpPost("Crear")]
    public async Task<IActionResult> Crear([FromBody] AlumnoDTO dto)
    {
        return Ok(await _service.Crear(dto));
    }

    [HttpPut("Actualizar/{idAlumno:int}")]
    public async Task<IActionResult> Actualizar(int idAlumno, [FromBody] AlumnoDTO dto)
    {
        return Ok(await _service.Actualizar(idAlumno, dto));
    }

    [HttpDelete("Eliminar/{idAlumno:int}")]
    public async Task<IActionResult> Eliminar(int idAlumno)
    {
        return Ok(await _service.Eliminar(idAlumno));
    }
}