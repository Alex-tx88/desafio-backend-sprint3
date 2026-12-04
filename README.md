# Sistema de Gestão de Produtos — API REST (.NET 10) & Interface Web

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![MySQL](https://img.shields.io/badge/MySQL-8.4-4479A1?logo=mysql&logoColor=white)](https://www.mysql.com/)
[![JWT](https://img.shields.io/badge/Auth-JWT%20Bearer-000000?logo=jsonwebtokens)](https://jwt.io/)
[![Bootstrap](https://img.shields.io/badge/Frontend-Bootstrap%205-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)

API RESTful completa desenvolvida em **C# / ASP.NET Core Web API (.NET 10)** integrada ao **MySQL** via **Entity Framework Core**, implementando arquitetura em camadas, autenticação com **JWT (JSON Web Token)**, controle de acesso baseado em perfis (**RBAC** — `Admin` e `User`), validação customizada, tratamento global de exceções, documentação interativa com **Swagger/OpenAPI** e interface web responsiva.

* **Repositório Oficial:** https://github.com/alex-tx88/desafio-backend-sprint3

---

## Sumário
1. [Funcionalidades Principais](#1-funcionalidades-principais)
2. [Tecnologias e Pacotes Utilizados](#2-tecnologias-e-pacotes-utilizados)
3. [Arquitetura e Estrutura do Projeto](#3-arquitetura-e-estrutura-do-projeto)
4. [Modelagem do Banco de Dados](#4-modelagem-do-banco-de-dados)
5. [Endpoints da API e Regras de Acesso](#5-endpoints-da-api-e-regras-de-acesso)
6. [Padronização de Respostas e Erros](#6-padronização-de-respostas-e-erros)
7. [Como Executar o Projeto](#7-como-executar-o-projeto)
8. [Testes Automatizados (Postman) e Evidências](#8-testes-automatizados-postman-e-evidências)

---

## 1. Funcionalidades Principais

* **Autenticação e Autorização (JWT + RBAC):**
  * Cadastro público de usuários (`POST /api/Auth/registrar`) com atribuição restrita ao perfil padrão `User` (prevenindo escalação de privilégios).
  * Autenticação (`POST /api/Auth/login`) com geração de token JWT assinado (`HMAC-SHA256`) e senhas criptografadas com `BCrypt`.
  * *Seed* automático na inicialização com contas pré-configuradas para `Admin` e `User`.
* **CRUD Completo de Produtos:**
  * Operações de listagem (`GET`), consulta por ID (`GET /{id}`), cadastro (`POST`), atualização (`PUT /{id}`) e exclusão (`DELETE /{id}`).
  * Leitura liberada para usuários autenticados (`Admin` e `User`) e escrita/exclusão restrita ao perfil `Admin`.
* **Qualidade, Validação e Resiliência:**
  * Validação customizada (`[PrecoValido]`) e Data Annotations nos DTOs.
  * Middleware global (`ExceptionMiddleware`) que intercepta exceções e retorna payloads JSON uniformes (`ErroResponseDTO`) sem expor detalhes internos do servidor.
* **Interface Web Responsiva e Segura:**
  * Frontend em HTML5, CSS3, Bootstrap 5 e JavaScript Vanilla integrado a todos os endpoints da API.
    * Renderização segura via DOM API (`textContent` / `createElement`), reduzindo o risco de **XSS (Cross-Site Scripting)** ao exibir dados externos e evitando a interpretação desses dados como HTML.

---

## 2. Tecnologias e Pacotes Utilizados

| Camada / Finalidade | Tecnologia / Pacote | Versão |
| :--- | :--- | :--- |
| **Linguagem & Runtime** | C# / .NET SDK | `.NET 10` (`net10.0`) |
| **Framework Web** | ASP.NET Core Web API | `10.0` |
| **Provedor MySQL (EF Core)** | `Pomelo.EntityFrameworkCore.MySql` | `9.0.0` |
| **Ferramentas EF Core** | `Microsoft.EntityFrameworkCore.Tools` | `9.0.23` |
| **Design-Time EF Core** | `Microsoft.EntityFrameworkCore.Design` | `9.0.23` |
| **Autenticação JWT** | `Microsoft.AspNetCore.Authentication.JwtBearer` | `10.0.11` |
| **Hash de Senhas** | `BCrypt.Net-Next` | `4.0.3` |
| **Documentação API** | `Swashbuckle.AspNetCore` (Swagger/OpenAPI) | `9.0.6` |
| **Banco de Dados** | MySQL Server & MySQL Workbench | `8.4` |
| **Frontend** | HTML5, CSS3, JavaScript (ES6+) & Bootstrap | `5.3.3` |
| **Testes & Versionamento** | Postman, Git & GitHub | — |

---

## 3. Arquitetura e Estrutura do Projeto

O projeto segue o padrão **Controller $\rightarrow$ Service $\rightarrow$ Repository**, garantindo baixo acoplamento e separação clara de responsabilidades:

```text
desafio-backend-sprint3/
├── SistemaProdutos.API/
│   ├── Controllers/              # Controladores REST (AuthController, ProdutosController)
│   ├── Services/                 # Regras de negócio e tokens (AuthService, ProdutoService, TokenService)
│   ├── Repositories/             # Persistência desacoplada com EF Core (IProdutoRepository, ProdutoRepository, IUsuarioRepository, UsuarioRepository)
│   ├── Models/                   # Entidades de domínio (Produto, Usuario)
│   ├── DTOs/                     # Contratos de entrada/saída e erro padrão (AuthDTOs, ProdutoDTOs, ErroResponseDTO)
│   ├── Validations/              # Atributos de validação customizada (PrecoValidoAttribute)
│   ├── Middlewares/              # Tratamento global de exceções (ExceptionMiddleware)
│   ├── Data/                     # Contexto do banco de dados (AppDbContext)
│   ├── Migrations/               # Histórico de versionamento do banco (4 migrations)
│   ├── Program.cs                # Configuração de DI, JWT, Swagger, CORS e Seed automático
│   ├── appsettings.json          # Configurações não sigilosas da aplicação; credenciais via User Secrets
│   └── SistemaProdutos.API.http  # Arquivo de requisições HTTP para testes rápidos no VS Code
├── Frontend/
│   ├── index.html                # Interface responsiva (Login, Cadastro e Painel CRUD)
│   ├── style.css                 # Ajustes visuais complementares
│   └── app.js                    # Consumo da API REST via Fetch com proteção contra XSS
├── Evidências/
│   ├── Desafio Sprint 3 - SistemaProdutos.postman_collection.json
│   └── evidencia_1.png ... evidencia_22.png
├── Arquitetura_Projeto.md        # Documentação detalhada da arquitetura adotada
├── script_banco.sql              # Script DDL equivalente às migrations do EF Core
└── README.md                     # Documentação principal do projeto
```

---

## 4. Modelagem do Banco de Dados

O banco relacional `desafio_sprint3_db` possui duas entidades principais criadas via **EF Core Migrations** (também disponíveis em `script_banco.sql`):

### Tabela `Usuarios`
| Coluna | Tipo MySQL | Restrições | Descrição |
| :--- | :--- | :--- | :--- |
| `Id` | `INT` | `PK, AUTO_INCREMENT` | Identificador único do usuário |
| `Nome` | `VARCHAR(100)` | `NOT NULL` | Nome completo |
| `Email` | `VARCHAR(150)` | `NOT NULL, UNIQUE` | E-mail de login (normalizado em minúsculas) |
| `SenhaHash` | `VARCHAR(255)` | `NOT NULL` | Hash BCrypt da senha |
| `Role` | `VARCHAR(20)` | `NOT NULL, DEFAULT 'User'` | Perfil de acesso (`Admin` ou `User`) |

### Tabela `Produtos`
| Coluna | Tipo MySQL | Restrições | Descrição |
| :--- | :--- | :--- | :--- |
| `Id` | `INT` | `PK, AUTO_INCREMENT` | Identificador único do produto |
| `Nome` | `VARCHAR(100)` | `NOT NULL` | Nome do produto |
| `Descricao` | `VARCHAR(500)` | `NULL` | Descrição detalhada (opcional) |
| `Preco` | `DECIMAL(10,2)` | `NOT NULL` | Preço unitário (deve ser maior que `0`) |
| `Estoque` | `INT` | `NOT NULL DEFAULT 0` | Quantidade disponível (`>= 0`) |
| `DataCadastro` | `DATETIME(6)` | `NOT NULL DEFAULT CURRENT_TIMESTAMP(6)` | Data e hora de cadastro, com precisão de microssegundos |

---

## 5. Endpoints da API e Regras de Acesso

### Autenticação (`/api/Auth`) — Acesso Público
| Método | Rota | Descrição | Retornos HTTP |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/Auth/registrar` | Cadastra um novo usuário com perfil padrão `User` | `201 Created`, `400 Bad Request` |
| `POST` | `/api/Auth/login` | Autentica credenciais e retorna o token JWT | `200 OK`, `401 Unauthorized` |

### Produtos (`/api/Produtos`) — Requer Header `Authorization: Bearer {token}`
| Método | Rota | Perfil Exigido | Descrição | Retornos HTTP |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/Produtos` | `Admin` ou `User` | Lista todos os produtos cadastrados | `200 OK`, `401` |
| `GET` | `/api/Produtos/{id}` | `Admin` ou `User` | Busca um produto específico pelo ID | `200 OK`, `401`, `404` |
| `POST` | `/api/Produtos` | Apenas `Admin` | Cadastra um novo produto | `201 Created`, `400`, `401`, `403` |
| `PUT` | `/api/Produtos/{id}` | Apenas `Admin` | Atualiza os dados de um produto existente | `204 No Content`, `400`, `401`, `403`, `404` |
| `DELETE` | `/api/Produtos/{id}` | Apenas `Admin` | Remove um produto pelo ID | `204 No Content`, `401`, `403`, `404` |

---

## 6. Padronização de Respostas e Erros

Todas as respostas de erro da aplicação (`400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict` e `500 Internal Server Error`) seguem um contrato JSON único definido por `ErroResponseDTO`:

```json
{
  "status": 400,
  "mensagem": "Dados de entrada inválidos.",
  "erros": [
    "O preço do produto deve ser maior que zero."
  ]
}
```

---

## 7. Como Executar o Projeto

Esta seção apresenta o passo a passo para configurar o banco de dados MySQL, definir as credenciais de acesso e iniciar a API REST localmente.

### 7.1. Pré-requisitos

Antes de iniciar, certifique-se de que os seguintes programas estejam instalados:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [MySQL Server 8.4](https://dev.mysql.com/downloads/mysql/)
- [MySQL Workbench](https://dev.mysql.com/downloads/workbench/)
- [Git](https://git-scm.com/)
- Visual Studio Code ou outra IDE de sua preferência.

Também é necessário instalar a ferramenta de linha de comando do Entity Framework Core:

```powershell
dotnet tool install --global dotnet-ef --version 9.0.23
```

Caso já esteja instalada, não é necessário executar novamente.

### 7.2. Clonar o Repositório

Abra o terminal e execute:

```powershell
git clone https://github.com/alex-tx88/desafio-backend-sprint3.git
cd desafio-backend-sprint3
```

### 7.3. Preparar o Banco de Dados MySQL

1. Abra o MySQL Workbench e conecte-se ao servidor MySQL local.
2. Verifique se o serviço do MySQL está iniciado.
3. Crie o banco de dados utilizado pela aplicação:

```sql
CREATE DATABASE desafio_sprint3_db;
```

**Atenção à porta do MySQL:** a porta padrão do MySQL é `3306`, mas ela pode variar conforme a instalação. Para verificar a porta utilizada, abra as configurações da conexão no MySQL Workbench e consulte o campo **Port**.

Neste projeto, a porta `3309` foi utilizada no ambiente de desenvolvimento original. Caso seu MySQL utilize `3306` ou outra porta, informe o valor correto na string de conexão apresentada a seguir.

### 7.4. Configurar as Credenciais com User Secrets

Entre na pasta da API:

```powershell
cd SistemaProdutos.API
```

A aplicação utiliza o recurso **User Secrets** do ASP.NET Core para armazenar informações sensíveis fora dos arquivos versionados no GitHub.

Configure a conexão com o banco de dados:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3306;Database=desafio_sprint3_db;User=root;Password=SUA_SENHA;"
```

Substitua:

- `3306` pela porta configurada no seu MySQL.
- `root` pelo usuário do MySQL que possui permissão de acesso ao banco.
- `SUA_SENHA` pela senha definida durante a instalação ou configuração do MySQL.

Configure também a chave de assinatura do JWT:

```powershell
dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_SECRETA_FORTE_COM_PELO_MENOS_32_CARACTERES"
```

Configure os parâmetros de identificação do token:

```powershell
dotnet user-secrets set "Jwt:Issuer" "SistemaProdutosAPI"
dotnet user-secrets set "Jwt:Audience" "SistemaProdutosClient"
```

**Importante:** os valores acima são exemplos. Cada pessoa deve utilizar suas próprias credenciais. Não coloque senhas reais ou chaves JWT no `appsettings.json` ou no repositório GitHub.

Para conferir se as configurações foram armazenadas:

```powershell
dotnet user-secrets list
```

### 7.5. Restaurar Dependências e Aplicar as Migrations

Ainda dentro da pasta `SistemaProdutos.API`, execute:

```powershell
dotnet restore
```

Em seguida, aplique as migrations para criar ou atualizar as tabelas no banco de dados:

```powershell
dotnet ef database update
```

Esse comando utiliza o Entity Framework Core para criar a estrutura do banco conforme as migrations existentes no projeto.

O arquivo `script_banco.sql`, localizado na raiz do repositório, também disponibiliza o script SQL equivalente para consulta ou criação manual do esquema.

Para a execução normal do projeto, recomenda-se utilizar as migrations.

### 7.6. Iniciar a API

Ainda dentro da pasta `SistemaProdutos.API`, execute:

```powershell
dotnet run
```

Aguarde a mensagem indicando que a aplicação está escutando na porta configurada.

O projeto utiliza as seguintes URLs:

| Serviço | Endereço |
|---|---|
| API HTTP | http://localhost:5062 |
| Swagger / OpenAPI | http://localhost:5062/swagger |
| API HTTPS | https://localhost:7259 |

**Sobre a porta 5062:** ela está definida no arquivo `Properties/launchSettings.json`. Portanto, ao executar `dotnet run` utilizando os perfis configurados do projeto, a API será iniciada nessa porta.

Mantenha o terminal aberto enquanto estiver utilizando a API. Para encerrá-la, pressione `Ctrl + C`.

### 7.7. Acessar a Interface Web

Com a API em execução:

1. Abra a pasta `Frontend`.
2. Abra o arquivo `index.html` no navegador ou utilize a extensão Live Server do Visual Studio Code.
3. A interface consumirá a API através do endereço `http://localhost:5062/api`.

### 7.8. Contas de Acesso para Demonstração

Na primeira inicialização, a aplicação executa um Seed automático que cria duas contas de demonstração caso ainda não existam usuários cadastrados.

| Perfil | E-mail | Senha | Permissões |
|---|---|---|---|
| Administrador (`Admin`) | `admin@teste.com` | `User123!` | Visualizar, cadastrar, editar e excluir produtos |
| Usuário padrão (`User`) | `user@teste.com` | `User123!` | Apenas visualizar produtos |

Essas contas são destinadas exclusivamente à demonstração acadêmica do projeto.

Também é possível cadastrar novos usuários pela rota `POST /api/Auth/registrar`. Novos cadastros recebem automaticamente o perfil padrão `User`.

### 7.9. Acessar a Documentação Swagger

Após iniciar a API, acesse:

http://localhost:5062/swagger

No Swagger é possível consultar os endpoints, visualizar os modelos de requisição e resposta e executar operações diretamente na API.

Para testar as rotas protegidas:

1. Execute `POST /api/Auth/login` com as credenciais de uma das contas de demonstração.
2. Copie o token JWT retornado.
3. Clique no botão **Authorize** no Swagger.
4. Informe o token no campo de autorização.
5. Confirme a autorização para executar as rotas protegidas.

O perfil `Admin` possui permissão para realizar todas as operações do CRUD. O perfil `User` possui acesso somente à consulta dos produtos.

**Observação:** caso ocorra erro de conexão com o banco de dados, verifique se o MySQL está ativo, se a porta informada na string de conexão está correta e se o usuário e a senha possuem permissão para acessar o banco `desafio_sprint3_db`.

## 8. Testes Automatizados (Postman) e Evidências

* **Coleção Postman:** Importe o arquivo `Evidências/Desafio Sprint 3 - SistemaProdutos.postman_collection.json` no Postman e execute o **Collection Runner**. A suíte contém 12 requisições organizadas em 3 pastas (*Autenticação*, *Produtos CRUD* e *Cenários de Erro 400/401/403/404*) com scripts de asserção automatizados (`pm.test`).
* **Evidências Visuais:** A pasta `Evidências/` reúne 22 capturas de tela (`evidencia_1.png` a `evidencia_22.png`) comprovando o funcionamento do Frontend, proteção XSS, controle de acesso por perfil, Swagger, Postman e persistência no MySQL Workbench.