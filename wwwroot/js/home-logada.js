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

// Carrossel de playlists favoritas
const carrosselPlaylists = document.getElementById("carrosselPlaylists");
const btnPlaylistPrev = document.getElementById("btnPlaylistPrev");
const btnPlaylistNext = document.getElementById("btnPlaylistNext");

if (carrosselPlaylists && btnPlaylistPrev && btnPlaylistNext) {

    function atualizarSetasPlaylists() {
        btnPlaylistPrev.disabled = carrosselPlaylists.scrollLeft <= 0;

        btnPlaylistNext.disabled =
            carrosselPlaylists.scrollLeft + carrosselPlaylists.clientWidth
            >= carrosselPlaylists.scrollWidth - 2;
    }

    btnPlaylistNext.addEventListener("click", function () {
        carrosselPlaylists.scrollBy({
            left: carrosselPlaylists.clientWidth,
            behavior: "smooth"
        });
    });

    btnPlaylistPrev.addEventListener("click", function () {
        carrosselPlaylists.scrollBy({
            left: -carrosselPlaylists.clientWidth,
            behavior: "smooth"
        });
    });

    carrosselPlaylists.addEventListener("scroll", atualizarSetasPlaylists);

    atualizarSetasPlaylists();
}