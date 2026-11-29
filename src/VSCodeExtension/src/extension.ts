import * as path from 'path';
import * as fs from 'fs';
import { ExtensionContext, workspace, window, OutputChannel } from 'vscode';
import { LanguageClient, LanguageClientOptions, ServerOptions, TransportKind } from 'vscode-languageclient/node';

let outputChannel: OutputChannel;

export function activate(context: ExtensionContext) {
    outputChannel = window.createOutputChannel('MyLang Language Server');
    context.subscriptions.push(outputChannel);

    // Путь к серверу: из настроек или из ./server/ по умолчанию
    const configPath = workspace.getConfiguration('mylang').get<string>('server.path');
    let serverDll = configPath && configPath.length > 0
        ? configPath
        : context.asAbsolutePath(path.join('server', 'MyLanguageServer.dll'));

    if (!fs.existsSync(serverDll)) {
        // Попробуем найти рядом с расширением
        const altPath = path.join(context.extensionPath, 'server', 'MyLanguageServer.dll');
        if (fs.existsSync(altPath)) {
            serverDll = altPath;
        } else {
            outputChannel.appendLine(`[ERROR] Language Server не найден: ${serverDll}`);
            outputChannel.appendLine('Соберите проект LanguageServer и скопируйте MyLanguageServer.dll в src/VSCodeExtension/server/');
            outputChannel.show();
            return;
        }
    }

    // Сервер запускается как dotnet MyLanguageServer.dll
    const serverOptions: ServerOptions = {
        run: {
            command: 'dotnet',
            args: [serverDll],
            transport: TransportKind.stdio
        },
        debug: {
            command: 'dotnet',
            args: [serverDll, '--debug'],
            transport: TransportKind.stdio
        }
    };

    const clientOptions: LanguageClientOptions = {
        documentSelector: [{ scheme: 'file', language: 'mylang' }],
        outputChannel,
    };

    const client = new LanguageClient(
        'mylang',
        'MyLang Language Server',
        serverOptions,
        clientOptions
    );

    client.start().then(() => {
        outputChannel.appendLine('[INFO] Language Server запущен');
    }).catch(err => {
        outputChannel.appendLine(`[ERROR] Не удалось запустить сервер: ${err}`);
        outputChannel.show();
    });

    context.subscriptions.push(client);
}

export function deactivate() {
    // Очистка выполняется автоматически через disposables
}
