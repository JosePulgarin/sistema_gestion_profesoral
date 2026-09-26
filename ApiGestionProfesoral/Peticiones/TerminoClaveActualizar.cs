using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ApiGestionProfesoral.Peticiones;

public class TerminoClaveActualizar
{
    private string? _terminoIngles;

    [StringLength(30, ErrorMessage = "El término en inglés no puede superar 30 caracteres.")]
    public string? TerminoIngles
    {
        get => _terminoIngles;
        set
        {
            SeEnvioTerminoIngles = true;
            _terminoIngles = value;
        }
    }

    [JsonIgnore]
    public bool SeEnvioTerminoIngles { get; private set; }
}