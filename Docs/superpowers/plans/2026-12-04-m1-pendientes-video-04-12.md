# Módulo 1: lo que el video del 04-12 dejó a medias o sin hacer. Plan de implementación

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** cerrar los puntos de «RideSafe - Módulo 1 - Revisión de diseño e-bike» que siguen fallando en `Video_Bike.mp4` / `Video_Scooter.mp4` (04-12), sobre lo que ya trae `dev` @ `3be001aa` (fases 1 y 2 de Cindy).

**Architecture:** cambios pequeños sobre el flujo existente. Los datos de la e-bike siguen en `VehicleProfiles` y se aplican a la escena con un lote nuevo, `Module01Review1204`, con el patrón de `Module01Review1130` (idempotente, entradas parciales, nunca `RunBatch` completo). Lo que exige geometría nueva no se hace: va a la lista de Daniel (Tarea 7).

**Tech Stack:** Unity 6000.5.4f1 en `-batchmode` (`D:\UnityEditor\6000.5.4f1\Editor\Unity.exe`), URP, I2, NUnit.

**Spec:** `C:\Users\charl\Downloads\Ridesafe_04-12-26\RideSafe - Módulo 1 - Revisión de diseño e-bike.docx` y los dos videos de esa carpeta. Plan anterior: `Docs/superpowers/plans/2026-11-30-m1-revision-diseno-ebike.md`.

## Global Constraints

- Escena: `Assets/_Project/Scene/RideSafe_Garaje_v5.unity`. Rama: `fix/m1-revision-ebike`.
- Sin modelado 3D ni geometría nueva. Mover, girar, cambiar por un modelo **existente** y materiales, sí.
- La patineta no cambia salvo que se diga (sus `MountOverrides` siguen vacíos).
- Lotes con salida al scratchpad, no a `Temp/`. Sin el relay MCP vivo al correr PlayMode.
- No se commitean `packages-lock.json`, `UniversalRenderPipelineGlobalSettings.asset`, `OpenXRPackageSettings.asset`, atlas SDF ni horneado.

## Estado medido en el video del 04-12

| Punto del documento | Estado | Tarea |
|---|---|---|
| Dirección: aro en la unión potencia–tubo de dirección | Flota delante de la horquilla, fuera de la malla | 1 |
| Presión: aro en el lateral de la cubierta | Arriba de la rueda trasera, pegado al portaequipaje | 1 |
| Miniatura propia por comprobación | Dirección, llantas y luces siguen con la bici entera | 2 |
| Faro LED con soporte, el mismo en mesa, detalle y bici | En la mesa sigue la linterna (`luz grontal.fbx`) | 3 |
| Subtítulos fuera de la silueta de la bici | Bien en la inspección; en la tarjeta final vuelven sobre la bici | 4 |
| Acceso del garaje: piso ≠ pared, sombra de contacto | Sin cambio visible | 5 |
| Nombre al apuntar, aros vecinos | Hecho por Cindy (captura `fase2/02_foco_con_nombre.png`); no se toca | — |

## Review Focus

1. **Snap a la malla con piezas finas:** un aro que cae en el hueco de una pieza con forma de aro (la cubierta) debe quedar sobre la goma, no en el centro vacío. Lo pina `Mount_queda_sobre_la_malla_de_su_pieza` (T1).
2. **Rehacer el lote dos veces** no debe mover más los aros ni duplicar nada. Lo pina `MoveEbikePoints_es_idempotente` (T1).
3. **Faro nuevo en el pedestal:** escala y giro legibles, sin atravesar el disco. Se mide con la foto del pedestal (T3).
4. **Tarjeta final con subtítulos apagados:** sin subtítulos no hay nada que mover; no debe lanzar. Lo pina `Subtitulos_suben_en_el_cierre_del_vehiculo` con `_subtitles` nulo (T4).
5. **Patineta:** ninguno de estos cambios mueve sus aros ni sus miniaturas. Lo pina el test existente `Def("Escooter").MountOverrides.Count == 0` más `Escooter_sin_encuadres_nuevos` (T2).

---

### Task 1: aros de dirección y de presión sobre la malla

**Files:**
- Modify: `Assets/_Project/Module01/Editor/Module01VehicleStaging.cs` (`MountOnPart`, ~l.346)
- Modify: `Assets/_Project/Module01/Editor/VehicleProfiles.cs` (`MountOverrides` de la e-bike)
- Test: `Assets/_Project/Module01/Tests/Editor/VehicleMountTests.cs`

**Interfaces:**
- Produces: `public static Vector3 SnapToMesh(Transform root, Transform part, Vector3 localPoint)` en `Module01VehicleStaging`: el vértice de la malla de `part` más cercano a `localPoint`, en espacio de `root`. `MountOnPart` lo usa tras `MountPositionInPart`.

- [ ] **Step 1:** test `Mount_queda_sobre_la_malla_de_su_pieza`: para cada `point_*` de la e-bike en la escena, la distancia de `mount_*` al vértice más cercano de su pieza es `< 0.01f` m.
- [ ] **Step 2:** correrlo en batch (EditMode, filtro `VehicleMountTests`). Esperado: FALLA en `point_steering` (flota).
- [ ] **Step 3:** `SnapToMesh` y llamada en `MountOnPart`. Fracciones nuevas: `point_steering` = `(.75f, .80f, .5f)` (alto y atrás de `tenedor`: potencia/tubo de dirección); `point_wheels` = `(.15f, .80f, 1f)` (cuadrante trasero-alto de `rueda_tracera1`, lado del aprendiz, fuera del portaequipaje). Ajustar en la Tarea 6 si la foto lo pide.
- [ ] **Step 4:** lote `Module01Review1204.RunMountsOnly` = abrir escena → `Module01Review1130.MoveEbikePoints()` → guardar. Correr y volver a correr los tests. Esperado: PASA, y `MoveEbikePoints_es_idempotente` (dos pasadas, mismas posiciones ±1 mm) PASA.
- [ ] **Step 5:** commit `M1: aros de direccion y presion pegados a su pieza`.

### Task 2: miniaturas de dirección, llantas y luces

**Files:**
- Modify: `Assets/_Project/Module01/Editor/VehicleProfiles.cs` (array `shots` de la e-bike)
- Test: `Assets/_Project/Module01/Tests/Editor/VehiclePartsTests.cs`

**Interfaces:**
- Consumes: `PartShot(float yaw, float elevation, float orthoSize, params string[] focusParts)`, `VehiclePartRenderer.RenderAll()`.

- [ ] **Step 1:** test `Cada_punto_de_la_ebike_tiene_encuadre_propio`: `Def("Ebike").ShotFor(id) != null` para los seis puntos; y `Escooter_sin_encuadres_nuevos`: la patineta conserva los que tiene hoy.
- [ ] **Step 2:** correr. Esperado: FALLA en steering, wheels, lights, drivetrain si no lo tiene.
- [ ] **Step 3:** encuadres iniciales: `point_steering` `(90f, .35f, .18f, "tenedor")` de tres cuartos sobre la potencia; `point_wheels` `(0f, .1f, .40f, "caucho")` la cubierta de costado; `point_lights` `(60f, .2f, .10f, "luz_delantera")` el faro en tres cuartos. `point_drivetrain` solo si falta.
- [ ] **Step 4:** lote `Module01Review1204.RunThumbnailsOnly` → `VehiclePartRenderer.RenderAll()`. Mirar los PNG: cada uno se reconoce sin texto y ninguno repite a otro. Tests PASAN.
- [ ] **Step 5:** commit `M1: miniatura propia para direccion, llantas y luces`.

### Task 3: faro delantero en la mesa de EPP

**Files:**
- Modify: `Assets/_Project/Module01/Data/Items/SO_Item_light_front.asset` (`_displayPrefab`, `_presentation`), su miniatura `Art/Thumbnails/RS_M1_E02_light_front.png`
- Modify: `Module01Review1204.cs` (entrada `RunHeadlightOnly`)

- [ ] **Step 1:** foto de solo lectura del pedestal con `light_front` y de `luz_delantera` aislada de `piezas ebike.fbx`. Si el display ya es un faro de bici con soporte, la tarea se cierra aquí (Charlie cree que ya está).
- [ ] **Step 2:** si es la linterna: `_displayPrefab` → `luz_delantera` de `piezas ebike.fbx` (el mismo faro que se revisa en la bici: «el mismo tipo de faro en la mesa, el detalle y la revisión»). `ItemPresentation` en tres cuartos (`InitialYaw = -35f`).
- [ ] **Step 3:** rehacer solo la miniatura E02 con `EppThumbnailRenderer` y foto del pedestal. Esperado: se lee como faro de bici, no atraviesa el disco.
- [ ] **Step 4:** commit `M1: faro de bici en la mesa de EPP`. Si el cliente insiste en el Knog compacto, va a la lista de Daniel (Tarea 7).

### Task 4: subtítulos fuera de la bici también en el cierre

**Files:**
- Modify: `Assets/_Project/Module01/Runtime/Flow/Module01Experience.cs:452` (`RefreshSubtitleProfile`)
- Test: `Assets/_Project/Module01/Tests/PlayMode/Module01SliceTests.cs`

- [ ] **Step 1:** test `Subtitulos_suben_en_el_cierre_del_vehiculo`: tras completar la sección del vehículo, en `Review`, `Video` y `Report` el `GazeFollower` de los subtítulos usa `SubtitleProfile.Vehicle`. Con `_subtitles = null` no lanza.
- [ ] **Step 2:** correr PlayMode. Esperado: FALLA en `Report`.
- [ ] **Step 3:** condición = `_director.InVehicleSection && Phase != "Entrance"` (o la fase que deje la bici a la vista; confirmar leyendo el flujo).
- [ ] **Step 4:** PlayMode PASA y la foto de la tarjeta final deja la bici despejada.
- [ ] **Step 5:** commit `M1: subtitulos sobre la bici tambien en el cierre`.

### Task 5: acceso del garaje legible (sin geometría nueva)

**Files:**
- Modify: `Module01Review1204.cs` (entrada `RunEntranceOnly`), escena v5.

- [ ] **Step 1:** medir: qué objeto y material son el piso de la entrada, la pared contigua y el hueco de la puerta (nombres, materiales, color medio en una foto desde la primera mesa).
- [ ] **Step 2:** si comparten material o valor: al piso de la entrada, el material de concreto del exterior u otro existente más oscuro; sombra de contacto con un decal/quad oscuro existente o `ShadowCaster` de la jamba que ya exista. Si no hay jamba ni umbral en la malla, no se inventan: Tarea 7.
- [ ] **Step 3:** rehornear si cambian materiales con luz horneada (el horneado es por escena; no se commitea). Foto desde la primera mesa: la puerta se lee hasta el suelo.
- [ ] **Step 4:** commit `M1: piso de la entrada distinto de la pared`.

### Task 6: verificación y entrega

- [ ] **Step 1:** EditMode y PlayMode completos en batch; anotar el número que pasa y cualquier fallo con su salida.
- [ ] **Step 2:** fotos de: aros pendientes, seis ✓, resumen con seis miniaturas, faro en el pedestal, tarjeta final, entrada del garaje. A `Docs/capturas/2026-12-04_pendientes/`.
- [ ] **Step 3:** actualizar `Docs/memory.md` §8 y el estado de la tabla de arriba.

### Task 7: lista para Daniel (solo lo nuevo)

- [ ] Redactar en `Docs/Pendientes_Daniel_2026-12-04.md`: faro LED compacto tipo Knog Blinder 900 con soporte de manillar (si el cliente no acepta el faro de la bici); jamba y umbral de la puerta del garaje; separar `tenedor` (contorno de dirección que acabe antes de las botellas); mallas de disco y pinza de freno; batería como pieza; válvula; reflectivos de rueda y pedal.

## Fuera del documento, visto en el video

- El «Ver explicación» del scooter reproduce el video de una e-bike, y los dos dicen «Video provisional»: es el `PlaceholderVideo`. Queda pendiente del contenido final; no se toca aquí.

## Resultado (2026-12-05)

| Tarea | Estado | Commit |
|---|---|---|
| 1. Aros de dirección y presión sobre la malla | Hecho. Dirección en el tubo de dirección (corona), no en la potencia: allí pisaba el clic del freno | `269ab053`, `9a650694` |
| 2. Miniaturas de dirección, llantas y luces | Hecho | `b5b10f43` |
| 3. Faro de la bici en mesa y pedestal | Hecho; E02 en `Module01Library` apunta al faro de la e-bike. Sin abrazadera: Daniel | `1a998b06`, `9a650694` |
| 4. Subtítulos del cierre fuera de la bici | Descartada: no cabe sin subirlos a ~28°; no lo pide el documento | — |
| 5. Piso de la entrada distinto de la pared | Hecho (material). Sombra de contacto: Daniel/rehorneado | `8e5437ab` |
| 6. Verificación | EditMode 964/966 + arreglo; PlayMode 29/33 (3 demos saltadas, 1 fallo del módulo 0 ajeno) | — |
| 7. Lista para Daniel | `Docs/Pendientes_Daniel_2026-12-04.md` | — |

Capturas: `Docs/capturas/2026-12-04_pendientes/`.
