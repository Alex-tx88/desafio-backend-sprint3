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
│   ├── Migrations/               # Histórico de versionamento do banco (InitialCreate, AjustaTamanhoColunasEDescricaoOpcional)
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
| `Estoque` | `INT` | `NOT NULL` | Quantidade disponível (`>= 0`) |
| `DataCadastro` | `DATETIME(6)` | `NOT NULL` | Data/hora UTC de criação do registro |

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

### Pré-requisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* [MySQL Server 8.4](https://dev.mysql.com/downloads/mysql/) e MySQL Workbench
* Ferramenta CLI do Entity Framework Core:
  ```powershell
  dotnet tool install --global dotnet-ef --version 9.0.23
  ```

### Passo 1 — Clonar o Repositório
```powershell
git clone https://github.com/alex-tx88/desafio-backend-sprint3.git
cd desafio-backend-sprint3
```

### Passo 2 — Configurar o Banco de Dados e as Credenciais

1. Certifique-se de que o serviço do MySQL esteja ativo.
2. Crie o banco de dados `desafio_sprint3_db` no MySQL Workbench, caso ainda não exista.
3. Entre na pasta da API:

```powershell
cd SistemaProdutos.API
```

4. Configure as credenciais usando User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Port=3309;Database=desafio_sprint3_db;User=root;Password=SUA_SENHA;"
dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_JWT_FORTE"
dotnet user-secrets set "Jwt:Issuer" "SistemaProdutosAPI"
dotnet user-secrets set "Jwt:Audience" "SistemaProdutosClient"
```

**Observação:** substitua os valores de exemplo pelas credenciais do seu ambiente. Se o MySQL estiver utilizando a porta 3306, ajuste a string de conexão.

5. Aplique as migrations para criar ou atualizar as tabelas:

```powershell
dotnet ef database update
```

O arquivo `script_banco.sql` também está disponível como alternativa para criação manual do esquema pelo MySQL Workbench. Utilize um método ou outro para preparar um banco vazio, evitando executar os dois processos de criação no mesmo banco.

As credenciais são armazenadas localmente pelo User Secrets e não precisam ser adicionadas ao repositório.

### Passo 3 — Iniciar a API (.NET 10)
Dentro da pasta `SistemaProdutos.API`, execute:
```powershell
dotnet run
```
* **URL Base da API:** `http://localhost:5062`
* **Documentação Swagger:** `http://localhost:5062/swagger`

### Passo 4 — Acessar a Interface Web (Frontend)
1. Abra o arquivo `Frontend/index.html` diretamente no navegador (ou via *Live Server*).
2. Utilize uma das contas criadas automaticamente pelo *Seed* inicial ou cadastre um novo usuário pela aba **Criar Conta**:

| Perfil | E-mail | Senha | Permissões |
| :--- | :--- | :--- | :--- |
| **Administrador (`Admin`)** | `admin@teste.com` | `User123!` | Visualizar, cadastrar, editar e excluir produtos |
| **Usuário Padrão (`User`)** | `user@teste.com` | `User123!` | Apenas visualizar produtos (somente leitura) |

---

## 8. Testes Automatizados (Postman) e Evidências

* **Coleção Postman:** Importe o arquivo `Evidências/Desafio Sprint 3 - SistemaProdutos.postman_collection.json` no Postman e execute o **Collection Runner**. A suíte contém 12 requisições organizadas em 3 pastas (*Autenticação*, *Produtos CRUD* e *Cenários de Erro 400/401/403/404*) com scripts de asserção automatizados (`pm.test`).
* **Evidências Visuais:** A pasta `Evidências/` reúne 22 capturas de tela (`evidencia_1.png` a `evidencia_22.png`) comprovando o funcionamento do Frontend, proteção XSS, controle de acesso por perfil, Swagger, Postman e persistência no MySQL Workbench.