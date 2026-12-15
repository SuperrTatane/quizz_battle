# 🎮 Quizz Battle

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![WinForms](https://img.shields.io/badge/Windows%20Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=for-the-badge&logo=mysql&logoColor=white)

Jeu de quiz en duel sur un même poste, développé en binôme pendant la première année de BTS SIO option SLAM. Deux joueurs choisissent un thème et une difficulté, répondent chacun à cinq questions tirées au hasard, et celui qui a le plus de bonnes réponses l'emporte. Les parties et les scores sont conservés en base.

## Fonctionnement

Quatre écrans s'enchaînent.

**Connexion** — chaque joueur saisit son pseudo. Un pseudo inconnu crée automatiquement le joueur en base ; deux pseudos identiques sont refusés.

**Accueil** — affiche pour chaque joueur son nombre de victoires et de défaites, propose la liste des thèmes chargée depuis la base, et trois niveaux de difficulté : facile, moyen, difficile.

**Questions** — cinq questions par joueur, en alternant les tours. Chaque question est tirée au hasard parmi celles du thème et de la difficulté choisis (`ORDER BY RAND() LIMIT 1`), avec ses réponses possibles. Le score de chacun s'affiche en continu sous la forme `x/5`.

**Fin de jeu** — annonce le vainqueur, le perdant ou l'égalité, enregistre la partie et met à jour les compteurs des deux joueurs, et propose de rejouer.

## Architecture

La solution est découpée en deux projets, pour séparer la logique métier de l'interface.

```
lib_QuizzBattle/          bibliothèque de classes (.NET 10)
  ConnexionQuizz.cs       ouverture et fermeture de la connexion MySQL
  joueur.cs   partie.cs   classes métier
  question.cs theme.cs
  reponse.cs  reponse_question.cs
  joueurCRUD.cs           un CRUD par entité : création, lecture,
  partieCRUD.cs           mise à jour, suppression
  questionCRUD.cs
  question_themeCRUD.cs
  reponseCRUD.cs
  reponse_questionCRUD.cs
  themeCRUD.cs

quizz_battle/             application Windows Forms (.NET 10)
  Connexion.cs            saisie des deux joueurs
  Accueil.cs              thème, difficulté, statistiques
  Questions.cs            déroulement de la partie
  FinJeu.cs               résultat et enregistrement
```

L'interface ne contient aucune requête SQL : elle passe uniquement par les classes CRUD de la bibliothèque, qui sont les seules à parler à la base. Cette séparation permet de réutiliser la bibliothèque telle quelle derrière une autre interface.

## Base de données

Sept tables : `joueur`, `partie`, `question`, `theme`, `reponse`, et deux tables d'association, `question_theme` et `reponse_question`, qui permettent à une question d'appartenir à plusieurs thèmes et de porter plusieurs réponses.

Toutes les requêtes sont **paramétrées** (`Parameters.AddWithValue`), sans aucune concaténation de chaînes, ce qui écarte les injections SQL.

## Installation

Il faut Visual Studio avec la charge de travail .NET Desktop, et un serveur MySQL ou MariaDB.

1. Créer la base et ses sept tables, puis l'alimenter en thèmes, questions et réponses.
2. Renseigner la chaîne de connexion dans `quizz_battle/App.config` :

```xml
<connectionStrings>
  <add name="connexionBdd"
       connectionString="Server=localhost;userid=VOTRE_USER;password=VOTRE_MDP;Database=VOTRE_BASE"
       providerName="MySql.Data.MySqlClient" />
</connectionStrings>
```

3. Restaurer les paquets NuGet (`MySql.Data` 9.6.0) puis lancer le projet `quizz_battle`.

## Ce que ce projet m'a appris

La programmation orientée objet appliquée pour de vrai : une classe par entité, un CRUD par entité, et une interface qui ne connaît que ces objets. C'est aussi le projet où j'ai compris l'intérêt de séparer la couche d'accès aux données du reste, et où j'ai pris l'habitude des requêtes paramétrées.

Côté travail à deux, nous nous sommes répartis le travail par couche et avons utilisé Git pour fusionner nos avancées. J'ai développé la bibliothèque `lib_QuizzBattle` dans son intégralité, ainsi que les écrans de connexion, d'accueil, de déroulement de partie et de fin de jeu.

## Limites connues

- Les méthodes `AjouterQuestion` et `ModifierQuestion` de `questionCRUD` référencent un paramètre `@duree` qui n'est jamais renseigné : elles échouent à l'exécution.
- Le formulaire `admin` existe dans le concepteur mais n'a aucun code derrière lui et n'est ouvert depuis nulle part.
- Il n'y a pas d'authentification : la saisie d'un pseudo suffit, sans mot de passe.
- Le script de création de la base n'est pas versionné dans le dépôt.

## Licence

Projet réalisé dans un cadre scolaire, à des fins d'apprentissage.
