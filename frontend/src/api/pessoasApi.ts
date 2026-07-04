import { apiDelete, apiGet, apiPost } from "./client";
import type { CriarPessoaInput, Pessoa } from "../types/Pessoa";

export function listarPessoas(): Promise<Pessoa[]> {
  return apiGet<Pessoa[]>("/pessoas");
}

export function criarPessoa(dados: CriarPessoaInput): Promise<Pessoa> {
  return apiPost<Pessoa>("/pessoas", dados);
}

export function removerPessoa(id: number): Promise<void> {
  return apiDelete(`/pessoas/${id}`);
}
