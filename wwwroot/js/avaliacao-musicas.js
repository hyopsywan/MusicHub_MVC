// pop-up


const modalAvaliar = document.querySelector("#pop-up-avaliar");
const btnAvaliar = document.querySelector(".btn-avaliar");
const btnFechar = document.querySelector(".fa-xmark");

const estrelas = document.querySelectorAll(".estrelas-pop-up i");
const inputNota = document.querySelector("#input-nota");

// Abre o modal
btnAvaliar.addEventListener("click", () => {
    modalAvaliar.showModal();
});

// Fecha o modal
btnFechar.addEventListener("click", () => {
    fecharModal();
});

// Atualiza visualmente as estrelas
function atualizarEstrelas(nota) {
    estrelas.forEach((estrela, index) => {
        if (index < nota) {
            estrela.classList.remove("fa-regular");
            estrela.classList.add("fa-solid", "pintada");
        } else {
            estrela.classList.remove("fa-solid", "pintada");
            estrela.classList.add("fa-regular");
        }
    });
}

// Clique nas estrelas
estrelas.forEach((estrela, index) => {

    estrela.addEventListener("click", () => {

        const valorClicado = index + 1;
        const notaAtual = Number(inputNota.value);

        // Se clicar novamente na primeira estrela, remove a nota
        if (valorClicado === 1 && notaAtual === 1) {
            inputNota.value = 0;
            atualizarEstrelas(0);
            return;
        }

        // Salva a nota no input escondido
        inputNota.value = valorClicado;

        // Atualiza as estrelas
        atualizarEstrelas(valorClicado);
    });

});

// Recupera a nota depois que a página é recarregada
document.addEventListener("DOMContentLoaded", () => {

    const notaSalva = Number(inputNota.value);

    atualizarEstrelas(notaSalva);

});

// Fecha o modal
function fecharModal() {

    modalAvaliar.close();

    if (window.location.pathname.toLowerCase().includes("/avaliar")) {

        const idMusica = document.querySelector('input[name="IdMusica"]').value;

        window.location.href = `/Musicas/Exibir/${idMusica}`;
    }
}

// Impede o fechamento padrão pelo ESC
modalAvaliar.addEventListener("cancel", (e) => {
    e.preventDefault();
    fecharModal();
});



// Mensagem de sucesso
const mensagemSucesso = document.querySelector(".mensagem-sucesso");

if (mensagemSucesso) {

    // Aguarda 5 segundos
    setTimeout(() => {

        // Inicia o desaparecimento da mensagem
        mensagemSucesso.classList.add("ocultando");

        // Remove a mensagem depois da animação
        setTimeout(() => {
            mensagemSucesso.remove();
        }, 300);

    }, 5000);

}
/* ==============
    PAGINAÇÃO
==================*/


// Busca os elementos do HTML.
const comentarios = document.querySelectorAll(".comentario");

const mensagemVazia = document.getElementById("mensagem-vazia");

const botaoAnterior = document.getElementById("pagina-anterior");

const botaoProximo = document.getElementById("proxima-pagina");

const numeroPagina = document.getElementById("pagina-atual");

const informacaoPaginacao = document.getElementById("informacao-paginacao");

const divPaginacao = document.querySelectorAll(".controles-paginacao i")

// Define a quantidade de comentários por página.
const comentariosPorPagina = 3;

// Define a página inicial.
let paginaAtual = 1;

// Converte a lista de comentários em um array.
let comentariosFiltrados = Array.from(comentarios);

// Armazena a quantidade total de páginas.
let totalPaginas = 1;


// Atualiza os usuários apresentados na página.
function atualizarPaginacao() {

    // Calcula a quantidade total de páginas com base nos usuários filtrados.
    totalPaginas = Math.max(
        1,
        Math.ceil(comentariosFiltrados.length / comentariosPorPagina)
    );

    // Calcula os limites da página atual.
    const inicio = (paginaAtual - 1) * comentariosPorPagina;
    const fim = inicio + comentariosPorPagina;

    // Oculta todos os usuários da listagem.
    comentarios.forEach(function (comentario) {

        comentario.style.display = "none";
        if (comentario.nextElementSibling && comentario.nextElementSibling.classList.contains("linha-comentario")) {
            comentario.nextElementSibling.style.display = "none";
        }

    });

    // Percorre os comentários filtrados.
    comentariosFiltrados.forEach(function (comentario, indice) {
        if (indice >= inicio && indice < fim) {
            comentario.style.display = "flex";
            if (comentario.nextElementSibling && comentario.nextElementSibling.classList.contains("linha-comentario")) {
                comentario.nextElementSibling.style.display = "block";
            }
        }
    });

    // Calcula a quantidade de comentários apresentados.
    const quantidadeExibida = Math.min(
        comentariosPorPagina,
        comentariosFiltrados.length - inicio
    );

    // Atualiza o número da página.
    numeroPagina.textContent = paginaAtual;

    if(comentariosFiltrados.length > 0) {
        // Atualiza a informação da paginação.
        informacaoPaginacao.textContent =
            `Mostrando ${quantidadeExibida} de ${comentariosFiltrados.length} comentários`;
        divPaginacao.style.display = "flex";
    }

    // Exibe a mensagem quando nenhum comentário for encontrado.
    if (comentariosFiltrados.length === 0) {

        mensagemVazia.style.display = "block";
        numeroPagina.style.display = "none";
        botaoAnterior.style.display = "none";
        botaoProximo.style.display = "none";
        
    } else {
        mensagemVazia.style.display = "none";

    }

    // Desabilita o botão anterior quando estiver na primeira página.
    botaoAnterior.disabled = paginaAtual === 1;

    // Desabilita o botão próximo quando estiver na última página.
    botaoProximo.disabled = paginaAtual === totalPaginas;

}



// NAVEGAÇÃO ENTRE PÁGINAS
// Avança para a próxima página.
botaoProximo.addEventListener("click", function () {

    if (paginaAtual < totalPaginas) {

        paginaAtual++;

        atualizarPaginacao();

    }

});

// Retorna para a página anterior.
botaoAnterior.addEventListener("click", function () {

    if (paginaAtual > 1) {

        paginaAtual--;

        atualizarPaginacao();

    }

});

// Apresenta a primeira página.
atualizarPaginacao();