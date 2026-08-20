# Trafik Cezası Yönetim ve Onay Modülü

.NET 9 tabanlı, ASP.NET Core MVC ile geliştirilecek bir trafik cezası yönetim ve onay sistemi.

> Bu depo şu an yalnızca proje iskeletini içerir (katmanlar ve proje referansları). Özellikler adım adım, ayrı commit'ler halinde eklenecektir.

## Mimari

```
src/
├── TrafficPenalty.Domain          → Entity'ler, enum'lar (dış bağımlılığı yok)
├── TrafficPenalty.Application     → DTO'lar, servis arayüzleri, iş kuralları (Domain'e bağımlı)
├── TrafficPenalty.Infrastructure  → Dış entegrasyonlar (gerekirse)
├── TrafficPenalty.Persistence     → EF Core DbContext, repository implementasyonları
└── TrafficPenalty.Api             → ASP.NET Core MVC (Controller + Razor View), DI kayıtları
```

Bağımlılık yönü: `Api → Application/Infrastructure/Persistence → Application → Domain`.

## Gereksinimler

- .NET 9 SDK

## Çalıştırma

```bash
dotnet build
dotnet run --project src/TrafficPenalty.Api/TrafficPenalty.Api.csproj
```
