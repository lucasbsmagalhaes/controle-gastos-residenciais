import type { FeedbackState } from "../hooks/useFeedback";

interface FeedbackProps extends FeedbackState {
  onFechar: () => void;
}

/** Banner de sucesso/erro reutilizável nas telas de cadastro. */
export function Feedback({ tipo, mensagem, detalhes, onFechar }: FeedbackProps) {
  const mensagensDeDetalhe = detalhes ? Object.values(detalhes).flat() : [];

  return (
    <div className={`feedback feedback--${tipo}`} role="alert">
      <div className="feedback__conteudo">
        <p>{mensagem}</p>
        {mensagensDeDetalhe.length > 0 && (
          <ul>
            {mensagensDeDetalhe.map((mensagemDetalhe, indice) => (
              <li key={indice}>{mensagemDetalhe}</li>
            ))}
          </ul>
        )}
      </div>
      <button type="button" className="feedback__fechar" aria-label="Fechar aviso" onClick={onFechar}>
        ×
      </button>
    </div>
  );
}
