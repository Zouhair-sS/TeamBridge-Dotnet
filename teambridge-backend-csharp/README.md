# TeamBridge - Backend ASP.NET Core

API REST en C# (.NET 10) qui remplace le backend Spring Boot. Elle garde les mêmes routes, le même port (8081) et le même format JSON : le front Angular fonctionne sans modification.

## Prérequis

- SDK .NET 10
- MySQL 8

## 1. Préparer la base

Dans MySQL, avec un compte administrateur :

```sql
CREATE DATABASE teambridge_cs CHARACTER SET utf8mb4;
GRANT ALL PRIVILEGES ON teambridge_cs.* TO 'ISMAIL'@'localhost';
```

La connexion se règle dans `TeamBridge.Api/appsettings.Development.json`. L'ancienne base `teambridge_db` n'est pas touchée.

## 2. Lancer l'API

Arrêter d'abord Spring Boot, qui utilise le même port.

```bash
cd TeamBridge.Api
dotnet run
```

Au premier démarrage, les tables et les données de démonstration sont créées. Swagger : http://localhost:8081/swagger

## 3. Lancer le front

```bash
cd teambridge-frontend
ng serve
```

## Comptes de démonstration

| Rôle | Email | Mot de passe |
|---|---|---|
| ADMIN | admin@teambridge.ma | admin123 |
| RESPONSABLE | sara.bennani@teambridge.ma | password123 |
| MEMBRE | amine.tazi@teambridge.ma | password123 |

## Structure

| Dossier | Rôle |
|---|---|
| `Controllers` | Routes HTTP et rôles autorisés |
| `Services` | Règles métier |
| `Repositories` | Requêtes EF Core |
| `Entities` | Classes du domaine et énumérations |
| `DTOs` | Données reçues et renvoyées |
| `Data` | `AppDbContext` et données de démonstration |
| `Migrations` | Création des tables |
| `Security` | JWT et utilisateur connecté |
| `Middleware` | Erreurs, validation, transactions |
| `Serialization` | Format JSON et Swagger |

## Modifier la base après un changement d'entité

```bash
dotnet tool install --global dotnet-ef --version 9.0.0
dotnet ef migrations add NomDuChangement
dotnet run
```

## Avant une mise en ligne

Définir `ConnectionStrings__Default` et `Jwt__Secret` en variables d'environnement. `appsettings.Development.json` ne sert qu'en local.
