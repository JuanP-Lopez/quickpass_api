using Quickpass.Api.DTOs;
using Quickpass.Api.Models;

namespace Quickpass.Api.Services;

// "DefaultConnection": "Host=reseau.proxy.rlwy.net;Port=57178;Database=railway;Username=postgres;Password=OVoqLIDniruwRINDHVUhiEYOMVMtzQfR;SSL Mode=Disable;Trust Server Certificate=true;"

public interface IEventoService
{
    Task<Evento> CrearEventoAsync(EventoRequest request);

    Task<List<EventoResponse>> ObtenerEventosAdministrador(int id);

    Task<List<EventoResponse>> ObtenerEventos();

    Task<EventoDetallesResponse?> ObtenerEventoPorId(int idEvento);

    Task<bool> EliminarEvento (int Id_Evento, int Id_Administrador);
}