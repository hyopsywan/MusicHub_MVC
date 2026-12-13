// Pesquisa e paginação da listagem administrativa de músicas.
const listaMusicas = Array.from(document.querySelectorAll(".linha-musica-admin"));
const buscaMusicas = document.getElementById("busca-musicas");
const mensagemVaziaMusicas = document.getElementById("mensagem-vazia-musicas");
const anteriorMusicas = document.getElementById("musicas-anterior");
const proximaMusicas = document.getElementById("musicas-proxima");
const paginaMusicas = document.getElementById("musicas-pagina-atual");
const infoMusicas = document.getElementById("info-paginacao-musicas");
const musicasPorPagina = 5;
let musicasFiltradas = [...listaMusicas];
let paginaAtualMusicas = 1;
let totalPaginasMusicas = 1;

function atualizarListaMusicas() {
    totalPaginasMusicas = Math.max(1, Math.ceil(musicasFiltradas.length / musicasPorPagina));
    paginaAtualMusicas = Math.min(paginaAtualMusicas, totalPaginasMusicas);
    const inicio = (paginaAtualMusicas - 1) * musicasPorPagina;
    const fim = inicio + musicasPorPagina;

    listaMusicas.forEach(musica => musica.style.display = "none");
    musicasFiltradas.forEach((musica, indice) => {
        if (indice >= inicio && indice < fim) musica.style.display = "grid";
    });

    const quantidadeExibida = Math.max(0, Math.min(musicasPorPagina, musicasFiltradas.length - inicio));
    paginaMusicas.textContent = paginaAtualMusicas;
    infoMusicas.textContent = `Mostrando ${quantidadeExibida} de ${musicasFiltradas.length} músicas`;
    mensagemVaziaMusicas.style.display = musicasFiltradas.length === 0 ? "block" : "none";
    anteriorMusicas.disabled = paginaAtualMusicas === 1;
    proximaMusicas.disabled = paginaAtualMusicas === totalPaginasMusicas;
}

function pesquisarMusicas() {
    const termo = buscaMusicas.value.toLocaleLowerCase("pt-BR").trim();
    musicasFiltradas = listaMusicas.filter(musica =>
        (musica.dataset.busca || "").toLocaleLowerCase("pt-BR").includes(termo)
    );
    paginaAtualMusicas = 1;
    atualizarListaMusicas();
}

buscaMusicas.addEventListener("input", pesquisarMusicas);
anteriorMusicas.addEventListener("click", () => {
    if (paginaAtualMusicas > 1) { paginaAtualMusicas--; atualizarListaMusicas(); }
});
proximaMusicas.addEventListener("click", () => {
    if (paginaAtualMusicas < totalPaginasMusicas) { paginaAtualMusicas++; atualizarListaMusicas(); }
});
atualizarListaMusicas();
