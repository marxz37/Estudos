import axios from 'axios';

const API_URL = import.meta.env.VITE_API_URL;

if (!API_URL) {
  throw new Error('Defina VITE_API_URL no arquivo .env.');
}

const api = axios.create({ timeout: 10000 });

export async function getPhotos() {
  const response = await api.get(API_URL);
  return response.data;
}

export async function createPhoto(photoData) {
  const response = await api.post(API_URL, photoData);
  return response.data;
}

export async function deletePhoto(id) {
  await api.delete(`${API_URL}/${id}`);
}

export async function updatePhotoTitle(id, title) {
  const response = await api.patch(`${API_URL}/${id}`, { title });
  return response.data;
}
