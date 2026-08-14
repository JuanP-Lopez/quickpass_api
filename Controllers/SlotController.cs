using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Quickpass.Api.Data;
using Quickpass.Api.Models;
using Quickpass.Api.DTOs;
using Quickpass.Api.Services;

namespace Quickpass.Api.Controllers;

[ApiController]
[Route("api/[controller]")]

public class SlotController : ControllerBase
{
    private readonly ISlotService _slotService;

    public SlotController(ISlotService slotService)
    {
        _slotService = slotService;
    }

    [HttpPost("reservar")]
    public async Task<IActionResult> Reservar([FromBody] ReservarSlotRequest request)
    {
        var reservado = await _slotService.ReservarSlot(
            request.IdSlot,
            request.IdUsuario
        );

        if (!reservado)
        {
            return BadRequest(new
            {
                mensaje = "No fue posible reservar el turno"
            });
        }

        return Ok(new
        {
            mensaje = "Turno reservado. Espere confirmacion."
        });
    }

    [HttpGet("usuario/{id}")]
    public async Task<IActionResult> ObtenerTurnosUsuario(int id)
    {
        var turnos = await _slotService.ObtenerTurnosUsuario(id);

        return Ok(turnos);
    }

    [HttpGet("solicitudes/{id}")]
    public async Task<IActionResult> ObtenerSolicitudes(int id)
    {
        var solicitudes = await _slotService.ObtenerSolicitudes(id);

        return Ok(solicitudes);
    }

    [HttpPut("aceptar")]
    public async Task<IActionResult> AceptarSlot([FromBody] ActualizarSlotRequest request)
    {
        var ok = await _slotService.AceptarSlot(request.IdSlot);

        if (!ok)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpPut("rechazar")]
    public async Task<IActionResult> RechazarSlot([FromBody] ActualizarSlotRequest request)
    {
        Console.WriteLine("===Ingresando rechazar turno===");
        var ok = await _slotService.RechazarSlot(request.IdSlot);

        if (!ok)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpGet("hoy")]
    public async Task<IActionResult> ObtenerTurnosAsignadosHoy([FromQuery] int idAdministrador)
    {

        Console.WriteLine("Ingresando a recuperar turnos de hoy");

        var turnos = await _slotService
            .ObtenerTurnosAsignadosHoy(idAdministrador);

        return Ok(turnos);
    }

    [HttpPut("asistio")]
    public async Task<IActionResult> AsistioSlot([FromBody] ActualizarSlotRequest request)
    {
        Console.WriteLine("===Ingresando confirmar asistencia turno===");
        var ok = await _slotService.AsistioSlot(request.IdSlot);

        if (!ok)
        {
            return NotFound();
        }

        return Ok(new
        {
            success = true,
            idSlot = request.IdSlot,
            estado = "Asistio"
        });
    }

    [HttpPut("noasistio")]
    public async Task<IActionResult> NoAsistioSlot([FromBody] ActualizarSlotRequest request)
    {
        Console.WriteLine("===Ingresando confirmar la no asistencia turno===");
        var ok = await _slotService.NoAsistioSlot(request.IdSlot);

        if (!ok)
        {
            return NotFound();
        }

        return Ok(new
        {
            success = true,
            idSlot = request.IdSlot,
            estado = "No Asistio"
        });
    }
}