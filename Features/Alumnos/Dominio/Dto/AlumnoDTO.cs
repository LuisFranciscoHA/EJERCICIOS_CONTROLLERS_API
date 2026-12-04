namespace ProgramasFacpya.Api.Features.Alumnos.Dominio.Dto;

//se usa para crear, actualizar idAlumno es IDENTITY y va en ruta)
public class AlumnoDTO
{
    public string Nombre { get; set; } = string.Empty;
    public string APaterno { get; set; } = string.Empty;
    public string AMaterno { get; set; } = string.Empty;
    public byte IdCarrera { get; set; }
}
