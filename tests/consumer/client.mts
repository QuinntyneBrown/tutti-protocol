// Acceptance Test — L2-002, L2-003, L2-004, L2-006, L2-009, L2-010
import assert from 'node:assert/strict';
import { Injector } from '@angular/core';
import { HubConnectionBuilder } from '@microsoft/signalr';
import { type CommandResponseMessage, MessageClient, provideMessages, deserializeCommand, deserializeCommandResponse } from 'tutti-station-messages';

const [, , url, response] = process.argv;
const command = { operator: 'station', command: 'ProbeAgents', id: 'id', mac: 'value', parameters: {} };
assert.deepEqual(deserializeCommand(JSON.stringify(command)), command);
for (const parameters of [null, [], 1]) {
  assert.throws(() => deserializeCommand(JSON.stringify({ ...command, parameters })));
}
const connection = new HubConnectionBuilder().withUrl(url).build();
const client = Injector.create({ providers: [provideMessages(connection)] }).get(MessageClient);
const expected: CommandResponseMessage = deserializeCommandResponse(response);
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
