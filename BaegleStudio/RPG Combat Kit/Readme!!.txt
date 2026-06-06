RPG Combat Kit

A lightweight and easy-to-use RPG combat framework for Unity.

RPG Combat Kit provides a simple yet expandable combat system featuring melee combat, ranged attacks, combo chains, AI enemies, leveling, critical hits, experience progression, and ScriptableObject-based character stats.

Features
Combat
Melee attacks
Ranged attacks (projectile-based)
Critical hit system
Attack cooldown system
3-hit combo attack system
Character Progression
Experience system
Level-up system
Character stat scaling
AI
Enemy target tracking
Automatic attack behavior
Configurable movement speed
Events
Death events
Level-up events
UnityEvent support
Tools
ScriptableObject stat profiles
Custom Inspector support
Attack range Gizmos
Damage popup support
Included Scripts
Script	Description
RPGStatData	Character stat asset
RPGCharacter	Health, level and experience
RPGCombat	Combat system
RPGEnemyAI	Enemy AI behavior
RPGProjectile	Ranged projectile logic
RPGDamagePopup	Damage popup support
RPGCharacterEditor	Custom Inspector
Installation
Import the package into your Unity project.
Create a new Stat Data asset:
Assets
Create
Simple RPG
Stats
Configure your stats.
Add the required components to your GameObjects.
Player Setup

Add the following components:

Player
├ RPGCharacter
└ RPGCombat

Assign a Stat Data asset to the RPGCharacter component.

Enemy Setup

Add the following components:

Enemy
├ RPGCharacter
├ RPGCombat
└ RPGEnemyAI

Set the player's Transform as the AI Target.

Ranged Attack Setup
Create a projectile prefab.
Add the RPGProjectile component.
Assign the prefab to:
RPGCombat
→ Projectile Prefab
Assign a Fire Point transform.
Combo System

The combo system supports three attack stages:

Combo 1 → Base Damage
Combo 2 → 150% Damage
Combo 3 → 200% Damage

If the combo timer expires, the chain resets automatically.

ScriptableObject Stats

Each character can use its own stat profile.

Example:

Warrior
Health: 200
Damage: 35

Archer
Health: 120
Damage: 25

Boss
Health: 1000
Damage: 75
Unity Version

Recommended:

Unity 2022.3 LTS or newer
Performance

Designed for:

Mobile Games
RPG Games
Action RPGs
Top-Down RPGs
Survival Games
Prototype Projects
Support

If you encounter any issues, please include:

Unity version
Console errors
Reproduction steps

This will help resolve problems quickly.

Changelog
Version 1.0
Melee Combat
Ranged Combat
Combo System
Critical Hits
Experience System
Level System
Enemy AI
ScriptableObject Stats
UnityEvents
Custom Inspector
Damage Popup Support

Thank you for using RPG Combat Kit! ⚔️🎯