export interface Pessoa {
  id: number;
  nome: string;
  idade: number;
}

/** Dados enviados ao criar uma pessoa (POST /api/pessoas). */
export interface CriarPessoaInput {
  nome: string;
  idade: number;
}

/** Idade mínima para uma pessoa poder cadastrar receitas (regra espelhada do back-end). */
export const IDADE_MINIMA_PARA_RECEITA = 18;

export function ehMenorDeIdade(pessoa: Pick<Pessoa, "idade">): boolean {
  return pessoa.idade < IDADE_MINIMA_PARA_RECEITA;
}
