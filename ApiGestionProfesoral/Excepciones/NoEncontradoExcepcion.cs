namespace ApiGestionProfesoral.Excepciones;

public class NoEncontradoExcepcion : Exception
{
    public NoEncontradoExcepcion(string mensaje) : base(mensaje)
    {
    }
    
}
