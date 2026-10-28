using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioRedDocenteSqlServer : IRedDocenteRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioRedDocenteSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<RedDocente>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT red, docente, fecha_inicio, fecha_fin, act_destacadas, activo
            FROM red_docente
            WHERE activo = 1
            ORDER BY red, docente;
            """;

        var lista = new List<RedDocente>();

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

    public async Task<RedDocente?> ObtenerPorClaveAsync(int red, int docente)
    {
        const string sql = """
            SELECT red, docente, fecha_inicio, fecha_fin, act_destacadas, activo
            FROM red_docente
            WHERE red = @red
              AND docente = @docente
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@red", SqlDbType.Int).Value = red;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return Mapear(lector);
    }

    public async Task CrearAsync(RedDocenteCrear peticion)
    {
        const string sql = """
            INSERT INTO red_docente
                (red, docente, fecha_inicio, fecha_fin, act_destacadas, activo)
            VALUES
                (@red, @docente, @fecha_inicio, @fecha_fin, @act_destacadas, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@red", SqlDbType.Int).Value = peticion.Red!.Value;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;
        comando.Parameters.Add("@fecha_inicio", SqlDbType.Date).Value = peticion.FechaInicio!.Value.ToDateTime(TimeOnly.MinValue);
        if (string.IsNullOrWhiteSpace(peticion.FechaFin))
        {
            comando.Parameters.Add("@fecha_fin", SqlDbType.VarChar, 45).Value = DBNull.Value;
        }
        else
        {
            comando.Parameters.Add("@fecha_fin", SqlDbType.VarChar, 45).Value = peticion.FechaFin;
        }
        comando.Parameters.Add("@act_destacadas", SqlDbType.VarChar, -1).Value = peticion.ActDestacadas;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> ActualizarAsync(int red, int docente, RedDocenteActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@red", SqlDbType.Int).Value = red;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;

        if (peticion.FechaInicio.HasValue)
        {
            campos.Add("fecha_inicio = @fecha_inicio");
            comando.Parameters.Add("@fecha_inicio", SqlDbType.Date).Value = peticion.FechaInicio.Value.ToDateTime(TimeOnly.MinValue);
        }

        if (peticion.FechaFin is not null)
        {
            campos.Add("fecha_fin = @fecha_fin");
            comando.Parameters.Add("@fecha_fin", SqlDbType.VarChar, 45).Value = string.IsNullOrWhiteSpace(peticion.FechaFin) ? DBNull.Value : peticion.FechaFin;
        }

        if (peticion.ActDestacadas is not null)
        {
            campos.Add("act_destacadas = @act_destacadas");
            comando.Parameters.Add("@act_destacadas", SqlDbType.VarChar, -1).Value = peticion.ActDestacadas;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE red_docente
            SET {string.Join(", ", campos)}
            WHERE red = @red
              AND docente = @docente
              AND activo = 1;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int red, int docente)
    {
        const string sql = """
            UPDATE red_docente
            SET activo = 0
            WHERE red = @red
              AND docente = @docente
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@red", SqlDbType.Int).Value = red;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    private static RedDocente Mapear(SqlDataReader lector)
    {
        return new RedDocente
        {
            Red = lector.GetInt32(lector.GetOrdinal("red")),
            Docente = lector.GetInt32(lector.GetOrdinal("docente")),
            FechaInicio = DateOnly.FromDateTime(lector.GetDateTime(lector.GetOrdinal("fecha_inicio"))),
            FechaFin = lector.IsDBNull(lector.GetOrdinal("fecha_fin")) ? null : lector.GetString(lector.GetOrdinal("fecha_fin")),
            ActDestacadas = lector.GetString(lector.GetOrdinal("act_destacadas")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
