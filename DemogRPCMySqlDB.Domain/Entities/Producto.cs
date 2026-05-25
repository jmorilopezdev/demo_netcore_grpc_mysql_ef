namespace DemogRPCMySqlDB.Domain.Entities
{
    public class Producto
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; }
        public string Descripcion { get; private set; }
        public decimal Precio { get; private set; }
        public int Stock { get; private set; }

        // Constructor requerido por EF Core
        private Producto() { }

        public Producto(string nombre, string descripcion, decimal precio, int stock)
        {
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
            Stock = stock;
        }

        // Método de Dominio para actualizar el precio
        public void ActualizarPrecio(decimal nuevoPrecio)
        {
            if (nuevoPrecio <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor a cero.", nameof(nuevoPrecio));
            }
            Precio = nuevoPrecio;
        }

        // Método de Dominio para ajustar el stock (ejemplo de lógica de negocio)
        public void ReducirStock(int cantidad)
        {
            if (Stock < cantidad)
            {
                throw new InvalidOperationException("Stock insuficiente para realizar la operación.");
            }
            Stock -= cantidad;
        }
    }
}
