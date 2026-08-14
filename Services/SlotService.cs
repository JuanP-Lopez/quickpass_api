using Microsoft.EntityFrameworkCore;
using Quickpass.Api.Data;
using Quickpass.Api.DTOs;
using Quickpass.Api.Models;

namespace Quickpass.Api.Services;

public class SlotService : ISlotService
{
    private readonly QuickPassContext _context;

    public SlotService(QuickPassContext context)
    {
        _context = context;
    }

    private string GenerarPin()
    {
        return Random.Shared
            .Next(0, 1_000_000)
            .ToString("D6");
    }

    public async Task<bool> ReservarSlot(int IdSlot, int IdUsuario)
    {
        var slot = await _context.Slots.FirstOrDefaultAsync(s => s.id == IdSlot);

        if (slot == null)
        {
            return false;
        }

        if (slot.estado != "Disponible")
        {
            return false;
        }

        bool yaTieneTurno = await _context.Slots.AnyAsync(s =>
            s.Id_Usuario == IdUsuario && s.id_evento == slot.id_evento
        );

        if (yaTieneTurno)
        {
            return false;
        }

        slot.Id_Usuario = IdUsuario;
        slot.estado = "En espera";
        slot.Pin = GenerarPin();

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<TurnoResponse>> ObtenerTurnosUsuario(int IdUsuario)
    {
        return await _context.Slots
            .Where(s => s.Id_Usuario == IdUsuario)
            .Include(s => s.Evento)
            .OrderBy(s => s.Evento.Fecha)
            .ThenBy(s => s.Evento.Hora_Inicio)
            .Select(s => new TurnoResponse
            {
                IdEvento = s.Evento.Id,
                NombreEvento = s.Evento.Nombre,
                Descripcion = s.Evento.Descripcion,
                Fecha = s.Evento.Fecha,
                HoraInicio = s.hora_inicio,
                HoraFinal = s.hora_final,
                Estado = s.estado,
                Pin = s.Pin
            })
            .ToListAsync();
    }

    public async Task<List<SolicitudTurnoResponse>> ObtenerSolicitudes(int idAdministrador)
    {
        return await _context.Slots
            .Include(s => s.Evento)
            .Include(s => s.usuario)
            .Where(
                s => s.Evento.Id_Administrador == idAdministrador && s.estado == "En espera"
            )
            .OrderBy(s => s.Evento.Fecha)
            .ThenBy(s => s.hora_inicio)
            .Select(s => new SolicitudTurnoResponse
            {
                IdSlot = s.id,
                IdEvento = s.Evento.Id,
                Evento = s.Evento.Nombre,
                Fecha = s.Evento.Fecha,
                Hora_Inicio = s.Evento.Hora_Inicio,
                Hora_Final = s.Evento.Hora_Final,
                IdUsuario = s.usuario.Id,
                NombreUsuario = s.usuario.Nombre,
                ApellidoUsuario = s.usuario.Apellido,
                Correo = s.usuario.Correo
            }
            )
            .ToListAsync();
    }

    public async Task<bool> AceptarSlot(int IdSlot)
    {
        var slot = await _context.Slots.FirstOrDefaultAsync(
            s => s.id == IdSlot
        );

        if (slot == null)
        {
            return false;
        }

        slot.estado = "Asignado";

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> RechazarSlot(int IdSlot)
    {
        var slot = await _context.Slots.FirstOrDefaultAsync(
            s => s.id == IdSlot
        );

        if (slot == null)
        {
            return false;
        }

        slot.estado = "Disponible";
        slot.Id_Usuario = null;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<TurnoAsignadoResponse>> ObtenerTurnosAsignadosHoy(int idAdministrador)
    {
        var zonaMexico = TimeZoneInfo.FindSystemTimeZoneById("America/Monterrey");

        var ahoraMexico = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.UtcNow,
            zonaMexico
        );

        var hoy = DateOnly.FromDateTime(ahoraMexico);

        Console.WriteLine($"Administrador: {idAdministrador}");
        Console.WriteLine($"Fecha utilizada: {hoy}");

        var turnos = await _context.Slots
            .Include(s => s.Evento)
            .Include(s => s.usuario)
            .Where(s =>
                s.Evento != null &&
                s.Evento.Id_Administrador == idAdministrador &&
                s.Evento.Fecha == hoy &&
                s.estado == "Asignado" &&
                s.Id_Usuario != null
            )
            .OrderBy(s => s.hora_inicio)
            .Select(s => new TurnoAsignadoResponse
            {
                IdSlot = s.id,

                IdEvento = s.Evento!.Id,
                Evento = s.Evento.Nombre,
                DescripcionEvento = s.Evento.Descripcion,

                Fecha = s.Evento.Fecha,
                HoraInicio = s.hora_inicio,
                HoraFinal = s.hora_final,

                IdUsuario = s.Id_Usuario!.Value,
                NombreUsuario = s.usuario!.Nombre,
                ApellidoUsuario = s.usuario.Apellido,
                Correo = s.usuario.Correo,

                Estado = s.estado,
                Pin = s.Pin
            })
            .ToListAsync();

        Console.WriteLine($"Turnos encontrados: {turnos.Count}");

        return turnos;
    }

    public async Task<bool> AsistioSlot(int IdSlot)
    {
        var slot = await _context.Slots.FirstOrDefaultAsync(
            s => s.id == IdSlot
        );

        if (slot == null)
        {
            return false;
        }

        slot.estado = "Asistio";

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> NoAsistioSlot(int IdSlot)
    {
        var slot = await _context.Slots.FirstOrDefaultAsync(
            s => s.id == IdSlot
        );

        if (slot == null)
        {
            return false;
        }

        slot.estado = "No Asistio";
        slot.Id_Usuario = null;

        await _context.SaveChangesAsync();

        return true;
    }
}