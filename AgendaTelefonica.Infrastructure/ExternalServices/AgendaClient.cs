using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using AgendaTelefonica.Domain.Entities;
using AgendaTelefonica.Domain.Exceptions;
using AgendaTelefonica.Domain.Interfaces;
using AgendaTelefonica.Infrastructure.Models;

namespace AgendaTelefonica.Infrastructure.ExternalServices
{
    /// <summary>
    /// Implementação do cliente HTTP para consumo da API de Agenda Telefônica.
    /// </summary>
    public class AgendaClient : IAgendaClient, IDisposable
    {
        private readonly HttpClient _http;

        /// <summary>
        /// Opções compartilhadas para serialização e desserialização JSON.
        /// <para>
        /// <see cref="JsonSerializerOptions.PropertyNameCaseInsensitive"/> garante que a leitura funcione
        /// mesmo se a API retornar nomes em caixa diferente.
        /// </para>
        /// <para>
        /// <see cref="JsonSerializerOptions.PropertyNamingPolicy"/> converte as propriedades C# (PascalCase)
        /// para o formato esperado pela API (camelCase) no envio.
        /// </para>
        /// </summary>
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        /// <summary>
        /// Inicializa o cliente apontando para a URL base da API.
        /// </summary>
        /// <param name="baseUrl">Endereço raiz da API. Ex: https://app-contatos-api-...azurewebsites.net/</param>
        public AgendaClient(string baseUrl)
        {
            _http = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };
        }

        /// <inheritdoc />
        public async Task<List<Contato>> ListarAsync()
        {
            var resposta = await _http.GetAsync("api/contatos");
            await GarantirSucesso(resposta);
            return await resposta.Content.ReadFromJsonAsync<List<Contato>>(_jsonOptions) ?? new List<Contato>();
        }

        /// <inheritdoc />
        public async Task<Contato> BuscarAsync(int id)
        {
            var resposta = await _http.GetAsync($"api/contatos/{id}");
            await GarantirSucesso(resposta);
            return (await resposta.Content.ReadFromJsonAsync<Contato>(_jsonOptions))!;
        }

        /// <inheritdoc />
        public async Task<Contato> CriarAsync(Contato contato)
        {
            var resposta = await _http.PostAsJsonAsync("api/contatos", contato, _jsonOptions);
            await GarantirSucesso(resposta);
            return (await resposta.Content.ReadFromJsonAsync<Contato>(_jsonOptions))!;
        }

        /// <inheritdoc />
        public async Task<Contato> AtualizarAsync(int id, Contato contato)
        {
            var resposta = await _http.PutAsJsonAsync($"api/contatos/{id}", contato, _jsonOptions);
            await GarantirSucesso(resposta);
            return (await resposta.Content.ReadFromJsonAsync<Contato>(_jsonOptions))!;
        }

        /// <inheritdoc />
        public async Task ExcluirAsync(int id)
        {
            var resposta = await _http.DeleteAsync($"api/contatos/{id}");
            await GarantirSucesso(resposta);
        }

        /// <summary>
        /// Valida a resposta HTTP. Se não for bem-sucedida, extrai a mensagem de erro e lança <see cref="ApiException"/>.
        /// </summary>
        /// <param name="resposta">Objeto de resposta HTTP.</param>
        private static async Task GarantirSucesso(HttpResponseMessage resposta)
        {
            if (resposta.IsSuccessStatusCode)
                return;

            var erro = await resposta.Content.ReadFromJsonAsync<ErroApi>(_jsonOptions);
            var mensagem = erro?.Erro ?? $"Erro HTTP {(int)resposta.StatusCode}";

            throw new ApiException(mensagem);
        }

        /// <summary>
        /// Libera os recursos do HttpClient.
        /// </summary>
        public void Dispose()
        {
            _http.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
