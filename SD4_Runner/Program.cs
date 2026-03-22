using System;
using SD4_Lib;
using SD4_Runner.RunAll;
 

// ══════════════════════════════════════════════════════════════════════
//  SD4 — Structures de données : Piles (Stacks)
//  Cégep LaSalle  — Hiver 2026
//
//  Point d'entrée principal.
//  Toute la logique d'exécution est déléguée à RunAll.LancerMenu().
//
//  Architecture :
//    Program.cs
//      └── RunAll.LancerMenu()          ← menu interactif + réflexion
//            ├── RunFixedStack()         ← démo FixedStack<T>
//            ├── RunDynamicStack()       ← démo DynamicStack<T>
//            ├── RunConv*()              ← code conventionnel (compteurs)
//            ├── RunCompare*()           ← comparaison conv. vs pile
//            └── RunBenchmarkAll()       ← chrono + mémoire
// ══════════════════════════════════════════════════════════════════════



// Une seule ligne dans le Main : respecte le principe de responsabilité unique (SRP).
// Le Main ne sait pas CE QUI s'exécute, seulement QUE quelque chose s'exécute.
RunAll_Master.LancerMenu();
