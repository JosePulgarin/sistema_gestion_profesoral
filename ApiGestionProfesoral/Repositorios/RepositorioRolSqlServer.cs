using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioRolSqlServer : IRepositorioRol
{
    private readonly string _cadenaConexion;

    public RepositorioRolSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }

    public async Task<List<Rol>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, nombre, descripcion, activo, fecha_creacion
            FROM rol
            WHERE activo = 1
            ORDER BY id;
            """;

        var roles = new List<Rol>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            roles.Add(Mapear(lector));
        }

        return roles;
    }

    public async Task<Rol?> ObtenerPorIdAsync(int id)
    {
        const string sql = """
            SELECT id, nombre, descripcion, activo, fecha_creacion
            FROM rol
            WHERE id = @id;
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

    public async Task<int> CrearAsync(RolCrear peticion)
    {
        const string sql = """
            INSERT INTO rol (nombre, descripcion, activo)
            OUTPUT INSERTED.id
            VALUES (@nombre, @descripcion, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@descripcion", SqlDbType.VarChar, -1)
            .Value = (object?)peticion.Descripcion ?? DBNull.Value;

        var resultado = await comando.ExecuteScalarAsync();

        return Convert.ToInt32(resultado);
    }

    public async Task<bool> ReemplazarAsync(int id, RolReemplazo peticion)
    {
        const string sql = """
            UPDATE rol
            SET nombre = @nombre,
                descripcion = @descripcion
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@descripcion", SqlDbType.VarChar, -1)
            .Value = (object?)peticion.Descripcion ?? DBNull.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int id, RolActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = conexion.CreateCommand();

        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (peticion.Nombre is not null)
        {
            campos.Add("nombre = @nombre");

            comando.Parameters.Add("@nombre", SqlDbType.VarChar, 100)
                .Value = peticion.Nombre;
        }

        if (peticion.Descripcion is not null)
        {
            campos.Add("descripcion = @descripcion");

            comando.Parameters.Add("@descripcion", SqlDbType.VarChar, -1)
                .Value = peticion.Descripcion;
        }

        if (peticion.Activo.HasValue)
        {
            campos.Add("activo = @activo");

            comando.Parameters.Add("@activo", SqlDbType.Bit)
                .Value = peticion.Activo.Value;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE rol
            SET {string.Join(", ", campos)}
            WHERE id = @id;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int id)
    {
        const string sql = """
            UPDATE rol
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

    private static Rol Mapear(SqlDataReader lector)
    {
        return new Rol
        {
            Id = lector.GetInt32(0),
            Nombre = lector.GetString(1),
            Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2),
            Activo = lector.GetBoolean(3),
            FechaCreacion = lector.GetDateTime(4)
        };
    }
}
