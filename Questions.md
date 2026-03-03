# Comment garantissez-vous l’unicité du numéro de dossier ?
Avec un index unique sur MedicalRecordNumber via .IsUnique() dans Data/ApplicationDbContext.cs

# Quelle stratégie utilisez-vous pour les clés primaires ?
Une clé primaire int Id gérée par EF Core, auto-incrémentée par la base.

# Comment validez-vous la date de naissance ?
Avec une validation métier dans Patient via IValidatableObject dans Data/Entities/Patient.cs, qui impose une date dans le passé.

# Quelle relation entre Doctor et Department ?
Relation one-to-many car
un département possède plusieurs médecins
un médecin appartient à un seul département
Fait dans Data/Entities/Doctor.cs et dans Data/Entities/Department.cs

# Quel DeleteBehavior ? Justifiez votre choix.
DeleteBehavior.Restrict, car un médecin doit obligatoirement appartenir à un département.
On évite de supprimer un département qui contient encore des médecins.
Dans Data/ApplicationDbContext.cs on à .OnDelete(DeleteBehavior.Restrict);

# Quelle stratégie de chargement utiliser ?
J’utilise surtout le chargement anticipé (Eager Loading) avec Include et ThenInclude pour charger les données liées en une seule fois.
Pour les statistiques, j’utilise des projections avec Select.

Code concerné :
- Services/DashboardService.cs

# Comment éviter le problème N+1 ?
Je charge directement les relations nécessaires avec Include / ThenInclude, au lieu de faire plusieurs requêtes dans une boucle.

Code concerné :
- Services/DashboardService.cs

# Comment structurer les données pour la vue ?
J’utilise des ViewModels pour envoyer uniquement les données utiles à l’affichage.

Code concerné :
- Models/ViewModels/

# Comparez Eager Loading vs Lazy Loading pour ces cas d’usage
Eager Loading :
- charge tout de suite les données nécessaires
- évite souvent le problème N+1
- bien adapté aux tableaux de bord

Lazy Loading :
- charge les données seulement quand on y accède
- peut provoquer beaucoup de requêtes
- moins adapté ici

Dans ce projet, Eager Loading est plus adapté.

# Quand est-il pertinent d’utiliser des projections ?
Les projections sont utiles quand on ne veut récupérer que les colonnes nécessaires.
C’est très utile pour les statistiques et les listes.

Code concerné :
- Services/DashboardService.cs

# Quel impact sur les performances si on charge toutes les données sans filtre ?
Charger toutes les données sans filtre augmente :
- le temps de réponse
- la mémoire utilisée
- la taille des requêtes SQL

Il faut donc filtrer, projeter et éviter de charger des données inutiles.

# Quels patterns utiliser ?
- Address : type complexe pour factoriser l’adresse
- HospitalStaff : héritage TPH pour le personnel
- Department : relation auto-référencée pour gérer les sous-départements

# Pourquoi utiliser un type complexe pour l’adresse ?
Parce que l’adresse est réutilisée dans plusieurs entités et ne doit pas avoir sa propre table.

Code concerné :
- Data/Entities/Address.cs
- Data/ApplicationDbContext.cs

# Pourquoi choisir TPH pour l’héritage ?
TPH est simple à mettre en place et performant pour un TP.
Tous les types de personnel sont stockés dans une seule table avec une colonne discriminante.

Code concerné :
- Data/Entities/HospitalStaff.cs
- Data/Entities/Doctor.cs
- Data/Entities/Nurse.cs
- Data/Entities/AdministrativeStaff.cs
- Data/ApplicationDbContext.cs

# Comment modéliser la hiérarchie des départements ?
Avec une relation parent / enfants dans Department.

Code concerné :
- Data/Entities/Department.cs
- Data/ApplicationDbContext.cs

# Comment optimiser les recherches de patients par nom ?
J’ajoute un index sur LastName et un index composite sur LastName + FirstName.
J’utilise aussi des requêtes filtrées, par exemple avec StartsWith.

Code concerné :
- Data/ApplicationDbContext.cs
- Services/PatientService.cs

# Comment détecter qu’un patient a été modifié par un autre utilisateur ?
J’ajoute un concurrency token sur Patient.
Au moment de la mise à jour, EF Core compare le token envoyé par le formulaire avec celui présent en base.
Si les deux sont différents, un conflit est détecté.

Code concerné :
- Data/Entities/Patient.cs
- Data/ApplicationDbContext.cs
- Services/PatientService.cs

# Quels index ajouter ?
- index unique sur MedicalRecordNumber
- index sur LastName
- index composite sur LastName + FirstName
- index sur DoctorId + ConsultationDate pour les consultations
- index sur DepartmentId dans le personnel pour les statistiques par département

Code concerné :
- Data/ApplicationDbContext.cs

# Comment nommer la table de liaison ?
Je n’utilise pas une simple table de liaison automatique many-to-many, car la consultation possède ses propres données métier.
J’ai donc créé une vraie entité métier nommée Consultation, et la table s’appelle Consultations.

Code concerné :
- Data/Entities/Consultation.cs
- Data/ApplicationDbContext.cs

# Quelles colonnes supplémentaires sont nécessaires ?
En plus des clés étrangères PatientId et DoctorId, j’ajoute :
- ConsultationDate
- Status
- Notes

Ces colonnes permettent de gérer la planification et le suivi des consultations.

Code concerné :
- Data/Entities/Consultation.cs

# Comment éviter qu'un patient ait deux consultations au même moment avec le même médecin ?
J’utilise un index unique composite sur :
- PatientId
- DoctorId
- ConsultationDate

Cela empêche l’insertion d’une consultation identique au même moment.

Code concerné :
- Data/ApplicationDbContext.cs

# Comment paginer les résultats ?
J’utilise la pagination avec Skip() et Take() dans les requêtes LINQ.
Cela permet de ne charger qu’un nombre limité d’éléments par page.

Code concerné :
- Services/PatientService.cs
- Models/PagedResult.cs

# Comment optimiser les requêtes fréquentes ?
J’optimise les requêtes avec :
- des index sur les colonnes souvent recherchées
- AsNoTracking() pour les lectures seules
- des filtres précis
- des projections quand toutes les colonnes ne sont pas nécessaires

Code concerné :
- Data/ApplicationDbContext.cs
- Services/PatientService.cs
- Services/DashboardService.cs

# Comment éviter de charger des données inutiles ?
J’évite de charger des données inutiles en :
- filtrant les requêtes avec Where()
- utilisant Select() pour projeter seulement les champs utiles
- utilisant Include() uniquement quand c’est nécessaire

Code concerné :
- Services/DashboardService.cs
- Services/PatientService.cs

# Comment optimiser la recherche d’un patient par son numéro de dossier ?
J’utilise un index unique sur MedicalRecordNumber.
Cela rend la recherche rapide et garantit aussi l’unicité.

Code concerné :
- Data/ApplicationDbContext.cs

# Comment lister les consultations d’un médecin pour une date donnée ?
J’utilise une requête filtrée sur DoctorId et sur une plage de dates pour la journée concernée.
Cela permet d’utiliser efficacement l’index sur DoctorId et ConsultationDate.

Code concerné :
- Services/ConsultationService.cs
- Data/ApplicationDbContext.cs

# Comment compter les patients par département ?
Je compte les patients distincts ayant une consultation avec un médecin appartenant à ce département.
Cela passe par les consultations et les médecins liés au département.

Code concerné :
- Services/DashboardService.cs

# Comment testez-vous les conflits de mise à jour ?
Je teste le conflit en ouvrant la modification du même patient dans deux fenêtres.
Le premier enregistrement réussit, et le second déclenche un conflit grâce au ConcurrencyToken.

Code concerné :
- Data/Entities/Patient.cs
- Services/PatientService.cs
- Controllers/PatientsController.cs

# Pourquoi utiliser le Repository Pattern ?
Le Repository Pattern permet d’isoler l’accès aux données EF Core derrière des interfaces.
Ainsi, la logique métier ne dépend pas directement du DbContext.

Code concerné :
- Data/Repositories/

# Pourquoi utiliser un Unit of Work ?
Le Unit of Work centralise SaveChangesAsync et permet de regrouper plusieurs opérations de persistance dans une même unité de travail.

Code concerné :
- Data/Repositories/IUnitOfWork.cs
- Data/Repositories/UnitOfWork.cs

# Pourquoi utiliser l’injection de dépendances ?
L’injection de dépendances permet d’injecter des interfaces plutôt que des implémentations concrètes.
Cela rend le code plus modulaire et plus facile à tester.

Code concerné :
- Program.cs

# Comment tester la logique métier sans base réelle ?
Je teste la logique métier avec des tests unitaires basés sur des mocks des repositories.
Ainsi, les tests ne dépendent pas d’une vraie base de données.

Code concerné :
- DemoMVC.Tests/Services/

# À quoi sert la fabrique de DbContext pour les tests ?
Elle permet de créer un ApplicationDbContext spécifique aux tests, par exemple avec une base en mémoire.
Cela facilite les tests techniques et les tests d’intégration.

Code concerné :
- DemoMVC.Tests/Helpers/TestDbContextFactory.cs