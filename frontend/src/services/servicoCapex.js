const API_URL = 'http://localhost:5000/api/Capex';

export const criarProjeto = async (projeto) => {
  const response = await fetch(`${API_URL}/criar`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json'
    },
    body: JSON.stringify(projeto)
  });
  if (!response.ok) {
    throw new Error('Erro ao criar projeto');
  }
  return await response.json();
};

export const listarProjetos = async () => {
  const response = await fetch(`${API_URL}/listar`);
  if (!response.ok) {
    throw new Error('Erro ao listar projetos');
  }
  return await response.json();
};

export const atualizarFaseProjeto = async (projetoId, novaFase, valorInvestimento) => {
  const params = new URLSearchParams();
  params.append('novaFase', novaFase);
  if (valorInvestimento !== undefined) {
    params.append('valorInvestimento', valorInvestimento);
  }
  const response = await fetch(`${API_URL}/atualizar-fase/${projetoId}?${params.toString()}`, {
    method: 'PUT'
  });
  if (!response.ok) {
    throw new Error('Erro ao atualizar fase do projeto');
  }
  return await response.json();
};

export const obterProjeto = async (projetoId) => {
  const response = await fetch(`${API_URL}/${projetoId}`);
  if (!response.ok) {
    throw new Error('Projeto não encontrado');
  }
  return await response.json();
};
