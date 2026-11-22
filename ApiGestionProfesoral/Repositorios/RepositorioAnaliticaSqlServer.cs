using ApiGestionProfesoral.Peticiones.Analitica;
using Microsoft.Data.SqlClient;

namespace ApiGestionProfesoral.Repositorios;

public class RepositorioAnaliticaSqlServer : IRepositorioAnalitica
{
    private readonly string _cadenaConexion;

    public RepositorioAnaliticaSqlServer(string cadenaConexion)
    {
        _cadenaConexion = cadenaConexion;
    }

    private SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);

    public async Task<List<DocentesBecadosProgramaDto>> ObtenerDocentesBecadosPorProgramaAsync()
    {
        const string sql = """
            SELECT p.nombre AS programa,
                   ISNULL(er.tipo, 'No especificado') AS nivel_estudio,
                   COUNT(DISTINCT d.cedula) AS total_docentes_becados
            FROM docente d
            INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
            INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
            INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
            INNER JOIN beca b ON er.id = b.estudios AND b.activo = 1
            WHERE d.activo = 1
            GROUP BY p.nombre, er.tipo
            ORDER BY total_docentes_becados DESC;
            """;

        var lista = new List<DocentesBecadosProgramaDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new DocentesBecadosProgramaDto
            {
                Programa = lector.GetString(0),
                NivelEstudio = lector.GetString(1),
                TotalDocentesBecados = lector.GetInt32(2)
            });
        }
        return lista;
    }

    public async Task<List<FormacionAreaConocimientoDto>> ObtenerFormacionPorAreaConocimientoAsync()
    {
        const string sql = """
            SELECT ac.gran_area,
                   ac.disciplina,
                   COUNT(DISTINCT d.cedula) AS total_docentes
            FROM docente d
            INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
            INNER JOIN estudio_ac eac ON er.id = eac.estudio AND eac.activo = 1
            INNER JOIN area_conocimiento ac ON eac.area_conocimiento = ac.id AND ac.activo = 1
            WHERE d.activo = 1
            GROUP BY ac.gran_area, ac.disciplina
            ORDER BY total_docentes DESC;
            """;

        var lista = new List<FormacionAreaConocimientoDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new FormacionAreaConocimientoDto
            {
                GranArea = lector.GetString(0),
                Disciplina = lector.GetString(1),
                TotalDocentes = lector.GetInt32(2)
            });
        }
        return lista;
    }

    public async Task<List<RendimientoHistoricoProgramaDto>> ObtenerRendimientoHistoricoProgramaAsync()
    {
        const string sql = """
            SELECT p.nombre AS programa,
                   ed.semestre,
                   CAST(AVG(CAST(ed.calificacion AS DECIMAL(5,2))) AS DECIMAL(4,2)) AS promedio_calificacion
            FROM docente d
            INNER JOIN evaluacion_docente ed ON d.cedula = ed.docente AND ed.activo = 1
            INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
            INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
            WHERE d.activo = 1
            GROUP BY p.nombre, ed.semestre
            ORDER BY ed.semestre DESC, promedio_calificacion DESC;
            """;

        var lista = new List<RendimientoHistoricoProgramaDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new RendimientoHistoricoProgramaDto
            {
                Programa = lector.GetString(0),
                Semestre = lector.GetString(1),
                PromedioCalificacion = lector.GetDecimal(2)
            });
        }
        return lista;
    }

    public async Task<List<RedesInternacionalesProgramaDto>> ObtenerRedesInternacionalesProgramaAsync()
    {
        const string sql = """
            SELECT ISNULL(r.pais, 'Internacional') AS pais,
                   p.nombre AS programa,
                   COUNT(DISTINCT d.cedula) AS total_docentes_en_red
            FROM docente d
            INNER JOIN red_docente rd ON d.cedula = rd.docente AND rd.activo = 1
            INNER JOIN red r ON rd.red = r.idr AND r.activo = 1
            INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
            INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
            WHERE d.activo = 1
            GROUP BY r.pais, p.nombre
            ORDER BY total_docentes_en_red DESC;
            """;

        var lista = new List<RedesInternacionalesProgramaDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new RedesInternacionalesProgramaDto
            {
                Pais = lector.GetString(0),
                Programa = lector.GetString(1),
                TotalDocentesEnRed = lector.GetInt32(2)
            });
        }
        return lista;
    }

    public async Task<List<AlineacionInteresesInvestigacionDto>> ObtenerAlineacionInteresesInvestigacionAsync()
    {
        const string sql = """
            SELECT li.nombre AS linea_investigacion,
                   tc.termino,
                   COUNT(DISTINCT d.cedula) AS docentes_interesados
            FROM docente d
            INNER JOIN intereses_futuros ifu ON d.cedula = ifu.docente AND ifu.activo = 1
            INNER JOIN termino_clave tc ON ifu.termino_clave = tc.termino AND tc.activo = 1
            INNER JOIN linea_investigacion li ON d.linea_investigacion_principal = li.id AND li.activo = 1
            WHERE d.activo = 1
            GROUP BY li.nombre, tc.termino
            ORDER BY docentes_interesados DESC;
            """;

        var lista = new List<AlineacionInteresesInvestigacionDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new AlineacionInteresesInvestigacionDto
            {
                LineaInvestigacion = lector.GetString(0),
                Termino = lector.GetString(1),
                DocentesInteresados = lector.GetInt32(2)
            });
        }
        return lista;
    }

    public async Task<List<ReconocimientosProgramaDto>> ObtenerReconocimientosPorProgramaAsync()
    {
        const string sql = """
            SELECT p.nombre AS programa,
                   ISNULL(rec.ambito, 'No especificado') AS ambito,
                   COUNT(rec.id) AS total_reconocimientos
            FROM docente d
            INNER JOIN reconocimiento rec ON d.cedula = rec.docente AND rec.activo = 1
            INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
            INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
            WHERE d.activo = 1
            GROUP BY p.nombre, rec.ambito
            ORDER BY total_reconocimientos DESC;
            """;

        var lista = new List<ReconocimientosProgramaDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new ReconocimientosProgramaDto
            {
                Programa = lector.GetString(0),
                Ambito = lector.GetString(1),
                TotalReconocimientos = lector.GetInt32(2)
            });
        }
        return lista;
    }

    public async Task<List<ApoyosProfesoralesInversionDto>> ObtenerApoyosProfesoralesInversionAsync()
    {
        const string sql = """
            SELECT p.nombre AS programa,
                   ISNULL(ap.tipo, 'Apoyo General') AS tipo_apoyo,
                   COUNT(DISTINCT d.cedula) AS total_beneficiarios
            FROM docente d
            INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
            INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
            INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
            INNER JOIN apoyo_profesoral ap ON er.id = ap.estudios AND ap.activo = 1
            WHERE d.activo = 1 AND ap.con_apoyo = 1
            GROUP BY p.nombre, ap.tipo
            ORDER BY total_beneficiarios DESC;
            """;

        var lista = new List<ApoyosProfesoralesInversionDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new ApoyosProfesoralesInversionDto
            {
                Programa = lector.GetString(0),
                TipoApoyo = lector.GetString(1),
                TotalBeneficiarios = lector.GetInt32(2)
            });
        }
        return lista;
    }

    public async Task<List<ExperienciaVsEscalafonDto>> ObtenerExperienciaVsEscalafonAsync()
    {
        const string sql = """
            SELECT p.nombre AS programa,
                   d.escalafon,
                   ISNULL(exp.tipo, 'Trayectoria') AS tipo_experiencia,
                   COUNT(exp.id) AS registros_experiencia
            FROM docente d
            INNER JOIN experiecia exp ON d.cedula = exp.docente AND exp.activo = 1
            INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
            INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
            WHERE d.activo = 1 AND d.escalafon IS NOT NULL
            GROUP BY p.nombre, d.escalafon, exp.tipo
            ORDER BY registros_experiencia DESC;
            """;

        var lista = new List<ExperienciaVsEscalafonDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new ExperienciaVsEscalafonDto
            {
                Programa = lector.GetString(0),
                Escalafon = lector.GetString(1),
                TipoExperiencia = lector.GetString(2),
                RegistrosExperiencia = lector.GetInt32(3)
            });
        }
        return lista;
    }

    public async Task<List<BecariosLineaInvestigacionDto>> ObtenerBecariosLineaInvestigacionAsync()
    {
        const string sql = """
            SELECT li.nombre AS linea_investigacion,
                   ISNULL(d.cat_minciencia, 'Sin categoría') AS categoria_minciencias,
                   COUNT(DISTINCT d.cedula) AS total_becarios
            FROM docente d
            INNER JOIN linea_investigacion li ON d.linea_investigacion_principal = li.id AND li.activo = 1
            INNER JOIN estudios_realizados er ON d.cedula = er.docente AND er.activo = 1
            INNER JOIN beca b ON er.id = b.estudios AND b.activo = 1
            WHERE d.activo = 1
            GROUP BY li.nombre, d.cat_minciencia
            ORDER BY total_becarios DESC;
            """;

        var lista = new List<BecariosLineaInvestigacionDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new BecariosLineaInvestigacionDto
            {
                LineaInvestigacion = lector.GetString(0),
                CategoriaMinciencias = lector.GetString(1),
                TotalBecarios = lector.GetInt32(2)
            });
        }
        return lista;
    }

    public async Task<List<DistincionesVsEvaluacionDto>> ObtenerDistincionesVsEvaluacionAsync()
    {
        const string sql = """
            SELECT p.nombre AS programa,
                   (d.nombres + ' ' + d.apellidos) AS docente_nombre,
                   CAST(AVG(CAST(ed.calificacion AS DECIMAL(5,2))) AS DECIMAL(4,2)) AS promedio_evaluacion,
                   COUNT(DISTINCT rec.id) AS total_reconocimientos
            FROM docente d
            INNER JOIN docente_departamento dd ON d.cedula = dd.docente AND dd.activo = 1
            INNER JOIN programa p ON dd.departamento = p.id AND p.activo = 1
            INNER JOIN evaluacion_docente ed ON d.cedula = ed.docente AND ed.activo = 1
            LEFT JOIN reconocimiento rec ON d.cedula = rec.docente AND rec.activo = 1
            WHERE d.activo = 1
            GROUP BY p.nombre, d.cedula, d.nombres, d.apellidos
            ORDER BY total_reconocimientos DESC, promedio_evaluacion DESC;
            """;

        var lista = new List<DistincionesVsEvaluacionDto>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();

        await using var comando = new SqlCommand(sql, conexion);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
        {
            lista.Add(new DistincionesVsEvaluacionDto
            {
                Programa = lector.GetString(0),
                DocenteNombre = lector.GetString(1),
                PromedioEvaluacion = lector.GetDecimal(2),
                TotalReconocimientos = lector.GetInt32(3)
            });
        }
        return lista;
    }
}
