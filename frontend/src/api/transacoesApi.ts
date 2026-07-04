import { apiGet, apiPost } from "./client";
import type { CriarTransacaoInput, Transacao } from "../types/Transacao";

export function listarTransacoes(): Promise<Transacao[]> {
  return apiGet<Transacao[]>("/transacoes");
}

export function criarTransacao(dados: CriarTransacaoInput): Promise<Transacao> {
  return apiPost<Transacao>("/transacoes", dados);
}
