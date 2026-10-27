using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioApoyoProfesoralSqlServer : IApoyoProfesoralRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioApoyoProfesoralSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<ApoyoProfesoral>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT estudios, con_apoyo, institucion, tipo, activo
            FROM apoyo_profesoral
            WHERE activo = 1
            ORDER BY estudios;
            """;

        var lista = new List<ApoyoProfesoral>();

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

    public async Task<ApoyoProfesoral?> ObtenerPorIdAsync(int estudios)
    {
        const string sql = """
            SELECT estudios, con_apoyo, institucion, tipo, activo
            FROM apoyo_profesoral
            WHERE estudios = @estudios
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = estudios;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return Mapear(lector);
    }

    public async Task CrearAsync(ApoyoProfesoralCrear peticion)
    {
        const string sql = """
            INSERT INTO apoyo_profesoral
                (estudios, con_apoyo, institucion, tipo, activo)
            VALUES
                (@estudios, @con_apoyo, @institucion, @tipo, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = peticion.Estudios!.Value;
        comando.Parameters.Add("@con_apoyo", SqlDbType.TinyInt).Value = peticion.ConApoyo!.Value;
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> ReemplazarAsync(int estudios, ApoyoProfesoralReemplazo peticion)
    {
        const string sql = """
            UPDATE apoyo_profesoral
            SET con_apoyo = @con_apoyo,
                institucion = @institucion,
                tipo = @tipo
            WHERE estudios = @estudios
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = estudios;
        comando.Parameters.Add("@con_apoyo", SqlDbType.TinyInt).Value = peticion.ConApoyo!.Value;
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int estudios, ApoyoProfesoralActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = estudios;

        if (peticion.ConApoyo.HasValue)
        {
            campos.Add("con_apoyo = @con_apoyo");
            comando.Parameters.Add("@con_apoyo", SqlDbType.TinyInt).Value = peticion.ConApoyo.Value;
        }

        if (peticion.Institucion is not null)
        {
            campos.Add("institucion = @institucion");
            comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        }

        if (peticion.Tipo is not null)
        {
            campos.Add("tipo = @tipo");
            comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE apoyo_profesoral
            SET {string.Join(", ", campos)}
            WHERE estudios = @estudios
              AND activo = 1;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int estudios)
    {
        const string sql = """
            UPDATE apoyo_profesoral
            SET activo = 0
            WHERE estudios = @estudios
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = estudios;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    private static ApoyoProfesoral Mapear(SqlDataReader lector)
    {
        return new ApoyoProfesoral
        {
            Estudios = lector.GetInt32(lector.GetOrdinal("estudios")),
            ConApoyo = lector.GetByte(lector.GetOrdinal("con_apoyo")),
            Institucion = lector.GetString(lector.GetOrdinal("institucion")),
            Tipo = lector.GetString(lector.GetOrdinal("tipo")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
