using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioProgramaSqlServer : IProgramaRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioProgramaSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }

    public async Task<List<Programa>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT id, nombre, tipo, nivel, fecha_creacion,
                   fecha_cierre, numero_cohortes, cant_graduados,
                   fecha_actualizacion, ciudad, facultad, activo
            FROM programa
            WHERE activo = 1
            ORDER BY id;
            """;

        var programas = new List<Programa>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            programas.Add(MapearPrograma(lector));
        }

        return programas;
    }

    public async Task<Programa?> ObtenerPorIdAsync(int id)
    {
        const string sql = """
            SELECT id, nombre, tipo, nivel, fecha_creacion,
                   fecha_cierre, numero_cohortes, cant_graduados,
                   fecha_actualizacion, ciudad, facultad, activo
            FROM programa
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

        return MapearPrograma(lector);
    }

    public async Task<bool> CrearAsync(ProgramaCrear peticion)
    {
        const string sql = """
            INSERT INTO programa
                (id, nombre, tipo, nivel, fecha_creacion,
                 fecha_cierre, numero_cohortes, cant_graduados,
                 fecha_actualizacion, ciudad, facultad, activo)
            VALUES
                (@id, @nombre, @tipo, @nivel, @fechaCreacion,
                 @fechaCierre, @numeroCohortes, @cantGraduados,
                 @fechaActualizacion, @ciudad, @facultad, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = CrearComandoCrear(
            conexion,
            sql,
            peticion);

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ReemplazarAsync(
        int id,
        ProgramaReemplazo peticion)
    {
        const string sql = """
            UPDATE programa
            SET nombre = @nombre,
                tipo = @tipo,
                nivel = @nivel,
                fecha_creacion = @fechaCreacion,
                fecha_cierre = @fechaCierre,
                numero_cohortes = @numeroCohortes,
                cant_graduados = @cantGraduados,
                fecha_actualizacion = @fechaActualizacion,
                ciudad = @ciudad,
                facultad = @facultad
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        AgregarParametrosReemplazo(comando, peticion);

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(
        int id,
        ProgramaActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = conexion.CreateCommand();

        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (peticion.Nombre is not null)
        {
            campos.Add("nombre = @nombre");
            comando.Parameters.Add("@nombre", SqlDbType.VarChar, 150)
                .Value = peticion.Nombre;
        }

        if (peticion.Tipo is not null)
        {
            campos.Add("tipo = @tipo");
            comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45)
                .Value = peticion.Tipo;
        }

        if (peticion.Nivel is not null)
        {
            campos.Add("nivel = @nivel");
            comando.Parameters.Add("@nivel", SqlDbType.VarChar, 45)
                .Value = peticion.Nivel;
        }

        if (peticion.FechaCreacion is not null)
        {
            campos.Add("fecha_creacion = @fechaCreacion");
            comando.Parameters.Add("@fechaCreacion", SqlDbType.VarChar, 45)
                .Value = peticion.FechaCreacion;
        }

        if (peticion.FechaCierre is not null)
        {
            campos.Add("fecha_cierre = @fechaCierre");
            comando.Parameters.Add("@fechaCierre", SqlDbType.VarChar, 45)
                .Value = peticion.FechaCierre;
        }

        if (peticion.NumeroCohortes is not null)
        {
            campos.Add("numero_cohortes = @numeroCohortes");
            comando.Parameters.Add("@numeroCohortes", SqlDbType.VarChar, 45)
                .Value = peticion.NumeroCohortes;
        }

        if (peticion.CantGraduados is not null)
        {
            campos.Add("cant_graduados = @cantGraduados");
            comando.Parameters.Add("@cantGraduados", SqlDbType.VarChar, 45)
                .Value = peticion.CantGraduados;
        }

        if (peticion.FechaActualizacion is not null)
        {
            campos.Add("fecha_actualizacion = @fechaActualizacion");
            comando.Parameters.Add("@fechaActualizacion", SqlDbType.VarChar, 45)
                .Value = peticion.FechaActualizacion;
        }

        if (peticion.Ciudad is not null)
        {
            campos.Add("ciudad = @ciudad");
            comando.Parameters.Add("@ciudad", SqlDbType.VarChar, 45)
                .Value = peticion.Ciudad;
        }

        if (peticion.Facultad is not null)
        {
            campos.Add("facultad = @facultad");
            comando.Parameters.Add("@facultad", SqlDbType.Int)
                .Value = peticion.Facultad.Value;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE programa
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
            UPDATE programa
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

    private static Programa MapearPrograma(SqlDataReader lector)
    {
        return new Programa
        {
            Id = lector.GetInt32(0),
            Nombre = lector.GetString(1),
            Tipo = lector.GetString(2),
            Nivel = lector.GetString(3),
            FechaCreacion = lector.GetString(4),
            FechaCierre = lector.IsDBNull(5)
                ? null
                : lector.GetString(5),
            NumeroCohortes = lector.GetString(6),
            CantGraduados = lector.GetString(7),
            FechaActualizacion = lector.GetString(8),
            Ciudad = lector.GetString(9),
            Facultad = lector.GetInt32(10),
            Activo = lector.GetBoolean(11)
        };
    }

    private static SqlCommand CrearComandoCrear(
        SqlConnection conexion,
        string sql,
        ProgramaCrear peticion)
    {
        var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@id", SqlDbType.Int)
            .Value = peticion.Id!.Value;

        AgregarParametrosCrear(comando, peticion);

        return comando;
    }

    private static void AgregarParametrosCrear(
        SqlCommand comando,
        ProgramaCrear peticion)
    {
        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 150)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45)
            .Value = peticion.Tipo;

        comando.Parameters.Add("@nivel", SqlDbType.VarChar, 45)
            .Value = peticion.Nivel;

        comando.Parameters.Add("@fechaCreacion", SqlDbType.VarChar, 45)
            .Value = peticion.FechaCreacion;

        comando.Parameters.Add("@fechaCierre", SqlDbType.VarChar, 45)
            .Value = (object?)peticion.FechaCierre ?? DBNull.Value;

        comando.Parameters.Add("@numeroCohortes", SqlDbType.VarChar, 45)
            .Value = peticion.NumeroCohortes;

        comando.Parameters.Add("@cantGraduados", SqlDbType.VarChar, 45)
            .Value = peticion.CantGraduados;

        comando.Parameters.Add(
            "@fechaActualizacion",
            SqlDbType.VarChar,
            45).Value = peticion.FechaActualizacion;

        comando.Parameters.Add("@ciudad", SqlDbType.VarChar, 45)
            .Value = peticion.Ciudad;

        comando.Parameters.Add("@facultad", SqlDbType.Int)
            .Value = peticion.Facultad!.Value;
    }

    private static void AgregarParametrosReemplazo(
        SqlCommand comando,
        ProgramaReemplazo peticion)
    {
        comando.Parameters.Add("@nombre", SqlDbType.VarChar, 150)
            .Value = peticion.Nombre;

        comando.Parameters.Add("@tipo", SqlDbType.VarChar, 45)
            .Value = peticion.Tipo;

        comando.Parameters.Add("@nivel", SqlDbType.VarChar, 45)
            .Value = peticion.Nivel;

        comando.Parameters.Add("@fechaCreacion", SqlDbType.VarChar, 45)
            .Value = peticion.FechaCreacion;

        comando.Parameters.Add("@fechaCierre", SqlDbType.VarChar, 45)
            .Value = (object?)peticion.FechaCierre ?? DBNull.Value;

        comando.Parameters.Add("@numeroCohortes", SqlDbType.VarChar, 45)
            .Value = peticion.NumeroCohortes;

        comando.Parameters.Add("@cantGraduados", SqlDbType.VarChar, 45)
            .Value = peticion.CantGraduados;

        comando.Parameters.Add(
            "@fechaActualizacion",
            SqlDbType.VarChar,
            45).Value = peticion.FechaActualizacion;

        comando.Parameters.Add("@ciudad", SqlDbType.VarChar, 45)
            .Value = peticion.Ciudad;

        comando.Parameters.Add("@facultad", SqlDbType.Int)
            .Value = peticion.Facultad!.Value;
    }
}