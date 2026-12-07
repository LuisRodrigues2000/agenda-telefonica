using System;

namespace AgendaTelefonica.Domain.Entities
{
    /// <summary>
    /// Representa um contato na agenda telefônica.
    /// </summary>
    public class Contato
    {
        /// <summary>
        /// Obtém ou define o identificador único do contato.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Obtém ou define o nome completo do contato.
        /// </summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>
        /// Obtém ou define o número de telefone do contato.
        /// </summary>
        public string Telefone { get; set; } = string.Empty;

        /// <summary>
        /// Obtém ou define o endereço de e-mail do contato (opcional).
        /// </summary>
        public string? Email { get; set; }
    }
}
