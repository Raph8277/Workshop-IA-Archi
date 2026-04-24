# C4 Model Detaille - BookReservation

## 1. Objectif du systeme
Le systeme BookReservation permet de reserver et annuler la reservation de livres via une interface web Blazor, avec un backend gRPC appuye sur une architecture DDD en couches.

## 2. Niveau C1 - System Context

### Acteurs
- Utilisateur metier: consulte les livres, choisit une personne, cree/annule des reservations.
- Operateur technique: deploie, supervise et maintient le systeme.

### Systeme externe
- Aucun systeme tiers obligatoire dans cette version.

```mermaid
graph LR
    User[Utilisateur metier] --> System[BookReservation]
    Ops[Operateur technique] --> System
```

## 3. Niveau C2 - Containers

### Vue generale
Le systeme est compose de 5 conteneurs applicatifs.

1. Frontend Blazor
2. Presentation gRPC
3. Application Layer
4. Domain Layer
5. Infrastructure EF Core + SQLite

```mermaid
graph TD
    U[Utilisateur] --> B[Frontend Blazor]
    B --> G[gRPC Presentation]
    G --> A[Application]
    A --> D[Domain]
    A --> I[Infrastructure EF Core]
    I --> DB[(SQLite)]
```

### Responsabilites par conteneur

#### Frontend Blazor
- Affiche livres, personnes et reservations.
- Demande une selection explicite de personne.
- Appelle les RPC via client gRPC.
- N applique aucune regle metier critique.

#### Presentation gRPC
- Expose les endpoints RPC.
- Mappe messages protobuf vers commandes/requetes Application.
- Convertit les erreurs metier vers erreurs transport.

#### Application
- Orchestre les cas d usage.
- Coordonne les repositories.
- Ne contient pas d infrastructure concrete.

#### Domain
- Porte les invariants metier.
- Definie entites, aggregate et exceptions metier.
- Ne depend d aucun detail technique.

#### Infrastructure
- Fournit DbContext et repositories EF Core.
- Persiste les donnees en SQLite.
- Respecte les contrats definis par Domain.

## 4. Niveau C3 - Components

## 4.1 Frontend Blazor
- Home.razor: page principale et actions utilisateur.
- MainLayout.razor: shell UI, providers MudBlazor.
- BookReservationGrpcClient: adapteur de communication RPC.
- ViewModels: projection de donnees pour la vue.

## 4.2 Presentation gRPC
- bookreservation.proto: contrat de service et messages.
- BookReservationGrpcService: service serveur, adaptation transport.
- Program.cs: configuration ASP.NET Core et serveur gRPC.

## 4.3 Application
- IBookReservationFacade: contrat des use cases.
- BookReservationFacade: implementation des use cases.
- Commands: ReserveBookCommand, CancelReservationCommand.
- DTOs: LivreDto, PersonneDto, ReservationDto.

## 4.4 Domain
- Livre: disponibilite d un livre.
- Personne: identite de reservation.
- Reservation (aggregate): creation et annulation avec invariants.
- Repositories interfaces: ILivreRepository, IPersonneRepository, IReservationRepository.
- DomainException: erreurs metier explicites.

## 4.5 Infrastructure
- AppDbContext: model EF Core et tables.
- LivreRepository, PersonneRepository, ReservationRepository: implementations techniques.
- DependencyInjection: composition Infrastructure + Application facade.

## 5. Flux clefs (runtime)

## 5.1 Consultation initiale
1. UI charge livres/personnes/reservations.
2. Client gRPC appelle GetLivres/GetPersonnes/GetReservations.
3. Service gRPC delegue a Application.
4. Application lit via repositories.
5. UI affiche les projections.

## 5.2 Reservation d un livre
1. Utilisateur choisit une personne dans la combobox.
2. UI appelle ReserveBook.
3. Application valide livre + personne + unicite reservation active.
4. Domain cree Reservation et met livre indisponible.
5. Infrastructure persiste.
6. UI rafraichit les listes.

## 5.3 Annulation
1. UI appelle CancelReservation.
2. Application recupere reservation, annule aggregate.
3. Livre repasse disponible.
4. Infrastructure persiste.

## 6. Invariants metier critiques
- Un livre ne peut etre reserve que s il est disponible.
- Une reservation active unique par livre.
- Une reservation deja annulee ne peut pas etre annulee une seconde fois.

## 7. Mapping C4 vers code
- C1/C2: README + docs + architecture solution.
- C3 Domain: src/BookReservation.Domain
- C3 Application: src/BookReservation.Application
- C3 Infrastructure: src/BookReservation.Infrastructure
- C3 gRPC: src/BookReservation.Presentation.Grpc
- C3 UI: src/BookReservation.Frontend.Blazor

## 8. Risques et controles
- Risque: logique metier migre en UI.
  Controle: audits DDD Guardian + revue PR.
- Risque: logique metier migre en gRPC.
  Controle: service gRPC limite a l adaptation.
- Risque: rupture de contrat proto.
  Controle: versionnement et tests de compatibilite client.
- Risque: derive des noms metier.
  Controle: skill Ubiquitous Language Builder.

## 9. Extension roadmap
- Authentification et roles.
- Historisation des evenements de reservation.
- Politique de retry et circuit breaker pour appels gRPC.
- Observabilite complete (logs traces metrics).