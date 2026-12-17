namespace SernacEtl;

public static class DataCleaner
{
    public static string LimpiarTexto(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return "NO INFORMADO";

        return valor.Trim().ToUpperInvariant();
    }

    public static int? ParsearEntero(string? valor)
    {
        if (int.TryParse(valor?.Trim(), out int numero))
            return numero;

        return null;
    }
}