using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;
using MusicHub_MVC.ViewModels;

namespace MusicHub_MVC.Controllers;

[AllowAnonymous]
public class CadastroController(AppDbContext context, IPasswordHasher<Usuario> hasher) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CadastroViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        var email = model.Email.Trim().ToLowerInvariant();
        if (await context.Usuario.AnyAsync(u => u.Email == email))
        {
            ModelState.AddModelError(nameof(model.Email), "E-mail já cadastrado.");
            return View(model);
        }
        var usuario = new Usuario
        {
            NomeUsuario = model.NomeUsuario.Trim(),
            Email = email,
            DataCadastro = DateTime.Now,
            Excluido = false,
            Ouvinte = new Ouvinte()
        };
        usuario.Senha = hasher.HashPassword(usuario, model.Senha);
        context.Usuario.Add(usuario);
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sql && sql.Number is 2601 or 2627)
        {
            ModelState.AddModelError(nameof(model.Email), "Não foi possível cadastrar: registro duplicado.");
            return View(model);
        }
        TempData["Sucesso"] = "Cadastro realizado! Faça seu login.";
        return RedirectToAction("Index", "Login");
    }
}
