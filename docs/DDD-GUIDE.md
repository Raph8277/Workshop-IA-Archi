# DDD Guide — BookReservation

## Vision

Le projet démontre un usage de l'IA **sous contrainte d'architecture**.
Le domaine pilote la conception.
Les agents et skills cadrent la production.

## Bounded Context

Le bounded context est **Book Reservation**.

### Concepts métier

- **Livre** : ressource réservable
- **Personne** : acteur métier qui réserve
- **Réservation** : agrégat qui matérialise l'acte de réservation

## Invariants métier

- un livre indisponible ne peut pas être réservé ;
- un livre ne peut pas avoir plusieurs réservations actives ;
- l'annulation d'une réservation rend le livre de nouveau disponible.

## Couches

- **Domain** : règles métier, agrégats, contrats de repositories
- **Application** : cas d'usage et orchestration métier
- **Infrastructure** : EF Core, SQLite, implémentations techniques
- **Presentation** : gRPC et Blazor

## Pourquoi c'est convaincant en workshop

- le domaine est lisible ;
- le framework ne dicte pas la conception ;
- l'IA est montrée comme **exécutante disciplinée**.
