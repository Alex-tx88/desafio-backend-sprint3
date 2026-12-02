# Documentação de Arquitetura — Sistema de Produtos API

## 1. Visão Geral da Solução
O **SistemaProdutos.API** é uma API RESTful desenvolvida em **C# (.NET 10)** com persistência relacional em **MySQL 8.4** e interface web desacoplada em **HTML5, CSS3, Bootstrap 5 e JavaScript puro (Fetch API)**. O sistema implementa autenticação *stateless* via **JSON Web Tokens (JWT)** e controle de acesso baseado em perfis (*Role-Based Access Control* — `Admin` e `User`).

## 2. Stack Tecnológica
* **Back-End:** C#, ASP.NET Core Web API (.NET 10), Entity Framework Core (Pomelo MySQL Provider).
* **Banco de Dados:** MySQL Server 8.4 (`desafio_sprint3_db`, porta `3306`).
* **Segurança:** JWT Bearer Authentication, BCrypt.Net-Next para hashing de senhas, Data Annotations para validação de entrada.
* **Front-End:** HTML5, CSS3, Bootstrap 5, JavaScript (ES6+ / Fetch API).
* **Documentação e Testes:** Swagger / OpenAPI 3.0 e Postman.

## 3. Estrutura do Projeto
* **SistemaProdutos.API/Controllers:** Endpoints HTTP, rotas REST, status codes e controle de acesso (`[Authorize]`).
* **SistemaProdutos.API/Data:** `AppDbContext` (mapeamento ORM EF Core e índices únicos no banco).
* **SistemaProdutos.API/DTOs:** Data Transfer Objects com validações de entrada e isolamento de entidades.
* **SistemaProdutos.API/Migrations:** Histórico versionado do esquema do banco de dados.
* **SistemaProdutos.API/Models:** Entidades de domínio (`Usuario` e `Produto`).
* **SistemaProdutos.API/Services:** `TokenService` (geração e assinatura de tokens JWT com Claims de perfil).
* **Frontend:** Aplicação web cliente desacoplada (`index.html`, `style.css`, `app.js`).
* **Evidencias:** Capturas de tela dos testes (Swagger, Postman, Frontend) e coleção Postman.

## 4. Modelo de Dados (Relacional)

### Tabela Usuarios
| Campo | Tipo | Restrições | Descrição |
| :--- | :--- | :--- | :--- |
| Id | INT | PK, AUTO_INCREMENT | Identificador único do usuário |
| Nome | VARCHAR(100) | NOT NULL | Nome completo do usuário |
| Email | VARCHAR(150) | NOT NULL, UNIQUE | E-mail de acesso (índice único no MySQL) |
| SenhaHash | TEXT | NOT NULL | Hash seguro gerado via BCrypt |
| Role | VARCHAR(20) | NOT NULL | Perfil de acesso (Admin ou User) |

### Tabela Produtos
| Campo | Tipo | Restrições | Descrição |
| :--- | :--- | :--- | :--- |
| Id | INT | PK, AUTO_INCREMENT | Identificador único do produto |
| Nome | VARCHAR(120) | NOT NULL | Nome comercial do produto |
| Descricao | VARCHAR(500) | NULL | Descrição opcional |
| Preco | DECIMAL(10,2) | NOT NULL | Valor unitário (validado > 0) |
| Estoque | INT | NOT NULL | Quantidade disponível (validado >= 0) |
| DataCriacao | DATETIME | NOT NULL | Carimbo de data/hora do cadastro (UTC) |

## 5. Fluxo de Autenticação e Autorização
1. **Registro (POST /api/Auth/registrar):** Valida formato e duplicidade de e-mail na aplicação e via índice único no MySQL, armazenando o hash BCrypt da senha.
2. **Login (POST /api/Auth/login):** Verifica credenciais e retorna um token JWT assinado contendo as *claims* `NameIdentifier`, `Name`, `Email` e `Role`.
3. **Consumo Protegido (/api/Produtos):**
   * Requisições sem token válido recebem **401 Unauthorized**.
   * Operações de leitura, criação e edição (`GET`, `POST`, `PUT`) exigem autenticação (`Admin` ou `User`).
   * A exclusão (`DELETE /api/Produtos/{id}`) exige `[Authorize(Roles = "Admin")]`, bloqueando perfis `User` com **403 Forbidden**.

## RepositÃ³rio GitHub
* https://github.com/alex-tx88/desafio-backend-sprint3



## Repositório GitHub
* https://github.com/alex-tx88/desafio-backend-sprint3

