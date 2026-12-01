const API_URL = "http://localhost:5062/api";

function mostrarAlerta(mensagem, tipo = "danger") {
    const alerta = document.getElementById("alerta");
    alerta.className = `alert alert-${tipo} shadow-sm`;
    alerta.textContent = mensagem;
    alerta.classList.remove("d-none");
    setTimeout(() => alerta.classList.add("d-none"), 4000);
}

function atualizarInterface() {
    const token = localStorage.getItem("token");
    const nome = localStorage.getItem("nome");
    const role = localStorage.getItem("role");

    if (token) {
        document.getElementById("login-section").classList.add("d-none");
        document.getElementById("app-section").classList.remove("d-none");
        document.getElementById("user-info").classList.remove("d-none");
        document.getElementById("user-badge").textContent = `${nome} (${role})`;
        carregarProdutos();
    } else {
        document.getElementById("login-section").classList.remove("d-none");
        document.getElementById("app-section").classList.add("d-none");
        document.getElementById("user-info").classList.add("d-none");
    }
}

document.getElementById("form-login").addEventListener("submit", async (e) => {
    e.preventDefault();
    const email = document.getElementById("login-email").value;
    const senha = document.getElementById("login-senha").value;

    try {
        const res = await fetch(`${API_URL}/Auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email, senha })
        });

        if (!res.ok) {
            mostrarAlerta("Credenciais inválidas.");
            return;
        }

        const data = await res.json();
        localStorage.setItem("token", data.token);
        localStorage.setItem("nome", data.nome);
        localStorage.setItem("role", data.role);
        mostrarAlerta("Login realizado com sucesso!", "success");
        atualizarInterface();
    } catch {
        mostrarAlerta("Erro de conexão com a API. Verifique se o servidor está rodando na porta 5062.");
    }
});

function logout() {
    localStorage.clear();
    resetarForm();
    atualizarInterface();
}

async function carregarProdutos() {
    const token = localStorage.getItem("token");
    try {
        const res = await fetch(`${API_URL}/Produtos`, {
            headers: { "Authorization": `Bearer ${token}` }
        });

        if (res.status === 401) {
            logout();
            return;
        }

        const produtos = await res.json();
        const tbody = document.getElementById("tabela-produtos");
        tbody.innerHTML = "";

        if (produtos.length === 0) {
            tbody.innerHTML = `<tr><td colspan="6" class="text-center text-muted py-3">Nenhum produto cadastrado.</td></tr>`;
            return;
        }

        produtos.forEach(p => {
            tbody.innerHTML += `
                <tr>
                    <td>${p.id}</td>
                    <td class="fw-semibold">${p.nome}</td>
                    <td>${p.descricao || "-"}</td>
                    <td>R$ ${p.preco.toFixed(2)}</td>
                    <td>${p.estoque}</td>
                    <td class="text-end">
                        <button class="btn btn-sm btn-warning me-1" onclick='editarProduto(${JSON.stringify(p)})'>Editar</button>
                        <button class="btn btn-sm btn-danger" onclick="excluirProduto(${p.id})">Excluir</button>
                    </td>
                </tr>
            `;
        });
    } catch {
        mostrarAlerta("Erro ao carregar lista de produtos.");
    }
}

document.getElementById("form-produto").addEventListener("submit", async (e) => {
    e.preventDefault();
    const token = localStorage.getItem("token");
    const id = document.getElementById("produto-id").value;
    const payload = {
        nome: document.getElementById("prod-nome").value,
        descricao: document.getElementById("prod-descricao").value,
        preco: parseFloat(document.getElementById("prod-preco").value),
        estoque: parseInt(document.getElementById("prod-estoque").value)
    };

    const url = id ? `${API_URL}/Produtos/${id}` : `${API_URL}/Produtos`;
    const method = id ? "PUT" : "POST";

    try {
        const res = await fetch(url, {
            method,
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${token}`
            },
            body: JSON.stringify(payload)
        });

        if (res.ok) {
            mostrarAlerta(id ? "Produto atualizado com sucesso!" : "Produto cadastrado com sucesso!", "success");
            resetarForm();
            carregarProdutos();
        } else {
            mostrarAlerta("Erro ao salvar produto. Verifique os dados informados.");
        }
    } catch {
        mostrarAlerta("Erro de comunicação com o servidor.");
    }
});

function editarProduto(p) {
    document.getElementById("produto-id").value = p.id;
    document.getElementById("prod-nome").value = p.nome;
    document.getElementById("prod-descricao").value = p.descricao || "";
    document.getElementById("prod-preco").value = p.preco;
    document.getElementById("prod-estoque").value = p.estoque;
    document.getElementById("form-titulo").textContent = `Editando Produto #${p.id}`;
    document.getElementById("btn-salvar").textContent = "Atualizar Produto";
    document.getElementById("btn-cancelar").classList.remove("d-none");
}

function resetarForm() {
    document.getElementById("form-produto").reset();
    document.getElementById("produto-id").value = "";
    document.getElementById("form-titulo").textContent = "Cadastrar Novo Produto";
    document.getElementById("btn-salvar").textContent = "Salvar Produto";
    document.getElementById("btn-cancelar").classList.add("d-none");
}

async function excluirProduto(id) {
    if (!confirm("Deseja realmente excluir este produto?")) return;
    const token = localStorage.getItem("token");

    try {
        const res = await fetch(`${API_URL}/Produtos/${id}`, {
            method: "DELETE",
            headers: { "Authorization": `Bearer ${token}` }
        });

        if (res.status === 403) {
            mostrarAlerta("Acesso negado (403): apenas administradores podem excluir produtos.");
        } else if (res.ok) {
            mostrarAlerta("Produto excluído com sucesso!", "success");
            carregarProdutos();
        } else {
            mostrarAlerta("Erro ao excluir produto.");
        }
    } catch {
        mostrarAlerta("Erro de comunicação com o servidor.");
    }
}

atualizarInterface();