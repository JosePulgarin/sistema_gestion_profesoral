using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioEstudioAcSqlServer : IEstudioAcRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioEstudioAcSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<EstudioAc>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT estudio, area_conocimiento, activo
            FROM estudio_ac
            WHERE activo = 1
            ORDER BY estudio, area_conocimiento;
            """;

        var lista = new List<EstudioAc>();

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

    public async Task<EstudioAc?> ObtenerPorClaveAsync(int estudio, string areaConocimiento)
    {
        const string sql = """
            SELECT estudio, area_conocimiento, activo
            FROM estudio_ac
            WHERE estudio = @estudio
              AND area_conocimiento = @area_conocimiento
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudio", SqlDbType.Int).Value = estudio;
        comando.Parameters.Add("@area_conocimiento", SqlDbType.VarChar, 10).Value = areaConocimiento;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return Mapear(lector);
    }

    public async Task CrearAsync(EstudioAcCrear peticion)
    {
        const string sql = """
            INSERT INTO estudio_ac
                (estudio, area_conocimiento, activo)
            VALUES
                (@estudio, @area_conocimiento, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudio", SqlDbType.Int).Value = peticion.Estudio!.Value;
        comando.Parameters.Add("@area_conocimiento", SqlDbType.VarChar, 10).Value = peticion.AreaConocimiento;

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> EliminarLogicoAsync(int estudio, string areaConocimiento)
    {
        const string sql = """
            UPDATE estudio_ac
            SET activo = 0
            WHERE estudio = @estudio
              AND area_conocimiento = @area_conocimiento
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@estudio", SqlDbType.Int).Value = estudio;
        comando.Parameters.Add("@area_conocimiento", SqlDbType.VarChar, 10).Value = areaConocimiento;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    private static EstudioAc Mapear(SqlDataReader lector)
    {
        return new EstudioAc
        {
            Estudio = lector.GetInt32(lector.GetOrdinal("estudio")),
            AreaConocimiento = lector.GetString(lector.GetOrdinal("area_conocimiento")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
