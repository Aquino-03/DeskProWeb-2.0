// chamados.js - salva chamados no localStorage e lista por usuário ou todos
// chave: deskpro_tickets => array de tickets { id, userEmail, userName, title, description, priority, status, createdAt }

const Chamados = (function(){
  const KEY = 'deskpro_tickets';

  // 🔹 Lê os chamados do localStorage
  function _load(){
    try {
      return JSON.parse(localStorage.getItem(KEY) || '[]');
    } catch(e) {
      console.error("Erro ao carregar chamados:", e);
      return [];
    }
  }

  // 🔹 Salva os chamados no localStorage
  function _save(arr){
    localStorage.setItem(KEY, JSON.stringify(arr));
  }

  // 🔹 Cria um novo chamado
  function create({ title, description, priority, setor, tipoSolicitacao, anexo }){
    const user = DeskProAuth.getCurrentUser();
    if(!user) return { success:false, message:'Usuário não autenticado.' };
    if(!title || !description) return { success:false, message:'Preencha título e descrição.' };

    const all = _load();
    const ticket = {
      id: 't_' + Date.now(),
      userEmail: user.email,
      userName: user.name,
      title,
      description,
      priority,
      setor: setor || 'Não informado',
      tipoSolicitacao: tipoSolicitacao || 'Geral',
      anexo: anexo || null,
      status: 'Aberto',
      createdAt: Date.now()
    };
    all.unshift(ticket);
    _save(all);
    return { success:true, message:'Chamado criado com sucesso!' };
  }

  // 🔹 Retorna todos os chamados (usado no painel do funcionário)
  function getAll(){
    return _load();
  }

  // 🔹 Retorna chamados apenas do usuário logado (para “Meus Chamados”)
  function getForCurrentUser(){
    const user = DeskProAuth.getCurrentUser();
    if(!user) return [];
    return _load().filter(t => t.userEmail === user.email);
  }

  // 🔹 Atualiza o status de um chamado (usado no painel do funcionário)
  function updateStatus(id, newStatus){
    const all = _load();
    const idx = all.findIndex(t => t.id === id);
    if(idx === -1) return { success:false, message:'Chamado não encontrado.' };
    all[idx].status = newStatus;
    _save(all);
    return { success:true, message:'Status atualizado!' };
  }

  // 🔹 Exclui um chamado
  function remove(id){
    const all = _load().filter(t => t.id !== id);
    _save(all);
  }

  // 🔹 Exporte as funções
  return {
    create,
    getAll,
    getForCurrentUser,
    updateStatus,
    remove
  };
})();
