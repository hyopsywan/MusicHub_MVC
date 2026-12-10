document.addEventListener("DOMContentLoaded", () => {
    const imagens = document.querySelectorAll("#banner-rotativo img");
    if (imagens.length <= 1) return;

    let indiceAtual = 0;

    setInterval(() => {
        imagens[indiceAtual].classList.remove("ativo");
        indiceAtual = (indiceAtual + 1) % imagens.length;
        imagens[indiceAtual].classList.add("ativo");
    }, 4000);
});