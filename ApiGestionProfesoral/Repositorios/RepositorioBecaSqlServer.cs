using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioBecaSqlServer : IBecaRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioBecaSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<Beca>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT estudios, tipo, institucion, fecha_inicio, fecha_fin, activo
            FROM beca
            WHERE activo = 1
            ORDER BY estudios;
            """;

        var lista = new List<Beca>();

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

    public async Task<Beca?> ObtenerPorIdAsync(int estudios)
    {
        const string sql = """
            SELECT estudios, tipo, institucion, fecha_inicio, fecha_fin, activo
            FROM beca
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

    public async Task CrearAsync(BecaCrear peticion)
    {
        const string sql = """
            INSERT INTO beca
                (estudios, tipo, institucion, fecha_inicio, fecha_fin, activo)
            VALUES
                (@estudios, @tipo, @institucion, @fecha_inicio, @fecha_fin, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = peticion.Estudios!.Value;
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 80).Value = peticion.Institucion;
        comando.Parameters.Add("@fecha_inicio", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaInicio);

        if (peticion.FechaFin is not null)
        {
            comando.Parameters.Add("@fecha_fin", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaFin);
        }
        else
        {
            comando.Parameters.Add("@fecha_fin", SqlDbType.Date).Value = DBNull.Value;
        }

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> ReemplazarAsync(int estudios, BecaReemplazo peticion)
    {
        const string sql = """
            UPDATE beca
            SET tipo = @tipo,
                institucion = @institucion,
                fecha_inicio = @fecha_inicio,
                fecha_fin = @fecha_fin
            WHERE estudios = @estudios
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = estudios;
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@institucion", SqlDbType.VarChar, 80).Value = peticion.Institucion;
        comando.Parameters.Add("@fecha_inicio", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaInicio);

        if (peticion.FechaFin is not null)
        {
            comando.Parameters.Add("@fecha_fin", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaFin);
        }
        else
        {
            comando.Parameters.Add("@fecha_fin", SqlDbType.Date).Value = DBNull.Value;
        }

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int estudios, BecaActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@estudios", SqlDbType.Int).Value = estudios;

        if (peticion.Tipo is not null)
        {
            campos.Add("tipo = @tipo");
            comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        }

        if (peticion.Institucion is not null)
        {
            campos.Add("institucion = @institucion");
            comando.Parameters.Add("@institucion", SqlDbType.VarChar, 80).Value = peticion.Institucion;
        }

        if (peticion.FechaInicio is not null)
        {
            campos.Add("fecha_inicio = @fecha_inicio");
            comando.Parameters.Add("@fecha_inicio", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaInicio);
        }

        if (peticion.FechaFin is not null)
        {
            campos.Add("fecha_fin = @fecha_fin");
            comando.Parameters.Add("@fecha_fin", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaFin);
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE beca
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
            UPDATE beca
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

    private static Beca Mapear(SqlDataReader lector)
    {
        return new Beca
        {
            Estudios = lector.GetInt32(lector.GetOrdinal("estudios")),
            Tipo = lector.GetString(lector.GetOrdinal("tipo")),
            Institucion = lector.GetString(lector.GetOrdinal("institucion")),
            FechaInicio = lector.GetDateTime(lector.GetOrdinal("fecha_inicio")).ToString("yyyy-MM-dd"),
            FechaFin = lector.IsDBNull(lector.GetOrdinal("fecha_fin"))
                ? null
                : lector.GetDateTime(lector.GetOrdinal("fecha_fin")).ToString("yyyy-MM-dd"),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
