# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

Umbrella is a Windows email client built with a .NET MAUI Blazor Hybrid UI on .NET 11. It syncs the inbox from IMAP, sends mail over SMTP, and keeps a local contact list. This branch (`net11-rewrite`) is a full rewrite of the net8 XAML app on `master`.

## Commands

Run from the repo root (`Umbrella.sln`):

```powershell
dotnet build Umbrella.sln
dotnet run --project src\UI\MauiClientApp\MauiClientApp.csproj
```

The app targets `net11.0-windows10.0.19041.0` only. It needs the .NET 11 SDK and the `maui-windows` workload (`dotnet workload install maui-windows`).

Database migrations live in `src\External\Persistence\Migrations`. Migrations apply on startup (`MauiProgram.CreateMauiApp` calls `MigrateDatabaseAsync`). To add one (needs the `dotnet-ef` global tool):

```powershell
dotnet ef migrations add <Name> --project src\External\Persistence\Umbrella.Persistence.csproj --output-dir Migrations
```

There is no test project yet.

## Architecture

Layers, with project references pointing inward:

- `src/Core/Domain` — entities (`UserAccount`, `EmailMessage`, `Contact`), `OutgoingEmail`, and the validation rules. Factories return FluentResults `Result<T>`; entities have private setters.
- `src/Core/Application` — use-case services: `AccountService` (register, sign in, session restore), `MailService` (sync, read, send), `ContactService`. Services are plain classes injected directly; there is no mediator. Also holds the ports (`IMailReceiver`, `IMailSender`, `ISecretProtector`), the repository interfaces, and `SessionService` (in-memory signed-in account).
- `src/External/Persistence` — EF Core 11 with SQLite. `UmbrellaDbContext`, entity configurations, and repositories. Repositories take `IDbContextFactory` and open a short-lived context per call, so they are safe as singletons.
- `src/External/Infrastructure` — Windows-only. MailKit IMAP/SMTP adapters (`ImapMailReceiver`, `SmtpMailSender`), provider endpoints in `MailServerDirectory`, and `DpapiSecretProtector`, which protects the mail password with DPAPI.
- `src/UI/MauiClientApp` — MAUI shell with a `BlazorWebView` hosting Razor components under `Components/Pages`. Components inject the application services directly. `Services/SpeechOutput.cs` wraps text-to-speech.

Wiring happens in `MauiProgram.cs`: `AddApplication()`, `AddInfrastructure()`, `AddPersistence(path)`.

### Mail flow

Sync: `MailService.SyncInboxAsync` reads the stored count, asks `IMailReceiver` for the next page of older messages (`SyncPageSize` = 10), skips duplicates by subject and sent time, then stores the rest. Send: `OutgoingEmail.Create` validates, then `IMailSender` sends. Sent mail is not stored.

Credentials: the stored password is protected with DPAPI. `AccountService` decrypts it only for the duration of one mail operation (`GetCurrentCredentials`).

## Conventions

- Expected failures return `Result`/`Result<T>` from FluentResults, not exceptions. Exceptions from MailKit are caught in the Infrastructure adapters and converted to failures.
- Central package management: versions live in `Directory.Packages.props`. Add new packages there, then reference them without a version.
- Shared analyzer and language settings are in `Directory.Build.props`.
- Migration-generated files are excluded from two analyzer rules by `src/External/Persistence/.editorconfig`.
