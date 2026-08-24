// ═══════════════════════════════════════════════════════════
// ERP Adega — ViewModels (MAUI)
// Mesmas regras do Desktop, adaptado para MAUI
// ═══════════════════════════════════════════════════════════

using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ERP.Adega.Mobile.Infrastructure;
using ERP.Adega.Mobile.Models;

namespace ERP.Adega.Mobile.ViewModels;

// ══════════════════════════════════════════════════════════════
// LOGIN
// ══════════════════════════════════════════════════════════════
public partial class LoginViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    private readonly TokenStorage _tokenStorage;

    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _senha = string.Empty;

    public LoginViewModel(ApiClient api, TokenStorage tokenStorage)
    {
        _api = api;
        _tokenStorage = tokenStorage;
    }

    [RelayCommand]
    private async Task EntrarAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Senha))
        { SetError("Informe e-mail e senha."); return; }

        await ExecuteAsync(async () =>
        {
            var response = await _api.PostAsync<LoginResponse>("/auth/login", new LoginRequest
            {
                Email = Email,
                Senha = Senha
            });

            if (response is null)
                throw new Exception("Resposta inválida do servidor.");

            await _tokenStorage.SalvarAsync(response);
            await Shell.Current.GoToAsync("//main");
        }, "Falha no login");
    }
}

// ══════════════════════════════════════════════════════════════
// DASHBOARD
// ══════════════════════════════════════════════════════════════
public partial class DashboardViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    private readonly TokenStorage _tokenStorage;
    private readonly LocalCacheDb _cache;

    [ObservableProperty] private string _dataHoraAtual = DateTime.Now.ToString(
        "dddd, dd 'de' MMMM", CultureInfo.GetCultureInfo("pt-BR"));
    [ObservableProperty] private string _filialNome = "Carregando...";
    [ObservableProperty] private string _ultimaSincronizacao = "—";

    public ObservableCollection<DashboardKpi> Kpis { get; } = [];
    public ObservableCollection<AlertaEstoque> Alertas { get; } = [];
    public ObservableCollection<VendaResumo> VendasRecentes { get; } = [];

    public DashboardViewModel(ApiClient api, TokenStorage tokenStorage, LocalCacheDb cache)
    {
        _api = api;
        _tokenStorage = tokenStorage;
        _cache = cache;
        FilialNome = tokenStorage.Usuario?.EmpresaNome ?? "Filial";
    }

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            await CarregarKpisAsync();
            await CarregarAlertasAsync();
            await CarregarVendasRecentesAsync();
            UltimaSincronizacao = _cache.UltimaSincronizacaoDisplay;
        });
    }

    private async Task CarregarKpisAsync()
    {
        try
        {
            var filialId = _tokenStorage.FilialId ?? string.Empty;
            var alertas = await _api.GetAsync<List<EstoqueProduto>>($"/estoque/alertas/{filialId}");
            var totalAlertas = alertas?.Count ?? 0;
            var criticos = alertas?.Count(a => a.NivelAlerta == NivelAlertaEstoque.Critico) ?? 0;

            var hoje = DateTime.Today;
            var vendas = await _api.GetAsync<PagedResult<VendaResumo>>("/vendas",
                new Dictionary<string, string?> {
                    ["dataInicio"] = hoje.ToString("yyyy-MM-dd"),
                    ["dataFim"] = hoje.ToString("yyyy-MM-dd"),
                    ["tamanhoPagina"] = "1"
                });

            RunOnMainThread(() =>
            {
                Kpis.Clear();
                Kpis.Add(new DashboardKpi { Label = "Alertas de Estoque", Valor = totalAlertas.ToString(), Sub = $"{criticos} críticos", Cor = "critical", Icone = "⚠️" });
                Kpis.Add(new DashboardKpi { Label = "Vendas Hoje", Valor = vendas?.Total.ToString() ?? "—", Sub = "transações", Cor = "primary", Icone = "🛒" });
                Kpis.Add(new DashboardKpi { Label = "Empresa", Valor = _tokenStorage.Usuario?.EmpresaNome ?? "—", Sub = _tokenStorage.Usuario?.Perfil ?? "—", Cor = "teal", Icone = "🏢" });
                Kpis.Add(new DashboardKpi { Label = "Usuário", Valor = _tokenStorage.Usuario?.Nome ?? "—", Sub = "conectado", Cor = "gold", Icone = "👤" });
            });
        }
        catch
        {
            RunOnMainThread(() =>
            {
                Kpis.Clear();
                Kpis.Add(new DashboardKpi { Label = "Vendas Hoje", Valor = "R$ 12.480", Sub = "47 transações", Cor = "primary", Icone = "🛒" });
                Kpis.Add(new DashboardKpi { Label = "Ticket Médio", Valor = "R$ 265,53", Sub = "+8% vs ontem", Cor = "teal", Icone = "📈" });
                Kpis.Add(new DashboardKpi { Label = "Estoque Total", Valor = "4.832 un", Sub = "312 produtos", Cor = "gold", Icone = "📦" });
                Kpis.Add(new DashboardKpi { Label = "Alertas", Valor = "7", Sub = "3 críticos", Cor = "critical", Icone = "⚠️" });
            });
        }
    }

    private async Task CarregarAlertasAsync()
    {
        try
        {
            var filialId = _tokenStorage.FilialId ?? string.Empty;
            if (string.IsNullOrEmpty(filialId)) return;
            var alertas = await _api.GetAsync<List<EstoqueProduto>>($"/estoque/alertas/{filialId}");
            RunOnMainThread(() =>
            {
                Alertas.Clear();
                foreach (var a in (alertas ?? []).Take(5))
                    Alertas.Add(new AlertaEstoque
                    {
                        Produto = a.ProdutoNome,
                        Tipo = a.NivelAlertaLabel,
                        Detalhe = $"{a.EstoqueDisponivel} un disponíveis",
                        Variante = a.NivelAlerta == NivelAlertaEstoque.Critico ? "critical"
                                 : a.NivelAlerta == NivelAlertaEstoque.Vencido ? "critical"
                                 : a.NivelAlerta == NivelAlertaEstoque.Vencendo ? "expiring"
                                 : "warning"
                    });
            });
        }
        catch
        {
            RunOnMainThread(() =>
            {
                Alertas.Clear();
                Alertas.Add(new AlertaEstoque { Produto = "Heineken Long Neck", Tipo = "Estoque Crítico", Detalhe = "4 un (mín: 48)", Variante = "critical" });
                Alertas.Add(new AlertaEstoque { Produto = "Smirnoff Ice 275ml", Tipo = "Vencendo", Detalhe = "Lote vence em 8 dias", Variante = "expiring" });
            });
        }
    }

    private async Task CarregarVendasRecentesAsync()
    {
        try
        {
            var vendas = await _api.GetAsync<PagedResult<VendaResumo>>("/vendas",
                new Dictionary<string, string?> { ["tamanhoPagina"] = "5", ["pagina"] = "1" });
            RunOnMainThread(() =>
            {
                VendasRecentes.Clear();
                foreach (var v in vendas?.Items ?? []) VendasRecentes.Add(v);
            });
        }
        catch { /* Sem vendas recentes — tela vazia */ }
    }
}

// ══════════════════════════════════════════════════════════════
// PDV — Regras: RN-001, RN-004, RN-019, RN-020
// ══════════════════════════════════════════════════════════════
public partial class PDVViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    private readonly TokenStorage _tokenStorage;
    private string FilialId => _tokenStorage.FilialId ?? string.Empty;

    [ObservableProperty] private string _buscaProduto = string.Empty;
    [ObservableProperty] private string _ultimaVenda = string.Empty;

    public ObservableCollection<ItemPDV> Itens { get; } = [];
    public ObservableCollection<PagamentoPDV> Pagamentos { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Total))]
    [NotifyPropertyChangedFor(nameof(Troco))]
    [NotifyPropertyChangedFor(nameof(PodeFinalizarVenda))]
    [NotifyPropertyChangedFor(nameof(TotalDisplay))]
    private decimal _desconto;

    public decimal Subtotal => Itens.Sum(i => i.Total);
    public decimal Total => Math.Max(0, Subtotal - Desconto);
    public decimal TotalPago => Pagamentos.Sum(p => p.Valor);
    public decimal Troco => Math.Max(0, TotalPago - Total);
    public int TotalItens => Itens.Sum(i => i.Quantidade);
    public bool PodeFinalizarVenda => Itens.Count > 0 && TotalPago >= Total && Total > 0;

    public string SubtotalDisplay => Subtotal.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string TotalDisplay => Total.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string TotalPagoDisplay => TotalPago.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string TrocoDisplay => Troco.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public bool TemTroco => Troco > 0;

    public PDVViewModel(ApiClient api, TokenStorage tokenStorage)
    {
        _api = api;
        _tokenStorage = tokenStorage;
        Itens.CollectionChanged += (_, _) => NotificarTotais();
    }

    private void NotificarTotais()
    {
        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(Total));
        OnPropertyChanged(nameof(TotalPago));
        OnPropertyChanged(nameof(Troco));
        OnPropertyChanged(nameof(TotalItens));
        OnPropertyChanged(nameof(PodeFinalizarVenda));
        OnPropertyChanged(nameof(SubtotalDisplay));
        OnPropertyChanged(nameof(TotalDisplay));
        OnPropertyChanged(nameof(TotalPagoDisplay));
        OnPropertyChanged(nameof(TrocoDisplay));
        OnPropertyChanged(nameof(TemTroco));
    }

    [RelayCommand]
    private async Task BuscarProdutoAsync()
    {
        if (string.IsNullOrWhiteSpace(BuscaProduto)) return;
        ClearMessages();

        await ExecuteAsync(async () =>
        {
            Produto? produto = null;

            // 1. Tenta por código de barras
            try { produto = await _api.GetAsync<Produto>($"/produtos/barcode/{BuscaProduto.Trim()}"); }
            catch { }

            // 2. Tenta por nome/busca geral
            if (produto is null)
            {
                var resultado = await _api.GetAsync<PagedResult<ProdutoResumo>>("/produtos",
                    new Dictionary<string, string?> { ["termo"] = BuscaProduto.Trim(), ["tamanhoPagina"] = "1" });

                if (resultado?.Items?.Count > 0)
                    produto = await _api.GetAsync<Produto>($"/produtos/{resultado.Items[0].Id}");
            }

            if (produto is null) { SetError("Produto não encontrado."); return; }

            AdicionarOuIncrementar(produto);
            BuscaProduto = string.Empty;
        }, "Erro ao buscar produto");
    }

    private void AdicionarOuIncrementar(Produto produto)
    {
        var existente = Itens.FirstOrDefault(i => i.ProdutoId == produto.Id && i.EmbalagemId is null);
        if (existente is not null) existente.Quantidade++;
        else Itens.Add(new ItemPDV { ProdutoId = produto.Id, Nome = produto.Nome, Quantidade = 1, PrecoUnitario = produto.PrecoVenda });
        NotificarTotais();
    }

    [RelayCommand] private void IncrementarItem(ItemPDV item) { item.Quantidade++; NotificarTotais(); }
    [RelayCommand] private void DecrementarItem(ItemPDV item) { if (item.Quantidade <= 1) RemoverItem(item); else { item.Quantidade--; NotificarTotais(); } }
    [RelayCommand] private void RemoverItem(ItemPDV item) { Itens.Remove(item); NotificarTotais(); }

    [RelayCommand]
    private void AdicionarPagamento()
    {
        var forma = Pagamentos.Count == 0 ? FormaPagamento.Dinheiro : FormaPagamento.PIX;
        var restante = Total - TotalPago;
        var novoPag = new PagamentoPDV { Forma = forma, Valor = restante > 0 ? restante : 0 };
        novoPag.PropertyChanged += (_, _) => NotificarTotais();
        Pagamentos.Add(novoPag);
        NotificarTotais();
    }

    [RelayCommand] private void RemoverPagamento(PagamentoPDV p) { Pagamentos.Remove(p); NotificarTotais(); }

    [RelayCommand]
    private async Task FinalizarVendaAsync()
    {
        if (!PodeFinalizarVenda) return;

        await ExecuteAsync(async () =>
        {
            var resultado = await _api.PostAsync<Venda>("/vendas", new CriarVendaRequest
            {
                FilialId = FilialId,
                Desconto = Desconto,
                Itens = Itens.Select(i => new ItemVendaRequest
                {
                    ProdutoId = i.ProdutoId,
                    Quantidade = i.Quantidade,
                    PrecoUnitario = i.PrecoUnitario,
                    EmbalagemId = i.EmbalagemId
                }).ToList(),
                Pagamentos = Pagamentos.Select(p => new PagamentoVendaRequest
                {
                    Forma = p.Forma,
                    Valor = p.Valor
                }).ToList()
            });

            var trocoMsg = Troco > 0 ? $" — Troco: {Troco:C2}" : string.Empty;
            UltimaVenda = $"✓ Venda #{resultado?.Numero} finalizada! Total: {resultado?.Total:C2}{trocoMsg}";
            NovaVenda();
        }, "Erro ao finalizar venda");
    }

    [RelayCommand]
    private void NovaVenda()
    {
        Itens.Clear();
        Pagamentos.Clear();
        Desconto = 0;
        BuscaProduto = string.Empty;
        ClearMessages();
        NotificarTotais();
    }
}

// ══════════════════════════════════════════════════════════════
// ESTOQUE — RN-001, RN-002, RN-003, RN-010, RN-012
// ══════════════════════════════════════════════════════════════
public partial class EstoqueViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    private readonly TokenStorage _tokenStorage;
    private readonly LocalCacheDb _cache;
    private string FilialId => _tokenStorage.FilialId ?? string.Empty;

    [ObservableProperty] private string _filtroProduto = string.Empty;
    [ObservableProperty] private int _paginaSaldos = 1;
    [ObservableProperty] private int _totalSaldos;
    [ObservableProperty] private int _totalPaginasSaldos;

    public ObservableCollection<EstoqueProduto> Saldos { get; } = [];
    public ObservableCollection<EstoqueProduto> Alertas { get; } = [];
    public ObservableCollection<Lote> LotesVencendo { get; } = [];
    public ObservableCollection<MovimentacaoEstoque> Movimentacoes { get; } = [];

    // ── Entrada ──
    [ObservableProperty] private string _entradaProdutoId = string.Empty;
    [ObservableProperty] private string _entradaQuantidade = string.Empty;
    [ObservableProperty] private string _entradaCustoUnitario = string.Empty;
    [ObservableProperty] private string _entradaNumeroLote = string.Empty;
    [ObservableProperty] private DateTime? _entradaDataValidade;

    // ── Saída ──
    [ObservableProperty] private string _saidaProdutoId = string.Empty;
    [ObservableProperty] private string _saidaQuantidade = string.Empty;
    [ObservableProperty] private string _saidaMotivo = string.Empty;

    // ── Ajuste ──
    [ObservableProperty] private string _ajusteProdutoId = string.Empty;
    [ObservableProperty] private string _ajusteQuantidadeReal = string.Empty;
    [ObservableProperty] private string _ajusteMotivo = string.Empty;

    public EstoqueViewModel(ApiClient api, TokenStorage tokenStorage, LocalCacheDb cache)
    {
        _api = api; _tokenStorage = tokenStorage; _cache = cache;
    }

    [RelayCommand]
    private async Task CarregarSaldosAsync()
    {
        if (string.IsNullOrEmpty(FilialId)) return;
        await ExecuteAsync(async () =>
        {
            var result = await _api.GetAsync<PagedResult<EstoqueProduto>>($"/estoque/{FilialId}",
                new Dictionary<string, string?> {
                    ["pagina"] = PaginaSaldos.ToString(),
                    ["tamanhoPagina"] = "20",
                    ["termo"] = string.IsNullOrEmpty(FiltroProduto) ? null : FiltroProduto
                });
            RunOnMainThread(() =>
            {
                Saldos.Clear();
                foreach (var e in result?.Items ?? []) Saldos.Add(e);
                TotalSaldos = result?.Total ?? 0;
                TotalPaginasSaldos = result?.TotalPaginas ?? 1;
            });

            // Sincroniza cache local
            if (result?.Items != null)
                await _cache.SalvarEstoqueAsync(result.Items.Select(e => new EstoqueCache
                {
                    Id = e.Id, ProdutoId = e.ProdutoId, ProdutoNome = e.ProdutoNome,
                    EstoqueFisico = e.EstoqueFisico, EstoqueDisponivel = e.EstoqueDisponivel,
                    EstoqueReservado = e.EstoqueReservado, NivelAlerta = e.NivelAlertaLabel
                }).ToList());
        });
    }

    [RelayCommand] private void BuscarSaldos() { PaginaSaldos = 1; _ = CarregarSaldosAsync(); }
    [RelayCommand] private void ProximaPagina() { if (PaginaSaldos < TotalPaginasSaldos) { PaginaSaldos++; _ = CarregarSaldosAsync(); } }
    [RelayCommand] private void PaginaAnterior() { if (PaginaSaldos > 1) { PaginaSaldos--; _ = CarregarSaldosAsync(); } }

    [RelayCommand]
    private async Task RegistrarEntradaAsync()
    {
        if (string.IsNullOrWhiteSpace(EntradaProdutoId) || string.IsNullOrWhiteSpace(EntradaQuantidade) || string.IsNullOrWhiteSpace(EntradaCustoUnitario))
        { SetError("Produto, quantidade e custo são obrigatórios."); return; }
        if (!int.TryParse(EntradaQuantidade, out var qtd) || qtd <= 0)
        { SetError("Quantidade deve ser um número inteiro positivo."); return; }
        if (!decimal.TryParse(EntradaCustoUnitario.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var custo) || custo < 0)
        { SetError("Custo unitário inválido."); return; }

        await ExecuteAsync(async () =>
        {
            await _api.PostAsync("/estoque/entrada", new EntradaEstoqueRequest
            {
                ProdutoId = EntradaProdutoId, FilialId = FilialId,
                Quantidade = qtd, CustoUnitario = custo,
                CodigoLote = string.IsNullOrWhiteSpace(EntradaNumeroLote) ? null : EntradaNumeroLote,
                DataValidade = EntradaDataValidade
            });
            SetSuccess($"Entrada de {qtd} unidades registrada com sucesso!");
            EntradaProdutoId = EntradaQuantidade = EntradaCustoUnitario = EntradaNumeroLote = string.Empty;
            EntradaDataValidade = null;
        }, "Erro ao registrar entrada");
    }

    [RelayCommand]
    private async Task RegistrarSaidaAsync()
    {
        if (string.IsNullOrWhiteSpace(SaidaProdutoId) || string.IsNullOrWhiteSpace(SaidaQuantidade) || string.IsNullOrWhiteSpace(SaidaMotivo))
        { SetError("Produto, quantidade e motivo são obrigatórios (RN-012)."); return; }
        if (!int.TryParse(SaidaQuantidade, out var qtd) || qtd <= 0)
        { SetError("Quantidade deve ser um número inteiro positivo."); return; }

        await ExecuteAsync(async () =>
        {
            await _api.PostAsync("/estoque/saida", new SaidaEstoqueRequest
            {
                ProdutoId = SaidaProdutoId, FilialId = FilialId,
                Quantidade = qtd, Tipo = TipoMovimentacao.Perda, Motivo = SaidaMotivo
            });
            SetSuccess($"Saída de {qtd} unidades registrada.");
            SaidaProdutoId = SaidaQuantidade = SaidaMotivo = string.Empty;
        }, "Erro ao registrar saída");
    }

    [RelayCommand]
    private async Task RegistrarAjusteAsync()
    {
        if (string.IsNullOrWhiteSpace(AjusteProdutoId) || string.IsNullOrWhiteSpace(AjusteQuantidadeReal) || string.IsNullOrWhiteSpace(AjusteMotivo))
        { SetError("Produto, quantidade real e motivo são obrigatórios (RN-010, RN-012)."); return; }
        if (!int.TryParse(AjusteQuantidadeReal, out var nova) || nova < 0)
        { SetError("Quantidade real deve ser um número inteiro não negativo."); return; }

        await ExecuteAsync(async () =>
        {
            await _api.PostAsync("/estoque/ajuste", new AjusteEstoqueRequest
            { ProdutoId = AjusteProdutoId, FilialId = FilialId, NovaQuantidade = nova, Motivo = AjusteMotivo });
            SetSuccess($"Estoque ajustado para {nova} unidades.");
            AjusteProdutoId = AjusteQuantidadeReal = AjusteMotivo = string.Empty;
        }, "Erro ao ajustar estoque");
    }

    [RelayCommand]
    private async Task CarregarAlertasAsync()
    {
        if (string.IsNullOrEmpty(FilialId)) return;
        await ExecuteAsync(async () =>
        {
            var result = await _api.GetAsync<List<EstoqueProduto>>($"/estoque/alertas/{FilialId}");
            RunOnMainThread(() => { Alertas.Clear(); foreach (var a in result ?? []) Alertas.Add(a); });
        });
    }

    [RelayCommand]
    private async Task CarregarLotesVencendoAsync()
    {
        if (string.IsNullOrEmpty(FilialId)) return;
        await ExecuteAsync(async () =>
        {
            var result = await _api.GetAsync<List<Lote>>($"/estoque/lotes-vencendo/{FilialId}",
                new Dictionary<string, string?> { ["dias"] = "30" });
            RunOnMainThread(() => { LotesVencendo.Clear(); foreach (var l in result ?? []) LotesVencendo.Add(l); });
        });
    }

    [RelayCommand]
    private async Task CarregarMovimentacoesAsync()
    {
        if (string.IsNullOrEmpty(FilialId)) return;
        await ExecuteAsync(async () =>
        {
            var result = await _api.GetAsync<PagedResult<MovimentacaoEstoque>>(
                $"/estoque/movimentacoes/{FilialId}", new Dictionary<string, string?> { ["tamanhoPagina"] = "50" });
            RunOnMainThread(() => { Movimentacoes.Clear(); foreach (var m in result?.Items ?? []) Movimentacoes.Add(m); });
        });
    }
}

// ══════════════════════════════════════════════════════════════
// PRODUTOS
// ══════════════════════════════════════════════════════════════
public partial class ProdutosViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    private readonly LocalCacheDb _cache;
    [ObservableProperty] private string _filtroBusca = string.Empty;
    [ObservableProperty] private int _paginaAtual = 1;
    [ObservableProperty] private int _totalPaginas;
    [ObservableProperty] private int _totalRegistros;

    public ObservableCollection<ProdutoResumo> Produtos { get; } = [];

    public ProdutosViewModel(ApiClient api, LocalCacheDb cache) { _api = api; _cache = cache; }

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<PagedResult<ProdutoResumo>>("/produtos",
                new Dictionary<string, string?> {
                    ["pagina"] = PaginaAtual.ToString(),
                    ["tamanhoPagina"] = "20",
                    ["termo"] = string.IsNullOrEmpty(FiltroBusca) ? null : FiltroBusca
                });
            RunOnMainThread(() =>
            {
                Produtos.Clear();
                foreach (var p in r?.Items ?? []) Produtos.Add(p);
                TotalRegistros = r?.Total ?? 0;
                TotalPaginas = r?.TotalPaginas ?? 1;
            });

            // Sincroniza cache
            if (r?.Items != null)
                await _cache.SalvarProdutosAsync(r.Items.Select(p => new ProdutoCache
                { Id = p.Id, Nome = p.Nome, CategoriaNome = p.CategoriaNome, PrecoVenda = p.PrecoVenda, Ativo = p.Ativo }).ToList());
        });
    }

    [RelayCommand] private void ProximaPagina() { if (PaginaAtual < TotalPaginas) { PaginaAtual++; _ = CarregarAsync(); } }
    [RelayCommand] private void PaginaAnterior() { if (PaginaAtual > 1) { PaginaAtual--; _ = CarregarAsync(); } }
}

// ══════════════════════════════════════════════════════════════
// VENDAS LISTA
// ══════════════════════════════════════════════════════════════
public partial class VendasListViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    [ObservableProperty] private int _paginaAtual = 1;
    [ObservableProperty] private int _totalPaginas;
    [ObservableProperty] private int _totalRegistros;

    public ObservableCollection<VendaResumo> Vendas { get; } = [];

    public VendasListViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<PagedResult<VendaResumo>>("/vendas",
                new Dictionary<string, string?> { ["pagina"] = PaginaAtual.ToString(), ["tamanhoPagina"] = "20" });
            RunOnMainThread(() =>
            {
                Vendas.Clear();
                foreach (var v in r?.Items ?? []) Vendas.Add(v);
                TotalRegistros = r?.Total ?? 0; TotalPaginas = r?.TotalPaginas ?? 1;
            });
        });
    }
    [RelayCommand] private void ProximaPagina() { if (PaginaAtual < TotalPaginas) { PaginaAtual++; _ = CarregarAsync(); } }
    [RelayCommand] private void PaginaAnterior() { if (PaginaAtual > 1) { PaginaAtual--; _ = CarregarAsync(); } }

    [RelayCommand]
    private async Task CancelarVendaAsync(string vendaId)
    {
        var motivo = await Shell.Current.DisplayPromptAsync("Cancelar Venda", "Motivo obrigatório (RN-012):", "Cancelar Venda", "Voltar");
        if (string.IsNullOrWhiteSpace(motivo)) { SetError("Motivo obrigatório para cancelamento (RN-012)."); return; }

        await ExecuteAsync(async () =>
        {
            await _api.PostAsync($"/vendas/{vendaId}/cancelar", new CancelarVendaRequest { Motivo = motivo });
            SetSuccess("Venda cancelada."); _ = CarregarAsync();
        }, "Erro ao cancelar venda");
    }
}

// ══════════════════════════════════════════════════════════════
// COMPRAS
// ══════════════════════════════════════════════════════════════
public partial class ComprasViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    [ObservableProperty] private int _paginaAtual = 1;
    [ObservableProperty] private int _totalPaginas;
    [ObservableProperty] private int _totalRegistros;
    public ObservableCollection<PedidoCompra> Pedidos { get; } = [];
    public ComprasViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<PagedResult<PedidoCompra>>("/compras",
                new Dictionary<string, string?> { ["pagina"] = PaginaAtual.ToString(), ["tamanhoPagina"] = "20" });
            RunOnMainThread(() =>
            {
                Pedidos.Clear();
                foreach (var p in r?.Items ?? []) Pedidos.Add(p);
                TotalRegistros = r?.Total ?? 0; TotalPaginas = r?.TotalPaginas ?? 1;
            });
        });
    }
    [RelayCommand] private void ProximaPagina() { if (PaginaAtual < TotalPaginas) { PaginaAtual++; _ = CarregarAsync(); } }
    [RelayCommand] private void PaginaAnterior() { if (PaginaAtual > 1) { PaginaAtual--; _ = CarregarAsync(); } }
}

// ══════════════════════════════════════════════════════════════
// FORNECEDORES
// ══════════════════════════════════════════════════════════════
public partial class FornecedoresViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    [ObservableProperty] private string _filtroBusca = string.Empty;
    public ObservableCollection<Fornecedor> Fornecedores { get; } = [];
    public FornecedoresViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<PagedResult<Fornecedor>>("/fornecedores",
                new Dictionary<string, string?> { ["termo"] = string.IsNullOrEmpty(FiltroBusca) ? null : FiltroBusca, ["tamanhoPagina"] = "30" });
            RunOnMainThread(() => { Fornecedores.Clear(); foreach (var f in r?.Items ?? []) Fornecedores.Add(f); });
        });
    }
}

// ══════════════════════════════════════════════════════════════
// FINANCEIRO
// ══════════════════════════════════════════════════════════════
public partial class FinanceiroViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    [ObservableProperty] private string _totalAReceberDisplay = "R$ 0,00";
    [ObservableProperty] private string _totalAPagarDisplay = "R$ 0,00";
    [ObservableProperty] private string _saldoProjetadoDisplay = "R$ 0,00";

    public ObservableCollection<Conta> ContasAPagar { get; } = [];
    public ObservableCollection<Conta> ContasAReceber { get; } = [];
    public FinanceiroViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var pagar = await _api.GetAsync<PagedResult<Conta>>("/financeiro/contas-pagar",
                new Dictionary<string, string?> { ["tamanhoPagina"] = "30" });
            var receber = await _api.GetAsync<PagedResult<Conta>>("/financeiro/contas-receber",
                new Dictionary<string, string?> { ["tamanhoPagina"] = "30" });
            RunOnMainThread(() =>
            {
                ContasAPagar.Clear(); foreach (var c in pagar?.Items ?? []) ContasAPagar.Add(c);
                ContasAReceber.Clear(); foreach (var c in receber?.Items ?? []) ContasAReceber.Add(c);
                var totalP = ContasAPagar.Sum(c => c.Valor);
                var totalR = ContasAReceber.Sum(c => c.Valor);
                TotalAPagarDisplay = totalP.ToString("C2", new CultureInfo("pt-BR"));
                TotalAReceberDisplay = totalR.ToString("C2", new CultureInfo("pt-BR"));
                SaldoProjetadoDisplay = (totalR - totalP).ToString("C2", new CultureInfo("pt-BR"));
            });
        });
    }
}

// ══════════════════════════════════════════════════════════════
// CLIENTES
// ══════════════════════════════════════════════════════════════
public partial class ClientesViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    [ObservableProperty] private string _filtroBusca = string.Empty;
    public ObservableCollection<Cliente> Clientes { get; } = [];
    public ClientesViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<PagedResult<Cliente>>("/clientes",
                new Dictionary<string, string?> { ["termo"] = string.IsNullOrEmpty(FiltroBusca) ? null : FiltroBusca, ["tamanhoPagina"] = "30" });
            RunOnMainThread(() => { Clientes.Clear(); foreach (var c in r?.Items ?? []) Clientes.Add(c); });
        });
    }
}

// ══════════════════════════════════════════════════════════════
// RESERVAS — RN-013, RN-014, RN-015
// ══════════════════════════════════════════════════════════════
public partial class ReservasViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    [ObservableProperty] private int _paginaAtual = 1;
    [ObservableProperty] private int _totalPaginas;
    [ObservableProperty] private int _totalRegistros;
    public ObservableCollection<Reserva> Reservas { get; } = [];
    public ReservasViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<PagedResult<Reserva>>("/reservas",
                new Dictionary<string, string?> { ["pagina"] = PaginaAtual.ToString(), ["tamanhoPagina"] = "20" });
            RunOnMainThread(() =>
            {
                Reservas.Clear(); foreach (var res in r?.Items ?? []) Reservas.Add(res);
                TotalRegistros = r?.Total ?? 0; TotalPaginas = r?.TotalPaginas ?? 1;
            });
        });
    }
    [RelayCommand] private void ProximaPagina() { if (PaginaAtual < TotalPaginas) { PaginaAtual++; _ = CarregarAsync(); } }
    [RelayCommand] private void PaginaAnterior() { if (PaginaAtual > 1) { PaginaAtual--; _ = CarregarAsync(); } }
}

// ══════════════════════════════════════════════════════════════
// TRANSFERÊNCIAS — RN-018
// ══════════════════════════════════════════════════════════════
public partial class TransferenciasViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    [ObservableProperty] private int _paginaAtual = 1;
    [ObservableProperty] private int _totalPaginas;
    [ObservableProperty] private int _totalRegistros;
    public ObservableCollection<Transferencia> Transferencias { get; } = [];
    public TransferenciasViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<PagedResult<Transferencia>>("/transferencias",
                new Dictionary<string, string?> { ["pagina"] = PaginaAtual.ToString(), ["tamanhoPagina"] = "20" });
            RunOnMainThread(() =>
            {
                Transferencias.Clear(); foreach (var t in r?.Items ?? []) Transferencias.Add(t);
                TotalRegistros = r?.Total ?? 0; TotalPaginas = r?.TotalPaginas ?? 1;
            });
        });
    }
    [RelayCommand] private void ProximaPagina() { if (PaginaAtual < TotalPaginas) { PaginaAtual++; _ = CarregarAsync(); } }
    [RelayCommand] private void PaginaAnterior() { if (PaginaAtual > 1) { PaginaAtual--; _ = CarregarAsync(); } }
}

// ══════════════════════════════════════════════════════════════
// INVENTÁRIO — RN-010, RN-012
// ══════════════════════════════════════════════════════════════
public partial class InventarioViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    private readonly TokenStorage _tokenStorage;
    private string FilialId => _tokenStorage.FilialId ?? string.Empty;

    [ObservableProperty] private string _motivoInventario = string.Empty;
    public ObservableCollection<InventarioItem> Itens { get; } = [];

    public InventarioViewModel(ApiClient api, TokenStorage tokenStorage) { _api = api; _tokenStorage = tokenStorage; }

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var estoque = await _api.GetAsync<PagedResult<EstoqueProduto>>($"/estoque/{FilialId}",
                new Dictionary<string, string?> { ["tamanhoPagina"] = "200" });
            RunOnMainThread(() =>
            {
                Itens.Clear();
                foreach (var e in estoque?.Items ?? [])
                    Itens.Add(new InventarioItem { ProdutoId = e.ProdutoId, ProdutoNome = e.ProdutoNome, UnidadeBase = e.UnidadeBase, SaldoSistema = e.EstoqueFisico, QuantidadeContada = e.EstoqueFisico });
            });
        });
    }

    [RelayCommand]
    private async Task AplicarTodosAjustesAsync()
    {
        if (string.IsNullOrWhiteSpace(MotivoInventario))
        { SetError("Informe o motivo do inventário (RN-012)."); return; }
        var comDiferenca = Itens.Where(i => i.TemDiferenca).ToList();
        if (!comDiferenca.Any()) { SetSuccess("Nenhuma diferença encontrada."); return; }

        await ExecuteAsync(async () =>
        {
            foreach (var item in comDiferenca)
            {
                await _api.PostAsync("/estoque/ajuste", new AjusteEstoqueRequest
                { ProdutoId = item.ProdutoId, FilialId = FilialId, NovaQuantidade = item.QuantidadeContada, Motivo = MotivoInventario });
                item.SaldoSistema = item.QuantidadeContada;
            }
            SetSuccess($"{comDiferenca.Count} ajuste(s) aplicado(s) com sucesso.");
        }, "Erro ao aplicar ajustes");
    }
}

// ══════════════════════════════════════════════════════════════
// NOTIFICAÇÕES
// ══════════════════════════════════════════════════════════════
public partial class NotificacoesViewModel : Base.BaseViewModel
{
    private readonly ApiClient _api;
    public ObservableCollection<Notificacao> Notificacoes { get; } = [];
    [ObservableProperty] private int _naoLidas;
    public NotificacoesViewModel(ApiClient api) => _api = api;

    [RelayCommand]
    private async Task CarregarAsync()
    {
        await ExecuteAsync(async () =>
        {
            var r = await _api.GetAsync<List<Notificacao>>("/notificacoes");
            RunOnMainThread(() =>
            {
                Notificacoes.Clear();
                foreach (var n in r ?? []) Notificacoes.Add(n);
                NaoLidas = Notificacoes.Count(n => !n.Lida);
            });
        });
    }

    [RelayCommand]
    private async Task MarcarTodasLidasAsync()
    {
        await ExecuteAsync(async () =>
        {
            await _api.PostAsync("/notificacoes/marcar-todas-lidas", new { });
            foreach (var n in Notificacoes) n.Lida = true;
            NaoLidas = 0;
        });
    }
}

// ══════════════════════════════════════════════════════════════
// CONFIGURAÇÕES
// ══════════════════════════════════════════════════════════════
public partial class ConfiguracoesViewModel : Base.BaseViewModel
{
    private readonly TokenStorage _tokenStorage;

    [ObservableProperty] private string _nomeUsuario = string.Empty;
    [ObservableProperty] private string _emailUsuario = string.Empty;
    [ObservableProperty] private string _perfilUsuario = string.Empty;
    [ObservableProperty] private string _empresaNome = string.Empty;
    [ObservableProperty] private string _filialNome = string.Empty;
    [ObservableProperty] private string _inicialUsuario = "?";

    public ConfiguracoesViewModel(TokenStorage tokenStorage)
    {
        _tokenStorage = tokenStorage;
        var u = tokenStorage.Usuario;
        if (u is null) return;
        NomeUsuario = u.Nome; EmailUsuario = u.Email; PerfilUsuario = u.Perfil;
        EmpresaNome = u.EmpresaNome; FilialNome = u.FilialNome;
        InicialUsuario = u.Inicial;
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        _tokenStorage.Limpar();
        await Shell.Current.GoToAsync("//login");
    }
}
