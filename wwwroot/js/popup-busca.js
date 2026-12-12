document.addEventListener("DOMContentLoaded", () => {
    const overlay = document.getElementById("popup-busca-overlay");
    const modalEl = document.getElementById("popup-busca-modal");
    const labelTopoEl = document.getElementById("popup-busca-label-topo");
    const btnFechar = document.getElementById("popup-busca-fechar");
    const popupInput = document.getElementById("popup-busca-input");
    const btnLimpar = document.getElementById("popup-busca-limpar");
    const chipsFiltro = document.querySelectorAll(".popup-chip-filtro");
    const btnLimparFiltros = document.getElementById("popup-limpar-filtros");
    const resultadosEl = document.getElementById("popup-busca-resultados");
    const loadingEl = document.getElementById("popup-busca-loading");
    const toastEl = document.getElementById("popup-busca-toast");

    const pickerEl = document.getElementById("popup-playlist-picker");
    const pickerListaEl = document.getElementById("picker-lista");
    const pickerFecharBtn = document.getElementById("picker-fechar");

    const headerForm = document.getElementById("busca");
    const headerInput = document.getElementById("busca-input");

    if (!overlay || !modalEl || !popupInput || !resultadosEl) return;

    const estaDeslogado = document.body.dataset.autenticado === "false";
    const cadastroUrl = document.body.dataset.cadastroUrl || "/Cadastro/Index";

    const filtrosSelecionados = new Set();
    let modoAtual = "simples";
    let playlistAlvoId = null;
    let debounceTimer = null;
    let ultimoPayload = {
        buscarTudo: true,
        autenticado: false,
        musicas: [],
        playlists: [],
        artistas: [],
        minhasPlaylists: []
    };

    window.abrirPopupBusca = (opcoes = {}) => {
        if (estaDeslogado) {
            window.location.href = cadastroUrl;
            return;
        }

        const config = typeof opcoes === "string" ? { termo: opcoes } : (opcoes || {});
        const naPaginaPlaylists = window.location.pathname.toLowerCase().includes("/playlists");

        modoAtual = config.modo || (naPaginaPlaylists ? "playlist" : "simples");
        playlistAlvoId = config.playlistId || null;

        modalEl.classList.remove("modo-simples", "modo-playlist");
        modalEl.classList.add(modoAtual === "playlist" ? "modo-playlist" : "modo-simples");

        if (labelTopoEl) {
            labelTopoEl.hidden = modoAtual !== "playlist";
        }

        overlay.hidden = false;
        overlay.setAttribute("aria-hidden", "false");
        document.body.style.overflow = "hidden";

        requestAnimationFrame(() => {
            overlay.classList.add("aberto");
            popupInput.focus();
        });

        if (config.termo !== undefined && config.termo !== null && config.termo !== popupInput.value) {
            popupInput.value = config.termo;
        }

        sincronizarEstadoChips();
        atualizarBotaoLimpar();
        executarBusca();
    };

    function fecharPopupBusca() {
        fecharPicker();
        overlay.classList.remove("aberto");
        overlay.setAttribute("aria-hidden", "true");
        document.body.style.overflow = "";

        setTimeout(() => {
            if (!overlay.classList.contains("aberto")) {
                overlay.hidden = true;
            }
        }, 220);
    }

    if (headerForm && !estaDeslogado) {
        headerForm.addEventListener("submit", (e) => {
            e.preventDefault();
            window.abrirPopupBusca({
                termo: headerInput ? headerInput.value : "",
                modo: "simples"
            });
        });
    }

    document.addEventListener("click", (e) => {
        const gatilhoPlaylist = e.target.closest("[data-abrir-busca-playlist]");
        if (gatilhoPlaylist) {
            e.preventDefault();
            if (estaDeslogado) {
                window.location.href = cadastroUrl;
                return;
            }

            const pid = gatilhoPlaylist.dataset.playlistId
                ? Number(gatilhoPlaylist.dataset.playlistId)
                : null;

            window.abrirPopupBusca({
                termo: "",
                modo: "playlist",
                playlistId: pid
            });
        }
    });

    document.addEventListener("keydown", (e) => {
        if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "k") {
            e.preventDefault();
            if (estaDeslogado) {
                window.location.href = cadastroUrl;
                return;
            }
            if (overlay.hidden) {
                window.abrirPopupBusca({
                    termo: headerInput ? headerInput.value : ""
                });
            } else {
                fecharPopupBusca();
            }
        } else if (e.key === "Escape" && !overlay.hidden) {
            if (!pickerEl.hidden) {
                fecharPicker();
            } else {
                fecharPopupBusca();
            }
        }
    });

    if (btnFechar) btnFechar.addEventListener("click", fecharPopupBusca);

    overlay.addEventListener("click", (e) => {
        if (e.target === overlay) {
            fecharPopupBusca();
        }
    });

    popupInput.addEventListener("input", () => {
        if (headerInput) headerInput.value = popupInput.value;
        atualizarBotaoLimpar();

        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            executarBusca();
        }, 200);
    });

    if (btnLimpar) {
        btnLimpar.addEventListener("click", () => {
            popupInput.value = "";
            if (headerInput) headerInput.value = "";
            atualizarBotaoLimpar();
            popupInput.focus();
            executarBusca();
        });
    }

    function atualizarBotaoLimpar() {
        if (!btnLimpar) return;
        btnLimpar.hidden = popupInput.value.trim().length === 0;
    }

    function sincronizarEstadoChips() {
        const semFiltrosEspecificos = filtrosSelecionados.size === 0;

        chipsFiltro.forEach((chip) => {
            const filtro = chip.dataset.filtro;
            const ativo = filtro === "todos"
                ? semFiltrosEspecificos
                : filtrosSelecionados.has(filtro);

            chip.classList.toggle("selecionado", ativo);
            chip.setAttribute("aria-pressed", ativo ? "true" : "false");
        });

        if (btnLimparFiltros) {
            btnLimparFiltros.hidden = semFiltrosEspecificos;
        }
    }

    chipsFiltro.forEach((chip) => {
        chip.addEventListener("click", () => {
            fecharPicker();
            const filtro = chip.dataset.filtro;
            if (!filtro) return;

            if (filtro === "todos") {
                filtrosSelecionados.clear();
            } else if (filtrosSelecionados.has(filtro)) {
                filtrosSelecionados.delete(filtro);
            } else {
                filtrosSelecionados.add(filtro);
            }

            sincronizarEstadoChips();
            executarBusca();
        });
    });

    if (btnLimparFiltros) {
        btnLimparFiltros.addEventListener("click", () => {
            filtrosSelecionados.clear();
            sincronizarEstadoChips();
            executarBusca();
        });
    }

    async function executarBusca() {
        const q = popupInput.value.trim();
        loadingEl.hidden = false;

        try {
            const tiposParam = Array.from(filtrosSelecionados).join(",");
            const url = `/Busca/Pesquisar?q=${encodeURIComponent(q)}&tipos=${encodeURIComponent(tiposParam)}`;
            const resp = await fetch(url);
            const dados = await resp.json();

            if (!resp.ok) {
                throw new Error(dados.erro || "Erro ao consultar busca.");
            }

            ultimoPayload = dados;
            renderizarResultados(q, ultimoPayload);
        } catch (err) {
            resultadosEl.innerHTML = criarHtmlEstadoInicial(
                "Não foi possível carregar os resultados",
                err && err.message ? err.message : "Verifique a conexão com o banco de dados e tente novamente."
            );
        } finally {
            loadingEl.hidden = true;
        }
    }

    function renderizarResultados(termo, dados) {
        const { musicas, playlists, artistas } = dados;
        const total = musicas.length + playlists.length + artistas.length;
        const mostrarBadgeCategoria = filtrosSelecionados.size !== 1;

        if (total === 0) {
            if (!termo && filtrosSelecionados.size === 0) {
                resultadosEl.innerHTML = criarHtmlEstadoInicial(
                    "Busque por suas músicas",
                    "Digite o nome de uma música, playlist ou artista para começar."
                );
            } else {
                resultadosEl.innerHTML = criarHtmlEstadoInicial(
                    "Nenhum resultado encontrado",
                    termo
                        ? `Não encontramos nada para "${termo}" com os filtros atuais.`
                        : "Ainda não há itens cadastrados para o filtro selecionado."
                );
            }
            return;
        }

        let html = "";

        if (musicas.length > 0) {
            html += `
                <div class="popup-secao-header">
                    <span class="popup-secao-sublinhada">${termo ? "Músicas" : "Recentes"}</span>
                </div>`;
            html += musicas.map((m) => criarHtmlMusica(m, mostrarBadgeCategoria)).join("");
        }

        if (playlists.length > 0) {
            html += `
                <div class="popup-secao-header">
                    <span class="popup-secao-sublinhada">Playlists</span>
                </div>`;
            html += playlists.map((p) => criarHtmlPlaylist(p, mostrarBadgeCategoria)).join("");
        }

        if (artistas.length > 0) {
            html += `
                <div class="popup-secao-header">
                    <span class="popup-secao-sublinhada">Artistas</span>
                </div>`;
            html += artistas.map((a) => criarHtmlArtista(a, mostrarBadgeCategoria)).join("");
        }

        resultadosEl.innerHTML = html;
    }

    function criarHtmlEstadoInicial(titulo, subtitulo) {
        return `
            <div class="popup-estado-inicial">
                <i class="fa-solid fa-magnifying-glass popup-estado-inicial-icone" aria-hidden="true"></i>
                <h4>${escaparHtml(titulo)}</h4>
                <p>${escaparHtml(subtitulo)}</p>
            </div>`;
    }

    function criarHtmlMusica(m, mostrarBadge = false) {
        const badge = mostrarBadge ? `<span class="popup-item-badge">Música</span>` : "";
        return `
            <div class="popup-item" data-url="${escaparAttr(m.url)}">
                <div class="popup-item-esquerda">
                    <img src="${escaparAttr(m.capa)}" alt="${escaparAttr(m.titulo)}" class="popup-item-capa" />
                    <div class="popup-item-info">
                        <div class="popup-item-titulo-row">
                            <span class="popup-item-titulo">${escaparHtml(m.titulo)}</span>
                            ${badge}
                        </div>
                        <span class="popup-item-subtitulo">${escaparHtml(m.subtitulo)}</span>
                    </div>
                </div>
                <div class="popup-item-direita">
                    <button type="button"
                            class="popup-acao-btn js-add-playlist"
                            data-musica-id="${m.id}"
                            title="Adicionar à playlist"
                            aria-label="Adicionar à playlist">
                        <i class="fa-solid fa-circle-plus"></i>
                    </button>
                    <button type="button"
                            class="popup-acao-btn js-ver-detalhes"
                            data-url="${escaparAttr(m.url)}"
                            title="Ver e avaliar música"
                            aria-label="Ver e avaliar música">
                        <i class="fa-solid fa-ellipsis-vertical"></i>
                    </button>
                    <span class="popup-item-duracao">${escaparHtml(m.duracao)}</span>
                </div>
            </div>`;
    }

    function criarHtmlPlaylist(p, mostrarBadge = false) {
        const badge = mostrarBadge ? `<span class="popup-item-badge">Playlist</span>` : "";
        return `
            <div class="popup-item" data-url="${escaparAttr(p.url)}">
                <div class="popup-item-esquerda">
                    <img src="${escaparAttr(p.capa)}" alt="${escaparAttr(p.titulo)}" class="popup-item-capa" />
                    <div class="popup-item-info">
                        <div class="popup-item-titulo-row">
                            <span class="popup-item-titulo">${escaparHtml(p.titulo)}</span>
                            ${badge}
                        </div>
                        <span class="popup-item-subtitulo">${escaparHtml(p.subtitulo)}</span>
                    </div>
                </div>
                <div class="popup-item-direita">
                    <button type="button"
                            class="popup-acao-btn js-ver-detalhes"
                            data-url="${escaparAttr(p.url)}"
                            title="Abrir playlist"
                            aria-label="Abrir playlist">
                        <i class="fa-solid fa-ellipsis-vertical"></i>
                    </button>
                    <span class="popup-item-duracao">${escaparHtml(p.infoDireita)}</span>
                </div>
            </div>`;
    }

    function criarHtmlArtista(a, mostrarBadge = false) {
        const badge = mostrarBadge ? `<span class="popup-item-badge">Artista</span>` : "";
        return `
            <div class="popup-item js-abrir-artista" data-artista-id="${a.id}">
                <div class="popup-item-esquerda">
                    <img src="${escaparAttr(a.capa)}" alt="${escaparAttr(a.titulo)}" class="popup-item-capa circular" />
                    <div class="popup-item-info">
                        <div class="popup-item-titulo-row">
                            <span class="popup-item-titulo">${escaparHtml(a.titulo)}</span>
                            ${badge}
                        </div>
                        <span class="popup-item-subtitulo">${escaparHtml(a.subtitulo)}</span>
                    </div>
                </div>
                <div class="popup-item-direita">
                    <span class="popup-item-duracao">${escaparHtml(a.infoDireita)}</span>
                </div>
            </div>`;
    }

    resultadosEl.addEventListener("click", async (e) => {
        const btnAdd = e.target.closest(".js-add-playlist");
        if (btnAdd) {
            e.stopPropagation();
            const idMusica = Number(btnAdd.dataset.musicaId);

            if (playlistAlvoId) {
                await salvarMusicaNaPlaylist(playlistAlvoId, idMusica);
            } else {
                abrirPickerPlaylist(btnAdd, idMusica);
            }
            return;
        }

        const btnDetalhes = e.target.closest(".js-ver-detalhes");
        if (btnDetalhes && btnDetalhes.dataset.url) {
            e.stopPropagation();
            window.location.href = btnDetalhes.dataset.url;
            return;
        }

        const btnVoltar = e.target.closest("#js-voltar-busca");
        if (btnVoltar) {
            e.stopPropagation();
            executarBusca();
            return;
        }

        const itemArtista = e.target.closest(".js-abrir-artista");
        if (itemArtista) {
            const idArtista = Number(itemArtista.dataset.artistaId);
            await abrirDetalhesArtista(idArtista);
            return;
        }

        const itemLink = e.target.closest(".popup-item[data-url]");
        if (itemLink && itemLink.dataset.url) {
            window.location.href = itemLink.dataset.url;
        }
    });

    async function abrirDetalhesArtista(idArtista) {
        fecharPicker();
        loadingEl.hidden = false;

        try {
            const resp = await fetch(`/Busca/Artista/${idArtista}`);
            if (!resp.ok) throw new Error();

            const artista = await resp.json();
            const listaMusicas = artista.musicas && artista.musicas.length > 0
                ? artista.musicas.map((m) => criarHtmlMusica(m, false)).join("")
                : criarHtmlEstadoInicial("Sem músicas cadastradas", "Este artista ainda não possui faixas.");

            resultadosEl.innerHTML = `
                <div class="popup-artista-header">
                    <div class="popup-artista-perfil">
                        <img src="${escaparAttr(artista.capa)}" alt="${escaparAttr(artista.nome)}" />
                        <div>
                            <span>ARTISTA</span>
                            <h4>${escaparHtml(artista.nome)}</h4>
                        </div>
                    </div>
                    <button type="button" class="popup-btn-voltar" id="js-voltar-busca">
                        <i class="fa-solid fa-arrow-left"></i> Voltar
                    </button>
                </div>
                ${listaMusicas}
            `;
        } catch {
            mostrarToast("Não foi possível carregar as músicas deste artista.");
        } finally {
            loadingEl.hidden = true;
        }
    }

    function abrirPickerPlaylist(botaoAncora, idMusica) {
        if (!ultimoPayload.autenticado) {
            pickerListaEl.innerHTML = `
                <div class="picker-aviso">
                    <a href="/Login/Index">Entre na sua conta</a> para salvar músicas nas suas playlists.
                </div>`;
        } else if (!ultimoPayload.minhasPlaylists || ultimoPayload.minhasPlaylists.length === 0) {
            pickerListaEl.innerHTML = `
                <div class="picker-aviso">
                    Você ainda não criou nenhuma playlist. <a href="/Playlists/Index">Criar playlist</a>
                </div>`;
        } else {
            pickerListaEl.innerHTML = ultimoPayload.minhasPlaylists
                .map((pl) => `
                    <button type="button" class="picker-opcao" data-playlist-id="${pl.id}" data-musica-id="${idMusica}">
                        <i class="fa-solid fa-music" style="margin-right: 6px; color: var(--cinza-detalhes);"></i>
                        ${escaparHtml(pl.nome)}
                    </button>`)
                .join("");
        }

        const rect = botaoAncora.getBoundingClientRect();
        pickerEl.hidden = false;
        const left = Math.min(window.innerWidth - 260, Math.max(12, rect.left - 190));
        const top = Math.min(window.innerHeight - 230, rect.bottom + 8);
        pickerEl.style.left = `${left}px`;
        pickerEl.style.top = `${top}px`;
    }

    function fecharPicker() {
        if (pickerEl) pickerEl.hidden = true;
    }

    if (pickerFecharBtn) {
        pickerFecharBtn.addEventListener("click", fecharPicker);
    }

    if (pickerListaEl) {
        pickerListaEl.addEventListener("click", async (e) => {
            const opcao = e.target.closest(".picker-opcao");
            if (!opcao) return;

            const idPlaylist = Number(opcao.dataset.playlistId);
            const idMusica = Number(opcao.dataset.musicaId);
            fecharPicker();

            await salvarMusicaNaPlaylist(idPlaylist, idMusica);
        });
    }

    async function salvarMusicaNaPlaylist(idPlaylist, idMusica) {
        try {
            const resp = await fetch("/Busca/AdicionarMusicaPlaylist", {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ idPlaylist, idMusica })
            });

            const dados = await resp.json();
            mostrarToast(dados.mensagem || "Operação concluída.");
        } catch {
            mostrarToast("Erro ao adicionar música na playlist.");
        }
    }

    document.addEventListener("click", (e) => {
        if (!pickerEl.hidden && !pickerEl.contains(e.target) && !e.target.closest(".js-add-playlist")) {
            fecharPicker();
        }
    });

    function mostrarToast(texto) {
        if (!toastEl) return;
        toastEl.textContent = texto;
        toastEl.hidden = false;
        clearTimeout(toastEl._timer);
        toastEl._timer = setTimeout(() => {
            toastEl.hidden = true;
        }, 3200);
    }

    function escaparHtml(str) {
        return String(str ?? "")
            .replace(/&/g, "\u0026amp;")
            .replace(/</g, "\u0026lt;")
            .replace(/>/g, "\u0026gt;")
            .replace(/"/g, "\u0026quot;");
    }

    function escaparAttr(str) {
        return escaparHtml(str).replace(/'/g, "\u0026#39;");
    }

    sincronizarEstadoChips();

    const params = new URLSearchParams(window.location.search);
    const buscaInicial = params.get("busca");
    if (buscaInicial && !estaDeslogado) {
        window.abrirPopupBusca({ termo: buscaInicial, modo: "simples" });
    }
});
