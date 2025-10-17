# JWT-EF-WebAPI

Uma **API Web RESTful** desenvolvida em **.NET 8.0** que implementa autenticação e autorização usando **JSON Web Tokens (JWT)** e persistência de dados com **Entity Framework Core** e **MySQL**.

## Descrição

Este projeto é uma solução de backend robusta para aplicações que necessitam de um sistema de autenticação seguro. Ele demonstra a integração de tecnologias modernas do ecossistema .NET para criar uma API escalável e de fácil manutenção. A API oferece endpoints para registro de usuários, login e acesso a recursos protegidos, garantindo a segurança através de tokens JWT.

## Funcionalidades

*   **Autenticação JWT**: Geração e validação de JSON Web Tokens para acesso seguro.
*   **Autorização Baseada em Roles**: Controle de acesso a endpoints específicos baseado em perfis de usuário.
*   **Gerenciamento de Usuários**: Registro e login de usuários, com **criptografia de senha** utilizando **HMACSHA512** para segurança aprimorada.
*   **Persistência de Dados**: Utiliza Entity Framework Core para interagir com um banco de dados MySQL.
*   **Documentação Interativa**: Swagger/OpenAPI para explorar e testar os endpoints da API.

## Tecnologias Utilizadas

*   **HMACSHA512**: Algoritmo de hash para criptografia segura de senhas.
*   **.NET 8.0**: Framework principal para o desenvolvimento da API.
*   **ASP.NET Core Web API**: Construção da API RESTful.
*   **Entity Framework Core 9.0.10**: ORM para interação com o banco de dados.
*   **MySQL**: Sistema de gerenciamento de banco de dados relacional.
*   **Pomelo.EntityFrameworkCore.MySql 9.0.0**: Provedor MySQL para Entity Framework Core.
*   **Microsoft.AspNetCore.Authentication.JwtBearer 8.0.21**: Suporte a autenticação JWT.
*   **System.IdentityModel.Tokens.Jwt 8.14.0**: Manipulação de JWTs.
*   **Swashbuckle.AspNetCore 6.6.2**: Geração de documentação OpenAPI/Swagger.
*   **Swashbuckle.AspNetCore.Filters 8.0.3**: Extensões para Swagger, como exemplos de requisições.

## Como Começar

Siga estas instruções para configurar e executar o projeto em sua máquina local.

### Pré-requisitos

Certifique-se de ter o seguinte instalado:

*   [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [MySQL Server](https://dev.mysql.com/downloads/mysql/)
*   Um IDE como [Visual Studio Code](https://code.visualstudio.com/) ou [Visual Studio](https://visualstudio.microsoft.com/vs/)

### Instalação

1.  **Clone o repositório:**
    ```bash
    git clone <URL_DO_REPOSITORIO>
    cd jwt-ef-webapi
    ```

2.  **Restaure as dependências:**
    ```bash
    dotnet restore
    ```

### Configuração do Banco de Dados

1.  **Crie um banco de dados MySQL** para o projeto (ex: `jwtefdb`).

2.  **Atualize a string de conexão** no arquivo `appsettings.json` (ou `appsettings.Development.json`):
    ```json
    {
      "ConnectionStrings": {
        "DefaultConnection": "Server=localhost;Port=3306;Database=jwtefdb;Uid=root;Pwd=sua_senha;"
      },
      "Jwt": {
        "Key": "SuaChaveSecretaMuitoLongaEComplexaAquiParaJWT",
        "Issuer": "SeuIssuer",
        "Audience": "SuaAudience"
      },
      "Logging": {
        "LogLevel": {
          "Default": "Information",
          "Microsoft.AspNetCore": "Warning"
        }
      },
      "AllowedHosts": "*"
    }
    ```
    **Importante**: Substitua `sua_senha`, `SeuIssuer`, `SuaAudience` e `SuaChaveSecretaMuitoLongaEComplexaAquiParaJWT` com valores apropriados. A chave JWT deve ser longa e segura.

3.  **Aplique as Migrações do Entity Framework Core:**
    ```bash
    dotnet ef database update
    ```

### Executando a Aplicação

Para iniciar a API:

```bash
dotnet run
```

A API estará disponível em `https://localhost:7000` (ou outra porta configurada no `launchSettings.json`). A documentação do Swagger estará acessível em `https://localhost:7000/swagger`.

## Endpoints da API

Os principais endpoints incluem:

*   `/api/Auth/register`: Registro de um novo usuário.
*   `/api/Auth/login`: Login de usuário e obtenção de token JWT.
*   `/api/Auth/protected`: Exemplo de endpoint protegido por JWT.

Consulte a documentação do Swagger (`/swagger`) para uma lista completa e detalhes dos endpoints.

## Contribuição

Contribuições são bem-vindas! Sinta-se à vontade para abrir issues ou pull requests.

## Autor

[Octávio Augusto Campos Ribeiro/https://www.linkedin.com/in/octavio-augusto-7b3501325/]

---
