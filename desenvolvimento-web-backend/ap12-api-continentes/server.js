const http = require('http');
const url = require('url');
const continentController = require('./controllers/continentController');

const PORT = 3000;

const server = http.createServer((req, res) => {
    res.setHeader('Access-Control-Allow-Origin', '*');
    res.setHeader('Access-Control-Allow-Methods', 'GET, POST, PUT, PATCH, DELETE, OPTIONS');
    res.setHeader('Access-Control-Allow-Headers', 'Content-Type');

    if (req.method === 'OPTIONS') {
        res.writeHead(204);
        res.end();
        return;
    }

    const parsedUrl = url.parse(req.url, true);
    const pathSegments = parsedUrl.pathname.split('/').filter(Boolean);

    if (pathSegments.length >= 1 && pathSegments[0] === 'continents') {
        const codeParam = pathSegments[1];

        switch (req.method) {
            case 'GET':
                if (!codeParam) {
                    return continentController.getAllContinents(req, res);
                } else {
                    return continentController.getContinentByCode(req, res, codeParam);
                }

            case 'POST':
                if (!codeParam) {
                    return continentController.createContinent(req, res);
                }
                break;

            case 'PUT':
                if (codeParam) {
                    return continentController.updateContinentPUT(req, res, codeParam);
                }
                break;

            case 'PATCH':
                if (codeParam) {
                    return continentController.updateContinentPATCH(req, res, codeParam);
                }
                break;

            case 'DELETE':
                if (codeParam) {
                    return continentController.deleteContinent(req, res, codeParam);
                }
                break;
        }
    }

    res.writeHead(404, {
        'Content-Type': 'application/json; charset=utf-8'
    });
    res.end(JSON.stringify({
        error: 'Rota ou método não encontrado.'
    }));
});

server.listen(PORT, () => {
    console.log(`Servidor modularizado rodando em http://localhost:${PORT}`);
});
