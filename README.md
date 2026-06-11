# 🏆 CAN2025-Maroc-Manager

Application desktop de gestion de la **Coupe d'Afrique des Nations 2025** organisée au **Maroc**.

Développée en **C# Windows Forms (.NET Framework 4.8)** avec une base de données **SQL Server**, elle permet de gérer l'ensemble des entités liées à la compétition : nations, joueurs, encadreurs, hôtels et séjours.

---

## 📋 Fonctionnalités

- **Gestion des Nations** : liste, ajout, modification, consultation et suppression des nations participantes (code, nom, surnom, poule, classement, fédération…)
- **Gestion des Joueurs** : suivi complet des joueurs (nom, prénom, date de naissance, poste, numéro de maillot, club actuel, nation…)
- **Gestion des Encadreurs** : gestion du staff technique associé aux nations
- **Gestion des Hôtels** : répertoire des hôtels d'hébergement (standing, ville, contact…)
- **Gestion des Séjours** : association hôtel ↔ nation avec dates d'arrivée et de départ
- **Authentification** : écran de connexion avec login et mot de passe
- **Recherche / filtrage** : champ de recherche dynamique sur chaque liste

---

## 🛠️ Technologies utilisées

| Composant        | Technologie                        |
|------------------|------------------------------------|
| Langage          | C# (.NET Framework 4.8)            |
| Interface        | Windows Forms (WinForms)           |
| Base de données  | SQL Server (procédures stockées)   |
| IDE              | Visual Studio 2022+                |

---

## 🗄️ Base de données

Le projet inclut :
- `database.sql` — script de création de la base de données et des procédures stockées
- `dbCan2025KK.bak` — sauvegarde SQL Server de la base

### Restauration de la base

1. Ouvrir **SQL Server Management Studio (SSMS)**
2. Clic droit sur *Databases* → *Restore Database…*
3. Sélectionner le fichier `dbCan2025KK.bak`
4. Confirmer la restauration

Ou via le script SQL :
```sql
-- Exécuter database.sql dans SSMS
```

---

## 🚀 Installation et lancement

### Prérequis

- Windows 10/11
- [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48)
- SQL Server (Express ou supérieur)
- Visual Studio 2022 (pour le développement)

### Étapes

1. Cloner le dépôt :
   ```bash
   git clone https://github.com/<votre-compte>/CAN2025-Maroc-Manager.git
   ```

2. Restaurer la base de données (voir section ci-dessus)

3. Configurer la chaîne de connexion dans `mUtilities.cs` :
   ```csharp
   // Adapter le nom du serveur et de la base
   public static string SqlDBConnectionString()
   {
       return "Data Source=NOM_SERVEUR;Initial Catalog=dbCan2025KK;Integrated Security=True;";
   }
   ```

4. Ouvrir `SlnPjrCAN2025Maroc.slnx` dans Visual Studio

5. Compiler et lancer (F5)

---

## 📁 Structure du projet

```
SlnPjrCAN2025Maroc/
├── FrmDemarrage.cs           # Écran de connexion
├── FrmPrincipale.cs          # Fenêtre principale (menu)
├── FrmNationListe/Details    # Gestion des nations
├── FrmJoueurListe/Details    # Gestion des joueurs
├── FrmEncadreurListe/Details # Gestion des encadreurs
├── FrmHotelListe/Details     # Gestion des hôtels
├── FrmSejourListe/Details    # Gestion des séjours
├── FrmUtilisateurListe/Details # Gestion des utilisateurs
├── mUtilities.cs             # Utilitaires (chaîne de connexion…)
├── database.sql              # Script SQL complet
└── dbCan2025KK.bak           # Backup SQL Server
```

---

## ⚠️ Notes

- Ce projet a été réalisé dans un contexte académique/pédagogique.
- La chaîne de connexion et les identifiants de démonstration doivent être modifiés avant tout déploiement.
- Le fichier `.bak` (backup SQL Server) est volumineux ; envisager de l'exclure du dépôt via `.gitignore` et de partager `database.sql` à la place.

---

## 📄 Licence

Projet académique — usage libre à des fins éducatives.
