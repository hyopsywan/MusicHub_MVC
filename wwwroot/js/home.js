document.addEventListener("DOMContentLoaded", () => {
    const trilha = document.getElementById("grade-generos");
    const btnPrev = document.getElementById("btn-genero-prev");
    const btnNext = document.getElementById("btn-genero-next");

    if (!trilha || !btnPrev || !btnNext) return;

    const atualizarBotoes = () => {
        btnPrev.disabled = trilha.scrollLeft <= 5;
        btnNext.disabled = trilha.scrollLeft + trilha.clientWidth >= trilha.scrollWidth - 5;
    };

    const calcularDeslocamento = () => {
        const card = trilha.querySelector(".card-genero");
        if (!card) return 300;
        // Desliza o equivalente a 3 cards por clique
        return (card.offsetWidth + 14) * 3;
    };

    btnNext.addEventListener("click", () => {
        trilha.scrollBy({ left: calcularDeslocamento(), behavior: "smooth" });
    });

    btnPrev.addEventListener("click", () => {
        trilha.scrollBy({ left: -calcularDeslocamento(), behavior: "smooth" });
    });

    trilha.addEventListener("scroll", atualizarBotoes);
    window.addEventListener("resize", atualizarBotoes);

    // Estado inicial dos botões
    atualizarBotoes();
});