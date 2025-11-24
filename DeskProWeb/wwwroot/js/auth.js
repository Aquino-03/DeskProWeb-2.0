// auth.js - simulação de autenticação usando localStorage
// chaves:
//  - deskpro_users : array [{name, empresa, email, password}]
//  - deskpro_currentUser : {name, empresa, email}

const DeskProAuth = (function () {

  const USERS_KEY = 'deskpro_users';
  const CUR_KEY = 'deskpro_currentUser';

  // Carrega usuários do localStorage
  function _loadUsers() {
    try {
      return JSON.parse(localStorage.getItem(USERS_KEY) || '[]');
    } catch (e) {
      return [];
    }
  }

  // Salva usuários no localStorage
  function _saveUsers(users) {
    localStorage.setItem(USERS_KEY, JSON.stringify(users));
  }

  // Registro de usuário
    async function register(dados) { // dados = { name, empresa, email, password }

        try {
            const response = await fetch('/Acesso/Registrar', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(dados)
            });

            const result = await response.json();
            return result; // Retorna { success: true/false, message: "..." }

        } catch (error) {
            console.error("Erro no registro:", error);
            return { success: false, message: "Erro de conexão." };
        }
    }

    // Login conectado ao Banco de Dados
    async function login(email, password) {
        try {
            // Envia os dados para o Controller C#
            const response = await fetch('/Acesso/ValidarLogin', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                // IMPORTANTE: Os nomes 'Email' e 'Senha' devem ser iguais ao LoginModel do C#
                body: JSON.stringify({ Email: email, Senha: password })
            });

            const data = await response.json();

            if (data.success) {
                // Se o banco confirmou, salvamos o usuário na sessão do navegador
                // para que o main.js consiga exibir o nome dele no topo.
                localStorage.setItem(CUR_KEY, JSON.stringify(data.user));
                return { success: true };
            } else {
                return { success: false, message: data.message };
            }

        } catch (error) {
            console.error("Erro no login:", error);
            return { success: false, message: "Erro de conexão com o servidor." };
        }
    }

  // Logout
  function logout() {
    localStorage.removeItem(CUR_KEY);
  }

  // Usuário atual
  function getCurrentUser() {
    try {
      return JSON.parse(localStorage.getItem(CUR_KEY) || 'null');
    } catch (e) {
      return null;
    }
  }

  // Verifica login
  function isLogged() {
    return !!getCurrentUser();
  }

  return {
    register,
    login,
    logout,
    getCurrentUser,
    isLogged
  };

})();
