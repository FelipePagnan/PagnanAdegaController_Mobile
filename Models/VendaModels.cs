// ═══════════════════════════════════════════════════════════
// ERP Adega — Venda Models (Mobile)
// ═══════════════════════════════════════════════════════════

using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ERP.Adega.Mobile.Models;

public class VendaResumo
{
    public string Id { get; set; } = string.Empty;
    public int Numero { get; set; }
    public StatusVenda Status { get; set; }
    public decimal Total { get; set; }
    public int TotalItens { get; set; }
    public string UsuarioNome { get; set; } = string.Empty;
    public string? ClienteNome { get; set; }
    public string FormaPagamentoPrincipal { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }

    public string NumeroDisplay => $"#{Numero:D4}";
    public string TotalDisplay => Total.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy HH:mm");

    public string StatusLabel => Status switch
    {
        StatusVenda.Aberta => "Aberta",
        StatusVenda.Finalizada => "Finalizada",
        StatusVenda.Cancelada => "Cancelada",
        _ => "—"
    };
}

public class Venda
{
    public string Id { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string FilialId { get; set; } = string.Empty;
    public string? ClienteId { get; set; }
    public string? ClienteNome { get; set; }
    public StatusVenda Status { get; set; }
    public decimal SubTotal { get; set; }
    public decimal Desconto { get; set; }
    public decimal Total { get; set; }
    public decimal TotalPago { get; set; }
    public decimal Troco { get; set; }
    public int TotalItens { get; set; }
    public string UsuarioNome { get; set; } = string.Empty;
    public string? MotivoCancelamento { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime? FinalizadoEm { get; set; }
    public List<ItemVenda> Itens { get; set; } = [];
    public List<PagamentoVenda> Pagamentos { get; set; } = [];
}

public class ItemVenda
{
    public string Id { get; set; } = string.Empty;
    public string ProdutoId { get; set; } = string.Empty;
    public string ProdutoNome { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Total { get; set; }
    public string? EmbalagemNome { get; set; }
    public int? UnidadesPorEmbalagem { get; set; }

    public string TotalDisplay => Total.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string PrecoDisplay => PrecoUnitario.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string PrecoUnitarioDisplay => PrecoDisplay;
}

public class PagamentoVenda
{
    public string Id { get; set; } = string.Empty;
    public FormaPagamento Forma { get; set; }
    public decimal Valor { get; set; }
    public decimal TaxaPercentual { get; set; }
    public decimal TaxaValor { get; set; }
    public decimal ValorLiquido { get; set; }

    public string FormaLabel => Forma switch
    {
        FormaPagamento.Dinheiro => "Dinheiro",
        FormaPagamento.PIX => "PIX",
        FormaPagamento.CartaoCredito => "Crédito",
        FormaPagamento.CartaoDebito => "Débito",
        _ => "—"
    };
}

// PDV — item na tela de venda
public partial class ItemPDV : ObservableObject
{
    public string ProdutoId { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Total))]
    [NotifyPropertyChangedFor(nameof(TotalDisplay))]
    private int _quantidade = 1;

    public decimal PrecoUnitario { get; set; }
    public string? EmbalagemId { get; set; }
    public string? EmbalagemNome { get; set; }
    public int? UnidadesPorEmbalagem { get; set; }

    public decimal Total => Quantidade * PrecoUnitario;
    public string TotalDisplay => Total.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string PrecoDisplay => PrecoUnitario.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string PrecoUnitarioDisplay => PrecoDisplay;
    public string ProdutoNome => Nome;
}

// PDV — pagamento na tela de venda
public partial class PagamentoPDV : ObservableObject
{
    public FormaPagamento Forma { get; set; }

    [ObservableProperty]
    private decimal _valor;

    public string FormaLabel => Forma switch
    {
        FormaPagamento.Dinheiro => "Dinheiro",
        FormaPagamento.PIX => "PIX",
        FormaPagamento.CartaoCredito => "Crédito",
        FormaPagamento.CartaoDebito => "Débito",
        _ => "—"
    };
}

public class CriarVendaRequest
{
    public string FilialId { get; set; } = string.Empty;
    public string? ClienteId { get; set; }
    public decimal Desconto { get; set; }
    public List<ItemVendaRequest> Itens { get; set; } = [];
    public List<PagamentoVendaRequest> Pagamentos { get; set; } = [];
}

public class ItemVendaRequest
{
    public string ProdutoId { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public string? EmbalagemId { get; set; }
}

public class PagamentoVendaRequest
{
    public FormaPagamento Forma { get; set; }
    public decimal Valor { get; set; }
}

public class CancelarVendaRequest
{
    public string Motivo { get; set; } = string.Empty;
}
