import { useCallback, useState } from "react";
import { ApiError } from "../api/client";

export interface FeedbackState {
  tipo: "sucesso" | "erro";
  mensagem: string;
  detalhes?: Record<string, string[]>;
}

/**
 * Estado de feedback (sucesso/erro) compartilhado pelas telas. Centraliza a
 * conversão de ApiError em algo exibível, para não repetir esse tratamento
 * em cada formulário.
 */
export function useFeedback() {
  const [feedback, setFeedback] = useState<FeedbackState | null>(null);

  const mostrarSucesso = useCallback((mensagem: string) => {
    setFeedback({ tipo: "sucesso", mensagem });
  }, []);

  const mostrarErro = useCallback((erro: unknown) => {
    if (erro instanceof ApiError) {
      setFeedback({ tipo: "erro", mensagem: erro.message, detalhes: erro.detalhes });
      return;
    }
    setFeedback({ tipo: "erro", mensagem: "Ocorreu um erro inesperado. Tente novamente." });
  }, []);

  const limpar = useCallback(() => setFeedback(null), []);

  return { feedback, mostrarSucesso, mostrarErro, limpar };
}
