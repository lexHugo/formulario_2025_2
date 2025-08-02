namespace formulario.Models;

public class JugadorViewModel
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
    public string Frecuencia { get; set; }
    public string Años { get; set; }
}


public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
