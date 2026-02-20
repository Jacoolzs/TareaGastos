namespace CapaEntidades
{
    public class Categoria (string nombre, decimal presupuesto)
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string ShortId => Id.Substring(0, 8).ToUpper();
        public string Nombre { get; set; } = nombre;
        public decimal Presupuesto { get; set; } = presupuesto;
        public decimal GastosTotales { get; set; }
    }
}