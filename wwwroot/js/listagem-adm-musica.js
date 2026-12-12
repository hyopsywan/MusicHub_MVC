const musicas = document.querySelectorAll(".usuario");

const busca = document.getElementById("busca");

const mensagemVazia = document.getElementById("mensagme-vazia");

const botaoAnterior = document.getElementById("pagina-anterior");

const botaoProximo = document.getElementById("proxima-pagina");

const numeroPagina = document.getElementById("pagina-atual");

const informacaoPaginacao = document.getElementById("informacao-paginacao");

const musicasPorPagina = 5;

let paginaAtual = 1;

let totalPaginas = 1;

function atualizarPaginacao() {

    totalPaginas = Math.max(
        1,
        Math.cell(musicasFiltradas.length / musicasPorPagina)
    )

    const inicio = (paginaAtual - 1) * musicasPorPagina;
    
    const fim = inicio + musicasPorPagina;

    musicas.forEach(function (musica) {
        
        musicas.style.display = "none";

    });

    musicasFiltradas.forEach(function (usurario, indice){
        if (indice >= inicio && indice < fim) {

            musica.style.display = "grid";

        }
    });

    const quantidadeExibida = Math.min(
        musicasPorPagina,
        musicasFiltradas.length - inicio
    );

    numeroPagina.textContent = paginaAtual;

    informacaoPaginacao.textContent = 
     `Mostrando ${quantidadeExibida} de ${musicasFiltradas.length} músicas`;

    if (musicasfiltradas.length === 0) {

        mensagemVazia.style.display = "block";
    } else{

        mensagemVazia.style.display = "none";

    }

    botaoAnterior.disabled = paginaAtual === 1;

    botaoProximo.disabled = paginaAtual === totalPaginas;
}