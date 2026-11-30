using SportReserve.Cliente.Formularios;

namespace SportReserve.Cliente
{
    internal static class Program
    {
        /// <summary>Punto de entrada del cliente.</summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}
