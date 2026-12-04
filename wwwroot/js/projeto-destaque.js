async function carregarProjetoAleatorio() {
    const tituloEl = document.getElementById("destaque-titulo");
    const descricaoEl = document.getElementById("destaque-descricao");
    const tecnologiaEl = document.getElementById("destaque-tecnologia");

    try {
        // Vai buscar a lista atual para escolher um ID existente
        const respostaLista = await fetch("/api/projetos");
        if (!respostaLista.ok) {
            tituloEl.textContent = "Não foi possível carregar o destaque.";
            return;
        }

        const projetos = await respostaLista.json();
        if (!Array.isArray(projetos) || projetos.length === 0) {
            tituloEl.textContent = "Sem projetos disponíveis para destaque.";
            descricaoEl.textContent = "";
            tecnologiaEl.textContent = "";
            return;
        }

        const indiceAleatorio = Math.floor(Math.random() * projetos.length);
        const idEscolhido = projetos[indiceAleatorio].id;

        // Faz o pedido HTTP ao endpoint "GET por id" com base no ID aleatório
        const respostaItem = await fetch(`/api/projetos/${idEscolhido}`);
        if (!respostaItem.ok) {
            tituloEl.textContent = "Projeto não encontrado.";
            return;
        }

        const projeto = await respostaItem.json();
        tituloEl.textContent = `${projeto.titulo} (#${projeto.id})`;
        descricaoEl.textContent = projeto.descricao;
        tecnologiaEl.textContent = projeto.tecnologia;
    } catch (erro) {
        tituloEl.textContent = "Erro ao comunicar com a API.";
    }
}

document.addEventListener("DOMContentLoaded", () => {
    const botao = document.getElementById("btn-novo-destaque");
    if (botao) {
        botao.addEventListener("click", carregarProjetoAleatorio);
    }
    carregarProjetoAleatorio();
});