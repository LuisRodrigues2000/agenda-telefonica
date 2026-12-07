using System;

namespace AgendaTelefonica.Application.Exceptions
{
    /// <summary>
    /// Exceção lançada quando uma regra de validação da camada de aplicação é violada.
    /// Evita chamadas desnecessárias à API quando os dados de entrada já estão incorretos.
    /// </summary>
    public class ValidacaoAppException : Exception
    {
        /// <summary>
        /// Inicializa uma nova instância da classe <see cref="ValidacaoAppException"/>.
        /// </summary>
        /// <param name="mensagem">Descrição do problema de validação.</param>
        public ValidacaoAppException(string mensagem) : base(mensagem) { }
    }
}
    