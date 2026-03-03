# DemoMVC - Système de Gestion Hospitalière

Application ASP.NET Core MVC de gestion hospitalière réalisée avec Entity Framework Core et SQLite.

Le projet couvre les besoins principaux suivants :
- gestion des patients
- gestion des départements
- gestion des médecins et du personnel
- planification et suivi des consultations
- tableaux de bord avec chargement des données liées
- gestion de la concurrence sur la modification des patients
- architecture testable avec repositories, unit of work et tests unitaires

## Fonctionnalités principales

### Patients
- création, modification et suppression
- numéro de dossier unique
- email unique
- validation de la date de naissance
- recherche paginée par nom
- liste alphabétique
- détection des conflits de mise à jour avec `ConcurrencyToken`

### Départements
- nom, localisation et responsable médical
- hiérarchie parent / sous-départements
- adresse de contact factorisée avec un type complexe

### Personnel hospitalier
- héritage TPH avec une classe de base `HospitalStaff`
- `Doctor` : spécialité, numéro de licence
- `Nurse` : service, grade
- `AdministrativeStaff` : fonction

### Consultations
- association entre un patient et un médecin
- date, statut et notes
- contrainte d'unicité sur `(PatientId, DoctorId, ConsultationDate)`
- requêtes optimisées pour les plannings et les statistiques

### Tests
- projet de tests séparé `DemoMVC.Tests`
- tests unitaires xUnit + Moq
- tests de création de patient et de planification de consultation

## Stack technique
- ASP.NET Core MVC
- Entity Framework Core
- SQLite
- xUnit
- Moq

## Architecture

Le projet est organisé de manière simple, avec séparation des responsabilités.

### 1. Couche présentation
- `Controllers/`
- `Views/`
- `Models/ViewModels/`

Cette couche gère l'interface utilisateur MVC, les actions HTTP et l'affichage des données.

### 2. Couche métier
- `Services/`
- `Models/Requests/`

Cette couche contient la logique applicative : création de patient, planification de consultation, chargement des tableaux de bord, pagination, gestion de la concurrence.

### 3. Couche accès aux données
- `Data/ApplicationDbContext.cs`
- `Data/Entities/`
- `Data/Repositories/`
- `Data/DbInitializer.cs`

Cette couche contient :
- les entités EF Core
- la configuration du modèle
- les repositories
- le unit of work
- l'initialisation et le seed de la base

## Patterns utilisés
- **Repository Pattern** : isolation de l'accès à EF Core derrière des interfaces
- **Unit of Work** : centralisation de `SaveChangesAsync`
- **Dependency Injection** : injection des services et repositories dans `Program.cs`
- **TPH (Table Per Hierarchy)** : pour l'héritage du personnel
- **Type complexe** : pour l'adresse réutilisable
- **Relation auto-référencée** : pour la hiérarchie des départements
- **Optimistic Concurrency** : avec `ConcurrencyToken` sur `Patient`

## Structure simplifiée

```text
DemoMVC/
├── Controllers/
├── Data/
│   ├── Entities/
│   ├── Repositories/
│   ├── ApplicationDbContext.cs
│   └── DbInitializer.cs
├── Models/
│   ├── Requests/
│   └── ViewModels/
├── Services/
├── Views/
├── Program.cs
└── appsettings.json

DemoMVC.Tests/
├── Helpers/
└── Services/
```

## Prérequis
- .NET SDK 10.0
- SQLite

## Installation

### 1. Cloner le projet
```bash
git clone <url-du-repo>
cd DemoMVC
```

### 2. Restaurer les dépendances
Depuis le dossier du projet principal :

```bash
dotnet restore
```

## Configuration

La base de données utilisée est SQLite via la chaîne de connexion `Default` dans `appsettings.json`.

## Base de données, migrations et seed

Le projet utilise Entity Framework Core avec migrations.

### Créer une migration
```bash
dotnet ef migrations add NomDeLaMigration
```

### Appliquer les migrations
```bash
dotnet ef database update
```

### Seed automatique
Au démarrage de l'application, `DbInitializer.SeedAsync(context)` :
- applique les migrations
- insère des données de démonstration si la base est vide

Données de test créées automatiquement :
- départements
- médecins
- infirmiers
- personnel administratif
- patients
- consultations

## Lancement de l'application

Depuis le dossier `DemoMVC` :

```bash
dotnet run
```

L'application démarre ensuite sur une URL locale du type :

```text
https://localhost:xxxx
```

## Pages utiles pour les tests manuels

Exemples de routes :

```text
/Dashboard/Patient/1
/Dashboard/Doctor/1
/Dashboard/Departments
/Patients/Edit/1
```

## Exécution des tests

Depuis le dossier du projet de test :

```bash
cd ../DemoMVC.Tests
dotnet test
```

Les tests couvrent notamment :
- la création d'un patient
- la vérification des doublons métier
- la planification d'une consultation
- la détection d'un conflit de rendez-vous
