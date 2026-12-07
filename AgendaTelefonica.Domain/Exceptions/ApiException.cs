using System;

namespace AgendaTelefonica.Domain.Exceptions
{
    /// <summary>
    /// Exceção lançada quando a API retorna um erro tratado ou código HTTP de falha.
    /// </summary>
    public class ApiException : Exception
    {
        /// <summary>
        /// Inicializa uma nova instância da classe <see cref="ApiException"/>.
        /// </summary>
        /// <param name="mensagem">Descrição do erro retornado pela API.</param>
        public ApiException(string mensagem) : base(mensagem) { }
    }
}
