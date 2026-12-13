namespace MusicHub_MVC.ViewModels;

// Imagens usadas quando a pessoa ainda não enviou foto ou banner
public static class Avatar
{
    public const string Logo = "/imgs/global/logo.svg";
    public const string EstiloLogo = "object-fit:contain; padding:40px; box-sizing:border-box; background:#26264a;";

    // Devolve a foto, ou um círculo com as iniciais do nome
    public static string Foto(string? caminho, string? nome)
    {
        if (!string.IsNullOrWhiteSpace(caminho)) return caminho;

        var iniciais = string.Concat((nome ?? "?")
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Take(2)
            .Select(p => p[..1].ToUpper()));

        var svg = "<svg xmlns='http://www.w3.org/2000/svg' width='200' height='200'>" +
                  "<rect width='200' height='200' fill='#f25c3b'/>" +
                  "<text x='100' y='100' dy='.35em' text-anchor='middle' font-family='Arial' " +
                  $"font-size='80' font-weight='bold' fill='white'>{System.Net.WebUtility.HtmlEncode(iniciais)}</text></svg>";

        return "data:image/svg+xml," + Uri.EscapeDataString(svg);
    }
}
