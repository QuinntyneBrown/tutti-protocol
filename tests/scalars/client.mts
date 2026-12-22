// Acceptance Test — L2-002, L2-003, L2-004
import assert from 'node:assert/strict';
import { writeFileSync } from 'node:fs';
import { deserializeSample, serializeSample } from 'tutti-station-messages';

const json = process.argv[2];
const sample = deserializeSample(json);
assert.deepEqual(sample, { label: 'héllo', count: -2147483648, active: true, rate: 1.5 });
writeFileSync('sample.json', serializeSample(sample));
for (const item of [{}, null, { ...sample, label: null }, { ...sample, active: 'false' },
    { ...sample, extra: 1 }, { ...sample, count: 2147483648 }]) {
  assert.throws(() => deserializeSample(JSON.stringify(item)));
}
assert.throws(() => serializeSample({ ...sample, rate: Infinity }));
