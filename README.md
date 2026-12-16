# finalboss_Sania

Hotellsystemet-Slutprojekt OOP1 och DB

# Om Projektet

Jag har valt att göra ett hotellsystem som ska användas av hotellpersonalen för att underlätta deras jobb.

Programmet är skrivet i C#
Jag använder MariaDB som databas och Dapper för mina SQL queries

# Funktioner

- Lägga till, ändra och ta bort rum
- Visa lediga och upptagna rum
- Visa och skapa bokningar
- Checka in/ut gäster
- Registrera kunder
- Lägga till och visa recensioner

# Struktur

Jag har valt att dela upp min kod för att få bättre struktur och för att det blir lättare att läsa samt ändra i koden

- Entities - Mina klasser
- Interfaces - Bestämmer vilka metoder mina repositories ska innehålla
- Repositories - Mina SQL queries och kommunikationen med databasen
- BusinessLogic - Regler för systemet
- UI - Menyer och det som visas i konsolen
- Tests - Mina enhetstester

Mitt databasdiagram finns i mappen docs och mina SQL filer finns i mappen database

# Starta programmet

För att starta programmet behövs en anslutning till databasen
Anslutningen anges i en .env-fil med variabeln
HOTELSYSTEM_CONNECTION_STRING

```powershell
dotnet run --project HotelSystem
```

# Tester

Jag har gjort två enhetstester som testar att priset inte får vara negativt samt att avresedatum är efter ankomstdatum

```powershell
dotnet test
```
