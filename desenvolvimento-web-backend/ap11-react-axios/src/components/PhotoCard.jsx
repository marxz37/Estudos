import { useEffect, useState } from 'react';

export default function PhotoCard({ photo, onDelete, onUpdate, disabled, isBusy }) {
  const [isEditing, setIsEditing] = useState(false);
  const [draftTitle, setDraftTitle] = useState(photo.title);

  useEffect(() => setDraftTitle(photo.title), [photo.title]);

  async function handleUpdate(event) {
    event.preventDefault();
    const title = draftTitle.trim();
    if (!title) return;
    if (title === photo.title) {
      setIsEditing(false);
      return;
    }
    if (await onUpdate(photo.id, title)) setIsEditing(false);
  }

  function handleDelete() {
    if (window.confirm(`Excluir a foto de ID ${photo.id}?`)) onDelete(photo.id);
  }

  return (
    <div className="photo-item">
      {photo.thumbnailUrl && (
        <img
          key={photo.thumbnailUrl}
          className="photo-thumbnail"
          src={photo.thumbnailUrl}
          alt={`Foto ${photo.id}`}
          loading="lazy"
          onError={(event) => { event.currentTarget.hidden = true; }}
        />
      )}
      <div className="photo-info">
        <p><strong>ID:</strong> {photo.id} | <strong>Álbum:</strong> {photo.albumId}</p>
        {isEditing ? (
          <form onSubmit={handleUpdate}>
            <label htmlFor={`title-${photo.id}`}>Título: </label>
            <input
              id={`title-${photo.id}`}
              type="text"
              value={draftTitle}
              onChange={(event) => setDraftTitle(event.target.value)}
              maxLength={120}
              required
              disabled={disabled}
            />
            <div className="actions">
              <button type="submit" disabled={disabled || !draftTitle.trim()}>
                {isBusy ? 'Salvando...' : 'Salvar (PATCH)'}
              </button>
              <button type="button" disabled={disabled} onClick={() => {
                setDraftTitle(photo.title);
                setIsEditing(false);
              }}>
                Cancelar
              </button>
            </div>
          </form>
        ) : (
          <>
            <p><strong>Título:</strong> {photo.title}</p>
            <div className="actions">
              <button type="button" disabled={disabled} onClick={() => setIsEditing(true)}>
                Editar título
              </button>
              <button type="button" disabled={disabled} onClick={handleDelete}>
                {isBusy ? 'Excluindo...' : 'Excluir (DELETE)'}
              </button>
            </div>
          </>
        )}
      </div>
    </div>
  );
}
