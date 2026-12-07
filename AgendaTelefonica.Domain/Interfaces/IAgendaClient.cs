using System.Collections.Generic;
using System.Threading.Tasks;
using AgendaTelefonica.Domain.Entities;

namespace AgendaTelefonica.Domain.Interfaces
{
    /// <summary>
    /// Contrato para comunicação com a API REST de contatos.
    /// </summary>
    public interface IAgendaClient
    {
        /// <summary>
        /// Obtém todos os contatos ordenados por nome.
        /// </summary>
        /// <returns>Lista de contatos.</returns>
        Task<List<Contato>> ListarAsync();

        /// <summary>
        /// Busca um contato específico pelo identificador.
        /// </summary>
        /// <param name="id">Identificador único do contato.</param>
        /// <returns>Contato encontrado.</returns>
        Task<Contato> BuscarAsync(int id);

        /// <summary>
        /// Cadastra um novo contato na agenda.
        /// </summary>
        /// <param name="contato">Dados do contato a ser criado.</param>
        /// <returns>Contato criado com o Id atribuído.</returns>
        Task<Contato> CriarAsync(Contato contato);

        /// <summary>
        /// Atualiza os dados de um contato existente.
        /// </summary>
        /// <param name="id">Identificador do contato.</param>
        /// <param name="contato">Novos dados do contato.</param>
        /// <returns>Contato atualizado.</returns>
        Task<Contato> AtualizarAsync(int id, Contato contato);

        /// <summary>
        /// Remove um contato da agenda pelo identificador.
        /// </summary>
        /// <param name="id">Identificador único do contato.</param>
        Task ExcluirAsync(int id);
    }
}
