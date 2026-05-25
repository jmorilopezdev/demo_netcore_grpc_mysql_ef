namespace DemogRPCMySqlDB.Domain.Entities
{
    public class DetalleFactura
    {
        public int Id { get; private set; }
        public int FacturaId { get; private set; }
        public int ProductoId { get; private set; }
        public int Cantidad { get; private set; }
        public decimal PrecioUnitario { get; private set; }

        public Producto Producto { get; private set; } // Propiedad de Navegación

        // Constructor requerido por EF Core
        private DetalleFactura() { }

        public DetalleFactura(int productoId, int cantidad, decimal precioUnitario)
        {
            ProductoId = productoId;
            Cantidad = cantidad;
            PrecioUnitario = precioUnitario;
        }
    }
}
