using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioTerminoClaveSqlServer
    : ITerminoClaveRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioTerminoClaveSqlServer(
        string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }

    public async Task<List<TerminoClave>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT termino, termino_ingles, activo
            FROM termino_clave
            WHERE activo = 1
            ORDER BY termino;
            """;

        var terminos = new List<TerminoClave>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            terminos.Add(new TerminoClave
            {
                Termino = lector.GetString(0),
                TerminoIngles = lector.IsDBNull(1)
                    ? null
                    : lector.GetString(1),
                Activo = lector.GetBoolean(2)
            });
        }

        return terminos;
    }

    public async Task<TerminoClave?> ObtenerPorTerminoAsync(
        string termino)
    {
        const string sql = """
            SELECT termino, termino_ingles, activo
            FROM termino_clave
            WHERE termino = @termino
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@termino",
            SqlDbType.VarChar,
            30).Value = termino;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return new TerminoClave
        {
            Termino = lector.GetString(0),
            TerminoIngles = lector.IsDBNull(1)
                ? null
                : lector.GetString(1),
            Activo = lector.GetBoolean(2)
        };
    }

    public async Task<bool> CrearAsync(
        TerminoClaveCrear peticion)
    {
        const string sql = """
            INSERT INTO termino_clave
                (termino, termino_ingles, activo)
            VALUES
                (@termino, @terminoIngles, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@termino",
            SqlDbType.VarChar,
            30).Value = peticion.Termino;

        comando.Parameters.Add(
            "@terminoIngles",
            SqlDbType.VarChar,
            30).Value = (object?)peticion.TerminoIngles
                ?? DBNull.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ReemplazarAsync(
        string termino,
        TerminoClaveReemplazo peticion)
    {
        const string sql = """
            UPDATE termino_clave
            SET termino_ingles = @terminoIngles
            WHERE termino = @termino
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@termino",
            SqlDbType.VarChar,
            30).Value = termino;

        comando.Parameters.Add(
            "@terminoIngles",
            SqlDbType.VarChar,
            30).Value = (object?)peticion.TerminoIngles
                ?? DBNull.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(
        string termino,
        TerminoClaveActualizar peticion)
    {
        const string sql = """
            UPDATE termino_clave
            SET termino_ingles = @terminoIngles
            WHERE termino = @termino
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@termino",
            SqlDbType.VarChar,
            30).Value = termino;

        comando.Parameters.Add(
            "@terminoIngles",
            SqlDbType.VarChar,
            30).Value = (object?)peticion.TerminoIngles
                ?? DBNull.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(string termino)
    {
        const string sql = """
            UPDATE termino_clave
            SET activo = 0
            WHERE termino = @termino
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@termino",
            SqlDbType.VarChar,
            30).Value = termino;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }
}