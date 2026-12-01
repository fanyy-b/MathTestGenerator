# MathTestGenerator

Lokální webová aplikace pro generování matematických pracovních listů, tisk A4 a kontrolu výsledků.

## Požadavky
- .NET 10 SDK
- Volitelně Tesseract OCR (lokální instalace, příkaz `tesseract` v PATH)

## Spuštění
```bash
dotnet run --project src/MathTests.Web
```

Aplikace běží lokálně, nevyžaduje databázi ani cloud. Testy jsou v první verzi uloženy v paměti procesu.

## Funkce
- Odčítání dvou trojciferných čísel, výsledek je vždy nezáporný.
- 1–100 příkladů v testu, bez duplicitních dvojic.
- Tisk pracovního listu A4.
- Ruční zadání výsledků a kontrola správnosti.
- Volitelný lokální OCR adaptér pro Tesseract; rozpoznané odpovědi je nutné ověřit.

## Testy
```bash
dotnet test
```

## Rozšíření
Každý druh testu implementuje `IMathTestGenerator`. Další typy a úrovně obtížnosti lze přidávat samostatnými třídami a registrovat v DI kontejneru. OCR je oddělené rozhraním `IAnswerRecognitionService`.

## Bezpečnost
Určeno pro důvěryhodnou lokální síť. Před vystavením do internetu doplňte autentizaci a další ochrany. Obrázky se nepředávají cloudové službě; OCR, pokud je nainstalováno, běží jako lokální proces.