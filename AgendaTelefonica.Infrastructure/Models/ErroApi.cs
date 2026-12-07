namespace AgendaTelefonica.Infrastructure.Models
{
    /// <summary>
    /// Modelo auxiliar para desserializar o JSON de erro retornado pela API.
    /// </summary>
    internal class ErroApi
    {
        /// <summary>
        /// Mensagem descritiva do erro enviada pelo servidor.
        /// </summary>
        public string Erro { get; set; } = string.Empty;
    }
}
