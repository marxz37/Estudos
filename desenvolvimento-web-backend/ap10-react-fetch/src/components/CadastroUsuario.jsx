import { useState } from "react";
function CadastroUsuario({ onCadastrar, enviando }) {
  const [nome, setNome] = useState("");
  const [email, setEmail] = useState("");
  const [usuario, setUsuario] = useState("");
  async function handleSubmit(event) {
    event.preventDefault();
    const novoUsuario = {
      name: nome.trim(),
      email: email.trim(),
      username: usuario.trim(),
    };
    if (!novoUsuario.name || !novoUsuario.email || !novoUsuario.username) return;
    const sucesso = await onCadastrar(novoUsuario);
    if (sucesso) {
      setNome("");
      setEmail("");
      setUsuario("");
    }
  }
  return (
    <section className="formulario" aria-labelledby="titulo-cadastro">
      <h2 id="titulo-cadastro">Novo usuário (POST)</h2>
      <form onSubmit={handleSubmit}>
        <label htmlFor="nome">Nome:</label>
        <input
          id="nome"
          type="text"
          value={nome}
          onChange={(event) => setNome(event.target.value)}
          required
        />
        <label htmlFor="email">E-mail:</label>
        <input
          id="email"
          type="email"
          value={email}
          onChange={(event) => setEmail(event.target.value)}
          required
        />
        <label htmlFor="usuario">Nome de usuário:</label>
        <input
          id="usuario"
          type="text"
          value={usuario}
          onChange={(event) => setUsuario(event.target.value)}
          required
        />
        <button type="submit" disabled={enviando}>
          {enviando ? "Cadastrando..." : "Cadastrar usuário"}
        </button>
      </form>
    </section>
  );
}
export default CadastroUsuario;
