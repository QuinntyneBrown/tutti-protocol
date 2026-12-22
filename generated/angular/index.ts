import type { Provider } from '@angular/core';
import type { HubConnection } from '@microsoft/signalr';

export interface CommandMessage {
  operator: string;
  id: string;
  command: string;
  parameters: Record<string, unknown>;
  mac: string;
}

function validateCommand(value: unknown): CommandMessage {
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

export interface CommandResponseMessage {
  id: string;
  status: string;
}

function validateCommandResponse(value: unknown): CommandResponseMessage {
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

export class MessageClient {
  constructor(private readonly connection: HubConnection) {}

  sendCommand(value: CommandMessage): Promise<void> {
    return this.connection.invoke<void>('Command', validateCommand(value));
  }

  onCommand(handler: (value: CommandMessage) => void): () => void {
    const receive = (raw: unknown) => {
      let value: CommandMessage;
      try { value = validateCommand(raw); } catch { return; }
      handler(value);
    };
    this.connection.on('Command', receive);
    return () => this.connection.off('Command', receive);
  }

  sendCommandResponse(value: CommandResponseMessage): Promise<void> {
    return this.connection.invoke<void>('CommandResponse', validateCommandResponse(value));
  }

  onCommandResponse(handler: (value: CommandResponseMessage) => void): () => void {
    const receive = (raw: unknown) => {
      let value: CommandResponseMessage;
      try { value = validateCommandResponse(raw); } catch { return; }
      handler(value);
    };
    this.connection.on('CommandResponse', receive);
    return () => this.connection.off('CommandResponse', receive);
  }
}

export function provideMessages(connection: HubConnection): Provider {
  return { provide: MessageClient, useFactory: () => new MessageClient(connection) };
}