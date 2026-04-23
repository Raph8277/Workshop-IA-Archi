# Skill: Git Branching Policy

## But
Definir et appliquer une politique de branching claire pour reduire les conflits et accelerer les integrations.

## Capacites
- Nommage standard des branches.
- Regles de duree de vie des branches.
- Strategie de synchronisation avec main.

## Entrees
- Type de travail (feature, fix, chore, release, hotfix).
- Ticket ou issue de reference.
- Regles de protection de branche.

## Sorties
- Convention de nommage.
- Regles de merge/rebase.
- Checklist avant ouverture de PR.

## Convention recommandee
- feature/<ticket>-<short-name>
- fix/<ticket>-<short-name>
- chore/<short-name>
- release/<version>
- hotfix/<version>-<short-name>

## Criteres de qualite
- Branches courtes et ciblees.
- Synchronisation reguliere avec main.
- Pas de travaux heterogenes dans une meme branche.