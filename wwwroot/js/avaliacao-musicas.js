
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


// foto
const inputFoto = document.getElementById("foto");
const campoFoto = document.getElementById("campo-foto");

let urlImagem;

// Executa quando uma imagem é selecionada.
inputFoto.addEventListener("change", function () {

    // Obtém o arquivo selecionado.
    const arquivo = inputFoto.files[0];

    if (arquivo) {

        // Libera a URL temporária da imagem anterior.
        if (urlImagem) {
            URL.revokeObjectURL(urlImagem);
        }

        // Cria uma URL temporária para a imagem.
        urlImagem = URL.createObjectURL(arquivo);

        // Remove os elementos internos do campo de foto.
        campoFoto.innerHTML = "";

        // Apresenta a imagem selecionada.
        campoFoto.style.backgroundImage = `url("${urlImagem}")`;

    }

});