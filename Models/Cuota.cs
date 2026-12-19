namespace SimuladorPrestamos.Models;

public class Cuota
{
    public int Numero { get; set; }
    public decimal CapitalPagado { get; set; }
    public decimal Interes { get; set; }
    public decimal TotalCuota { get; set; }
    public decimal CapitalPendiente { get; set; }
    public DateTime Fecha { get; set; }
}
