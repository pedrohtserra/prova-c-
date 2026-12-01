import React from 'react';
import CadastrarChamado from './components/CadastrarChamado';
import { BrowserRouter, Link, Route, Routes } from 'react-router-dom';

function App() {
  return (
    <BrowserRouter>
      <div className="App">
        <nav>
          <ul>
            <li>
              <Link to="/chamado/cadastrar">Abrir chamado</Link>
            </li>
          </ul>
        </nav>
        <Routes>
          <Route path="/chamado/cadastrar" element={<CadastrarChamado />} />
        </Routes>
      </div>
    </BrowserRouter>
  );
}

export default App;
