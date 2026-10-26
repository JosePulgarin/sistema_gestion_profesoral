using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioDocenteSqlServer : IDocenteRepositorio
{
    private readonly string _cadenaConexion;

    public RepositorioDocenteSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<Docente>> ObtenerTodosAsync()
    {
        const string sql = """
            SELECT cedula, nombres, apellidos, genero, cargo,
                   fecha_nacimiento, correo, telefono, url_cvlac,
                   fecha_actualizacion, escalafon, perfil,
                   cat_minciencia, conv_minciencia, nacionalidaad,
                   linea_investigacion_principal, activo
            FROM docente
            WHERE activo = 1
            ORDER BY cedula;
            """;

        var docentes = new List<Docente>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            docentes.Add(MapearDocente(lector));
        }

        return docentes;
    }

    public async Task<Docente?> ObtenerPorCedulaAsync(int cedula)
    {
        const string sql = """
            SELECT cedula, nombres, apellidos, genero, cargo,
                   fecha_nacimiento, correo, telefono, url_cvlac,
                   fecha_actualizacion, escalafon, perfil,
                   cat_minciencia, conv_minciencia, nacionalidaad,
                   linea_investigacion_principal, activo
            FROM docente
            WHERE cedula = @cedula
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@cedula", SqlDbType.Int).Value = cedula;

        await using var lector = await comando.ExecuteReaderAsync();

        if (!await lector.ReadAsync())
        {
            return null;
        }

        return MapearDocente(lector);
    }

    public async Task<bool> CrearAsync(DocenteCrear peticion)
    {
        const string sql = """
            INSERT INTO docente
                (cedula, nombres, apellidos, genero, cargo,
                 fecha_nacimiento, correo, telefono, url_cvlac,
                 fecha_actualizacion, escalafon, perfil,
                 cat_minciencia, conv_minciencia, nacionalidaad,
                 linea_investigacion_principal, activo)
            VALUES
                (@cedula, @nombres, @apellidos, @genero, @cargo,
                 @fechaNacimiento, @correo, @telefono, @urlCvlac,
                 @fechaActualizacion, @escalafon, @perfil,
                 @catMinciencia, @convMinciencia, @nacionalidaad,
                 @lineaInvestigacionPrincipal, 1);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@cedula", SqlDbType.Int).Value = peticion.Cedula!.Value;
        comando.Parameters.Add("@nombres", SqlDbType.VarChar, 60).Value = peticion.Nombres;
        comando.Parameters.Add("@apellidos", SqlDbType.VarChar, 60).Value = peticion.Apellidos;
        comando.Parameters.Add("@genero", SqlDbType.VarChar, 12).Value = peticion.Genero;
        comando.Parameters.Add("@cargo", SqlDbType.VarChar, 30).Value = peticion.Cargo;
        comando.Parameters.Add("@fechaNacimiento", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaNacimiento);
        comando.Parameters.Add("@correo", SqlDbType.VarChar, 70).Value = peticion.Correo;
        comando.Parameters.Add("@telefono", SqlDbType.VarChar, 20).Value = peticion.Telefono;
        comando.Parameters.Add("@urlCvlac", SqlDbType.VarChar, 128).Value = peticion.UrlCvlac;
        comando.Parameters.Add("@fechaActualizacion", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaActualizacion);
        comando.Parameters.Add("@escalafon", SqlDbType.VarChar, 45).Value = peticion.Escalafon;
        comando.Parameters.Add("@perfil", SqlDbType.VarChar, -1).Value = peticion.Perfil;
        comando.Parameters.Add("@catMinciencia", SqlDbType.VarChar, 45).Value = (object?)peticion.CatMinciencia ?? DBNull.Value;
        comando.Parameters.Add("@convMinciencia", SqlDbType.VarChar, 45).Value = peticion.ConvMinciencia;
        comando.Parameters.Add("@nacionalidaad", SqlDbType.VarChar, 45).Value = peticion.Nacionalidaad;
        comando.Parameters.Add("@lineaInvestigacionPrincipal", SqlDbType.Int).Value = (object?)peticion.LineaInvestigacionPrincipal ?? DBNull.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ReemplazarAsync(int cedula, DocenteReemplazo peticion)
    {
        const string sql = """
            UPDATE docente
            SET nombres = @nombres,
                apellidos = @apellidos,
                genero = @genero,
                cargo = @cargo,
                fecha_nacimiento = @fechaNacimiento,
                correo = @correo,
                telefono = @telefono,
                url_cvlac = @urlCvlac,
                fecha_actualizacion = @fechaActualizacion,
                escalafon = @escalafon,
                perfil = @perfil,
                cat_minciencia = @catMinciencia,
                conv_minciencia = @convMinciencia,
                nacionalidaad = @nacionalidaad,
                linea_investigacion_principal = @lineaInvestigacionPrincipal
            WHERE cedula = @cedula
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@cedula", SqlDbType.Int).Value = cedula;
        comando.Parameters.Add("@nombres", SqlDbType.VarChar, 60).Value = peticion.Nombres;
        comando.Parameters.Add("@apellidos", SqlDbType.VarChar, 60).Value = peticion.Apellidos;
        comando.Parameters.Add("@genero", SqlDbType.VarChar, 12).Value = peticion.Genero;
        comando.Parameters.Add("@cargo", SqlDbType.VarChar, 30).Value = peticion.Cargo;
        comando.Parameters.Add("@fechaNacimiento", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaNacimiento);
        comando.Parameters.Add("@correo", SqlDbType.VarChar, 70).Value = peticion.Correo;
        comando.Parameters.Add("@telefono", SqlDbType.VarChar, 20).Value = peticion.Telefono;
        comando.Parameters.Add("@urlCvlac", SqlDbType.VarChar, 128).Value = peticion.UrlCvlac;
        comando.Parameters.Add("@fechaActualizacion", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaActualizacion);
        comando.Parameters.Add("@escalafon", SqlDbType.VarChar, 45).Value = peticion.Escalafon;
        comando.Parameters.Add("@perfil", SqlDbType.VarChar, -1).Value = peticion.Perfil;
        comando.Parameters.Add("@catMinciencia", SqlDbType.VarChar, 45).Value = (object?)peticion.CatMinciencia ?? DBNull.Value;
        comando.Parameters.Add("@convMinciencia", SqlDbType.VarChar, 45).Value = peticion.ConvMinciencia;
        comando.Parameters.Add("@nacionalidaad", SqlDbType.VarChar, 45).Value = peticion.Nacionalidaad;
        comando.Parameters.Add("@lineaInvestigacionPrincipal", SqlDbType.Int).Value = (object?)peticion.LineaInvestigacionPrincipal ?? DBNull.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(int cedula, DocenteActualizar peticion)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand();
        comando.Connection = conexion;
        comando.Parameters.Add("@cedula", SqlDbType.Int).Value = cedula;

        if (peticion.Nombres is not null)
        {
            campos.Add("nombres = @nombres");
            comando.Parameters.Add("@nombres", SqlDbType.VarChar, 60).Value = peticion.Nombres;
        }

        if (peticion.Apellidos is not null)
        {
            campos.Add("apellidos = @apellidos");
            comando.Parameters.Add("@apellidos", SqlDbType.VarChar, 60).Value = peticion.Apellidos;
        }

        if (peticion.Genero is not null)
        {
            campos.Add("genero = @genero");
            comando.Parameters.Add("@genero", SqlDbType.VarChar, 12).Value = peticion.Genero;
        }

        if (peticion.Cargo is not null)
        {
            campos.Add("cargo = @cargo");
            comando.Parameters.Add("@cargo", SqlDbType.VarChar, 30).Value = peticion.Cargo;
        }

        if (peticion.FechaNacimiento is not null)
        {
            campos.Add("fecha_nacimiento = @fechaNacimiento");
            comando.Parameters.Add("@fechaNacimiento", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaNacimiento);
        }

        if (peticion.Correo is not null)
        {
            campos.Add("correo = @correo");
            comando.Parameters.Add("@correo", SqlDbType.VarChar, 70).Value = peticion.Correo;
        }

        if (peticion.Telefono is not null)
        {
            campos.Add("telefono = @telefono");
            comando.Parameters.Add("@telefono", SqlDbType.VarChar, 20).Value = peticion.Telefono;
        }

        if (peticion.UrlCvlac is not null)
        {
            campos.Add("url_cvlac = @urlCvlac");
            comando.Parameters.Add("@urlCvlac", SqlDbType.VarChar, 128).Value = peticion.UrlCvlac;
        }

        if (peticion.FechaActualizacion is not null)
        {
            campos.Add("fecha_actualizacion = @fechaActualizacion");
            comando.Parameters.Add("@fechaActualizacion", SqlDbType.Date).Value = DateTime.Parse(peticion.FechaActualizacion);
        }

        if (peticion.Escalafon is not null)
        {
            campos.Add("escalafon = @escalafon");
            comando.Parameters.Add("@escalafon", SqlDbType.VarChar, 45).Value = peticion.Escalafon;
        }

        if (peticion.Perfil is not null)
        {
            campos.Add("perfil = @perfil");
            comando.Parameters.Add("@perfil", SqlDbType.VarChar, -1).Value = peticion.Perfil;
        }

        if (peticion.CatMinciencia is not null)
        {
            campos.Add("cat_minciencia = @catMinciencia");
            comando.Parameters.Add("@catMinciencia", SqlDbType.VarChar, 45).Value = peticion.CatMinciencia;
        }

        if (peticion.ConvMinciencia is not null)
        {
            campos.Add("conv_minciencia = @convMinciencia");
            comando.Parameters.Add("@convMinciencia", SqlDbType.VarChar, 45).Value = peticion.ConvMinciencia;
        }

        if (peticion.Nacionalidaad is not null)
        {
            campos.Add("nacionalidaad = @nacionalidaad");
            comando.Parameters.Add("@nacionalidaad", SqlDbType.VarChar, 45).Value = peticion.Nacionalidaad;
        }

        if (peticion.LineaInvestigacionPrincipal.HasValue)
        {
            campos.Add("linea_investigacion_principal = @lineaInvestigacionPrincipal");
            comando.Parameters.Add("@lineaInvestigacionPrincipal", SqlDbType.Int).Value = peticion.LineaInvestigacionPrincipal.Value;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        comando.CommandText = $"""
            UPDATE docente
            SET {string.Join(", ", campos)}
            WHERE cedula = @cedula
              AND activo = 1;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int cedula)
    {
        const string sql = """
            UPDATE docente
            SET activo = 0
            WHERE cedula = @cedula
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@cedula", SqlDbType.Int).Value = cedula;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();
        return filasAfectadas > 0;
    }

    private static Docente MapearDocente(SqlDataReader lector)
    {
        return new Docente
        {
            Cedula = lector.GetInt32(lector.GetOrdinal("cedula")),
            Nombres = lector.GetString(lector.GetOrdinal("nombres")),
            Apellidos = lector.GetString(lector.GetOrdinal("apellidos")),
            Genero = lector.GetString(lector.GetOrdinal("genero")),
            Cargo = lector.GetString(lector.GetOrdinal("cargo")),
            FechaNacimiento = lector.GetDateTime(lector.GetOrdinal("fecha_nacimiento")).ToString("yyyy-MM-dd"),
            Correo = lector.GetString(lector.GetOrdinal("correo")),
            Telefono = lector.GetString(lector.GetOrdinal("telefono")),
            UrlCvlac = lector.GetString(lector.GetOrdinal("url_cvlac")),
            FechaActualizacion = lector.GetDateTime(lector.GetOrdinal("fecha_actualizacion")).ToString("yyyy-MM-dd"),
            Escalafon = lector.GetString(lector.GetOrdinal("escalafon")),
            Perfil = lector.GetString(lector.GetOrdinal("perfil")),
            CatMinciencia = lector.IsDBNull(lector.GetOrdinal("cat_minciencia")) ? null : lector.GetString(lector.GetOrdinal("cat_minciencia")),
            ConvMinciencia = lector.GetString(lector.GetOrdinal("conv_minciencia")),
            Nacionalidaad = lector.GetString(lector.GetOrdinal("nacionalidaad")),
            LineaInvestigacionPrincipal = lector.IsDBNull(lector.GetOrdinal("linea_investigacion_principal")) ? null : lector.GetInt32(lector.GetOrdinal("linea_investigacion_principal")),
            Activo = lector.GetBoolean(lector.GetOrdinal("activo"))
        };
    }
}
