export interface TotalPessoa {
  pessoaId: number;
  nome: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export interface RelatorioGeral {
  pessoas: TotalPessoa[];
  totalReceitas: number;
  totalDespesas: number;
  saldoGeral: number;
}
