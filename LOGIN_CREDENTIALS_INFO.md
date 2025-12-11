# Informations de connexion - SP_Emp

## 📋 Résumé

Cette application utilise **ASP.NET Core Identity** pour l'authentification. Les identifiants de connexion sont stockés dans la table `AspNetUsers` de la base de données SQL Server.

## 🔍 Comment trouver les identifiants existants

### Option 1: Vérifier dans la base de données SQL Server

Exécutez cette requête SQL dans SQL Server Management Studio ou Azure Data Studio :

```sql
-- Voir tous les utilisateurs Identity
SELECT 
    Id,
    UserName,
    Email,
    EmailConfirmed,
    LockoutEnabled,
    AccessFailedCount
FROM AspNetUsers;

-- Si vous avez besoin de réinitialiser un mot de passe, vous devrez le faire via l'interface ou créer un nouvel utilisateur
```

**Note**: Les mots de passe sont stockés de manière cryptée (hash) et ne peuvent pas être récupérés en texte clair.

### Option 2: Utiliser l'utilisateur par défaut créé automatiquement

Le code a été modifié pour créer automatiquement un utilisateur admin au démarrage de l'application :

- **Username**: `admin`
- **Password**: `Admin@123`

Cet utilisateur sera créé automatiquement lors du premier démarrage si aucun utilisateur admin n'existe déjà.

## 🛠️ Créer un nouvel utilisateur

### Via l'interface web (recommandé)
1. Créez d'abord un utilisateur via la page d'enregistrement (s'il existe)
2. Ou modifiez le code pour ajouter une page d'enregistrement

### Via SQL (pour réinitialiser un mot de passe)

⚠️ **ATTENTION**: Cette méthode nécessite de générer un hash de mot de passe, ce qui est complexe. Il est préférable d'utiliser l'interface ou le code.

### Via le code (dans Program.cs)

Le code a déjà été modifié pour créer automatiquement un utilisateur admin. Si vous voulez créer d'autres utilisateurs, vous pouvez modifier la section de création d'utilisateur dans `Program.cs`.

## 📝 Configuration actuelle

- **Base de données**: `DB_SPEMP`
- **Serveur**: `DESKTOP-4DEU1LL\SQLEXPRESS`
- **Confirmation d'email**: **Désactivée** (pour faciliter le développement)
- **Exigences de mot de passe**: 
  - Minimum 6 caractères
  - Requiert au moins un chiffre
  - Pas d'exigence de caractères spéciaux (en développement)

## 🔐 Identifiants par défaut

Si l'utilisateur par défaut n'existe pas, il sera créé automatiquement au prochain démarrage :

```
Username: admin
Password: Admin@123
```

## ⚠️ Important

1. **Sécurité**: Changez le mot de passe par défaut en production !
2. **Confirmation d'email**: Actuellement désactivée pour le développement. Activez-la en production.
3. **Table Utilisateur**: La table `Utilisateur` dans la base de données est séparée du système d'authentification Identity et n'est PAS utilisée pour la connexion.

## 🚀 Pour tester la connexion

1. Lancez l'application
2. Accédez à `/Identity/Account/Login`
3. Utilisez les identifiants :
   - Username: `admin`
   - Password: `Admin@123`

Si l'utilisateur n'existe pas encore, il sera créé au premier démarrage.



