/** Espelha o formato único de erro devolvido pela API (ver ErroRespostaDto no back-end). */
export interface ErroResposta {
  erro: string;
  detalhes?: Record<string, string[]>;
}
