import { apiGet } from "./client";
import type { RelatorioGeral } from "../types/Relatorio";

export function obterTotais(): Promise<RelatorioGeral> {
  return apiGet<RelatorioGeral>("/relatorios/totais");
}
