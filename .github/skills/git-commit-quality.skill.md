# Skill: Git Commit Quality

## But
Ameliorer la qualite des commits pour rendre l historique utile aux revues, audits et debugs.

## Capacites
- Structuration de commits atomiques.
- Ecriture de messages de commit explicites.
- Verification locale avant commit.

## Entrees
- Modifications en cours.
- Conventions de message de commit.
- Regles de tests/lint du projet.

## Sorties
- Suite de commits lisibles et scopes clairs.
- Messages comprehensibles sans contexte oral.
- Historique qui explique le pourquoi, pas juste le quoi.

## Format recommande
- type(scope): short summary
- body: contexte, decision, impact
- footer: refs issue/PR si utile

## Criteres de qualite
- Un commit = une intention technique/fonctionnelle.
- Le message indique la raison du changement.
- Aucun commit de bruit (format global non justifie, debug temporaire).