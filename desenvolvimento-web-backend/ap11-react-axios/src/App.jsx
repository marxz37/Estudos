import { useCallback, useEffect, useState } from 'react';
import PhotoCard from './components/PhotoCard.jsx';
import PhotoForm from './components/PhotoForm.jsx';
import Feedback from './components/Feedback.jsx';
import { createPhoto, deletePhoto, getPhotos, updatePhotoTitle } from './service/Api.js';
import './App.css';

const LOCAL_ENDPOINT = import.meta.env.VITE_API_URL;

function formatError(error) {
  if (error?.code === 'ERR_NETWORK' || error?.code === 'ECONNABORTED') {
    return 'Não foi possível conectar ao JSON Server. Verifique se npm run server está ativo.';
  }
  return error?.response?.data?.message || error?.message || 'Erro na requisição.';
}

export default function App() {
  const [photos, setPhotos] = useState([]);
  const [loading, setLoading] = useState(true);
  const [busyId, setBusyId] = useState(null);
  const [feedback, setFeedback] = useState(null);
  const [apiOnline, setApiOnline] = useState(false);

  // GET: consulta as fotos do servidor local.
  const loadPhotos = useCallback(async () => {
    setLoading(true);
    try {
      const result = await getPhotos();
      if (!Array.isArray(result)) throw new Error('A API não retornou uma lista de fotos.');
      setPhotos(result);
      setApiOnline(true);
      setFeedback(null);
    } catch (error) {
      setApiOnline(false);
      setFeedback({ type: 'error', message: formatError(error) });
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => { loadPhotos(); }, [loadPhotos]);

  // POST: cadastra uma foto no banco de dados.
  async function handleCreate(title) {
    setBusyId('creating');
    try {
      const seed = `ap11-nova-${Date.now()}`;
      const photoData = {
        albumId: 1,
        title,
        url: `https://picsum.photos/seed/${seed}/600`,
        thumbnailUrl: `https://picsum.photos/seed/${seed}/150`,
      };
      const created = await createPhoto(photoData);
      setPhotos((previous) => [...previous, created]);
      setFeedback({ type: 'success', message: `Foto ID ${created.id} adicionada (POST).` });
      return true;
    } catch (error) {
      setFeedback({ type: 'error', message: `Erro no POST: ${formatError(error)}` });
      return false;
    } finally {
      setBusyId(null);
    }
  }

  // DELETE: exclui usando o ID da foto.
  async function handleDelete(id) {
    setBusyId(id);
    try {
      await deletePhoto(id);
      setPhotos((previous) => previous.filter((photo) => String(photo.id) !== String(id)));
      setFeedback({ type: 'success', message: `Foto ID ${id} excluída (DELETE).` });
    } catch (error) {
      setFeedback({ type: 'error', message: `Erro no DELETE: ${formatError(error)}` });
    } finally {
      setBusyId(null);
    }
  }

  // PATCH: altera somente o título.
  async function handleUpdate(id, title) {
    setBusyId(id);
    try {
      const updated = await updatePhotoTitle(id, title);
      setPhotos((previous) => previous.map((photo) =>
        String(photo.id) === String(id) ? { ...photo, ...updated } : photo
      ));
      setFeedback({ type: 'success', message: `Título da foto ID ${id} alterado (PATCH).` });
      return true;
    } catch (error) {
      setFeedback({ type: 'error', message: `Erro no PATCH: ${formatError(error)}` });
      return false;
    } finally {
      setBusyId(null);
    }
  }

  return (
    <main className="container">
      <h1>Galeria de Fotos</h1>
      <p>AP11 - React com Axios e JSON Server</p>
      <p>
        Servidor local: {apiOnline ? 'conectado' : loading ? 'carregando...' : 'desconectado'}
        <br />
        <small>{LOCAL_ENDPOINT}</small>
      </p>

      <Feedback feedback={feedback} onDismiss={() => setFeedback(null)} />
      <PhotoForm onCreate={handleCreate} disabled={loading || busyId !== null || !apiOnline} />

      <section>
        <h2>Fotos ({photos.length})</h2>
        <button type="button" onClick={loadPhotos} disabled={loading || busyId !== null}>
          {loading ? 'Carregando...' : 'Atualizar lista (GET)'}
        </button>

        {loading ? (
          <p>Carregando fotos...</p>
        ) : photos.length === 0 ? (
          <p>Nenhuma foto encontrada.</p>
        ) : (
          <div className="photo-list">
            {photos.map((photo) => (
              <PhotoCard
                key={photo.id}
                photo={photo}
                onDelete={handleDelete}
                onUpdate={handleUpdate}
                disabled={busyId !== null}
                isBusy={String(busyId) === String(photo.id)}
              />
            ))}
          </div>
        )}
      </section>
    </main>
  );
}
