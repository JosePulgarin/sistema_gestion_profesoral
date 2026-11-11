using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioEstudiosRealizadosSqlServer : IEstudiosRealizadosRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioEstudiosRealizadosSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<EstudiosRealizados>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, titulo, universidad, fecha, tipo, ciudad,
                   docente, ins_acreditada, metodologia, perfil_egresado, pais, activo
            FROM estudios_realizados
            WHERE activo = 1
            ORDER BY id;
            """;

        var lista = new List<EstudiosRealizados>();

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

    public async Task<EstudiosRealizados?> ObtenerPorIdAsync(int id)
    {
        const string sql = """
            SELECT id, titulo, universidad, fecha, tipo, ciudad,
                   docente, ins_acreditada, metodologia, perfil_egresado, pais, activo
            FROM estudios_realizados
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

    public async Task CrearAsync(EstudiosRealizadosCrear peticion)
    {
        const string sql = """
            INSERT INTO estudios_realizados
                (id, titulo, universidad, fecha, tipo, ciudad,
                 docente, ins_acreditada, metodologia, perfil_egresado, pais, activo)
            VALUES
                (@id, @titulo, @universidad, @fecha, @tipo, @ciudad,
                 @docente, @ins_acreditada, @metodologia, @perfil_egresado, @pais, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = peticion.Id!.Value;
        comando.Parameters.Add("@titulo", SqlDbType.VarChar, 45).Value = peticion.Titulo;
        comando.Parameters.Add("@universidad", SqlDbType.VarChar, 50).Value = peticion.Universidad;
        comando.Parameters.Add("@fecha", SqlDbType.Date).Value = DateTime.Parse(peticion.Fecha);
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@ciudad", SqlDbType.VarChar, 45).Value = peticion.Ciudad;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;
        comando.Parameters.Add("@ins_acreditada", SqlDbType.TinyInt).Value = peticion.InsAcreditada!.Value;
        comando.Parameters.Add("@metodologia", SqlDbType.VarChar, 45).Value = peticion.Metodologia;
        comando.Parameters.Add("@perfil_egresado", SqlDbType.VarChar, -1).Value = peticion.PerfilEgresado;
        comando.Parameters.Add("@pais", SqlDbType.VarChar, 45).Value = peticion.Pais;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> ReemplazarAsync(int id, EstudiosRealizadosReemplazo peticion)
    {
        const string sql = """
            UPDATE estudios_realizados
            SET titulo = @titulo,
                universidad = @universidad,
                fecha = @fecha,
                tipo = @tipo,
                ciudad = @ciudad,
                docente = @docente,
                ins_acreditada = @ins_acreditada,
                metodologia = @metodologia,
                perfil_egresado = @perfil_egresado,
                pais = @pais
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;
        comando.Parameters.Add("@titulo", SqlDbType.VarChar, 45).Value = peticion.Titulo;
        comando.Parameters.Add("@universidad", SqlDbType.VarChar, 50).Value = peticion.Universidad;
        comando.Parameters.Add("@fecha", SqlDbType.Date).Value = DateTime.Parse(peticion.Fecha);
        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        comando.Parameters.Add("@ciudad", SqlDbType.VarChar, 45).Value = peticion.Ciudad;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;
        comando.Parameters.Add("@ins_acreditada", SqlDbType.TinyInt).Value = peticion.InsAcreditada!.Value;
        comando.Parameters.Add("@metodologia", SqlDbType.VarChar, 45).Value = peticion.Metodologia;
        comando.Parameters.Add("@perfil_egresado", SqlDbType.VarChar, -1).Value = peticion.PerfilEgresado;
        comando.Parameters.Add("@pais", SqlDbType.VarChar, 45).Value = peticion.Pais;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int id, EstudiosRealizadosActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (peticion.Titulo is not null)
        {
            campos.Add("titulo = @titulo");
            comando.Parameters.Add("@titulo", SqlDbType.VarChar, 45).Value = peticion.Titulo;
        }

        if (peticion.Universidad is not null)
        {
            campos.Add("universidad = @universidad");
            comando.Parameters.Add("@universidad", SqlDbType.VarChar, 50).Value = peticion.Universidad;
        }

        if (peticion.Fecha is not null)
        {
            campos.Add("fecha = @fecha");
            comando.Parameters.Add("@fecha", SqlDbType.Date).Value = DateTime.Parse(peticion.Fecha);
        }

        if (peticion.Tipo is not null)
        {
            campos.Add("tipo = @tipo");
            comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45).Value = peticion.Tipo;
        }

        if (peticion.Ciudad is not null)
        {
            campos.Add("ciudad = @ciudad");
            comando.Parameters.Add("@ciudad", SqlDbType.VarChar, 45).Value = peticion.Ciudad;
        }

        if (peticion.Docente.HasValue)
        {
            campos.Add("docente = @docente");
            comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente.Value;
        }

        if (peticion.InsAcreditada.HasValue)
        {
            campos.Add("ins_acreditada = @ins_acreditada");
            comando.Parameters.Add("@ins_acreditada", SqlDbType.TinyInt).Value = peticion.InsAcreditada.Value;
        }

        if (peticion.Metodologia is not null)
        {
            campos.Add("metodologia = @metodologia");
            comando.Parameters.Add("@metodologia", SqlDbType.VarChar, 45).Value = peticion.Metodologia;
        }

        if (peticion.PerfilEgresado is not null)
        {
            campos.Add("perfil_egresado = @perfil_egresado");
            comando.Parameters.Add("@perfil_egresado", SqlDbType.VarChar, -1).Value = peticion.PerfilEgresado;
        }

        if (peticion.Pais is not null)
        {
            campos.Add("pais = @pais");
            comando.Parameters.Add("@pais", SqlDbType.VarChar, 45).Value = peticion.Pais;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE estudios_realizados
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
            UPDATE estudios_realizados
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

    private static EstudiosRealizados Mapear(SqlDataReader lector)
    {
        return new EstudiosRealizados
        {
            Id = lector.GetInt32(lector.GetOrdinal("id")),
            Titulo = lector.GetString(lector.GetOrdinal("titulo")),
            Universidad = lector.GetString(lector.GetOrdinal("universidad")),
            Fecha = lector.GetDateTime(lector.GetOrdinal("fecha")).ToString("yyyy-MM-dd"),
            Tipo = lector.GetString(lector.GetOrdinal("tipo")),
            Ciudad = lector.GetString(lector.GetOrdinal("ciudad")),
            Docente = lector.GetInt32(lector.GetOrdinal("docente")),
            InsAcreditada = lector.GetByte(lector.GetOrdinal("ins_acreditada")),
            Metodologia = lector.GetString(lector.GetOrdinal("metodologia")),
            PerfilEgresado = lector.GetString(lector.GetOrdinal("perfil_egresado")),
            Pais = lector.GetString(lector.GetOrdinal("pais")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
