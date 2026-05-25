using MediatR;

namespace DemogRPCMySqlDB.Application.Facturas.Commands
{
    public class CrearFacturaCommand : IRequest<int>
    {
        public int ClienteId { get; set; }
        public List<DetalleFacturaDto> Detalles { get; set; }

        public class DetalleFacturaDto
        {
            public int ProductoId { get; set; }
            public int Cantidad { get; set; }
            public decimal PrecioUnitario { get; set; }
        }
    }
}
