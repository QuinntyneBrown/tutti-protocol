export interface CommandResponseMessage {
  id: string;
  status: string;
}

export function validateCommandResponse(value: unknown): CommandResponseMessage {
  if (!value || typeof value !== 'object' || Array.isArray(value) || Object.keys(value).length !== 2)
    throw new TypeError('Invalid CommandResponse');
  const data = value as Record<string, unknown>;
  if (!Object.hasOwn(data, 'id') || typeof data.id !== 'string') throw new TypeError('Invalid CommandResponse.id');
  if (!Object.hasOwn(data, 'status') || typeof data.status !== 'string') throw new TypeError('Invalid CommandResponse.status');
  return value as CommandResponseMessage;
}

export function serializeCommandResponse(value: CommandResponseMessage): string {
  return JSON.stringify(validateCommandResponse(value));
}

export function deserializeCommandResponse(json: string): CommandResponseMessage {
  return validateCommandResponse(JSON.parse(json));
}