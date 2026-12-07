using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgendaTelefonica.Application.Exceptions;
using AgendaTelefonica.Application.Interfaces;
using AgendaTelefonica.Domain.Entities;
using AgendaTelefonica.Domain.Interfaces;

namespace AgendaTelefonica.Application.Services
{
    /// <summary>
    /// Serviço de aplicação que implementa as operações de CRUD da agenda,
    /// aplicando validações de entrada antes de delegar chamadas ao cliente da API.
    /// </summary>
    public class AgendaAppService : IAgendaAppService
    {
        private readonly IAgendaClient _client;

        /// <summary>
        /// Inicializa o serviço injetando a dependência do cliente da API.
        /// </summary>
        /// <param name="client">Implementação de <see cref="IAgendaClient"/>.</param>
        /// <exception cref="ArgumentNullException">Lançada quando o cliente for nulo.</exception>
        public AgendaAppService(IAgendaClient client)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
        }

        /// <inheritdoc />
        public async Task<List<Contato>> ListarTodosAsync()
        {
            return await _client.ListarAsync();
        }

        /// <inheritdoc />
        public async Task<Contato> ObterPorIdAsync(int id)
        {
            ValidarIdPositivo(id);
            return await _client.BuscarAsync(id);
        }

        /// <inheritdoc />
        public async Task<Contato> CadastrarAsync(Contato contato)
        {
            ValidarContato(contato);
            return await _client.CriarAsync(contato);
        }

        /// <inheritdoc />
        public async Task<Contato> AtualizarAsync(Contato contato)
        {
            if (contato is null)
                throw new ValidacaoAppException("Os dados do contato não foram informados.");

            ValidarIdPositivo(contato.Id);
            ValidarContato(contato);

            return await _client.AtualizarAsync(contato.Id, contato);
        }

        /// <inheritdoc />
        public async Task ExcluirAsync(int id)
        {
            ValidarIdPositivo(id);
            await _client.ExcluirAsync(id);
        }

        /// <summary>
        /// Garante que o identificador seja um número positivo.
        /// </summary>
        /// <param name="id">Identificador a ser validado.</param>
        private static void ValidarIdPositivo(int id)
        {
            if (id <= 0)
                throw new ValidacaoAppException("É necessário selecionar um contato válido.");
        }

        /// <summary>
        /// Valida os campos obrigatórios de um contato antes do envio à API.
        /// </summary>
        /// <param name="contato">Entidade a ser validada.</param>
        private static void ValidarContato(Contato contato)
        {
            if (contato is null)
                throw new ValidacaoAppException("Os dados do contato não foram informados.");

            if (string.IsNullOrWhiteSpace(contato.Nome))
                throw new ValidacaoAppException("O nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(contato.Telefone))
                throw new ValidacaoAppException("O telefone é obrigatório.");

            // Validação simples de formato de e-mail, apenas se for preenchido
            if (!string.IsNullOrWhiteSpace(contato.Email) && !contato.Email.Contains("@"))
                throw new ValidacaoAppException("O e-mail informado não contém um formato válido.");
        }
    }
}
