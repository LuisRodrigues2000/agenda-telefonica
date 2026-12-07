using System;
using System.Windows.Forms;
using AgendaTelefonica.Application.Services;
using AgendaTelefonica.Domain.Interfaces;
using AgendaTelefonica.Infrastructure.ExternalServices;

namespace AgendaTelefonica.UI
{
    /// <summary>
    /// Ponto de entrada da aplicação desktop.
    /// Realiza a composição manual das dependências (DI simplificada).
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Método principal de inicialização.
        /// </summary>
        [STAThread]
        static void Main()
        {
            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);

            // URL base da API disponibilizada pelo professor
            const string urlBaseApi = "https://app-contatos-api-egacbdgyf8e8g5gg.brazilsouth-01.azurewebsites.net/";

            // Composição das camadas: Infraestrutura → Aplicação → UI
            IAgendaClient client = new AgendaClient(urlBaseApi);
            var appService = new AgendaAppService(client);

            System.Windows.Forms.Application.Run(new Form1(appService));
        }
    }
}
