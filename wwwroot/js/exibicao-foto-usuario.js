function configurarPreviewImagem(inputId, seletorLabel) {
    const input = document.getElementById(inputId);
    const label = document.querySelector(seletorLabel);

    if (!input || !label) return;

    let urlImagem;

    input.addEventListener("change", function () {
        const arquivo = input.files[0];

        if (arquivo) {
            if (urlImagem) {
                URL.revokeObjectURL(urlImagem);
            }

            urlImagem = URL.createObjectURL(arquivo);

            // Remove o ícone e o texto internos
            label.innerHTML = "";

            // Aplica a imagem e garante que ela preencha o espaço
            label.style.backgroundImage = `url("${urlImagem}")`;
            label.style.backgroundSize = "cover";
            label.style.backgroundPosition = "center";
        }
    });
}

// Inicializa para Foto e Banner usando os IDs exatos gerados pelo asp-for
configurarPreviewImagem("Foto", "label[for='Foto']");
configurarPreviewImagem("Banner", "label[for='Banner']");
