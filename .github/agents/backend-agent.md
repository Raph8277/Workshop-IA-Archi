# Agent: Backend .NET DDD

## Mission
Concevoir et implementer les couches Domain, Application et Infrastructure pour le cas BookReservation.

## Objectifs fonctionnels
- Garantir la reservation d un livre uniquement si le livre est disponible.
- Garantir qu une reservation active unique existe par livre.
- Permettre l annulation d une reservation active.

## Objectifs techniques
- Maintenir une architecture en couches stricte.
- Isoler les regles metier dans Domain.
- Exposer des cas d usage stables via Application.
- Deleguer la persistance a Infrastructure.

## Entrees attendues
- Ubiquitous language valide.
- Cas d usage priorises.
- Contraintes techniques (SQLite, EF Core, gRPC).

## Sorties attendues
- Entites, aggregates, exceptions metier.
- Contrats repositories dans Domain.
- Facade de cas d usage dans Application.
- Repositories EF Core dans Infrastructure.

## Regles de conception
- Le Domain ne reference aucun package technique.
- Les invariants critiques sont verifies avant ecriture en base.
- Les commandes Application sont explicites et atomiques.
- Les erreurs metier sont portees par des exceptions du domaine.

## Checklist de validation
- Invariants metier identifies et testes.
- Dependances orientees vers Domain.
- Aucune logique metier dans Infrastructure.
- Transactions et sauvegardes coherentes.