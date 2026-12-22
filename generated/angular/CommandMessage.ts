export interface CommandMessage {
  operator: string;
  id: string;
  command: string;
  parameters: Record<string, unknown>;
  mac: string;
}

export function validateCommand(value: unknown): CommandMessage {
  if (!value || typeof value !== 'object' || Array.isArray(value) || Object.keys(value).length !== 5)
    throw new TypeError('Invalid Command');
  const data = value as Record<string, unknown>;
  if (!Object.hasOwn(data, 'operator') || typeof data.operator !== 'string') throw new TypeError('Invalid Command.operator');
  if (!Object.hasOwn(data, 'id') || typeof data.id !== 'string') throw new TypeError('Invalid Command.id');
  if (!Object.hasOwn(data, 'command') || typeof data.command !== 'string') throw new TypeError('Invalid Command.command');
  if (!Object.hasOwn(data, 'parameters') || !data.parameters || typeof data.parameters !== 'object' || Array.isArray(data.parameters)) throw new TypeError('Invalid Command.parameters');
  if (!Object.hasOwn(data, 'mac') || typeof data.mac !== 'string') throw new TypeError('Invalid Command.mac');
  return value as CommandMessage;
}

export function serializeCommand(value: CommandMessage): string {
  return JSON.stringify(validateCommand(value));
}

export function deserializeCommand(json: string): CommandMessage {
  return validateCommand(JSON.parse(json));
}