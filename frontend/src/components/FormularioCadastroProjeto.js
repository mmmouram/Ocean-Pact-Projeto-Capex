import React, { useState } from 'react';
import { criarProjeto } from '../services/servicoCapex';
import './FormularioCadastroProjeto.css';

const FormularioCadastroProjeto = ({ onCadastro }) => {
  const [embarcacao, setEmbarcacao] = useState('');
  const [janelaOperacao, setJanelaOperacao] = useState('');
  const [documentacao, setDocumentacao] = useState('');

  const handleSubmit = async (e) => {
    e.preventDefault();
    const novoProjeto = {
      embarcacao,
      janelaOperacao,
      documentacao,
      status: 'estimado',
      dataCadastro: new Date().toISOString()
    };
    try {
      await criarProjeto(novoProjeto);
      // Limpa os campos após cadastro
      setEmbarcacao('');
      setJanelaOperacao('');
      setDocumentacao('');
      // Atualiza a lista de projetos
      onCadastro();
    } catch (error) {
      alert('Erro ao cadastrar projeto: ' + error.message);
    }
  };

  return (
    <form className="form-cadastro" onSubmit={handleSubmit}>
      <h2>Cadastrar Novo Projeto CAPEX</h2>
      <div className="form-group">
        <label>Embarcação:</label>
        <input
          type="text"
          value={embarcacao}
          onChange={(e) => setEmbarcacao(e.target.value)}
          placeholder="Nome da embarcação"
          required
        />
      </div>
      <div className="form-group">
        <label>Janela de Operação:</label>
        <input
          type="text"
          value={janelaOperacao}
          onChange={(e) => setJanelaOperacao(e.target.value)}
          placeholder="Ex: Q3/2023"
          required
        />
      </div>
      <div className="form-group">
        <label>Documentação (Escopo e Custos):</label>
        <textarea
          value={documentacao}
          onChange={(e) => setDocumentacao(e.target.value)}
          placeholder="Insira a documentação"
          required
        ></textarea>
      </div>
      <button type="submit">Cadastrar Projeto</button>
    </form>
  );
};

export default FormularioCadastroProjeto;
