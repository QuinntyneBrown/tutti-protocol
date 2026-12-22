import test from 'node:test';
import assert from 'node:assert/strict';
import { once } from 'node:events';
import { createServer } from '../tools/issues-viewer/server.mjs';

test('viewer serves its page, design tokens and numbered issues', async t => {
  const server = createServer();
  server.listen(0, '127.0.0.1');
  await once(server, 'listening');
  t.after(() => server.close());
  const get = route => fetch(`http://127.0.0.1:${server.address().port}${route}`);
  assert.match(await (await get('/')).text(), /Tutti Protocol Issues/);
  const css = await get('/docs/design-system/tokens/tokens.css');
  assert.equal(css.status, 200);
  assert.match(css.headers.get('content-type'), /text\/css/);
  const { issues } = await (await get('/api/issues')).json();
  assert.ok(issues.some(issue => issue.number === '001' && issue.status === 'completed'));
  assert.ok(!issues.some(issue => issue.filename === 'TEMPLATE.md'));
  assert.ok(!(await get('/api/doc?path=../../README.md')).ok);
});

test('viewer resolves protocol documents linked from issues', async t => {
  const server = createServer();
  server.listen(0, '127.0.0.1');
  await once(server, 'listening');
  t.after(() => server.close());
  for (const name of ['README.md', 'commands.md', 'telemetry.md']) {
    const response = await fetch(`http://127.0.0.1:${server.address().port}/api/doc?path=../${name}`);
    assert.equal(response.status, 200);
    assert.equal((await response.json()).path, `docs/${name}`);
  }
});
