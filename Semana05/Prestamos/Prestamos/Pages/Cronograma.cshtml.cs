using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Prestamos.Pages
{
    public class CronogramaModel : PageModel
    {
        public static string TitularMostrado { get; set; } = string.Empty;
        public static decimal MontoMostrado { get; set; }
        public static decimal TasaMostrada { get; set; }
        public static int PlazoMostrado { get; set; }
        public static List<CuotaDetalle> PlanPagos { get; set; } = new();

        [BindProperty]
        [Required(ErrorMessage = "Ingrese el nombre del cliente.")]
        public string NombreTitular { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Ingrese el monto del préstamo.")]
        [Range(1, 100000000, ErrorMessage = "El monto debe ser mayor que 0.")]
        public decimal? CapitalSolicitado { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Ingrese la tasa de interés.")]
        [Range(0, 100, ErrorMessage = "La tasa debe estar entre 0 y 100.")]
        public decimal? PorcentajeTasa { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Ingrese el número de cuotas.")]
        [Range(1, 360, ErrorMessage = "Las cuotas deben estar entre 1 y 360.")]
        public int? CantidadMeses { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            decimal monto = CapitalSolicitado!.Value;
            decimal tasaIngresada = PorcentajeTasa!.Value;
            int totalMeses = CantidadMeses!.Value;

            // Tasa expresada como porcentaje mensual (ej. 2.5 => 2.5% mensual).
            // Si el ejercicio usa tasa anual nominal, cambia esta línea por:
            // decimal tasaDecimal = (tasaIngresada / 100m) / 12m;
            decimal tasaDecimal = tasaIngresada / 100m;

            decimal cuotaFija;
            if (tasaDecimal == 0m)
            {
                cuotaFija = Math.Round(monto / totalMeses, 2);
            }
            else
            {
                double tasaDouble = (double)tasaDecimal;
                double potencia = Math.Pow(1d + tasaDouble, totalMeses);
                double cuotaDouble = (double)monto * (tasaDouble * potencia) / (potencia - 1d);
                cuotaFija = Math.Round(Convert.ToDecimal(cuotaDouble), 2);
            }

            var nuevoCronograma = new List<CuotaDetalle>();
            decimal saldoActual = monto;
            DateTime fechaBase = DateTime.Today;

            for (int indice = 1; indice <= totalMeses; indice++)
            {
                decimal interesCalculado = Math.Round(saldoActual * tasaDecimal, 2);
                decimal amortizacion;
                decimal pagoDelMes;

                if (indice == totalMeses)
                {
                    amortizacion = saldoActual;
                    pagoDelMes = amortizacion + interesCalculado;
                    saldoActual = 0m;
                }
                else
                {
                    amortizacion = cuotaFija - interesCalculado;
                    if (amortizacion > saldoActual)
                    {
                        amortizacion = saldoActual;
                        pagoDelMes = amortizacion + interesCalculado;
                        saldoActual = 0m;
                    }
                    else
                    {
                        pagoDelMes = cuotaFija;
                        saldoActual -= amortizacion;
                    }
                }

                nuevoCronograma.Add(new CuotaDetalle
                {
                    NumeroPeriodo = indice,
                    CapitalAmortizado = amortizacion,
                    InteresPeriodo = interesCalculado,
                    PagoMensual = pagoDelMes,
                    SaldoRestante = saldoActual,
                    FechaVencimiento = fechaBase.AddMonths(indice)
                });
            }

            TitularMostrado = NombreTitular.Trim();
            MontoMostrado = monto;
            TasaMostrada = tasaIngresada;
            PlazoMostrado = totalMeses;
            PlanPagos = nuevoCronograma;

            return RedirectToPage();
        }
    }
}