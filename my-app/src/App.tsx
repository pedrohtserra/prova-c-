import React from 'react';
import ListarLivros from './components/livro/ListarChamados';
import CadastrarLivro from './components/livro/CadastrarChamado';
import { BrowserRouter, Link, Route, Routes } from 'react-router-dom';

function App() {
  return (
    <BrowserRouter>
      <div className="App">
        <nav>
          <ul>
            <li>
              {/* <Link to="/">Lista de Cadastros</Link> */}
            </li>
            <li>
              <Link to="/chamado/cadastrar">Abrir chamado</Link>
            </li>
          </ul>
        </nav>
        <Routes>
          {/* <Route path="/" element={<ListarChamados />} /> */}
          <Route path="/chamado/cadastrar" element={<CadastrarChamado />} />
        </Routes>
      </div>
    </BrowserRouter>
  );
}

export default App;
