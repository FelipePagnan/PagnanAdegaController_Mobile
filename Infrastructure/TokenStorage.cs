// ═══════════════════════════════════════════════════════════
// ERP Adega — Token Storage (MAUI SecureStorage)
// Persiste o token entre sessões usando SecureStorage.
// ═══════════════════════════════════════════════════════════

using System.Text.Json;
using ERP.Adega.Mobile.Models;

namespace ERP.Adega.Mobile.Infrastructure;

public class TokenStorage
{
    private const string TokenKey = "erp_adega_token";
    private const string RefreshTokenKey = "erp_adega_refresh_token";
    private const string UsuarioKey = "erp_adega_usuario";

    private string? _token;
    private string? _refreshToken;
    private UsuarioLogado? _usuario;
    private string? _filialId;

    public string? Token => _token;
    public string? RefreshToken => _refreshToken;
    public UsuarioLogado? Usuario => _usuario;
    public string? FilialId => _filialId;
    public bool IsAuthenticated => !string.IsNullOrEmpty(_token);

    /// <summary>Salva a sessão no SecureStorage e em memória.</summary>
    public async Task SalvarAsync(LoginResponse response)
    {
        _token = response.Token;
        _refreshToken = response.RefreshToken;
        _usuario = response.Usuario;
        _filialId = response.Usuario.FiliaisPermitidas.FirstOrDefault();

        await SecureStorage.SetAsync(TokenKey, response.Token);
        await SecureStorage.SetAsync(RefreshTokenKey, response.RefreshToken);
        await SecureStorage.SetAsync(UsuarioKey, JsonSerializer.Serialize(response.Usuario));
    }

    /// <summary>Tenta restaurar sessão anterior.</summary>
    public async Task<bool> RestaurarAsync()
    {
        try
        {
            _token = await SecureStorage.GetAsync(TokenKey);
            _refreshToken = await SecureStorage.GetAsync(RefreshTokenKey);
            var usuarioJson = await SecureStorage.GetAsync(UsuarioKey);

            if (!string.IsNullOrEmpty(_token) && !string.IsNullOrEmpty(usuarioJson))
            {
                _usuario = JsonSerializer.Deserialize<UsuarioLogado>(usuarioJson);
                _filialId = _usuario?.FiliaisPermitidas.FirstOrDefault();
                return true;
            }
        }
        catch
        {
            // SecureStorage pode falhar em certos cenários — login obrigatório
        }

        return false;
    }

    /// <summary>Limpa sessão.</summary>
    public void Limpar()
    {
        _token = null;
        _refreshToken = null;
        _usuario = null;
        _filialId = null;
        SecureStorage.RemoveAll();
    }
}
