using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioEvaluacionDocenteSqlServer : IEvaluacionDocenteRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioEvaluacionDocenteSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<EvaluacionDocente>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, calificacion, semestre, docente, activo
            FROM evaluacion_docente
            WHERE activo = 1
            ORDER BY id;
            """;

        var lista = new List<EvaluacionDocente>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            lista.Add(Mapear(lector));
        }

        return lista;
    }

    public async Task<EvaluacionDocente?> ObtenerPorIdAsync(int id)
    {
        const string sql = """
            SELECT id, calificacion, semestre, docente, activo
            FROM evaluacion_docente
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return Mapear(lector);
    }

    public async Task<int> CrearAsync(EvaluacionDocenteCrear peticion)
    {
        const string sql = """
            INSERT INTO evaluacion_docente
                (calificacion, semestre, docente, activo)
            OUTPUT INSERTED.id
            VALUES
                (@calificacion, @semestre, @docente, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@calificacion", SqlDbType.Real).Value = peticion.Calificacion!.Value;
        comando.Parameters.Add("@semestre", SqlDbType.VarChar, 45).Value = peticion.Semestre;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;

        var nuevoId = (int)(await comando.ExecuteScalarAsync())!;
        return nuevoId;
    }

    public async Task<bool> ReemplazarAsync(int id, EvaluacionDocenteReemplazo peticion)
    {
        const string sql = """
            UPDATE evaluacion_docente
            SET calificacion = @calificacion,
                semestre = @semestre,
                docente = @docente
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@calificacion", SqlDbType.Real).Value = peticion.Calificacion!.Value;
        comando.Parameters.Add("@semestre", SqlDbType.VarChar, 45).Value = peticion.Semestre;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int id, EvaluacionDocenteActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (peticion.Calificacion.HasValue)
        {
            campos.Add("calificacion = @calificacion");
            comando.Parameters.Add("@calificacion", SqlDbType.Real).Value = peticion.Calificacion.Value;
        }

        if (peticion.Semestre is not null)
        {
            campos.Add("semestre = @semestre");
            comando.Parameters.Add("@semestre", SqlDbType.VarChar, 45).Value = peticion.Semestre;
        }

        if (peticion.Docente.HasValue)
        {
            campos.Add("docente = @docente");
            comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente.Value;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE evaluacion_docente
            SET {string.Join(", ", campos)}
            WHERE id = @id
              AND activo = 1;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int id)
    {
        const string sql = """
            UPDATE evaluacion_docente
            SET activo = 0
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    private static EvaluacionDocente Mapear(SqlDataReader lector)
    {
        return new EvaluacionDocente
        {
            Id = lector.GetInt32(lector.GetOrdinal("id")),
            Calificacion = lector.GetFloat(lector.GetOrdinal("calificacion")),
            Semestre = lector.GetString(lector.GetOrdinal("semestre")),
            Docente = lector.GetInt32(lector.GetOrdinal("docente")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
