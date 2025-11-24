// auth_funcionario.js - autenticação dos funcionários DeskPro
// chaves:
//  - deskpro_staff : array [{name,email,password}]
//  - deskpro_currentStaff : {name,email}

const DeskProStaffAuth = (function(){
  const STAFF_KEY = 'deskpro_staff';
  const CUR_KEY = 'deskpro_currentStaff';

  // 🔹 Carrega lista de funcionários
  function _loadStaff(){
    try{
      return JSON.parse(localStorage.getItem(STAFF_KEY) || '[]');
    } catch(e){
      return [];
    }
  }

  // 🔹 Salva lista de funcionários
  function _saveStaff(arr){
    localStorage.setItem(STAFF_KEY, JSON.stringify(arr));
  }

  // 🔹 Registra novo funcionário
  function register({name, email, password}){
    if(!name || !email || !password)
      return { success:false, message:'Preencha todos os campos.' };
    const staff = _loadStaff();
    if(staff.find(u => u.email.toLowerCase() === email.toLowerCase())){
      return { success:false, message:'Já existe um funcionário com esse e-mail.' };
    }
    staff.push({ name, email: email.toLowerCase(), password });
    _saveStaff(staff);
    return { success:true, message:'Funcionário registrado com sucesso!' };
  }

  // 🔹 Login do funcionário
  function login(email, password){
    const staff = _loadStaff();
    const user = staff.find(
      s => s.email === (email || '').toLowerCase() && s.password === (password || '')
    );
    if(!user){
      return { success:false, message:'E-mail ou senha inválidos.' };
    }
    localStorage.setItem(CUR_KEY, JSON.stringify({ name: user.name, email: user.email }));
    return { success:true };
  }

  // 🔹 Logout do funcionário
  function logout(){
    localStorage.removeItem(CUR_KEY);
  }

  // 🔹 Obtém funcionário atual
  function getCurrentUser(){
    try{
      return JSON.parse(localStorage.getItem(CUR_KEY) || 'null');
    } catch(e){
      return null;
    }
  }

  // 🔹 Verifica se está logado
  function isLogged(){
    return !!getCurrentUser();
  }

  // 🔹 Atualiza dados do perfil (nome/senha)
  function updateProfile({ nome, senha }){
    const current = getCurrentUser();
    if(!current)
      return { success:false, message:'Não autenticado.' };

    const all = _loadStaff();
    const idx = all.findIndex(u => u.email === current.email);
    if(idx === -1)
      return { success:false, message:'Funcionário não encontrado.' };

    if(nome) all[idx].name = nome;
    if(senha) all[idx].password = senha;

    _saveStaff(all);
    localStorage.setItem(CUR_KEY, JSON.stringify(all[idx]));

    return { success:true, message:'Perfil atualizado com sucesso!' };
  }

  return {
    register,
    login,
    logout,
    getCurrentUser,
    isLogged,
    updateProfile
  };
})();
