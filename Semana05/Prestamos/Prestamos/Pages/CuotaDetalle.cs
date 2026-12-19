namespace Prestamos.Pages
{
    public class CuotaDetalle
    {
        public int NumeroPeriodo { get; set; }
        public decimal CapitalAmortizado { get; set; }
        public decimal InteresPeriodo { get; set; }
        public decimal PagoMensual { get; set; }
        public decimal SaldoRestante { get; set; }
        public DateTime FechaVencimiento { get; set; }
    }
}
