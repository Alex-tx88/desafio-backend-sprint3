# Arquitetura do Projeto — Sistema de Gestão de Produtos

## Repositório GitHub
* https://github.com/alex-tx88/desafio-backend-sprint3

## Visão Geral
A aplicação adota uma arquitetura em camadas com separação clara de responsabilidades, desacoplando regras de negócio, acesso a dados, validação de entrada, tratamento global de exceções e apresentação.

## Estrutura de Diretórios

```text
desafio-backend-sprint3/
├── SistemaProdutos.API/
│   ├── Controllers/         # Endpoints REST (AuthController, ProdutosController)
│   ├── Services/            # Regras de negócio e geração de JWT (AuthService, ProdutoService, TokenService)
│   ├── Repositories/        # Abstração de persistência com EF Core (IProdutoRepository, ProdutoRepository, IUsuarioRepository, UsuarioRepository)
│   ├── Models/              # Entidades mapeadas para o MySQL (Produto, Usuario)
│   ├── DTOs/                # Contratos de entrada/saída e erro padronizado (ErroResponseDTO)
│   ├── Validations/         # Validações customizadas (PrecoValidoAttribute)
│   ├── Middlewares/         # Tratamento global de exceções (ExceptionMiddleware)
│   ├── Data/                # Contexto do Entity Framework Core (AppDbContext)
│   └── Migrations/          # Histórico de versionamento do schema do banco
├── Frontend/                # Interface web responsiva em Bootstrap (index.html, style.css, app.js)
├── Evidências/              # Prints de validação e coleção automatizada do Postman
├── script_banco.sql         # Script DDL equivalente às migrations
└── README.md                # Guia de instalação e execução
```

## Modelagem do Banco de Dados (MySQL 8.4)
* **Tabela `Usuarios`:** `Id` (`INT PK`), `Nome` (`VARCHAR(100) NOT NULL`), `Email` (`VARCHAR(150) NOT NULL UNIQUE`), `SenhaHash` (`VARCHAR(255) NOT NULL`), `Role` (`VARCHAR(20) NOT NULL`).
* **Tabela `Produtos`:** `Id` (`INT PK`), `Nome` (`VARCHAR(100) NOT NULL`), `Descricao` (`VARCHAR(500) NULL`), `Preco` (`DECIMAL(10,2) NOT NULL`), `Estoque` (`INT NOT NULL`), `DataCadastro` (`DATETIME(6) NOT NULL`).

## Segurança e Padronização
* **Autenticação & RBAC:** Tokens JWT assinados com HMAC-SHA256. O endpoint público `POST /api/Auth/registrar` atribui exclusivamente o perfil `User`, enquanto operações de escrita (`POST`, `PUT`, `DELETE`) em `/api/Produtos` exigem perfil `Admin`.
* **Respostas Padronizadas:** Todas as falhas (400, 401, 403, 404, 409 e 500) retornam o contrato JSON uniforme `ErroResponseDTO` (`status`, `mensagem`, `erros`), sem expor *stack traces* ou detalhes internos.