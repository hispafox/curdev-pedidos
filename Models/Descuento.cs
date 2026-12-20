namespace Pedidos.Models;

public class Descuento
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public decimal Porcentaje { get; set; }
    public bool Activo { get; set; } = true;
}
