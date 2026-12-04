# Documentação de Arquitetura — Sistema de Gestão de Produtos

* **Repositório Oficial:** https://github.com/alex-tx88/desafio-backend-sprint3
* **Stack Principal:** C# / ASP.NET Core Web API (.NET 10), Entity Framework Core, MySQL 8.4, JWT Bearer, Swagger/OpenAPI e Bootstrap 5.

---

## 1. Visão Geral da Arquitetura

A solução foi projetada seguindo o padrão de **Arquitetura em Camadas** (*Layered Architecture*), combinado aos princípios **REST** e à **Injeção de Dependência (DI)** nativa do ASP.NET Core. O objetivo é isolar as responsabilidades de transporte HTTP, regras de negócio, validação, acesso a dados e apresentação web, facilitando a manutenção, os testes e a evolução do sistema.

### Fluxo de Execução de uma Requisição

```text
[ Cliente / Frontend Web / Postman ]
                 │
                 ▼  (HTTP/JSON + Header Authorization: Bearer <JWT>)
┌────────────────────────────────────────────────────────────────┐
│ 1. ExceptionMiddleware (Tratamento Global de Exceções)         │
├────────────────────────────────────────────────────────────────┤
│ 2. Pipeline de Autenticação e Autorização (JWT + RBAC)         │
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
                 ▼  (SQL parametrizado)
        [ MySQL Server 8.4 ]
```

---

## 2. Organização e Responsabilidade das Camadas

### 2.1. Camada de Apresentação e Transporte (`Controllers/` e `DTOs/`)

* **`AuthController.cs`:** Expõe os endpoints públicos `/api/Auth/registrar` e `/api/Auth/login`.
* **`ProdutosController.cs`:** Expõe o CRUD completo em `/api/Produtos`, protegido globalmente por `[Authorize]` e com restrição de escrita (`POST`, `PUT`, `DELETE`) para `[Authorize(Roles = "Admin")]`.
* **`DTOs/` (`AuthDTOs.cs`, `ProdutoDTOs.cs`):** Desacoplam os contratos externos da API das entidades internas do banco de dados, evitando *over-posting* e ocultando campos sensíveis, como `SenhaHash`.
* **`Validations/` (`PrecoValidoAttribute.cs`):** Implementa validação customizada herdando de `ValidationAttribute` para garantir que o preço de qualquer produto seja estritamente maior que zero.

### 2.2. Camada de Regras de Negócio (`Services/`)

* **`AuthService.cs`:** Gerencia o registro e a autenticação de usuários, normaliza e-mails, verifica duplicidade, aplica *hash* nas senhas via `BCrypt.Net-Next` e define o perfil `User` em todo cadastro público.
* **`ProdutoService.cs`:** Orquestra as operações de negócio do catálogo de produtos e converte entidades em `ProdutoResponseDTO`.
* **`TokenService.cs`:** Gera tokens JWT assinados com `HMAC-SHA256`, embutindo as *claims* de identificação (`NameIdentifier`, `Email`, `Name`) e perfil (`Role`).

### 2.3. Camada de Persistência e Dados (`Repositories/`, `Models/` e `Data/`)

* **Interfaces e Implementações (`IProdutoRepository`, `ProdutoRepository`, `IUsuarioRepository`, `UsuarioRepository`):** Abstraem o acesso ao Entity Framework Core, evitando que os *Controllers* e *Services* dependam diretamente de consultas SQL ou do `DbContext`.
* **Entidades (`Models/Produto.cs`, `Models/Usuario.cs`):** Mapeiam as tabelas relacionais com restrições explícitas de tamanho (`[MaxLength]`), precisão decimal (`decimal(10,2)`) e nulabilidade (`Descricao` opcional).
* **`Data/AppDbContext.cs` e `Migrations/`:** Gerenciam o ciclo de vida do banco `desafio_sprint3_db` por meio de quatro migrations versionadas e *Seed* automático na inicialização.

### 2.4. Camada Transversal (`Middlewares/`)

* **`ExceptionMiddleware.cs`:** Intercepta exceções não tratadas durante a execução da aplicação, registra detalhes técnicos no servidor via `ILogger` e devolve ao cliente uma resposta padronizada (`ErroResponseDTO`), evitando a exposição de *stack traces* e detalhes internos do banco de dados.

---

## 3. Modelo Relacional do Banco de Dados (MySQL 8.4)

O schema do banco `desafio_sprint3_db` é definido principalmente pelas **Migrations do EF Core**. O arquivo **`script_banco.sql`** oferece uma alternativa para criação manual das tabelas, mantendo a estrutura, as restrições e os valores padrão correspondentes às migrations. Utilize apenas um dos métodos para criar a estrutura do banco, evitando duplicidade.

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
  * `Estoque` (`INT`, `NOT NULL`, padrão `0`)
  * `DataCadastro` (`DATETIME(6)`, `NOT NULL`, padrão `CURRENT_TIMESTAMP(6)`)

---

## 4. Segurança e Controle de Acesso (JWT + RBAC + XSS)

1. **Autenticação Stateless via JWT:** As requisições aos endpoints de produtos exigem o cabeçalho `Authorization: Bearer <token>`. O token é validado quanto ao emissor (`Issuer`), público (`Audience`), assinatura e tempo de expiração.

2. **Controle de Acesso Baseado em Perfil (RBAC):**
   * **Prevenção de Escalação de Privilégios:** O DTO de registro público não aceita o campo `Role`; todo novo cadastro recebe automaticamente `Role = "User"`. Contas `Admin` são provisionadas pelo *Seed* inicial da aplicação.
   * **Segregação de Permissões:** Usuários `User` possuem acesso de leitura (`GET`); apenas usuários `Admin` podem criar (`POST`), atualizar (`PUT`) ou excluir (`DELETE`) produtos.

3. **Segurança no Frontend (`Frontend/app.js`):**
   * A renderização dinâmica de dados vindos da API utiliza criação programática de elementos DOM (`document.createElement` e `textContent`), evitando interpretar esses dados como HTML e reduzindo o risco de **XSS (Cross-Site Scripting)**.

---

## 5. Padronização de Respostas HTTP e Contrato de Erro

A API utiliza códigos de status semânticos (`200 OK`, `201 Created`, `204 No Content`, `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `409 Conflict` e `500 Internal Server Error`).

Nas falhas tratadas pelos mecanismos de validação de modelo (`InvalidModelStateResponseFactory`), autenticação (`OnChallenge`), autorização (`OnForbidden`) e pelo `ExceptionMiddleware`, o cliente recebe uma resposta JSON padronizada por meio do `ErroResponseDTO`. O formato facilita a identificação do status HTTP e da mensagem de erro.

Exemplo de resposta:

```json
{
  "status": 403,
  "mensagem": "Acesso negado: permissão insuficiente para este perfil.",
  "erros": null
}
```

---

## 6. Interface Web e Estratégia de Validação

* **Frontend Responsivo (`Frontend/`):** Desenvolvido com **Bootstrap 5**, adaptando formulários e tabelas (`table-responsive`) para desktop e dispositivos móveis, além de ajustar dinamicamente os controles visíveis conforme o perfil (`Admin` vs. `User`) armazenado no `localStorage` do navegador. A autorização efetiva das operações é validada pela API.

* **Documentação e Testes (`Swagger` e `Evidências/`):**
  * **Swagger/OpenAPI:** Configurado com suporte à autenticação `Bearer` e geração de documentação XML (`GenerateDocumentationFile`), complementando a documentação dos endpoints.
  * **Postman & Evidências:** Coleção de testes configurada para os fluxos de autenticação, CRUD e cenários de erro, acompanhada de 22 capturas de tela na pasta `Evidências/`.
