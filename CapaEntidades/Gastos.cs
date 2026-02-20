namespace CapaEntidades
{
    public class Gastos(decimal monto, DateTime fecha, string concepto, string idCategoria)
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ShortId => Id.Substring(0, 8).ToUpper();
        public decimal Monto { get; set; } = monto;
        public DateTime Fecha { get; set; } = fecha;
        public string Concepto { get; set; } = concepto;
        public string IdCategoria { get; set; } = idCategoria;
    }
}
