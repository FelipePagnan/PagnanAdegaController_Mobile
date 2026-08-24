# 📦 ERP Adega Mobile

Aplicativo mobile desenvolvido com **.NET MAUI** para operação e acompanhamento de um sistema ERP voltado para **adegas, mercados e estabelecimentos de bebidas**.

O aplicativo funciona como cliente mobile do ERP, consumindo uma **API REST em .NET 8**, com autenticação baseada em token, seleção de filial a partir do usuário autenticado e cache local em **SQLite** para consultas e sincronização de informações.

A interface utiliza **XAML**, o padrão arquitetural **MVVM** e **CommunityToolkit.Mvvm**, mantendo a separação entre apresentação, estado da tela, comunicação com a API e infraestrutura local.

> **Status:** aplicação mobile em desenvolvimento / evolução contínua.

---

## 📱 Funcionalidades

### 🔐 Autenticação

- Login utilizando e-mail e senha
- Autenticação através da API
- Armazenamento seguro do token
- Armazenamento do refresh token
- Persistência dos dados básicos do usuário
- Restauração da sessão entre execuções
- Logout
- Identificação da empresa e filial vinculadas ao usuário

### 📊 Dashboard

- Visualização dos principais indicadores
- Quantidade de alertas de estoque
- Identificação de alertas críticos
- Quantidade de vendas do dia
- Informações da empresa e usuário conectado
- Lista de alertas de estoque
- Vendas recentes
- Informação da última sincronização do cache

### 🛒 PDV — Ponto de Venda

- Busca de produtos por código de barras
- Busca de produtos por nome
- Inclusão de produtos na venda
- Incremento e decremento de quantidade
- Remoção de itens
- Cálculo dos totais da venda
- Aplicação de desconto
- Inclusão de múltiplas formas de pagamento
- Remoção de pagamentos
- Cálculo de valor pago e troco
- Finalização da venda
- Identificação da venda finalizada

Formas de pagamento suportadas atualmente:

- Dinheiro
- PIX
- Cartão de crédito
- Cartão de débito

### 📦 Estoque

- Consulta do estoque por filial
- Pesquisa de produtos
- Paginação
- Visualização de estoque físico
- Visualização de estoque disponível
- Visualização de estoque reservado
- Alertas de estoque
- Consulta de lotes próximos do vencimento
- Consulta de movimentações
- Registro de entrada
- Registro de saída
- Registro de ajuste de estoque
- Controle de lote
- Registro de custo unitário
- Registro de validade

Os níveis de alerta utilizados pelo aplicativo são:

- Normal
- Baixo
- Crítico
- Vencendo
- Vencido

### 🏷️ Produtos

- Consulta de produtos
- Pesquisa
- Paginação
- Exibição de categoria
- Exibição do preço de venda
- Identificação de produto ativo
- Sincronização dos produtos consultados com o cache local

### 🧾 Vendas

- Consulta das vendas
- Paginação
- Visualização de vendas recentes
- Cancelamento de vendas
- Exigência de motivo para cancelamento

### 🛍️ Compras

- Consulta dos pedidos de compra
- Paginação
- Visualização do status dos pedidos

Os pedidos possuem estados como:

- Rascunho
- Aguardando aprovação
- Aprovado
- Rejeitado
- Recebido
- Recebido parcialmente
- Cancelado

### 🏭 Fornecedores

- Consulta de fornecedores
- Pesquisa
- Paginação da listagem

### 👥 Clientes

- Consulta de clientes
- Pesquisa
- Listagem paginada

### 💰 Financeiro

- Consulta de contas a pagar
- Consulta de contas a receber
- Total a pagar
- Total a receber
- Saldo projetado

### 📋 Reservas

- Consulta de reservas
- Paginação
- Acompanhamento dos estados das reservas

Status suportados:

- Ativa
- Expirada
- Retirada
- Cancelada

### 🔄 Transferências

- Consulta de transferências entre unidades
- Paginação
- Acompanhamento do status da transferência

Status suportados:

- Solicitada
- Aprovada
- Separada
- Enviada
- Recebida
- Cancelada

### 🧮 Inventário

- Carregamento do estoque da filial
- Comparação entre saldo do sistema e quantidade contada
- Identificação de diferenças
- Registro do motivo do inventário
- Aplicação dos ajustes encontrados

### 🔔 Notificações

- Consulta de notificações
- Contagem de notificações não lidas
- Marcação de todas as notificações como lidas

### ⚙️ Configurações

- Nome do usuário
- E-mail
- Perfil
- Empresa
- Filial
- Inicial do usuário
- Logout

---

## 🏗️ Arquitetura

A aplicação segue uma arquitetura organizada em camadas lógicas, utilizando **MVVM** para separar interface e comportamento.

```text
ERP.Adega.Mobile
│
├── Models
│   ├── AuthModels.cs
│   ├── Common.cs
│   ├── Enums.cs
│   ├── EstoqueModels.cs
│   ├── OtherModels.cs
│   ├── ProdutoModels.cs
│   └── VendaModels.cs
│
├── ViewModels
│   ├── Base
│   │   └── BaseViewModel.cs
│   └── AllViewModels.cs
│
├── Views
│   ├── LoginPage
│   ├── DashboardPage
│   ├── PDVPage
│   ├── EstoquePage
│   ├── ProdutosPage
│   ├── VendasListPage
│   ├── ComprasPage
│   ├── FornecedoresPage
│   ├── FinanceiroPage
│   ├── ClientesPage
│   ├── ReservasPage
│   ├── TransferenciasPage
│   ├── InventarioPage
│   ├── NotificacoesPage
│   ├── ConfiguracoesPage
│   └── MoreMenuPage
│
├── Infrastructure
│   ├── ApiClient.cs
│   ├── TokenStorage.cs
│   └── LocalCache.cs
│
├── Converters
│   └── Converters.cs
│
├── Themes
│   ├── Colors.xaml
│   └── Styles.xaml
│
├── App.xaml
├── AppShell.xaml
└── MauiProgram.cs
```

---

## 🧩 Responsabilidades

### Models

Contém os modelos utilizados para comunicação com a API e representação dos dados na aplicação.

Entre eles:

- Usuário e autenticação
- Produtos
- Estoque
- Lotes
- Movimentações
- Vendas
- Pagamentos
- Fornecedores
- Clientes
- Compras
- Reservas
- Transferências
- Contas financeiras
- Inventário
- Notificações
- Dashboard

### ViewModels

Responsáveis pelo estado e comportamento das telas.

A aplicação possui ViewModels para:

- Login
- Dashboard
- PDV
- Estoque
- Produtos
- Vendas
- Compras
- Fornecedores
- Financeiro
- Clientes
- Reservas
- Transferências
- Inventário
- Notificações
- Configurações

O projeto utiliza **CommunityToolkit.Mvvm** para recursos como:

- `ObservableObject`
- `ObservableProperty`
- `RelayCommand`

### Views

Camada visual da aplicação desenvolvida em **XAML**.

A navegação principal é organizada através do **.NET MAUI Shell**, utilizando:

- Dashboard
- PDV
- Estoque
- Mais

O menu "Mais" disponibiliza os demais módulos do ERP.

### Infrastructure

Responsável pelos recursos técnicos compartilhados da aplicação.

#### ApiClient

Centraliza a comunicação HTTP com o backend.

Suporta:

- GET
- POST
- PUT
- DELETE
- Query parameters
- Serialização JSON
- Bearer Token
- Tratamento de erros da API
- Validação de conectividade para operações de alteração

#### TokenStorage

Responsável pelo gerenciamento da sessão autenticada.

Utiliza o **SecureStorage** do .NET MAUI para armazenar:

- Access token
- Refresh token
- Dados do usuário

Também mantém informações da filial associada à sessão.

#### LocalCacheDb

Implementa o cache local utilizando **SQLite**.

Atualmente são armazenados dados de consulta relacionados a:

- Produtos
- Estoque

O banco local é criado dentro do diretório de dados da aplicação.

---

## 🔄 Comunicação com o Backend

O aplicativo não concentra as regras de negócio e os dados oficiais localmente.

A arquitetura utiliza:

```text
┌─────────────────────────┐
│      ERP Adega Mobile   │
│        .NET MAUI        │
└────────────┬────────────┘
             │
             │ HTTP / JSON
             │ Bearer Token
             ▼
┌─────────────────────────┐
│       ERP Backend       │
│        .NET 8           │
│        REST API         │
└────────────┬────────────┘
             │
             ▼
┌─────────────────────────┐
│ Banco de dados oficial  │
└─────────────────────────┘

             │
             ▼
┌─────────────────────────┐
│ SQLite — Cache Mobile   │
│ Produtos / Estoque      │
└─────────────────────────┘
```

O backend é responsável pelos dados oficiais e pelas operações de alteração.

O aplicativo utiliza o SQLite como **cache local para consultas**, não como substituto do banco oficial.

---

## 🌐 Endpoints Consumidos

O aplicativo atualmente possui integração com endpoints relacionados aos seguintes módulos:

```text
/auth/login

/produtos
/produtos/{id}
/produtos/barcode/{codigo}

/estoque/{filialId}
/estoque/entrada
/estoque/saida
/estoque/ajuste
/estoque/alertas/{filialId}
/estoque/lotes-vencendo/{filialId}
/estoque/movimentacoes/{filialId}

/vendas
/vendas/{id}/cancelar

/compras

/fornecedores

/clientes

/financeiro/contas-pagar
/financeiro/contas-receber

/reservas

/transferencias

/notificacoes
/notificacoes/marcar-todas-lidas
```

> Os endpoints dependem da implementação e disponibilidade do backend ERP.

---

## 🧭 Navegação

A estrutura principal do Shell é:

```text
Login
 │
 └── Main
      │
      ├── Dashboard
      ├── PDV
      ├── Estoque
      └── Mais
           │
           ├── Produtos
           ├── Vendas
           ├── Compras
           ├── Fornecedores
           ├── Financeiro
           ├── Clientes
           ├── Reservas
           ├── Transferências
           ├── Inventário
           ├── Notificações
           └── Configurações
```

---

## 🛠️ Tecnologias Utilizadas

- **.NET 8**
- **.NET MAUI**
- **C#**
- **XAML**
- **CommunityToolkit.Mvvm 8.2.2**
- **CommunityToolkit.Maui 7.0.1**
- **SQLite**
- **sqlite-net-pcl 1.9.172**
- **SQLitePCLRaw.bundle_green 2.1.7**
- **Microsoft.Extensions.Http 8.0.0**
- **MVVM**
- **Dependency Injection**
- **REST API**
- **JSON**
- **Bearer Token**
- **SecureStorage**

---

## 📱 Plataformas

O projeto está configurado atualmente para:

- Android
- iOS

Targets definidos no projeto:

```xml
net8.0-android
net8.0-ios
```

A versão mínima configurada é:

| Plataforma | Versão mínima |
|---|---:|
| Android | API 24 |
| iOS | 15.0 |

---

## 🚀 Como Executar

### Pré-requisitos

Instale:

- Visual Studio 2022 com suporte a .NET MAUI
- .NET 8 SDK
- Workload do .NET MAUI
- Android SDK, para execução no Android
- Xcode, para desenvolvimento/publicação iOS em ambiente macOS

### Restaurar dependências

Na pasta do projeto:

```bash
dotnet restore
```

### Compilar

```bash
dotnet build
```

### Executar Android

```bash
dotnet build -f net8.0-android
```

Ou selecione um dispositivo/emulador Android no Visual Studio.

### Executar iOS

Em um ambiente macOS configurado com Xcode:

```bash
dotnet build -f net8.0-ios
```

---

## 🌐 Configuração da API

A URL da API é configurada atualmente em:

```text
MauiProgram.cs
```

A configuração existente utiliza:

```csharp
private const string ApiBaseUrl = "https://localhost:7001";
```

### ⚠️ Atenção ao Android

Quando o aplicativo é executado em um dispositivo físico ou emulador, `localhost` normalmente aponta para o próprio dispositivo/emulador, e não para o computador onde a API está executando.

Para testes locais, configure a URL de acordo com o ambiente utilizado.

Exemplo conceitual:

```csharp
private const string ApiBaseUrl = "https://ENDERECO_DA_API:7001";
```

Também é necessário garantir que:

- O backend esteja executando
- O dispositivo consiga alcançar o computador
- A porta esteja acessível
- O certificado HTTPS seja confiável no ambiente de testes
- A API esteja configurada para aceitar as requisições do aplicativo

---

## 🔐 Autenticação e Sessão

O fluxo de autenticação é:

```text
Usuário
   │
   ▼
LoginPage
   │
   ▼
POST /auth/login
   │
   ▼
Backend
   │
   ├── Access Token
   ├── Refresh Token
   └── Dados do usuário
          │
          ▼
     TokenStorage
          │
          ▼
      SecureStorage
```

Após o login, o aplicativo identifica a primeira filial permitida pelo usuário e utiliza essa informação nas operações que dependem de filial.

---

## 💾 Cache Local

O cache é implementado através de SQLite e utiliza o arquivo:

```text
erp_adega_cache.db
```

O armazenamento local contém atualmente representações simplificadas de:

### Produtos

```text
ProdutoCache
├── Id
├── Nome
├── CategoriaNome
├── PrecoVenda
├── Ativo
└── CodigoBarrasPrincipal
```

### Estoque

```text
EstoqueCache
├── Id
├── ProdutoId
├── ProdutoNome
├── EstoqueFisico
├── EstoqueDisponivel
├── EstoqueReservado
└── NivelAlerta
```

O cache é atualizado durante o carregamento de produtos e estoque.

---

## 📐 Padrões e Boas Práticas

O projeto utiliza:

- MVVM
- Dependency Injection
- Serviços de infraestrutura
- Separação entre View, ViewModel e Models
- Centralização das chamadas HTTP
- Armazenamento seguro de credenciais de sessão
- Cache local para consultas
- Paginação nas listagens
- Tratamento centralizado de erros
- Atualização da UI através do thread principal
- Commands através do CommunityToolkit.Mvvm

---

## 🧾 Regras de Negócio Representadas no Mobile

O código faz referência a regras de negócio do ERP, incluindo:

- Controle de estoque
- Controle de estoque reservado
- Alertas de estoque
- Controle de validade e lotes
- Registro de motivos para movimentações
- Cancelamento de vendas com motivo obrigatório
- Inventário e ajustes
- Transferências entre unidades
- Reservas
- Operações dependentes de conectividade

A aplicação mobile atua como uma camada de operação e consulta dessas regras, enquanto a validação definitiva deve permanecer no backend.

---

## 📂 Estrutura de Arquivos

```text
ERP.Adega.Mobile/
│
├── Converters/
│   └── Converters.cs
│
├── Infrastructure/
│   ├── ApiClient.cs
│   ├── LocalCache.cs
│   └── TokenStorage.cs
│
├── Models/
│   ├── AuthModels.cs
│   ├── Common.cs
│   ├── Enums.cs
│   ├── EstoqueModels.cs
│   ├── OtherModels.cs
│   ├── ProdutoModels.cs
│   └── VendaModels.cs
│
├── Themes/
│   ├── Colors.xaml
│   └── Styles.xaml
│
├── ViewModels/
│   ├── Base/
│   │   └── BaseViewModel.cs
│   └── AllViewModels.cs
│
├── Views/
│   ├── LoginPage.xaml
│   ├── DashboardPage.xaml
│   ├── PDVPage.xaml
│   ├── EstoquePage.xaml
│   ├── ProdutosPage.xaml
│   ├── VendasListPage.xaml
│   ├── ComprasPage.xaml
│   ├── FornecedoresPage.xaml
│   ├── FinanceiroPage.xaml
│   ├── ClientesPage.xaml
│   ├── ReservasPage.xaml
│   ├── TransferenciasPage.xaml
│   ├── InventarioPage.xaml
│   ├── NotificacoesPage.xaml
│   ├── ConfiguracoesPage.xaml
│   └── MoreMenuPage.xaml
│
├── App.xaml
├── App.xaml.cs
├── AppShell.xaml
├── AppShell.xaml.cs
├── MauiProgram.cs
└── ERP.Adega.Mobile.csproj
```

---

## 🔮 Roadmap

Possíveis evoluções para o aplicativo:

- [ ] Melhorar sincronização do cache local
- [ ] Sincronização incremental
- [ ] Estratégia de retry para falhas de conexão
- [ ] Indicador visual de conectividade
- [ ] Leitura de código de barras utilizando câmera
- [ ] Impressão de comprovantes
- [ ] Detalhamento completo de vendas
- [ ] Detalhamento de produtos
- [ ] Operações adicionais de compras
- [ ] Operações adicionais de reservas
- [ ] Operações adicionais de transferências
- [ ] Dashboard com indicadores mais completos
- [ ] Notificações push
- [ ] Configurações por ambiente
- [ ] Configuração segura da URL da API
- [ ] Publicação na Google Play
- [ ] Publicação na Apple App Store

---

## 🔗 Projeto relacionado

O aplicativo mobile foi estruturado para consumir o **backend do ERP Adega**, permitindo que a mesma plataforma de negócio seja utilizada através de diferentes interfaces.

Arquitetura conceitual:

```text
                    ┌─────────────────┐
                    │   ERP Backend   │
                    │    .NET 8 API   │
                    └────────┬────────┘
                             │
              ┌──────────────┼──────────────┐
              │              │              │
              ▼              ▼              ▼
       ┌────────────┐ ┌────────────┐ ┌────────────┐
       │ Web        │ │ Desktop    │ │ Mobile     │
       │ React      │ │ .NET       │ │ .NET MAUI  │
       └────────────┘ └────────────┘ └────────────┘
```

---

## 👨‍💻 Autor

**Felipe Pagnan**

Software Engineer especializado em desenvolvimento .NET, arquitetura de software, QA e aplicações multiplataforma.

LinkedIn:

https://www.linkedin.com/in/felipe-pagnan/

---

## 📄 Licença

Este projeto está sob a licença **Pagnan**.

Sinta-se à vontade para estudar, utilizar e contribuir com melhorias.
