# Device Service Center

[![CI](https://github.com/ardazeybek-dev/cihaz-servis-merkezi/actions/workflows/ci.yml/badge.svg)](https://github.com/ardazeybek-dev/cihaz-servis-merkezi/actions/workflows/ci.yml)

Warranty, service and training portal for measuring devices, built with **ASP.NET Core 10 (Razor Pages), MS SQL Server and EF Core** and ready for IIS/Plesk hosting. All data is fictional. The user interface is in Turkish.

**[Live demo](https://cihaz-servis-merkezi.onrender.com)** (free server, the first page can take a minute) · [2-minute walkthrough video](https://github.com/ardazeybek-dev/cihaz-servis-merkezi/releases/tag/tanitim) · [Türkçe README](README.tr.md)

[![Walkthrough video](docs/tanitim.jpg)](https://github.com/ardazeybek-dev/cihaz-servis-merkezi/releases/tag/tanitim)

## Features

| Area | What it does |
|---|---|
| **Warranty lookup** `/garanti` | Model and warranty status by serial number. Input is normalised (`dmo a240 0001` → `DMO-A240-0001`), no personal data is returned, requests are rate limited per IP, and the query log stores an HMAC digest instead of the IP. |
| **Service request** `/servis/talep` | Form without sign-in, up to 3 attachments validated by **file signature** rather than extension, privacy-notice consent stored with version and time, collision-free ticket numbers (`SR-2026-000001`), assignment rules and a confirmation e-mail. |
| **Status lookup** `/servis/durum` | Ticket number + last 4 phone digits → timeline, next step and a business-day estimate. **15-minute lockout after 5 failed attempts.** |
| **Back office** `/yonetim` | Ticket queue with filters, validated status transitions, customer-visible and internal notes, certificate revocation, and an **append-only audit log** enforced by a database trigger. |
| **Customer panel** `/musteri/cihazlar` | Devices of the signed-in organisation. Another organisation's device returns **404** (object-level authorisation). |
| **Training** `/egitim` | Signed, short-lived HLS streams, a **player that cannot be skipped ahead**, watch time verified on the server, server-side quiz scoring, and **PDF certificates** with a QR code and a public verification page. |

Background jobs run on Hangfire: e-mails are queued and expired lockouts are cleaned hourly.

## Tech stack

ASP.NET Core 10 Razor Pages · EF Core 10 (SQL Server) · cookie authentication with role policies · Hangfire · MailKit · QuestPDF · QRCoder · hls.js · Serilog · xUnit · Testcontainers · Playwright · axe-core

## Folder layout

```
src/
  CihazServis.Application     Business rules: entities, warranty, tickets, training, quiz, certificates
  CihazServis.Infrastructure  EF Core (DbContext, migrations, demo data), e-mail, file storage, PDF, HMAC
  CihazServis.Web             Razor Pages, REST API (/api/v1), security headers, rate limits, Hangfire
tests/
  CihazServis.Tests           Unit and integration tests against a real SQL Server container
  CihazServis.E2E             Playwright end-to-end tests, WCAG 2.1 AA and 320 px checks
scripts/                      Demo video generation and the IIS/Plesk publish package
deploy/                       Docker demo on a Linux server: compose, Caddy, nightly reset
```

## Run locally

Requirements: .NET 10 SDK, Docker, ffmpeg (training videos only), Google Chrome (E2E tests only).

```bash
docker compose up -d --wait          # SQL Server 2022 + smtp4dev (UI on http://localhost:5025)
dotnet tool restore
bash scripts/medya-uret.sh           # creates 3 demo training videos in media/
ASPNETCORE_ENVIRONMENT=Development dotnet run --project src/CihazServis.Web
```

Migrations and demo data are applied on startup. The app opens on http://localhost:5080.

**Demo accounts** (password for all: `Demo.2026!`)

| Account | Role |
|---|---|
| `musteri@ornek-klinik.test` | Customer |
| `musteri@ornek-spor.test` | Customer of another organisation |
| `personel@servis.test` | Service staff |
| `yonetici@servis.test` | Administrator |

Demo serial numbers: `DMO-A240-0001` (under warranty), `DMO-A230-0002` (expired). Demo ticket: `SR-2026-000001`, last 4 phone digits `1234`.

## Tests

```bash
dotnet test tests/CihazServis.Tests   # unit + integration, needs Docker
dotnet test tests/CihazServis.E2E     # browser tests, run scripts/medya-uret.sh first
```

GitHub Actions builds with warnings as errors, checks for vulnerable packages and pending model changes, and runs all tests.

## Configuration

Secrets are never stored in the repository. They are passed as environment variables (`__` instead of `:`).

| Name | Description |
|---|---|
| `ConnectionStrings__Veritabani` | SQL Server connection string |
| `Guvenlik__IpOzetAnahtari` | HMAC key for IP digests (min. 16 characters) |
| `Guvenlik__MedyaImzaAnahtari` | HMAC key that signs video URLs (min. 16 characters) |
| `Guvenlik__VekilSunucular__0` | IP of the reverse proxy in front of the app |
| `Uygulama__GenelAdres` | Public address used in QR codes and e-mails |
| `Eposta__*` | SMTP settings: `Sunucu`, `Port`, `Guvenlik`, `Kullanici`, `Sifre`, `Gonderen`, `GonderenAd` |
| `Depolama__Klasor`, `Medya__Klasor` | Attachment and training video folders, outside the web root |

The full variable list, IIS/Plesk installation, the Render and Linux/Docker deployments, security notes, image credits and known pitfalls are in the [Turkish README](README.tr.md).
