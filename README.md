# BookReservation DDD Workshop

Exemple complet de projet **Domain-Driven Design** pour workshop IA sous VS Code avec :

- .NET 10
- C#
- EF Core + SQLite
- gRPC
- Blazor Web App + MudBlazor
- agents et skills GitHub Copilot
- rétrodocumentation C4

## Objectif

Démontrer qu'une IA bien cadrée peut générer et maintenir une architecture propre, lisible et industrialisable.

## Domaine

Une **Personne** peut réserver un **Livre** disponible.
Une **Réservation** possède une date et bloque le livre jusqu'à annulation.

## Structure

```text
.github/
  agents/
  skills/
docs/
src/
  BookReservation.Domain/
  BookReservation.Application/
  BookReservation.Infrastructure/
  BookReservation.Presentation.Grpc/
  BookReservation.Frontend.Blazor/
```

## Démarrage rapide

### 1. Restaurer

```bash
dotnet restore
```

### 2. Lancer le serveur gRPC

```bash
dotnet run --project src/BookReservation.Presentation.Grpc
```

### 3. Lancer le front Blazor

```bash
dotnet run --project src/BookReservation.Frontend.Blazor
```

## Notes workshop

- Le projet est volontairement **pédagogique**.
- Le domaine reste **souverain** : les règles métier sont dans `BookReservation.Domain`.
- La couche Application orchestre les cas d'usage.
- L'infrastructure porte EF Core, SQLite et les implémentations techniques.
- gRPC expose les cas d'usage.
- Blazor consomme le backend sans porter la logique métier.

## Messages clés

- Le DDD protège le métier.
- Les skills réduisent l'ambiguïté technique.
- Les agents apportent l'échelle et la reproductibilité.
- Sans cadre, l'IA accélère le désordre.
- Avec DDD, agents et skills, elle accélère une architecture maîtrisée.
