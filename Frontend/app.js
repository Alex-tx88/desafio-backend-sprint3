const API_URL = "http://localhost:5062/api";

let token = localStorage.getItem("token") || "";
let userRole = localStorage.getItem("role") || "";
let userNome = localStorage.getItem("nome") || "";

document.addEventListener("DOMContentLoaded", () => {
    document.getElementById("formLogin").addEventListener("submit", realizarLogin);
    document.getElementById("formRegistro").addEventListener("submit", realizarRegistro);
    document.getElementById("formProduto").addEventListener("submit", salvarProduto);
    document.getElementById("btnCancelarEdicao").addEventListener("click", resetarFormulario);
    document.getElementById("btnAtualizarLista").addEventListener("click", carregarProdutos);
    document.getElementById("btnSair").addEventListener("click", logout);

    atualizarInterfaceAuth();
});

function mostrarAlerta(mensagem, tipo = "info") {
    const container = document.getElementById("alertaContainer");
    container.replaceChildren();

    const div = document.createElement("div");
    div.className = `alert alert-${tipo} alert-dismissible fade show`;
    div.setAttribute("role", "alert");
    div.textContent = mensagem;

    const btnClose = document.createElement("button");
    btnClose.type = "button";
    btnClose.className = "btn-close";
    btnClose.setAttribute("data-bs-dismiss", "alert");
    div.appendChild(btnClose);

    container.appendChild(div);
}

function extrairMensagemErro(data, fallback) {
    if (!data) return fallback;
    if (Array.isArray(data.erros) && data.erros.length > 0) {
        return `${data.mensagem || fallback} (${data.erros.join(" | ")})`;
    }
    return data.mensagem || fallback;
}

function atualizarInterfaceAuth() {
    const autenticado = Boolean(token);
    document.getElementById("authSection").classList.toggle("d-none", autenticado);
    document.getElementById("appSection").classList.toggle("d-none", !autenticado);
    document.getElementById("userInfo").classList.toggle("d-none", !autenticado);

    if (autenticado) {
        document.getElementById("userLabel").textContent = `${userNome} (${userRole})`;
        const ehAdmin = userRole === "Admin";
        document.getElementById("cardFormulario").classList.toggle("d-none", !ehAdmin);
        carregarProdutos();
    }
}

async function realizarLogin(e) {
    e.preventDefault();
    const email = document.getElementById("loginEmail").value;
    const senha = document.getElementById("loginSenha").value;

    try {
        const resp = await fetch(`${API_URL}/Auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email, senha })
        });
        const data = await resp.json().catch(() => null);

        if (!resp.ok) {
            mostrarAlerta(extrairMensagemErro(data, "Falha no login."), "danger");
            return;
        }

        salvarSessao(data);
        mostrarAlerta("Login realizado com sucesso!", "success");
    } catch {
        mostrarAlerta("Erro de conexão com a API.", "danger");
    }
}

async function realizarRegistro(e) {
    e.preventDefault();
    const nome = document.getElementById("regNome").value;
    const email = document.getElementById("regEmail").value;
    const senha = document.getElementById("regSenha").value;

    try {
        const resp = await fetch(`${API_URL}/Auth/registrar`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ nome, email, senha })
        });
        const data = await resp.json().catch(() => null);

        if (!resp.ok) {
            mostrarAlerta(extrairMensagemErro(data, "Erro ao cadastrar usuário."), "danger");
            return;
        }

        salvarSessao(data);
        document.getElementById("formRegistro").reset();
        mostrarAlerta("Conta criada e autenticada com sucesso!", "success");
    } catch {
        mostrarAlerta("Erro de conexão com a API.", "danger");
    }
}

function salvarSessao(data) {
    token = data.token;
    userRole = data.role;
    userNome = data.nome;
    localStorage.setItem("token", token);
    localStorage.setItem("role", userRole);
    localStorage.setItem("nome", userNome);
    atualizarInterfaceAuth();
}

function logout() {
    token = "";
    userRole = "";
    userNome = "";
    localStorage.removeItem("token");
    localStorage.removeItem("role");
    localStorage.removeItem("nome");
    resetarFormulario();
    atualizarInterfaceAuth();
}

async function carregarProdutos() {
    try {
        const resp = await fetch(`${API_URL}/Produtos`, {
            headers: { "Authorization": `Bearer ${token}` }
        });

        if (resp.status === 401) {
            logout();
            mostrarAlerta("Sessão expirada. Faça login novamente.", "warning");
            return;
        }

        const produtos = await resp.json();
        renderizarTabela(produtos);
    } catch {
        mostrarAlerta("Não foi possível carregar os produtos.", "danger");
    }
}

function renderizarTabela(produtos) {
    const tbody = document.getElementById("tabelaProdutos");
    tbody.replaceChildren();
    const ehAdmin = userRole === "Admin";

    if (!produtos || produtos.length === 0) {
        const tr = document.createElement("tr");
        const td = document.createElement("td");
        td.colSpan = 6;
        td.className = "text-center text-muted";
        td.textContent = "Nenhum produto cadastrado.";
        tr.appendChild(td);
        tbody.appendChild(tr);
        return;
    }

    produtos.forEach(p => {
        const tr = document.createElement("tr");

        const tdId = document.createElement("td");
        tdId.textContent = p.id;

        const tdNome = document.createElement("td");
        tdNome.textContent = p.nome;

        const tdDesc = document.createElement("td");
        tdDesc.textContent = p.descricao || "-";

        const tdPreco = document.createElement("td");
        tdPreco.textContent = Number(p.preco).toLocaleString("pt-BR", { style: "currency", currency: "BRL" });

        const tdEstoque = document.createElement("td");
        tdEstoque.textContent = p.estoque;

        const tdAcoes = document.createElement("td");
        if (ehAdmin) {
            const btnEditar = document.createElement("button");
            btnEditar.type = "button";
            btnEditar.className = "btn btn-warning btn-sm me-1";
            btnEditar.textContent = "Editar";
            btnEditar.addEventListener("click", () => preencherEdicao(p));

            const btnExcluir = document.createElement("button");
            btnExcluir.type = "button";
            btnExcluir.className = "btn btn-danger btn-sm";
            btnExcluir.textContent = "Excluir";
            btnExcluir.addEventListener("click", () => excluirProduto(p.id));

            tdAcoes.append(btnEditar, btnExcluir);
        } else {
            const span = document.createElement("span");
            span.className = "badge bg-secondary";
            span.textContent = "Somente leitura";
            tdAcoes.appendChild(span);
        }

        tr.append(tdId, tdNome, tdDesc, tdPreco, tdEstoque, tdAcoes);
        tbody.appendChild(tr);
    });
}

function preencherEdicao(produto) {
    document.getElementById("produtoId").value = produto.id;
    document.getElementById("nome").value = produto.nome;
    document.getElementById("descricao").value = produto.descricao || "";
    document.getElementById("preco").value = produto.preco;
    document.getElementById("estoque").value = produto.estoque;

    document.getElementById("formTitulo").textContent = `Editando Produto #${produto.id}`;
    document.getElementById("btnSalvar").textContent = "Atualizar Produto";
    document.getElementById("btnCancelarEdicao").classList.remove("d-none");
}

function resetarFormulario() {
    document.getElementById("formProduto").reset();
    document.getElementById("produtoId").value = "";
    document.getElementById("formTitulo").textContent = "Cadastrar Produto";
    document.getElementById("btnSalvar").textContent = "Salvar Produto";
    document.getElementById("btnCancelarEdicao").classList.add("d-none");
}

async function salvarProduto(e) {
    e.preventDefault();
    const id = document.getElementById("produtoId").value;
    const descValor = document.getElementById("descricao").value.trim();

    const payload = {
        nome: document.getElementById("nome").value.trim(),
        descricao: descValor === "" ? null : descValor,
        preco: parseFloat(document.getElementById("preco").value),
        estoque: parseInt(document.getElementById("estoque").value, 10)
    };

    const url = id ? `${API_URL}/Produtos/${id}` : `${API_URL}/Produtos`;
    const method = id ? "PUT" : "POST";

    try {
        const resp = await fetch(url, {
            method,
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(payload)
        });

        if (!resp.ok) {
            const data = await resp.json().catch(() => null);
            mostrarAlerta(extrairMensagemErro(data, "Erro ao salvar produto."), "danger");
            return;
        }

        resetarFormulario();
        carregarProdutos();
        mostrarAlerta(id ? "Produto atualizado com sucesso!" : "Produto cadastrado com sucesso!", "success");
    } catch {
        mostrarAlerta("Erro de comunicação com a API.", "danger");
    }
}

async function excluirProduto(id) {
    if (!confirm(`Deseja realmente excluir o produto #${id}?`)) return;

    try {
        const resp = await fetch(`${API_URL}/Produtos/${id}`, {
            method: "DELETE",
            headers: { "Authorization": `Bearer ${token}` }
        });

        if (!resp.ok) {
            const data = await resp.json().catch(() => null);
            mostrarAlerta(extrairMensagemErro(data, "Erro ao excluir produto."), "danger");
            return;
        }

        carregarProdutos();
        mostrarAlerta("Produto removido com sucesso!", "success");
    } catch {
        mostrarAlerta("Erro de comunicação com a API.", "danger");
    }
}