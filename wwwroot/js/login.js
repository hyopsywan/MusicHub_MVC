document.querySelectorAll("[data-senha]").forEach(botao => {
    botao.addEventListener("click", () => {
        const campo = document.getElementById(botao.dataset.senha);
        if (!campo) return;
        const mostrar = campo.type === "password";
        campo.type = mostrar ? "text" : "password";
        botao.setAttribute("aria-pressed", String(mostrar));
        botao.setAttribute("aria-label", mostrar ? "Ocultar senha" : "Mostrar senha");
        const icone = botao.querySelector("i");
        if (icone) icone.className = mostrar ? "fa-solid fa-eye-slash" : "fa-solid fa-eye";
    });
});
