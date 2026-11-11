using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioExperieciaSqlServer : IExperieciaRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioExperieciaSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<Experiecia>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo
            FROM experiecia
            WHERE activo = 1
            ORDER BY id;
            """;

        var lista = new List<Experiecia>();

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

    public async Task<Experiecia?> ObtenerPorIdAsync(int id)
    {
        const string sql = """
            SELECT id, nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo
            FROM experiecia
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

    public async Task<int> CrearAsync(ExperieciaCrear peticion)
    {
        const string sql = """
            INSERT INTO experiecia
                (nombre_cargo, institucion, tipo, fecha_inicio, fecha_fin, docente, activo)
            OUTPUT INSERTED.id
            VALUES
                (@nombreCargo, @institucion, @tipo, @fechaInicio, @fechaFin, @docente, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@nombreCargo", SqlDbType.VarChar, 45).Value = peticion.NombreCargo;
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@fechaInicio", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaInicio);
        comando.Parameters.Add("@fechaFin", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(peticion.FechaFin) ? DBNull.Value : DateTime.Parse(peticion.FechaFin);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;

        var nuevoId = (int)(await comando.ExecuteScalarAsync())!;
        return nuevoId;
    }

    public async Task<bool> ReemplazarAsync(int id, ExperieciaReemplazo peticion)
    {
        const string sql = """
            UPDATE experiecia
            SET nombre_cargo = @nombreCargo,
                institucion = @institucion,
                tipo = @tipo,
                fecha_inicio = @fechaInicio,
                fecha_fin = @fechaFin,
                docente = @docente
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@nombreCargo", SqlDbType.VarChar, 45).Value = peticion.NombreCargo;
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 45).Value = peticion.Institucion;
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@fechaInicio", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaInicio);
        comando.Parameters.Add("@fechaFin", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(peticion.FechaFin) ? DBNull.Value : DateTime.Parse(peticion.FechaFin);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int id, ExperieciaActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (peticion.NombreCargo is not null)
        {
            campos.Add("nombre_cargo = @nombreCargo");
            comando.Parameters.Add("@nombreCargo", SqlDbType.VarChar, 45).Value = peticion.NombreCargo;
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

        if (peticion.FechaInicio is not null)
        {
            campos.Add("fecha_inicio = @fechaInicio");
            comando.Parameters.Add("@fechaInicio", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaInicio);
        }

        if (peticion.FechaFin is not null)
        {
            campos.Add("fecha_fin = @fechaFin");
            comando.Parameters.Add("@fechaFin", SqlDbType.Date).Value = string.IsNullOrWhiteSpace(peticion.FechaFin) ? DBNull.Value : DateTime.Parse(peticion.FechaFin);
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
            UPDATE experiecia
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
            UPDATE experiecia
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

    private static Experiecia Mapear(SqlDataReader lector)
    {
        return new Experiecia
        {
            Id = lector.GetInt32(lector.GetOrdinal("id")),
            NombreCargo = lector.GetString(lector.GetOrdinal("nombre_cargo")),
            Institucion = lector.GetString(lector.GetOrdinal("institucion")),
            Tipo = lector.GetString(lector.GetOrdinal("tipo")),
            FechaInicio = lector.GetDateTime(lector.GetOrdinal("fecha_inicio")).ToString("yyyy-MM-dd"),
            FechaFin = lector.IsDBNull(lector.GetOrdinal("fecha_fin")) ? null : lector.GetDateTime(lector.GetOrdinal("fecha_fin")).ToString("yyyy-MM-dd"),
            Docente = lector.GetInt32(lector.GetOrdinal("docente")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
