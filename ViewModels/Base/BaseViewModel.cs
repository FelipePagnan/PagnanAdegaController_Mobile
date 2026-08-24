// ═══════════════════════════════════════════════════════════
// ERP Adega — Base ViewModel (MAUI)
// ═══════════════════════════════════════════════════════════

using CommunityToolkit.Mvvm.ComponentModel;

namespace ERP.Adega.Mobile.ViewModels.Base;

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _successMessage = string.Empty;

    [ObservableProperty]
    private bool _hasError;

    [ObservableProperty]
    private bool _hasSuccess;

    protected void SetError(string message)
    {
        ErrorMessage = message;
        HasError = !string.IsNullOrEmpty(message);
        SuccessMessage = string.Empty;
        HasSuccess = false;
    }

    protected void SetSuccess(string message)
    {
        SuccessMessage = message;
        HasSuccess = !string.IsNullOrEmpty(message);
        ErrorMessage = string.Empty;
        HasError = false;
    }

    protected void ClearMessages()
    {
        ErrorMessage = string.Empty;
        SuccessMessage = string.Empty;
        HasError = false;
        HasSuccess = false;
    }

    /// <summary>Executa operação assíncrona com tratamento padronizado.</summary>
    protected async Task ExecuteAsync(Func<Task> operation, string? erroPrefix = null)
    {
        ClearMessages();
        IsLoading = true;
        try
        {
            await operation();
        }
        catch (Infrastructure.ApiException ex)
        {
            SetError(erroPrefix != null ? $"{erroPrefix}: {ex.Message}" : ex.Message);
        }
        catch (Exception ex)
        {
            SetError(erroPrefix != null ? $"{erroPrefix}: {ex.Message}" : $"Erro inesperado: {ex.Message}");
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>Executa ação na thread principal (substituição do Dispatcher.Invoke do WPF).</summary>
    protected static void RunOnMainThread(Action action)
    {
        MainThread.BeginInvokeOnMainThread(action);
    }
}
