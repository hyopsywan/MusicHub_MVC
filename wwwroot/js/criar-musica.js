const inputFoto = document.getElementById("Foto");
const previewFoto = document.getElementById("preview-foto");

inputFoto.addEventListener("change", function () {
    const arquivo = this.files[0];

    if (arquivo) {
        previewFoto.src = URL.createObjectURL(arquivo);
    }
});