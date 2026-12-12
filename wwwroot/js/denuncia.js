function abrirDenuncia(comentarioId) {

    const modal = document.getElementById(
        "modalDenuncia"
    );

    const campo = document.getElementById(
        "ComentarioId"
    );

    campo.value = comentarioId;

    modal.style.display = "flex";
}

function fecharDenuncia() {

    const modal = document.getElementById(
        "modalDenuncia"
    );

    modal.style.display = "none";
}