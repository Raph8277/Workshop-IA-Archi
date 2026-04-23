# Arborescence Agents et Skills

## 1. Vue d ensemble
Ce document detaille la structure, les responsabilites, les interactions et les regles d activation des agents et skills presents dans le repository.

Objectifs:
- Clarifier qui fait quoi dans la chaine de livraison.
- Rendre explicites les dependances entre agents et skills.
- Standardiser l execution des travaux DDD, gRPC, UI et Git.

## 2. Arborescence

```text
.github/
  agents/
    backend-agent.md
    blazor-agent.md
    ddd-guardian-agent.md
    git-release-agent.md
    git-workflow-agent.md
    grpc-agent.md
    orchestrator.md
    retrodoc-c4.md
  skills/
    blazor.skill.md
    ddd-aggregate.skill.md
    ddd-bounded-context.skill.md
    ddd-layering.skill.md
    ddd-retrodoc.skill.md
    ddd-ubiquitous-language.skill.md
    efcore.skill.md
    git-branching.skill.md
    git-commit-quality.skill.md
    git-pr-hygiene.skill.md
    grpc.skill.md
```

## 3. Carte macro des responsabilites

- Orchestration de bout en bout: orchestrator
- Conception metier et architecture: backend-agent + ddd-guardian-agent
- Exposition applicative: grpc-agent
- Experience utilisateur: blazor-agent
- Retrodocumentation et gouvernance architecture: retrodoc-c4
- Gouvernance Git workflow quotidien: git-workflow-agent
- Gouvernance Git de release/hotfix: git-release-agent

## 4. Agents - detail fonctionnel et technique

## 4.1 orchestrator
- Finalite: pilote la chaine complete de generation de l application.
- Perimetre: coordination multi-couches et ordre d execution.
- Valeur: evite les implementations hors sequence (ex: UI avant domaine).
- Inputs: objectif metier, contraintes d architecture, skills disponibles.
- Outputs: plan execute, coherence globale, livrables alignes.

## 4.2 backend-agent
- Finalite: construit Domain, Application, Infrastructure.
- Perimetre: coeur metier et persistance.
- Valeur: garantit des use cases robustes et testables.
- Inputs: vocabulaire metier, regles de reservation.
- Outputs: aggregates, facade, repositories techniques.

## 4.3 grpc-agent
- Finalite: expose les use cases via RPC.
- Perimetre: contrats proto et service d adaptation.
- Valeur: interface reseau stable entre UI et backend.
- Inputs: commandes/requetes Application.
- Outputs: .proto, service gRPC, mapping transport.

## 4.4 blazor-agent
- Finalite: compose une UI operationnelle et demonstrative.
- Perimetre: pages Razor, composants, interactions utilisateur.
- Valeur: parcours utilisateur clair de bout en bout.
- Inputs: client gRPC, ViewModels.
- Outputs: page de consultation, selection personne, reservation/annulation.

## 4.5 ddd-guardian-agent
- Finalite: controle qualite DDD transverse.
- Perimetre: naming, invariants, dependances, couches.
- Valeur: detection precoce des regressions d architecture.
- Inputs: code des 5 conteneurs.
- Outputs: diagnostics et recommandations de correction.

## 4.6 retrodoc-c4
- Finalite: produit une documentation architecture actionnable.
- Perimetre: vues C1/C2/C3 + mapping code.
- Valeur: facilite onboarding, audit et maintenance.
- Inputs: structure solution + decisions DDD.
- Outputs: documents C4, risques, zones de vigilance.

## 4.7 git-workflow-agent
- Finalite: encadre l usage quotidien de Git.
- Perimetre: branches feature/fix/chore, commits, synchronisation, PR.
- Valeur: historique lisible et integrations plus fluides.
- Inputs: convention de branche, regles equipe, CI.
- Outputs: branches conformes, commits atomiques, PR pretes a review.

## 4.8 git-release-agent
- Finalite: supervise les releases, tags et hotfixes.
- Perimetre: release branches, versioning, changelog, rollback.
- Valeur: livraisons reproductibles et auditables.
- Inputs: strategie de versioning, pipeline release.
- Outputs: tag fiable, notes de release, flux hotfix maitrise.

## 5. Skills - detail fonctionnel et technique

## 5.1 ddd-bounded-context
- Role: delimitation du contexte metier.
- Impact technique: evite collisions semantiques et couplage accidentel.
- Livrables: frontieres, termes pivots, interfaces inter-contextes.

## 5.2 ddd-ubiquitous-language
- Role: normalisation du vocabulaire dans code/docs/tests.
- Impact technique: ameliore lisibilite, reduit ambiguite de nommage.
- Livrables: glossaire et conventions de nommage.

## 5.3 ddd-aggregate
- Role: conception des aggregates et invariants.
- Impact technique: garantit coherence transactionnelle.
- Livrables: aggregate root, operations et garde-fous.

## 5.4 ddd-layering
- Role: enforcement des dependances en couches.
- Impact technique: maintenabilite et testabilite accrues.
- Livrables: regles de reference et checklist d architecture.

## 5.5 efcore
- Role: implementation de la persistance concrete.
- Impact technique: model relationnel stable, requetes maitrisables.
- Livrables: DbContext, mappings Fluent API, repositories.

## 5.6 grpc
- Role: conception contrat RPC et adaptation Application.
- Impact technique: interop frontend/backend, compatibilite de versions.
- Livrables: proto, service, mapping d erreurs.

## 5.7 blazor
- Role: integration experience utilisateur.
- Impact technique: separation stricte UI vs metier.
- Livrables: pages, composants, interactions.

## 5.8 ddd-retrodoc
- Role: retrodocumentation orientee decisions.
- Impact technique: tracabilite architecture et evolution.
- Livrables: vues metier/techniques et mapping domaine -> code.

## 5.9 git-branching
- Role: standardiser la creation et la gestion des branches.
- Impact technique: moins de conflits tardifs, meilleure predictibilite des merges.
- Livrables: convention de nommage, cycle de vie des branches, regles de synchronisation.

## 5.10 git-commit-quality
- Role: augmenter la qualite de l historique Git.
- Impact technique: debug plus rapide, review plus efficace.
- Livrables: structure de commit, conventions de message, hygiene pre-commit.

## 5.11 git-pr-hygiene
- Role: cadrer les pull requests de bout en bout.
- Impact technique: reviews plus courtes, taux de merge plus fiable.
- Livrables: template de PR, checklist CI, protocole de traitement des commentaires.

## 6. Matrice de collaboration

```mermaid
graph LR
    O[orchestrator] --> BC[ddd-bounded-context]
    O --> UL[ddd-ubiquitous-language]
    O --> AG[ddd-aggregate]
    O --> LY[ddd-layering]
    O --> BE[backend-agent]
    BE --> EF[efcore]
    O --> GR[grpc-agent]
    GR --> GS[grpc skill]
    O --> BL[blazor-agent]
    BL --> BS[blazor skill]
    O --> DG[ddd-guardian-agent]
    O --> RD[retrodoc-c4]
    RD --> RS[ddd-retrodoc]

    O --> GW[git-workflow-agent]
    O --> GL[git-release-agent]
    GW --> GB[git-branching]
    GW --> GC[git-commit-quality]
    GW --> GP[git-pr-hygiene]
    GL --> GP
```

## 7. Scenarios d usage recommandes

## 7.1 Livraison d une nouvelle feature
1. Activer orchestrator pour cadrer le flux global.
2. Appliquer ddd-bounded-context + ddd-aggregate + ddd-layering.
3. Produire backend, puis gRPC, puis UI.
4. Lancer ddd-guardian-agent pour audit.
5. Utiliser git-workflow-agent + git skills avant ouverture de PR.
6. Produire la retrodoc C4 avec retrodoc-c4.

## 7.2 Correctif urgent de production
1. Activer git-release-agent pour brancher en hotfix.
2. Limiter le perimetre du changement.
3. Valider via git-pr-hygiene et CI.
4. Tagger la release de correction.
5. Mettre a jour la documentation d impact.

## 7.3 Refonte de contrat gRPC
1. Activer grpc-agent + grpc skill.
2. Verifier la compatibilite ascendante des messages proto.
3. Mettre a jour client Blazor.
4. Revalider l alignement metier via ddd-guardian-agent.

## 8. Regles d activation et priorite

- Priorite 1: skills DDD (cadre metier et couches).
- Priorite 2: agents de generation (backend, grpc, blazor).
- Priorite 3: controle qualite (ddd-guardian-agent).
- Priorite 4: gouvernance Git (workflow/release + skills Git).
- Priorite 5: retrodocumentation (retrodoc-c4, ddd-retrodoc).

## 9. Regles de gouvernance

- Les agents executent, les skills specialisent.
- Un skill ne doit pas contourner les contraintes de couche.
- Toute evolution fonctionnelle doit mettre a jour au minimum: domaine, use case, contrat d exposition, documentation.
- Toute evolution mergee doit respecter les skills Git (branching, commits, PR).
- Toute divergence entre code et docs est consideree comme dette technique.

## 10. Indicateurs de pilotage proposes

- Taux de PR mergees sans retours majeurs.
- Nombre moyen de commits par PR et granularite.
- Taux de rollback post-release.
- Nombre de non-conformites DDD detectees par sprint.
- Delai moyen de mise a jour documentation apres merge.