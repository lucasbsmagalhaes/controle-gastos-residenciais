import { useEffect, useState } from "react";
import type { FormEvent } from "react";
import { criarPessoa, listarPessoas, removerPessoa } from "../api/pessoasApi";
import { useFeedback } from "../hooks/useFeedback";
import { ehMenorDeIdade, type Pessoa } from "../types/Pessoa";
import { Feedback } from "./Feedback";

export function PessoasPage() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [nome, setNome] = useState("");
  const [idade, setIdade] = useState("");
  const [enviando, setEnviando] = useState(false);
  const { feedback, mostrarSucesso, mostrarErro, limpar } = useFeedback();

  useEffect(() => {
    listarPessoas()
      .then(setPessoas)
      .catch(mostrarErro)
      .finally(() => setCarregando(false));
    // Executa só uma vez, ao montar a tela.
  }, []);

  async function handleSubmit(evento: FormEvent) {
    evento.preventDefault();
    limpar();

    const idadeNumerica = Number(idade);
    if (!nome.trim() || idade.trim() === "" || Number.isNaN(idadeNumerica)) {
      mostrarErro(new Error("Informe nome e idade válidos."));
      return;
    }

    setEnviando(true);
    try {
      const pessoaCriada = await criarPessoa({ nome: nome.trim(), idade: idadeNumerica });
      setPessoas((atual) => [...atual, pessoaCriada]);
      setNome("");
      setIdade("");
      mostrarSucesso(`Pessoa "${pessoaCriada.nome}" cadastrada com sucesso.`);
    } catch (erro) {
      mostrarErro(erro);
    } finally {
      setEnviando(false);
    }
  }

  async function handleRemover(pessoa: Pessoa) {
    const confirmou = window.confirm(
      `Remover "${pessoa.nome}"? Todas as transações dessa pessoa também serão apagadas.`,
    );
    if (!confirmou) {
      return;
    }

    limpar();
    try {
      await removerPessoa(pessoa.id);
      setPessoas((atual) => atual.filter((p) => p.id !== pessoa.id));
      mostrarSucesso(`Pessoa "${pessoa.nome}" removida com sucesso.`);
    } catch (erro) {
      mostrarErro(erro);
    }
  }

  return (
    <section>
      <h2>Pessoas</h2>

      <form onSubmit={handleSubmit} className="formulario">
        <div className="campo">
          <label htmlFor="pessoa-nome">Nome</label>
          <input
            id="pessoa-nome"
            value={nome}
            onChange={(evento) => setNome(evento.target.value)}
            placeholder="Ex.: Ana Silva"
          />
        </div>
        <div className="campo">
          <label htmlFor="pessoa-idade">Idade</label>
          <input
            id="pessoa-idade"
            type="number"
            min={0}
            max={130}
            value={idade}
            onChange={(evento) => setIdade(evento.target.value)}
            placeholder="Ex.: 30"
          />
        </div>
        <button type="submit" disabled={enviando}>
          {enviando ? "Salvando..." : "Cadastrar pessoa"}
        </button>
      </form>

      {feedback && <Feedback {...feedback} onFechar={limpar} />}

      {carregando ? (
        <p>Carregando pessoas...</p>
      ) : (
        <table className="tabela">
          <thead>
            <tr>
              <th>Nome</th>
              <th>Idade</th>
              <th aria-label="Ações" />
            </tr>
          </thead>
          <tbody>
            {pessoas.map((pessoa) => (
              <tr key={pessoa.id}>
                <td>{pessoa.nome}</td>
                <td>
                  {pessoa.idade}
                  {ehMenorDeIdade(pessoa) && <span className="etiqueta etiqueta--aviso"> menor de idade</span>}
                </td>
                <td>
                  <button type="button" className="botao-perigo" onClick={() => handleRemover(pessoa)}>
                    Remover
                  </button>
                </td>
              </tr>
            ))}
            {pessoas.length === 0 && (
              <tr>
                <td colSpan={3} className="tabela__vazia">
                  Nenhuma pessoa cadastrada ainda.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      )}
    </section>
  );
}
