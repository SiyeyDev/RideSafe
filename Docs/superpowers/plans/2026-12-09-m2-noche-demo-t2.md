# M2 · Corte para la reunión del 09-12 (ciudad de Daniel + T2 que congela) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Que a las 9:00 se pueda conducir en el Editor (teclado) la e-bike por la ciudad de Daniel desde
el garaje y que en la T de T2 un auto de frente gire a la izquierda; si el alumno no cede, la escena se
congela **antes** del contacto, se pone gris con la retroalimentación y vuelve al checkpoint.

**Architecture:** Primer corte de los ensamblados reutilizables del diseño (`RideSafe.Riding`,
`RideSafe.Encounters`). El núcleo (máquina de fases, tiempo a colisión, regla de envolvente) es C# puro con
pruebas EditMode; los MonoBehaviours solo lo conectan. `M02_Core` sigue generándose por código: se cambia
la ciudad en `M02CoreBuild` y se añade un paso propio `M02EncountersBuild`.

**Tech Stack:** Unity 6000.5.4f1 (URP), C#, NUnit (Unity Test Framework), TextMeshPro, batchmode.

**Spec:** `Docs/superpowers/specs/2026-12-09-m2-eventos-entrenamiento-evaluacion-design.md`

## Global Constraints

- Unity solo en batchmode: `D:\UnityEditor\6000.5.4f1\Editor\Unity.exe -batchmode -projectPath D:\Unity_Projects\CachacosInteractive\BC\RideSafe -logFile <scratchpad>\<n>.log ...`; tests con `-runTests -testPlatform EditMode|PlayMode -testResults <scratchpad>\<n>.xml` (sin `-quit`). Matar `relay_win.exe` antes de PlayMode en batch.
- No editar `.cs` mientras corre un lote de Unity.
- `M02_Core` no se edita a mano: todo por `M02CoreBuild.CreateScene` + `M02EncountersBuild.Add`.
- Ciudad: `Assets/_Project/Scene/Prueba city/prueba modulo 2 ciudad 1.unity` (de Daniel, no se modifica).
- Las marcas se leen por **nombre** en la ciudad cargada; ninguna coordenada de evento en código.
- Nunca hay contacto: el congelado ocurre con tiempo a colisión > 0.
- Sin velocímetro visible en el módulo 2.
- Textos de esta noche: provisionales en español en un asset (claves listas para I2 después).
- Los `.cs` de Cindy (`RideRigSpike`, `M02CoreBuild`) se tocan lo mínimo; avisarle antes de subir.
- Rama: `feat/m2-eventos` desde `fix/m1-revision-ebike`. Commits locales; push solo si Charlie lo pide.

## Review Focus

1. Alumno parado dentro de la envolvente cuando el auto arranca → no debe congelar en bucle al reaparecer (el checkpoint queda **antes** de la pista y el auto se reinicia).
2. Alumno que cede bien (para antes y espera) → el auto pasa, nada se congela, el evento se da por superado.
3. Alumno muy rápido que llega antes que el auto → el auto debe salir igual a tiempo de ser pista (disparo por distancia, no por reloj), o no salir y dar el evento por no ocurrido; nunca aparecer encima.
4. La ciudad tarda en cargar (aditiva) → el evento no se arma hasta que las marcas existen; si falta una marca, error claro en consola y el evento se desactiva.
5. `Time.timeScale = 0` durante el congelado → la confirmación para continuar (frenos o tecla) tiene que leerse con tiempo sin escalar.

---

### Task 1: Medir la ciudad de Daniel

**Files:**
- Create: `Assets/_Project/Editor/Build/M02CityProbe.cs` (Editor, sin asmdef)

**Interfaces:**
- Produces: un informe en `<scratchpad>/city-probe.txt` con: altura del suelo bajo `Salto_1_Inicio_P1`, `P1_Inicio_SalidaGaraje`, `P2_Espera_AntesDeLaT`, `P2_Conflicto_GiroIzquierda_T`, `P2_Actor_AutoDeFrente`, `P3_CruceElevado`; si ese suelo tiene `Collider` (y cuál); posiciones **mundiales** de todas las marcas `P*_`, `T*_`, `Salto_*`, `C*_`, `G_*`; si existen `OcclusionCullingData` y cámaras/AudioListeners en la ciudad.

- [ ] **Step 1:** `public static void M02CityProbe.Run()` abre la ciudad (`EditorSceneManager.OpenScene`), recorre las marcas por prefijo de nombre, lanza `Physics.Raycast` hacia abajo desde 5 m sobre cada una y escribe el informe con ruta absoluta.
- [ ] **Step 2:** Correr `-quit -executeMethod M02CityProbe.Run`. Esperado: log sin «threw exception» y el informe escrito.
- [ ] **Step 3:** Decidir con el informe: (a) si la calzada tiene colliders, la bici rueda sobre ellos (capa/lista de suelos); si no, un suelo plano a la altura medida + losas para la meseta de T3. Apuntar la decisión en el plan, debajo de esta tarea.
- [ ] **Step 4:** Commit `M2: sonda de la ciudad de Daniel`.

### Task 2: `RideSafe.Riding` — contrato del vehículo y adaptador

**Files:**
- Create: `Assets/_Project/Riding/Runtime/RideSafe.Riding.asmdef` (sin referencias)
- Create: `Assets/_Project/Riding/Runtime/IRideVehicle.cs`
- Create: `Assets/_Project/Module02/AutoHand/RideRigVehicle.cs`
- Modify: `Assets/_Project/Module02/AutoHand/RideSafe.Module02.AutoHand.asmdef` (+ `RideSafe.Riding`)
- Modify: `Assets/_Project/Module02/AutoHand/RideRigSpike.cs` (añadir `Pose` público, `Frozen`)
- Modify: `Assets/_Project/Module02/AutoHand/RideBikeView.cs` (ocultar el número de velocidad)
- Test: `Assets/_Project/Module02/Tests/PlayMode/Module02CoreSceneTests.cs` (caso nuevo)

**Interfaces:**
- Produces:
  ```csharp
  namespace RideSafe.Riding {
    public interface IRideVehicle {
      float Speed { get; }            // m/s
      Pose Pose { get; }              // del vehículo
      float FrontBrake { get; }       // 0..1
      float RearBrake { get; }        // 0..1
      bool IsRiding { get; }
      void PlaceAt(Pose pose);        // velocidad 0, vuelve a montar
    }
  }
  ```
  `RideRigVehicle : MonoBehaviour, IRideVehicle` en el mismo GameObject que `RideRigSpike`, delega todo en él (`PlaceAt` → `MoveTo(pose.position, pose.rotation.eulerAngles.y)`).
  `RideRigSpike.Pose => new Pose(Vehicle.position, Vehicle.rotation)`.

- [ ] **Step 1:** Test PlayMode `PlaceAt_puts_the_bike_there_stopped`: tras cargar `M02_Core`, `vehicle.PlaceAt(p)` → `Vector3.Distance(vehicle.Pose.position, p.position) < 0.3f` y `vehicle.Speed == 0`.
- [ ] **Step 2:** Implementar contrato, adaptador, `Pose`; en `RideBikeView` no mostrar `_speedLabel` (desactivar su GameObject).
- [ ] **Step 3:** Correr el test (PlayMode, assembly `RideSafe.Module02.PlayModeTests`). Esperado: PASS.
- [ ] **Step 4:** Commit `Riding: contrato del vehículo y adaptador a la bici de Cindy`.

### Task 3: `M02_Core` carga la ciudad de Daniel

**Files:**
- Modify: `Assets/_Project/Editor/Build/M02CoreBuild.cs` (`CityPath`, puntos de salida, suelo, oclusión opcional, tráfico de ambiente apagado)
- Test: `Assets/_Project/Module02/Tests/PlayMode/Module02CoreSceneTests.cs`

**Interfaces:**
- Consumes: decisión de suelo de Task 1; `RideRigVehicle` (Task 2, se añade en `CreateScene`).
- Produces: `M02_Core` con un punto `Start_Garaje` en la pose mundial de `P1_Inicio_SalidaGaraje` mirando hacia la calle (−x en `Tramo_A`), la ciudad nueva cargada aditivamente.

- [ ] **Step 1:** Test `Bike_starts_at_the_garage_of_the_new_city`: tras la carga, la bici está a < 1 m de la marca `P1_Inicio_SalidaGaraje` (buscada por nombre en la escena cargada) y sobre el suelo (raycast < 0.2 m).
- [ ] **Step 2:** Cambiar `CityPath`; los cuatro `Start_*` viejos y las losas del garaje viejo se quitan; `Start_Garaje` y `Start_T2` (checkpoint, ver Task 6) se colocan **leyendo las marcas** al generar (abrir la ciudad aditivamente en el generador y copiar su pose: es generación, no código con coordenadas). `UseCityOcclusion` solo si existe el asset. `M02TrafficBuild.Add` se omite esta noche (su red es de la ciudad vieja) — `// shortcut: sin tráfico de ambiente hasta retrazarlo sobre el eje de la ruta (día 1 del diseño)`.
- [ ] **Step 3:** `-executeMethod M02CoreBuild.CreateScene`, luego el test. Esperado: PASS.
- [ ] **Step 4:** Commit `M2: M02_Core carga la ciudad de Daniel`.

### Task 4: Núcleo de eventos en C# puro

**Files:**
- Create: `Assets/_Project/Encounters/Runtime/RideSafe.Encounters.asmdef` (refs: `RideSafe.Riding`)
- Create: `Assets/_Project/Encounters/Runtime/Core/EncounterPhase.cs`
- Create: `Assets/_Project/Encounters/Runtime/Core/EncounterRun.cs`
- Create: `Assets/_Project/Encounters/Runtime/Core/CollisionForecast.cs`
- Create: `Assets/_Project/Encounters/Tests/Editor/RideSafe.Encounters.Tests.asmdef`
- Test: `Assets/_Project/Encounters/Tests/Editor/CollisionForecastTests.cs`, `EncounterRunTests.cs`

**Interfaces:**
- Produces:
  ```csharp
  public enum EncounterPhase { Idle, Approach, Cue, Conflict, Clear, Frozen, Passed }
  public enum RunMode { Training, Evaluation }
  public readonly struct Mover { public readonly Vector2 Position, Velocity; public readonly float Radius; }
  public static class CollisionForecast {
    // Segundos hasta que los círculos se toquen con velocidad constante; +inf si no se tocan.
    public static float TimeToContact(Mover a, Mover b);
  }
  public sealed class EncounterRun {
    public EncounterRun(RunMode mode, float freezeAtSeconds);
    public EncounterPhase Phase { get; }
    public event Action<EncounterPhase> PhaseChanged;
    public void Arm();                               // Idle → Approach
    public void CueShown();                          // Approach → Cue
    public void ActorInConflict(bool inside);        // Cue ↔ Conflict
    public void ActorCleared();                      // → Clear → Passed
    public bool Tick(float timeToContact);           // true si congela (TTC <= freezeAtSeconds)
    public void Reset();                             // → Idle (tras volver al checkpoint)
  }
  ```
  Valor inicial del diseño: `freezeAtSeconds = 0.6f` (prototipo, en datos).

- [ ] **Step 1:** Tests de `TimeToContact`: frente a frente a 10 m con 5 m/s cada uno y radios 0.5 → `0.9f ± 0.01`; paralelos sin cruce → `float.PositiveInfinity`; ya solapados → `0f`.
- [ ] **Step 2:** Tests de `EncounterRun`: `Tick(0.5f)` en `Conflict` devuelve true y pasa a `Frozen`; `Tick(2f)` no congela; `Tick` en `Passed` nunca congela; `Reset` desde `Frozen` → `Idle`; `PhaseChanged` se lanza una vez por cambio.
- [ ] **Step 3:** Correr EditMode (assembly `RideSafe.Encounters.Tests`). Esperado: FAIL (no compila).
- [ ] **Step 4:** Implementar.
- [ ] **Step 5:** Correr. Esperado: PASS.
- [ ] **Step 6:** Commit `Encounters: fases, tiempo a colisión y congelado`.

### Task 5: Auto guionizado, congelado gris y presentador provisional

**Files:**
- Create: `Assets/_Project/Encounters/Runtime/Actors/ScriptedCar.cs`
- Create: `Assets/_Project/Encounters/Runtime/Presentation/IEncounterPresenter.cs`
- Create: `Assets/_Project/Encounters/Runtime/Presentation/FreezeOverlay.cs` (gris + texto provisional delante de la cámara)
- Create: `Assets/_Project/Encounters/Runtime/EncounterFeedbackSO.cs`
- Modify: asmdef de `RideSafe.Encounters` (+ `Unity.TextMeshPro`)

**Interfaces:**
- Consumes: `EncounterRun`, `CollisionForecast`, `IRideVehicle`.
- Produces:
  ```csharp
  public class ScriptedCar : MonoBehaviour {
    public void Configure(Vector3[] path, float speed, GameObject model);
    public void Go(); public void ResetToStart();
    public Mover Mover { get; }            // posición y velocidad en XZ, radio 1.2
    public bool Moving { get; }
    public float PathProgress { get; }     // 0..1
  }
  public interface IEncounterPresenter {
    void ShowTrainingFeedback(string whatYouDid, string whatToDo, string why);
    void ShowAccident(string message);
    void Hide();
    bool ConfirmPressed { get; }           // leído con tiempo sin escalar
  }
  [CreateAssetMenu] public class EncounterFeedbackSO : ScriptableObject {
    public string Key; public string WhatYouDid, WhatToDo, Why;   // ES provisional; Key para I2
  }
  ```
  `FreezeOverlay : MonoBehaviour, IEncounterPresenter`: quad gris 60 % a 0.6 m de la cámara + TMP; fundido de 0.25 s con tiempo sin escalar; `ConfirmPressed` = ambos frenos ≥ 0.8 durante 1 s o tecla `Enter`.
  `ScriptedCar` usa el prefab `Assets/_Project/Module02/Prefabs/Traffic/PF_Car_Red.prefab` como modelo, interpola por la polilínea, orienta el modelo a la tangente (las ruedas delanteras giran con la curvatura si el prefab las expone; si no, solo el cuerpo).

- [ ] **Step 1:** Implementar `ScriptedCar` (sin física; `transform` por la polilínea con `Time.deltaTime`).
- [ ] **Step 2:** Implementar `IEncounterPresenter`, `FreezeOverlay`, `EncounterFeedbackSO`.
- [ ] **Step 3:** Compilar en batch (`-quit -executeMethod` cualquiera; esperado: log sin errores de compilación).
- [ ] **Step 4:** Commit `Encounters: auto guionizado y congelado gris provisional`.

### Task 6: T2 en la escena — director del evento

**Files:**
- Create: `Assets/_Project/Encounters/Runtime/EncounterDirector.cs`
- Create: `Assets/_Project/Editor/Build/M02EncountersBuild.cs`
- Create: `Assets/_Project/Module02/Data/Encounters/FB_T2_EnteredTurningPath.asset` (vía el generador)
- Modify: `Assets/_Project/Editor/Build/M02CoreBuild.cs` (llamar `M02EncountersBuild.Add(...)` al final de `CreateScene`)
- Test: `Assets/_Project/Module02/Tests/PlayMode/Module02T2Tests.cs`

**Interfaces:**
- Consumes: todo lo anterior.
- Produces: `EncounterDirector : MonoBehaviour` con campos serializados: nombres de marcas (`_armMark = "P2_Espera_AntesDeLaT"`, `_conflictMark = "P2_Conflicto_GiroIzquierda_T"`, `_actorMark = "P2_Actor_AutoDeFrente"`), `_triggerDistance` (m antes de la marca de espera a la que sale el auto; inicial **35**), `_carSpeed` (m/s; inicial **7**), `_freezeAtSeconds` (**0.6**), `_checkpoint` (Transform), `_feedback` (`EncounterFeedbackSO`), `_mode` (`RunMode.Training`).
  Comportamiento: espera a que existan las marcas → construye la trayectoria del auto: desde `P2_Actor_AutoDeFrente` en −z (sentido contrario al alumno) hasta la z de `P2_Conflicto_GiroIzquierda_T`, arco a la izquierda del conductor (hacia +x) cruzando el ciclocarril, y recto hacia +x 20 m → `Arm` cuando el alumno entra a `_triggerDistance` de la marca de espera → `Go` + `CueShown` → cada cuadro `Tick(TimeToContact(alumno, auto))` → si congela: `Time.timeScale = 0`, `presenter.ShowTrainingFeedback(...)`, al confirmar: `Hide`, `Time.timeScale = 1`, `vehicle.PlaceAt(checkpoint)`, `car.ResetToStart()`, `run.Reset()` → si el auto completa la trayectoria sin congelar: `ActorCleared` → `Passed`.
  Checkpoint T2: 60 m antes de `P2_Espera_AntesDeLaT` sobre el eje del ciclocarril (calculado al generar, guardado como `Start_T2`).

- [ ] **Step 1:** Test PlayMode `Riding_straight_into_the_turn_freezes_before_contact`: colocar la bici en `Start_T2`, simular acelerador a fondo (vía `DesktopRideInput`) → antes de 20 s `Time.timeScale == 0`, overlay visible, y la distancia bici–auto > 0.5 m en ese instante.
- [ ] **Step 2:** Test `Yielding_lets_the_car_pass_without_freezing`: bici parada en la marca de espera → el auto completa su trayectoria, `Phase == Passed`, `timeScale == 1`.
- [ ] **Step 3:** Test `Confirm_returns_to_the_checkpoint`: tras congelar, forzar `ConfirmPressed` → bici a < 1 m de `Start_T2`, `Speed == 0`, auto en su inicio, `timeScale == 1`.
- [ ] **Step 4:** Implementar `EncounterDirector` y `M02EncountersBuild.Add(GameObject rig, IRideVehicle vehicle, Camera head)` que crea el director, el overlay y el asset de retroalimentación:
  - Key `M2/T2/EnteredTurningPath`
  - WhatYouDid: «Seguiste hacia el cruce mientras el auto de frente empezaba a girar hacia tu carril.»
  - WhatToDo: «Al ver que sus ruedas giran y que frena, baja la velocidad y espera antes de su trayectoria hasta que pase la parte trasera.»
  - Why: «Que el auto tenga que cederte no significa que te haya visto: lo que cuenta es lo que hace.»
- [ ] **Step 5:** Regenerar `M02_Core` y correr los tres tests. Esperado: PASS.
- [ ] **Step 6:** Commit `M2: T2 congela antes del contacto y vuelve al checkpoint`.

### Task 7: Verificación y nota para la reunión

- [ ] **Step 1:** Suite EditMode de `RideSafe.Encounters.Tests` + PlayMode `RideSafe.Module02.PlayModeTests` completa. Anotar resultados reales (incluidos los fallos previos de Cindy si los hay).
- [ ] **Step 2:** Captura (`Camera.Render`) del congelado gris de T2 y de la salida del garaje a `Docs/verification/module02/`.
- [ ] **Step 3:** Bitácora en `Docs/memory.md` (§11) con lo hecho, lo que falta y cómo probarlo en el Editor (teclas).
- [ ] **Step 4:** Commit `Docs: corte de M2 para la reunión del 09-12`.
