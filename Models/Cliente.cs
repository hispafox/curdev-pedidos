namespace Pedidos.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public TipoCliente Tipo { get; set; }
    public Zona Zona { get; set; }
}

public enum TipoCliente
{
    Particular,
    Empresa
}

public enum Zona
{
    Peninsula,
    Baleares,
    Canarias
}
