using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioInteresesFuturosSqlServer : IInteresesFuturosRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioInteresesFuturosSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<InteresesFuturos>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT docente, termino_clave, activo
            FROM intereses_futuros
            WHERE activo = 1
            ORDER BY docente, termino_clave;
            """;

        var lista = new List<InteresesFuturos>();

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

    public async Task<InteresesFuturos?> ObtenerPorClaveAsync(int docente, string terminoClave)
    {
        const string sql = """
            SELECT docente, termino_clave, activo
            FROM intereses_futuros
            WHERE docente = @docente
              AND termino_clave = @termino_clave
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;
        comando.Parameters.Add("@termino_clave", SqlDbType.VarChar, 30).Value = terminoClave;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return Mapear(lector);
    }

    public async Task CrearAsync(InteresesFuturosCrear peticion)
    {
        const string sql = """
            INSERT INTO intereses_futuros
                (docente, termino_clave, activo)
            VALUES
                (@docente, @termino_clave, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;
        comando.Parameters.Add("@termino_clave", SqlDbType.VarChar, 30).Value = peticion.TerminoClave;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> EliminarLogicoAsync(int docente, string terminoClave)
    {
        const string sql = """
            UPDATE intereses_futuros
            SET activo = 0
            WHERE docente = @docente
              AND termino_clave = @termino_clave
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;
        comando.Parameters.Add("@termino_clave", SqlDbType.VarChar, 30).Value = terminoClave;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    private static InteresesFuturos Mapear(SqlDataReader lector)
    {
        return new InteresesFuturos
        {
            Docente = lector.GetInt32(lector.GetOrdinal("docente")),
            TerminoClave = lector.GetString(lector.GetOrdinal("termino_clave")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
