# 🚀 POTAFARM

## 🎮 Aperçu et Objectif du Jeu

Dans Potagarm, le joueur contrôle un drone agricole pour automatiser la gestion d'une ferme.

**Objectif :** Maximiser les récoltes tout en gérant le cycle de vie des plantes (arrosage, plantation, récolte) et en déverrouillant de nouvelles graines via un système de score progressif.

## 🛠️ Compétences Techniques Mises en Avant

Ce projet est conçu avec une architecture modulaire pour illustrer la propreté et la performance du code.

### 1. Architecture et Design Patterns
* **Singleton Pattern :** Utilisation des classes `ScoreManager` et `FloatingTextManager` comme Singletons pour garantir un point d'accès global unique à la gestion du score et de l'affichage UI.
* **Séparation des Responsabilités (SOLID) :** Le code est organisé en modules spécifiques : `DroneController` (Inputs/Mouvement), `Farmland` (Gestion d'état du sol), `PlantGrowth` (Cycle de vie asynchrone), `ReticleUI` (Feedback dynamique).

### 2. Gestion des États et du Temps
* **Finite State Machine (FSM) :** Le script `Farmland` utilise un **Enum** (`LandState: Dry, Tilled`) pour gérer l'état du sol, pilotant l'affichage des modèles 3D.
* **Cycles Asynchrones (Coroutines) :** Le script `PlantGrowth` utilise la Coroutine `GrowthCycleCoroutine()` pour gérer la progression des étapes de la plante dans le temps (`Seed` -> `Young` -> `Ripe` -> `Exploded`), sans bloquer le jeu.

### 3. User Interface (UI) et Feedback
* **Réticule Dynamique (`ReticleUI`) :** Affichage contextuel de l'action possible (Planter/Arroser/Récolter) en fonction de l'état du terrain ciblé par le drone, améliorant l'expérience utilisateur.
* **Animations de Score (LitMotion) :** Utilisation de la librairie **LitMotion** (ou DOTween si c'est le cas) pour animer les gains et pertes de score (`FloatingTextManager`), fournissant un feedback visuel professionnel.

### 4. Input et Physique
* **Unity Input System :** Configuration des `InputActionReference` pour le mouvement et les actions (Plant/Water/Harvest), permettant une gestion facile des contrôles clavier et manette.
* **Détection 3D :** Utilisation de `Physics.OverlapSphere` dans le `DroneController` pour détecter le terrain le plus proche sous le drone.

## 🔑 Contrôles

| Action | Clavier (AZERTY) | Clavier (QWERTY) |
| :--- | :--- | :--- |
| **Mouvement & Rotation** | Flèches directionnelles | Flèches directionnelles |
| **Planter** | P | P |
| **Arroser** | A | A |
| **Récolter** | R | R |

## ⚙️ Installation et Démarrage

1.  Cloner ce dépôt Git.
2.  Ouvrir le projet dans **Unity [Version utilisée, ex: 2022.3.17f1]**.
3.  Ouvrir la scène `Assets/Scenes/[Nom de la Scène Principale]`.
4.  Lancer le jeu.

---

### Auteur
* **Amaury CELARIER**
* LinkedIn : https://www.linkedin.com/in/amaury-celarier/