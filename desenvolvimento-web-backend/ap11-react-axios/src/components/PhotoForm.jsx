import { useState } from 'react';

export default function PhotoForm({ onCreate, disabled }) {
  const [title, setTitle] = useState('');

  async function handleSubmit(event) {
    event.preventDefault();
    const cleanTitle = title.trim();
    if (!cleanTitle) return;
    if (await onCreate(cleanTitle)) setTitle('');
  }

  return (
    <form className="add-form" onSubmit={handleSubmit}>
      <h2>Adicionar foto (POST)</h2>
      <div className="form-row">
        <label htmlFor="new-title">Título: </label>
        <input
          id="new-title"
          type="text"
          value={title}
          onChange={(event) => setTitle(event.target.value)}
          placeholder="Título da foto"
          maxLength={120}
          disabled={disabled}
          required
        />
        <button type="submit" disabled={disabled || !title.trim()}>Adicionar</button>
      </div>
    </form>
  );
}
