# Documentação de Arquitetura — Sistema de Gestão de Produtos

* **Repositório Oficial:** https://github.com/alex-tx88/desafio-backend-sprint3
* **Stack Principal:** C# / ASP.NET Core Web API (.NET 10), Entity Framework Core, MySQL 8.4, JWT Bearer, Swagger/OpenAPI e Bootstrap 5.

---

## 1. Visão Geral da Arquitetura

A solução foi projetada seguindo o padrão de **Arquitetura em Camadas** (*Layered Architecture*) combinado aos princípios **REST** e **Injeção de Dependência (DI)** nativa do ASP.NET Core. O objetivo é isolar as responsabilidades de transporte HTTP, regras de negócio, validação, acesso a dados e apresentação web, facilitando a manutenção, os testes automatizados e a evolução do sistema.

### Fluxo de Execução de uma Requisição

```text
[ Cliente / Frontend Web / Postman ]
                 │
                 ▼  (HTTP/JSON + Header Authorization: Bearer <JWT>)
┌────────────────────────────────────────────────────────────────┐
│ 1. ExceptionMiddleware (Tratamento Global de Exceções)         │
├────────────────────────────────────────────────────────────────┤
│ 2. Pipeline de Autenticação & Autorização (JWT + RBAC)         │
├────────────────────────────────────────────────────────────────┤
│ 3. Controllers (AuthController / ProdutosController + DTOs)    │
├────────────────────────────────────────────────────────────────┤
│ 4. Services (AuthService / ProdutoService / TokenService)      │
├────────────────────────────────────────────────────────────────┤
│ 5. Repositories (IProdutoRepository / IUsuarioRepository)      │
├────────────────────────────────────────────────────────────────┤
│ 6. AppDbContext (Entity Framework Core + Pomelo MySQL)         │
└────────────────────────────────────────────────────────────────┘
                 │
                 ▼  (SQL Parametrizado)
        [ MySQL Server 8.4 ]
```

---

## 2. Organização e Responsabilidade das Camadas

### 2.1. Camada de Apresentação e Transporte (`Controllers/` e `DTOs/`)
* **`AuthController.cs`:** Expõe os endpoints públicos `/api/Auth/registrar` e `/api/Auth/login`.
* **`ProdutosController.cs`:** Expõe o CRUD completo em `/api/Produtos`, protegido globalmente por `[Authorize]` e com restrição de escrita (`POST`, `PUT`, `DELETE`) para `[Authorize(Roles = "Admin")]`.
* **`DTOs/` (`AuthDTOs.cs`, `ProdutoDTOs.cs`):** Desacoplam os contratos externos da API das entidades internas do banco de dados, evitando *over-posting* e ocultando campos sensíveis como `SenhaHash`.
* **`Validations/` (`PrecoValidoAttribute.cs`):** Implementa validação customizada herdando de `ValidationAttribute` para garantir que o preço de qualquer produto seja estritamente maior que zero.

### 2.2. Camada de Regras de Negócio (`Services/`)
* **`AuthService.cs`:** Gerencia o registro e a autenticação de usuários, normaliza e-mails, verifica duplicidade, aplica *hash* seguro nas senhas via `BCrypt.Net-Next` e força o perfil `User` em todo cadastro público.
* **`ProdutoService.cs`:** Orquestra as operações de negócio do catálogo de produtos e converte entidades em `ProdutoResponseDTO`.
* **`TokenService.cs`:** Gera tokens JWT assinados com `HMAC-SHA256`, embutindo as *claims* de identificação (`NameIdentifier`, `Email`, `Name`) e perfil (`Role`).

### 2.3. Camada de Persistência e Dados (`Repositories/`, `Models/` e `Data/`)
* **Interfaces e Implementações (`IProdutoRepository`, `ProdutoRepository`, `IUsuarioRepository`, `UsuarioRepository`):** Abstraem o acesso ao Entity Framework Core, garantindo que os *Controllers* e *Services* não dependam diretamente de consultas SQL ou do `DbContext`.
* **Entidades (`Models/Produto.cs`, `Models/Usuario.cs`):** Mapeiam as tabelas relacionais com restrições explícitas de tamanho (`[MaxLength]`), precisão decimal (`decimal(10,2)`) e nulabilidade (`Descricao` opcional).
* **`Data/AppDbContext.cs` e `Migrations/`:** Gerenciam o ciclo de vida do banco `desafio_sprint3_db` com histórico versionado (`InitialCreate` e `AjustaTamanhoColunasEDescricaoOpcional`) e *Seed* automático na inicialização.

### 2.4. Camada Transversal (`Middlewares/`)
* **`ExceptionMiddleware.cs`:** Intercepta exceções não tratadas em toda a aplicação, registra detalhes técnicos apenas no servidor via `ILogger` e devolve ao cliente uma resposta limpa e padronizada (`ErroResponseDTO`), evitando vazamento de *stack traces* ou mensagens internas do banco.

---

## 3. Modelo Relacional do Banco de Dados (MySQL 8.4)

O schema do banco `desafio_sprint3_db` é mantido sincronizado entre as **Migrations do EF Core** e o arquivo **`script_banco.sql`**:

* **`Usuarios`:**
  * `Id` (`INT`, Chave Primária, Auto Incremento)
  * `Nome` (`VARCHAR(100)`, `NOT NULL`)
  * `Email` (`VARCHAR(150)`, `NOT NULL`, Índice Único)
  * `SenhaHash` (`VARCHAR(255)`, `NOT NULL`)
  * `Role` (`VARCHAR(20)`, `NOT NULL`, padrão `'User'`)
* **`Produtos`:**
  * `Id` (`INT`, Chave Primária, Auto Incremento)
  * `Nome` (`VARCHAR(100)`, `NOT NULL`)
  * `Descricao` (`VARCHAR(500)`, `NULL` — opcional)
  * `Preco` (`DECIMAL(10,2)`, `NOT NULL`)
  * `Estoque` (`INT`, `NOT NULL`)
  * `DataCadastro` (`DATETIME(6)`, `NOT NULL`)

---

## 4. Segurança e Controle de Acesso (JWT + RBAC + XSS)

1. **Autenticação Stateless via JWT:** Toda requisição aos endpoints de produtos exige o cabeçalho `Authorization: Bearer <token>` validado quanto ao emissor (`Issuer`), público (`Audience`), assinatura e tempo de expiração.
2. **Controle de Acesso Baseado em Perfil (RBAC):**
   * **Prevenção de Escalação de Privilégios:** O DTO de registro público (`RegistroDTO`) não aceita o campo `Role`; todo novo cadastro recebe automaticamente `Role = "User"`. Contas `Admin` são provisionadas apenas via *Seed* controlado ou administração interna.
   * **Segregação de Permissões:** Usuários `User` possuem acesso de leitura (`GET`); apenas usuários `Admin` podem criar (`POST`), atualizar (`PUT`) ou excluir (`DELETE`) produtos.
3. **Segurança no Frontend (`Frontend/app.js`):**
   * Toda renderização dinâmica de dados vindos da API utiliza criação programática de elementos DOM (`document.createElement` e `textContent`), eliminando o uso de `innerHTML` com dados externos e neutralizando vulnerabilidades de **XSS (Cross-Site Scripting)**.

---

## 5. Padronização de Respostas HTTP e Contrato de Erro

A API utiliza códigos de status semânticos (`200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict` e `500 Internal Server Error`).

Para qualquer falha — seja de validação de modelo (`InvalidModelStateResponseFactory`), token ausente/inválido (`OnChallenge`), permissão negada (`OnForbidden`) ou exceção capturada no `ExceptionMiddleware` — o cliente recebe sempre a mesma estrutura JSON (`ErroResponseDTO`):

```json
{
  "status": 403,
  "mensagem": "Acesso negado: permissão insuficiente para este perfil.",
  "erros": null
}
```

---

## 6. Interface Web e Estratégia de Validação

* **Frontend Responsivo (`Frontend/`):** Desenvolvido com **Bootstrap 5**, adaptando formulários e tabelas (`table-responsive`) para desktop e dispositivos móveis, além de ajustar dinamicamente os controles visíveis conforme o perfil (`Admin` vs. `User`) armazenado na sessão.
* **Documentação e Testes (`Swagger` e `Evidências/`):**
  * **Swagger/OpenAPI:** Configurado com suporte a autenticação `Bearer` e leitura de comentários XML (`GenerateDocumentationFile`) para documentar rotas, parâmetros e códigos de retorno.
  * **Postman & Evidências:** Suíte de testes automatizados (`Evidências/Desafio Sprint 3 - SistemaProdutos.postman_collection.json`) e 22 capturas de tela (`Evidências/evidencia_1.png` a `evidencia_22.png`) validando todos os fluxos funcionais e de erro.