using System.Security.Claims;
using ApiGestionProfesoral.Peticiones;

namespace ApiGestionProfesoral.Servicios;

public interface IServicioAuth
{
    Task<LoginRespuesta?> IniciarSesionAsync(LoginPeticion peticion);

    UsuarioPerfilRespuesta ObtenerPerfil(ClaimsPrincipal usuarioPrincipal);
}
