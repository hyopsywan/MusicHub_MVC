using Microsoft.AspNetCore.Http;

namespace MusicHub_MVC.Services;

/// <summary>
/// Centraliza a validacao, salvamento e remocao fisica de capas de playlists em wwwroot/imgs/playlist.
/// </summary>
public static class PlaylistCapaHelper
{
    public const string CapaPadraoUrl = "/imgs/playlist/capa-padrao.svg";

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

    public static void RemoverCapaSeCustomizada(string? caminhoCapa, string webRootPath)
    {
        if (string.IsNullOrWhiteSpace(caminhoCapa) ||
            string.Equals(caminhoCapa, CapaPadraoUrl, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        const string prefixo = "/imgs/playlist/";
        if (!caminhoCapa.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var nomeArquivo = Path.GetFileName(caminhoCapa);
        var nomeSemExtensao = Path.GetFileNameWithoutExtension(nomeArquivo);

        // Remove somente arquivos customizados gerados com Guid
        if (!Guid.TryParse(nomeSemExtensao, out _))
        {
            return;
        }

        var caminhoFisico = Path.Combine(webRootPath, "imgs", "playlist", nomeArquivo);

        try
        {
            if (File.Exists(caminhoFisico))
            {
                File.Delete(caminhoFisico);
            }
        }
        catch
        {
            // Ignora falhas de IO para nao interromper o fluxo apos exclusao no banco
        }
    }
}
