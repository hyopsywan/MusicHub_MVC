using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MusicHub_MVC.Data;

public class DenunciaController : Controller
{
    private readonly AppDbContext context;

    public DenunciaController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Reportar(
        Denuncia denuncia)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        denuncia.UsuarioId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        bool comentarioExiste = await _context.Comentarios
            .AnyAsync(c => c.Id == denuncia.ComentarioId);
        
        if (!comentarioExiste)
    }
}