# Cachacos Traffic — Guía de integración

Paquete: `com.cachacosinteractive.traffic` · Versión 1.0.0 · Unity 2022.3 o superior (probado en 2022.3.62f2)

Esta guía permite integrar el sistema en **cualquier** proyecto Unity, tanto a una persona como a un agente de IA.
Cada paso indica qué hacer, con los nombres exactos de menús, componentes y campos, y cómo comprobar que quedó bien.

---

## Índice

1. [Qué incluye](#1-qué-incluye)
2. [Requisitos](#2-requisitos)
3. [Instalación](#3-instalación)
4. [Prueba rápida: escena demo](#4-prueba-rápida-escena-demo)
5. [Conceptos](#5-conceptos)
6. [Receta: integrar en una escena propia](#6-receta-integrar-en-una-escena-propia)
7. [Conectar los eventos a tu juego](#7-conectar-los-eventos-a-tu-juego)
8. [Usar tus propios modelos](#8-usar-tus-propios-modelos)
9. [Física, capas y vehículo del jugador](#9-física-capas-y-vehículo-del-jugador)
10. [Rendimiento y VR](#10-rendimiento-y-vr)
11. [Peatones con NavMesh (opcional)](#11-peatones-con-navmesh-opcional)
12. [Crear la red por código](#12-crear-la-red-por-código)
13. [Referencia de componentes](#13-referencia-de-componentes)
14. [Referencia de eventos](#14-referencia-de-eventos)
15. [Menús del editor](#15-menús-del-editor)
16. [Problemas frecuentes](#16-problemas-frecuentes)
17. [Limitaciones conocidas](#17-limitaciones-conocidas)
18. [Checklist final para agentes](#18-checklist-final-para-agentes)
19. [Anexo: migrar escenas que usan Fantastic City Generator](#19-anexo-migrar-escenas-que-usan-fantastic-city-generator)

---

## 1. Qué incluye

| Módulo (assembly) | Contenido |
|---|---|
| `CachacosInteractive.Traffic.Core` | Red vial (`TrafficLane`, `Intersection`, `StopLine`), semáforos (`SignalController`, `SignalPlan`, `SignalHead`), `TrafficObserver`, `TrafficSettings` y eventos (`TrafficEvents`, `TrafficEventRelay`). |
| `CachacosInteractive.Traffic.Vehicles` | Autos IA (`TrafficVehicle`, `VehicleProfile`, `VehicleVisuals`, `VehicleSpawner`). |
| `CachacosInteractive.Traffic.Pedestrians` | Peatones (`Pedestrian`, `WalkPath`, `Crosswalk`, `PedestrianProfile`, `PathMotor`, `NavMeshMotor`, `PedestrianAnimatorBridge`, `PedestrianSpawner`). |
| `CachacosInteractive.Traffic.Evaluation` | `DriverMonitor`: detecta infracciones del jugador. |
| `CachacosInteractive.Traffic.Defaults` | Contenido por defecto generado por código: auto, peatón (maniquí con caminata) y semáforo. También el demo (`DemoBuilder`, `DemoDriver`, `DemoFollowCamera`) y `TrafficEventLogger`. |
| `CachacosInteractive.Traffic.Editor` | Edición de carriles y veredas en la escena, generación de intersecciones, validador y menús. |
| `Tests/` | Pruebas EditMode y PlayMode. Solo compilan si el proyecto tiene Test Framework. |

Qué hace el sistema:
- **Autos:** siguen carriles y aceleran o frenan de forma natural según el modelo IDM. Respetan semáforos (en amarillo deciden si alcanzan a frenar) y se reservan el paso en las intersecciones sin chocar entre sí. Ceden el paso a los peatones y frenan ante obstáculos desconocidos, como el jugador o un objeto. Si el jugador los golpea, pasan a física real. Evitan entrar a carriles llenos y no entran a la intersección si no hay espacio a la salida.
- **Peatones:** caminan por veredas y eligen rutas al azar. Si un peatón queda trabado a mitad de un cruce, se libera solo para no bloquear el tráfico. Esperan la luz de "pasar", o un hueco seguro si el cruce no tiene semáforo. Cruzan sin detenerse y apuran el paso cuando la luz parpadea. Si el jugador los atropella, caen.
- **Evaluación del conductor:** genera los eventos `RedLightViolation`, `FailedToYield`, `Collision` y `NearMiss`.

## 2. Requisitos

- Unity **2022.3** o superior. Compatible con Built-in, URP y HDRP.
- Usa solo módulos que Unity ya trae (Physics, Animation, AI, IMGUI), declarados en `package.json`. **No hay que descargar nada más.**
- Opcionales, solo si ya los usas:
  - **Input System**: el auto de prueba del demo lo detecta solo. Sin él usa el Input Manager clásico.
  - **AI Navigation** (`com.unity.ai.navigation`): solo si quieres hornear una NavMesh para el motor `NavMeshMotor` (ver §11).
  - **Test Framework**: solo para correr las pruebas del paquete.

## 3. Instalación

Elige **una** de estas opciones:

**A. Copiar la carpeta (paquete embebido, la más simple)**
1. Copia la carpeta completa `com.cachacosinteractive.traffic` dentro de la carpeta `Packages/` del proyecto destino.
2. Abre o enfoca Unity: el paquete se detecta solo. No hace falta tocar `manifest.json`.

**B. Referencia local en el manifest** (el paquete queda fuera del proyecto)
Agrega esta línea en `Packages/manifest.json`, dentro de `"dependencies"`:
```json
"com.cachacosinteractive.traffic": "file:C:/ruta/absoluta/a/com.cachacosinteractive.traffic"
```

**C. Desde un repositorio Git** (si el paquete está en la raíz de un repo)
```json
"com.cachacosinteractive.traffic": "https://tu-servidor/tu-repo.git#v1.0.0"
```
Si el paquete está en una subcarpeta del repo, agrega `?path=/Packages/com.cachacosinteractive.traffic` antes del `#`.

**Verificar la instalación**
- `Window > Package Manager > In Project` muestra **Cachacos Traffic 1.0.0**.
- La consola no muestra errores de compilación.
- Existe el menú **Tools > Cachacos Traffic**.

## 4. Prueba rápida: escena demo

1. **Tools > Cachacos Traffic > Create Demo Scene**. Guarda la escena actual si lo pide.
   Se crea y abre `Assets/CachacosTraffic/Demo/CachacosTrafficDemo.unity`.
2. Pulsa **Play**. Al iniciar, `DemoBuilder` construye por código:
   - una intersección de 4 brazos con semáforo y fases peatonales;
   - veredas y 4 cruces peatonales;
   - ~12 autos y ~18 peatones;
   - un auto de prueba celeste (el jugador) con cámara de seguimiento.
3. Controles: **W/S o flechas** para acelerar y retroceder, **A/D** para girar, **Espacio** para frenar.
4. Qué deberías ver:
   - Los autos se detienen en rojo, giran con intermitente y ceden el paso a peatones y a giros en conflicto.
   - Los peatones esperan su luz y cruzan.
   - Arriba a la izquierda aparecen contadores, y cada infracción se imprime en la consola con el prefijo `[Cachacos Traffic]`:
     - cruza en rojo → `Semáforo en ROJO cruzado...`
     - entra a un cruce con peatones → `No cedió el paso...`
     - choca → `Colisión con Vehicle/Pedestrian...`
     - pasa muy cerca y rápido → `Cercanía peligrosa...`

Batch, para agentes sin interfaz:
```
Unity.exe -batchmode -nographics -projectPath <proyecto> -executeMethod CachacosInteractive.Traffic.Editor.ToolsMenu.CreateDemoSceneBatch -quit
```

## 5. Conceptos

| Concepto | Componente | Qué es |
|---|---|---|
| **Carril** | `TrafficLane` | Una línea de puntos con **un solo sentido**, en el orden en que circulan los autos. Una calle de doble sentido son **dos** carriles. Se encadena con otros mediante `next`. |
| **Conector** | `TrafficLane` con `isConnector = true` | Tramo de giro dentro de una intersección. Se genera automáticamente. |
| **Intersección** | `Intersection` | Agrupa los conectores, sabe cuáles se cruzan (conflictos) y da el paso a un auto a la vez por movimiento en conflicto. Funciona con o sin semáforo. |
| **Línea de detención** | `TrafficLane.stopLine` | Al **final** de un carril de entrada. Indica qué semáforo y qué grupo lo controlan. |
| **Semáforo** | `SignalController` + `SignalPlan` | Ciclo de fases. Cada fase asigna un estado a cada **grupo** (número entero). |
| **Cabeza de semáforo** | `SignalHead` | Parte visual: enciende y apaga los GameObjects de las luces según el grupo. |
| **Vereda** | `WalkPath` | Línea de puntos por la que caminan los peatones en ambos sentidos. Se conecta con otras por `connections`. |
| **Cruce peatonal** | `Crosswalk` (sobre un `WalkPath`) | Tramo que atraviesa la calle. Hace que los autos de `crossedLanes` cedan el paso. |
| **Observador** | `TrafficObserver` | Marca al jugador o la cámara. Los spawners crean y eliminan agentes a su alrededor, fuera de su vista. |
| **Monitor del conductor** | `DriverMonitor` | Va en el vehículo del jugador y emite los eventos de evaluación. |
| **Perfiles** | `VehicleProfile`, `PedestrianProfile`, `SignalPlan`, `TrafficSettings` | ScriptableObjects con todos los parámetros ajustables. Si un campo queda vacío se usa un valor por defecto. |

**Grupos del plan por defecto** (`SignalPlan.CreateDefault()`, usado si `SignalController.plan` está vacío):

| Grupo | Uso | Fases (12 s verde, 3 s amarillo, 2 s todo rojo) |
|---|---|---|
| 0 | Autos de un eje (p. ej. Norte–Sur) | Verde → Amarillo → Rojo… |
| 1 | Autos del eje perpendicular (Este–Oeste) | Rojo… → Verde → Amarillo |
| 2 | Peatones **paralelos al grupo 0** (cruzan las calles del eje 1) | Pasar mientras el grupo 0 está en verde |
| 3 | Peatones **paralelos al grupo 1** (cruzan las calles del eje 0) | Pasar mientras el grupo 1 está en verde |

Regla práctica: un cruce que atraviesa una calle **Norte–Sur** usa el grupo peatonal **3**, y uno que atraviesa una calle **Este–Oeste** usa el **2**.

Esquema de una intersección (tráfico por la derecha):

```
              │ ↓ in │ ↑ out│
              │      │      │
   ═══════════╪══════╪══════╪═══════════   ← cruce peatonal (Crosswalk) cerca del centro
  ← out       ▔▔ stop line (fin de "in")
              ┌───────────────┐
              │  Intersection │  ← conectores generados (Bézier) entre cada "in" y cada "out"
              └───────────────┘
  in →        ▁▁ stop line
```

Los carriles de **entrada terminan** dentro del radio de la intersección y los de **salida empiezan** dentro del radio.

## 6. Receta: integrar en una escena propia

> Convención de coordenadas: pivote de autos y peatones **abajo al centro**, **+Z hacia adelante**, Y hacia arriba.
> Todos los menús de creación están en **GameObject > Cachacos Traffic** (también al hacer clic derecho en la jerarquía).

### Paso 1 — Raíz de la red
- **GameObject > Cachacos Traffic > Traffic Network**. Coloca todos los carriles y veredas como hijos (recomendado).
- Opcional: **Assets > Create > Cachacos Traffic > Traffic Settings** y asígnalo en `TrafficNetwork.settings` (ver §9).

### Paso 2 — Carriles
1. **GameObject > Cachacos Traffic > Traffic Lane**, uno por cada sentido de cada calle.
2. Con el carril seleccionado, en la vista de escena:
   - **Shift + clic** agrega un punto al final, sobre colliders o sobre el plano del último punto;
   - arrastrar mueve un punto;
   - **Ctrl + clic** borra el punto más cercano.
   Dibuja los puntos **en el sentido de circulación**: las flechas amarillas del gizmo lo indican.
3. Ajusta `speedLimitKmh`. En calles principales sube `priority` (sirve para intersecciones sin semáforo).
4. Botones del inspector:
   - **Crear carril opuesto** duplica el carril a 3,5 m a la izquierda, con el sentido invertido.
   - **Invertir sentido** da vuelta el orden de los puntos.
   - **Pegar al suelo** baja cada punto hasta el collider que tiene debajo.
5. Para unir tramos consecutivos de una misma calle: **Tools > Cachacos Traffic > Network > Auto-connect Lanes**.
   Une el final de un carril con el inicio de otro si están a menos de 1,5 m y alineados. También puedes arrastrar carriles a la lista `next` a mano.

Comprobar: cada carril normal tiene al menos un `next`, salvo las calles sin salida a propósito.

### Paso 3 — Intersecciones
1. **GameObject > Cachacos Traffic > Intersection** en el **centro** del cruce. Ajusta `radius` (gizmo azul) para que:
   - el **final** de cada carril de entrada quede **dentro** del radio;
   - el **inicio** de cada carril de salida quede **dentro** del radio;
   - el **otro extremo** de esos carriles quede **fuera**.
2. En el inspector de `Intersection`, pulsa **Generar conectores**. Esto:
   - crea un conector por cada combinación entrada → salida, sin vueltas en U;
   - activa `stopLine.enabled` y `stopLine.intersection` en los carriles de entrada;
   - calcula los conflictos.
3. Para regenerar todas las intersecciones de una vez: **Tools > Cachacos Traffic > Network > Generate All Intersections**.

Comprobar: el inspector muestra `Conectores: N  Conflictos: M` con N > 0. Los conectores aparecen como hijos, con gizmo cian.

### Paso 4 — Semáforos (opcional; sin semáforo la intersección funciona por prioridad)
1. **GameObject > Cachacos Traffic > Signal Controller**, normalmente sobre la intersección.
   - `plan`: déjalo vacío para usar el plan de 4 grupos, o crea uno con **Assets > Create > Cachacos Traffic > Signal Plan**.
   - `randomizeOffset` = true evita que todos los semáforos cambien a la vez. Usa `offset` para hacer "olas verdes".
2. En **cada carril de entrada**, en `stopLine`:
   - `enabled = true` (ya lo activó el paso 3);
   - `signal` = el `SignalController`;
   - `signalGroup` = el grupo de ese eje (0 o 1 en el plan por defecto);
   - `width` = el ancho del carril (3,5 por defecto).
3. Visual, con una de estas dos opciones:
   - **Tus modelos de semáforo**: agrega `SignalHead` y asigna `controller`, `group` y los GameObjects de cada luz (`red`, `yellow`, `green`; peatonales: `walk`, `dontWalk`). Solo los activa y desactiva.
   - **Modelo por defecto**: **GameObject > Cachacos Traffic > Traffic Light (Default Model)**. Después ajusta `group` en sus dos `SignalHead`.

Comprobar: en Play, el gizmo de la línea de detención se ve verde, amarillo o rojo según el estado.

### Paso 5 — Peatones: veredas y cruces
1. **GameObject > Cachacos Traffic > Walk Path (Sidewalk)** por cada tramo de vereda, incluidas las esquinas.
   - Dibújalos igual que los carriles.
   - `width` = ancho caminable.
   - Los extremos que se tocan deben estar a menos de 1 m.
2. **GameObject > Cachacos Traffic > Crosswalk** por cada paso de cebra.
   - Sus dos extremos deben coincidir con extremos de veredas, a menos de 1 m.
   - Debe **atravesar** los carriles o conectores que corta. Ubícalo después de la línea de detención, del lado de la intersección.
3. **Tools > Cachacos Traffic > Network > Connect Pedestrian Network**. Une veredas y cruces cuyos extremos se tocan y rellena `crossedLanes` de cada cruce.
4. En cada `Crosswalk`:
   - `signal` = el `SignalController`;
   - `pedestrianGroup` = 2 o 3 según la regla de §5. Sin semáforo, los peatones cruzan cuando hay un hueco seguro.

Comprobar: cada `Crosswalk` tiene `crossedLanes` con al menos un elemento y su `WalkPath` tiene `connections` en ambos extremos.

### Paso 6 — Spawners
1. **GameObject > Cachacos Traffic > Vehicle Spawner**:
   - `prefabs`: tus autos con su `weight`. Vacío = auto procedural por defecto.
   - `maxVehicles`, `initialVehicles`.
   - Radios: `minSpawnRadius`, `maxSpawnRadius` y `despawnRadius`, en metros alrededor del observador.
   - `lanes` vacío = todos los carriles.
2. **GameObject > Cachacos Traffic > Pedestrian Spawner**: campos equivalentes. `paths` vacío = todas las veredas, excepto los cruces.
3. Alternativa sin spawner: coloca a mano un prefab con `TrafficVehicle` y asígnale `startLane`, o un `Pedestrian` con `startPath`.

### Paso 7 — Vehículo del jugador
1. Selecciona el GameObject del vehículo del jugador (el que tiene el `Rigidbody`).
2. **Tools > Cachacos Traffic > Setup Player Vehicle (Selected)**. Agrega `TrafficObserver` y `DriverMonitor` al objeto del Rigidbody, aunque hayas seleccionado un hijo.
3. En `TrafficObserver.viewCamera`, asigna la cámara del jugador. En VR, la cámara del XR Origin. Vacío = `Camera.main`.
4. Opcional, en `DriverMonitor.referencePoint`: un Transform en el parachoques delantero, para que la línea de detención se evalúe desde la trompa y no desde el centro.

### Paso 8 — Eventos
Ver §7. Mínimo: agrega **GameObject > Cachacos Traffic > Traffic Event Logger (debug)** para ver los eventos en consola mientras pruebas.

### Paso 9 — Validar y probar
1. **Tools > Cachacos Traffic > Validate Open Scene**. Todo `ERROR` debe corregirse; revisa cada `WARNING`.
2. Play: los autos circulan, se detienen en rojo y giran; los peatones caminan y cruzan; los eventos aparecen al provocar infracciones.

## 7. Conectar los eventos a tu juego

**Opción A — por código** (recomendada). Suscribe en `OnEnable` y desuscribe en `OnDisable`:

```csharp
using CachacosInteractive.Traffic;
using UnityEngine;

public class TrafficScoreBridge : MonoBehaviour
{
    void OnEnable()
    {
        TrafficEvents.RedLightViolation += OnRedLight;
        TrafficEvents.FailedToYield += OnFailedToYield;
        TrafficEvents.Collision += OnCollision;
        TrafficEvents.NearMiss += OnNearMiss;
    }

    void OnDisable()
    {
        TrafficEvents.RedLightViolation -= OnRedLight;
        TrafficEvents.FailedToYield -= OnFailedToYield;
        TrafficEvents.Collision -= OnCollision;
        TrafficEvents.NearMiss -= OnNearMiss;
    }

    void OnRedLight(RedLightViolationInfo i)    { /* p. ej. score.redLights++; */ }
    void OnFailedToYield(FailedToYieldInfo i)   { /* i.pedestriansCrossing, i.speedKmh */ }
    void OnCollision(TrafficCollisionInfo i)    { /* i.kind: Vehicle / Pedestrian / Other */ }
    void OnNearMiss(NearMissInfo i)             { /* i.distance, i.speedKmh */ }
}
```

El assembly de tu script debe poder ver `CachacosInteractive.Traffic.Core`. Si tus scripts están en `Assembly-CSharp` (sin asmdef), no hay que hacer nada porque los asmdef del paquete tienen `autoReferenced = true`. Si tu código usa asmdef, agrega la referencia `CachacosInteractive.Traffic.Core`.

**Ejemplo para SimulatorViewy** (reemplaza el conteo de pasos en rojo que hacía `FCG.TrafficLight`):
```csharp
void OnRedLight(RedLightViolationInfo i) => CtrlMain.Ctrl.redLightCrossings++;
```

**Opción B — sin código**: agrega **GameObject > Cachacos Traffic > Traffic Event Relay** y conecta en el Inspector:
- `onRedLightViolation`, `onFailedToYield`, `onCollision` y `onNearMiss`, sin parámetros, a cualquier método `public void` de tu juego;
- o sus versiones `...Info`, que entregan el struct con detalles;
- `onVehicleCrashed` y `onPedestrianHit` para reaccionar a autos IA chocados y peatones atropellados.

Notas:
- Los manejadores se limpian al entrar en Play, aunque el *domain reload* esté desactivado.
- Si un manejador lanza una excepción, se registra en consola y los demás oyentes siguen recibiendo el evento.

## 8. Usar tus propios modelos

**Auto IA (prefab)**
- Raíz con **Rigidbody** (lo deja cinemático en `Awake`) y al menos un **Collider**: una `BoxCollider` en la raíz es lo ideal.
- **Pivote abajo al centro, +Z adelante.**
- Componente **`TrafficVehicle`**:
  - `length` y `width`: 0 = se calculan de las mallas;
  - `profile` = un `VehicleProfile` (vacío = por defecto);
  - `sensorHeight` = altura del sensor frontal, unos 0,7 m.
- Opcional **`VehicleVisuals`**:
  - ruedas en `wheels` (`steer` = true en las delanteras), con `wheelRadius` y `wheelSpinAxis` (X para la mayoría de los modelos);
  - luces de freno en `brakeLights`;
  - intermitentes en `leftIndicators` y `rightIndicators`.
- Agrega el prefab a `VehicleSpawner.prefabs`.
- Para partir de un ejemplo: **Tools > Cachacos Traffic > Create Default Prefabs** crea en `Assets/CachacosTraffic/Generated/` los prefabs, materiales y perfiles por defecto, editables.

**Peatón (prefab)**
- Raíz con **`Pedestrian`**. Agrega solo un Rigidbody cinemático y, si falta, una `CapsuleCollider`.
- **Pivote en los pies, +Z adelante.**
- Motor: si no hay ninguno, se agrega `PathMotor`. Puedes poner `NavMeshMotor` (§11) o tu propio `MonoBehaviour` que implemente `IPedestrianMotor`.
- Animación:
  - **`PedestrianAnimatorBridge`**: `animator`, `speedParameter` (float, por defecto `Speed`, en m/s) y `fallTrigger` (trigger, por defecto `Fall`). Los parámetros que no existan se ignoran.
  - **Ragdoll**: si el modelo tiene Rigidbodies en los huesos, al ser atropellado se activan y el Animator se apaga.
  - Si no hay ragdoll ni `Fall`, el cuerpo cae por física.
- Agrega el prefab a `PedestrianSpawner.prefabs`.

## 9. Física, capas y vehículo del jugador

- **Autos IA**:
  - Son **cinemáticos** y se mueven con `MovePosition`, así que no vuelcan ni se atascan.
  - El primer impacto del jugador lo reciben como un objeto muy pesado. Si la velocidad relativa supera `VehicleProfile.crashSpeedKmh` (8 km/h), pasan a **física real** con la velocidad que llevaban y prenden balizas. Desaparecen tras `despawnAfterCrash` segundos cuando nadie los ve.
- **Sensor frontal**:
  - Es un `BoxCast` que detecta al jugador, a peatones fuera de los cruces y a objetos.
  - Ignora el propio auto, los triggers y las superficies casi horizontales (suelo y rampas).
  - Para acotarlo, crea una capa para el suelo y quítala de `TrafficSettings.vehicleObstacleMask`.
- **Jugador**:
  - Necesita un **Rigidbody** con colliders. Sirve con cualquier controlador (NWH Vehicle Physics, el de XR, uno propio), dinámico o cinemático.
  - **Rigidbody cinemático:** Unity no genera `OnCollisionEnter` entre cuerpos cinemáticos, así que `DriverMonitor` detecta cada tick la superposición con autos y peatones. La reporta como `Collision`, derriba al peatón o choca al auto.
  - Los contactos con el suelo, rampas y otras superficies horizontales **no** se reportan como colisión.
  - `DriverMonitor` mide la velocidad con el Rigidbody, o por desplazamiento si es cinemático.
  - Si tu juego **teletransporta** al jugador (reinicio, checkpoint), llama a `GetComponent<DriverMonitor>().ResetTracking()` justo después. Los saltos mayores que `teleportSpeedKmh` (250 km/h) se ignoran solos.
- **Capas**: no se requiere ninguna capa ni tag. Las máscaras configurables son `TrafficSettings.vehicleObstacleMask`, `DriverMonitor.nearMissMask` y `PathMotor.groundMask`.

## 10. Rendimiento y VR

- Empieza con `maxVehicles` 15–25 y `maxPedestrians` 20–30, y sube según el profiler.
- `TrafficSettings.lodFarDistance` y `farUpdateDivisor`: los autos lejanos lanzan el sensor frontal con menos frecuencia.
- `TrafficVehicle.sensorInterval` (3 por defecto) reparte los `BoxCast` entre ticks.
- Las consultas de física no generan basura (`NonAlloc`) y los spawners reutilizan objetos (pooling).
- En VR, asigna `TrafficObserver.viewCamera` a la cámara del casco: el spawner solo crea y elimina agentes fuera del frustum.

## 11. Peatones con NavMesh (opcional)

1. Hornea una NavMesh que cubra veredas y cruces. Con el paquete **AI Navigation**: agrega `NavMeshSurface` y pulsa *Bake*.
2. En el prefab del peatón, agrega `NavMeshAgent` y **`NavMeshMotor`** (`repathInterval`, 0,25 s por defecto).
3. La ruta y los cruces los sigue decidiendo el grafo de veredas; el agente solo se mueve y esquiva.

Si el agente no está sobre una NavMesh, el motor avisa una vez y mueve al peatón directamente, así que nunca se congela.

## 12. Crear la red por código

```csharp
using CachacosInteractive.Traffic;
using CachacosInteractive.Traffic.Pedestrians;
using UnityEngine;

// Carril
var go = new GameObject("Lane A");
var lane = go.AddComponent<TrafficLane>();
lane.SetWorldPoints(new[] { new Vector3(0, 0, -80), new Vector3(0, 0, -12) });
lane.speedLimitKmh = 40f;

// Enlaces automáticos e intersección
LaneAutoConnector.ConnectAll(lanes);                          // List<TrafficLane>
IntersectionBuilder.GenerateConnectors(intersection, lanes);  // crea conectores + conflictos
lane.stopLine.signal = signalController; lane.stopLine.signalGroup = 0;

// Veredas y cruces
WalkPathAutoConnector.ConnectAll(walkPaths);
crosswalk.AutoDetectLanes(allLanes);   // incluye los conectores

// Si cambias 'next' en tiempo de ejecución:
TrafficLane.MarkTopologyChanged();

// Validar
foreach (var msg in NetworkValidator.Validate(allLanes)) Debug.Log(msg);
```

`DemoBuilder.Build(Transform root, bool spawnDriver)` es un ejemplo completo de red construida por código: `Runtime/Defaults/DemoBuilder.cs`.

## 13. Referencia de componentes

Los campos aparecen tal como se ven en el Inspector. Todos tienen tooltip.

### `TrafficLane`
| Campo | Descripción |
|---|---|
| `points` | Puntos en espacio local, en sentido de circulación (edítalos en la escena). |
| `speedLimitKmh` | Límite de velocidad (5–130). |
| `priority` | Prioridad en intersecciones sin semáforo. Mayor = principal. |
| `isConnector` | Tramo de giro. Lo marca la generación de conectores. |
| `routeWeight` | Peso al elegir este carril como siguiente (0 = solo si es la única opción). |
| `next` | Carriles siguientes. |
| `stopLine.enabled / width / signal / signalGroup / intersection` | Línea de detención al final del carril. |

API: `Path`, `Length`, `SetWorldPoints`, `GetStopLineSegment`, `Occupants`, `FindLeader`, `IsSpaceFree`, `TrafficLane.All`, `TrafficLane.MarkTopologyChanged()`.

### `Intersection`
`radius` (captura de carriles), `deadlockTimeout` (s; fuerza el paso ante un bloqueo mutuo). `Connectors` y `Conflicts` se generan.
API: `RecomputeConflicts()`, `TryReserve`, `Release`, `IsConnectorOccupied`.

### `SignalController` / `SignalPlan` / `SignalHead`
- `SignalController`: `plan`, `offset`, `randomizeOffset`. API: `GetState(group)`, `TimeUntilChange(group)` y el evento `StateChanged(group, state)`.
- `SignalPlan`: `phases[]`, cada una con `duration` y `states[]` (un estado por grupo). Estados posibles: `Red`, `Yellow`, `Green`, `PedWalk`, `PedFlashing` y `PedDontWalk`. Fábricas: `SignalPlan.CreateDefault()` y `SignalPlan.CreateFixed(estados...)`.
- `SignalHead`: `controller`, `group`, `red`, `yellow`, `green`, `walk`, `dontWalk` y `blinkInterval`.

### `TrafficVehicle` + `VehicleProfile`
- `TrafficVehicle`: `profile`, `startLane`, `length`, `width`, `sensorHeight`, `sensorInterval`.
  - Propiedades: `State` (`Driving`, `Queued`, `WaitingSignal`, `WaitingIntersection`, `WaitingPedestrians`, `Crashed`), `Speed`, `SpeedKmh`, `TurnSignal`, `CurrentLane` y `NextLane`.
  - Métodos: `Place(lane, distance, speed)`, `Crash()` y `RequestDespawn()`. Evento: `DespawnRequested`.
- `VehicleProfile`:
  - Velocidad: `speedFactor`, `speedVariation`.
  - Modelo IDM: `acceleration`, `comfortableDecel`, `maxDecel`, `minGap`, `timeHeadway`.
  - Intersecciones: `reserveDistance`, `stopLineMargin`.
  - Choques y atascos: `crashSpeedKmh`, `despawnAfterCrash`, `stuckTimeout`.

### `VehicleSpawner` / `PedestrianSpawner`
- `prefabs` (`prefab`, `weight`) y la lista de origen: `lanes` en autos, `paths` en peatones.
- Población: `maxVehicles` / `maxPedestrians`, `initialVehicles` / `initialPedestrians`, `spawnInterval`, `attemptsPerInterval`, y `minSpawnGap` (solo autos).
- Radios: `minSpawnRadius`, `maxSpawnRadius`, `despawnRadius`.
- `DefaultPrefabProvider` (estático): el módulo Defaults lo asigna al cargar. Ponlo en `null` si quieres que un spawner con la lista vacía no haga nada.

### `WalkPath` / `Crosswalk`
- `WalkPath`: `points`, `width` y `connections` (siempre simétricas).
- `Crosswalk`: `signal`, `pedestrianGroup`, `crossedLanes` y `vehicleStopOffset`. API: `AutoDetectLanes(lanes)`, `RefreshLanes()`, `CrossingCount`, `CanStartCrossing` y `ContainsPoint`.

### `Pedestrian` + `PedestrianProfile`
- `Pedestrian`: `profile`, `startPath`.
  - Estado: `State` (`Walking`, `Idle`, `WaitingToCross`, `Crossing`, `Fallen`).
  - Métodos: `Place(path, distance, forward)` y `Fall()`. Eventos: `DespawnRequested` y `Fell`.
- `PedestrianProfile`:
  - Caminar: `walkSpeedMin`, `walkSpeedMax`, `hurryMultiplier`, `lateralSpread`, `personalSpace`.
  - Pausas: `idleChance`, `idleMin`, `idleMax`.
  - Cruces y atropello: `safeCrossingTime`, `hitSpeedKmh`, `despawnAfterFall`.
- Motores:
  - `PathMotor`: `turnSpeed`, `snapToGround`, `groundMask`.
  - `NavMeshMotor`: `repathInterval`.
  - `PedestrianAnimatorBridge`: `animator`, `speedParameter`, `fallTrigger`, `dampTime`.

### `TrafficObserver`
`viewCamera` (vacío = `Camera.main`) y `maxViewDistance`.

### `DriverMonitor`
| Grupo | Campos |
|---|---|
| General | `body` (vacío = Rigidbody propio o del padre), `referencePoint`, `teleportSpeedKmh` |
| Rojo | `detectRedLights`, `countYellowAsViolation`, `stopLineSearchRadius`, `minDirectionDot` |
| Ceder paso | `detectFailureToYield`, `crosswalkMargin` |
| Colisiones | `detectCollisions`, `minCollisionSpeedKmh`, `collisionCooldown` |
| Cercanía | `detectNearMisses`, `nearMissCheckInterval`, `nearMissSearchRadius`, `nearMissPedestrianDistance`, `nearMissVehicleDistance`, `nearMissMinSpeedKmh`, `nearMissCooldown`, `nearMissMask` |

- Contadores: `RedLightCount`, `FailedToYieldCount`, `CollisionCount`, `NearMissCount`, `SpeedKmh`.
- Método: `ResetTracking()`.
- Si `DriverMonitor` no está en el objeto del Rigidbody, agrega solo un `DriverCollisionForwarder` allí para recibir las colisiones.

### `TrafficSettings`
`vehicleObstacleMask`, `lodFarDistance`, `farUpdateDivisor`. Se activa asignándolo a `TrafficNetwork.settings`.

## 14. Referencia de eventos

Todos están en la clase estática `CachacosInteractive.Traffic.TrafficEvents` y entregan un `struct`:

| Evento | Struct | Campos |
|---|---|---|
| `RedLightViolation` | `RedLightViolationInfo` | `driver`, `lane`, `signal`, `state`, `position`, `speedKmh`, `time` |
| `FailedToYield` | `FailedToYieldInfo` | `driver`, `crosswalk` (GameObject), `pedestriansCrossing`, `position`, `speedKmh`, `time` |
| `Collision` | `TrafficCollisionInfo` | `driver`, `other`, `kind` (`Vehicle` / `Pedestrian` / `Other`), `relativeSpeedKmh`, `impulse`, `position`, `time` |
| `NearMiss` | `NearMissInfo` | `driver`, `other`, `kind`, `distance` (m de separación), `speedKmh`, `position`, `time` |
| `VehicleCrashed` | `VehicleCrashedInfo` | `vehicle`, `other`, `relativeSpeedKmh`, `position`, `time` |
| `PedestrianHit` | `PedestrianHitInfo` | `pedestrian`, `other`, `relativeSpeedKmh`, `position`, `time` |

Reglas de detección:
- **Rojo**: el punto de referencia cruza el segmento de la línea de detención **en el sentido del carril** mientras el grupo está en `Red`. El amarillo cuenta solo si `countYellowAsViolation` está activo. Pasar en sentido contrario o por fuera del ancho de la línea no cuenta.
- **No ceder el paso**: el jugador **entra** al área de un cruce (ancho + `crosswalkMargin`) mientras hay peatones en estado `Crossing`. Se cuenta una vez por pasada.
- **Colisión**: `OnCollisionEnter` con velocidad relativa ≥ `minCollisionSpeedKmh`. Con un jugador cinemático se detecta por superposición. Los contactos con superficies horizontales (suelo) de objetos que no son tráfico se ignoran. Hay un enfriamiento por objeto y siempre se reporta, aunque antes haya habido una cercanía con el mismo objeto.
- **Cercanía**: separación menor que el umbral (peatón 1,5 m, auto 0,8 m), sin contacto, con el jugador a ≥ 15 km/h. Hay enfriamiento por objeto.

## 15. Menús del editor

| Menú | Acción |
|---|---|
| `Tools > Cachacos Traffic > Create Demo Scene` | Crea y abre la escena demo. |
| `Tools > Cachacos Traffic > Create Default Prefabs` | Guarda prefabs, materiales y perfiles por defecto en `Assets/CachacosTraffic/Generated/`. |
| `Tools > Cachacos Traffic > Setup Player Vehicle (Selected)` | Agrega `TrafficObserver` y `DriverMonitor` al vehículo seleccionado. |
| `Tools > Cachacos Traffic > Network > Auto-connect Lanes` | Enlaza carriles consecutivos. |
| `Tools > Cachacos Traffic > Network > Generate All Intersections` | Genera conectores y conflictos de todas las intersecciones. |
| `Tools > Cachacos Traffic > Network > Connect Pedestrian Network` | Enlaza veredas y cruces y detecta los carriles de cada cruce. |
| `Tools > Cachacos Traffic > Validate Open Scene` | Reporta errores y advertencias en la consola. |
| `GameObject > Cachacos Traffic > …` | Crea: Traffic Network, Traffic Lane, Intersection, Signal Controller, Traffic Light (Default Model), Walk Path (Sidewalk), Crosswalk, Vehicle Spawner, Pedestrian Spawner, Traffic Event Relay, Traffic Event Logger (debug). |
| `Assets > Create > Cachacos Traffic > …` | Traffic Settings, Signal Plan, Vehicle Profile, Pedestrian Profile. |

El inspector de `TrafficNetwork` reúne los cuatro pasos (auto-conectar, generar, conectar peatones, validar) como botones.

## 16. Problemas frecuentes

| Síntoma | Causa probable | Solución |
|---|---|---|
| No aparecen autos | No hay carriles de más de 8 m, o todos son conectores | Revisa los carriles. Ejecuta *Validate Open Scene*. |
| No aparecen autos, ni siquiera por defecto | `VehicleSpawner.DefaultPrefabProvider` quedó en null y `prefabs` está vacío | Asigna prefabs. |
| Los autos aparecen de golpe frente al jugador | El llenado inicial (`initialVehicles`) puede crear agentes a la vista | Baja `initialVehicles`, o inicia la escena con la cámara apuntando a otro lado. |
| Los autos atraviesan la intersección sin detenerse | El carril de entrada no tiene `stopLine.enabled` ni `stopLine.intersection`, o no se generaron conectores | Pulsa *Generar conectores* en la intersección. |
| Los autos ignoran el semáforo | `stopLine.signal` vacío o `signalGroup` equivocado | Asigna el controlador y el grupo. El validador avisa si el grupo no existe en el plan. |
| Los autos frenan "por nada" | El sensor frontal detecta el suelo, un trigger sin marcar o un objeto en la calzada | Saca la capa del suelo de `vehicleObstacleMask`. Revisa los colliders en la calzada. |
| Los autos se quedan detenidos para siempre | Calle sin salida, o un atasco | Es esperado: desaparecen tras `stuckTimeout` cuando nadie los ve. Conecta `next`. |
| Los peatones no cruzan | Al cruce le falta `connections`, o `pedestrianGroup` no recibe nunca `PedWalk` | Ejecuta *Connect Pedestrian Network*. Usa el grupo 2 o 3 del plan por defecto. |
| Los autos no ceden el paso en un cruce | `crossedLanes` vacío | Pulsa *Detectar carriles que cruza* en el `Crosswalk`. |
| No se detecta el rojo | Falta `DriverMonitor`, falta Rigidbody, o el jugador no cruza la línea dentro de su ancho y en su sentido | Ejecuta *Setup Player Vehicle*. Usa `referencePoint` en la trompa. Revisa `stopLine.width`. |
| Rojo falso al reiniciar al jugador | Teletransporte lento: menos que `teleportSpeedKmh` por tick | Llama a `DriverMonitor.ResetTracking()` tras mover al jugador. |
| No llegan eventos de colisión | `DriverMonitor` lejos del Rigidbody y sin forwarder, o colliders marcados como trigger | `DriverMonitor` agrega el forwarder solo en `Awake`. Los colliders del jugador no deben ser triggers. |
| Materiales rosados en los modelos por defecto | El pipeline cambió después de generar los prefabs | Vuelve a ejecutar *Create Default Prefabs*. |
| El auto del demo no responde al teclado (aviso "no keyboard input backend") | El manejo de entrada activo no coincide con lo instalado | En *Project Settings > Player > Active Input Handling* elige "Both", o instala el paquete Input System si está en "Input System Package". |

## 17. Limitaciones conocidas

- Los autos no cambian de carril ni adelantan. Una calle de varios carriles por sentido funciona como carriles independientes.
- El demo (`DemoBuilder`) usa tráfico por la derecha. La red que dibujes puede tener cualquier sentido.
- El primer impacto del jugador contra un auto IA se resuelve como contra un objeto inamovible; desde el siguiente frame el auto es dinámico.
- La detección de cruce peatonal usa el punto de referencia del jugador más `crosswalkMargin`, no la forma completa del vehículo.
- Desactivar y reactivar autos o peatones (p. ej. una pausa) retoma la simulación donde quedó. Un peatón que cae no vuelve al pool: se destruye.
- La visibilidad para aparecer y desaparecer usa el frustum de la cámara del observador. En VR conviene verificar en el casco que no haya apariciones en el borde de la vista; si las hay, sube `minSpawnRadius`.
- No hay sincronización en red (Netcode).

## 18. Checklist final para agentes

Marca cada punto con evidencia, no con suposiciones:

- [ ] El paquete aparece en el Package Manager y la consola no tiene errores de compilación.
- [ ] `Tools > Cachacos Traffic > Create Demo Scene` + Play muestra autos y peatones moviéndose (prueba de humo).
- [ ] La escena destino tiene `TrafficNetwork`, carriles con `next`, intersecciones con conectores (`Conectores: N > 0`) y semáforos asignados en `stopLine`.
- [ ] Cada `Crosswalk` tiene `crossedLanes` no vacío y `connections` en ambos extremos.
- [ ] Hay un `VehicleSpawner` y un `PedestrianSpawner`, o agentes colocados con `startLane` / `startPath`.
- [ ] El vehículo del jugador tiene Rigidbody + `TrafficObserver` + `DriverMonitor`, con `viewCamera` asignada.
- [ ] Los eventos están conectados (código o `TrafficEventRelay`) y se comprobaron en Play: cruzar en rojo produce un `RedLightViolation`.
- [ ] `Tools > Cachacos Traffic > Validate Open Scene` no reporta `ERROR`.
- [ ] Si el juego teletransporta al jugador, se llama a `DriverMonitor.ResetTracking()`.
- [ ] Opcional: las pruebas del paquete pasan (`Window > General > Test Runner`, con el paquete en `testables`).

Para correr las pruebas del paquete en batch, agrega `"testables": ["com.cachacosinteractive.traffic"]` en `Packages/manifest.json` y ejecuta:
```
Unity.exe -batchmode -nographics -projectPath <proyecto> -runTests -testPlatform EditMode -testResults editmode.xml
Unity.exe -batchmode -nographics -projectPath <proyecto> -runTests -testPlatform PlayMode -testResults playmode.xml
```

## 19. Anexo: migrar escenas que usan Fantastic City Generator

Este paquete **no depende** de FCG y no contiene su código. Para reemplazar el tráfico de FCG en una escena:

1. Desactiva el objeto con `FCG.TrafficSystem` y elimina el `CarContainer` (autos de FCG) para que los dos sistemas no convivan.
2. Dibuja `TrafficLane` sobre las calles. Como referencia sirven los `FCGWaypointsContainer`: cada uno con `oneway = false` equivale a **dos** carriles opuestos.
3. En cada cruce, crea una `Intersection` y genera los conectores.
4. Semáforos: agrega un `SignalController` por intersección. Sobre los modelos de semáforo de FCG, agrega `SignalHead` y asigna sus objetos de luz (`Red`, `Yellow`, `Green`, `Pedestrians`) a `red`, `yellow`, `green` y `walk`. Desactiva `FCG.TrafficLights2` en esos objetos.
5. El conteo de pasos en rojo que hacían `FCG.TrafficLight` / `TrafficLightsCollider` (`CtrlMain.Ctrl.redLightCrossings++`) se reemplaza por el evento `TrafficEvents.RedLightViolation` (§7).
6. Los peatones con `PedestrianController` / `TargetChanger` se reemplazan por `WalkPath` + `Crosswalk` + `PedestrianSpawner`. También puedes conservar tus modelos agregándoles `Pedestrian` + `PedestrianAnimatorBridge` (§8).
