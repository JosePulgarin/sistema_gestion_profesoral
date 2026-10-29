using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioDocenteDepartamentoSqlServer : IDocenteDepartamentoRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioDocenteDepartamentoSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<DocenteDepartamento>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT docente, departamento, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo
            FROM docente_departamento
            WHERE activo = 1
            ORDER BY docente, departamento;
            """;

        var lista = new List<DocenteDepartamento>();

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

    public async Task<DocenteDepartamento?> ObtenerPorClaveAsync(int docente, int departamento)
    {
        const string sql = """
            SELECT docente, departamento, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo
            FROM docente_departamento
            WHERE docente = @docente
              AND departamento = @departamento
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;
        comando.Parameters.Add("@departamento", SqlDbType.Int).Value = departamento;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return Mapear(lector);
    }

    public async Task CrearAsync(DocenteDepartamentoCrear peticion)
    {
        const string sql = """
            INSERT INTO docente_departamento
                (docente, departamento, dedicacion, modalidad, fecha_ingreso, fecha_salida, activo)
            VALUES
                (@docente, @departamento, @dedicacion, @modalidad, @fecha_ingreso, @fecha_salida, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = peticion.Docente!.Value;
        comando.Parameters.Add("@departamento", SqlDbType.Int).Value = peticion.Departamento!.Value;
        comando.Parameters.Add("@dedicacion", SqlDbType.VarChar, 15).Value = peticion.Dedicacion;
        comando.Parameters.Add("@modalidad", SqlDbType.VarChar, 45).Value = peticion.Modalidad;
        comando.Parameters.Add("@fecha_ingreso", SqlDbType.Date).Value = peticion.FechaIngreso!.Value.ToDateTime(TimeOnly.MinValue);
        if (peticion.FechaSalida.HasValue)
        {
            comando.Parameters.Add("@fecha_salida", SqlDbType.Date).Value = peticion.FechaSalida.Value.ToDateTime(TimeOnly.MinValue);
        }
        else
        {
            comando.Parameters.Add("@fecha_salida", SqlDbType.Date).Value = DBNull.Value;
        }

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<bool> ActualizarAsync(int docente, int departamento, DocenteDepartamentoActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;
        comando.Parameters.Add("@departamento", SqlDbType.Int).Value = departamento;

        if (peticion.Dedicacion is not null)
        {
            campos.Add("dedicacion = @dedicacion");
            comando.Parameters.Add("@dedicacion", SqlDbType.VarChar, 15).Value = peticion.Dedicacion;
        }

        if (peticion.Modalidad is not null)
        {
            campos.Add("modalidad = @modalidad");
            comando.Parameters.Add("@modalidad", SqlDbType.VarChar, 45).Value = peticion.Modalidad;
        }

        if (peticion.FechaIngreso.HasValue)
        {
            campos.Add("fecha_ingreso = @fecha_ingreso");
            comando.Parameters.Add("@fecha_ingreso", SqlDbType.Date).Value = peticion.FechaIngreso.Value.ToDateTime(TimeOnly.MinValue);
        }

        if (peticion.FechaSalida.HasValue)
        {
            campos.Add("fecha_salida = @fecha_salida");
            comando.Parameters.Add("@fecha_salida", SqlDbType.Date).Value = peticion.FechaSalida.Value.ToDateTime(TimeOnly.MinValue);
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE docente_departamento
            SET {string.Join(", ", campos)}
            WHERE docente = @docente
              AND departamento = @departamento
              AND activo = 1;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int docente, int departamento)
    {
        const string sql = """
            UPDATE docente_departamento
            SET activo = 0
            WHERE docente = @docente
              AND departamento = @departamento
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@docente", SqlDbType.Int).Value = docente;
        comando.Parameters.Add("@departamento", SqlDbType.Int).Value = departamento;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    private static DocenteDepartamento Mapear(SqlDataReader lector)
    {
        return new DocenteDepartamento
        {
            Docente = lector.GetInt32(lector.GetOrdinal("docente")),
            Departamento = lector.GetInt32(lector.GetOrdinal("departamento")),
            Dedicacion = lector.GetString(lector.GetOrdinal("dedicacion")),
            Modalidad = lector.GetString(lector.GetOrdinal("modalidad")),
            FechaIngreso = DateOnly.FromDateTime(lector.GetDateTime(lector.GetOrdinal("fecha_ingreso"))),
            FechaSalida = lector.IsDBNull(lector.GetOrdinal("fecha_salida")) ? null : DateOnly.FromDateTime(lector.GetDateTime(lector.GetOrdinal("fecha_salida"))),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
