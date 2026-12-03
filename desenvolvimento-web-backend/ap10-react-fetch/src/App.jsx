import { useEffect, useState } from "react";
import CadastroUsuario from "./components/CadastroUsuario";
import "./App.css";
const API_URL = "https://jsonplaceholder.typicode.com/users";
function App() {
  const [usuarios, setUsuarios] = useState([]);
  const [carregando, setCarregando] = useState(true);
  const [erro, setErro] = useState("");
  const [mensagem, setMensagem] = useState("");
  const [enviando, setEnviando] = useState(false);
  const [usuarioEmAndamento, setUsuarioEmAndamento] = useState(null);
  useEffect(() => {
    async function buscarUsuarios() {
      try {
        const resposta = await fetch(API_URL);
        if (!resposta.ok) {
          throw new Error("Não foi possível carregar os usuários.");
        }
        const dados = await resposta.json();
        setUsuarios(dados);
      } catch (erro) {
        setErro(erro.message);
      } finally {
        setCarregando(false);
      }
    }
    buscarUsuarios();
  }, []);
  async function recarregarUsuarios() {
    setCarregando(true);
    setErro("");
    setMensagem("");
    try {
      const resposta = await fetch(API_URL);
      if (!resposta.ok) {
        throw new Error("Não foi possível carregar os usuários.");
      }
      const dados = await resposta.json();
      setUsuarios(dados);
    } catch (erro) {
      setErro(erro.message);
    } finally {
      setCarregando(false);
    }
  }
  async function testarErro() {
    setCarregando(true);
    setErro("");
    setMensagem("");
    try {
      const resposta = await fetch(`${API_URL}-erro`);
      if (!resposta.ok) {
        throw new Error("Erro na requisição. Tente novamente.");
      }
    } catch (erro) {
      setErro(erro.message);
    } finally {
      setCarregando(false);
    }
  }
  async function cadastrarUsuario(novoUsuario) {
    setEnviando(true);
    setErro("");
    setMensagem("");
    try {
      const resposta = await fetch(API_URL, {
        method: "POST",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(novoUsuario),
      });
      if (!resposta.ok) {
        throw new Error("Não foi possível cadastrar o usuário.");
      }
      const dados = await resposta.json();
      dados.phone = "Não informado";
      dados.address = {
        street: "Rua não informada",
        city: "Cidade não informada",
        zipcode: "Não informado",
      };
      dados.criadoAgora = true;
      setUsuarios([dados, ...usuarios]);
      setMensagem("Usuário cadastrado com sucesso!");
      return true;
    } catch (erro) {
      setErro(erro.message);
      return false;
    } finally {
      setEnviando(false);
    }
  }
  async function alterarEmail(usuario) {
    const novoEmail = window.prompt("Digite o novo e-mail:", usuario.email);
    if (!novoEmail) {
      return;
    }
    setUsuarioEmAndamento(usuario.id);
    setErro("");
    setMensagem("");
    try {
      const resposta = await fetch(`${API_URL}/${usuario.id}`, {
        method: "PATCH",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify({ email: novoEmail }),
      });
      if (!resposta.ok) {
        throw new Error("Não foi possível alterar o e             -mail.");
      }
      const dados = await resposta.json();
      const novaLista = usuarios.map((item) => {
        if (item.id === usuario.id) {
          return { ...item, email: dados.email };
        }
        return item;
      });
      setUsuarios(novaLista);
      setMensagem("E-mail alterado com PATCH.");
    } catch (erro) {
      setErro(erro.message);
    } finally {
      setUsuarioEmAndamento(null);
    }
  }
  async function editarUsuario(usuario) {
    const novoNome = window.prompt("Digite o novo nome:", usuario.name);
    if (!novoNome) {
      return;
    }
    const usuarioAtualizado = {
      id: usuario.id,
      name: novoNome,
      username: usuario.username,
      email: usuario.email,
      address: usuario.address,
      phone: usuario.phone,
      website: usuario.website,
      company: usuario.company,
    };
    setUsuarioEmAndamento(usuario.id);
    setErro("");
    setMensagem("");
    try {
      const resposta = await fetch(`${API_URL}/${usuario.id}`, {
        method: "PUT",
        headers: {
          "Content-Type": "application/json",
        },
        body: JSON.stringify(usuarioAtualizado),
      });
      if (!resposta.ok) {
        throw new Error("Não foi possível atualizar o usuário.");
      }
      const dados = await resposta.json();
      const novaLista = usuarios.map((item) => {
        if (item.id === usuario.id) {
          return dados;
        }
        return item;
      });
      setUsuarios(novaLista);
      setMensagem("Usuário atualizado com PUT.");
    } catch (erro) {
      setErro(erro.message);
    } finally {
      setUsuarioEmAndamento(null);
    }
  }
  async function excluirUsuario(usuario) {
    const confirmar = window.confirm(`Deseja excluir ${usuario.name}?`);
    if (!confirmar) {
      return;
    }
    setUsuarioEmAndamento(usuario.id);
    setErro("");
    setMensagem("");
    try {
      const resposta = await fetch(`${API_URL}/${usuario.id}`, {
        method: "DELETE",
      });
      if (!resposta.ok) {
        throw new Error("Não foi possível excluir o usuário.");
      }
      const novaLista = usuarios.filter((item) => item.id !== usuario.id);
      setUsuarios(novaLista);
      setMensagem("Usuário excluído com DELETE.");
    } catch (erro) {
      setErro(erro.message);
    } finally {
      setUsuarioEmAndamento(null);
    }
  }
  function testarListaVazia() {
    setUsuarios([]);
    setErro("");
    setMensagem("");
  }
  return (
    <main className="container">
      <h1>Cadastro de usuários</h1>
      <CadastroUsuario onCadastrar={cadastrarUsuario} enviando={enviando} />
      <section>
        <div className="barra-lista">
          <h2>Lista de usuários</h2>
          <div className="acoes-lista">
            <button onClick={recarregarUsuarios} disabled={carregando}>
              Recarregar lista
            </button>
            <button onClick={testarErro} disabled={carregando}>
              Testar erro na requisição
            </button>
            <button onClick={testarListaVazia} disabled={carregando}>
              Testar lista vazia
            </button>
          </div>
        </div>
        {mensagem && <p className="sucesso">{mensagem}</p>}
        {erro && <p className="erro">{erro}</p>}
        {carregando && <p>Carregando usuários...</p>}
        {!carregando && !erro && usuarios.length === 0 && (
          <p>Nenhum usuário disponível no momento.</p>
        )}
        {!carregando && !erro && usuarios.length > 0 && (
          <div className="lista-usuarios">
            {usuarios.map((usuario) => (
              <article className="cartao" key={usuario.id}>
                <h2>{usuario.name}</h2>
                <p><strong>E-mail:</strong> {usuario.email}</p>
                <p><strong>Usuário:</strong> {usuario.username}</p>
                <p><strong>Nome:</strong> {usuario.name}</p>
                <p><strong>Telefone:</strong> {usuario.phone}</p>
                <p>
                  <strong>Endereço:</strong> {usuario.address.street},
{usuario.address.city} - CEP {usuario.address.zipcode}
                </p>
                {usuario.criadoAgora && (
                  <p>Cadastro simulado: a API não salva o novo usuário.</p>
                )}
                {!usuario.criadoAgora && (
                  <div className="acoes-cartao">
                    <button onClick={() => alterarEmail(usuario)}
disabled={usuarioEmAndamento === usuario.id}>
                      Alterar e-mail (PATCH)
                    </button>
                    <button onClick={() => editarUsuario(usuario)}
disabled={usuarioEmAndamento === usuario.id}>
                      Alterar nome (PUT)
                    </button>
                    <button onClick={() => excluirUsuario(usuario)}
disabled={usuarioEmAndamento === usuario.id}>
                      Excluir (DELETE)
                    </button>
                  </div>
                )}
              </article>
            ))}
          </div>
        )}
      </section>
    </main>
  );
}
export default App
