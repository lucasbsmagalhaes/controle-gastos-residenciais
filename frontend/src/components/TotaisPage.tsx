import { useEffect, useState } from "react";
import { obterTotais } from "../api/relatoriosApi";
import { useFeedback } from "../hooks/useFeedback";
import type { RelatorioGeral } from "../types/Relatorio";
import { formatarMoeda } from "../utils/formatadores";
import { Feedback } from "./Feedback";

export function TotaisPage() {
  const [relatorio, setRelatorio] = useState<RelatorioGeral | null>(null);
  const [carregando, setCarregando] = useState(true);
  const { feedback, mostrarErro, limpar } = useFeedback();

  useEffect(() => {
    obterTotais()
      .then(setRelatorio)
      .catch(mostrarErro)
      .finally(() => setCarregando(false));
    // Executa só uma vez, ao montar a tela.
  }, []);

  function classeDoSaldo(saldo: number): string {
    if (saldo > 0) return "saldo saldo--positivo";
    if (saldo < 0) return "saldo saldo--negativo";
    return "saldo";
  }

  return (
    <section>
      <h2>Totais</h2>

      {feedback && <Feedback {...feedback} onFechar={limpar} />}

      {carregando ? (
        <p>Carregando totais...</p>
      ) : relatorio && relatorio.pessoas.length > 0 ? (
        <table className="tabela">
          <thead>
            <tr>
              <th>Pessoa</th>
              <th>Total de receitas</th>
              <th>Total de despesas</th>
              <th>Saldo</th>
            </tr>
          </thead>
          <tbody>
            {relatorio.pessoas.map((totalPessoa) => (
              <tr key={totalPessoa.pessoaId}>
                <td>{totalPessoa.nome}</td>
                <td>{formatarMoeda(totalPessoa.totalReceitas)}</td>
                <td>{formatarMoeda(totalPessoa.totalDespesas)}</td>
                <td className={classeDoSaldo(totalPessoa.saldo)}>{formatarMoeda(totalPessoa.saldo)}</td>
              </tr>
            ))}
          </tbody>
          <tfoot>
            <tr className="tabela__total-geral">
              <td>TOTAL GERAL</td>
              <td>{formatarMoeda(relatorio.totalReceitas)}</td>
              <td>{formatarMoeda(relatorio.totalDespesas)}</td>
              <td className={classeDoSaldo(relatorio.saldoGeral)}>{formatarMoeda(relatorio.saldoGeral)}</td>
            </tr>
          </tfoot>
        </table>
      ) : (
        <p>Nenhuma pessoa cadastrada ainda.</p>
      )}
    </section>
  );
}
