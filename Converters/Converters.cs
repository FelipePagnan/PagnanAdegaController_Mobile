// ═══════════════════════════════════════════════════════════
// ERP Adega — Converters (MAUI)
// ═══════════════════════════════════════════════════════════

using System.Globalization;
using ERP.Adega.Mobile.Models;

namespace ERP.Adega.Mobile.Converters;

/// <summary>Converte NivelAlertaEstoque para cor do Design System.</summary>
public class NivelAlertaCorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            NivelAlertaEstoque.Normal => Color.FromArgb("#2D8A4E"),
            NivelAlertaEstoque.Baixo => Color.FromArgb("#C4841D"),
            NivelAlertaEstoque.Critico => Color.FromArgb("#C03744"),
            NivelAlertaEstoque.Vencendo => Color.FromArgb("#D97706"),
            NivelAlertaEstoque.Vencido => Color.FromArgb("#C03744"),
            _ => Color.FromArgb("#747069")
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Converte NivelAlertaEstoque para cor de fundo.</summary>
public class NivelAlertaBgConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            NivelAlertaEstoque.Normal => Color.FromArgb("#E8F5EE"),
            NivelAlertaEstoque.Baixo => Color.FromArgb("#FFF4E0"),
            NivelAlertaEstoque.Critico => Color.FromArgb("#FCEDEF"),
            NivelAlertaEstoque.Vencendo => Color.FromArgb("#FFF7ED"),
            NivelAlertaEstoque.Vencido => Color.FromArgb("#FCEDEF"),
            _ => Color.FromArgb("#ECEAE6")
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Converte StatusVenda para cor.</summary>
public class StatusVendaCorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value switch
        {
            StatusVenda.Finalizada => Color.FromArgb("#2D8A4E"),
            StatusVenda.Cancelada => Color.FromArgb("#C03744"),
            StatusVenda.Aberta => Color.FromArgb("#2B6CB0"),
            _ => Color.FromArgb("#747069")
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Converte string de variante para cor (alertas do Dashboard).</summary>
public class VarianteCorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value?.ToString() switch
        {
            "critical" => Color.FromArgb("#C03744"),
            "warning" => Color.FromArgb("#C4841D"),
            "expiring" => Color.FromArgb("#D97706"),
            "success" => Color.FromArgb("#2D8A4E"),
            "info" => Color.FromArgb("#2B6CB0"),
            _ => Color.FromArgb("#747069")
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Inverte booleano.</summary>
public class InverseBoolConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : value;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is bool b ? !b : value;
}

/// <summary>Cor do KPI baseado na string "cor" do model.</summary>
public class KpiCorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value?.ToString() switch
        {
            "primary" => Color.FromArgb("#722F37"),
            "teal" => Color.FromArgb("#1B6B6D"),
            "gold" => Color.FromArgb("#B08E30"),
            "critical" => Color.FromArgb("#C03744"),
            _ => Color.FromArgb("#722F37")
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}

/// <summary>Cor de fundo do KPI.</summary>
public class KpiBgConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value?.ToString() switch
        {
            "primary" => Color.FromArgb("#F5EFF0"),
            "teal" => Color.FromArgb("#EFF7F7"),
            "gold" => Color.FromArgb("#FBF8F0"),
            "critical" => Color.FromArgb("#FCEDEF"),
            _ => Color.FromArgb("#F5EFF0")
        };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
