using Dapper;
using FluentValidation;
using ProgramasFacpya.Api.Common;
using ProgramasFacpya.Api.Features.Alumnos.Dominio.Dto;
using ProgramasFacpya.Api.Features.Alumnos.Dominio.Entidad;
using ProgramasFacpya.Api.Data;
namespace ProgramasFacpya.Api.Features.Alumnos;

public class AlumnoService (DbContext db, IValidator <AlumnoDTO> validator)
{
    private readonly DbContext _db = db;
    private readonly IValidator<AlumnoDTO> _validator = validator;

    public async Task<ApiResponse<IEnumerable<Alumno>>> ObtenerTodos()
    {
        using var connection = _db.CreateConnection();
        var sql = @"SELECT  a.IdAlumno,
                            a.Nombre,
                            a.APaterno,
                            a.AMaterno,
                            a.IdCarrera, 
                            a.FecRegistro,
                            c.Descripcion AS Carrera 
                    FROM ALUMNO a 
                    INNER JOIN CARRERA c ON a.IdCarrera = c.IdCarrera 
                    ORDER BY a.APaterno, a.AMaterno, a.Nombre";

        var alumnos = await connection.QueryAsync<Alumno>(sql);
        return ApiResponse<IEnumerable<Alumno>>.Ok(alumnos);
    }

    public async Task<ApiResponse<Alumno>> ObtenerPorId(int idAlumno)
    {
        using var connection = _db.CreateConnection();
        var sql = @"SELECT  a.IdAlumno, 
                            a.Nombre, 
                            a.APaterno, 
                            a.AMaterno, 
                            a.IdCarrera, 
                            a.FecRegistro, 
                            c.Descripcion AS Carrera 
                    FROM ALUMNO a 
                    INNER JOIN CARRERA c ON a.IdCarrera = c.IdCarrera 
                    WHERE a.IdAlumno = @idAlumno";
        
        var alumno = await connection.QueryFirstOrDefaultAsync<Alumno>(sql, new { idAlumno });
        
        if (alumno == null)
            return ApiResponse<Alumno>.Error($"No se encontró el alumno con Id {idAlumno}");
        
        return ApiResponse<Alumno>.Ok(alumno);
    }

    public async Task<ApiResponse<int>> Crear(AlumnoDTO dto)
    {
        var validacion = await _validator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<int>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        
        if (!await ExisteCarrera(connection, dto.IdCarrera))        
            return ApiResponse<int>.Error($"No existe la carrera con Id {dto.IdCarrera}");
            
        var sql = @"INSERT INTO ALUMNO (Nombre, APaterno, AMaterno, IdCarrera) 
                    VALUES (@Nombre, @APaterno, @AMaterno, @IdCarrera);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                    
        var idAlumno = await connection.ExecuteScalarAsync<int>(sql, new { dto.Nombre, dto.APaterno, dto.AMaterno, dto.IdCarrera });
        return ApiResponse<int>.Ok(idAlumno, "Alumno registrado");
    }

    public async Task<ApiResponse<string>> Actualizar(int idAlumno, AlumnoDTO dto)
    {
        var validacion = await _validator.ValidateAsync(dto);
        if (!validacion.IsValid)
            return ApiResponse<string>.Error(validacion.Errors.First().ErrorMessage);

        using var connection = _db.CreateConnection();
        if (!await ExisteCarrera(connection, dto.IdCarrera))
            return ApiResponse<string>.Error("La carrera no existe");

        var sql = @"UPDATE ALUMNO 
                    SET Nombre = @Nombre, APaterno = @APaterno, AMaterno = @AMaterno, IdCarrera = @IdCarrera
                    WHERE IdAlumno = @IdAlumno";
                    
        var rows = await connection.ExecuteAsync(sql, new { IdAlumno = idAlumno, dto.Nombre, dto.APaterno, dto.AMaterno, dto.IdCarrera });

        if (rows == 0) return ApiResponse<string>.Error("Alumno no encontrado");

        return ApiResponse<string>.Ok("Alumno Actualizado"); 
    }

    public async Task<ApiResponse<int>> Eliminar(int idAlumno)
    {
        using var connection = _db.CreateConnection();
        var sql = @"DELETE FROM ALUMNO WHERE IdAlumno = @IdAlumno";
        var filasAfectadas = await connection.ExecuteAsync(sql, new { IdAlumno = idAlumno });
        if (filasAfectadas == 0)
            return ApiResponse<int>.Error($"No se encontró el alumno con Id {idAlumno}");

        return ApiResponse<int>.Ok(idAlumno, "Alumno eliminado");
    }
 
    private static async Task<bool> ExisteCarrera(System.Data.IDbConnection connection, byte idCarrera)
    {
        var existe = await connection.QueryFirstOrDefaultAsync<byte?>
        ("SELECT IdCarrera FROM CARRERA WHERE IdCarrera = @IdCarrera",
        new { IdCarrera = idCarrera });
        return existe != null;
    }
}