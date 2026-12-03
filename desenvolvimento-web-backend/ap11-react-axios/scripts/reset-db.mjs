import { copyFileSync } from 'node:fs';

// Pare npm run server antes de executar este comando.
copyFileSync(new URL('../db.original.json', import.meta.url), new URL('../db.json', import.meta.url));
console.log('db.json restaurado para as 10 fotos originais do JSONPlaceholder.');
