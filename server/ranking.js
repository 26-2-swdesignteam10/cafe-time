// 카페타임 랭킹 저장소 (SFR-069, 070, ADR-0068, ADR-0069). 기기별 최고 기록 한 줄을 SQLite 에 둔다.
// 원격 배포에서는 Turso(libsql://), 내 PC·테스트에서는 SQLite 파일(file:)·메모리(:memory:)를 같은 코드로 쓴다.
// 순위: 최종 수익이 높은 순, 같으면 먼저 달성한 순.
import { createClient } from '@libsql/client';

export const ENDINGS = ['BarelyKept', 'Settled', 'BelovedCafe']; // 15일을 버틴 엔딩만 (닫힌 카페는 등록하지 않음)
export const NICKNAME_MAX = 10;   // 게임 닉네임 최대 글자 수와 같게 (GAME_DATA.md)
export const PROFIT_MIN = -10_000_000;
export const PROFIT_MAX = 100_000_000;
const DEVICE_ID = /^[A-Za-z0-9-]{8,64}$/;

export async function openRanking(url, authToken) {
  const db = createClient({ url, authToken });
  await db.executeMultiple(`
    CREATE TABLE IF NOT EXISTS records (
      device_id  TEXT PRIMARY KEY,
      nickname   TEXT NOT NULL,
      profit     INTEGER NOT NULL,
      ending     TEXT NOT NULL,
      reputation REAL NOT NULL,
      updated_at INTEGER NOT NULL
    );
    CREATE INDEX IF NOT EXISTS records_order ON records (profit DESC, updated_at ASC);
  `);

  const find = async (deviceId) =>
    (await db.execute({ sql: 'SELECT * FROM records WHERE device_id = ?', args: [deviceId] })).rows[0];
  const rankOf = async (row) => {
    const r = await db.execute({
      sql: 'SELECT COUNT(*) AS n FROM records WHERE profit > ? OR (profit = ? AND updated_at < ?)',
      args: [row.profit, row.profit, row.updated_at],
    });
    return Number(r.rows[0].n) + 1;
  };
  const view = (row, rank) => ({
    rank, nickname: row.nickname, profit: Number(row.profit), ending: row.ending, reputation: Number(row.reputation),
  });

  return {
    // 기기마다 최고 기록만 남긴다. 더 낮은 기록이면 저장하지 않고 기존 순위를 돌려준다
    async submit({ deviceId, nickname, profit, ending, reputation }, now = Date.now()) {
      const old = await find(deviceId);
      const best = !old || profit > Number(old.profit);
      if (best) {
        await db.execute({
          sql: `INSERT INTO records (device_id, nickname, profit, ending, reputation, updated_at)
                VALUES (?, ?, ?, ?, ?, ?)
                ON CONFLICT(device_id) DO UPDATE SET
                  nickname = excluded.nickname, profit = excluded.profit, ending = excluded.ending,
                  reputation = excluded.reputation, updated_at = excluded.updated_at`,
          args: [deviceId, nickname, profit, ending, reputation, now],
        });
      }
      const row = await find(deviceId);
      return { best, record: view(row, await rankOf(row)) };
    },

    async list(limit, deviceId) {
      const [top, count] = await Promise.all([
        db.execute({ sql: 'SELECT * FROM records ORDER BY profit DESC, updated_at ASC LIMIT ?', args: [limit] }),
        db.execute('SELECT COUNT(*) AS n FROM records'),
      ]);
      const me = deviceId ? await find(deviceId) : undefined;
      return {
        total: Number(count.rows[0].n),
        top: top.rows.map((row, i) => view(row, i + 1)),
        me: me ? view(me, await rankOf(me)) : null,
      };
    },

    close: () => db.close(),
  };
}

// 등록 요청 검사. 문제가 있으면 오류 문구, 없으면 정리한 값
export function validateSubmission(body) {
  if (!body || typeof body !== 'object') return { error: 'body must be a JSON object' };
  const { deviceId, profit, ending, reputation } = body;
  const nickname = typeof body.nickname === 'string' ? body.nickname.trim() : '';
  if (typeof deviceId !== 'string' || !DEVICE_ID.test(deviceId)) return { error: 'invalid deviceId' };
  if (nickname.length < 1 || [...nickname].length > NICKNAME_MAX) return { error: 'invalid nickname' };
  if (!Number.isInteger(profit) || profit < PROFIT_MIN || profit > PROFIT_MAX) return { error: 'invalid profit' };
  if (!ENDINGS.includes(ending)) return { error: 'invalid ending' };
  if (typeof reputation !== 'number' || reputation < 1 || reputation > 5) return { error: 'invalid reputation' };
  return { value: { deviceId, nickname, profit, ending, reputation: Math.round(reputation * 10) / 10 } };
}
