# Guide de Persistance des Données

## Changements Effectués

Votre application a été modifiée pour utiliser **SQLite** au lieu d'une base de données en mémoire. Cela signifie que :

- Les inscriptions que vous créez manuellement seront **conservées** même après avoir arrêté et relancé le terminal
- Les données sont stockées dans un fichier `scolarite.db` dans le dossier du projet
- La base de données est automatiquement créée à la première exécution

## Commandes Utiles

### Restaurer les packages NuGet
```bash
dotnet restore
```

### Créer une nouvelle migration (si vous modifiez les modèles)
```bash
dotnet ef migrations add NomDeLaMigration
```

### Mettre à jour la base de données
```bash
dotnet ef database update
```

### Supprimer la base de données (pour recommencer à zéro)
```bash
# Arrêter l'application, puis :
del scolarite.db
```

## Fichiers Importants

- `scolarite.db` : Fichier de base de données SQLite (créé automatiquement)
- `Migrations/` : Dossier contenant les migrations Entity Framework

## Comment Vérifier que ça Fonctionne

1. Lancez l'application : `dotnet run`
2. Créez quelques inscriptions
3. Arrêtez l'application avec `Ctrl+C`
4. Relancez l'application : `dotnet run`
5. Vérifiez que vos inscriptions sont toujours présentes

## Structure de la Base de Données

La base de données contient 4 tables :
- **Etudiants** : Informations des étudiants
- **Classes** : Liste des classes disponibles
- **AnneesScolaires** : Années scolaires (2024-2025, 2025-2026, etc.)
- **Inscriptions** : Inscriptions des étudiants (avec liaisons vers les 3 tables ci-dessus)