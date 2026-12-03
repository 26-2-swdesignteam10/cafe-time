// 실행: node --test   (server 폴더에서)
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { openRanking } from './ranking.js';
import { createRankingServer } from './server.js';

async function withServer(fn) {
  const ranking = await openRanking(':memory:');
  const server = createRankingServer(ranking);
  await new Promise((r) => server.listen(0, '127.0.0.1', r));
  const base = `http://127.0.0.1:${server.address().port}`;
  try { await fn(base, ranking); } finally { server.close(); ranking.close(); }
}

const entry = (over = {}) => ({
  deviceId: 'device-0001', nickname: '카페사장', profit: 300000, ending: 'Settled', reputation: 4.2, ...over,
});

const post = (base, body) => fetch(`${base}/api/rankings`, {
  method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body),
});

test('등록하면 순위와 함께 목록에 나온다', async () => {
  await withServer(async (base) => {
    const res = await post(base, entry());
    assert.equal(res.status, 200);
    const result = await res.json();
    assert.equal(result.best, true);
    assert.equal(result.record.rank, 1);

    const list = await (await fetch(`${base}/api/rankings?deviceId=device-0001`)).json();
    assert.equal(list.total, 1);
    assert.equal(list.top[0].nickname, '카페사장');
    assert.equal(list.me.rank, 1);
  });
});

test('같은 기기는 최고 기록 한 줄만 남는다', async () => {
  await withServer(async (_, ranking) => {
    await ranking.submit(entry({ profit: 500000 }), 1);
    const lower = await ranking.submit(entry({ profit: 100000, nickname: '새이름' }), 2);
    assert.equal(lower.best, false);
    assert.equal(lower.record.profit, 500000);
    assert.equal(lower.record.nickname, '카페사장');
    const higher = await ranking.submit(entry({ profit: 900000 }), 3);
    assert.equal(higher.best, true);
    assert.equal((await ranking.list(50)).total, 1);
  });
});

test('수익 높은 순, 같으면 먼저 달성한 순', async () => {
  await withServer(async (_, ranking) => {
    await ranking.submit(entry({ deviceId: 'device-aaaa', profit: 200000 }), 10);
    await ranking.submit(entry({ deviceId: 'device-bbbb', profit: 800000 }), 20);
    await ranking.submit(entry({ deviceId: 'device-cccc', profit: 200000 }), 5);
    const list = await ranking.list(50, 'device-aaaa');
    assert.deepEqual(list.top.map((r) => r.profit), [800000, 200000, 200000]);
    assert.equal(list.top[1].rank, 2);
    assert.equal(list.me.rank, 3); // 같은 수익이지만 device-cccc 가 먼저
  });
});

test('상위 50명까지만 돌려주고 내 순위는 따로 준다', async () => {
  await withServer(async (base, ranking) => {
    for (let i = 0; i < 60; i++) await ranking.submit(entry({ deviceId: `device-${String(i).padStart(4, '0')}`, profit: i * 1000 }), i);
    const list = await (await fetch(`${base}/api/rankings?limit=999&deviceId=device-0000`)).json();
    assert.equal(list.top.length, 50);
    assert.equal(list.total, 60);
    assert.equal(list.me.rank, 60);
  });
});

test('잘못된 요청은 400', async () => {
  await withServer(async (base) => {
    for (const bad of [
      entry({ deviceId: 'x' }),
      entry({ nickname: '' }),
      entry({ nickname: '열한글자닉네임입니다요' }),
      entry({ profit: 1.5 }),
      entry({ profit: 999_999_999 }),
      entry({ ending: 'ClosedCafe' }),
      entry({ reputation: 9 }),
    ]) assert.equal((await post(base, bad)).status, 400, JSON.stringify(bad));
    const res = await fetch(`${base}/api/rankings`, { method: 'POST', body: '{not json' });
    assert.equal(res.status, 400);
  });
});

test('같은 기기가 너무 빨리 다시 등록하면 429', async () => {
  await withServer(async (base) => {
    assert.equal((await post(base, entry())).status, 200);
    assert.equal((await post(base, entry({ profit: 999999 }))).status, 429);
  });
});
