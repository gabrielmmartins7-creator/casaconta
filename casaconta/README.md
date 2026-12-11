CasaConta — Gestão Financeira Doméstica
Sistema web desenvolvido para facilitar o controle financeiro de uma residência, permitindo organizar despesas, acompanhar pagamentos e gerenciar categorias e moradores.
O CasaConta tem como objetivo tornar a administração das finanças domésticas mais simples, organizada e acessível.
Visão geral do projeto
O CasaConta é uma aplicação web de gerenciamento financeiro doméstico, desenvolvida utilizando C# e ASP.NET Core MVC.
A plataforma permite registrar despesas, consultar lançamentos financeiros, filtrar movimentações por período e categoria e controlar o status de pagamento.
O sistema também possui autenticação de usuários, cadastro e gerenciamento de categorias, além de um painel com informações financeiras da residência.
Objetivo
Desenvolver uma aplicação web que facilite a organização das despesas compartilhadas entre moradores de uma casa ou república, permitindo maior controle sobre os gastos e pagamentos.
Funcionalidades implementadas
Autenticação e usuários
Cadastro de usuários.
Login com autenticação JWT.
Criptografia de senhas utilizando BCrypt.
Identificação do usuário autenticado.
Diferenciação entre perfis Cliente e Administrador.
Gerenciamento de despesas
Cadastro de despesas.
Listagem de lançamentos.
Edição de despesas cadastradas.
Exclusão de lançamentos.
Marcação de despesas como pagas.
Associação dos lançamentos ao usuário responsável.
Gerenciamento de categorias
Cadastro de categorias.
Listagem de categorias.
Ativação e desativação de categorias.
Organização das despesas por categoria.
Painel financeiro
Exibição do total de despesas do mês.
Exibição das despesas pagas.
Exibição das despesas pendentes.
Resumo de gastos por morador.
Filtros por mês, ano e categoria.
Tecnologias utilizadas


Tecnologia
Utilização
C#
Linguagem principal
ASP.NET Core MVC
Desenvolvimento da aplicação web
.NET 7
Plataforma de desenvolvimento
Entity Framework Core
Acesso e mapeamento do banco de dados
SQL Server
Banco de dados relacional
HTML5
Estrutura das páginas
CSS3
Estilização
JavaScript
Interatividade e requisições
Bootstrap
Interface responsiva
JWT
Autenticação baseada em tokens
BCrypt
Hash de senhas
📸 Capturas de tela do sistema
As capturas de tela reais do CasaConta estão disponíveis na pasta compartilhada do Google Drive.
📷 ACESSAR GALERIA DE PRINTS DO CASACONTA
https://drive.google.com/drive/folders/1jfndgYhON9_KUVXJEIE91BCT_W3h6krD?usp=sharing
As imagens apresentam as telas e funcionalidades desenvolvidas durante o projeto.
🎥 Vídeo de demonstração
O vídeo apresenta uma demonstração prática do CasaConta, mostrando a navegação pelo sistema e suas principais funcionalidades.
▶️ ASSISTIR AO VÍDEO DE DEMONSTRAÇÃO DO CASACONTA
https://photos.icloud.com/shared/album/0a95cPkTf6-5oLwmamM3Th6Rw
Estrutura do projeto
text
casaconta/
│
├── Controllers/
│   ├── HomeController.cs
│   ├── LancamentoController.cs
│   ├── CategoriaController.cs
│   └── AuthController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── DTOs/
│   ├── LoginDTO.cs
│   └── RegisterDTO.cs
│
├── Models/
│   ├── Usuario.cs
│   ├── Lancamento.cs
│   └── Categoria.cs
│
├── Views/
│   ├── Home/
│   ├── Lancamento/
│   ├── Categoria/
│   └── Shared/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
├── casaconta.csproj
└── README.md
Segurança
O CasaConta utiliza mecanismos de segurança para proteger os dados dos usuários:
Senhas armazenadas em formato hash utilizando BCrypt.
Autenticação baseada em JSON Web Tokens (JWT).
Validação de dados enviados pelos formulários.
Associação dos lançamentos ao usuário autenticado.
Diferenciação de perfis de acesso.
Organização e desenvolvimento
O desenvolvimento do projeto foi realizado de forma incremental, implementando e testando as funcionalidades antes de avançar para as próximas etapas.
Foram utilizados conceitos de:
Programação orientada a objetos.
Desenvolvimento web com ASP.NET Core MVC.
Modelagem e relacionamento de banco de dados.
Operações CRUD (Create, Read, Update e Delete).
Autenticação e controle de acesso.
Integração entre aplicação e banco de dados.
 Projeto acadêmico
O CasaConta foi desenvolvido como projeto acadêmico no contexto do curso do SENAI, com o objetivo de aplicar conhecimentos de programação, desenvolvimento web, banco de dados e engenharia de software na construção de uma solução prática.
CasaConta — Organizando as finanças da sua casa.
