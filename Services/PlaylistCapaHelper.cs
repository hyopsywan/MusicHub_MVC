using Microsoft.AspNetCore.Http;

namespace MusicHub_MVC.Services;

/// <summary>
/// Centraliza a validação e o salvamento físico de capas de playlists em wwwroot/imgs/playlist.
/// </summary>
public static class PlaylistCapaHelper
{
    public const string CapaPadraoUrl = "/imgs/playlist/playlist1.png";

    private static readonly string[] _extensoesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];

    public static bool ExtensaoValida(IFormFile arquivo)
    {
        var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        return _extensoesPermitidas.Contains(extensao);
    }

    public static async Task<string> SalvarCapaAsync(IFormFile arquivo, string webRootPath)
    {
        var pasta = Path.Combine(webRootPath, "imgs", "playlist");
        Directory.CreateDirectory(pasta);

        var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
        var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
        var caminhoCompleto = Path.Combine(pasta, nomeArquivo);

        await using var stream = new FileStream(caminhoCompleto, FileMode.Create);
        await arquivo.CopyToAsync(stream);

        return $"/imgs/playlist/{nomeArquivo}";
    }
}
