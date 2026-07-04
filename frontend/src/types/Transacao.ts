export type TipoTransacao = "Despesa" | "Receita";

export interface Transacao {
  id: number;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
}

/** Dados enviados ao criar uma transação (POST /api/transacoes). */
export interface CriarTransacaoInput {
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
}
