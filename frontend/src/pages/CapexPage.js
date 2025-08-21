import React, { useEffect, useState } from 'react';
import FormularioCadastroProjeto from '../components/FormularioCadastroProjeto';
import TabelaProjetos from '../components/TabelaProjetos';
import { listarProjetos } from '../services/servicoCapex';
import './CapexPage.css';

const CapexPage = () => {
  const [projetos, setProjetos] = useState([]);

  const carregarProjetos = async () => {
    try {
      const dados = await listarProjetos();
      setProjetos(dados);
    } catch (error) {
      alert('Erro ao carregar projetos: ' + error.message);
    }
  };

  useEffect(() => {
    carregarProjetos();
  }, []);

  return (
    <div className="container-capex">
      <h1>Planejamento de CAPEX Integrado</h1>
      <FormularioCadastroProjeto onCadastro={carregarProjetos} />
      <TabelaProjetos projetos={projetos} />
    </div>
  );
};

export default CapexPage;
