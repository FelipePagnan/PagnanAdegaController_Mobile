// ═══════════════════════════════════════════════════════════
// ERP Adega — Produto Models (Mobile)
// ═══════════════════════════════════════════════════════════

using System.Globalization;

namespace ERP.Adega.Mobile.Models;

public class Produto
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string CategoriaId { get; set; } = string.Empty;
    public string CategoriaNome { get; set; } = string.Empty;
    public UnidadeBase UnidadeBase { get; set; }
    public bool ControlaValidade { get; set; }
    public int? EstoqueMinimo { get; set; }
    public int? EstoqueCritico { get; set; }
    public decimal PrecoVenda { get; set; }
    public decimal? PrecoCusto { get; set; }
    public bool Ativo { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime? AtualizadoEm { get; set; }
    public List<CodigoBarras> CodigosBarras { get; set; } = [];
    public List<Embalagem> Embalagens { get; set; } = [];

    public string UnidadeBaseLabel => UnidadeBase switch
    {
        UnidadeBase.Unidade => "Unidade",
        UnidadeBase.Litro => "Litro",
        UnidadeBase.Quilograma => "Quilograma",
        _ => "Unidade"
    };

    public string PrecoFormatado => PrecoVenda.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
}

public class ProdutoResumo
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string CategoriaNome { get; set; } = string.Empty;
    public decimal PrecoVenda { get; set; }
    public bool Ativo { get; set; }

    public string StatusLabel => Ativo ? "Ativo" : "Inativo";
    public string PrecoFormatado => PrecoVenda.ToString("C2", CultureInfo.GetCultureInfo("pt-BR"));
}

public class CodigoBarras
{
    public string Id { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public TipoCodigoBarras Tipo { get; set; }
    public bool Principal { get; set; }
}

public class Embalagem
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public int QuantidadeUnidades { get; set; }
    public string? CodigoBarras { get; set; }
    public decimal? PrecoSugerido { get; set; }
}

public class CriarProdutoRequest
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public string CategoriaId { get; set; } = string.Empty;
    public UnidadeBase UnidadeBase { get; set; } = UnidadeBase.Unidade;
    public decimal PrecoVenda { get; set; }
    public bool ControlaValidade { get; set; }
    public int? EstoqueMinimo { get; set; }
    public int? EstoqueCritico { get; set; }
}
