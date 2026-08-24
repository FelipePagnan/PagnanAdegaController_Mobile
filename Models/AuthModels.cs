// ═══════════════════════════════════════════════════════════
// ERP Adega — Auth Models (Mobile)
// ═══════════════════════════════════════════════════════════

namespace ERP.Adega.Mobile.Models;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string Expiracao { get; set; } = string.Empty;
    public UsuarioLogado Usuario { get; set; } = new();
}

public class UsuarioLogado
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
    public string EmpresaId { get; set; } = string.Empty;
    public string EmpresaNome { get; set; } = string.Empty;
    public string FilialId { get; set; } = string.Empty;
    public string FilialNome { get; set; } = string.Empty;
    public List<string> Permissoes { get; set; } = [];
    public List<string> FiliaisPermitidas { get; set; } = [];

    public string Inicial => Nome.Length > 0 ? Nome[0].ToString().ToUpper() : "U";
}
