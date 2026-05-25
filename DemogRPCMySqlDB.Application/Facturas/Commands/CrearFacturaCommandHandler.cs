using DemogRPCMySqlDB.Domain.Entities;
using DemogRPCMySqlDB.Domain.Repositories;
using MediatR;

namespace DemogRPCMySqlDB.Application.Facturas.Commands
{
    public class CrearFacturaCommandHandler(IRepository<Factura> facturaRepository) : IRequestHandler<CrearFacturaCommand, int>
    {
        private readonly IRepository<Factura> _facturaRepository = facturaRepository;

        public async Task<int> Handle(CrearFacturaCommand request, CancellationToken cancellationToken)
        {
            // 1. Mapeo de DTO a Entidades de Dominio
            var detallesDominio = request.Detalles
                .Select(d => new DetalleFactura(d.ProductoId, d.Cantidad, d.PrecioUnitario))
                .ToList();

            var nuevaFactura = new Factura(request.ClienteId, detallesDominio);

            // 2. Ejecución de la lógica de dominio y persistencia
            await _facturaRepository.AddAsync(nuevaFactura);

            // 3. Retorno
            return nuevaFactura.Id;
        }
    }
}
