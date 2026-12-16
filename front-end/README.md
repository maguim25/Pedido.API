# Gerenciamento de pedidos

Aplicação em português para consultar, iniciar e fechar pedidos e gerenciar os produtos da loja. Usa Angular 21 standalone, TypeScript estrito, Angular Material, RxJS, HttpClient, Reactive Forms, Router e SCSS. As fontes Inter e Material Icons são empacotadas localmente.

## Execução local

Ambiente usado para desenvolvimento: Node.js 22.13.0, npm 10.9.2 e SDK .NET 10 para a API deste repositório. Execute os comandos a partir de `front-end`.

Se a API ainda não estiver em execução, abra um terminal e rode:

```powershell
dotnet run --project ../src/Presentation/Pedido.Presentation.API.csproj --launch-profile http
```

Em outro terminal, instale as dependências pelo lockfile e inicie o frontend:

```powershell
if (!(Test-Path .env)) { Copy-Item .env.example .env }
npm ci --legacy-peer-deps
npm start
```

Abra [a listagem](http://localhost:4200/pedidos). No PowerShell, use `npm.cmd` se a política local bloquear o script npm.ps1. A opção de instalação reproduz a resolução do lockfile, pois o npm 10.9.2 falhou internamente em edgesOut na instalação padrão.

## Ambientes

O serviço utiliza `environment.apiUrl`. Em desenvolvimento, `angular.json` substitui o arquivo de produção por `src/environments/environment.development.ts`. O navegador usa `/api` e o proxy `proxy.conf.mjs` remove esse prefixo e encaminha as chamadas ao endereço definido por `API_URL=http://localhost:5000` no `.env` da raiz do frontend. A variável de ambiente do processo tem prioridade. Na ausência do arquivo local, o proxy usa `.env.example`. Reinicie o servidor Angular após mudanças. O Git ignora o arquivo local. Não inclua segredos no frontend. Isso evita a necessidade de CORS no backend.

Em produção, configure o servidor para encaminhar `/api/*` à API sem o prefixo, ou ajuste `src/environments/environment.ts` antes do build. Para outra origem, o servidor precisa permitir CORS. Sirva `dist/pedidos/browser` com fallback para `index.html` nas rotas da aplicação, preservando os caminhos da API e dos arquivos estáticos.

## Verificações

- `npm run lint` executa ESLint em TypeScript e templates.
- `npm run build` compila em modo de produção.

## Estrutura e responsabilidades

```text
src/
  main.ts, index.html, styles.scss
  environments/                     desenvolvimento e produção
  styles/                           variáveis, tema Material e reset
  app/
    app.component.*, app.config.ts, app.routes.ts
    core/                           layout, interceptor HTTP e notificações
    shared/components/              cabeçalho, menu, confirmação, loading e estado vazio
    pages/not-found/                rota desconhecida
    features/pedidos/
      pedidos.routes.ts             rotas e escopo da fachada
      models/, enums/, dtos/        contratos HTTP
      services/                     PedidoService
      facades/                      PedidoFacade
      components/                   filtros, status, tabelas e formulário
      pages/                        pedido-list e pedido-details
```

Os componentes OnPush recebem dados e emitem eventos. As páginas coordenam navegação e diálogos. A fachada mantém BehaviorSubjects privados e expõe Observables consumidos com AsyncPipe. O serviço trabalha apenas com HTTP. A feature é carregada sob demanda.

A raiz redireciona a `/pedidos`. As opções Aberto e Fechado consultam a API com filtro e em paralelo buscam a lista completa para os indicadores. Todos usa uma única consulta. Ao entrar em `/pedidos/:id`, inclusive após recarregar, a fachada consulta a lista geral e procura o ID recebido na rota.

Consultas substituídas são canceladas com switchMap. O exhaustMap evita escritas simultâneas e não há repetição automática. A resposta de cada escrita atualiza os dados. A criação leva aos detalhes pelo ID retornado. O contador de 50 caracteres é orientativo. O servidor decide se aceita a operação. Falhas de leitura aparecem na tela com opção de nova consulta e falhas de escrita aparecem uma vez no MatSnackBar.

## Contrato da API

Conferido em `../src/Presentation/Pedidos/GerenciarPedidosController.cs` e `../src/Domain/PedidoResponse.cs`. Pedido contém id textual, status Aberto ou Fechado e produtos com id textual e descricao. Erros de domínio usam HTTP 422 com o campo mensagem.

| Método | Caminho | Corpo | Resposta de sucesso |
| --- | --- | --- | --- |
| GET | /pedidos | nenhum | 200, lista de pedidos |
| GET | /pedidos?status=Todos, Aberto ou Fechado (um por vez) | nenhum | 200, lista de pedidos |
| POST | /pedidos | nenhum | 201, pedido criado |
| POST | /pedidos/{pedidoId}/produtos | `{"descricao":"Café"}` | 200, pedido atualizado |
| DELETE | /pedidos/{pedidoId}/produtos/{produtoId} | nenhum | 200, pedido atualizado |
| POST | /pedidos/{pedidoId}/fechar | nenhum | 200, pedido atualizado |

## Limitações

A API não fornece data de criação, paginação ou consulta individual. O custo dos indicadores e dos detalhes cresce com a lista completa. O backend local usa memória e perde os pedidos ao reiniciar. Não há dados simulados no aplicativo.
