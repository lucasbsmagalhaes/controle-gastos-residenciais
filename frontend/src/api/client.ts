import type { ErroResposta } from "../types/Erro";

const API_BASE_URL = (import.meta.env.VITE_API_URL as string | undefined) ?? "http://localhost:5080/api";

/** Erro lançado para qualquer resposta HTTP de erro da API, já com a mensagem em português extraída. */
export class ApiError extends Error {
  detalhes?: Record<string, string[]>;

  constructor(mensagem: string, detalhes?: Record<string, string[]>) {
    super(mensagem);
    this.name = "ApiError";
    this.detalhes = detalhes;
  }
}

async function tratarResposta<T>(response: Response): Promise<T> {
  if (response.ok) {
    // 204 No Content (ex.: DELETE) não tem corpo para converter em JSON.
    if (response.status === 204) {
      return undefined as T;
    }
    return (await response.json()) as T;
  }

  let erroResposta: ErroResposta | null = null;
  try {
    erroResposta = (await response.json()) as ErroResposta;
  } catch {
    // Corpo de erro não veio em JSON (ex.: API fora do ar) - segue com mensagem genérica abaixo.
  }

  throw new ApiError(
    erroResposta?.erro ?? `Erro inesperado ao comunicar com a API (HTTP ${response.status}).`,
    erroResposta?.detalhes,
  );
}

export async function apiGet<T>(caminho: string): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${caminho}`);
  return tratarResposta<T>(response);
}

export async function apiPost<T>(caminho: string, corpo: unknown): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${caminho}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(corpo),
  });
  return tratarResposta<T>(response);
}

export async function apiDelete(caminho: string): Promise<void> {
  const response = await fetch(`${API_BASE_URL}${caminho}`, { method: "DELETE" });
  return tratarResposta<void>(response);
}
