// 카페타임 랭킹 서버 (SFR-069, 070, ADR-0068, ADR-0069). Node 24 기본 기능 + @libsql/client.
//   GET  /api/health
//   GET  /api/rankings?limit=50&deviceId=...   상위 기록 + 내 기록
//   POST /api/rankings                         { deviceId, nickname, profit, ending, reputation }
// 실행: npm start
//   PORT, HOST          기본 3000, 0.0.0.0
//   TURSO_DATABASE_URL  원격 DB (libsql://...), TURSO_AUTH_TOKEN 과 함께. 없으면 DB_PATH 의 SQLite 파일
//   DB_PATH             기본 server/data/ranking.db
import { createServer } from 'node:http';
import { mkdirSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { openRanking, validateSubmission } from './ranking.js';

const LIMIT_MAX = 50;
const BODY_MAX = 4 * 1024;      // 바이트
const SUBMIT_GAP_MS = 3000;     // 같은 기기가 연달아 등록하는 것을 막는 간격

export function createRankingServer(ranking) {
  const lastSubmit = new Map(); // deviceId → 시각

  const send = (res, status, data) => {
    res.writeHead(status, {
      'Content-Type': 'application/json; charset=utf-8',
      'Access-Control-Allow-Origin': '*',
      'Access-Control-Allow-Headers': 'Content-Type',
      'Access-Control-Allow-Methods': 'GET, POST, OPTIONS',
    });
    res.end(JSON.stringify(data));
  };

  const readBody = (req) => new Promise((resolve, reject) => {
    let size = 0;
    const chunks = [];
    req.on('data', (chunk) => {
      size += chunk.length;
      if (size > BODY_MAX) { reject(new Error('too large')); req.destroy(); return; }
      chunks.push(chunk);
    });
    req.on('end', () => resolve(Buffer.concat(chunks).toString('utf8')));
    req.on('error', reject);
  });

  return createServer(async (req, res) => {
    const url = new URL(req.url, 'http://localhost');
    try {
      if (req.method === 'OPTIONS') return send(res, 204, {});
      if (url.pathname === '/api/health' && req.method === 'GET') return send(res, 200, { ok: true });

      if (url.pathname === '/api/rankings' && req.method === 'GET') {
        const limit = Math.min(LIMIT_MAX, Math.max(1, Number.parseInt(url.searchParams.get('limit') ?? '', 10) || LIMIT_MAX));
        return send(res, 200, await ranking.list(limit, url.searchParams.get('deviceId') ?? ''));
      }

      if (url.pathname === '/api/rankings' && req.method === 'POST') {
        let body;
        try { body = JSON.parse(await readBody(req)); } catch { return send(res, 400, { error: 'invalid JSON' }); }
        const { error, value } = validateSubmission(body);
        if (error) return send(res, 400, { error });
        const now = Date.now();
        if (now - (lastSubmit.get(value.deviceId) ?? 0) < SUBMIT_GAP_MS) return send(res, 429, { error: 'too many requests' });
        lastSubmit.set(value.deviceId, now);
        return send(res, 200, await ranking.submit(value, now));
      }

      return send(res, 404, { error: 'not found' });
    } catch (e) {
      console.error(e);
      return send(res, 500, { error: 'server error' });
    }
  });
}

// node server.js 로 직접 실행했을 때만 서버를 띄운다 (테스트는 createRankingServer 를 가져다 쓴다)
if (process.argv[1] && fileURLToPath(import.meta.url) === process.argv[1]) {
  const here = dirname(fileURLToPath(import.meta.url));
  let dbUrl = process.env.TURSO_DATABASE_URL;
  if (!dbUrl) {
    const dbPath = process.env.DB_PATH ?? join(here, 'data', 'ranking.db');
    mkdirSync(dirname(dbPath), { recursive: true });
    dbUrl = pathToFileURL(dbPath).href;
  }
  const port = Number(process.env.PORT ?? 3000);
  const host = process.env.HOST ?? '0.0.0.0'; // 같은 와이파이의 다른 PC 에서도 접속할 수 있게
  const ranking = await openRanking(dbUrl, process.env.TURSO_AUTH_TOKEN);
  createRankingServer(ranking).listen(port, host, () => {
    console.log(`카페타임 랭킹 서버: http://localhost:${port}  (DB: ${dbUrl.startsWith('file:') ? dbUrl : 'Turso'})`);
  });
}
