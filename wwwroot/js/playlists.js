document.addEventListener('DOMContentLoaded', () => {
    const secoes = document.querySelectorAll('.secao-playlists');

    secoes.forEach(secao => {
        const carrossel = secao.querySelector('.carrossel-playlists');
        const btnPrev = secao.querySelector('.btn-prev');
        const btnNext = secao.querySelector('.btn-next');

        if (!carrossel) return;

        if (btnNext) {
            btnNext.addEventListener('click', () => {
                const larguraVisivel = carrossel.clientWidth;
                carrossel.scrollBy({ left: larguraVisivel * 0.75, behavior: 'smooth' });
            });
        }

        if (btnPrev) {
            btnPrev.addEventListener('click', () => {
                const larguraVisivel = carrossel.clientWidth;
                carrossel.scrollBy({ left: -larguraVisivel * 0.75, behavior: 'smooth' });
            });
        }
        
    });
});