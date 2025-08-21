import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import CapexPage from './pages/CapexPage';

function App() {
  return (
    <Router>
      <Routes>
        <Route path="/" element={<CapexPage />} />
      </Routes>
    </Router>
  );
}

export default App;
