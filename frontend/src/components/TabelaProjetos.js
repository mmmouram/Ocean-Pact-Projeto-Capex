import React from 'react';
import './TabelaProjetos.css';

const TabelaProjetos = ({ projetos }) => {
  return (
    <div className="tabela-projetos-container">
      <h2>Lista de Projetos CAPEX</h2>
      <table className="tabela-projetos">
        <thead>
          <tr>
            <th>ID</th>
            <th>Embarcação</th>
            <th>Janela de Operação</th>
            <th>Status</th>
            <th>Data de Cadastro</th>
          </tr>
        </thead>
        <tbody>
          {projetos && projetos.length > 0 ? (
            projetos.map((projeto) => (
              <tr key={projeto.id}>
                <td>{projeto.id}</td>
                <td>{projeto.embarcacao}</td>
                <td>{projeto.janelaOperacao}</td>
                <td>{projeto.status}</td>
                <td>{new Date(projeto.dataCadastro).toLocaleDateString()}</td>
              </tr>
            ))
          ) : (
            <tr>
              <td colSpan="5">Nenhum projeto encontrado.</td>
            </tr>
          )}
        </tbody>
      </table>
    </div>
  );
};

export default TabelaProjetos;
