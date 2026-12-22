// Acceptance Test
// Traces to: L2-001, L2-002, L2-003, L2-004, L2-005, L2-006, L2-007, L2-008, L2-009, L2-010
// Install the tool and consume both packages outside the repository.
import assert from 'node:assert/strict';
import { execFileSync, spawnSync } from 'node:child_process';
import { cpSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync, existsSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';

const root = mkdtempSync(join(tmpdir(), 'tutti test '));
// A previous run must never satisfy the local package references.
process.env.NUGET_PACKAGES = join(root, 'nuget');
const tool = join(root, 'bin', 'tutti-messages');
const run = (cwd, command, ...args) => execFileSync(command, args, { cwd, stdio: 'inherit', timeout: 120000 });
const read = path => readFileSync(join(root, path), 'utf8');
const write = data => writeFileSync(join(root, 'input.json'), data);
const generate = out => run(root, tool, 'input.json', out);

const files = dir => readdirSync(join(root, dir), { recursive: true, withFileTypes: true })
  .filter(f => f.isFile()).map(f => join(f.parentPath, f.name).slice(join(root, dir).length + 1)).sort();

// L2-010: Verify all declarations, including helpers, for each contract shape.
function checkLayout(dir, messages, mapped) {
  const types = messages.map(name => name + 'Message');
  const packets = mapped.length ? ['CcsdsPacket', 'CcsdsCodec', 'RawObjectConverter',
    ...mapped.map(name => name + 'Packet')] : [];
  const csharp = [...types, ...packets, 'MessageJson', 'MessageClient'].map(t => 'csharp/' + t + '.cs');
  const angularTypes = new Map([...types, 'MessageClient'].map(type => {
    const stem = type.replace(/([A-Z]+)([A-Z][a-z])/g, '$1-$2')
      .replace(/([a-z0-9])([A-Z])/g, '$1-$2').toLowerCase();
    return ['angular/' + stem + '.ts', type];
  }));
  const angular = [...angularTypes.keys()];
  assert.deepEqual(files(dir), [...csharp, ...angular, 'angular/index.ts',
    'angular/package.json', 'csharp/Messages.csproj'].sort());
  for (const path of [...csharp, ...angular]) {
    const source = read(dir + '/' + path);
    const declarations = source.replace(/^import .*$/gm, '');
    const names = [...declarations.matchAll(/\b(?:class|record|interface|enum|struct|type)\s+(\w+)/g)]
      .map(match => match[1]);
    assert.deepEqual(names, [angularTypes.get(path) ?? path.split('/')[1].split('.')[0]], path);
  }
  for (const line of read(dir + '/angular/index.ts').trim().split('\n'))
    assert.match(line, /^export .* from '/);
}

try {
  run('.', 'dotnet', 'pack', 'src/Tutti.Messages.Tool', '-o', root);
  run(root, 'dotnet', 'tool', 'install', 'Tutti.Messages.Tool', '--tool-path', 'bin',
    '--source', root, '--version', '1.3.0');
  const version = () => execFileSync(tool, ['--version'], { encoding: 'utf8' }).trim();
  assert.equal(version(), '1.3.0');

  // L2-001, L2-005
  function reject(...args) {
    const result = spawnSync(tool, args, { cwd: root, encoding: 'utf8' });
    assert.equal(result.status, 1, args.join(' '));
    assert.ok(result.stderr && !result.stderr.includes('secret'));
    assert.ok(!existsSync(join(root, 'bad')));
  }
  reject();
  reject('missing', 'bad');
  const contract = JSON.parse(readFileSync('examples/messages.json'));
  const { apids, ...legacy } = contract;
  const json = changes => JSON.stringify({ ...legacy, ...changes });
  // L2-006
  write(json({ apids: { CommandResponse: 22 } }));
  generate('mapped');
  assert.ok(existsSync(join(root, 'mapped/angular/command-message.ts')));
  checkLayout('mapped', Object.keys(contract.messages), ['CommandResponse']);
  write(json({ messages: { CCSDS: {} }, apids: { CCSDS: 1 } }));
  reject('input.json', 'bad');
  for (const routes of [null, [], { Missing: 1 }, { CommandResponse: 0 }, { CommandResponse: 23 },
      { CommandResponse: 1.1 }, { CommandResponse: '22' }, { CommandResponse: 22, Command: 22 }]) {
    write(json({ apids: routes }));
    reject('input.json', 'bad');
  }
  for (const data of [
    '{secret', ' '.repeat(1048577), json({ extra: 'secret' }), json({ name: '../secret' }),
    json({ version: '01.2.3' }), json({ version: '1.2.3\n' }), json({ version: '1000000.0.0' }),
    json({ messages: { Test: { constructor: 'integer' } } }),
    json({ messages: { Test: { id: 'string', iD: 'string' } } }),
    json({ messages: {} }), json({ messages: { Test: { a: 'secret' } } }),
    json({ messages: { Test: {}, TEST: {} } }), json({ messages: { A: { bad_name: 'string' } } }),
    json({ name: 'A'.repeat(65) }), json({}).replace('{', '{"name":"secret",'),
    json({ messages: Object.fromEntries(Array.from({ length: 257 }, (_, i) => ['A'+i, {}])) }),
    json({ messages: { A: Object.fromEntries(Array.from({ length: 65 }, (_, i) => ['a'+i, 'number'])) } })
  ]) {
    write(data);
    reject('input.json', 'bad');
  }
  write(json({ version: '2.0.0', messages: { Ping: {} } }).padEnd(1048576));
  reject('input.json', 'input.json');
  assert.equal(read('input.json').length, 1048576);
  generate('next');
  assert.match(read('next/csharp/Messages.csproj'), /<Version>2.0.0<\/Version>/);
  assert.equal(JSON.parse(read('next/angular/package.json')).version, '2.0.0');
  assert.equal(version(), '1.3.0');
  checkLayout('next', ['Ping'], []);
  // L2-009
  write(JSON.stringify(contract));
  generate('station');
  checkLayout('station', Object.keys(contract.messages), Object.keys(apids));
  for (const path of files('station')) {
    assert.equal(read('station/' + path), readFileSync('generated/' + path, 'utf8'), path);
  }
  write(json({ version: '1.2.3', apids, messages: { ...contract.messages, Sample: {
    label: 'string', count: 'integer', active: 'boolean', rate: 'number'
  }, Ping: {}, HTTPStatus: {} } }));
  generate('out');
  generate('copy');
  checkLayout('out', [...Object.keys(contract.messages), 'Sample', 'Ping', 'HTTPStatus'], Object.keys(apids));
  reject('input.json', 'next');
  assert.equal(JSON.parse(read('next/angular/package.json')).version, '2.0.0');
  assert.deepEqual(files('out'), files('copy'));
  for (const path of files('out')) assert.equal(read('out/'+path), read('copy/'+path));
  console.log('Contract and output checks passed');

  // L2-002, L2-003, L2-004
  run(root, 'dotnet', 'pack', 'out/csharp', '-o', root);
  const angular = join(root, 'out/angular');
  run(angular, 'npm', 'install', '--no-audit', '--no-fund');
  run(angular, 'npm', 'pack', '--pack-destination', root);
  for (const [folder, version] of [['scalars', '1.2.3'], ['consumer', contract.version]]) {
    const app = join(root, folder);
    const feed = folder === 'scalars' ? root : join(process.cwd(), 'generated/packages');
    if (folder === 'scalars') {
      for (const file of ['Consumer.csproj', 'package.json', 'PacketTests.cs'])
        cpSync(join('tests/consumer', file), join(app, file));
    }
    cpSync('tests/' + folder, app, { recursive: true });
    run(app, 'dotnet', 'add', 'package', 'Tutti.Station.Messages', '--version', version, '--no-restore');
    run(app, 'dotnet', 'restore', '-p:RestoreAdditionalProjectSources=' + feed);
    run(app, 'npm', 'install', '--no-audit', '--no-fund', join(feed, 'tutti-station-messages-' + version + '.tgz'),
      '@angular/core@21', '@microsoft/signalr@10', 'typescript@5.9', '@types/node@24');
    run(app, 'npm', 'exec', '--', 'tsc', '--strict', '--module', 'nodenext', '--target', 'es2022', 'client.mts');
    run(app, 'dotnet', 'run', '--no-restore');
  }
} finally {
  rmSync(root, { recursive: true, force: true });
}
