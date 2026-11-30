const http = require('http');
const fs = require('fs');
const path = require('path');

const MIME_TYPES = {
    '.html': 'text/html; charset=utf-8',
    '.css': 'text/css; charset=utf-8',
    '.js': 'text/javascript; charset=utf-8',
    '.json': 'application/json; charset=utf-8',
    '.png': 'image/png',
    '.jpg': 'image/jpeg',
    '.jpeg': 'image/jpeg',
    '.svg': 'image/svg+xml',
    '.ico': 'image/x-icon',
    '.woff2': 'font/woff2',
    '.woff': 'font/woff',
    '.ttf': 'font/ttf'
};

function createStaticServer(rootDir, port = 5000) {
    const resolvedRoot = path.resolve(rootDir);
    const server = http.createServer((req, res) => {
        const parsedUrl = req.url.split('?')[0];
        let relativePath = parsedUrl === '/' ? '/index.html' : parsedUrl;
        let filePath = path.resolve(resolvedRoot, '.' + relativePath);

        // Security check
        if (!filePath.startsWith(resolvedRoot)) {
            res.statusCode = 403;
            return res.end('Access denied');
        }

        fs.stat(filePath, (err, stats) => {
            if (err || !stats.isFile()) {
                res.statusCode = 404;
                return res.end('404 Not Found: ' + relativePath);
            }

            const ext = path.extname(filePath).toLowerCase();
            const contentType = MIME_TYPES[ext] || 'application/octet-stream';
            res.writeHead(200, {
                'Content-Type': contentType,
                'Content-Length': stats.size,
                'Cache-Control': 'no-cache'
            });

            const stream = fs.createReadStream(filePath);
            stream.pipe(res);
        });
    });

    return new Promise((resolve, reject) => {
        server.listen(port, () => {
            console.log(`[HTTP Server] Listening on http://localhost:${port} (root: ${rootDir})`);
            resolve(server);
        });
        server.on('error', reject);
    });
}

module.exports = { createStaticServer };
