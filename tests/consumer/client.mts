// Acceptance Test — L2-002, L2-003, L2-004
import assert from 'node:assert/strict';
import { writeFileSync } from 'node:fs';
import { Injector } from '@angular/core';
import { HubConnectionBuilder } from '@microsoft/signalr';
import { MessageClient, provideMessages, deserializeSample, serializeSample, deserializeCommandResponse } from 'tutti-station-messages';

const [, , url, json, response] = process.argv;
const sample = deserializeSample(json);
assert.deepEqual(sample, { label: 'héllo', count: -2147483648, active: true, rate: 1.5 });
writeFileSync('sample.json', serializeSample(sample));
for (const item of [{}, null, { ...sample, label: null }, { ...sample, active: 'false' },
    { ...sample, extra: 1 }, { ...sample, count: 2147483648 }]) {
  assert.throws(() => deserializeSample(JSON.stringify(item)));
}
assert.throws(() => serializeSample({ ...sample, rate: Infinity }));
const connection = new HubConnectionBuilder().withUrl(url).build();
const client = Injector.create({ providers: [provideMessages(connection)] }).get(MessageClient);
const expected = deserializeCommandResponse(response);
let count = 0;
const off = client.onCommandResponse(() => count++);
client.onCommandResponse(value => {
  assert.deepEqual(value, expected);
  count++;
});
connection.on('Delivered', () => {});
await connection.start();
try {
  await connection.invoke('Invalid');
  await client.sendCommandResponse(expected);
  assert.equal(count, 2);
  off();
  await client.sendCommandResponse(expected);
  assert.equal(count, 3);
} finally {
  await connection.stop();
}
