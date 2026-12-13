using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Controllers;

[Authorize]
public class ConfiguracoesController(AppDbContext context, IWebHostEnvironment env) : Controller
{
    // Id do usuário logado (claim criada no LoginController). [Authorize] garante que existe.
    private int IdUsuarioLogado => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // ===================== CONTA (ouvinte) =====================

    [HttpGet]
    public async Task<IActionResult> Conta()
    {
        var id = IdUsuarioLogado;
        var u = await context.Usuario.AsNoTracking().SingleOrDefaultAsync(x => x.IdUsuario == id && !x.Excluido);
        if (u is null) return NotFound();

        var (primeiro, sobrenome) = SepararNome(u.NomeCivil);
        return View(new ContaViewModel
        {
            NomeUsuario = u.NomeUsuario,
            PrimeiroNome = primeiro,
            Sobrenome = sobrenome,
            Email = u.Email,
            Localizacao = u.Localizacao,
            Pronomes = u.Pronomes,
            Bio = u.Bio,
            FotoAtual = u.CaminhoFotoPerfil,
            BannerAtual = u.CaminhoFotoBanner
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Conta(ContaViewModel model)
    {
        var id = IdUsuarioLogado;
        var u = await context.Usuario.SingleOrDefaultAsync(x => x.IdUsuario == id && !x.Excluido);
        if (u is null) return NotFound();

        model.FotoAtual = u.CaminhoFotoPerfil;
        model.BannerAtual = u.CaminhoFotoBanner;

        AdicionarErroImagem(nameof(model.Foto), model.Foto);
        AdicionarErroImagem(nameof(model.Banner), model.Banner);
        if (!ModelState.IsValid) return View(model);

        var email = model.Email!.Trim().ToLowerInvariant();
        if (await context.Usuario.AnyAsync(x => x.Email == email && x.IdUsuario != id))
        {
            ModelState.AddModelError(nameof(model.Email), "E-mail já cadastrado.");
            return View(model);
        }

        string? fotoAntiga = u.CaminhoFotoPerfil, bannerAntigo = u.CaminhoFotoBanner;
        string? fotoNova = null, bannerNovo = null;

        u.NomeUsuario = model.NomeUsuario!.Trim();
        u.NomeCivil = $"{model.PrimeiroNome!.Trim()} {model.Sobrenome?.Trim()}".Trim();
        u.Email = email;
        u.Localizacao = VazioParaNulo(model.Localizacao)!;
        u.Pronomes = VazioParaNulo(model.Pronomes)!;
        u.Bio = VazioParaNulo(model.Bio)!;

        if (model.Foto is { Length: > 0 })
            u.CaminhoFotoPerfil = fotoNova = await SalvarImagemAsync(model.Foto, "perfil");
        if (model.Banner is { Length: > 0 })
            u.CaminhoFotoBanner = bannerNovo = await SalvarImagemAsync(model.Banner, "banner");

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number is 2601 or 2627)
        {
            RemoverImagem(fotoNova);
            RemoverImagem(bannerNovo);
            ModelState.AddModelError(nameof(model.Email), "Não foi possível salvar: registro duplicado.");
            return View(model);
        }

        if (fotoNova != null) RemoverImagem(fotoAntiga);
        if (bannerNovo != null) RemoverImagem(bannerAntigo);

        await AtualizarCookieAsync(u);   // o nome/e-mail do cabeçalho vêm das claims
        TempData["Sucesso"] = "Perfil atualizado com sucesso.";
        return RedirectToAction(nameof(Conta));
    }

    // ===================== ARTISTA =====================

    [HttpGet]
    public async Task<IActionResult> Artista()
    {
        var artista = await CarregarArtistaAsync(tracking: false);
        if (artista is null) return RedirectToAction("AcessoNegado", "Login");

        var redes = artista.ArtistaRedeSocial.Select(r => r.UrlRede).ToList();
        return View(new ConfigArtistaViewModel
        {
            NomeArtista = artista.NomeArtista,
            Localizacao = artista.IdArtistaNavigation.Localizacao,
            Bio = artista.IdArtistaNavigation.Bio,
            EmailComercial = artista.IdArtistaNavigation.Email,
            Rede1 = redes.ElementAtOrDefault(0),
            Rede2 = redes.ElementAtOrDefault(1),
            Rede3 = redes.ElementAtOrDefault(2),
            Rede4 = redes.ElementAtOrDefault(3),
            Rede5 = redes.ElementAtOrDefault(4),
            BannerAtual = artista.IdArtistaNavigation.CaminhoFotoBanner
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Artista(ConfigArtistaViewModel model)
    {
        var artista = await CarregarArtistaAsync(tracking: true);
        if (artista is null) return RedirectToAction("AcessoNegado", "Login");

        var usuario = artista.IdArtistaNavigation;
        model.BannerAtual = usuario.CaminhoFotoBanner;

        AdicionarErroImagem(nameof(model.Banner), model.Banner);

        if (!ModelState.IsValid) return View(model);

        var urls = new[] { model.Rede1, model.Rede2, model.Rede3, model.Rede4, model.Rede5 }
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => r!.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var nome = model.NomeArtista!.Trim();
        if (await context.Artista.AnyAsync(a => a.NomeArtista == nome && a.IdArtista != artista.IdArtista))
        {
            ModelState.AddModelError(nameof(model.NomeArtista), "Já existe um artista com esse nome.");
            return View(model);
        }

        // O e-mail comercial é o mesmo e-mail da conta (Usuario.Email)
        var email = model.EmailComercial!.Trim().ToLowerInvariant();
        if (await context.Usuario.AnyAsync(x => x.Email == email && x.IdUsuario != usuario.IdUsuario))
        {
            ModelState.AddModelError(nameof(model.EmailComercial), "E-mail já cadastrado.");
            return View(model);
        }

        var bannerAntigo = usuario.CaminhoFotoBanner;
        string? bannerNovo = null;

        artista.NomeArtista = nome;
        usuario.Email = email;
        usuario.Localizacao = VazioParaNulo(model.Localizacao)!;
        usuario.Bio = VazioParaNulo(model.Bio)!;

        context.ArtistaRedeSocial.RemoveRange(artista.ArtistaRedeSocial);
        foreach (var url in urls)
            artista.ArtistaRedeSocial.Add(new ArtistaRedeSocial { UrlRede = url });

        if (model.Banner is { Length: > 0 })
            usuario.CaminhoFotoBanner = bannerNovo = await SalvarImagemAsync(model.Banner, "banner");

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number is 2601 or 2627)
        {
            RemoverImagem(bannerNovo);
            ModelState.AddModelError(string.Empty, "Não foi possível salvar: nome do artista ou e-mail já cadastrado.");
            return View(model);
        }

        if (bannerNovo != null) RemoverImagem(bannerAntigo);

        await AtualizarCookieAsync(usuario);   // o e-mail também é uma claim do login

        TempData["Sucesso"] = "Perfil do artista atualizado com sucesso.";
        return RedirectToAction(nameof(Artista));
    }

    // ===================== helpers =====================

    private async Task<MusicHub_MVC.Models.Artista?> CarregarArtistaAsync(bool tracking)
    {
        var id = IdUsuarioLogado;
        var query = context.Artista
            .Include(a => a.IdArtistaNavigation)
            .Include(a => a.ArtistaRedeSocial)
            .Where(a => a.IdArtista == id && !a.IdArtistaNavigation.Excluido);
        return await (tracking ? query : query.AsNoTracking()).SingleOrDefaultAsync();
    }

    // ---------- upload de imagem ----------
    private static readonly string[] ExtensoesPermitidas = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
    private const long TamanhoMaximoImagem = 5 * 1024 * 1024; // 5 MB

    private void AdicionarErroImagem(string campo, IFormFile? arquivo)
    {
        if (arquivo is null || arquivo.Length == 0) return;

        if (arquivo.Length > TamanhoMaximoImagem)
            ModelState.AddModelError(campo, "A imagem deve ter no máximo 5 MB.");
        else if (!ExtensoesPermitidas.Contains(Path.GetExtension(arquivo.FileName).ToLowerInvariant())
                 || !arquivo.ContentType.StartsWith("image/"))
            ModelState.AddModelError(campo, "Envie uma imagem JPG, PNG, GIF ou WEBP.");
    }

    // Salva em wwwroot/uploads/{pasta} com nome gerado pelo servidor e devolve o caminho público.
    private async Task<string> SalvarImagemAsync(IFormFile arquivo, string pasta)
    {
        var diretorio = Path.Combine(env.WebRootPath, "uploads", pasta);
        Directory.CreateDirectory(diretorio);

        var nome = $"{Guid.NewGuid():N}{Path.GetExtension(arquivo.FileName).ToLowerInvariant()}";
        await using var destino = System.IO.File.Create(Path.Combine(diretorio, nome));
        await arquivo.CopyToAsync(destino);

        return $"/uploads/{pasta}/{nome}";
    }

    // Apaga a imagem antiga, mas só se estiver dentro de wwwroot/uploads.
    private void RemoverImagem(string? caminho)
    {
        if (string.IsNullOrWhiteSpace(caminho) || !caminho.StartsWith("/uploads/")) return;

        var raiz = Path.GetFullPath(Path.Combine(env.WebRootPath, "uploads")) + Path.DirectorySeparatorChar;
        var completo = Path.GetFullPath(Path.Combine(env.WebRootPath,
            caminho.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));

        if (completo.StartsWith(raiz, StringComparison.Ordinal) && System.IO.File.Exists(completo))
            System.IO.File.Delete(completo);
    }

    private async Task AtualizarCookieAsync(Usuario u)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, u.NomeUsuario),
            new Claim(ClaimTypes.Email, u.Email),
            new("FotoPerfil", u.CaminhoFotoPerfil ?? "")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    private static string? VazioParaNulo(string? texto)
        => string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

    private static (string? Primeiro, string? Sobrenome) SepararNome(string? nomeCivil)
    {
        if (string.IsNullOrWhiteSpace(nomeCivil)) return (null, null);
        var partes = nomeCivil.Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
        return (partes[0], partes.Length > 1 ? partes[1] : null);
    }
}
