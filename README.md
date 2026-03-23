# AiOps - Sistema de Gerenciamento de Pedidos com IA

## 📋 Visão Geral

O **AiOps** é uma solução integrada que combina uma API REST para gerenciamento de pedidos com um servidor MCP (Model Context Protocol) que expõe funcionalidades para sistemas de IA. O projeto também inclui integrações com N8N e ngrok para automação e exposição pública.

## 🏗️ Arquitetura

O projeto é dividido em três módulos principais:

### 1. **AiOps.Api** - API REST em ASP.NET Core (.NET 8)
API que fornece endpoints para consultar dados sobre pedidos. Utiliza:
- **Entity Framework Core** com banco de dados em memória
- **Padrão Repository** para acesso aos dados
- **Padrão Service** para lógica de negócio
- **Swagger** para documentação interativa

**Endpoints disponíveis:**
- `GET /api/orders/pending-count` - Retorna a quantidade de pedidos pendentes
- `GET /api/orders/daily-revenue?date=YYYY-MM-DD` - Retorna o faturamento de um dia específico

**Porta padrão:** `5000`

### 2. **AiOps.McpServer** - Servidor MCP em ASP.NET Core
Servidor que implementa o protocolo Model Context Protocol, permitindo que sistemas de IA (como Claude, GPT, etc.) acessem as funcionalidades de gerenciamento de pedidos de forma estruturada.

**Ferramentas expostas:**
- `get_pending_orders_count()` - Busca quantidade de pedidos pendentes via API
- `get_daily_revenue(date)` - Busca faturamento de um dia via API

O servidor comunica-se com a API REST para obter os dados.

### 3. **AiOps.N8NDocker** - Orquestração com Docker Compose
Configuração de containers para:
- **N8N** - Plataforma de automação de workflows
- **Ngrok** - Tunelizador para expor N8N na internet

**Configuração:**
- N8N roda na porta `5678`
- Acesso remoto via ngrok em: `https://neomi-undecided-idolizingly.ngrok-free.dev`
- Timezone: America/Sao_Paulo

## 🗂️ Estrutura de Diretórios

```
AiOps/
├── AiOps.Api/
│   ├── Controllers/
│   │   └── OrdersController.cs         # Endpoints da API
│   ├── Entities/
│   │   ├── Order.cs                    # Modelo de Pedido
│   │   └── TaskItem.cs
│   ├── Services/
│   │   ├── IOrderService.cs
│   │   └── OrderService.cs             # Lógica de negócio
│   ├── Repositories/
│   │   ├── IOrderRepository.cs
│   │   └── OrderRepository.cs          # Acesso aos dados
│   ├── Data/
│   │   └── AppDbContext.cs             # Contexto do EF Core
│   └── Program.cs                      # Configuração da aplicação
├── AiOps.McpServer/
│   ├── Tools/
│   │   └── OrderTools.cs               # Ferramentas MCP
│   └── Program.cs                      # Configuração do servidor
├── AiOps.N8NDocker/
│   └── docker-compose.yml              # Orquestração de containers
└── AiOps.sln                           # Solution Visual Studio
```

## 🚀 Como Executar

### Pré-requisitos
- .NET 8 SDK
- Docker Desktop (para N8N)

### 1. Executar a API
```bash
cd AiOps.Api
dotnet run
```
A API estará disponível em `http://localhost:5000`

### 2. Executar o Servidor MCP
```bash
cd AiOps.McpServer
dotnet run
```

### 3. Executar N8N com Docker
```bash
cd AiOps.N8NDocker
docker-compose up -d
```
N8N estará disponível em `http://localhost:5678`

## 📊 Entidades

### Order
```csharp
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public decimal Total { get; set; }
    public bool IsPending { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

**Dados de exemplo inicializados:**
- João - R$ 100 - Pendente
- Maria - R$ 250 - Finalizado

## 🔧 Principais Componentes

### Repository Pattern
Abstração para acesso aos dados, permitindo fácil substituição da implementação.

### Service Layer
Concentra a lógica de negócio, deixando os controllers mais simples.

### MCP Server
Integração com Model Context Protocol para exposição de ferramentas a sistemas de IA.

### Dependency Injection
Configuração de IoC para gerenciamento de dependências.

## 📝 Configurações

### appsettings.json
Contém configurações de banco de dados e logging.

### docker-compose.yml
Define os serviços N8N e ngrok com variáveis de ambiente.

## 🎯 Casos de Uso

1. **Consultas via IA**: Assistentes de IA podem consultar dados de pedidos através do MCP Server
2. **Automação**: N8N pode disparar workflows baseados nos dados da API
3. **Exposição Pública**: ngrok permite acesso seguro à aplicação sem abrir portas do firewall
4. **Monitoramento**: Dados em tempo real de pedidos pendentes e faturamento

## 🔌 Integração com IA

O servidor MCP permite que sistemas de IA façam consultas estruturadas:

```
IA Sistema: "Quantos pedidos estão pendentes?"
└─> MCP Server: get_pending_orders_count()
    └─> API: GET /api/orders/pending-count
        └─> Resposta: 1 pedido pendente
```

## 📄 Licença

Projeto educacional/desenvolvimento

---

**Última atualização:** 23 de março de 2026
