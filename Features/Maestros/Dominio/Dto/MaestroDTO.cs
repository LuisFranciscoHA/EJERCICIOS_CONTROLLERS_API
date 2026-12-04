namespace ProgramasFacpya.Api.Features.Maestros.Dominio.Dto;

//se usa para crear, actualizar idAlumno es IDENTITY y va en ruta)
public class MaestroDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string APaterno { get; set; } = string.Empty;
    public string AMaterno { get; set; } = string.Empty;
}
