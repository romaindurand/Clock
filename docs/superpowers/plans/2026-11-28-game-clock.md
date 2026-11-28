# Horloge de jeu sous la minimap Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Afficher une horloge du cycle Valheim et son icône soleil/lune sous la petite minimap.

**Architecture:** Le plugin attend l'initialisation de `Minimap.instance`, ajoute un unique `UnityEngine.UI.Text` à `m_smallRoot`, puis actualise son contenu depuis `EnvMan.instance.GetDayFraction()`. La logique de conversion, indépendante de l'UI, reste dans une méthode statique testable.

**Tech Stack:** C# .NET Framework 4.8, BepInEx, Valheim `assembly_valheim`, Unity UI.

**Spec:** `docs/superpowers/specs/2026-11-28-game-clock-design.md`

## Global Constraints

- Aucun package ni dépendance supplémentaire.
- La journée doit couvrir 00:00 à 21:00 et la nuit 21:01 à 29:59.
- La petite minimap seule reçoit l'affichage, avec soleil le jour et lune la nuit.

## Review Focus

- Début exact du cycle : `0` produit `☀ 00:00`.
- Transition : la première minute nocturne produit `☾ 21:01`.
- Dernière fraction valide : elle ne dépasse jamais `☾ 29:59`.
- Initialisation tardive : le plugin n'essaie pas de créer l'UI avant l'existence de la minimap.
- Rechargement d'une scène : une horloge existante n'est pas dupliquée.

---

### Task 1: Références et conversion du cycle

**Files:**
- Modify: `Clock.csproj`
- Modify: `Class1.cs`

**Interfaces:**
- Produces: `internal static string FormatGameTime(float dayFraction)`.
- Consumes: une fraction de journée Valheim dans l'intervalle `[0, 1)`.

- [ ] **Step 1: Ajouter les références compilables du jeu et de Unity UI**

Ajouter `assembly_valheim.dll` et `UnityEngine.UI.dll` depuis `$(VALHEIM_DIR)/valheim_Data/Managed`, avec `Private=false`.

- [ ] **Step 2: Écrire le contrôle minimal de conversion**

Ajouter une méthode de vérification interne (sans framework) qui couvre `0f`, la première fraction postérieure à 21 minutes, et une fraction proche de `1f`, avec les résultats `☀ 00:00`, `☾ 21:01` et `☾ 29:59`.

- [ ] **Step 3: Implémenter `FormatGameTime(float dayFraction) -> string`**

Convertir la fraction en minutes sur un cycle de 30 minutes, borner le résultat à 0–1799 secondes, puis formater `icône HH:mm`. La bascule nuit se fait strictement après 21:00.

- [ ] **Step 4: Exécuter le contrôle de conversion**

Run: compiler le projet puis charger le plugin dans Valheim.
Expected: aucun échec de contrôle dans le journal BepInEx.

### Task 2: Texte UI sous la petite minimap

**Files:**
- Modify: `Class1.cs`

**Interfaces:**
- Consumes: `Plugin.FormatGameTime(float)` et `EnvMan.instance.GetDayFraction()`.
- Produces: un enfant unique nommé `ClockText` dans `Minimap.instance.m_smallRoot`.

- [ ] **Step 1: Attendre une minimap disponible**

Dans `Update`, retourner tant que `Minimap.instance` ou `EnvMan.instance` est nul ; créer l'UI une seule fois quand les deux existent.

- [ ] **Step 2: Créer et ancrer le texte**

Créer un `GameObject` avec `Text`, le rattacher à `m_smallRoot`, l'ancrer en bas au centre, le placer juste sous le panneau et reprendre police, taille et couleur du texte de zone existant de la minimap si disponible.

- [ ] **Step 3: Mettre à jour l'horloge**

À chaque `Update`, affecter `FormatGameTime(EnvMan.instance.GetDayFraction())` à ce `Text`.

- [ ] **Step 4: Vérifier en jeu**

Run: `dotnet build Clock.csproj` avec `VALHEIM_DIR` et `BEPINEX_DIR` définis, puis démarrer une partie Valheim.
Expected: une seule horloge apparaît sous la petite minimap ; l'icône et le passage jour/nuit correspondent au cycle demandé.

- [ ] **Step 5: Commit**

```bash
git add Clock.csproj Class1.cs docs/superpowers/specs/2026-11-28-game-clock-design.md docs/superpowers/plans/2026-11-28-game-clock.md
git commit -m "feat: display game clock below minimap"
```
