💰 FinanceAPI

API REST desenvolvida em .NET para gerenciamento financeiro, com foco em boas práticas, organização de código e segurança.

🚀 Tecnologias utilizadas

.NET (ASP.NET Core)

Entity Framework Core

SQL Server (ou outro banco relacional)

JWT (Json Web Token) para autenticação

Middlewares personalizados

🧠 Conceitos aplicados

Este projeto foi desenvolvido aplicando conceitos importantes de backend, como:

✔️ Arquitetura em camadas

✔️ Uso de Middlewares (tratamento de erros, autenticação, etc.)

✔️ Autenticação e autorização com JWT

✔️ Boas práticas com APIs REST

✔️ Injeção de dependência

✔️ Padronização de respostas

⚙️ Configuração do projeto

Para rodar o projeto localmente, siga os passos abaixo:

1️⃣ Clone o repositório

git clone https://github.com/Gabrieldevbs/FinanceAPI.git

2️⃣ Configure o banco de dados

Você precisa:

Criar um banco de dados no seu SGBD (ex: SQL Server)

Criar as tabelas com base nas entidades que estão na pasta Models

💡 Dica: você pode usar migrations do Entity Framework, caso tenha configurado.

3️⃣ Configure o appsettings.json

Preencha as configurações de conexão com o banco e a chave do token:

{

  "ConnectionStrings": {
  
    "DefaultConnection": "SUA_STRING_DE_CONEXAO_AQUI"
    
  },
  
  "JwtSettings": {
  
    "SecretKey": "SUA_CHAVE_SECRETA_AQUI"
    
  }
  
}

⚠️ A SecretKey é essencial para gerar e validar os tokens JWT.

4️⃣ Execute o projeto

dotnet run

A API estará disponível em:

https://localhost:xxxx

🔐 Autenticação

A API utiliza JWT (Json Web Token) para proteger rotas.

O usuário realiza login

Recebe um token

Envia o token nas requisições protegidas via header:

Authorization: Bearer SEU_TOKEN_AQUI

📌 Observações

Certifique-se de configurar corretamente o banco e a chave JWT antes de rodar

O uso de middlewares garante maior controle sobre requisições e respostas da aplicação

Projeto ideal para estudos de APIs seguras com .NET

👨‍💻 Autor

Gabriel Barbosa

🔗 https://github.com/Gabrieldevbs

Se quiser contribuir ou dar sugestões, fique à vontade! 🚀
