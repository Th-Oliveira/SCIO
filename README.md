# SCIO - Sistema de Comparação Inteligente de Orçamentos

Projeto acadêmico da disciplina **Clean Code e Padrões de Projeto**, desenvolvido em C# com .NET 10.

O SCIO é uma API REST que permite cadastrar cotações, receber orçamentos de fornecedores e comparar propostas considerando preço, prazo de entrega e garantia. O sistema também conta com autenticação pelo Google, notificações Push e recomendações com apoio de IA local.

## Tecnologias e estrutura

- C# / ASP.NET Core 10, Entity Framework Core e SQLite;
- ASP.NET Core Identity, JWT e Google OpenID Connect;
- ntfy, Ollama (Qwen2.5:3b) e xUnit / Coverlet.

```text
src/
  SCIO.API/             Controllers e configuração da API
  SCIO.Application/     Serviços e contratos da aplicação
  SCIO.Domain/          Entidades e regras de negócio
  SCIO.Infrastructure/  Persistência e integrações
tests/SCIO.Tests/      Testes automatizados
documentacao/         Scripts PowerShell de validação
evidencias/           Registros do desenvolvimento (quando disponibilizados)
```

## 1. Pré-requisitos

- SDK do .NET 10;
- Git e PowerShell (comandos abaixo voltados ao Windows);
- Ollama para os testes com IA; internet para baixar dependências e testar o ntfy e Google.

Execute os comandos a partir da raiz do repositório clonado. Não é necessário instalar um servidor de banco de dados.

```powershell
dotnet --version
dotnet restore
dotnet tool restore
dotnet dev-certs https --trust
```

## 2. Configurar a chave JWT

O projeto já possui `UserSecretsId`. Gere uma chave própria, sem publicar seu valor:

```powershell
$bytes = New-Object byte[] 64
$gerador = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$gerador.GetBytes($bytes)
$chave = [Convert]::ToBase64String($bytes)
dotnet user-secrets set "Jwt:Chave" $chave --project src/SCIO.API
$gerador.Dispose()
Remove-Variable chave, bytes, gerador
```

Os segredos são destinados ao ambiente local de desenvolvimento e não devem ser enviados ao Git.

## 3. Criar o banco e iniciar a API

```powershell
Set-Location src/SCIO.API
$env:ASPNETCORE_ENVIRONMENT = "Development"

dotnet ef database update --project ../SCIO.Infrastructure --startup-project .
dotnet ef migrations list --project ../SCIO.Infrastructure --startup-project .

dotnet run --no-launch-profile --urls "https://localhost:7080"
```

As migrations existentes criam o arquivo `src/SCIO.API/scio.db`, as tabelas do domínio e do Identity, incluindo os perfis Solicitante e Fornecedor. Não é necessário criar novas migrations.

API: `https://localhost:7080`.

OpenAPI (Development): `https://localhost:7080/openapi/v1.json`.

Mantenha esse terminal aberto durante os testes HTTP. Caso o Postman não confie no certificado local, utilize o PowerShell com o certificado de desenvolvimento confiável, sem desativar globalmente a validação SSL.

## 4. Configurar a IA local

Instale o [Ollama](https://ollama.com/download) e mantenha-o em execução. Em outro terminal:

```powershell
ollama pull qwen2.5:3b
ollama list
Test-NetConnection 127.0.0.1 -Port 11434
```

O SCIO usa `http://127.0.0.1:11434/` e o modelo `qwen2.5:3b` por padrão. Não é necessária uma chave de API de IA. A IA seleciona um critério de destaque dentro dos permitidos; o C# compõe a recomendação usando os dados reais, preservando a classificação. Se a IA estiver indisponível, a comparação permanece funcional.

## 5. Configurar o Google SSO (opcional)

A autenticação convencional e os scripts locais não dependem de credenciais Google. Para testar o SSO, utilize um cliente OAuth de aplicativo da Web em um projeto autorizado no [Google Auth Platform](https://console.cloud.google.com/auth/overview). Configure a URI de redirecionamento `https://localhost:7080/signin-google` e os escopos básicos `openid`, `email` e `profile`.

Na raiz do repositório, armazene as credenciais próprias (não as inclua no código):

```powershell
$cliente = Read-Host "Client ID"
$segredo = [System.Net.NetworkCredential]::new("", (Read-Host "Client Secret" -AsSecureString)).Password
dotnet user-secrets set "Google:ClientId" $cliente --project src/SCIO.API
dotnet user-secrets set "Google:ClientSecret" $segredo --project src/SCIO.API
Remove-Variable cliente, segredo
```

Reinicie a API e abra `https://localhost:7080/api/autenticacao/google/iniciar` no navegador. Após autenticar-se com uma conta autorizada, use o token retornado pelo SCIO como Bearer Token em `GET /api/autenticacao/eu`. Não compartilhe o token. Novas contas Google recebem o perfil Solicitante.

## 6. Executar os testes

Na raiz do repositório, preferencialmente com a API encerrada para evitar bloqueios durante a compilação:

```powershell
dotnet build
dotnet test --no-build
dotnet test --collect:"XPlat Code Coverage" --results-directory ".\TestResults\Cobertura"
dotnet package list --vulnerable --include-transitive
```

O último ciclo de testes registrou 51 testes xUnit aprovados. A cobertura de linhas medida foi de 33,03% no conjunto dos módulos instrumentados, 98,16% no Domain e 89,55% na Application. O relatório inclui migrations geradas automaticamente, não inclui a API e não contabiliza os scripts HTTP executados separadamente.

### Testes HTTP

Com a API em execução e o Ollama disponível, abra outro PowerShell na raiz:

```powershell
.\documentacao\Testar-Etapa07.ps1
.\documentacao\Testar-Etapa08.ps1
.\documentacao\Testar-Etapa09.ps1
.\documentacao\Testar-Etapa10.ps1
.\documentacao\Testar-Etapa11.ps1
```

Os scripts criam usuários e registros fictícios no banco local. Na última regressão, as 60 verificações foram aprovadas. O teste da Etapa 10 depende da disponibilidade do ntfy. Para observar a notificação no navegador, execute `.\documentacao\Testar-Etapa10.ps1 -AcompanharNoNavegador` e acompanhe o canal apresentado pelo script.

Para testar a indisponibilidade da IA, encerre somente o Ollama, confirme que a porta 11434 está indisponível e execute:

```powershell
.\documentacao\Testar-Etapa11.ps1 -SemIa
```

A classificação deve permanecer correta. Reinicie o Ollama após o teste.

## 7. Principais endpoints

Todos os endpoints protegidos recebem o token JWT no cabeçalho `Authorization: Bearer <token>`.

- `POST /api/autenticacao/registro` e `POST /api/autenticacao/login` — cadastro e login;
- `GET /api/autenticacao/eu` — conta autenticada;
- `GET /api/autenticacao/google/iniciar` e `/api/autenticacao/google/concluir` — SSO;
- `POST /api/fornecedores`, `POST /api/fornecedores/proprio`, `GET /api/fornecedores` — fornecedores;
- `POST /api/cotacoes`, `GET /api/cotacoes`, `GET /api/cotacoes/recebidas`, `POST /api/cotacoes/vinculos` — cotações e vínculos;
- `POST /api/orcamentos/manual`, `POST /api/orcamentos/envio` — cadastro de propostas;
- `GET /api/orcamentos/cotacao/{cotacaoId}`, `GET /api/orcamentos/cotacao/{cotacaoId}/proprios` — consultas;
- `POST /api/comparacoes` — comparação inteligente;
- `POST /api/recomendacoes` — comparação com análise complementar;
- `POST /api/notificacoes/canal`, `DELETE /api/notificacoes/canal` — ativação e desativação de notificações.

Os scripts em `documentacao/` apresentam exemplos dos corpos das requisições e dos perfis de acesso. Os perfis de comparação incluem equilibrado, economia, rapidez, garantia e personalizado.

## 8. Clean Code, SOLID e padrões GoF

O código utiliza nomes relacionados ao domínio, métodos com responsabilidades definidas, abstrações e injeção de dependências. Os exemplos principais de SOLID incluem a separação dos serviços de orçamento (SRP), extensão das estratégias (OCP), contrato das estratégias (LSP), interfaces específicas (ISP) e dependência de contratos de integração (DIP).

- **Builder (criacional):** construção dos perfis de comparação em `DiretorPerfilComparacao` e `ConstrutorPerfilComparacao`.
- **Strategy (comportamental):** avaliação por preço, prazo e garantia em `ComparadorOrcamentos` e `IEstrategiaAvaliacao`.
- **Observer (comportamental):** publicação do evento de orçamento recebido e acionamento dos observadores.
- **Adapter (estrutural):** `AdaptadorNtfy` e `AdaptadorOllama`, isolando as APIs externas.

## 9. Limitações da demonstração

O projeto não possui front-end próprio. Os canais ntfy públicos são exclusivos para demonstrações com dados fictícios, ativados em Development e mantidos em memória. Nomes aleatórios não garantem privacidade; nenhuma informação pessoal ou comercial é enviada nas mensagens. A análise da IA destaca principalmente as duas primeiras opções e não substitui a decisão do usuário.

## 10. Rubricas

A conferência abaixo segue os 16 itens da rubrica da entrega final da disciplina, organizados nos mesmos quatro grupos. Para cada item, apresentamos nossa autoavaliação, como ele foi demonstrado e onde consultar o código. Os links levam diretamente aos arquivos do repositório.

### 10.1. Aplicar boas práticas de Clean Code e refatoração

#### Rubrica 01 - Nomes significativos e relacionados ao domínio

**Situação:** Atendida.

Utilizamos nomes em português que representam as operações e os conceitos do sistema, como `Orcamento`, `Cotacao`, `Preco`, `PrazoEntregaDias`, `GarantiaMeses` e `VincularFornecedorAsync`. Os nomes exigidos pelo C# e pelos frameworks foram preservados.

**Onde consultar:** [Orcamento.cs](src/SCIO.Domain/Entities/Orcamento.cs) - propriedades da entidade; [ServicoCotacao.cs](src/SCIO.Application/Services/ServicoCotacao.cs) - `VincularFornecedorAsync`.

#### Rubrica 02 - Funções pequenas, responsabilidade única e redução de duplicações

**Situação:** Atendida.

O cadastro manual e o envio de orçamentos reutilizam o método `RegistrarAsync`, evitando repetir a criação e a persistência da entidade. A verificação do vínculo com o fornecedor também foi extraída para um método compartilhado. No comparador, validação, avaliação, cálculo e classificação são operações separadas.

**Onde consultar:** [ServicoOrcamento.cs](src/SCIO.Application/Services/ServicoOrcamento.cs) - `CadastrarManualAsync`, `EnviarAsync`, `RegistrarAsync` e `BuscarFornecedorVinculadoAsync`; [ComparadorOrcamentos.cs](src/SCIO.Domain/Strategies/ComparadorOrcamentos.cs) - `ValidarOrcamentos`, `AvaliarCriterio`, `CalcularPontuacao` e `Classificar`.

#### Rubrica 03 - Controle de aninhamentos e limite de dois parâmetros por função

**Situação:** Atendida no código próprio revisado.

Utilizamos validações antecipadas e estratégias polimórficas para evitar cadeias de condicionais. Os dados de cadastro e comparação são agrupados em objetos com significado no domínio, em vez de serem passados como vários parâmetros isolados. Por exemplo, `CadastrarManualAsync` recebe apenas os dados do orçamento e o identificador do solicitante; o construtor de `Orcamento` recebe o identificador da cotação e os dados do orçamento.

**Onde consultar:** [ServicoOrcamento.cs](src/SCIO.Application/Services/ServicoOrcamento.cs) - `CadastrarManualAsync`; [DadosCadastroOrcamento.cs](src/SCIO.Application/DTOs/DadosCadastroOrcamento.cs); [DadosOrcamento.cs](src/SCIO.Domain/ValueObjects/DadosOrcamento.cs); [Orcamento.cs](src/SCIO.Domain/Entities/Orcamento.cs) - construtor; [ComparadorOrcamentos.cs](src/SCIO.Domain/Strategies/ComparadorOrcamentos.cs) - `ValidarOrcamentos` e `AvaliarCriterio`.

A revisão se refere às declarações e estruturas do código escrito para o projeto; chamadas de APIs de bibliotecas e migrations geradas pelo EF Core não são métodos próprios.

#### Rubrica 04 - Comentários necessários e formatação consistente

**Situação:** Atendida.

Priorizamos código autoexplicativo, com nomes claros, indentação e separação visual entre métodos. O arquivo `.editorconfig` registra as convenções do projeto. Evitamos comentários que apenas repetem o que o código já expressa; comentários gerados pelas ferramentas não são parte dessa decisão de escrita.

**Onde consultar:** [.editorconfig](.editorconfig); [ServicoOrcamento.cs](src/SCIO.Application/Services/ServicoOrcamento.cs); [ConstrutorPerfilComparacao.cs](src/SCIO.Domain/Builders/ConstrutorPerfilComparacao.cs).

### 10.2. Aplicar os princípios SOLID

#### Rubrica 05 - Interfaces e abstrações adequadas

**Situação:** Atendida.

Criamos contratos para as operações de persistência, avaliação de orçamentos e integração externa. Os serviços de aplicação trabalham com essas abstrações, sem depender diretamente do SQLite, do ntfy ou do Ollama.

**Onde consultar:** [IRepositorioOrcamento.cs](src/SCIO.Domain/Repositories/IRepositorioOrcamento.cs); [IEstrategiaAvaliacao.cs](src/SCIO.Domain/Strategies/IEstrategiaAvaliacao.cs); [INotificadorPush.cs](src/SCIO.Application/Notifications/INotificadorPush.cs); [IAnaliseOrcamentos.cs](src/SCIO.Application/Intelligence/IAnaliseOrcamentos.cs).

#### Rubrica 06 - Princípio da Responsabilidade Única (SRP)

**Situação:** Atendida.

Separamos as responsabilidades do cadastro de orçamentos, da publicação do evento e da comunicação externa. O serviço de envio coordena a operação; o publicador aciona os observadores; o adaptador realiza a comunicação HTTP com o ntfy. Na integração com IA, o compositor monta o texto com os dados reais, enquanto o adaptador cuida da comunicação e interpretação da resposta do modelo.

**Onde consultar:** [ServicoEnvioOrcamento.cs](src/SCIO.Application/Services/ServicoEnvioOrcamento.cs); [PublicadorOrcamentoRecebido.cs](src/SCIO.Application/Notifications/PublicadorOrcamentoRecebido.cs); [AdaptadorNtfy.cs](src/SCIO.Infrastructure/Notifications/AdaptadorNtfy.cs); [CompositorRecomendacao.cs](src/SCIO.Infrastructure/Intelligence/CompositorRecomendacao.cs); [AdaptadorOllama.cs](src/SCIO.Infrastructure/Intelligence/AdaptadorOllama.cs).

#### Rubrica 07 - Verificação de violações dos princípios SOLID

**Situação:** Atendida na autoavaliação; não identificamos violação impeditiva nos exemplos revisados.

A pergunta original verifica se houve violação de algum princípio. Buscamos evitá-las separando responsabilidades, utilizando contratos específicos e registrando implementações por injeção de dependência. As estratégias podem ser substituídas pelo mesmo contrato, respeitando os dados e condições esperados pelo comparador. A avaliação não representa uma prova formal de ausência de violações em todo o código.

**Onde consultar:** [ComparadorOrcamentos.cs](src/SCIO.Domain/Strategies/ComparadorOrcamentos.cs); [ServicoRecomendacao.cs](src/SCIO.Application/Services/ServicoRecomendacao.cs); [ConfiguracaoRepositorios.cs](src/SCIO.Infrastructure/ConfiguracaoRepositorios.cs); [Program.cs](src/SCIO.API/Program.cs).

#### Rubrica 08 - Aplicação e explicação de dois ou mais princípios SOLID

**Situação:** Atendida. Apresentamos exemplos dos cinco princípios.

- **SRP (Single Responsibility Principle):** separar responsabilidades para que mudanças no envio de notificações não exijam alterar o cadastro manual de orçamentos. Consulte [ServicoEnvioOrcamento.cs](src/SCIO.Application/Services/ServicoEnvioOrcamento.cs) e [ServicoOrcamento.cs](src/SCIO.Application/Services/ServicoOrcamento.cs).
- **OCP (Open/Closed Principle):** permitir extensão sem alterar a lógica central. O [ComparadorOrcamentos.cs](src/SCIO.Domain/Strategies/ComparadorOrcamentos.cs) recebe estratégias pelo contrato `IEstrategiaAvaliacao`. O teste `DeveAceitarNovaEstrategiaSemAlterarComparador`, em [ComparadorOrcamentosTests.cs](tests/SCIO.Tests/Domain/ComparadorOrcamentosTests.cs), demonstra essa extensão.
- **LSP (Liskov Substitution Principle):** permitir que as implementações sejam utilizadas pelo mesmo contrato sem exigir alterações no consumidor. Consulte [IEstrategiaAvaliacao.cs](src/SCIO.Domain/Strategies/IEstrategiaAvaliacao.cs), [AvaliacaoPorPreco.cs](src/SCIO.Domain/Strategies/AvaliacaoPorPreco.cs), [AvaliacaoPorPrazo.cs](src/SCIO.Domain/Strategies/AvaliacaoPorPrazo.cs) e [AvaliacaoPorGarantia.cs](src/SCIO.Domain/Strategies/AvaliacaoPorGarantia.cs). Cada estratégia retorna as pontuações pelo identificador do orçamento, conforme esperado pelo comparador.
- **ISP (Interface Segregation Principle):** oferecer contratos focados nas necessidades de seus consumidores, sem obrigá-los a depender de operações que não utilizam. Consulte [INotificadorPush.cs](src/SCIO.Application/Notifications/INotificadorPush.cs) e [IObservadorOrcamentoRecebido.cs](src/SCIO.Application/Notifications/IObservadorOrcamentoRecebido.cs).
- **DIP (Dependency Inversion Principle):** depender de abstrações em vez de implementações de infraestrutura. O [ServicoRecomendacao.cs](src/SCIO.Application/Services/ServicoRecomendacao.cs) recebe `IAnaliseOrcamentos`, e o adaptador concreto é registrado em [ConfiguracaoInteligencia.cs](src/SCIO.API/ConfiguracaoInteligencia.cs).

### 10.3. Aplicar os padrões de projeto GoF

#### Rubrica 09 - Entendimento sobre quando e como utilizar padrões de projeto

**Situação:** Atendida.

Os padrões foram escolhidos a partir de problemas reais do SCIO: Builder para construir perfis com diferentes pesos, Strategy para variar a avaliação, Observer para reagir ao recebimento de um orçamento e Adapter para integrar serviços externos. Dessa forma, cada padrão possui uma finalidade específica, sem ser acrescentado apenas para atender à atividade.

**Onde consultar:** [DiretorPerfilComparacao.cs](src/SCIO.Domain/Builders/DiretorPerfilComparacao.cs); [ComparadorOrcamentos.cs](src/SCIO.Domain/Strategies/ComparadorOrcamentos.cs); [PublicadorOrcamentoRecebido.cs](src/SCIO.Application/Notifications/PublicadorOrcamentoRecebido.cs); [AdaptadorNtfy.cs](src/SCIO.Infrastructure/Notifications/AdaptadorNtfy.cs); [AdaptadorOllama.cs](src/SCIO.Infrastructure/Intelligence/AdaptadorOllama.cs).

#### Rubrica 10 - Padrão de projeto criacional

**Situação:** Atendida - Builder.

O Builder separa a construção de um perfil de comparação do seu uso. O diretor organiza a sequência de construção, o construtor adiciona e valida os critérios, e o produto final é o `PerfilComparacao`. Isso permite criar perfis predefinidos ou personalizados sem um construtor com vários parâmetros.

**Onde consultar:** [IConstrutorPerfilComparacao.cs](src/SCIO.Domain/Builders/IConstrutorPerfilComparacao.cs); [ConstrutorPerfilComparacao.cs](src/SCIO.Domain/Builders/ConstrutorPerfilComparacao.cs) - `Iniciar`, `AdicionarCriterio` e `Construir`; [DiretorPerfilComparacao.cs](src/SCIO.Domain/Builders/DiretorPerfilComparacao.cs) - `ConstruirPredefinido` e `ConstruirPersonalizado`; [PerfilComparacao.cs](src/SCIO.Domain/ValueObjects/PerfilComparacao.cs). Testes: [PerfilComparacaoTests.cs](tests/SCIO.Tests/Domain/PerfilComparacaoTests.cs).

#### Rubrica 11 - Padrão de projeto estrutural

**Situação:** Atendida - Adapter.

O Adapter converte as operações internas do sistema em requisições compreendidas pelas APIs externas. O `AdaptadorNtfy` implementa o contrato de notificações e o `AdaptadorOllama` implementa o contrato de análise de orçamentos. Assim, os detalhes HTTP e a interpretação das respostas ficam isolados na infraestrutura.

**Onde consultar:** [INotificadorPush.cs](src/SCIO.Application/Notifications/INotificadorPush.cs); [AdaptadorNtfy.cs](src/SCIO.Infrastructure/Notifications/AdaptadorNtfy.cs) - `NotificarAsync`; [IAnaliseOrcamentos.cs](src/SCIO.Application/Intelligence/IAnaliseOrcamentos.cs); [AdaptadorOllama.cs](src/SCIO.Infrastructure/Intelligence/AdaptadorOllama.cs) - `AnalisarAsync` e `CriarRequisicao`. Testes: [RecomendacaoTests.cs](tests/SCIO.Tests/Application/RecomendacaoTests.cs).

#### Rubrica 12 - Padrão de projeto comportamental

**Situação:** Atendida - Strategy e Observer.

O Strategy permite avaliar os orçamentos por preço, prazo ou garantia por meio de implementações intercambiáveis. O comparador combina as pontuações de acordo com o perfil escolhido, sem concentrar os algoritmos em uma sequência de condicionais.

O Observer permite que a aplicação publique o evento de recebimento de um orçamento após a persistência. Os observadores registrados recebem o evento, e o observador de notificações encaminha a mensagem ao solicitante que ativou seu canal.

**Onde consultar:** [IEstrategiaAvaliacao.cs](src/SCIO.Domain/Strategies/IEstrategiaAvaliacao.cs); [ComparadorOrcamentos.cs](src/SCIO.Domain/Strategies/ComparadorOrcamentos.cs) - `AvaliarCriterio`; [PublicadorOrcamentoRecebido.cs](src/SCIO.Application/Notifications/PublicadorOrcamentoRecebido.cs) - `PublicarAsync`; [ObservadorNotificacaoPush.cs](src/SCIO.Application/Notifications/ObservadorNotificacaoPush.cs) - `AtualizarAsync`; [ServicoEnvioOrcamento.cs](src/SCIO.Application/Services/ServicoEnvioOrcamento.cs) - `EnviarAsync`. Testes: [ComparadorOrcamentosTests.cs](tests/SCIO.Tests/Domain/ComparadorOrcamentosTests.cs) e [NotificacoesTests.cs](tests/SCIO.Tests/Application/NotificacoesTests.cs).

### 10.4. Aplicar código adaptável através de padrões de projeto

#### Rubrica 13 - Extensibilidade sem alterar funcionalidades existentes

**Situação:** Atendida.

Podemos acrescentar uma nova implementação de `IEstrategiaAvaliacao` sem modificar o algoritmo central do comparador, como demonstrado em um teste automatizado. Também é possível registrar outros observadores ou substituir um adaptador de integração sem modificar seus consumidores. A inclusão de critérios completamente novos ainda pode exigir ajustes de registro, perfis predefinidos e critérios reconhecidos pelo compositor de recomendações; a extensibilidade não significa ausência de qualquer alteração no projeto.

**Onde consultar:** [ComparadorOrcamentosTests.cs](tests/SCIO.Tests/Domain/ComparadorOrcamentosTests.cs) - `DeveAceitarNovaEstrategiaSemAlterarComparador`; [PublicadorOrcamentoRecebido.cs](src/SCIO.Application/Notifications/PublicadorOrcamentoRecebido.cs); [Program.cs](src/SCIO.API/Program.cs); [ConfiguracaoInteligencia.cs](src/SCIO.API/ConfiguracaoInteligencia.cs).

#### Rubrica 14 - Arquitetura em camadas e separação de responsabilidades

**Situação:** Atendida.

O Domain concentra entidades, Builder, Strategy e contratos de persistência; a Application coordena os casos de uso e o Observer; a Infrastructure implementa os repositórios e adaptadores; a API recebe as requisições e configura as dependências. O Domain não referencia as outras camadas, e a Application referencia somente o Domain. A API é o ponto de composição das implementações concretas.

**Onde consultar:** [SCIO.Domain.csproj](src/SCIO.Domain/SCIO.Domain.csproj); [SCIO.Application.csproj](src/SCIO.Application/SCIO.Application.csproj); [SCIO.Infrastructure.csproj](src/SCIO.Infrastructure/SCIO.Infrastructure.csproj); [SCIO.API.csproj](src/SCIO.API/SCIO.API.csproj); [Program.cs](src/SCIO.API/Program.cs).

#### Rubrica 15 - Integração com APIs de terceiros

**Situação:** Atendida.

Aplicamos Adapter nas integrações com a API HTTP do ntfy e a API REST local do Ollama, mantendo a lógica de negócio independente desses serviços. Também implementamos autenticação externa com Google OpenID Connect. Os testes HTTP comprovaram o envio e recebimento da notificação e o funcionamento da recomendação com IA; a autenticação Google foi validada separadamente.

**Onde consultar:** [AdaptadorNtfy.cs](src/SCIO.Infrastructure/Notifications/AdaptadorNtfy.cs); [AdaptadorOllama.cs](src/SCIO.Infrastructure/Intelligence/AdaptadorOllama.cs); [ConfiguracaoAutenticacao.cs](src/SCIO.API/Authentication/ConfiguracaoAutenticacao.cs) - `AdicionarGoogle`; [GoogleController.cs](src/SCIO.API/Controllers/GoogleController.cs). Testes: [Testar-Etapa10.ps1](documentacao/Testar-Etapa10.ps1) e [Testar-Etapa11.ps1](documentacao/Testar-Etapa11.ps1).

#### Rubrica 16 - Padrões apoiando as estratégias de negócio

**Situação:** Atendida.

O principal diferencial do SCIO utiliza Builder para definir as prioridades do usuário e Strategy para avaliar e classificar as propostas. Uma mesma cotação pode ter um vencedor diferente quando o usuário prioriza economia, rapidez, garantia ou equilíbrio. O perfil personalizado permite informar pesos próprios, e o Adapter de IA acrescenta uma recomendação sem alterar a classificação calculada.

**Onde consultar:** [DiretorPerfilComparacao.cs](src/SCIO.Domain/Builders/DiretorPerfilComparacao.cs); [ServicoComparacao.cs](src/SCIO.Application/Services/ServicoComparacao.cs) - `CompararAsync`; [ComparadorOrcamentos.cs](src/SCIO.Domain/Strategies/ComparadorOrcamentos.cs) - `CalcularPontuacao` e `Classificar`; [ServicoRecomendacao.cs](src/SCIO.Application/Services/ServicoRecomendacao.cs). Testes: [Testar-Etapa08.ps1](documentacao/Testar-Etapa08.ps1) e [Testar-Etapa11.ps1](documentacao/Testar-Etapa11.ps1).