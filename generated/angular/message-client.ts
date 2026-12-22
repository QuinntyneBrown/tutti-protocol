import type { Provider } from '@angular/core';
import type { HubConnection } from '@microsoft/signalr';
import { type CommandMessage, validateCommand } from './command-message.js';
import { type CommandResponseMessage, validateCommandResponse } from './command-response-message.js';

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