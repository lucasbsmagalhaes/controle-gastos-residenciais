# Controle de Gastos Residenciais

Sistema para controle de gastos de uma residência: cadastro de pessoas, cadastro de
transações financeiras (receitas e despesas) e consulta de totais (por pessoa e geral).

Projeto desenvolvido como teste técnico, com foco em qualidade de código, boas práticas
e aderência estrita às regras de negócio.

## Índice

- [Tecnologias](#tecnologias)
- [Estrutura do repositório](#estrutura-do-repositório)
- [Regras de negócio](#regras-de-negócio)
- [Decisões técnicas](#decisões-técnicas)
- [Como rodar o back-end](#como-rodar-o-back-end)
- [Como rodar o front-end](#como-rodar-o-front-end)
- [Como rodar os testes](#como-rodar-os-testes)

## Tecnologias

**Back-end**
- .NET 8 / ASP.NET Core Web API (C#)
- Entity Framework Core 8 + SQLite
- Swagger / OpenAPI (Swashbuckle)
- xUnit + Moq (testes)

**Front-end**
- React 19 + TypeScript
- Vite
- `fetch` nativo (sem axios) para consumir a API

Nenhuma biblioteca de estado global (Redux) ou roteador (React Router) foi usada — o
escopo de 3 telas não justifica essa complexidade adicional.

## Estrutura do repositório

```
controle-gastos-residenciais/
├── backend/
│   ├── ControleGastos.sln
│   ├── src/ControleGastos.Api/
│   │   ├── Controllers/      -> endpoints HTTP (Pessoas, Transacoes, Relatorios)
│   │   ├── Services/         -> regras de negócio
│   │   ├── Repositories/     -> acesso a dados via EF Core
│   │   ├── Models/           -> entidades EF (Pessoa, Transacao, TipoTransacao)
│   │   ├── DTOs/             -> contratos de entrada/saída da API
│   │   ├── Exceptions/       -> exceções de domínio (mapeadas para status HTTP)
│   │   ├── Middlewares/      -> tratamento global de erros
│   │   ├── Data/             -> AppDbContext (EF Core)
│   │   ├── Migrations/       -> migrations do EF Core
│   │   └── Program.cs
│   └── tests/ControleGastos.Tests/
│       ├── Services/         -> testes unitários (repositórios mockados)
│       └── Integration/      -> testes de integração (SQLite real e HTTP)
└── frontend/
    └── src/
        ├── types/             -> tipos TypeScript (espelham os DTOs do back-end)
        ├── api/                -> client HTTP tipado
        ├── components/         -> telas (Pessoas, Transações, Totais) e Feedback
        ├── hooks/              -> useFeedback (estado de sucesso/erro)
        ├── utils/              -> formatação de moeda
        └── styles/
```

O back-end segue uma separação simples em camadas — **Controllers → Services → Repositories**
— sem a sobrecarga de uma Clean Architecture completa, adequada ao escopo do projeto.

## Regras de negócio

- **Pessoas**: Id (gerado automaticamente), Nome, Idade. Criar, listar e deletar. Ao deletar
  uma pessoa, todas as suas transações são apagadas junto (cascade delete).
- **Transações**: Id (gerado automaticamente), Descrição, Valor, Tipo (Despesa/Receita),
  PessoaId. Apenas criar e listar (sem edição ou exclusão).
- **Regra crítica**: se a pessoa for menor de idade (idade < 18), só é permitido cadastrar
  transações do tipo **Despesa**. Uma tentativa de cadastrar **Receita** para menor de idade
  é bloqueada com HTTP 400 e mensagem clara.
- Toda transação exige uma `PessoaId` de uma pessoa existente; caso contrário, HTTP 404.
- **Totais**: para cada pessoa, total de receitas, total de despesas e saldo
  (receitas − despesas). Ao final, o total geral de todas as pessoas.

Todas essas regras são garantidas no **back-end** (fonte da verdade). O front-end também
reflete a regra do menor de idade na interface (desabilitando "Receita" no formulário), mas
isso é só uma conveniência de UX — quem decide é sempre a API.

## Decisões técnicas

- **`decimal` para valores monetários** (não `double`/`float`): evita erros de arredondamento
  em cálculos financeiros. No banco, a coluna é `decimal(18,2)`.
- **Enum `TipoTransacao` trafega como string no JSON** (`"Despesa"`/`"Receita"`, não `0`/`1`):
  configurado via `JsonStringEnumConverter` no `Program.cs`, deixando o contrato da API mais
  legível. No banco, o mesmo enum é persistido como texto (`HasConversion<string>()`), pelo
  mesmo motivo de legibilidade ao inspecionar o `.db` diretamente.
- **Cascade delete via constraint do banco**, não lógica de aplicação: o relacionamento
  `Pessoa` → `Transacao` é configurado com `OnDelete(DeleteBehavior.Cascade)` no EF Core, que
  gera uma constraint `ON DELETE CASCADE` no SQLite. Deletar uma pessoa dispara a remoção das
  transações dela no próprio banco, não em um loop no C#.
- **DTOs separados das entidades EF**: os controllers nunca expõem `Pessoa`/`Transacao`
  diretamente; usam `CriarPessoaDto`, `PessoaDto`, `CriarTransacaoDto`, etc. Isso permite
  validar o formato de entrada com Data Annotations sem acoplar o contrato da API ao schema
  do banco.
- **Exceções de domínio + middleware único de erros**: `PessoaNaoEncontradaException` (404) e
  `RegraNegocioException` (400) carregam o próprio status HTTP. Um `ExceptionHandlingMiddleware`
  central converte qualquer uma delas na resposta `{ "erro": "...", "detalhes": {...} }`, e a
  mesma estrutura é reaproveitada nos erros de validação automática do `[ApiController]` — o
  front-end sempre lê a mensagem de erro no mesmo lugar.
- **`Tipo` como enum nullable no DTO de criação de transação** (`TipoTransacao?`): se o campo
  vier ausente no JSON, a validação `[Required]` barra a requisição em vez de silenciosamente
  assumir `Despesa` (valor padrão `0` do enum).
- **Estratégia de testes em 3 níveis**, cada um cobrindo o que os outros não provam:
  1. **Unitários de Service** (`Services/`, com repositórios mockados via Moq): isolam a regra
     de negócio em si — menor de idade bloqueado em Receita, pessoa inexistente rejeitada,
     cálculo de totais — sem depender de banco.
  2. **Integração com SQLite real** (`Integration/CascadeDeleteIntegrationTests.cs`): o cascade
     delete é uma constraint do banco, não lógica do Service — um repositório mockado nunca
     provaria que ela funciona de verdade. Este teste usa uma conexão SQLite real em memória
     com o `AppDbContext` de verdade para confirmar que deletar uma pessoa realmente apaga as
     linhas das transações dela.
  3. **Ponta a ponta via HTTP** (`Integration/TransacoesEndpointTests.cs`, com
     `WebApplicationFactory<Program>`): sobem a aplicação real (DI, middleware, controllers)
     para provar que as regras chegam até a borda da API, não só nas classes isoladas.
- **Migração automática ao iniciar** (`dbContext.Database.Migrate()` no `Program.cs`): o
  arquivo `.db` do SQLite é criado/atualizado automaticamente na primeira execução e persiste
  entre reinicializações da aplicação.

## Como rodar o back-end

Pré-requisito: [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd backend
dotnet run --project src/ControleGastos.Api
```

A API sobe em `http://localhost:5080` e aplica as migrations do EF Core automaticamente na
primeira execução, criando o arquivo `controle_gastos.db` dentro de
`src/ControleGastos.Api/` (os dados persistem entre execuções).

Swagger/OpenAPI disponível em `http://localhost:5080/swagger`.

## Como rodar o front-end

Pré-requisito: [Node.js](https://nodejs.org/) 18+.

```bash
cd frontend
npm install
npm run dev
```

O front-end sobe em `http://localhost:5173` e já vem configurado para consumir a API em
`http://localhost:5080/api` (o back-end já libera CORS para essa origem). Para apontar para
outra URL de API, defina a variável de ambiente `VITE_API_URL` (ex.: em um arquivo `.env.local`
dentro de `frontend/`).

Rode o back-end e o front-end em terminais separados, nessa ordem, para a aplicação funcionar
de ponta a ponta.

## Como rodar os testes

```bash
cd backend
dotnet test
```

Cobre as regras de negócio críticas: menor de idade restrito a despesas, transação com pessoa
inexistente, cascade delete (validado com SQLite real) e cálculo de totais por pessoa e geral,
tanto em testes unitários quanto de integração (ver [Decisões técnicas](#decisões-técnicas)).
