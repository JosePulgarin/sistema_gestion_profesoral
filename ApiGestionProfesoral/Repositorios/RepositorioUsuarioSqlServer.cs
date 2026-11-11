using System.Data;
using ApiGestionProfesoral.Modelos;
using ApiGestionProfesoral.Peticiones;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioUsuarioSqlServer : IRepositorioUsuario
{
    private const string SqlSeleccion = """
        SELECT u.id,
               u.username,
               u.email,
               u.nombre_completo,
               u.activo,
               u.fecha_creacion,
               u.fecha_actualizacion,
               r.nombre AS rol
        FROM usuario u
        LEFT JOIN rol_usuario ru ON ru.usuario_id = u.id
        LEFT JOIN rol r ON r.id = ru.rol_id AND r.activo = 1
        """;

    private readonly string _cadenaConexion;

    public RepositorioUsuarioSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion()
    {
        return new SqlConnection(_cadenaConexion);
    }

    public async Task<List<Usuario>> ObtenerTodosAsync()
    {
        var sql = $"{SqlSeleccion} WHERE u.activo = 1 ORDER BY u.id, r.nombre;";

        var usuarios = new List<Usuario>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            Acumular(usuarios, lector);
        }

        return usuarios;
    }

    public async Task<Usuario?> ObtenerPorIdAsync(int id)
    {
        var sql = $"{SqlSeleccion} WHERE u.id = @id ORDER BY r.nombre;";

        var usuarios = new List<Usuario>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            Acumular(usuarios, lector);
        }

        return usuarios.Count == 0 ? null : usuarios[0];
    }

    public async Task<int> CrearAsync(UsuarioCrear peticion, string passwordHash)
    {
        const string sqlUsuario = """
            INSERT INTO usuario (username, password, email, nombre_completo, activo)
            OUTPUT INSERTED.id
            VALUES (@username, @password, @email, @nombre_completo, 1);
            """;

        const string sqlRol = """
            INSERT INTO rol_usuario (usuario_id, rol_id)
            VALUES (@usuario_id, @rol_id);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var transaccion =
            (SqlTransaction)await conexion.BeginTransactionAsync();

        try
        {
            await using var comando = new SqlCommand(sqlUsuario, conexion, transaccion);

            comando.Parameters.Add("@username", SqlDbType.VarChar, 100)
                .Value = peticion.Username;

            comando.Parameters.Add("@password", SqlDbType.VarChar, 255)
                .Value = passwordHash;

            comando.Parameters.Add("@email", SqlDbType.VarChar, 150)
                .Value = peticion.Email;

            comando.Parameters.Add("@nombre_completo", SqlDbType.VarChar, 200)
                .Value = (object?)peticion.NombreCompleto ?? DBNull.Value;

            var resultado = await comando.ExecuteScalarAsync();
            var id = Convert.ToInt32(resultado);

            if (peticion.RolId.HasValue)
            {
                await using var comandoRol = new SqlCommand(sqlRol, conexion, transaccion);

                comandoRol.Parameters.Add("@usuario_id", SqlDbType.Int).Value = id;
                comandoRol.Parameters.Add("@rol_id", SqlDbType.Int).Value = peticion.RolId.Value;

                await comandoRol.ExecuteNonQueryAsync();
            }

            await transaccion.CommitAsync();

            return id;
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> ReemplazarAsync(
        int id,
        UsuarioReemplazo peticion,
        string? passwordHash)
    {
        const string sql = """
            UPDATE usuario
            SET email = @email,
                nombre_completo = @nombre_completo,
                password = COALESCE(@password, password),
                fecha_actualizacion = GETDATE()
            WHERE id = @id
              AND activo = 1;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        comando.Parameters.Add("@email", SqlDbType.VarChar, 150)
            .Value = peticion.Email;

        comando.Parameters.Add("@nombre_completo", SqlDbType.VarChar, 200)
            .Value = (object?)peticion.NombreCompleto ?? DBNull.Value;

        comando.Parameters.Add("@password", SqlDbType.VarChar, 255)
            .Value = (object?)passwordHash ?? DBNull.Value;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarAsync(
        int id,
        UsuarioActualizar peticion,
        string? passwordHash)
    {
        var campos = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = conexion.CreateCommand();

        comando.Parameters.Add("@id", SqlDbType.Int).Value = id;

        if (peticion.Email is not null)
        {
            campos.Add("email = @email");

            comando.Parameters.Add("@email", SqlDbType.VarChar, 150)
                .Value = peticion.Email;
        }

        if (peticion.NombreCompleto is not null)
        {
            campos.Add("nombre_completo = @nombre_completo");

            comando.Parameters.Add("@nombre_completo", SqlDbType.VarChar, 200)
                .Value = peticion.NombreCompleto;
        }

        if (passwordHash is not null)
        {
            campos.Add("password = @password");

            comando.Parameters.Add("@password", SqlDbType.VarChar, 255)
                .Value = passwordHash;
        }

        if (peticion.Activo.HasValue)
        {
            campos.Add("activo = @activo");

            comando.Parameters.Add("@activo", SqlDbType.Bit)
                .Value = peticion.Activo.Value;
        }

        if (campos.Count == 0)
        {
            return false;
        }

        campos.Add("fecha_actualizacion = GETDATE()");

        comando.CommandText = $"""
            UPDATE usuario
            SET {string.Join(", ", campos)}
            WHERE id = @id;
            """;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarLogicoAsync(int id)
    {
        const string sql = """
            UPDATE usuario
            SET activo = 0,
                fecha_actualizacion = GETDATE()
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

    public async Task<List<string>> ObtenerRolesAsync(int usuarioId)
    {
        const string sql = """
            SELECT r.nombre
            FROM rol_usuario ru
            INNER JOIN rol r ON r.id = ru.rol_id
            WHERE ru.usuario_id = @usuario_id
              AND r.activo = 1
            ORDER BY r.nombre;
            """;

        var roles = new List<string>();

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.Add("@usuario_id", SqlDbType.Int).Value = usuarioId;

        await using var lector = await comando.ExecuteReaderAsync();

        while (await lector.ReadAsync())
        {
            roles.Add(lector.GetString(0));
        }

        return roles;
    }

    public async Task<bool> AsignarRolAsync(int usuarioId, int rolId)
    {
        const string sql = """
            INSERT INTO rol_usuario (usuario_id, rol_id)
            VALUES (@usuario_id, @rol_id);
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@usuario_id", SqlDbType.Int).Value = usuarioId;
        comando.Parameters.Add("@rol_id", SqlDbType.Int).Value = rolId;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    public async Task<bool> RemoverRolAsync(int usuarioId, int rolId)
    {
        const string sql = """
            DELETE FROM rol_usuario
            WHERE usuario_id = @usuario_id
              AND rol_id = @rol_id;
            """;

        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);

        comando.Parameters.Add("@usuario_id", SqlDbType.Int).Value = usuarioId;
        comando.Parameters.Add("@rol_id", SqlDbType.Int).Value = rolId;

        var filasAfectadas = await comando.ExecuteNonQueryAsync();

        return filasAfectadas > 0;
    }

    private static void Acumular(List<Usuario> usuarios, SqlDataReader lector)
    {
        var id = lector.GetInt32(0);
        var usuario = usuarios.Count > 0 && usuarios[^1].Id == id
            ? usuarios[^1]
            : null;

        if (usuario is null)
        {
            usuario = new Usuario
            {
                Id = id,
                Username = lector.GetString(1),
                Email = lector.GetString(2),
                NombreCompleto = lector.IsDBNull(3) ? null : lector.GetString(3),
                Activo = lector.GetBoolean(4),
                FechaCreacion = lector.GetDateTime(5),
                FechaActualizacion = lector.GetDateTime(6)
            };

            usuarios.Add(usuario);
        }

        if (!lector.IsDBNull(7))
        {
            usuario.Roles.Add(lector.GetString(7));
        }
    }
}
