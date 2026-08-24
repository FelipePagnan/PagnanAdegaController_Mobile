// ═══════════════════════════════════════════════════════════
// ERP Adega — Cache Local (SQLite) — Mobile
// Conforme documento: banco local para cache/consulta.
// Inclusões, alterações e remoções exigem conexão (RN-016).
// ═══════════════════════════════════════════════════════════

using SQLite;

namespace ERP.Adega.Mobile.Infrastructure;

/// <summary>
/// Entidades de cache local — representações simplificadas
/// para consulta offline. Os dados oficiais ficam no servidor.
/// </summary>
[Table("produtos_cache")]
public class ProdutoCache
{
    [PrimaryKey] public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string CategoriaNome { get; set; } = string.Empty;
    public decimal PrecoVenda { get; set; }
    public bool Ativo { get; set; }
    public string? CodigoBarrasPrincipal { get; set; }
}

[Table("estoque_cache")]
public class EstoqueCache
{
    [PrimaryKey] public string Id { get; set; } = string.Empty;
    public string ProdutoId { get; set; } = string.Empty;
    public string ProdutoNome { get; set; } = string.Empty;
    public int EstoqueFisico { get; set; }
    public int EstoqueDisponivel { get; set; }
    public int EstoqueReservado { get; set; }
    public string NivelAlerta { get; set; } = "Normal";
}

/// <summary>
/// Gerenciador do banco SQLite local.
/// </summary>
public class LocalCacheDb
{
    private SQLiteAsyncConnection? _db;
    private DateTime _ultimaSincronizacao = DateTime.MinValue;

    public DateTime UltimaSincronizacao => _ultimaSincronizacao;
    public string UltimaSincronizacaoDisplay => _ultimaSincronizacao == DateTime.MinValue
        ? "Nunca sincronizado"
        : _ultimaSincronizacao.ToString("dd/MM/yyyy HH:mm:ss");

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_db is not null) return _db;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "erp_adega_cache.db");
        _db = new SQLiteAsyncConnection(dbPath);

        await _db.CreateTableAsync<ProdutoCache>();
        await _db.CreateTableAsync<EstoqueCache>();

        return _db;
    }

    // ── Produtos ────────────────────────────────────────────
    public async Task SalvarProdutosAsync(List<ProdutoCache> produtos)
    {
        var db = await GetConnectionAsync();
        await db.DeleteAllAsync<ProdutoCache>();
        await db.InsertAllAsync(produtos);
        _ultimaSincronizacao = DateTime.Now;
    }

    public async Task<List<ProdutoCache>> ObterProdutosAsync(string? termo = null)
    {
        var db = await GetConnectionAsync();
        if (string.IsNullOrWhiteSpace(termo))
            return await db.Table<ProdutoCache>().ToListAsync();

        var termoLower = termo.ToLowerInvariant();
        return await db.Table<ProdutoCache>()
            .Where(p => p.Nome.ToLower().Contains(termoLower) ||
                        (p.CodigoBarrasPrincipal != null && p.CodigoBarrasPrincipal.Contains(termo)))
            .ToListAsync();
    }

    // ── Estoque ─────────────────────────────────────────────
    public async Task SalvarEstoqueAsync(List<EstoqueCache> estoque)
    {
        var db = await GetConnectionAsync();
        await db.DeleteAllAsync<EstoqueCache>();
        await db.InsertAllAsync(estoque);
        _ultimaSincronizacao = DateTime.Now;
    }

    public async Task<List<EstoqueCache>> ObterEstoqueAsync(string? termo = null)
    {
        var db = await GetConnectionAsync();
        if (string.IsNullOrWhiteSpace(termo))
            return await db.Table<EstoqueCache>().ToListAsync();

        var termoLower = termo.ToLowerInvariant();
        return await db.Table<EstoqueCache>()
            .Where(e => e.ProdutoNome.ToLower().Contains(termoLower))
            .ToListAsync();
    }
}
