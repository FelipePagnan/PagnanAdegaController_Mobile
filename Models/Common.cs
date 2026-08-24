// ═══════════════════════════════════════════════════════════
// ERP Adega — Modelos comuns / paginação (Mobile)
// ═══════════════════════════════════════════════════════════

namespace ERP.Adega.Mobile.Models;

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int Total { get; set; }
    public int Pagina { get; set; }
    public int TamanhoPagina { get; set; }
    public int TotalPaginas { get; set; }
}

public class ApiError
{
    public string Codigo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
}

public class Categoria
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public bool Ativa { get; set; }
}

public class Filial
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string EmpresaNome { get; set; } = string.Empty;
}
