# AgendaPro — Sistema de Agendamento de Serviços

Projeto acadêmico desenvolvido para a disciplina **Desenvolvimento Web com .NET**. A aplicação permite cadastrar usuários, cadastrar serviços e administrar agendamentos, com validações e persistência em banco de dados.

## Funcionalidades

- Cadastro, listagem, edição e exclusão de usuários.
- Validação de nome, e-mail e telefone; não permite e-mail duplicado.
- Cadastro, listagem, edição e exclusão de serviços, com validação de preço e duração.
- Criação, consulta, edição e exclusão de agendamentos.
- Validação de data futura, existência de cliente/serviço e conflito de horário.
- Proteção para não excluir usuários ou serviços que já estejam vinculados a agendamentos.
- Persistência com Entity Framework Core e SQL Server.
- Painel inicial com indicadores e próximos agendamentos.

## Tecnologias

- C# / ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8
- SQL Server
- Razor Views, HTML, CSS e Bootstrap 5

## Pré-requisitos

1. .NET 8 SDK.
2. SQL Server ou SQL Server LocalDB.
3. Visual Studio 2022 ou VS Code (opcional).

## Como executar

1. Clone ou baixe este repositório.
2. Abra a pasta do projeto no terminal.
3. Confira a conexão com o banco em `appsettings.json`. O valor inicial usa SQL Server LocalDB:

   `Server=(localdb)\\mssqllocaldb;Database=AgendamentoServicosDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True`

   Se estiver usando outra instância do SQL Server, substitua `DefaultConnection` pela conexão correspondente.
4. Execute:

   ```bash
   dotnet restore
   dotnet run
   ```
5. Abra no navegador o endereço HTTPS/HTTP informado no terminal.

Na primeira inicialização, `EnsureCreated()` cria o banco e as tabelas automaticamente. Para um projeto de produção, recomenda-se substituir esse mecanismo por migrations e configurar credenciais seguras fora do repositório.

## Publicar no GitHub

Crie um repositório vazio no GitHub (por exemplo, `agendamento-servicos-dotnet`). Na pasta do projeto, execute:

```bash
git init
git add .
git commit -m "Projeto inicial: sistema de agendamento com .NET"
git branch -M main
git remote add origin https://github.com/SEU-USUARIO/agendamento-servicos-dotnet.git
git push -u origin main
```

Troque `SEU-USUARIO` pelo seu usuário do GitHub. Não publique senhas ou dados pessoais reais.

## Estrutura

```text
AgendamentoServicos.csproj
Program.cs
appsettings.json
Controllers/
  HomeController.cs
  UsersController.cs
  ServicesController.cs
  AppointmentsController.cs
Data/
  AppDbContext.cs
Models/
  User.cs
  Service.cs
  Appointment.cs
Views/
  Home/
  Users/
  Services/
  Appointments/
  Shared/
wwwroot/css/site.css
```

## Observações acadêmicas

O projeto demonstra o fluxo MVC, a separação entre Models, Views e Controllers, validações com Data Annotations e validações adicionais no servidor, relacionamentos entre entidades e persistência relacional via Entity Framework Core.

Este repositório é uma base acadêmica. Antes da entrega, execute e teste a aplicação no ambiente com .NET 8 e SQL Server, registre capturas de tela do funcionamento e revise o conteúdo com as orientações do professor.
