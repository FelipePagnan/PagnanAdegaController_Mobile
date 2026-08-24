// ═══════════════════════════════════════════════════════════
// ERP Adega — Estoque Models (Mobile)
// ═══════════════════════════════════════════════════════════

using System.Globalization;

namespace ERP.Adega.Mobile.Models;

public class EstoqueProduto
{
    public string Id { get; set; } = string.Empty;
    public string ProdutoId { get; set; } = string.Empty;
    public string ProdutoNome { get; set; } = string.Empty;
    public string CategoriaNome { get; set; } = string.Empty;
    public string UnidadeBase { get; set; } = "Un.";
    public string FilialId { get; set; } = string.Empty;
    public int EstoqueFisico { get; set; }
    public int EstoqueReservado { get; set; }
    public int EstoqueDisponivel { get; set; }
    public int EstoqueMinimo { get; set; }
    public int EstoqueMaximo { get; set; }
    public decimal ValorTotal { get; set; }
    public DateTime? DataValidadeProxima { get; set; }
    public string? LocalizacaoFisica { get; set; }
    public NivelAlertaEstoque NivelAlerta { get; set; }
    public int? FardoQuantidade { get; set; }
    public int? Fardos { get; set; }
    public int? UnidadesRestantes { get; set; }
    public DateTime AtualizadoEm { get; set; }

    public int SaldoAtual => EstoqueDisponivel;
    public string ValorTotalDisplay => ValorTotal.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));

    public string NivelAlertaLabel => NivelAlerta switch
    {
        NivelAlertaEstoque.Normal => "Normal",
        NivelAlertaEstoque.Baixo => "Baixo",
        NivelAlertaEstoque.Critico => "Crítico",
        NivelAlertaEstoque.Vencendo => "Vencendo",
        NivelAlertaEstoque.Vencido => "Vencido",
        _ => "Normal"
    };

    public string FardosDisplay => Fardos.HasValue
        ? $"{Fardos} fardos + {UnidadesRestantes} un"
        : $"{EstoqueFisico} un";
}

public class MovimentacaoEstoque
{
    public string Id { get; set; } = string.Empty;
    public string ProdutoId { get; set; } = string.Empty;
    public string ProdutoNome { get; set; } = string.Empty;
    public TipoMovimentacao Tipo { get; set; }
    public int Quantidade { get; set; }
    public int SaldoAnterior { get; set; }
    public int SaldoPosterior { get; set; }
    public string? LoteCodigo { get; set; }
    public string? Motivo { get; set; }
    public string? DocumentoOrigem { get; set; }
    public string UsuarioNome { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }

    public string TipoLabel => Tipo switch
    {
        TipoMovimentacao.Entrada => "Entrada",
        TipoMovimentacao.Venda => "Venda",
        TipoMovimentacao.Devolucao => "Devolução",
        TipoMovimentacao.Perda => "Perda",
        TipoMovimentacao.Dano => "Dano",
        TipoMovimentacao.Ajuste => "Ajuste",
        TipoMovimentacao.Transferencia => "Transferência",
        TipoMovimentacao.Reserva => "Reserva",
        TipoMovimentacao.LiberacaoReserva => "Liberação",
        _ => "—"
    };

    public string QuantidadeDisplay => Quantidade > 0 ? $"+{Quantidade}" : $"{Quantidade}";
    public string CriadoEmDisplay => CriadoEm.ToString("dd/MM/yyyy HH:mm");
}

public class Lote
{
    public string Id { get; set; } = string.Empty;
    public string ProdutoId { get; set; } = string.Empty;
    public string ProdutoNome { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public DateTime? DataFabricacao { get; set; }
    public DateTime? DataValidade { get; set; }
    public string? FornecedorNome { get; set; }
    public string? NotaFiscal { get; set; }
    public decimal CustoUnitario { get; set; }
    public int QuantidadeRecebida { get; set; }
    public int QuantidadeAtual { get; set; }
    public bool Vencido { get; set; }
    public bool Vencendo { get; set; }
    public DateTime CriadoEm { get; set; }

    public string NumeroLote => Codigo;
    public int Quantidade => QuantidadeAtual;
    public int DiasParaVencer => DataValidade.HasValue
        ? Math.Max(0, (DataValidade.Value - DateTime.Today).Days)
        : 999;

    public string DataValidadeDisplay => DataValidade.HasValue
        ? DataValidade.Value.ToString("dd/MM/yyyy")
        : "—";

    public string StatusDisplay => Vencido ? "Vencido" : Vencendo ? "Vencendo" : "OK";
}

public class EntradaEstoqueRequest
{
    public string ProdutoId { get; set; } = string.Empty;
    public string FilialId { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal CustoUnitario { get; set; }
    public string? CodigoLote { get; set; }
    public DateTime? DataValidade { get; set; }
    public string? NotaFiscal { get; set; }
}

public class SaidaEstoqueRequest
{
    public string ProdutoId { get; set; } = string.Empty;
    public string FilialId { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public TipoMovimentacao Tipo { get; set; }
    public string Motivo { get; set; } = string.Empty;
}

public class AjusteEstoqueRequest
{
    public string ProdutoId { get; set; } = string.Empty;
    public string FilialId { get; set; } = string.Empty;
    public int NovaQuantidade { get; set; }
    public string Motivo { get; set; } = string.Empty;
}
