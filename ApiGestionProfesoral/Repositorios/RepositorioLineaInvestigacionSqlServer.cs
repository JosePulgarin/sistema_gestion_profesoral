using ApiGestionProfesoral.Modelos;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioLineaInvestigacionSqlServer : ILineaInvestigacionRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioLineaInvestigacionSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new(_cadenaConexion);

    public async Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite)
    {
        const string sql = @"SELECT TOP (@limite) id, nombre, descripcion, activo
                             FROM linea_investigacion
                             WHERE activo = 1
                             ORDER BY id";

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@limite", limite);

        await using var lector = await comando.ExecuteReaderAsync();
        var lineas = new List<LineaInvestigacion>();

        while (await lector.ReadAsync())
        {
            lineas.Add(new LineaInvestigacion
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Descripcion = lector.IsDBNull(2) ? string.Empty : lector.GetString(2),
                Activo = lector.GetBoolean(3)
            });
        }

        return lineas;
    }

    public async Task<LineaInvestigacion?> ObtenerPorIdAsync(int id)
    {
        const string sql = @"SELECT id, nombre, descripcion, activo
                             FROM linea_investigacion
                             WHERE id = @id AND activo = 1";

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        await using var lector = await comando.ExecuteReaderAsync();

        if (await lector.ReadAsync())
        {
            return new LineaInvestigacion
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Descripcion = lector.IsDBNull(2) ? string.Empty : lector.GetString(2),
                Activo = lector.GetBoolean(3)
            };
        }

        return null;
    }

    public async Task<int> CrearAsync(LineaInvestigacion linea)
    {
        const string sql = @"INSERT INTO linea_investigacion (nombre, descripcion, activo)
                             VALUES (@Nombre, @Descripcion, @Activo);
                             SELECT CAST(SCOPE_IDENTITY() AS INT);";

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@Nombre", linea.Nombre);
        comando.Parameters.AddWithValue("@Descripcion", linea.Descripcion);
        comando.Parameters.AddWithValue("@Activo", linea.Activo);

        var id = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(id);
    }

    public async Task<int> ActualizarAsync(int id, Dictionary<string, object> datos)
    {
        var asignaciones = string.Join(", ", datos.Keys.Select(c => $"{c} = @{c}"));
        var sql = $"UPDATE linea_investigacion SET {asignaciones} WHERE id = @id_clave";

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id_clave", id);

        foreach (var dato in datos)
        {
            comando.Parameters.AddWithValue($"@{dato.Key}", dato.Value);
        }

        return await comando.ExecuteNonQueryAsync();
    }

    public async Task<int> EliminarAsync(int id)
    {
        const string sql = @"UPDATE linea_investigacion SET activo = 0 WHERE id = @id AND activo = 1";

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddWithValue("@id", id);

        return await comando.ExecuteNonQueryAsync();
    }
}