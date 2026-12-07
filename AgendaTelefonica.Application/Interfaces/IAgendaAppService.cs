using System.Collections.Generic;
using System.Threading.Tasks;
using AgendaTelefonica.Domain.Entities;

namespace AgendaTelefonica.Application.Interfaces
{
    /// <summary>
    /// Contrato da camada de aplicação responsável pelas operações da agenda telefônica.
    /// Abstrai a comunicação com a infraestrutura e expõe apenas o necessário para a UI.
    /// </summary>
    public interface IAgendaAppService
    {
        /// <summary>
        /// Retorna todos os contatos cadastrados, ordenados por nome.
        /// </summary>
        /// <returns>Lista de contatos.</returns>
        Task<List<Contato>> ListarTodosAsync();

        /// <summary>
        /// Consulta um contato específico pelo identificador.
        /// </summary>
        /// <param name="id">Identificador único do contato.</param>
        /// <returns>Contato localizado.</returns>
        Task<Contato> ObterPorIdAsync(int id);

        /// <summary>
        /// Cadastra um novo contato após validar os dados de entrada.
        /// </summary>
        /// <param name="contato">Dados do contato a ser criado.</param>
        /// <returns>Contato criado com o Id gerado.</returns>
        Task<Contato> CadastrarAsync(Contato contato);

        /// <summary>
        /// Atualiza os dados de um contato existente.
        /// </summary>
        /// <param name="contato">Dados do contato (Id deve estar preenchido).</param>
        /// <returns>Contato atualizado.</returns>
        Task<Contato> AtualizarAsync(Contato contato);

        /// <summary>
        /// Remove um contato da agenda.
        /// </summary>
        /// <param name="id">Identificador do contato a ser excluído.</param>
        Task ExcluirAsync(int id);
    }
}
