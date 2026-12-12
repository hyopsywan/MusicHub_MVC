const inputFoto = document.getElementById("Foto");
const previewFoto = document.getElementById("preview-foto");
const areaFoto = document.querySelector(".area-foto");

let urlImagem;

if (inputFoto && previewFoto && areaFoto) {

    inputFoto.addEventListener("change", function () {

        const arquivo = this.files[0];

        // Se nenhuma imagem foi selecionada
        if (!arquivo) {
            previewFoto.removeAttribute("src");
            areaFoto.classList.remove("tem-imagem");

            if (urlImagem) {
                URL.revokeObjectURL(urlImagem);
                urlImagem = null;
            }

            return;
        }

        // Libera a URL da imagem anterior
        if (urlImagem) {
            URL.revokeObjectURL(urlImagem);
        }

        // Cria a prévia da nova imagem
        urlImagem = URL.createObjectURL(arquivo);
        previewFoto.src = urlImagem;

        areaFoto.classList.add("tem-imagem");
    });
}