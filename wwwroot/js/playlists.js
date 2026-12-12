document.addEventListener('DOMContentLoaded', () => {
    // 1. Navegacao dos carrosseis
    document.querySelectorAll('.secao-playlists').forEach(secao => {
        const carrossel = secao.querySelector('.carrossel-playlists');
        const mover = (direcao) => carrossel?.scrollBy({ left: carrossel.clientWidth * 0.75 * direcao, behavior: 'smooth' });
        secao.querySelector('.btn-prev')?.addEventListener('click', () => mover(-1));
        secao.querySelector('.btn-next')?.addEventListener('click', () => mover(1));
    });

    // Helpers reutilizaveis de modal e envio
    const modaisAbertos = [];

    function registrarModal(modal, botoesFechar, aoFechar) {
        if (!modal) return () => {};
        const fechar = () => {
            modal.hidden = true;
            aoFechar?.();
        };
        modaisAbertos.push({ modal, fechar });
        botoesFechar.forEach(btn => btn?.addEventListener('click', fechar));
        modal.addEventListener('click', (e) => { if (e.target === modal) fechar(); });
        return fechar;
    }

    function bloquearEnvio(form, botao, textoEnvio) {
        if (!form || !botao) return;
        form.addEventListener('submit', () => {
            botao.disabled = true;
            botao.textContent = textoEnvio;
        });
    }

    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape') {
            modaisAbertos.forEach(({ modal, fechar }) => { if (!modal.hidden) fechar(); });
        }
    });

    // 2. Modal 1: Criar playlist e preview da capa
    const modalCriar = document.getElementById('modal-criar-playlist');
    const formCriar = document.getElementById('form-criar-playlist');
    const inputNome = document.getElementById('input-nome-playlist');
    const inputCapa = document.getElementById('input-capa-playlist');
    const previewCapa = document.getElementById('preview-capa-playlist');
    const radioPublica = document.getElementById('radio-playlist-publica');
    const btnCriar = document.getElementById('btn-confirmar-criar-playlist');
    let urlPreview = null;

    function limparPreview() {
        if (urlPreview) URL.revokeObjectURL(urlPreview);
        urlPreview = null;
        if (previewCapa) {
            previewCapa.style.backgroundImage = '';
            previewCapa.classList.remove('com-preview');
        }
    }

    registrarModal(modalCriar, [document.getElementById('btn-fechar-modal-criar')], () => {
        formCriar?.reset();
        if (radioPublica) radioPublica.checked = true;
        limparPreview();
        if (btnCriar) {
            btnCriar.disabled = false;
            btnCriar.textContent = 'Criar';
        }
    });

    document.getElementById('btn-abrir-modal-criar')?.addEventListener('click', () => {
        if (!modalCriar) return;
        modalCriar.hidden = false;
        inputNome?.focus();
    });

    inputCapa?.addEventListener('change', () => {
        const arquivo = inputCapa.files?.[0];
        if (!arquivo || !previewCapa) return limparPreview();
        if (urlPreview) URL.revokeObjectURL(urlPreview);
        urlPreview = URL.createObjectURL(arquivo);
        previewCapa.style.backgroundImage = `url("${urlPreview}")`;
        previewCapa.classList.add('com-preview');
    });

    bloquearEnvio(formCriar, btnCriar, 'Criando...');

    // 3. Modal 2: Adicionar faixa
    const modalFaixa = document.getElementById('modal-adicionar-faixa');
    const nomePlaylistFaixa = document.getElementById('modal-faixa-playlist-nome');
    const inputBuscaFaixa = document.getElementById('input-busca-faixa');
    const listaFaixas = document.getElementById('lista-faixas-modal');
    const estadoVazioFaixas = document.getElementById('estado-vazio-faixas');
    let playlistAtualId = null;
    let debounceTimer = null;

    function exibirFeedbackFaixa(mensagem) {
        if (!modalFaixa) return;
        let feedback = modalFaixa.querySelector('.modal-feedback-faixa');
        if (!feedback) {
            feedback = document.createElement('p');
            feedback.className = 'modal-feedback-faixa';
            feedback.setAttribute('role', 'status');
            feedback.style.cssText = 'font-size:0.85rem;color:#ffd6cc;margin:0;';
            modalFaixa.querySelector('.modal-rodape')?.before(feedback);
        }
        feedback.textContent = mensagem;
        feedback.hidden = !mensagem;
    }

    function criarEl(tag, classe, texto) {
        const el = document.createElement(tag);
        if (classe) el.className = classe;
        if (texto !== undefined) el.textContent = texto;
        return el;
    }

    function criarItemFaixa(faixa) {
        const idMusica = faixa.idMusica ?? faixa.IdMusica;
        const nomeMusica = faixa.nomeMusica ?? faixa.NomeMusica ?? '';
        const jaAdicionada = Boolean(faixa.jaAdicionada ?? faixa.JaAdicionada);

        const item = criarEl('div', 'item-faixa');
        item.dataset.musicaId = String(idMusica);

        const img = criarEl('img', 'capa-faixa');
        img.src = faixa.capaUrl ?? faixa.CapaUrl ?? '/imgs/musicas/californication.png';
        img.alt = `Capa ${nomeMusica}`;

        const info = criarEl('div', 'info-faixa');
        info.append(
            criarEl('span', 'nome-faixa', nomeMusica),
            criarEl('span', 'artista-faixa', faixa.nomeArtista ?? faixa.NomeArtista ?? '')
        );

        const botao = criarEl('button', `btn-adicionar-faixa${jaAdicionada ? ' adicionada' : ''}`);
        botao.type = 'button';
        botao.dataset.musicaId = String(idMusica);
        botao.disabled = jaAdicionada;
        const icone = criarEl('i', `fa-solid ${jaAdicionada ? 'fa-check' : 'fa-plus'}`);
        icone.setAttribute('aria-hidden', 'true');
        botao.append(icone, criarEl('span', '', jaAdicionada ? 'Adicionada' : 'Adicionar'));

        const acoes = criarEl('div', 'acoes-faixa');
        acoes.append(botao, criarEl('span', 'duracao-faixa', faixa.duracaoFormatada ?? faixa.DuracaoFormatada ?? '--:--'));

        item.append(img, info, acoes);
        return item;
    }

    async function carregarMusicas(termo = '') {
        if (!playlistAtualId || !listaFaixas || !estadoVazioFaixas) return;
        exibirFeedbackFaixa('');
        try {
            const url = `/Playlists/BuscarMusicas?termo=${encodeURIComponent(termo)}&idPlaylist=${encodeURIComponent(playlistAtualId)}`;
            const res = await fetch(url, { headers: { Accept: 'application/json' } });
            if (!res.ok) throw new Error();
            const faixas = await res.json();
            listaFaixas.replaceChildren(...(Array.isArray(faixas) ? faixas.map(criarItemFaixa) : []));
            const vazia = listaFaixas.children.length === 0;
            listaFaixas.hidden = vazia;
            estadoVazioFaixas.hidden = !vazia;
        } catch {
            exibirFeedbackFaixa('Não foi possível carregar as músicas no momento.');
        }
    }

    function abrirModalFaixa(idPlaylist, nomePlaylist) {
        if (!modalFaixa || !idPlaylist) return;
        playlistAtualId = idPlaylist;
        if (nomePlaylistFaixa) nomePlaylistFaixa.textContent = nomePlaylist || 'Playlist selecionada';
        if (inputBuscaFaixa) inputBuscaFaixa.value = '';
        modalFaixa.hidden = false;
        carregarMusicas('');
        inputBuscaFaixa?.focus();
    }

    registrarModal(
        modalFaixa,
        [document.getElementById('btn-fechar-modal-faixa'), document.getElementById('btn-concluir-modal-faixa')],
        () => { playlistAtualId = null; exibirFeedbackFaixa(''); }
    );

    document.querySelectorAll('.btn-card-adicionar-faixa').forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation();
            abrirModalFaixa(btn.dataset.playlistId, btn.dataset.playlistNome);
        });
    });

    document.querySelectorAll('.card-sua-playlist').forEach(card => {
        card.addEventListener('click', () => abrirModalFaixa(card.dataset.playlistId, card.dataset.playlistNome));
    });

    inputBuscaFaixa?.addEventListener('input', () => {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => carregarMusicas(inputBuscaFaixa.value.trim()), 300);
    });

    listaFaixas?.addEventListener('click', async (e) => {
        const item = e.target.closest('.item-faixa');
        const botao = item?.querySelector('.btn-adicionar-faixa');
        if (!botao || botao.disabled || botao.classList.contains('adicionada') || !playlistAtualId) return;

        const idMusica = Number(botao.dataset.musicaId || item.dataset.musicaId);
        const texto = botao.querySelector('span');
        const icone = botao.querySelector('i');
        botao.disabled = true;
        if (texto) texto.textContent = 'Adicionando...';
        exibirFeedbackFaixa('');

        try {
            const res = await fetch('/Busca/AdicionarMusicaPlaylist', {
                method: 'POST',
                credentials: 'same-origin',
                headers: {
                    'Content-Type': 'application/json; charset=UTF-8',
                    'Accept': 'application/json'
                },
                body: JSON.stringify({
                    idPlaylist: Number(playlistAtualId),
                    idMusica
                })
            });
            const dados = await res.json().catch(() => ({}));
            if (!res.ok || !dados.sucesso) {
                throw new Error(dados.mensagem || `Erro HTTP ${res.status} ao adicionar faixa.`);
            }

            botao.classList.add('adicionada');
            if (icone) icone.className = 'fa-solid fa-check';
            if (texto) texto.textContent = 'Adicionada';
        } catch (erro) {
            botao.disabled = false;
            if (texto) texto.textContent = 'Adicionar';
            exibirFeedbackFaixa(erro.message || 'Não foi possível adicionar a faixa.');
        }
    });

    // Abertura automatica pos-PRG
    const autoId = modalFaixa?.dataset.autoOpenPlaylistId;
    if (autoId && Number(autoId) > 0) {
        abrirModalFaixa(autoId, modalFaixa.dataset.autoOpenPlaylistNome);
    }

    // 4. Modal 3: Excluir playlist
    const modalExcluir = document.getElementById('modal-excluir-playlist');
    const formExcluir = document.getElementById('form-excluir-playlist');
    const inputExcluirId = document.getElementById('input-excluir-playlist-id');
    const nomeExcluir = document.getElementById('modal-excluir-playlist-nome');
    const btnConfirmarExcluir = document.getElementById('btn-confirmar-excluir-playlist');

    registrarModal(
        modalExcluir,
        [document.getElementById('btn-fechar-modal-excluir'), document.getElementById('btn-cancelar-excluir-playlist')],
        () => {
            if (btnConfirmarExcluir) {
                btnConfirmarExcluir.disabled = false;
                btnConfirmarExcluir.textContent = 'Excluir';
            }
        }
    );

    document.querySelectorAll('.btn-card-excluir-playlist').forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation();
            if (!modalExcluir || !inputExcluirId) return;
            inputExcluirId.value = btn.dataset.playlistId || '';
            if (nomeExcluir) nomeExcluir.textContent = btn.dataset.playlistNome || '';
            modalExcluir.hidden = false;
        });
    });

    bloquearEnvio(formExcluir, btnConfirmarExcluir, 'Excluindo...');
});