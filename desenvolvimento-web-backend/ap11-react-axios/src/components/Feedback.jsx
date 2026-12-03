export default function Feedback({ feedback, onDismiss }) {
  if (!feedback) return null;
  return (
    <p className={feedback.type === 'error' ? 'message-error' : 'message'} role="status">
      {feedback.message}{' '}
      <button type="button" onClick={onDismiss}>Fechar</button>
    </p>
  );
}
