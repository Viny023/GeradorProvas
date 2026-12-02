# API de cadastro de questões e geração de provas

Projeto final de POO II (FSG, 2026/2). Feito em .NET 10 / C# 14 / ASP.NET Core com controllers.

## Como rodar

```bash
dotnet build
dotnet run --project GeradorProvas.Apresentacao --launch-profile http
```

A API sobe em `http://localhost:5111`. Abra `GeradorProvas.Apresentacao/GeradorProvas.http` no VS Code (extensão REST Client), no Visual Studio ou no Rider e execute as requisições **em ordem**: os dados ficam em memória, então primeiro cadastre as questões e depois gere a prova.

## Estrutura (4 projetos)

```
GeradorProvas.Apresentacao  ──► GeradorProvas.Aplicacao ──► GeradorProvas.Dominio
            │                            ▲
            └──► GeradorProvas.Infraestrutura ┘ (implementa as interfaces da Aplicação)
```

| Projeto | Responsabilidade |
|---|---|
| **Dominio** | `Alternativa`, `Questao`, `Prova`, `RegraNegocioException`. Não referencia nenhum outro projeto. As entidades se validam no construtor e expõem as listas como `IReadOnlyList`. |
| **Aplicacao** | Contratos (`IRepositorioQuestoes`, `IRepositorioProvas`, `IEmbaralhador`), os 4 serviços, `MapeadorProva`, `RecursoNaoEncontradoException` e os DTOs (`record`). |
| **Infraestrutura** | Repositórios em memória (listas) e `EmbaralhadorAleatorio` (Fisher-Yates com `Random` injetado). |
| **Apresentacao** | `QuestoesController`, `ProvasController` e `Program.cs` (composição da injeção de dependência). |

## Mapa de status HTTP

| Situação | Exceção | Status |
|---|---|---|
| Dados inválidos (RN01, campos da prova) | `ArgumentException` (lançada pelo domínio/serviço) | 400 |
| Cdotnet run --project GeradorProvas.Apresentacao --launch-profile httpampo obrigatório ausente no JSON | validação automática do `[ApiController]` | 400 |
| Filtro com menos questões que o pedido (RN02) | `RegraNegocioException` | 422 |
| Id inexistente (RN06) | `RecursoNaoEncontradoException` | 404 |

## Caminho do `POST /provas` pelas camadas (roteiro da apresentação)

1. **Apresentação:** o `ProvasController.Gerar` recebe o JSON já convertido em `GeracaoProvaDto` e só chama `ServicoGeradorProva.GerarProva`. Não tem nenhuma regra de negócio aqui.
2. **Aplicação:** o `ServicoGeradorProva`
   1. valida o DTO (nome, disciplina, conteúdos, `numeroQuestoes > 0`). Se falhar, lança `ArgumentException` (400);
   2. pede ao `IRepositorioQuestoes.Filtrar` as questões da disciplina cujo conteúdo está na lista;
   3. **RN02:** se vierem menos questões que o pedido, lança `RegraNegocioException` com a quantidade encontrada (422);
   4. **RN03:** chama `IEmbaralhador.Embaralhar` e pega as N primeiras. Como é uma permutação, não há repetição;
   5. obtém o próximo id em `IRepositorioProvas`, cria a `Prova` (que se valida no **Domínio**) e a adiciona ao repositório;
   6. converte com `MapeadorProva.ParaDto` (numeração a partir de 1 e letras A, B, C… pela RN04).
3. **Infraestrutura:** quem atende as interfaces são `RepositorioQuestoesEmMemoria`, `RepositorioProvasEmMemoria` e `EmbaralhadorAleatorio`. O serviço não conhece essas classes; o `Program.cs` faz a ligação.
4. **Volta ao controller:** ele responde `201 Created`, com o header `Location: /provas/{id}` e a prova no corpo.

O `GET /provas/{id}` só lê a prova guardada. Ele não sorteia de novo, então as questões voltam na mesma ordem.

## Conteúdos da disciplina

- **Encapsulamento:** `Questao` e `Prova` validam a si mesmas; listas privadas (`_alternativas`, `_questoes`) expostas só para leitura.
- **SRP:** cada serviço tem uma única responsabilidade; `MapeadorProva` concentra a conversão de prova.
- **DIP / injeção de dependência:** os serviços recebem interfaces pelo construtor; o `Random` também é injetado (sem `new Random()`).
- **Repository + Service Layer:** repositórios abstraem o armazenamento; serviços orquestram o caso de uso.
- **DTO:** a API nunca expõe as classes de domínio.

## Decisões de implementação

- **Ids sem buraco (RN05):** `ObterProximoId()` só *consulta* o próximo id; ele é efetivado em `Adicionar`. Assim, uma questão inválida não "queima" um id.
- **Repositórios thread-safe:** como são Singletons compartilhados entre requisições, o acesso às listas usa `lock`.
- **Comparação de disciplina/conteúdo** ignora maiúsculas/minúsculas (`"solid"` encontra `"SOLID"`).
