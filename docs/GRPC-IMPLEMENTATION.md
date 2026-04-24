# Guide d implementation gRPC - BookReservation

## 1. Pourquoi gRPC dans ce projet
- Contrat fort et explicite via protobuf.
- Excellentes performances pour echanges backend/frontend.
- Bonne lisibilite des cas d usage exposes.

## 2. Demarche de mise en place

## Etape 1 - Definir le contrat metier expose
- Identifier les use cases: GetLivres, GetPersonnes, GetReservations, ReserveBook, CancelReservation.
- Definir les messages de requete/reponse dans le proto.
- Stabiliser les noms de champs et les types.

## Etape 2 - Creer le proto
- Fichier source: src/BookReservation.Presentation.Grpc/Protos/bookreservation.proto
- Definir le service BookReservationService et ses RPC.
- Ajouter les messages Item/Collection et commandes de reservation.

## Etape 3 - Generer code serveur/client
- Cote serveur: projet Presentation.Grpc reference Grpc.AspNetCore.
- Cote client: projet Frontend.Blazor reference Grpc.Net.Client + proto en mode client.
- Build genere les classes C# depuis le proto.

## Etape 4 - Implementer le service serveur
- Service gRPC recoit la requete transport.
- Mapping vers facade Application (commands/DTO).
- Mapping retour vers messages protobuf.
- Gestion des erreurs metier sans injecter de logique metier supplementaire.

## Etape 5 - Configurer l hebergement
- Kestrel configure en HTTP/2 TLS.
- URL gRPC exposee en HTTPS.
- DI configuree pour facade Application + repositories Infrastructure.

## Etape 6 - Implementer le client Blazor
- BookReservationGrpcClient cree un channel vers le serveur gRPC.
- La page Home appelle le client pour lecture et commandes.
- La UI affiche les retours et gere les erreurs utilisateur.

## 3. Architecture de mapping

```mermaid
flowchart LR
    UI[Home.razor] --> Client[BookReservationGrpcClient]
    Client --> ProtoReq[Messages Proto Request]
    ProtoReq --> Svc[BookReservationGrpcService]
    Svc --> Facade[IBookReservationFacade]
    Facade --> Domain[Domain + Invariants]
    Facade --> Repo[Repositories]
    Repo --> DB[(SQLite)]
    Facade --> Svc
    Svc --> ProtoRes[Messages Proto Response]
    ProtoRes --> UI
```

## 4. Bonnes pratiques appliquees
- Le service gRPC reste un adaptateur fin.
- Les invariants sont dans Domain (aggregate Reservation).
- Les cas d usage sont centralises dans Application facade.
- Le client UI ne connait pas EF Core ni Domain internals.

## 5. Erreurs frequentes et prevention
- Erreur: mettre de la logique metier dans le service gRPC.
  Prevention: deleguer toute decision a Application/Domain.
- Erreur: proto instable et breaking changes.
  Prevention: versionner le contrat et evoluer de facon additive.
- Erreur: couplage direct UI -> base.
  Prevention: imposer le passage par gRPC.

## 6. Validation de bout en bout
- Build solution.
- Demarrage profil backend + frontend.
- Test manuel: lister livres/personnes, reserver, annuler.
- Verifier propagation des erreurs metier dans l UI.

## 7. Evolutions recommandees
- Ajouter deadlines/cancellation tokens sur appels client.
- Ajouter interceptors pour logs/traces/correlation id.
- Ajouter authN/authZ et policy based access.
- Ajouter tests d integration gRPC serveur + client.