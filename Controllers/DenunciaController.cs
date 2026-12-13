using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;

public class DenunciaController : Controller
{
    private readonly AppDbContext _context;

    public DenunciaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Reportar(Denuncia denuncia)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Verifica se o usuário está autenticado
        var usuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (string.IsNullOrEmpty(usuarioId))
        {
            return Unauthorized();
        }

        denuncia.UsuarioId = usuarioId;

        // Verifica se o comentário existe na tabela Avaliacao
        var idMusica = await _context.Avaliacao
            .Where(a => a.IdAvaliacao == denuncia.ComentarioId && a.Comentario != null)
            .Select(a => (int?)a.IdMusica)
            .FirstOrDefaultAsync();

        if (idMusica is null)
        {
            return NotFound();
        }

        // Define os dados da denúncia
        denuncia.DataDenuncia = DateTime.Now;
        denuncia.Status = "Pendente";

        // Salva a denúncia no banco
        _context.Denuncia.Add(denuncia);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] =
            "Denúncia enviada com sucesso!";

        return RedirectToAction("Exibir", "Musicas", new { id = idMusica });
    }
}