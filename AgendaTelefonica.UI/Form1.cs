using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using AgendaTelefonica.Application.Exceptions;
using AgendaTelefonica.Application.Interfaces;
using AgendaTelefonica.Domain.Entities;
using AgendaTelefonica.Domain.Exceptions;

namespace AgendaTelefonica.UI
{
    /// <summary>
    /// Formulário principal da Agenda Telefônica.
    /// Responsável pela interação com o usuário e acionamento das operações de CRUD.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly IAgendaAppService _appService;

        /// <summary>
        /// Inicializa o formulário injetando o serviço de aplicação.
        /// </summary>
        /// <param name="appService">Serviço de aplicação que orquestra as chamadas à API.</param>
        public Form1(IAgendaAppService appService)
        {
            _appService = appService ?? throw new ArgumentNullException(nameof(appService));
            InitializeComponent();
        }

        /// <summary>
        /// Evento disparado ao carregar o formulário. Lista os contatos automaticamente.
        /// </summary>
        private async void Form1_Load(object sender, EventArgs e)
        {
            await CarregarContatosAsync();
        }

        /// <summary>
        /// Preenche os campos do formulário quando o usuário clica em uma linha do grid.
        /// </summary>
        private void dgvContatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvContatos.Rows[e.RowIndex].DataBoundItem is not Contato contato)
                return;

            txtId.Text = contato.Id.ToString();
            txtNome.Text = contato.Nome;
            txtTelefone.Text = contato.Telefone;
            txtEmail.Text = contato.Email ?? string.Empty;
        }

        /// <summary>
        /// Limpa os campos para permitir o cadastro de um novo contato.
        /// </summary>
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampos();
            txtNome.Focus();
        }

        /// <summary>
        /// Envia um novo contato para a API após validação na camada de aplicação.
        /// </summary>
        private async void btnCadastrar_Click(object sender, EventArgs e)
        {
            await ExecutarOperacaoAsync(async () =>
            {
                var contato = new Contato
                {
                    Nome = txtNome.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
                };

                var criado = await _appService.CadastrarAsync(contato);
                MessageBox.Show(
                    $"Contato '{criado.Nome}' cadastrado com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimparCampos();
                await CarregarContatosAsync();
            });
        }

        /// <summary>
        /// Atualiza o contato previamente selecionado na API.
        /// </summary>
        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            await ExecutarOperacaoAsync(async () =>
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                {
                    MessageBox.Show(
                        "Selecione um contato existente na lista para atualizar.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var contato = new Contato
                {
                    Id = id,
                    Nome = txtNome.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim()
                };

                var atualizado = await _appService.AtualizarAsync(contato);
                MessageBox.Show(
                    $"Contato '{atualizado.Nome}' atualizado com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimparCampos();
                await CarregarContatosAsync();
            });
        }

        /// <summary>
        /// Remove o contato selecionado após confirmação do usuário.
        /// </summary>
        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            await ExecutarOperacaoAsync(async () =>
            {
                if (!int.TryParse(txtId.Text, out int id) || id <= 0)
                {
                    MessageBox.Show(
                        "Selecione um contato para excluir.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var confirmacao = MessageBox.Show(
                    "Deseja realmente excluir este contato?",
                    "Confirmação de Exclusão",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacao != DialogResult.Yes)
                    return;

                await _appService.ExcluirAsync(id);
                MessageBox.Show(
                    "Contato excluído com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimparCampos();
                await CarregarContatosAsync();
            });
        }

        /// <summary>
        /// Recarrega manualmente a lista de contatos da API.
        /// </summary>
        private async void btnRecarregar_Click(object sender, EventArgs e)
        {
            await CarregarContatosAsync();
        }

        /// <summary>
        /// Obtém todos os contatos da API e exibe no DataGridView.
        /// </summary>
        private async Task CarregarContatosAsync()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                btnRecarregar.Enabled = false;

                var contatos = await _appService.ListarTodosAsync();

                dgvContatos.DataSource = null;
                dgvContatos.DataSource = contatos;

                if (dgvContatos.Columns["Id"] != null)
                    dgvContatos.Columns["Id"].Width = 60;
            }
            catch (Exception ex)
            {
                TratarErro(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnRecarregar.Enabled = true;
            }
        }

        /// <summary>
        /// Limpa os campos de entrada e a seleção do grid.
        /// </summary>
        private void LimparCampos()
        {
            txtId.Clear();
            txtNome.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            dgvContatos.ClearSelection();
        }

        /// <summary>
        /// Executa uma operação assíncrona encapsulando o tratamento de erros.
        /// </summary>
        /// <param name="operacao">Ação assíncrona a ser executada.</param>
        private async Task ExecutarOperacaoAsync(Func<Task> operacao)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                await operacao();
            }
            catch (Exception ex)
            {
                TratarErro(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>
        /// Exibe mensagem amigável ao usuário de acordo com o tipo de exceção.
        /// </summary>
        /// <param name="ex">Exceção capturada.</param>
        private static void TratarErro(Exception ex)
        {
            string mensagem = ex switch
            {
                ValidacaoAppException => ex.Message,
                ApiException => $"Erro retornado pela API: {ex.Message}",
                HttpRequestException => $"Falha de conexão com o servidor. Verifique sua rede.\nDetalhes: {ex.Message}",
                _ => $"Ocorreu um erro inesperado: {ex.Message}"
            };

            MessageBox.Show(mensagem, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
