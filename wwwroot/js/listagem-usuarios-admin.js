// Pesquisa, filtros e paginação da listagem administrativa de usuários.
const listaUsuarios = Array.from(document.querySelectorAll(".linha-usuario-admin"));
const buscaUsuarios = document.getElementById("busca-usuarios");
const filtroTipoUsuarios = document.getElementById("filtro-tipo-usuario");
const filtroStatusUsuarios = document.getElementById("filtro-status-usuario");
const mensagemVaziaUsuarios = document.getElementById("mensagem-vazia-usuarios");
const anteriorUsuarios = document.getElementById("usuarios-anterior");
const proximaUsuarios = document.getElementById("usuarios-proxima");
const paginaUsuarios = document.getElementById("usuarios-pagina-atual");
const infoUsuarios = document.getElementById("info-paginacao-usuarios");
const usuariosPorPagina = 5;
let usuariosFiltrados = [...listaUsuarios];
let paginaAtualUsuarios = 1;
let totalPaginasUsuarios = 1;

function atualizarListaUsuarios() {
    totalPaginasUsuarios = Math.max(1, Math.ceil(usuariosFiltrados.length / usuariosPorPagina));
    paginaAtualUsuarios = Math.min(paginaAtualUsuarios, totalPaginasUsuarios);
    const inicio = (paginaAtualUsuarios - 1) * usuariosPorPagina;
    const fim = inicio + usuariosPorPagina;

    listaUsuarios.forEach(usuario => usuario.style.display = "none");
    usuariosFiltrados.forEach((usuario, indice) => {
        if (indice >= inicio && indice < fim) usuario.style.display = "grid";
    });

    const quantidadeExibida = Math.max(0, Math.min(usuariosPorPagina, usuariosFiltrados.length - inicio));
    paginaUsuarios.textContent = paginaAtualUsuarios;
    infoUsuarios.textContent = `Mostrando ${quantidadeExibida} de ${usuariosFiltrados.length} usuários`;
    mensagemVaziaUsuarios.style.display = usuariosFiltrados.length === 0 ? "block" : "none";
    anteriorUsuarios.disabled = paginaAtualUsuarios === 1;
    proximaUsuarios.disabled = paginaAtualUsuarios === totalPaginasUsuarios;
}

function filtrarUsuarios() {
    const termo = buscaUsuarios.value.toLocaleLowerCase("pt-BR").trim();
    const tipo = filtroTipoUsuarios.value;
    const status = filtroStatusUsuarios.value;

    usuariosFiltrados = listaUsuarios.filter(usuario => {
        const correspondeBusca = (usuario.dataset.busca || "").toLocaleLowerCase("pt-BR").includes(termo);
        const correspondeTipo = !tipo || usuario.dataset.tipo === tipo;
        const correspondeStatus = !status || usuario.dataset.status === status;
        return correspondeBusca && correspondeTipo && correspondeStatus;
    });

    paginaAtualUsuarios = 1;
    atualizarListaUsuarios();
}

buscaUsuarios.addEventListener("input", filtrarUsuarios);
filtroTipoUsuarios.addEventListener("change", filtrarUsuarios);
filtroStatusUsuarios.addEventListener("change", filtrarUsuarios);
anteriorUsuarios.addEventListener("click", () => {
    if (paginaAtualUsuarios > 1) { paginaAtualUsuarios--; atualizarListaUsuarios(); }
});
proximaUsuarios.addEventListener("click", () => {
    if (paginaAtualUsuarios < totalPaginasUsuarios) { paginaAtualUsuarios++; atualizarListaUsuarios(); }
});
atualizarListaUsuarios();
