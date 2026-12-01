# BindOpen.Plus

![BindOpen logo](https://storage.bindopen.org/ress/img/logos/logo_bindopen.png)

[![NuGet](https://img.shields.io/nuget/v/BindOpen.Plus.svg?style=flat-square)](https://www.nuget.org/packages/BindOpen.Plus)
[![NuGet Downloads](https://img.shields.io/nuget/dt/BindOpen.Plus.svg?style=flat-square)](https://www.nuget.org/packages/BindOpen.Plus)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=flat-square)](https://github.com/bindopen/BindOpen.Plus/blob/master/LICENSE)

**BindOpen.Plus** extends the BindOpen ecosystem with ready-to-use business and integration modules built on top of **BindOpen.Kernel**. It provides higher-level connectors, database adapters, dynamic forms, messaging and email providers, Business Process Management (BPM) workflow engines, and cross-platform Data Transfer Objects (DTOs).


## What's Inside

### .NET Solutions

| Solution | Description |
|----------|-------------|
| **[Bpm](https://github.com/bindopen/BindOpen.Plus/blob/master/docs/Bpm.md)** | Business Process Management (BPM) engine: process definitions, steps, transitions, workflow execution, and DTO serialization. |
| **[Commands](https://github.com/bindopen/BindOpen.Plus/blob/master/docs/Commands.md)** | Command framework: command definitions, argument parsing, execution pipelines, and CLI / task handlers. |
| **[Databases](https://github.com/bindopen/BindOpen.Plus/blob/master/docs/Databases.md)** | Database abstractions, connection management, query execution, and relational provider connectors (SQL Server, PostgreSQL, MySQL). |
| **[Forms](https://github.com/bindopen/BindOpen.Plus/blob/master/docs/Forms.md)** | Metadata-driven dynamic forms, field definitions, validation rules, rendering models, and DTO serialization. |
| **[Messages](https://github.com/bindopen/BindOpen.Plus/blob/master/docs/Messages.md)** | Messaging framework: structured messages, templates, attachments, and email/notification delivery channels. |

### JavaScript / TypeScript Package

| Package | Description |
|---------|-------------|
| `@bindopen/plus-dtos` | Strongly-typed DTO definitions and models for JavaScript/TypeScript consumers (ESM + CJS), with `./forms`, `./messages`, and `./workflows` subpath exports. |


## Requirements

- **.NET 11.0** SDK or later
- **[BindOpen.Kernel](https://github.com/bindopen/BindOpen.Kernel)** core packages
- [NuGet](https://www.nuget.org) package manager
- [Node.js](https://nodejs.org) + [npm](https://www.npmjs.com) *(optional, for the TypeScript DTO package)*


## Quick Start

### Loading BindOpen.Plus Extensions

Register **BindOpen.Plus** assemblies into a `BindOpen.Kernel` scope to discover connectors, tasks, and script functions automatically:

```csharp
using BindOpen.Scoping;

var scope = BdoScoping.NewScope()
    .LoadExtensions(q => q.AddAllAssemblies());

```

### Databases

Configure and use database connectors through metadata-driven definitions:

```csharp
using BindOpen.Data;
using BindOpen.Databases;
using BindOpen.Scoping;

var connectorMeta = BdoData.NewObject()
    .WithDataType(BdoExtensionKinds.Connector, "databases.sqlserver$sqlServerConnector")
    .WithProperties(("connectionString", "Server=localhost;Database=BindOpenDb;Trusted_Connection=True;"));

var connector = scope.CreateConnector<IBdoDbConnector>(connectorMeta);
await connector.ConnectAsync(CancellationToken.None);

```

### Dynamic Forms

Define structured forms with typed fields and serialize them to JSON or XML:

```csharp
using BindOpen.Data;
using BindOpen.Forms;
using BindOpen.Forms.Dtos;

var form = BdoForms.NewForm("user-registration")
    .WithTitle("User Registration")
    .WithFields(
        BdoForms.NewField("email", DataValueTypes.Text).AsRequired(),
        BdoForms.NewField("age", DataValueTypes.Integer)
    );

form.ToDto().SaveJson("registration-form.json");

```

### Messaging

Build and dispatch structured messages using configured mail or messaging connectors:

```csharp
using BindOpen.Messages;

var message = BdoMessages.NewMessage("welcome-notification")
    .WithSubject("Welcome to BindOpen")
    .WithBody("Your workspace is ready.")
    .WithRecipients("user@example.com");

await scope.SendMessageAsync(message, CancellationToken.None);

```

### BPM Workflows

Define and execute multi-step business workflows backed by `BindOpen.Scoping` tasks:

```csharp
using BindOpen.Bpm;
using BindOpen.Bpm.Dtos;

var workflow = BdoWorkflows.NewWorkflow("approval-flow")
    .WithTitle("Document Approval")
    .WithSteps(
        BdoWorkflows.NewStep("submit").WithNext("review"),
        BdoWorkflows.NewStep("review").WithNext("complete"),
        BdoWorkflows.NewStep("complete")
    );

workflow.ToDto().SaveJson("approval-flow.json");
await scope.ExecuteWorkflowAsync(workflow, CancellationToken.None);

```

### TypeScript / JavaScript

Consume BindOpen.Plus DTOs natively in frontend or Node.js applications:

```ts
import { FormDto } from '@bindopen/plus-dtos/forms';

const form: FormDto = {
  name: 'user-registration',
  title: { en: 'User Registration' },
  fields: [
    { name: 'email', type: 'Text', required: true },
    { name: 'age', type: 'Integer', required: false },
  ],
};

```

## Running Tests

The solution uses **NUnit** across dedicated test projects (`BindOpen.Databases.Tests`, `BindOpen.Forms.Tests`, `BindOpen.Messages.Tests`, `BindOpen.Bpm.Tests`, `BindOpen.IO.Tests`, etc.) covering connectors, JSON/XML DTO round-trip serialization, and workflow execution:

```bash
dotnet test

```

## Ecosystem & Repositories

* **[BindOpen.Kernel](https://github.com/bindopen/BindOpen.Kernel)** — Core data model, scoping, scripting, logging, hosting, relational persistence, and DTOs.
* **[BindOpen.Plus](https://github.com/bindopen/BindOpen.Plus)** — Higher-level extensions, connectors, forms, messages, databases, and BPM workflow modules *(this repository)*.

## Documentation and Further Learning

* **[BindOpen Docs](https://docs.bindopen.org/)** — Tutorials ([Articles](https://docs.bindopen.org/articles)), release notes ([Notes](https://docs.bindopen.org/notes)), and full [API Reference](https://docs.bindopen.org/api).
* **[BindOpen Website & News](https://www.bindopen.org/)** — Product overviews, daily news, and release announcements.

## Feedback & Issues

If you encounter any issues or have feature suggestions, please open a ticket on the [BindOpen.Plus Issue Tracker](https://www.google.com/search?q=https://github.com/bindopen/BindOpen.Plus/issues).

## Donation

Support the development of BindOpen! Donations are optional and greatly appreciated.

## License

This project is licensed under the terms of the MIT License. See the [LICENSE](https://github.com/bindopen/BindOpen.Plus/blob/master/LICENSE) file for details.
