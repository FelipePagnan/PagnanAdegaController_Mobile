// ═══════════════════════════════════════════════════════════
// ERP Adega — Outros modelos: Compras, Reserva, Transferência,
//             Financeiro, Cliente, Fornecedor, Notificação (Mobile)
// ═══════════════════════════════════════════════════════════

using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ERP.Adega.Mobile.Models;

// ── Fornecedor ──────────────────────────────────────────────
public class Fornecedor
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? NomeFantasia { get; set; }
    public string? Cnpj { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public string? Contato { get; set; }
    public bool Ativo { get; set; }
    public DateTime CriadoEm { get; set; }

    public string NomeDisplay => NomeFantasia ?? Nome;
    public string StatusLabel => Ativo ? "Ativo" : "Inativo";
    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy");
}

// ── Cliente ─────────────────────────────────────────────────
public class Cliente
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? Cpf { get; set; }
    public string? Email { get; set; }
    public string? Telefone { get; set; }
    public bool Ativo { get; set; }
    public DateTime CriadoEm { get; set; }

    public string StatusLabel => Ativo ? "Ativo" : "Inativo";
    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy");
}

// ── Compras ─────────────────────────────────────────────────
public class PedidoCompra
{
    public string Id { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string FornecedorNome { get; set; } = string.Empty;
    public string FilialNome { get; set; } = string.Empty;
    public StatusPedidoCompra Status { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime? DataPrevisao { get; set; }

    public string NumeroDisplay => $"PC-{Numero:D4}";
    public string ValorDisplay => ValorTotal.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy");

    public string StatusLabel => Status switch
    {
        StatusPedidoCompra.Rascunho => "Rascunho",
        StatusPedidoCompra.AguardandoAprovacao => "Ag. Aprovação",
        StatusPedidoCompra.Aprovado => "Aprovado",
        StatusPedidoCompra.Rejeitado => "Rejeitado",
        StatusPedidoCompra.Recebido => "Recebido",
        StatusPedidoCompra.RecebidoParcial => "Rec. Parcial",
        StatusPedidoCompra.Cancelado => "Cancelado",
        _ => "—"
    };
}

// ── Reserva ─────────────────────────────────────────────────
public class Reserva
{
    public string Id { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string ClienteNome { get; set; } = string.Empty;
    public StatusReserva Status { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal Adiantamento { get; set; }
    public DateTime Prazo { get; set; }
    public DateTime CriadoEm { get; set; }

    public string NumeroDisplay => $"R-{Numero:D4}";
    public string ValorDisplay => ValorTotal.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string AdiantamentoDisplay => Adiantamento.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string PrazoDisplay => Prazo.ToString("dd/MM/yyyy");
    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy");

    public string StatusLabel => Status switch
    {
        StatusReserva.Ativa => "Ativa",
        StatusReserva.Expirada => "Expirada",
        StatusReserva.Retirada => "Retirada",
        StatusReserva.Cancelada => "Cancelada",
        _ => "—"
    };
}

// ── Transferência ────────────────────────────────────────────
public class Transferencia
{
    public string Id { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string FilialOrigemNome { get; set; } = string.Empty;
    public string FilialDestinoNome { get; set; } = string.Empty;
    public StatusTransferencia Status { get; set; }
    public DateTime CriadoEm { get; set; }

    public string NumeroDisplay => $"TR-{Numero:D4}";
    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy");

    public string StatusLabel => Status switch
    {
        StatusTransferencia.Solicitada => "Solicitada",
        StatusTransferencia.Aprovada => "Aprovada",
        StatusTransferencia.Separada => "Separada",
        StatusTransferencia.Enviada => "Enviada",
        StatusTransferencia.Recebida => "Recebida",
        StatusTransferencia.Cancelada => "Cancelada",
        _ => "—"
    };
}

// ── Financeiro ───────────────────────────────────────────────
public class Conta
{
    public string Id { get; set; } = string.Empty;
    public TipoConta Tipo { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
    public DateTime Vencimento { get; set; }
    public StatusConta Status { get; set; }
    public string? FornecedorNome { get; set; }
    public string? ClienteNome { get; set; }

    public string ValorDisplay => Valor.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
    public string VencimentoDisplay => Vencimento.ToString("dd/MM/yyyy");
    public string DataVencimentoDisplay => VencimentoDisplay;
    public string NomePessoa => FornecedorNome ?? ClienteNome ?? "—";

    public string TipoLabel => Tipo switch
    {
        TipoConta.Pagar => "A Pagar",
        TipoConta.Receber => "A Receber",
        _ => "—"
    };

    public string StatusLabel => Status switch
    {
        StatusConta.Aberta => "Aberta",
        StatusConta.Paga => "Paga",
        StatusConta.Vencida => "Vencida",
        StatusConta.Cancelada => "Cancelada",
        _ => "—"
    };
}

// ── Inventário ───────────────────────────────────────────────
public partial class InventarioItem : ObservableObject
{
    public string ProdutoId { get; set; } = string.Empty;
    public string ProdutoNome { get; set; } = string.Empty;
    public string UnidadeBase { get; set; } = "Un.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Diferenca))]
    [NotifyPropertyChangedFor(nameof(TemDiferenca))]
    private int _saldoSistema;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Diferenca))]
    [NotifyPropertyChangedFor(nameof(TemDiferenca))]
    private int _quantidadeContada;

    public int Diferenca => QuantidadeContada - SaldoSistema;
    public bool TemDiferenca => Diferenca != 0;
}

// ── Notificação ──────────────────────────────────────────────
public class Notificacao
{
    public string Id { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public bool Lida { get; set; }
    public DateTime CriadoEm { get; set; }

    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy HH:mm");
    public bool NaoLida => !Lida;
}

// ── Dashboard KPI ─────────────────────────────────────────────
public class DashboardKpi
{
    public string Label { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
    public string Sub { get; set; } = string.Empty;
    public string Cor { get; set; } = "primary";
    public string Icone { get; set; } = "📊";
}

public class AlertaEstoque
{
    public string Produto { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Detalhe { get; set; } = string.Empty;
    public string Variante { get; set; } = "warning";
}
