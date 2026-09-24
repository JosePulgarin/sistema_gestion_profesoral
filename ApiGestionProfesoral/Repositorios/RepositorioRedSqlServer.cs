using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioRedSqlServer : IRedRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioRedSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }

    public async Task<List<Red>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT idr, nombre, url, pais, activo
            FROM red
            WHERE activo = 1
            ORDER BY idr;
            """;

        var redes = new List<Red>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            redes.Add(new Red
            {
                Idr = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Url = lector.GetString(2),
                Pais = lector.GetString(3),
                Activo = lector.GetBoolean(4)
            });
        }

        return redes;
    }

    public async Task<Red?> ObtenerPorIdrAsync(int idr)
    {
        const string sql = """
            SELECT idr, nombre, url, pais, activo
            FROM red
            WHERE idr = @idr
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@idr", SqlDbType.Int).Value = idr;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return new Red
        {
            Idr = lector.GetInt32(0),
            Nombre = lector.GetString(1),
            Url = lector.GetString(2),
            Pais = lector.GetString(3),
            Activo = lector.GetBoolean(4)
        };
    }

    public async Task<bool> CrearAsync(RedCrear peticion)
    {
        const string sql = """
            INSERT INTO red (idr, nombre, url, pais, activo)
            VALUES (@idr, @nombre, @url, @pais, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@idr", SqlDbType.Int)
            .Value = peticion.Idr!.Value;

        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 45)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@url", SqlDbType.VarChar, 45)
            .Value = peticion.Url;

        comando.Parameters.Add("@pais", SqlDbType.VarChar, 45)
            .Value = peticion.Pais;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ReemplazarAsync(
        int idr,
        RedReemplazo peticion)
    {
        const string sql = """
            UPDATE red
            SET nombre = @nombre,
                url = @url,
                pais = @pais
            WHERE idr = @idr
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@idr", SqlDbType.Int).Value = idr;

        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 45)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@url", SqlDbType.VarChar, 45)
            .Value = peticion.Url;

        comando.Parameters.Add("@pais", SqlDbType.VarChar, 45)
            .Value = peticion.Pais;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(
        int idr,
        RedActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = conexion.CreateCommand();

        comando.Parameters.Add("@idr", SqlDbType.Int).Value = idr;

        if (peticion.Nombre is not null)
        {
            campos.Add("nombre = @nombre");

            comando.Parameters.Add("@nombre", SqlDbType.VarChar, 45)
                .Value = peticion.Nombre;
        }

        if (peticion.Url is not null)
        {
            campos.Add("url = @url");

            comando.Parameters.Add("@url", SqlDbType.VarChar, 45)
                .Value = peticion.Url;
        }

        if (peticion.Pais is not null)
        {
            campos.Add("pais = @pais");

            comando.Parameters.Add("@pais", SqlDbType.VarChar, 45)
                .Value = peticion.Pais;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE red
            SET {string.Join(", ", campos)}
            WHERE idr = @idr
              AND activo = 1;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int idr)
    {
        const string sql = """
            UPDATE red
            SET activo = 0
            WHERE idr = @idr
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@idr", SqlDbType.Int).Value = idr;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }
}