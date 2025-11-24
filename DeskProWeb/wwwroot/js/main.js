// main.js - comportamentos globais: navbar/auth area, year
(function () {
    // atualiza ano nos footers
    const years = ['year', 'year2', 'year3', 'year4', 'year5'];
    years.forEach(id => {
        const el = document.getElementById(id);
        if (el) el.textContent = new Date().getFullYear();
    });

    // renderiza auth area (login/logout) em topo
    function renderAuthArea() {
        const container = document.getElementById('auth-area');
        if (!container) return;

        // Pega o usuário logado
        const user = DeskProAuth.getCurrentUser();

        if (user) {
            // Verifica se é chefe/técnico
            const isFuncionario = (user.tipo === 'Funcionario' || user.tipo === 'Admin');

            // Define o link do botão de ação
            const linkDestino = isFuncionario ? '/Funcionario/PainelFuncionario' : '/Chamado/AbrirChamado';
            const textoBotao = isFuncionario ? 'Painel Admin' : 'Abrir Chamado';

            // Define o link do Perfil (se for func vai para perfil func, se for cliente não faz nada ou vai pra home)
            const linkPerfil = isFuncionario ? '/Funcionario/PerfilFuncionario' : '#';

            // === AQUI ESTAVA O ERRO: Faltava o botão Logout e o link no nome ===
            container.innerHTML = `
                <div class="userbox">
                    <a href="${linkPerfil}" style="margin-right:10px;color:#fff;font-weight:600;text-decoration:none;" title="Ir para o Perfil">
                        ${isFuncionario ? '🔧 ' : ''}${user.name}
                    </a>
                    
                    <a href="${linkDestino}" class="btn small">${textoBotao}</a>
                    
                    <a id="logoutBtn" href="#" class="btn small" style="margin-left:8px;background:rgba(255,255,255,0.12)">Logout</a>
                </div>
            `;

            // Adiciona o evento de logout
            const btn = document.getElementById('logoutBtn');
            if (btn) {
                btn.addEventListener('click', function (e) {
                    e.preventDefault();
                    DeskProAuth.logout();
                    window.location.href = '/Acesso/Login';
                });
            }

        } else {
            // Se não estiver logado
            container.innerHTML = `<a href="/Acesso/Login" class="btn small">Login / Register</a>`;
        }
    }

    // espera DeskProAuth estar disponível
    if (window.DeskProAuth) {
        renderAuthArea();
    } else {
        document.addEventListener('DOMContentLoaded', renderAuthArea);
        window.addEventListener('load', renderAuthArea);
    }

    // 🔒 Protege o site contra acessos indevidos
    (function () {
        const path = window.location.pathname;
        const user = DeskProAuth.getCurrentUser();

        const isLogged = !!user;
        const isFuncionario = isLogged && (user.tipo === 'Funcionario' || user.tipo === 'Admin');

        // 1. Bloqueio para quem NÃO é funcionário (Clientes tentando acessar área técnica)
        if (isLogged && !isFuncionario) {
            if (path.includes('PainelFuncionario') ||
                path.includes('PerfilFuncionario') ||
                path.includes('LoginFuncionario')) {
                // Chuta o cliente de volta para a área dele
                window.location.href = '/Chamado/MeusChamados';
            }
        }

        // 2. Bloqueio para quem É funcionário (Técnico tentando acessar login de cliente ou cadastro)
        if (isLogged && isFuncionario) {
            if (path.includes('/Acesso/Login') ||
                path.includes('Register')) {
                // Manda o técnico pro painel dele
                window.location.href = '/Funcionario/PainelFuncionario';
            }
        }
    })();

})();