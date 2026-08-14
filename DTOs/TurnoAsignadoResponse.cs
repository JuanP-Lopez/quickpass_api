namespace Quickpass.Api.DTOs;

public class TurnoAsignadoResponse
{
    public int IdSlot { get; set; }

    public int IdEvento { get; set; }
    public string Evento { get; set; } = "";
    public string DescripcionEvento { get; set; } = "";

    public DateOnly Fecha { get; set; }
    public TimeOnly HoraInicio { get; set; }
    public TimeOnly HoraFinal { get; set; }

    public int IdUsuario { get; set; }
    public string NombreUsuario { get; set; } = "";
    public string ApellidoUsuario { get; set; } = "";
    public string Correo { get; set; } = "";

    public string Estado { get; set; } = "";
    public string? Pin { get; set; }
}