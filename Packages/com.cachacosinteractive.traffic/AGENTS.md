# AGENTS.md — Cachacos Traffic (`com.cachacosinteractive.traffic`)

Punto de entrada para agentes de IA que integran este paquete. La guía completa, con nombres exactos de componentes, campos y menús, está en [`Documentation~/INTEGRACION.md`](Documentation~/INTEGRACION.md).

## Qué es
Un sistema autocontenido de tráfico para Unity 2022.3+:
- autos IA por carriles;
- semáforos e intersecciones;
- peatones con cruces;
- eventos de evaluación del conductor (rojo, no ceder el paso, colisión, cercanía peligrosa);
- herramientas de editor y contenido por defecto procedural.

No depende de ningún paquete externo.

## Reglas de integración (resumen)
1. Instala copiando esta carpeta en `Packages/` del proyecto. No hay que editar `manifest.json`.
2. Prueba de humo: `Tools > Cachacos Traffic > Create Demo Scene` y luego Play. En batch: `-executeMethod CachacosInteractive.Traffic.Editor.ToolsMenu.CreateDemoSceneBatch`.
3. Red vial:
   - `TrafficLane` = **un sentido**, con los puntos en el orden de circulación.
   - Los carriles de entrada **terminan** dentro del `radius` de la `Intersection` y los de salida **empiezan** dentro.
   - Luego ejecuta "Generar conectores".
4. Semáforos: en cada carril de entrada, `stopLine.signal` + `stopLine.signalGroup`. Plan por defecto: grupos 0 y 1 para autos, 2 y 3 para peatones.
5. Peatones:
   - `WalkPath` para las veredas; `Crosswalk` para los pasos de cebra, que deben atravesar los carriles o conectores que cortan.
   - Ejecuta `Tools > Cachacos Traffic > Network > Connect Pedestrian Network`.
6. Población: `VehicleSpawner` y `PedestrianSpawner`. Con las listas de prefabs vacías usan los modelos procedurales por defecto.
7. Jugador: selecciona su GameObject con Rigidbody y ejecuta `Tools > Cachacos Traffic > Setup Player Vehicle (Selected)`. Esto agrega `TrafficObserver` y `DriverMonitor`.
8. Eventos: suscríbete a `CachacosInteractive.Traffic.TrafficEvents.*` en `OnEnable` y desuscríbete en `OnDisable`, o usa el componente `TrafficEventRelay`.
9. Valida con `Tools > Cachacos Traffic > Validate Open Scene`: no debe quedar ningún `ERROR`.
10. Si el juego teletransporta al jugador, llama a `DriverMonitor.ResetTracking()`.

## Convenciones
- Pivote de autos y peatones abajo al centro, +Z hacia adelante.
- No se usan tags, nombres de objetos ni `Find` en tiempo de ejecución. Las capas son opcionales (`TrafficSettings.vehicleObstacleMask`).
- Namespaces:
  - `CachacosInteractive.Traffic` (Core)
  - `.Vehicles`, `.Pedestrians`, `.Evaluation`, `.Defaults`, `.Editor`

## Verificación
Sigue el checklist de la sección 18 de `INTEGRACION.md`. Pruebas del paquete: EditMode y PlayMode (`Tests/`). Para correrlas, agrega `"testables": ["com.cachacosinteractive.traffic"]` al manifest.
