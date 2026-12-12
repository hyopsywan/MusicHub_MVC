document.addEventListener("DOMContentLoaded", () => {
    // --- 1. LÓGICA DA BUSCA RECOLHÍVEL NO CABEÇALHO ---
    const buscaContainer = document.getElementById("busca");
    const botaoBusca = document.getElementById("botao-busca");
    const buscaInput = document.getElementById("busca-input");

    const estaDeslogado =
        (buscaContainer && buscaContainer.dataset.deslogado === "true") ||
        document.body.dataset.autenticado === "false";
    const cadastroUrl =
        (buscaContainer && buscaContainer.dataset.cadastroUrl) ||
        document.body.dataset.cadastroUrl ||
        "/Cadastro/Index";

    function redirecionarParaCadastro(e) {
        if (e) e.preventDefault();
        window.location.href = cadastroUrl;
    }

    function abrirBarraCabecalho() {
        if (!buscaContainer || !botaoBusca || !buscaInput) return;
        buscaContainer.classList.add("aberta");
        botaoBusca.setAttribute("aria-expanded", "true");
        buscaInput.focus();
    }

    function fecharBarraCabecalho() {
        if (!buscaContainer || !botaoBusca) return;
        buscaContainer.classList.remove("aberta");
        botaoBusca.setAttribute("aria-expanded", "false");
    }

    window.fecharBarraCabecalho = fecharBarraCabecalho;

    if (botaoBusca && buscaContainer && buscaInput) {
        // Se o usuário estiver deslogado, qualquer clique para pesquisar manda para Cadastro
        if (estaDeslogado) {
            buscaContainer.addEventListener("click", redirecionarParaCadastro);
            buscaContainer.addEventListener("submit", redirecionarParaCadastro);
            botaoBusca.addEventListener("click", redirecionarParaCadastro);
            buscaInput.addEventListener("focus", redirecionarParaCadastro);
        } else {
            botaoBusca.addEventListener("click", (e) => {
                e.preventDefault();
                const estaAberta = buscaContainer.classList.contains("aberta");

                if (!estaAberta) {
                    abrirBarraCabecalho();
                } else if (typeof window.abrirPopupBusca === "function") {
                    window.abrirPopupBusca({
                        termo: buscaInput.value,
                        modo: "simples"
                    });
                }
            });

            // Ao digitar no campo aberto do cabeçalho, abre o pop-up simples automaticamente
            buscaInput.addEventListener("input", () => {
                if (typeof window.abrirPopupBusca === "function") {
                    window.abrirPopupBusca({
                        termo: buscaInput.value,
                        modo: "simples"
                    });
                }
            });

            // Fecha a barra recolhível ao clicar fora dela (quando o popup não está aberto)
            document.addEventListener("click", (e) => {
                const popupOverlay = document.getElementById("popup-busca-overlay");
                const popupAberto = popupOverlay && !popupOverlay.hidden;

                if (!popupAberto && !buscaContainer.contains(e.target) && buscaInput.value.trim() === "") {
                    fecharBarraCabecalho();
                }
            });
        }
    }

    // --- 2. LÓGICA DO POP-UP DE PERFIL ---
    const botaoPerfil = document.getElementById("botao-perfil");
    const menuPerfil = document.getElementById("menu-perfil");

    if (botaoPerfil && menuPerfil) {
        botaoPerfil.addEventListener("click", (e) => {
            e.stopPropagation();
            const estaAberto = menuPerfil.classList.contains("aberto");

            if (!estaAberto) {
                menuPerfil.hidden = false;
                requestAnimationFrame(() => {
                    menuPerfil.classList.add("aberto");
                });
                botaoPerfil.setAttribute("aria-expanded", "true");
            } else {
                fecharMenuPerfil();
            }
        });

        document.addEventListener("click", (e) => {
            if (!menuPerfil.contains(e.target) && !botaoPerfil.contains(e.target)) {
                if (menuPerfil.classList.contains("aberto")) {
                    fecharMenuPerfil();
                }
            }
        });
    }

    function fecharMenuPerfil() {
        menuPerfil.classList.remove("aberto");
        botaoPerfil.setAttribute("aria-expanded", "false");
        setTimeout(() => {
            if (!menuPerfil.classList.contains("aberto")) {
                menuPerfil.hidden = true;
            }
        }, 200);
    }
});
