# QL — Grammar, Compiler, Language Server + VS Code Extension

Решение для Visual Studio, которое реализует Language Server Protocol (LSP)
и расширение для VS Code, поддерживающее собственный язык программирования.

## Структура

```
MyLanguageExtension/
├── MyLanguageExtension.sln          # файл решения Visual Studio
├── src/
│   ├── LanguageServer/              # C#-проект — сам Language Server
│   │   ├── LanguageServer.csproj
│   │   ├── Program.cs               # точка входа, запуск LSP-сервера
│   │   ├── LanguageServer.cs        # конфигурация сервера и хендлеров
│   │   ├── Services/
│   │   │   └── TextDocumentService.cs  # хранилище текстов открытых документов
│   │   └── Handlers/
│   │       ├── TextDocumentSyncHandler.cs  # отслеживание изменений в файлах
│   │       ├── CompletionHandler.cs        # автодополнение
│   │       └── HoverHandler.cs             # подсказки при наведении
│   └── VSCodeExtension/             # проект расширения VS Code (TypeScript)
│       ├── package.json             # манифест расширения
│       ├── tsconfig.json
│       ├── language-configuration.json  # скобки, комментарии и т.д.
│       ├── syntaxes/
│       │   └── mylang.tmLanguage.json   # TextMate-грамматика для подсветки
│       └── src/
│           └── extension.ts        # запуск и подключение клиента к серверу
├── tests/
│   └── LanguageServer.Tests/        # MSTest-проект для тестирования
│       ├── LanguageServer.Tests.csproj
│       └── CompletionHandlerTests.cs
└── README.md
```

## Как запустить

### 1. Сборка Language Server

Откройте `MyLanguageExtension.sln` в Visual Studio и соберите проект
`LanguageServer`. Результат — `MyLanguageServer.dll`.

### 2. Сборка VS Code-расширения

```bash
cd src/VSCodeExtension
npm install
npm run compile
```

### 3. Связывание

Скопируйте собранный `MyLanguageServer.dll` (и `logs/` папку) в:

```
src/VSCodeExtension/server/MyLanguageServer.dll
```

Либо укажите путь в настройках VS Code: `mylang.server.path`.

### 4. Отладка расширения

1. Откройте папку `src/VSCodeExtension` в VS Code.
2. Нажмите F5 (Extension Development Host).
3. Создайте файл `test.mylang` — должна заработать подсветка,
   автодополнение и простая диагностика (поиск TODO).

## Что реализовано

| Функция              | Статус          |
|----------------------|-----------------|
| Подсветка синтаксиса | ✅ TextMate       |
| Автодополнение       | ✅ Ключевые слова |
| Hover (подсказки)    | ✅ Заглушка       |
| Диагностика          | ✅ Поиск TODO     |
| Синхронизация текста | ✅ Full sync      |
| Go to Definition     | ❌ Заготовка      |
| Formatting           | ❌ Заготовка      |

## Что можно добавить дальше

- Лексер и парсер → построение AST
- Семантический анализ → реальная диагностика (ошибки типов, необъявленные переменные)
- Symbol table → Go to Definition, Find References
- Code actions → Quick fixes
- Форматирование
- Semantic tokens для более точной подсветки
