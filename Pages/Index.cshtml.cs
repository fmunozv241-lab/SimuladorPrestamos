using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SimuladorPrestamos.Models;

namespace SimuladorPrestamos.Pages;

public class IndexModel : PageModel
{
    [BindProperty]
    public Prestamo Prestamo { get; set; } = new();
    public List<Cuota> Cronograma { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        decimal saldo = Redondear(Prestamo.Monto);
        decimal tasa = Prestamo.TasaInteres / 100m;
        int n = Prestamo.NumeroCuotas;
        decimal cuotaFija;

        // Sistema francés: cuota constante, salvo ajuste final por redondeo.
        if (tasa == 0)
            cuotaFija = Redondear(saldo / n);
        else
            cuotaFija = Redondear((decimal)((double)saldo * (double)tasa /
                (1 - Math.Pow(1 + (double)tasa, -n))));

        DateTime fechaInicial = DateTime.Today;
        for (int i = 1; i <= n; i++)
        {
            decimal interes = Redondear(saldo * tasa);
            decimal capital = i == n ? saldo : Math.Clamp(cuotaFija - interes, 0m, saldo);
            saldo -= capital;
            Cronograma.Add(new Cuota
            {
                Numero = i,
                CapitalPagado = capital,
                Interes = interes,
                TotalCuota = capital + interes,
                CapitalPendiente = saldo,
                Fecha = fechaInicial.AddMonths(i)
            });
        }
        return Page();
    }

    private static decimal Redondear(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}
