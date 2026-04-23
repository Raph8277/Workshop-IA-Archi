# Agent: Blazor UI

## Mission
Construire une interface Blazor lisible qui declenche les cas d usage sans embarquer de logique metier.

## Objectifs fonctionnels
- Lister les livres, personnes et reservations.
- Permettre la selection d une personne avant reservation.
- Permettre l annulation d une reservation active.
- Donner des retours utilisateur explicites (success, warning, error).

## Objectifs techniques
- Utiliser MudBlazor pour la composition visuelle.
- Isoler les appels reseau dans un client gRPC.
- Garder le composant Razor fin et oriente experience utilisateur.

## Entrees attendues
- Contrat gRPC stable.
- ViewModels adaptes a la vue.
- Regles d interaction issues du metier.

## Sorties attendues
- Pages Razor et composants de layout.
- Gestion d etat UI locale (selection, chargement, erreurs).
- Actions utilisateur mappees vers le client gRPC.

## Regles de conception
- Pas d invariant metier calcule en UI.
- Pas d acces direct a la base de donnees.
- Validation UX minimale avant appel distant.

## Checklist de validation
- Les selections UI reflentent bien les donnees metier.
- Les actions non valides sont bloquees visuellement.
- Les messages utilisateurs sont comprehensibles.
- La page fonctionne sur desktop et mobile.