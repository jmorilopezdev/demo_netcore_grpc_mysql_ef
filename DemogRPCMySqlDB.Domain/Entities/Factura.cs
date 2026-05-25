namespace DemogRPCMySqlDB.Domain.Entities
{
    public class Factura
    {
        public int Id { get; private set; }
        public int ClienteId { get; private set; }
        public decimal Total { get; private set; }
        public Cliente Cliente { get; private set; } // Propiedad de Navegación

        // Colección de DetalleFactura como parte del Agregado
        private readonly List<DetalleFactura> _detalles = new List<DetalleFactura>();
        public IReadOnlyCollection<DetalleFactura> Detalles => _detalles.AsReadOnly();

        // Constructor requerido por EF Core
        private Factura() { }

        public Factura(int clienteId, List<DetalleFactura> detalles)
        {
            ClienteId = clienteId;
            _detalles.AddRange(detalles);
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            // Lógica de dominio para calcular el total
            Total = _detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
        }

        public void AgregarDetalle(DetalleFactura detalle)
        {
            _detalles.Add(detalle);
            CalcularTotal();
        }
    }
}
