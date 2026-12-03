import { useState } from 'react';
function App() {
  const [base, setBase] = useState('');
  const [altura, setAltura] = useState('');
  const [area, setArea] = useState(0);
  function calcularArea() {
    setArea((base * altura) / 2);
  }
  return (
    <div>
      <h1>Área do Triângulo</h1>
      <input
        type="number"
        placeholder="Base"
        onChange={(e) => setBase(e.target.value)}
      />
      <input
        type="number"
        placeholder="Altura"
        onChange={(e) => setAltura(e.target.value)}
      />
      <button onClick={calcularArea}>
        Calcular
      </button>
      <p>Área: {area}</p>
    </div>
  );
}
export default App;
