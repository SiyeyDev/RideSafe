# Changelog

## [1.0.0] - 2026-11-24
### Agregado
- **Core**:
  - red vial (`TrafficLane`, `StopLine`, `Intersection` con reserva por conflictos);
  - `IntersectionBuilder`, `LaneAutoConnector`, `NetworkValidator`;
  - semáforos (`SignalPlan`, `SignalController`, `SignalHead`);
  - `TrafficObserver`, `TrafficSettings`, `TrafficEvents`, `TrafficEventRelay`.
- **Vehicles**: `TrafficVehicle` (cinemático, IDM, semáforos con zona de dilema, intersecciones, cruces, sensor frontal y choque a física), `VehicleProfile`, `VehicleVisuals`, `VehicleSpawner` con pooling.
- **Pedestrians**: `WalkPath`, `Crosswalk` (con semáforo o aceptación de hueco), `Pedestrian`, `PathMotor`, `NavMeshMotor`, `PedestrianAnimatorBridge`, `PedestrianSpawner`.
- **Evaluation**: `DriverMonitor`, que detecta rojo, no ceder el paso, colisiones y cercanía peligrosa, con protección ante teletransportes.
- **Defaults**:
  - auto, peatón y semáforo procedurales;
  - materiales agnósticos del pipeline;
  - `DemoBuilder`, `DemoDriver`, `DemoFollowCamera`, `TrafficEventLogger`.
- **Editor**: edición de polilíneas en la escena, inspectores con acciones, menús `GameObject/Cachacos Traffic` y `Tools/Cachacos Traffic`, persistencia de los prefabs por defecto.
- **Pruebas**: EditMode y PlayMode.
