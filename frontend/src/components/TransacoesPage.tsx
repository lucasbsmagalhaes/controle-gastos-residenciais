import { useEffect, useMemo, useState } from "react";
import type { FormEvent } from "react";
import { listarPessoas } from "../api/pessoasApi";
import { criarTransacao, listarTransacoes } from "../api/transacoesApi";
import { useFeedback } from "../hooks/useFeedback";
import { ehMenorDeIdade, type Pessoa } from "../types/Pessoa";
import type { TipoTransacao, Transacao } from "../types/Transacao";
import { formatarMoeda } from "../utils/formatadores";
import { Feedback } from "./Feedback";

export function TransacoesPage() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [carregando, setCarregando] = useState(true);
  const [descricao, setDescricao] = useState("");
  const [valor, setValor] = useState("");
  const [tipo, setTipo] = useState<TipoTransacao>("Despesa");
  const [pessoaId, setPessoaId] = useState("");
  const [enviando, setEnviando] = useState(false);
  const { feedback, mostrarSucesso, mostrarErro, limpar } = useFeedback();

  useEffect(() => {
    Promise.all([listarPessoas(), listarTransacoes()])
      .then(([listaPessoas, listaTransacoes]) => {
        setPessoas(listaPessoas);
        setTransacoes(listaTransacoes);
      })
      .catch(mostrarErro)
      .finally(() => setCarregando(false));
    // Executa só uma vez, ao montar a tela.
  }, []);

  const pessoaSelecionada = useMemo(
    () => pessoas.find((pessoa) => pessoa.id === Number(pessoaId)),
    [pessoas, pessoaId],
  );

  const receitaBloqueada = pessoaSelecionada ? ehMenorDeIdade(pessoaSelecionada) : false;

  // Se o usuário trocar para uma pessoa menor de idade enquanto "Receita"
  // está selecionado, volta automaticamente para "Despesa" - reflexo em
  // tempo real da regra de negócio (a validação de verdade é no back-end).
  useEffect(() => {
    if (receitaBloqueada && tipo === "Receita") {
      setTipo("Despesa");
    }
  }, [receitaBloqueada, tipo]);

  function mapaDeNomes() {
    return new Map(pessoas.map((pessoa) => [pessoa.id, pessoa.nome]));
  }

  async function handleSubmit(evento: FormEvent) {
    evento.preventDefault();
    limpar();

    const valorNumerico = Number(valor);
    if (!descricao.trim() || valor.trim() === "" || Number.isNaN(valorNumerico) || valorNumerico <= 0) {
      mostrarErro(new Error("Informe uma descrição e um valor maior que zero."));
      return;
    }
    if (!pessoaId) {
      mostrarErro(new Error("Selecione uma pessoa."));
      return;
    }

    setEnviando(true);
    try {
      const transacaoCriada = await criarTransacao({
        descricao: descricao.trim(),
        valor: valorNumerico,
        tipo,
        pessoaId: Number(pessoaId),
      });
      setTransacoes((atual) => [...atual, transacaoCriada]);
      setDescricao("");
      setValor("");
      mostrarSucesso(`Transação "${transacaoCriada.descricao}" cadastrada com sucesso.`);
    } catch (erro) {
      mostrarErro(erro);
    } finally {
      setEnviando(false);
    }
  }

  const nomes = mapaDeNomes();

  return (
    <section>
      <h2>Transações</h2>

      <form onSubmit={handleSubmit} className="formulario">
        <div className="campo">
          <label htmlFor="transacao-pessoa">Pessoa</label>
          <select id="transacao-pessoa" value={pessoaId} onChange={(evento) => setPessoaId(evento.target.value)}>
            <option value="">Selecione...</option>
            {pessoas.map((pessoa) => (
              <option key={pessoa.id} value={pessoa.id}>
                {pessoa.nome} {ehMenorDeIdade(pessoa) ? "(menor de idade)" : ""}
              </option>
            ))}
          </select>
        </div>

        <div className="campo">
          <label htmlFor="transacao-descricao">Descrição</label>
          <input
            id="transacao-descricao"
            value={descricao}
            onChange={(evento) => setDescricao(evento.target.value)}
            placeholder="Ex.: Supermercado"
          />
        </div>

        <div className="campo">
          <label htmlFor="transacao-valor">Valor (R$)</label>
          <input
            id="transacao-valor"
            type="number"
            min={0.01}
            step="0.01"
            value={valor}
            onChange={(evento) => setValor(evento.target.value)}
            placeholder="Ex.: 150.00"
          />
        </div>

        <div className="campo">
          <label htmlFor="transacao-tipo">Tipo</label>
          <select
            id="transacao-tipo"
            value={tipo}
            onChange={(evento) => setTipo(evento.target.value as TipoTransacao)}
          >
            <option value="Despesa">Despesa</option>
            <option value="Receita" disabled={receitaBloqueada}>
              Receita
            </option>
          </select>
          {receitaBloqueada && (
            <p className="aviso-campo">
              Esta pessoa é menor de idade: apenas transações do tipo Despesa podem ser cadastradas.
            </p>
          )}
        </div>

        <button type="submit" disabled={enviando}>
          {enviando ? "Salvando..." : "Cadastrar transação"}
        </button>
      </form>

      {feedback && <Feedback {...feedback} onFechar={limpar} />}

      {carregando ? (
        <p>Carregando transações...</p>
      ) : (
        <table className="tabela">
          <thead>
            <tr>
              <th>Pessoa</th>
              <th>Descrição</th>
              <th>Tipo</th>
              <th>Valor</th>
            </tr>
          </thead>
          <tbody>
            {transacoes.map((transacao) => (
              <tr key={transacao.id}>
                <td>{nomes.get(transacao.pessoaId) ?? `#${transacao.pessoaId}`}</td>
                <td>{transacao.descricao}</td>
                <td>
                  <span className={`etiqueta etiqueta--${transacao.tipo.toLowerCase()}`}>{transacao.tipo}</span>
                </td>
                <td>{formatarMoeda(transacao.valor)}</td>
              </tr>
            ))}
            {transacoes.length === 0 && (
              <tr>
                <td colSpan={4} className="tabela__vazia">
                  Nenhuma transação cadastrada ainda.
                </td>
              </tr>
            )}
          </tbody>
        </table>
      )}
    </section>
  );
}
