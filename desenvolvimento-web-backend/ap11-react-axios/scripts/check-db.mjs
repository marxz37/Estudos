import { readFileSync } from 'node:fs';

const db = JSON.parse(readFileSync(new URL('../db.json', import.meta.url), 'utf8'));
if (!Array.isArray(db.photos)) throw new Error('db.json precisa conter o recurso photos como array.');
if (!db.photos.length) throw new Error('O recurso photos não pode estar vazio.');
for (const photo of db.photos) {
  for (const required of ['id', 'albumId', 'title', 'url', 'thumbnailUrl']) {
    if (!(required in photo)) throw new Error(`Foto ${photo.id ?? '?'} sem campo ${required}`);
  }
}
if (new Set(db.photos.map((photo) => String(photo.id))).size !== db.photos.length) {
  throw new Error('IDs duplicados em photos.');
}
console.log(`OK: recurso photos válido, com ${db.photos.length} fotos e IDs únicos.`);
console.log('IDs:', db.photos.map((photo) => photo.id).join(', '));
