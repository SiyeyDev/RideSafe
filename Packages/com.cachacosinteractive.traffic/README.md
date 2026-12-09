# Cachacos Traffic

Sistema de tráfico autocontenido para Unity 2022.3+ (Built-in, URP y HDRP).

- **Autos IA**:
  - siguen carriles con aceleración y frenado naturales (modelo IDM);
  - respetan semáforos e intersecciones y ceden el paso a peatones;
  - frenan ante obstáculos y pasan a física real si los chocan.
- **Peatones**: caminan por veredas, esperan su luz o un hueco seguro, cruzan y pueden ser atropellados. Usan un motor por grafo, o NavMesh si lo prefieres.
- **Evaluación del conductor**: eventos `RedLightViolation`, `FailedToYield`, `Collision` y `NearMiss`, por código o UnityEvents.
- **Editor**:
  - dibujo de carriles y veredas en la escena;
  - generación automática de giros y conflictos en intersecciones;
  - validador y menús de un clic.
- **Contenido por defecto**: auto, peatón y semáforo generados por código, y escena demo con un auto manejable. No necesita assets de terceros.

## Inicio rápido
1. Copia esta carpeta en `Packages/` de tu proyecto.
2. `Tools > Cachacos Traffic > Create Demo Scene`, luego **Play**. Controles: WASD o flechas, Espacio para frenar.

## Documentación
- Guía completa de integración: [`Documentation~/INTEGRACION.md`](Documentation~/INTEGRACION.md)
- Resumen para agentes de IA: [`AGENTS.md`](AGENTS.md)
- Cambios: [`CHANGELOG.md`](CHANGELOG.md)
