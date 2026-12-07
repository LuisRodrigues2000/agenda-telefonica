# 📇 Agenda Telefônica

Aplicação desktop de agenda de contatos desenvolvida em **C# (.NET 8)** com **Windows Forms**, consumindo uma **API REST** via HTTP. Projeto desenvolvido como atividade prática de informática, com foco em **arquitetura em camadas** e boas práticas de desenvolvimento.

---

## ✨ Funcionalidades

- ✅ **Listagem** de contatos ordenados por nome (`GET /api/contatos`)
- ✅ **Cadastro** de novos contatos (`POST /api/contatos`)
- ✅ **Edição** de contatos existentes (`PUT /api/contatos/{id}`)
- ✅ **Exclusão** com confirmação (`DELETE /api/contatos/{id}`)
- ✅ **Tratamento de erros** da API e de rede, com mensagens amigáveis ao usuário
- ✅ **Interface moderna e minimalista** construída com Guna UI2

---

## 🛠️ Tecnologias Utilizadas

| Tecnologia | Uso |
|---|---|
| **C# / .NET 10** | Linguagem e runtime da aplicação |
| **Windows Forms** | Interface gráfica desktop |
| **Guna UI2** | Componentes visuais modernos (botões, caixas de texto, grid) |
| **HttpClient** | Comunicação HTTP com a API |
| **System.Net.Http.Json** | Serialização/desserialização JSON |
| **System.Text.Json** | Configuração de JSON (camelCase, case-insensitive) |

---

## 🏗️ Arquitetura em Camadas

O projeto segue o padrão de **arquitetura em camadas**, com responsabilidades bem definidas:

| Camada | Projeto | Responsabilidade |
|---|---|---|
| **Domain** | `AgendaTelefonica.Domain` | Entidades (`Contato`), contratos (`IAgendaClient`) e exceções de domínio (`ApiException`) |
| **Infrastructure** | `AgendaTelefonica.Infrastructure` | Comunicação HTTP com a API (`AgendaClient`) |
| **Application** | `AgendaTelefonica.Application` | Orquestração, validações de entrada e regras de aplicação (`AgendaAppService`) |
| **UI** | `AgendaTelefonica.UI` | Interface gráfica (Windows Forms + Guna UI2) |

**Fluxo de dependências:**

```
UI → Application → Domain ← Infrastructure
```

A camada `Application` não conhece a `Infrastructure`: ela recebe a dependência pela interface `IAgendaClient`, promovendo baixo acoplamento e facilidade de testes.

---

## 📁 Estrutura de Pastas

```
AgendaTelefonica.sln
├── AgendaTelefonica.Domain
│   ├── Entities/
│   │   └── Contato.cs
│   ├── Exceptions/
│   │   └── ApiException.cs
│   └── Interfaces/
│       └── IAgendaClient.cs
├── AgendaTelefonica.Infrastructure
│   ├── ExternalServices/
│   │   └── AgendaClient.cs
│   └── Models/
│       └── ErroApi.cs
├── AgendaTelefonica.Application
│   ├── Exceptions/
│   │   └── ValidacaoAppException.cs
│   ├── Interfaces/
│   │   └── IAgendaAppService.cs
│   └── Services/
│       └── AgendaAppService.cs
└── AgendaTelefonica.UI
    ├── Program.cs
    ├── Form1.cs
    ├── Form1.Designer.cs
    └── Form1.resx
```

---

## 🚀 Como Executar

### Pré-requisitos

- **Visual Studio Insiders** (ou superior)
- **.NET 10 SDK**
- Pacote NuGet **`Guna.UI2.WinForms`**

### Passo a passo

1. Clone o repositório:

```
git clone https://github.com/SEU_USUARIO/agenda-telefonica.git
```

2. Abra a solução `AgendaTelefonica.sln` no Visual Studio.

3. Instale o pacote Guna (caso não esteja instalado):

```
Install-Package Guna.UI2.WinForms
```

4. Compile e execute (tecla **F5**).

> **Nota:** a URL base da API está configurada no arquivo `AgendaTelefonica.UI/Program.cs`, na constante `urlBaseApi`.

---

## 🌐 API Utilizada

| Tipo | Valor |
|---|---|
| **URL Base** | `https://app-contatos-api-egacbdgyf8e8g5gg.brazilsouth-01.azurewebsites.net/` |
| **Documentação** | `.../docs/` (Swagger UI) |

### Endpoints

| Método | Rota | Descrição |
|---|---|---|
| `GET` | `/api/contatos` | Lista todos os contatos ordenados por nome |
| `POST` | `/api/contatos` | Cria um novo contato |
| `PUT` | `/api/contatos/{id}` | Atualiza um contato existente |
| `DELETE` | `/api/contatos/{id}` | Exclui um contato |

---

## 🧩 Modelo de Dados — Contato

```csharp
public class Contato
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string? Email { get; set; }
}
```

---

## ⚙️ Configurações Técnicas Relevantes

- **Serialização**: as propriedades são enviadas em `camelCase` (`PropertyNamingPolicy = JsonNamingPolicy.CamelCase`) para atender ao contrato da API.
- **Desserialização**: `PropertyNameCaseInsensitive = true` para leitura tolerante a variações de caixa.
- **Async/Await**: todas as chamadas HTTP são assíncronas, mantendo a interface responsiva.
- **Tratamento de erros**: falhas de rede e mensagens retornadas pela API são capturadas e exibidas em `MessageBox`, sem quebrar o fluxo da aplicação.

---

## ✅ Critérios de Avaliação Atendidos

| Critério | Peso | Implementado em |
|---|---|---|
| Listagem e seleção de contatos (GET) | 2,0 | `Form1_Load`, `btnRecarregar`, `dgvContatos_CellClick` |
| Cadastro de novos contatos (POST) | 2,0 | `btnCadastrar_Click` |
| Edição de contatos existentes (PUT) | 2,0 | `btnAtualizar_Click` |
| Exclusão com confirmação (DELETE) | 1,5 | `btnExcluir_Click` |
| Tratamento de erros da API | 1,5 | `TratarErro` + `ApiException` / `ValidacaoAppException` |
| Organização do código e usabilidade | 1,0 | Arquitetura em 4 camadas + interface Guna UI2 |

---

## 👤 Autor

Desenvolvido por **Luis** como atividade prática do curso de informática.
