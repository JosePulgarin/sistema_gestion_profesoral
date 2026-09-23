using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioAreaConocimientoSqlServer
    : IAreaConocimientoRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioAreaConocimientoSqlServer(
        string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }

    public async Task<List<AreaConocimiento>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, gran_area, area, disciplina, activo
            FROM area_conocimiento
            WHERE activo = 1
            ORDER BY id;
            """;

        var areas = new List<AreaConocimiento>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            areas.Add(new AreaConocimiento
            {
                Id = lector.GetString(0),
                GranArea = lector.GetString(1),
                Area = lector.GetString(2),
                Disciplina = lector.GetString(3),
                Activo = lector.GetBoolean(4)
            });
        }

        return areas;
    }

    public async Task<AreaConocimiento?> ObtenerPorIdAsync(
        string id)
    {
        const string sql = """
            SELECT id, gran_area, area, disciplina, activo
            FROM area_conocimiento
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@id",
            SqlDbType.VarChar,
            10).Value = id;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return new AreaConocimiento
        {
            Id = lector.GetString(0),
            GranArea = lector.GetString(1),
            Area = lector.GetString(2),
            Disciplina = lector.GetString(3),
            Activo = lector.GetBoolean(4)
        };
    }

    public async Task<bool> CrearAsync(
        AreaConocimientoCrear peticion)
    {
        const string sql = """
            INSERT INTO area_conocimiento
                (id, gran_area, area, disciplina, activo)
            VALUES
                (@id, @granArea, @area, @disciplina, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@id",
            SqlDbType.VarChar,
            10).Value = peticion.Id;

        comando.Parameters.Add(
            "@granArea",
            SqlDbType.VarChar,
            60).Value = peticion.GranArea;

        comando.Parameters.Add(
            "@area",
            SqlDbType.VarChar,
            60).Value = peticion.Area;

        comando.Parameters.Add(
            "@disciplina",
            SqlDbType.VarChar,
            200).Value = peticion.Disciplina;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ReemplazarAsync(
        string id,
        AreaConocimientoReemplazo peticion)
    {
        const string sql = """
            UPDATE area_conocimiento
            SET gran_area = @granArea,
                area = @area,
                disciplina = @disciplina
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@id",
            SqlDbType.VarChar,
            10).Value = id;

        comando.Parameters.Add(
            "@granArea",
            SqlDbType.VarChar,
            60).Value = peticion.GranArea;

        comando.Parameters.Add(
            "@area",
            SqlDbType.VarChar,
            60).Value = peticion.Area;

        comando.Parameters.Add(
            "@disciplina",
            SqlDbType.VarChar,
            200).Value = peticion.Disciplina;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(
        string id,
        AreaConocimientoActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = conexion.CreateCommand();

        comando.Parameters.Add(
            "@id",
            SqlDbType.VarChar,
            10).Value = id;

        if (peticion.GranArea is not null)
        {
            campos.Add("gran_area = @granArea");

            comando.Parameters.Add(
                "@granArea",
                SqlDbType.VarChar,
                60).Value = peticion.GranArea;
        }

        if (peticion.Area is not null)
        {
            campos.Add("area = @area");

            comando.Parameters.Add(
                "@area",
                SqlDbType.VarChar,
                60).Value = peticion.Area;
        }

        if (peticion.Disciplina is not null)
        {
            campos.Add("disciplina = @disciplina");

            comando.Parameters.Add(
                "@disciplina",
                SqlDbType.VarChar,
                200).Value = peticion.Disciplina;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE area_conocimiento
            SET {string.Join(", ", campos)}
            WHERE id = @id
              AND activo = 1;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(string id)
    {
        const string sql = """
            UPDATE area_conocimiento
            SET activo = 0
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add(
            "@id",
            SqlDbType.VarChar,
            10).Value = id;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }
}