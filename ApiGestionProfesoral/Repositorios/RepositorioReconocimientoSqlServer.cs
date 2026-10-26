using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioReconocimientoSqlServer : IReconocimientoRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioReconocimientoSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<Reconocimiento>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, tipo, fecha, institucion, nombre, ambito, docente, activo
            FROM reconocimiento
            WHERE activo = 1
            ORDER BY id;
            """;

        var lista = new List<Reconocimiento>();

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

    public async Task<Reconocimiento?> ObtenerPorIdAsync(int id)
    {
        const string sql = """
            SELECT id, tipo, fecha, institucion, nombre, ambito, docente, activo
            FROM reconocimiento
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

    public async Task<int> CrearAsync(ReconocimientoCrear peticion)
    {
        const string sql = """
            INSERT INTO reconocimiento
                (tipo, fecha, institucion, nombre, ambito, docente, activo)
            OUTPUT INSERTED.id
            VALUES
                (@tipo, @fecha, @institucion, @nombre, @ambito, @docente, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@fecha", SqlDbType.Date).Value = DateTime.Parse(peticion.Fecha);
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 45).Value = peticion.Nombre;
        comando.Parameters.Add("@ambito", SqlDbType.VarChar, 45).Value = peticion.Ambito;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;

        var nuevoId = (int)(await comando.ExecuteScalarAsync())!;
        return nuevoId;
    }

    public async Task<bool> ReemplazarAsync(int id, ReconocimientoReemplazo peticion)
    {
        const string sql = """
            UPDATE reconocimiento
            SET tipo = @tipo,
                fecha = @fecha,
                institucion = @institucion,
                nombre = @nombre,
                ambito = @ambito,
                docente = @docente
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@fecha", SqlDbType.Date).Value = DateTime.Parse(peticion.Fecha);
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 45).Value = peticion.Nombre;
        comando.Parameters.Add("@ambito", SqlDbType.VarChar, 45).Value = peticion.Ambito;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int id, ReconocimientoActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (peticion.Tipo is not null)
        {
            campos.Add("tipo = @tipo");
            comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        }

        if (peticion.Fecha is not null)
        {
            campos.Add("fecha = @fecha");
            comando.Parameters.Add("@fecha", SqlDbType.Date).Value = DateTime.Parse(peticion.Fecha);
        }

        if (peticion.Institucion is not null)
        {
            campos.Add("institucion = @institucion");
            comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        }

        if (peticion.Nombre is not null)
        {
            campos.Add("nombre = @nombre");
            comando.Parameters.Add("@nombre", SqlDbType.VarChar, 45).Value = peticion.Nombre;
        }

        if (peticion.Ambito is not null)
        {
            campos.Add("ambito = @ambito");
            comando.Parameters.Add("@ambito", SqlDbType.VarChar, 45).Value = peticion.Ambito;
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
            UPDATE reconocimiento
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
            UPDATE reconocimiento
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

    private static Reconocimiento Mapear(SqlDataReader lector)
    {
        return new Reconocimiento
        {
            Id = lector.GetInt32(lector.GetOrdinal("id")),
            Tipo = lector.GetString(lector.GetOrdinal("tipo")),
            Fecha = lector.GetDateTime(lector.GetOrdinal("fecha")).ToString("yyyy-MM-dd"),
            Institucion = lector.GetString(lector.GetOrdinal("institucion")),
            Nombre = lector.GetString(lector.GetOrdinal("nombre")),
            Ambito = lector.GetString(lector.GetOrdinal("ambito")),
            Docente = lector.GetInt32(lector.GetOrdinal("docente")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
