# Sistema de Produtos — Desafio Back-End (Sprint 3)

API RESTful desenvolvida em **ASP.NET Core (.NET 10)** integrada ao **MySQL** com autenticação **JWT**, controle de acesso por perfil (`Admin` e `User`) e interface **Front-End** desacoplada.

## Pré-requisitos
* .NET SDK 10.0+
* MySQL Server 8.0+
* Extensão Live Server (VS Code) ou navegador moderno.

## Como Executar

### 1. Back-End e Banco de Dados
1. Confira a string de conexão em `SistemaProdutos.API/appsettings.json` (porta `3306`):
   `Server=localhost;Port=3306;Database=desafio_sprint3_db;User=root;Password=cimatec;`
2. Entre na pasta da API e aplique as migrations:
   `cd SistemaProdutos.API`
   `dotnet ef database update`
3. Inicie o servidor:
   `dotnet run`
4. Acesse o Swagger em `http://localhost:5062/swagger`.

### 2. Front-End
1. Abra `Frontend/index.html` no VS Code com **Open with Live Server**.
2. Credenciais de teste:
   * **Administrador:** `admin@teste.com` | Senha: `User123!`
   * **Usuário Comum:** `user@teste.com` | Senha: `User123!`

## Endpoints Principais
| Método | Rota | Acesso | Descrição |
| :--- | :--- | :--- | :--- |
| POST | /api/Auth/registrar | Público | Cadastra novo usuário (Admin ou User) |
| POST | /api/Auth/login | Público | Autentica usuário e retorna token JWT |
| GET | /api/Produtos | Autenticado | Lista todos os produtos |
| GET | /api/Produtos/{id} | Autenticado | Busca produto por ID |
| POST | /api/Produtos | Autenticado | Cadastra novo produto |
| PUT | /api/Produtos/{id} | Autenticado | Atualiza um produto |
| DELETE | /api/Produtos/{id} | Apenas Admin | Exclui um produto |

## Como Executar o Projeto

### Pré-requisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/download)
* [MySQL Server 8.4](https://dev.mysql.com/downloads/mysql/) e MySQL Workbench
* Ferramenta CLI do Entity Framework Core (`dotnet tool install --global dotnet-ef --version 9.0.23`)

### 1. Clonar o Repositório
```powershell
git clone [https://github.com/alex-tx88/desafio-backend-sprint3.git](https://github.com/alex-tx88/desafio-backend-sprint3.git)
cd desafio-backend-sprint3
```

### 2. Configurar o Banco de Dados
1. Certifique-se de que o serviço do MySQL (`MySQL84`) esteja em execução na porta `3306`.
2. Ajuste a string de conexão em `SistemaProdutos.API/appsettings.json` (`Port` e `Password`) caso utilize credenciais diferentes no seu ambiente local:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Port=3306;Database=desafio_sprint3_db;User=root;Password=cimatec;"
   }
   ```
3. Aplique as migrations para criar o banco de dados e as tabelas automaticamente (ou execute o arquivo `script_banco.sql` diretamente no MySQL Workbench):
   ```powershell
   cd SistemaProdutos.API
   dotnet ef database update
   ```

### 3. Iniciar a API (.NET 10)
Dentro da pasta `SistemaProdutos.API`, compile e inicie o servidor:
```powershell
dotnet run
```
* **API Base URL:** `http://localhost:5062`
* **Documentação Swagger:** `http://localhost:5062/swagger`

### 4. Executar a Interface Web (Frontend)
1. Abra o arquivo `Frontend/index.html` diretamente no navegador (ou utilize a extensão *Live Server* no VS Code).
2. Realize o cadastro de um usuário (`Admin` ou `User`), faça login para obter o token JWT e utilize o CRUD completo de produtos.

## RepositÃ³rio GitHub
* https://github.com/alex-tx88/desafio-backend-sprint3



## Repositório GitHub
* https://github.com/alex-tx88/desafio-backend-sprint3

