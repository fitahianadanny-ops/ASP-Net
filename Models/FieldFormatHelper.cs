namespace GestionEmploiTemps.Models;

public static class FieldFormatHelper
{
    public static string NormaliserNumSalle(string? valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            return string.Empty;
        }

        var chiffres = new string(valeur.Where(char.IsDigit).ToArray());
        if (chiffres.Length == 0)
        {
            return string.Empty;
        }

        if (chiffres.Length > 3)
        {
            chiffres = chiffres[^3..];
        }

        return chiffres.PadLeft(3, '0');
    }

    public static string NormaliserBatiment(string? valeur) =>
        string.IsNullOrWhiteSpace(valeur) ? string.Empty : char.ToUpperInvariant(valeur.Trim()[0]).ToString();

    public static string NormaliserCodeMatiere(string? valeur) =>
        string.IsNullOrWhiteSpace(valeur) ? string.Empty : valeur.Trim().ToUpperInvariant();
}
