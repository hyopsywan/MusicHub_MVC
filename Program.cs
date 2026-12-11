using DotNetEnv;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MusicHub_MVC.Data;
using MusicHub_MVC.Models;
using MusicHub_MVC.Services;

// Carrega as variáveis de ambiente do arquivo .env (caso exista).
Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Busca a string de conexão no appsettings ou no .env (ConnectionStrings__ConexaoPadrao)
// e falha rapidamente na inicialização se não estiver configurada.
var connectionString = builder.Configuration.GetConnectionString("ConexaoPadrao")
    ?? throw new InvalidOperationException(
        "A string de conexão 'ConexaoPadrao' não foi encontrada. Verifique o arquivo .env (ConnectionStrings__ConexaoPadrao) ou o appsettings.json.");

// Configura a conexão com o banco de dados.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Configura a autenticação via Cookies.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        // Página para qual o usuário será direcionado caso não esteja autenticado.
        options.LoginPath = "/Login/Index";

        // Página para qual o usuário será direcionado caso não tenha permissão.
        options.AccessDeniedPath = "/Login/AcessoNegado";

        // Define o tempo de validade da autenticação.
        options.ExpireTimeSpan = TimeSpan.FromHours(2);

        // Renova a validade da autenticação conforme a atividade do usuário.
        options.SlidingExpiration = true;
    });

// Registra os recursos de autorização.
builder.Services.AddAuthorization();

// Registra o serviço responsável pela geração e validação de hash de senhas.
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

// Registra o catálogo temporário de músicas para a tela de Playlists.
builder.Services.AddScoped<IMusicaCatalogoService, MusicaCatalogoTemporarioService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// A ordem abaixo é obrigatória: primeiro identifica o usuário (Cookie), depois valida permissões.
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();