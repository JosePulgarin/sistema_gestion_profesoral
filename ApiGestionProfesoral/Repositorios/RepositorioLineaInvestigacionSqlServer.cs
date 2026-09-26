using ApiGestionProfesoral.Modelos;
<<<<<<< HEAD
=======
using ApiGestionProfesoral.Peticiones;
>>>>>>> main
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

<<<<<<< HEAD
public class RepositorioLineaInvestigacionSqlServer : ILineaInvestigacionRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioLineaInvestigacionSqlServer(string cadenaConexion)
=======
public sealed class RepositorioLineaInvestigacionSqlServer
    : ILineaInvestigacionRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioLineaInvestigacionSqlServer(
        string cadenaConexion)
>>>>>>> main
    {
        _cadenaConexion = cadenaConexion;
    }

<<<<<<< HEAD
    private SqlConnection CrearConexion() => new(_cadenaConexion);

    public async Task<List<LineaInvestigacion>> ObtenerTodosAsync(int limite)
    {
        const string sql = @"SELECT TOP (@limite) id, nombre, descripcion, activo
                             FROM linea_investigacion
                             WHERE activo = 1
                             ORDER BY id";
=======
    private SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }

    public async Task<IReadOnlyList<LineaInvestigacion>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, nombre, descripcion, activo
            FROM linea_investigacion
            WHERE activo = 1
            ORDER BY id;
            """;
>>>>>>> main

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

<<<<<<< HEAD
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
=======
        var resultados = new List<LineaInvestigacion>();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            resultados.Add(new LineaInvestigacion
            {
                Id = lector.GetInt32(0),
                Nombre = lector.GetString(1),
                Descripcion = lector.GetString(2),
>>>>>>> main
                Activo = lector.GetBoolean(3)
            });
        }

<<<<<<< HEAD
        return lineas;
=======
        return resultados;
>>>>>>> main
    }

    public async Task<LineaInvestigacion?> ObtenerPorIdAsync(int id)
    {
<<<<<<< HEAD
        const string sql = @"SELECT id, nombre, descripcion, activo
                             FROM linea_investigacion
                             WHERE id = @id AND activo = 1";
=======
        const string sql = """
            SELECT id, nombre, descripcion, activo
            FROM linea_investigacion
            WHERE id = @id
              AND activo = 1;
            """;
>>>>>>> main

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
<<<<<<< HEAD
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
=======
        comando.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = id;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return new LineaInvestigacion
        {
            Id = lector.GetInt32(0),
            Nombre = lector.GetString(1),
            Descripcion = lector.GetString(2),
            Activo = lector.GetBoolean(3)
        };
    }

    public async Task<int> CrearAsync(LineaInvestigacionCrear peticion)
    {
        const string sql = """
            INSERT INTO linea_investigacion
                (nombre, descripcion, activo)
            OUTPUT INSERTED.id
            VALUES
                (@nombre, @descripcion, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@nombre", System.Data.SqlDbType.VarChar, 45)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@descripcion", System.Data.SqlDbType.VarChar, 256)
            .Value = peticion.Descripcion;

        var resultado = await comando.ExecuteScalarAsync();

        return Convert.ToInt32(resultado);
    }

    public async Task<bool> ReemplazarAsync(
        int id,
        LineaInvestigacionReemplazo peticion)
    {
        const string sql = """
            UPDATE linea_investigacion
            SET nombre = @nombre,
                descripcion = @descripcion
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@id", System.Data.SqlDbType.Int)
            .Value = id;

        comando.Parameters.Add("@nombre", System.Data.SqlDbType.VarChar, 45)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@descripcion", System.Data.SqlDbType.VarChar, 256)
            .Value = peticion.Descripcion;

        var filas = await comando.ExecuteNonQueryAsync();

        return filas > 0;
    }

    public async Task<bool> ActualizarAsync(
        int id,
        LineaInvestigacionActualizar peticion)
    {
        var campos = new List<string>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = conexion.CreateCommand();

        comando.Parameters.Add("@id", System.Data.SqlDbType.Int)
            .Value = id;

        if (peticion.Nombre is not null)
        {
            campos.Add("nombre = @nombre");

            comando.Parameters.Add(
                "@nombre",
                System.Data.SqlDbType.VarChar,
                45).Value = peticion.Nombre;
        }

        if (peticion.Descripcion is not null)
        {
            campos.Add("descripcion = @descripcion");

            comando.Parameters.Add(
                "@descripcion",
                System.Data.SqlDbType.VarChar,
                256).Value = peticion.Descripcion;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE linea_investigacion
            SET {string.Join(", ", campos)}
            WHERE id = @id
              AND activo = 1;
            """;

        var filas = await comando.ExecuteNonQueryAsync();

        return filas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int id)
    {
        const string sql = """
            UPDATE linea_investigacion
            SET activo = 0
            WHERE id = @id
              AND activo = 1;
            """;
>>>>>>> main

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
<<<<<<< HEAD
        comando.Parameters.AddWithValue("@id", id);

        return await comando.ExecuteNonQueryAsync();
=======
        comando.Parameters.Add("@id", System.Data.SqlDbType.Int)
            .Value = id;

        var filas = await comando.ExecuteNonQueryAsync();

        return filas > 0;
>>>>>>> main
    }
}