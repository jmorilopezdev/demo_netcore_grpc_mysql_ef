namespace DemogRPCMySqlDB.Domain.Entities
{
    public class Cliente
    {
        public int Id { get; private set; }
        public string Nombre { get; private set; }
        public string Email { get; private set; }

        // Constructor requerido por EF Core
        private Cliente() { }

        public Cliente(string nombre, string email)
        {
            Nombre = nombre;
            Email = email;
        }

        public void ActualizarDatos(string nombre, string email)
        {
            Nombre = nombre;
            Email = email;
        }
    }
}
