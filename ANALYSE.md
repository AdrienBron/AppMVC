# Quels sont les avantages et inconvénients de votre modèle ?
Avantages :
- modèle clair
- contraintes métier respectées
- bonnes performances grâce aux index
- testabilité améliorée
- modèle évolutif

Inconvénients :
- complexité plus élevée
- TPH peut créer une table large
- certaines requêtes statistiques coûtent plus cher
- suppressions plus strictes avec Restrict

# Quelles optimisations feriez-vous si l'hôpital avait 100 000 patients ?
- renforcer les index
- utiliser plus de projections
- utiliser AsNoTracking pour la lecture
- paginer toutes les listes
- limiter les Include
- ajouter du cache
- archiver les anciennes données

# Comment implémenteriez-vous un système de rendez-vous en ligne ?
- ajouter des créneaux disponibles
- réutiliser Consultation pour les rendez-vous
- empêcher les doubles réservations
- ajouter confirmation, annulation et notifications
- sécuriser l’accès patient

# Quel impact sur le modèle si on ajoutait la facturation ?
- ajouter Facture, LigneFacture et Paiement
- relier la facturation aux consultations
- gérer les montants, statuts et paiements
- renforcer la traçabilité et la sécurité