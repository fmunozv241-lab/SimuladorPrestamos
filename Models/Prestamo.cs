using System.ComponentModel.DataAnnotations;

namespace SimuladorPrestamos.Models;

public class Prestamo
{
    [Required(ErrorMessage = "Ingrese el nombre del cliente.")]
    [StringLength(100)]
    public string Cliente { get; set; } = string.Empty;

    [Range(0.01, 100000000, ErrorMessage = "Ingrese un monto positivo de hasta 100 millones.")]
    public decimal Monto { get; set; }

    [Range(0, 100, ErrorMessage = "Ingrese una tasa mensual entre 0 y 100 %.")]
    public decimal TasaInteres { get; set; }

    [Range(1, 360, ErrorMessage = "Ingrese entre 1 y 360 cuotas.")]
    public int NumeroCuotas { get; set; }
}
