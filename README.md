# MangApp

Application WPF de gestion d'un catalogue et du stock de mangas. La base utilise MariaDB et l'application Windows se connecte directement au serveur configuré dans le code.

## Contenu

- Recherche et consultation des mangas.
- Gestion des comptes avec les rôles `client` et `manager`.
- Suivi des zones et du stock.
- Écrans de statistiques et d'historique.

## Prérequis

### Pour installer et lancer l'application publiée

- Windows 10/11 64 bits.
- Accès réseau à la VM MariaDB sur le port configuré.
- Le compte MariaDB utilisé par l'application doit exister et avoir les privilèges requis sur la base `mangapp`.

La publication actuelle est autonome pour Windows x64 : le PC utilisateur n'a pas besoin d'installer .NET séparément. La publication génère un dossier de fichiers, pas un exécutable autonome unique.

### Pour développer ou publier

- Visual Studio avec la charge de travail **Développement .NET Desktop** et le SDK .NET 10, ou le SDK .NET 10 en ligne de commande.
- Le projet se trouve dans `mangapp/Modele/mangapp.csproj`.

## Installation de la base MariaDB

Connectez-vous au serveur MariaDB avec un compte administrateur. Les commandes suivantes créent une base neuve : elles ne suppriment pas une base existante.

```sql
CREATE DATABASE IF NOT EXISTS mangapp
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;
USE mangapp;
```

Sur une base vide, exécutez le script SQL ci-dessous dans son intégralité. Il correspond aux tables et aux données présentes dans `mangapp_2026-11-10_12-00-01.sql.gz`.

> Le script crée les tables `Editeur` et `Asso_5`, mais le dump ne leur fournit aucune donnée. Il n'y a donc pas encore d'association entre mangas et éditeurs.

```sql
SET FOREIGN_KEY_CHECKS = 0;

CREATE TABLE `Genre` (
  `Id_Genre` int(11) NOT NULL,
  `type` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id_Genre`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Auteur` (
  `Id_Auteur` int(11) NOT NULL,
  `nom` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id_Auteur`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Editeur` (
  `Id_Editeur` int(11) NOT NULL,
  `libelle` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id_Editeur`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Zones` (
  `Id_Zones` int(11) NOT NULL,
  `libelle` varchar(50) DEFAULT NULL,
  `capacité_max` int(11) DEFAULT NULL,
  `Id_Genre` int(11) NOT NULL,
  PRIMARY KEY (`Id_Zones`),
  KEY `Id_Genre` (`Id_Genre`),
  CONSTRAINT `Zones_ibfk_1` FOREIGN KEY (`Id_Genre`) REFERENCES `Genre` (`Id_Genre`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Manga` (
  `Id_Manga` int(11) NOT NULL,
  `nom` varchar(50) DEFAULT NULL,
  `année` varchar(50) DEFAULT NULL,
  `prix` decimal(15,2) DEFAULT NULL,
  `tome` varchar(50) DEFAULT NULL,
  `quantité` int(11) DEFAULT NULL,
  `Id_Zones` int(11) NOT NULL,
  `Id_Genre` int(11) NOT NULL,
  `Id_Auteur` int(11) NOT NULL,
  PRIMARY KEY (`Id_Manga`),
  KEY `Id_Zones` (`Id_Zones`),
  KEY `Id_Genre` (`Id_Genre`),
  KEY `Id_Auteur` (`Id_Auteur`),
  CONSTRAINT `Manga_ibfk_1` FOREIGN KEY (`Id_Zones`) REFERENCES `Zones` (`Id_Zones`),
  CONSTRAINT `Manga_ibfk_2` FOREIGN KEY (`Id_Genre`) REFERENCES `Genre` (`Id_Genre`),
  CONSTRAINT `Manga_ibfk_3` FOREIGN KEY (`Id_Auteur`) REFERENCES `Auteur` (`Id_Auteur`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Asso_5` (
  `Id_Manga` int(11) NOT NULL,
  `Id_Editeur` int(11) NOT NULL,
  PRIMARY KEY (`Id_Manga`, `Id_Editeur`),
  KEY `Id_Editeur` (`Id_Editeur`),
  CONSTRAINT `Asso_5_ibfk_1` FOREIGN KEY (`Id_Manga`) REFERENCES `Manga` (`Id_Manga`),
  CONSTRAINT `Asso_5_ibfk_2` FOREIGN KEY (`Id_Editeur`) REFERENCES `Editeur` (`Id_Editeur`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Roles` (
  `Id_Roles` int(11) NOT NULL AUTO_INCREMENT,
  `type` varchar(50) DEFAULT NULL,
  PRIMARY KEY (`Id_Roles`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Utilisateurs` (
  `Id_Utilisateurs` int(11) NOT NULL AUTO_INCREMENT,
  `nom` varchar(50) DEFAULT NULL,
  `mdp` varchar(50) DEFAULT NULL,
  `mail` varchar(50) DEFAULT NULL,
  `Id_Roles` int(11) NOT NULL,
  PRIMARY KEY (`Id_Utilisateurs`),
  KEY `Id_Roles` (`Id_Roles`),
  CONSTRAINT `Utilisateurs_ibfk_1` FOREIGN KEY (`Id_Roles`) REFERENCES `Roles` (`Id_Roles`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Panier` (
  `Id_Panier` int(11) NOT NULL,
  PRIMARY KEY (`Id_Panier`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Client` (
  `Id_Utilisateurs` int(11) NOT NULL,
  `Id_Panier` int(11) NOT NULL,
  PRIMARY KEY (`Id_Utilisateurs`),
  KEY `Id_Panier` (`Id_Panier`),
  CONSTRAINT `Client_ibfk_1` FOREIGN KEY (`Id_Utilisateurs`) REFERENCES `Utilisateurs` (`Id_Utilisateurs`),
  CONSTRAINT `Client_ibfk_2` FOREIGN KEY (`Id_Panier`) REFERENCES `Panier` (`Id_Panier`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Manager` (
  `Id_Utilisateurs` int(11) NOT NULL,
  PRIMARY KEY (`Id_Utilisateurs`),
  CONSTRAINT `Manager_ibfk_1` FOREIGN KEY (`Id_Utilisateurs`) REFERENCES `Utilisateurs` (`Id_Utilisateurs`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `Historique` (
  `Id_Manga` int(11) NOT NULL,
  `Id_Utilisateurs` int(11) NOT NULL,
  `date_` datetime NOT NULL,
  `quantité` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id_Manga`, `Id_Utilisateurs`, `date_`),
  UNIQUE KEY `date_` (`date_`),
  KEY `Id_Utilisateurs` (`Id_Utilisateurs`),
  CONSTRAINT `Historique_ibfk_1` FOREIGN KEY (`Id_Manga`) REFERENCES `Manga` (`Id_Manga`),
  CONSTRAINT `Historique_ibfk_2` FOREIGN KEY (`Id_Utilisateurs`) REFERENCES `Client` (`Id_Utilisateurs`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `addStock` (
  `Id_Manga` int(11) NOT NULL,
  `Id_Utilisateurs` int(11) NOT NULL,
  `date_` datetime DEFAULT NULL,
  `quantité` int(11) DEFAULT NULL,
  PRIMARY KEY (`Id_Manga`, `Id_Utilisateurs`),
  UNIQUE KEY `date_` (`date_`),
  KEY `Id_Utilisateurs` (`Id_Utilisateurs`),
  CONSTRAINT `addStock_ibfk_1` FOREIGN KEY (`Id_Manga`) REFERENCES `Manga` (`Id_Manga`),
  CONSTRAINT `addStock_ibfk_2` FOREIGN KEY (`Id_Utilisateurs`) REFERENCES `Manager` (`Id_Utilisateurs`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

SET FOREIGN_KEY_CHECKS = 1;

INSERT INTO `Genre` (`Id_Genre`, `type`) VALUES
(1, 'Shonen'),
(2, 'Seinen');

INSERT INTO `Auteur` (`Id_Auteur`, `nom`) VALUES
(1, 'Eiichiro Oda'),
(2, 'Masashi Kishimoto'),
(3, 'Hajime Isayama'),
(4, 'Kohei Horikoshi'),
(5, 'Koyoharu Gotouge'),
(6, 'Tsugumi Ohba'),
(7, 'Jujiro Kaisen'),
(8, 'Tatsuki Fujimoto'),
(9, 'Yukinobu Tatsu'),
(10, 'Sui Ishida'),
(11, 'Akira Toriyama'),
(12, 'Yoshihiro Togashi'),
(13, 'Kentaro Miura'),
(14, 'Takehiko Inoue'),
(15, 'Naoki Urasawa'),
(16, 'Makoto Yukimura'),
(17, 'Kanehito Yamada'),
(18, 'Kaiu Shirai'),
(19, 'Atsushi Ohkubo'),
(20, 'One'),
(21, 'Yuto Suzuki'),
(22, 'Hiro Mashima'),
(23, 'Ken Wakui'),
(24, 'Muneyuki Kaneshiro'),
(25, 'Kafka Asagiri');

INSERT INTO `Zones` (`Id_Zones`, `libelle`, `capacité_max`, `Id_Genre`) VALUES
(1, 'Allée Centrale - Shonen', 500, 1),
(2, 'Rayon Fenêtre - Seinen', 300, 2);

INSERT INTO `Manga`
(`Id_Manga`, `nom`, `année`, `prix`, `tome`, `quantité`, `Id_Zones`, `Id_Genre`, `Id_Auteur`)
VALUES
(1, 'One Piece', '1997', 6.90, '1', 17, 1, 1, 1),
(2, 'Naruto', '1999', 6.85, '1', 24, 1, 1, 2),
(3, 'Attack on Titan', '2009', 7.20, '1', 8, 2, 2, 3),
(4, 'My Hero Academia', '2014', 6.95, '1', 13, 1, 1, 4),
(5, 'Demon Slayer', '2016', 7.25, '1', 19, 2, 1, 5),
(6, 'Death Note', '2003', 7.15, '1', 14, 1, 1, 6),
(7, 'Jujutsu Kaisen', '2018', 6.95, '1', 25, 1, 1, 7),
(8, 'Chainsaw Man', '2018', 7.29, '1', 18, 1, 1, 8),
(9, 'Dandadan', '2021', 7.50, '1', 12, 1, 1, 9),
(10, 'Tokyo Ghoul', '2011', 7.60, '1', 9, 2, 2, 10),
(11, 'Dragon Ball', '1984', 6.90, '1', 30, 1, 1, 11),
(12, 'Hunter x Hunter', '1998', 6.95, '1', 12, 1, 1, 12),
(13, 'Berserk', '1989', 8.99, '1', 6, 2, 2, 13),
(14, 'Vagabond', '1998', 9.35, '1', 4, 2, 2, 14),
(15, '20th Century Boys', '1999', 16.00, '1', 5, 2, 2, 15),
(16, 'Vinland Saga', '2005', 7.90, '1', 14, 2, 2, 16),
(17, 'Frieren', '2020', 7.95, '1', 20, 1, 1, 17),
(18, 'The Promised Neverland', '2016', 6.99, '1', 18, 1, 1, 18),
(19, 'Fire Force', '2015', 7.10, '1', 11, 1, 1, 19),
(20, 'One-Punch Man', '2012', 6.95, '1', 25, 1, 1, 20),
(21, 'Sakamoto Days', '2020', 7.25, '1', 16, 1, 1, 21),
(22, 'Fairy Tail', '2006', 7.10, '1', 22, 1, 1, 22),
(23, 'Tokyo Revengers', '2017', 7.20, '1', 15, 1, 1, 23),
(24, 'Blue Lock', '2018', 7.50, '1', 24, 1, 1, 24),
(25, 'Bungo Stray Dogs', '2012', 7.65, '1', 10, 1, 1, 25);

INSERT INTO `Roles` (`Id_Roles`, `type`) VALUES
(1, 'client'),
(2, 'manager');
```

Les tables `Editeur`, `Asso_5`, `Panier`, `Client`, `Manager`, `Historique` et `addStock` sont vides dans le dump. Le dump contenait aussi des comptes utilisateurs avec mots de passe en clair ; leurs lignes ne sont pas incluses ici. Crée les comptes de nouveau avec l'application et des mots de passe neufs.

## Publier l'application

Depuis PowerShell à la racine du dépôt :

```powershell
dotnet publish .\mangapp\Modele\mangapp.csproj -c Release -r win-x64 --self-contained true -o .\publish
```

Le dossier `publish` contient l'application et ses dépendances. Pour l'installer sur un PC Windows x64 :

1. Copiez le dossier complet `publish` sur le PC, par exemple dans `C:\Program Files\MangApp` ou dans le dossier utilisateur.
2. Lancez `mangapp.exe` depuis ce dossier.
3. Vérifiez que le PC peut joindre le serveur MariaDB et que le pare-feu du serveur autorise uniquement les réseaux nécessaires.

Ne distribuez pas le dossier source du projet : il peut contenir des fichiers de développement et la configuration de connexion.

## Connexion MariaDB et sécurité

La classe `ConnexionDB` contient la chaîne de connexion sous une forme obfusquée. Pour changer le serveur, la base ou les identifiants, modifiez la configuration dans cette classe puis republiez l'application. Ne mettez pas les identifiants dans le README, dans GitHub Releases ou dans un fichier distribué séparément.

L'obfuscation ne chiffre pas réellement le secret : une personne qui analyse le programme ou observe son exécution peut le retrouver. Utilisez un compte MariaDB dédié, avec seulement les privilèges nécessaires sur `mangapp`, et restreignez les connexions réseau au serveur ou aux postes autorisés. Pour empêcher les utilisateurs d'obtenir les identifiants de la base, il faut faire passer l'application par une API côté serveur.

## Remarques sur le schéma fourni

Le schéma ci-dessus reproduit les définitions du dump. Certaines requêtes actuelles de l'application semblent utiliser des colonnes absentes de ce schéma, notamment `Historique.Id_Historique` et `Historique.type_mouvement`. Vérifiez et migrez le schéma avant une nouvelle installation si ces fonctions sont utilisées.
