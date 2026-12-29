# RideSafe — estado del proyecto

> Documento vivo. Se actualiza a medida que avanza el trabajo.
> Última actualización: 2026-12-16 — **módulo 2 en dos recorridos (Esteban, 15-12)**: práctica P1 → P3 con todas las
> ayudas y evaluación T1 → T2 sin retroalimentación hasta el final; cierre con **3 insignias** (gris / media / llena),
> vídeo de la evaluación y aprobó o no. **Cindy: el encargo de las insignias está en §11, «2026-12-15», apartado
> «Insignias del M2 — encargo para Cindy».** Antes, 2026-12-14 — módulo 1, reunión del 09-12 (§11). Todo entra a
> `dev` junto con lo de Daniel del 16-12 (§3).
> Antes, 2026-12-09 (tarde) — **módulo 2: los cinco eventos en una sola pasada de corrido, en el orden
> de la calle (T1 → T2 → E1 → E2 → T3), y T1 se juzga al salir a la calle** (apuntes de Charlie, §11).
> Antes, 2026-12-09 — los cinco eventos en dos pasadas sobre la ciudad de Daniel (`M02_Ruta`).
> Antes, 2026-12-08 — **módulo 2: la e-bike se conduce por la ciudad de Daniel** en
> Quest 2 y en PC, con carros, semáforo y 62 peatones 3D que caen al golpearlos. FPS en Quest 2:
> media 65; la avenida a 72, el barrio de la casa a 43–57 (§11).
> Antes, 2026-12-05 — lo que el video del 04-12 dejó a medias de la revisión de diseño
> e-bike, sobre las fases 1 y 2 de Cindy: aros de dirección y presión sobre su pieza, miniaturas propias
> de dirección/llantas/luces, el faro de la bici en vez de la linterna (E02) y el piso de la entrada del
> garaje más oscuro que la pared. Lo que exige 3D: `Docs/Pendientes_Daniel_2026-12-04.md` (§11).
> Antes, 2026-11-06 — el podio del artista bajo los EPP; revisión del vehículo y resumen
> final sin puntaje, botones finales a la vista, luces de costado, piezas de la patineta y repetir
> solo la sección del vehículo al reprobarla (§11).
> Antes, 2026-11-04 — «Revisa tus elecciones» y «Evaluación de tus elecciones» de
> la sección de EPP en cuadrícula de tarjetas con el render de cada EPP (63 renders propios), píldora
> «Puntaje: N» y solo el título; esos dos paneles y el del video a 1.3×; M0 sin «Selected», vehículos
> solo «E-bike» / «E-scooter», «Ajustes» sin postura y títulos de un ancho estándar con el texto
> centrado; bienvenida del M1 sin hueco; el control de la pista acostado de perfil; luces de la v5
> rehorneadas otra vez (§11).
> Antes, 2026-10-29 — luces de la v5 rehorneadas en 6000.4.9f1 (CPU), paradas según
> las mesas y variantes P31–P36, iconos X / – / ✓, H2 al 70 % de H1, todo centrado, Módulo 0 con
> título sobre la puerta, iconos de navegación, inglés por defecto y ubicación con banderas,
> cajas ajustadas al texto y la puntuación final dentro de «Mi Elección» (§11).
> Antes, 2026-10-28 — el arte de EPP del artista en v5 a su pose exacta, 4 paradas
> (una por mueble), 61 elementos con modelo y **0 «!»**, clic por la forma, gafas dañadas como
> material, el bug de I2 que dejaba textos destruidos suscritos al idioma, filas de «Mi preparación»
> a la altura de su nombre y el video sin el filtro azul (§11).
> **Corrido aquí ese día: EditMode 706/706 (1 inconclusivo) y PlayMode 24/24, las cuatro suites juntas.**
> Locución completa (52 audios generados ese día). Lo abierto: la pregunta de O07 (§8).
>
> Antes, el 2026-10-23 — `dev` traída aquí (`e75e876`): el **foco al revisar un punto
> del vehículo** (`FocusDome`, §11) y el arreglo de `ComposeTheaterVideo`. §3 al día; la revisión
> de ese commit dejó dos notas en el apartado técnico de §8.
> **Corrido aquí ese día: EditMode 581/2/1 y PlayMode del M1 2 de 6.** Los 4 fallos son de
> contenido —el nombre del EPP sale de la columna «Elemento» del Excel y no cabe en el popup, y
> `M1/Legend_Correct` sin traducir—, no del foco (§4 y §8).
> Antes, el 2026-10-22: `dev` traída a `feat/garaje-v6` (`432ee27`).
> La tanda de Cindy del 2026-10-20/21 ya está aquí: isotipo junto a los títulos, semáforo en los
> iconos, cajas de título del M0, e-bike nueva despiezada, «Atrás» del M0 y «Estación anterior»
> (§11). Antes, el 2026-10-16 (noche, 3): revisión de las UIs: cada pantalla en una caja,
> tutorial más pequeño y que ya no sale sobre el video, SpriteAtlas de la UI (§11). Antes, (noche,
> 2): arreglos de la prueba: el calzado se ve en el
> pedestal y toda la rueda delineada es clicable. Antes, esa noche: limpieza de assets sin uso y
> optimización para Quest (`198bb1e`). Por la tarde: la categoría de I2 pasa a `M1/`, locución de los 18
> elementos en dos idiomas, y el EPP elegido se queda en la mesa en verde
>
> **Lo que falta hoy, con nombres y números: `Docs/Pendientes_Reunion_2026-10-12.md`.**

---

## 1. Qué es

Experiencia VR de formación en movilidad (bici eléctrica / patinete) para **Meta Quest**.
Hoy se prueba en **modo PC con mouse**; el VR y el build de Android no son el objetivo inmediato.

- Unity **6000.5.4f1** para todo el equipo desde el 2026-11-30 (es lo que dice `ProjectVersion.txt`).
- URP, AutoHand para manos e interacción, **I2 Localization** para textos.
- Escenas: `Assets/_Project/Scene/RideSafe_Garaje.unity` (la de siempre) y
  **`RideSafe_Garaje_v5.unity`** (la nueva, con el garaje del paquete de arte).
- Idiomas: **English (en)** y **Español (es-CO)**.

---

## 2. Documentos de diseño

Hay dos PDF y **se contradicen**: `RideSafe VR GDD VF1` (BETA FINAL v0.9) y
`RideSafe_VR_Module_Narratives_v2.0`.

Para el módulo 1 **manda la narrativa v2.0**: es posterior, es la única con detalle
suficiente para construirlo, y es la que el equipo siguió al generar `PF_Module01_UI`.

| Tema | GDD v0.9 | Narrativa v2.0 | Decidido |
|---|---|---|---|
| Transferencia cambiada | La exige | La elimina (§4.10) | Fuera, fase 2 |
| Duración M1 | 2:00 | 3–4 min | 3–4 min |
| Familiarización de controles | Antes del M1 | Después (§4.11) | Después |
| HUD de velocidad | Persistente | Prohibido | No aplica al M1 |

**Ojo:** la narrativa declara canónico un `RideSafe_VR_GDD_v2.0_Evidence_Based.md`
que el equipo nunca compartió. Si aparece, hay que revisar la spec.

Spec y plan del módulo 1 (borrados el 2026-10-27; lo que importa está en §12, «2026-10-05»).

---

## 3. Ramas y estado de git

- **2026-12-16:** `fix/m1-reunion-12-09` (M1 de la reunión del 09-12 y M2 en dos recorridos, con `feat/m2-eventos`
  dentro) fusionada con `origin/dev` (Daniel: `e920bf3c` y `4c052d94`, módulos 2, 3 y 4) y llevada a `dev` con
  `--no-ff`. `main` sigue sin tocar (decisión pendiente de Charlie). Churn del Editor (atlas SDF) en un stash.

- **`main`** — rama compartida. Cindy trabaja aquí. Va por detrás: su punta (`ffcc058`) es
  ancestro de `dev`.
- **2026-11-17:** `dev` en `12de0c8` (ciudad y flechas de Daniel), con lo de la reunión del
  11-11 **sin commitear** (bitácora de ese día). Churn del Editor en el stash
  «churn editor 2026-11-17».
- **`dev`** — **al día y pusheada** (`e75e876`, 2026-10-23). Tiene todo: el garaje
  **v9**, el módulo 1 entero con sus 4 estaciones, el patinete despiezado, los materiales e
  iluminación de Cindy, la tanda de UI del 2026-10-20/21 (isotipo, semáforo, cajas de título,
  e-bike nueva despiezada, «Atrás» del M0 y «Estación anterior»), el catálogo de 32 EPP del Excel
  y el **foco al revisar un punto del vehículo**.
- **`feat/garaje-v6`** — la rama de trabajo. **Se quedó dos commits por detrás de `dev`**
  (`581af73`): le faltan el catálogo del Excel y el foco. Ya no es la punta; hoy se trabaja
  sobre `dev`.
- **`feat/garaje-v5`** — congelada, muy por detrás. No usarla.
- **`Feature/tutorial`** — la de Cindy. Su último commit ya está integrado; lo que suba a partir
  de ahora hay que traerlo **con cuidado**, porque sus importaciones caen en `Assets/CITY` y
  duplican GUID. Ver §9.

**2026-10-23 — `dev` traída** (`581af73 → e75e876`, avance directo, 28 ficheros). Un commit de
Cindy, el del foco. Aparté antes el churn del Editor con `git stash push` (`stash@{0}`,
`unity-churn-pre-pull-2026-10-23`) y **acertó**: el commit hornea glifos nuevos en las tres mismas
fuentes SDF que el Editor de aquí había dejado con la tabla vacía, así que el avance directo
habría chocado. Ese stash no se repesca.

**2026-10-22 — `dev` traída a `feat/garaje-v6`** (`83a8fb4 → 432ee27`, avance directo, 195
ficheros). Los 3 commits de Cindy son del 2026-10-16/21: `90dd1e5` correcciones de UI, `6ba024e`
las UIs del M0 y el M1, y `432ee27` el «Atrás» y la e-bike nueva. Verificado aquí: los objetos de
LFS bajaron con contenido real (no punteros), la escena reabre con 28 raíces, no hay errores de
compilación —solo los 4 de Odin, que son ruido— y **EditMode da 525/527**, los mismos números que
anotó ella, fallando solo los 2 de `Garaje_Test`.

**Para traer cambios hay que apartar antes el churn del Editor.** Abrir con 6000.5.4f1 deja
siempre modificados `packages-lock.json` (URP 17.5, ugui 2.5, test-framework 1.7),
`UniversalRenderPipelineGlobalSettings.asset` y `OpenXRPackageSettings.asset` (fileIDs
reordenados), y a veces los atlas SDF. Eso **bloquea el avance directo** si el otro lado toca los
mismos ficheros. La receta: `git stash push -u` solo de esos ficheros, avanzar, y dejarlos volver
a ensuciarse —no se commitean, igual que el horneado—. Los atlas SDF sí conviene soltarlos y
quedarse con los del otro lado.

**2026-10-16 — lo de Cindy ya está commiteado** (`7e98a68` y `e750492`): el tutorial agnóstico,
los paneles del M0 y el M1. Entró **todo en un commit**, incluido lo que su propio plan decía
dejar fuera: `packages-lock.json`, `Assets/Settings/*`, `OpenXRPackageSettings`, las fuentes SDF
y `Assets/_Recovery/0.unity` (3,4 MB de escena de recuperación que sobra en el repo).

**2026-10-16 (noche) — `198bb1e`, de Cindy: limpieza y optimización para Quest**, ya subidas
(detalle en la bitácora). Ese commit **quita `Assets/_Recovery/`**, así que lo de arriba ya no
aplica. Queda sin subir solo el borrado de `Assets/___www.unityassetcollection.com___.txt`.

**El horneado NO se commitea** hasta que el equipo acuerde una versión de Unity. El que está en
el repo es de 6000.5.4f1 y **no carga en 6000.4.9f1**: a Cindy le sale la escena negra. Ella
rehízo el suyo en su versión y se quedó sin subir, a propósito.

**Falta avisar a Cindy de que `dev` se movió**, porque ella trabaja sobre
`RideSafe_Garaje.unity` y ahora `dev` trae el mundo del **v9**, el horneado nuevo y una
estación más.

**La escena sigue llamándose `RideSafe_Garaje_v5.unity` pero su mundo ya es el v9.** El nombre
se conservó a propósito: cambiarlo habría roto las referencias de la lista de build, el montador
de presentación y los tests, a cambio de nada.

---

## 4. Qué funciona hoy

### Módulo 0 — verificado corriendo
Navegación completa, 35 textos localizados, cambio de idioma en vivo, narración con
subtítulos palabra por palabra, video final, colliders del garaje.

Desde el 2026-10-16, en la pantalla de vehículo:
- **Tarjetas ajustadas al texto** (`FitCardToContent`): cada tarjeta mide lo que su nombre en el
  idioma elegido; al seleccionarla crece lo justo para poner el check a su lado. Siempre queda
  centrada sobre su vehículo.
- **Barra de confirmación en dos líneas**: la frase del vehículo y «¿confirmar para continuar?»
  ya no se pisan.
- **Vitrina propia fuera del garaje** (`Module00 Vehicle Showroom`): copias de exhibición de la
  e-bike y la patineta, a escala 0,6 y a 2,25 m, sobre copias de la plataforma con partículas,
  bajo sus etiquetas. El vehículo elegido gira con sus partículas (`VehiclePreviewController`).
  Los vehículos reales del M1 no se tocan.

### Tutorial — agnóstico, montado en la v5 (2026-10-16)
Un apoyo que **no conoce ningún módulo** y no modifica su código. Muestra el Touch Plus de la mano
dominante con el gatillo iluminado, resalta dónde actuar y, solo la primera vez, una frase corta.

- **Cuándo aparece:**
  - la primera vez de cada tipo de interacción (interfaz u objeto 3D) en la sesión;
  - cuando el usuario se atasca: 10 s sin un clic, con todas las opciones resaltadas por igual
    y sin texto.
- **Cuándo calla:** se pausa con un video o una narración, y está en pausa en la orientación
  del M1 (`TutorialPause` dentro de `TutorialHelp`).
- **Dónde se coloca:** abajo al centro; si ahí tapa un panel, se aparta al lado que menos tape.
  Un roce de menos del 5 % de su tarjeta no cuenta (`HintSpot.Tolerance`): en Welcome el borde
  rozaba «Comenzar» y el control se iba al lado sin motivo.
- **Cómo lo llama un módulo (solo si hace falta):** `TutorialHelp.Show/Stop/Resume/Pause`, o los
  componentes `TutorialCue` / `TutorialPause`.
- **Spec y plan:** borrados el 2026-10-27; el resumen de lo que importa está en §12, «2026-10-15».
- **Montaje:**
  - menú `RideSafe → Tutorial Help → Montar en RideSafe_Garaje_v5`, idempotente; quita el
    objeto `Tutorial` viejo;
  - los textos se añaden con `RideSafe → Tutorial Help → Añadir textos (I2)`.
- **El halo de los objetos 3D vive en el tutorial**, no colgado del objeto: lo sigue cada frame
  y se oculta con él. Colgado, el M1 lo copiaba al pedestal junto con el EPP. Un objeto fundido
  por el static batching no lleva halo.
- **Tests:** 70 de EditMode en `TutorialHelp.Tests`.
- **El tutorial viejo** (`Systems/Tutorial`, basado en TaskSequence) sigue en el repo porque lo
  usa `Garaje_Test`; su retirada es una limpieza pendiente.

### Módulo 1 — lógica y presentación, las dos probadas corriendo

Los **6** tests de PlayMode corren sobre la escena real y **entran pulsando Begin**, no por
atajo. Verdes dos corridas seguidas el 2026-10-14, junto con **347 de 349 de EditMode** —los 2
que fallan son los de siempre del módulo 0, que vienen de la rama del tutorial—.

**Hoy van 2 de 6, y es contenido, no maquetación** (corrido aquí el 2026-10-23: EditMode
**581/2/1**, PlayMode del M1 **2/4**). Los 4 fallos son dos textos que no caben, y ninguno es
regresión del foco:
- **El nombre del EPP necesita 753 px y el popup tiene 580.** El término `M1/Item_HelmetOk` de
  I2 dice «Casco certificado, íntegro, talla correcta y abrochado» / «Certified helmet, intact,
  correct size and fastened», que es **literal la columna «Elemento» del Excel**: una descripción
  de especificación, no una etiqueta. Al rehacer el catálogo contra la hoja entró como *nombre*.
  Rompe 3 de los 4 tests, siempre en `helmet_ok`.
- **`M1/Legend_Correct` sale como clave cruda** y pide 151 px donde hay 120. Es la traducción que
  falta; traducida («Correcto» / «Correct») cabe.

Desde la tanda del 2026-10-12 el módulo además: esconde el EPP de la mesa mientras gira en el
pedestal y lo deja escondido al llevárselo puesto; atenúa el garaje durante los videos; no deja
saltarse el video; exhibe el vehículo en un punto único y lo gira por zona; y desde el v8 **delinea la
pieza real** del punto que toca (manubrio y rueda trasera), dejando el `!` solo donde no hay
pieza; y cierra con «Mi Elección», la nota con rango y los dos botones que esa
nota desbloquea. **Desde el 2026-10-14 el patinete también llega despiezado**, y delinea tres de
sus cinco puntos: dirección, freno y rueda trasera.

| Lo que se pidió | Estado |
|---|---|
| Puerta del garaje + fade + teleport | hecho y afirmado |
| Moverse entre las 6 zonas | hecho; el test exige llegar al ancla con 5 cm y 1° |
| Fade entre zonas | hecho; el test exige `alpha >= .99` en **cada** cambio |
| EPP al frente girando 360° | hecho; el test exige que el modelo gire |
| Popup con el nombre arriba | hecho; el test exige que no empiece por `Module1/` |
| Popup de confirmación con Sí/No | hecho; se pulsa por raycast, no por `Accept()` |
| Lista lateral siempre visible | hecho |
| Reporte final en pantalla | hecho; el test exige ver `point_brakes` |

Todos recorren el **módulo 0 real** (Language → Jurisdiction → Vehicle → Comfort) y ninguno
escribe en la escena: el interruptor es `Module01Experience._quickStart`, que hoy va **vacío**
para que al abrir la escena a mano se vean las cinco pantallas. Si alguien se lo asigna, los
tests se marcan *ignorados* diciendo por qué, en vez de fallar sin explicación.

- `El_modulo_recorre...` — recorrido completo con subtítulos encendidos
- `Rechazar_el_casco...` — rechaza el casco bueno y lo reporta como omisión crítica
- `Elegir_patinete...` — pulsa la tarjeta del patinete y afirma que el director usa ese perfil,
  que el patinete se ve y que la bici queda apagada
- `El_patinete_recorre_sus_zonas...` — las seis zonas enteras con el patinete, afirmando que cada
  contorno cuelga de su pieza, que el signo se calla donde hay contorno y que la esfera clicable
  se muda encima de lo que brilla. **Hasta el 2026-10-14 nadie recorría el patinete**: el test de
  arriba se paraba en el onboarding, y con el patinete en malla única eso bastaba

**Lo que ya no cubre ningún test:** la entrada rápida con `SO_Module00_TestSettings`.

Desde el 2026-10-16:
- **Los `!` de la e-bike reciben el clic.** Antes la zona clicable era la esfera del punto,
  8 cm de radio y **26 cm por debajo** del signo, invisible. Ahora cada `!` tiene un hijo
  `ClickArea`: trigger de 12 cm en capa Default, que se apaga con el signo y entrega el clic
  al punto.
- **«Revisa tus elecciones» crece con la lista** (`GrowWithContent`): con 7 elementos ya no
  pisa el aviso ni los botones.
- **«Mi Elección» va en una sola columna** (`ColumnComposition`): barra, nota y lista miden
  lo mismo, el título está centrado en las dos direcciones y la nota va bajo la barra.
- **Los botones finales siguen a la lista** (`FollowBelow`).
- **Arreglos sobre el prefab sin regenerarlo:** `RideSafe → Módulo 1 → Arreglar composición de
  paneles`. En la escena hay otro menú: `Quitar sobrescritura de la nota de Mi Elección`.
- **Pendiente de comprobar:** los 6 tests de PlayMode del M1 tras estos cambios.

---

## 5. Arquitectura del módulo 1

### El motor ya existía

`TaskSequence` (de Cindy) es el motor: `TaskSequenceSO` como dato, `TaskStepData` con
clave de localización y de audio, y el runner con fases
`Prepare → Present → WaitForInteraction → Validate → Feedback → Complete → Cleanup`.

### Modularidad entre vehículos: por contexto, no por código

`ContextRequirement` compara la clave `vehicle`. Hay 6 secuencias; las 3 del vehículo
exigen `vehicle == ebike`. Esta regla aplica a todos los módulos.

**Resuelto el 2026-10-07 (tramo 1).** El director tiene `List<VehicleProfileSO> _vehicles` y
`SelectVehicle(string)`, que llama `Module01Experience.StartZones` con el valor del contexto,
justo antes de `Begin()`. Sin elección usa el primero de la lista; con un vehículo sin perfil
avisa por consola y conserva el anterior, en vez de dejar la sección de vehículo vacía.

Queda desmentido el «añadir el scooter es cero líneas de código» de la spec §3.2. Hoy los dos
perfiles comparten las mismas 3 `ZoneSO`, así que el recorrido coincide por contenido; la lista
es lo que guarda que siga valiendo si algún día divergen.

### Enlace por nombre, nunca overrides en el prefab

Patrón de Cindy (`Module00TutorialBinding`): los componentes se localizan en runtime por
id de panel y nombre de objeto. Cada binding expone `FindMissing()` que un test ejecuta
contra el prefab. **Esto resolvió la vieja trampa de "regenerar prefabs borra el cableado".**

### Localización

`Cachacos.ILocalizationProvider` + `I2LocalizationProvider`, resuelto por `ServiceLocator`.
Evita que `RideSafe.UI` dependa de I2, que no tiene asmdef. `MenuRuntimeTextLocalizer`
quedó obsoleto frente a `UIText`; falta unificar.

### Código del módulo 1 — `Assets/_Project/Module01/`

| Pieza | Qué hace |
|---|---|
| `SafetyItemSO` / `ZoneSO` / `Module01CatalogSO` | catálogo con las 4 categorías |
| `VehicleProfileSO` | vehículo, su modelo, sus zonas y **qué pieza delinea cada punto** |
| `SelectionLedger` / `SelectionReport` / `SelectionGrader` | puntuación pura, sin Unity |
| `ReadinessDecision` | go/no-go contra lo encontrado |
| `WorldObjectTaskEntity` | entidad 3D vía EventSystem; sirve con mouse y con AutoHand |
| `Module01Binding` | enlaza `PF_Module01_UI` por nombre, con `FindMissing` |
| `ReportPresenter` | pinta el reporte, repinta al cambiar idioma |
| `ItemInspector` | presenta el objeto y confirma |
| `ZoneRunner` | conecta entidad, inspector y libro por zona; avisa a los `IInspectionCue` |
| `IInspectionCue` | cómo señala un punto: el signo `!` o el contorno. El recorrido no sabe cuál |
| `InspectionMarker` | el signo `!` flotante. Se **silencia** si su punto tiene contorno |
| `InspectionHighlight` | delinea la pieza real: hijo con su misma malla y casco invertido |
| `GuidedTour` | fade y reposición del rig |
| `VehicleStage` | enciende la malla del vehículo elegido, apaga la otra y la gira por zona |
| `Module01Director` | encadena las seis zonas y los dos reportes; elige perfil de vehículo |
| `Module01Context` | publica `vehicle` / `language` |

### Herramientas de editor (menú `RideSafe → Módulo 1`)

- `Crear datos de la primera pasada` — catálogo, zonas, greybox y **los 2 perfiles de vehículo**
- `Crear secuencias de zona` — las **9** `TaskSequenceSO` (3 personales + 3 por vehículo)
- `Usar modelos reales en vez del greybox` — apunta los 2 perfiles a `ebike.fbx` y `scooter.fbx`
- `Cablear los vehículos en la escena abierta` — perfiles y `VehicleStage` sobre la escena viva
- `Etiquetar entidades en la escena abierta` — pone las entidades sobre los objetos de arte,
  crea las que falten y borra las huérfanas. **Es la vía para cambiar un modelo, añadir un EPP
  o recibir un garaje nuevo sin regenerar la escena.**
- `Montar escena jugable con el garaje nuevo` — **PELIGRO: regenera, no edita.** Ver §9
- `Quitar Batching Static a los objetos que se inspeccionan (Garaje_v5)` — idempotente; deja los
  demás flags (GI, oclusión) y guarda la escena. Correrlo si llega un garaje nuevo (§9)

`Assets/_Project/Tools/Editor/HeadlessTestRunner.cs` corre los tests sin abrir la ventana;
deja el resultado en `Temp/ridesafe-tests.txt`.

---

## 6. Contenido

### Catálogo de EPP — 13 elementos en 4 zonas

| Zona | Elemento | Categoría | Modelo |
|---|---|---|---|
| head | Casco apto | Núcleo | `df_g_helmet_01.fbx` |
| head | Casco no apto | Inapropiado | `casco 1.fbx` |
| head | Gafas | Opcional | `gafas.fbx` |
| clothing | Calzado | Núcleo | `botas.fbx` |
| clothing | Chaleco reflectivo | Según condición | `chaleco refectivo.fbx` |
| clothing | Ropa o cordones sueltos | Inapropiado | `bufanda 01.fbx` |
| trousers | Pantalón ajustado | Núcleo | `jean_ajustado_doblado 1.fbx` |
| trousers | Pantalón ancho | Inapropiado | `jean ancho doblado.fbx` |
| trousers | Pantalón deportivo | Opcional | `pantalon deportivo doblado.fbx` |
| clothing | Coderas | Opcional | `codera.fbx` (par) |
| clothing | Rodilleras | Opcional | `rodillera.fbx` (par) |
| load | Carga asegurada | Núcleo | `guaya candado.fbx` |
| load | Objeto en mano | Inapropiado | `MobilePhone_01.fbx` |

**Cuál casco es cuál lo confirmó Charlie el 2026-10-07: el bueno es `df_g_helmet_01`.** Hasta
entonces estaba al revés y el módulo enseñaba lo contrario. La zona `clothing` recuperó su
riesgo el 2026-10-14 con la bufanda; `ZonesWithoutRisk` quedó vacía.

**Sin confirmar:** cuál de los dos cascos se ve dañado. Si está al revés, el aprendiz
aprende lo contrario. Hay un tercero disponible, `casco.fbx`.

Vehículo: 5 puntos (`point_steering`, `point_brakes`, `point_electrics`, `point_wheels`,
`point_lights`) en 3 zonas. **No están sobre el `ebike`**, aunque este doc lo dijera: son
esferas de 0.15 en fila en `y=1.30, z=0.80`, bajo `Module01_Spawned`, sin tocar ningún
vehículo. Los items no tienen `DisplayPrefab`. Arreglarlo es el tramo 2 de §10.

**Condición de la escena: día claro.** Por eso el chaleco es "aceptable pero no exigido".
Cambiarla a lluvia es la variable de la transferencia de fase 2.

### Localización

Categoría `Module1/` en `Assets/Resources/I2Languages.asset`. **Las 38 claves que pide el
código están las 38, en inglés y español, sin celdas vacías** (verificado 2026-10-07 contra
el asset). Lo que este doc decía de "~25 términos sin texto" ya no aplica.

La hoja de Charlie (`I2Loc RideSafe Localization`, Google Sheets) va **por detrás** del asset:
su pestaña `Module1` tiene 2 claves (`M01_Welcome`, `M01_Video`) frente a las 38 del asset.
Si alguien reimporta desde la hoja, borra 38 términos ya traducidos. Volcado en
`Docs/Module1_terminos_I2.tsv` para alinearla. Ojo: el idioma del asset se llama `Español`,
no `Español [es-CO]` como la hoja.

La pestaña `Menu` de la hoja (39 claves) está casi toda muerta: el código solo usa 3, desde
`MenuRuntimeTextLocalizer`. Las otras 36 duplican la pestaña `M0`, que sí cuadra con el código.

### Multimedia pendiente

Los dos videos de revisión y las líneas de voz del módulo 1. Los hace Charlie.

---

## 7. El paquete de arte

`garage v5.unitypackage` (1.7 GB) importado el 2026-10-05. Los GUID coincidían, así que
Unity escribió **sobre** `_Project/Models/CITY` sin crear carpeta duplicada.

Llegaron: el interior del garaje, casa y fachadas, **los dos vehículos** (`ebike`,
`scooter`), y los EPP (casco, gafas, chaleco, botas, guante, candado, guaya, luz delantera
y trasera, teléfono). La escena de arte `CITY/scenas/Garage.unity` trae todo montado con
12 Area Lights, probes y volumen de post.

`RideSafe_Garaje_v5` = la escena de lógica más ese mundo trasplantado.
**370.038 triángulos**, frente a los 648.614 de antes. El presupuesto de Quest es 150–350k.

---

## 8. Pendientes

### Para que la demo se vea

Todo lo de esta lista quedó hecho y afirmado por el test el 2026-10-06. Lo que sigue abierto:

- [x] ~~**El scooter**~~ — **DESCONGELADO y hecho el 2026-10-12**, porque la reunión pidió en su
      §4 justo lo que era el tramo 2: punto único de exhibición, el vehículo girando por zona y
      los 5 puntos colgando de la malla. Los dos vehículos comparten el punto del centro del
      garaje y `VehicleStage` recuelga los puntos del que esté encendido.
      **Ojo:** sus 3 `TaskSequenceSO` existen y filtran bien por `vehicle == escooter`, pero
      —igual que las de la e-bike— **siguen sin pasos y nadie las ejecuta**: el módulo lo mueve
      `Module01Director`, no `TaskSequence`. Eso sigue pendiente para los dos vehículos.
- [x] ~~Volver a encender `LogoPlate` y `Tagline`~~ — **descartado el 2026-10-07.** El logo vive
      en la puerta del garaje y Charlie no piensa volver a encenderlos. Siguen apagados como
      override de la instancia en la escena.

### Contenido

- [ ] **O07 «Gafas» (+1, «evitan polvo e insectos»): ¿son las «de construcción»?** La PO dijo el
      2026-10-28 que las gafas de seguridad de construcción, el snorkel y lo que no está dañado
      «son de otros usos, ni bueno ni malo» (peso 0). O07 usa el modelo transparente
      `gafdas de seguridad.fbx`, el mismo que H07 con su material rayado. Si O07 debe ser neutral,
      falta decidir qué modelo representa a O07. P05 (snorkel), P06 (deportivas) y P08 (de
      trabajo) ya son neutrales.

- [ ] **Dónde se enseña el `_Risk` en el reporte.** Los 18 textos del «por qué» están en I2 y
      **no los lee ningún código**: `SafetyItemSO.RiskKey` solo existe como propiedad. Charlie
      aprobó que salgan **solo en los elementos que estuvieron mal** —en los aciertos no enseñan
      nada y alargan una pantalla que ya iba justa—, pero falta montarlo. Ojo: **no** van por
      voz; locutarlos sesga la elección (bitácora 2026-10-16).
- [x] ~~**Cómo puntúa la selección de EPP**~~ — **decidido el 2026-10-22 e implementado.**
      Manda el Excel del cliente, `RideSafe_VR_equipment_image_reference_library_2026-10-19.xlsx`,
      **tal cual**: la pestaña «Sistema de puntuación». La columna **B («Categoría»)** decide a qué
      bloque va cada elemento —Esencial → `Core`, Recomendada condicional → `Optional`, Peligrosa →
      `Inappropriate`— y la **O («Peso / puntos»)** cuánto vale dentro de su bloque.
      - `essential_score` = REDONDEAR(70 × peso seleccionado / peso aplicable; 1), de 0 a 70.
      - `hazard_score` = MAX(0; 30 − deducción por grupos), de 0 a 30.
      - `safety_score` = los dos sumados. Todo lo esencial y ningún peligro = **100**.
      - **La deducción es por GRUPO, no por elemento** (columna «Grupo / regla»): los dos cascos
        rotos son `helmet_integrity` y descuentan 30 una vez, no 60; los audífonos y los AirPods
        son los dos `auditory_occlusion`. Con los 11 peligros visibles la deducción llega a 185,
        topada en 30. **Un solo peligro de 30 se lleva el bloque de riesgo entero.**
      - **Lo opcional no entra en la nota: va al bono de preparación**, `preparedness_bonus` =
        MIN(15; suma de bonos aplicables seleccionados). Implementado el 2026-10-22. Es la salida
        de la hoja a un problema real: si lo recomendado restara al no llevarlo sería la
        penalización falsa que la narrativa prohíbe, y si sumara a la nota, «llévatelo todo» sería
        la estrategia ganadora. El aprendiz ve dos cifras: cuán seguro va y cuán preparado vino.
        - El bono de cada elemento sale de la **misma** columna «Peso / puntos»: chaleco
          reflectivo 3, guantes 2, multiherramienta 1. **Son 16 entradas que puntúan y suman 27**,
          con tope 15 (comprobado contra la tabla el 2026-10-23; antes aquí decía «los 14 suman
          25», que se quedaba corto). Lo más que se puede cobrar de verdad son **25**, porque
          O01 y O02 son excluyentes y solo paga el mejor. En los dos casos el tope de 15 manda,
          así que ninguna nota cambia: era un error de cuenta, no de código.
        - **Las dos luces dan bono en día claro, y así está puesto.** La hoja dice de E02 y E03
          «15 de peso esencial si aplica; **+1 de bono en día claro**» (`daylight_bonus = 1`), y
          la tabla las declara `Opt` con peso **1**, no `Core` con 15. Por eso el pool esencial
          de día son 65 y las luces no se pierden: pasan al otro marcador. De noche vuelven a
          `Core` con peso 15 y el pool sube a 95.
        - **El par excluyente** (`exclusive_bonus_with`): la prenda fluorescente de día (+2) y el
          chaleco retroreflectivo de noche (+3) son la misma precaución para dos escenarios, así
          que llevarse las dos cobra solo la mejor. Es campo aparte de `HazardGroup` **a
          propósito**: las gafas transparentes y las de sol comparten grupo `eye_protection` en la
          hoja y aun así NO están declaradas excluyentes, así que sus bonos sí suman.
        - Al combinar secciones el tope se aplica **una sola vez**; se suma `BonusEarned`, no el
          ya topado.
      - El pool esencial es el **aplicable al escenario**. En día claro son 65 (casco 40, calzado
        20, ropa ceñida 5) y las dos luces quedan fuera por ser «esencial condicional»; de noche
        el pool sería 95 y los pesos se reparten solos.
      - `SafetyItemSO.Weight` guarda el peso y `HazardGroup` el grupo. Peso por defecto 1; peso 0
        deja el elemento en la mesa y fuera de la nota, que es el caso del teléfono (N01, neutral).
      - **La nota y la decisión de avanzar son dos cosas distintas, y la hoja las separa a
        propósito.** `can_advance_to_preop` = faltas esenciales < 2 **Y** peligros < 2. Divergen de
        verdad: un casco roto deja la nota en 70 —suspende el corte de 75— pero es un solo peligro,
        así que la hoja manda avanzar con feedback. En `SelectionScore` son `CanAdvance` y
        `UnlocksNextModule`; este último es el ≥75 % de la reunión y **no sale del Excel**.
      - **Ojo con lo que NO dice el Excel:** Charlie describió primero la regla de viva voz como
        «los esenciales suman 100 y las peligrosas restan 100», y se llegó a implementar así. No es
        lo que dice la hoja —son 70 + 30— y el 2026-10-22 zanjó que manda la hoja. La diferencia
        importa: con 70/30 el que no toca nada saca **30**, no 0, y lo que lo para es el contador
        de esenciales, no la nota.
- [ ] **El catálogo se rehace contra la biblioteca del cliente (en curso, 2026-10-22).**
      `Module01Library` (en `Module01/Editor/`) es la transcripción del Excel y **la fuente
      única**: cada fila lleva su ID de la hoja (E01, O04, H13…), su peso, su grupo de peligro,
      su mesa y su FBX. `Module01LibraryTests` la ata al documento: pool esencial 65, peligros
      255, los dos grupos compartidos, el par de bono recíproco y que **todo modelo declarado
      exista en disco**.
      - **Lo que hay en la escena hoy está mal**: son los EPP que Daniel modeló para adelantar
        trabajo, no los que pide el cliente. De los 13, **8 hacen match** y **5 se retiran**:
        bufanda (`clothing_loose`), jean ancho (`trousers_loose`), pantalón deportivo
        (`trousers_tech`), coderas y rodilleras. Quedan apuntados en
        `Module01Library.RetiredItemIds` para que su ausencia se lea como decisión.
      - **16 de los 32 ya tienen modelo** (8 de la carpeta `EPPS ESCENCIALES` del v11 y 4
        sueltos, más los 4 que ya estaban). Los otros 16 van con el signo **«!»**, igual que los
        puntos del vehículo sin pieza: `InspectionMarker` es genérico y `ItemInspector.BuildDisplay`
        ya cae al glifo cuando no hay malla ni `DisplayPrefab`. Decisión de Charlie, 2026-10-22.
      - **Las mesas son las tres del Excel**, no las 4 estaciones de hoy. La Mesa 2 se llama
        `control` y **no** `visibility` porque ese id ya lo usa una zona del vehículo y los ids de
        entidad son `module01.{zona}.{elemento}`: colisionarían en silencio. Hay un test.
      - **O16 «chaqueta impermeable» = el rompevientos** (`rompe vientos_capucha.fbx`). Lo
        confirmó Charlie el 2026-10-22 aunque un cortaviento no sea impermeable.
      - Pendiente: que `Module01Greybox` / `Module01SceneEntities` / `Module01RealModels` consuman
        la tabla, el montaje del «!», la reubicación en las tres mesas, I2 y audio.
      - **Los 6 tests de PlayMode del M1 van a romperse** al hacerlo: recorren la escena actual y
        esperan los elementos viejos.
- [x] ~~**El nombre corto y la descripción del Excel tienen que ser dos campos distintos.**~~
      **Resuelto:** `M1/Item_*` lleva ya el nombre breve («Casco íntegro y ajustado») y la frase
      larga vive en `_Risk`; PlayMode del M1 6/6 el 2026-10-28. Lo de abajo es el registro de entonces.
      **Decisión de contenido para Charlie, y es lo que hoy deja PlayMode en 2 de 6.** La hoja
      trae en «Elemento» una especificación completa —«Casco certificado, íntegro, talla correcta
      y abrochado»— y eso es lo que quedó en `M1/Item_HelmetOk` como nombre, así que el título del
      popup pide 753 px donde hay 580 (medido el 2026-10-23).
      - **Ensanchar el popup a 753 sería el arreglo equivocado:** convertiría todos los títulos en
        frases y el panel está dimensionado para un nombre corto. Lo que falta es el nombre breve
        («Casco» / «Helmet») en el término del título, y que la frase larga de la hoja viva en su
        propio campo —exactamente la forma que el proyecto ya usa para `_Risk`—.
      - Afecta a los 32 elementos, no solo al casco: el casco es el primero que toca el recorrido,
        así que es el que revienta, pero las descripciones del Excel son largas en toda la columna.
      - Mientras no se decida, los 4 tests de PlayMode seguirán rojos **por contenido**, y conviene
        no leerlos como una regresión de código.
- [x] ~~**Los audios: una voz por idioma, y faltan los de los EPP nuevos.**~~ **Hecho el
      2026-10-28:** 52 audios nuevos (los 24 elementos y el punto `Point_Deck` que faltaban, más
      `Item_ClothingLoose`, que decía «Ropa o cordones sueltos» y hoy es «Bufanda suelta»), con
      `RideSafe → Módulo 1 → Generar la locución que falta o cambió`: solo toca los nombres del
      catálogo sin audio o cuyo `.json` ya no dice el texto de I2. `M1ItemAudioBatch.DryRunMissing`
      deja la lista en `Temp/ridesafe-audio-plan.txt` sin llamar a ElevenLabs; hoy da 0. Hasta el 2026-10-22 el
      batch generaba los dos idiomas con **Alice**, que es una locutora **inglesa**: por eso el
      español sonaba robótico. Ahora `M1ItemAudioBatch` lleva una voz por idioma — inglés Alice
      (`Xb7hH8MSUJpSbSDYk0k2`), español **Daniela — Friendly Host** (`ajOR9IDAaubDK5qtLUqQ`)—.
      **Falta relanzarlo**, y antes hay que meter en I2 los ids nuevos del catálogo. Los títulos
      de zona (`Zone_`) quedan **fuera** por decisión de Charlie; sobra el `Zone_Clothing.mp3`
      suelto que hay en español.
- [x] ~~**Montar los EPP del Excel en la escena**~~ — **hecho el 2026-10-22.** 32 entidades en
      las tres mesas, **18 con modelo real y 14 con el signo «!»**, las 32 apoyadas en su tapa.
      Lo monta `RideSafe → Módulo 1 → Rehacer el catálogo` + `Etiquetar entidades` +
      `Repartir las estaciones`, en ese orden, y es repetible.
      - **Los modelos llegan a escalas disparatadas y era lo que bloqueaba**: el casco medía 1,02 m
        de ancho, el kit de pinchazos 2,06, el candado **15,76 m** y la chaqueta impermeable 5 cm.
        Con eso «Protección personal» pedía 4,61 m sobre una tapa de 3,34. **No es solo la tanda
        nueva**: hay modelos viejos igual de rotos y nuevos que llegan bien.
      - La corrección es `Module01Library.Entry.TargetWidth`: se declara **el ancho que debe medir
        el objeto**, no un factor. El montador calcula `objetivo ÷ medido`, así que cuando 3D
        reexporte a escala real el factor sale 1 solo y la tabla no hay que deshacerla.
      - **`StationLayout.FloorHeight` (0,70) planta en el suelo lo que mida más de 70 cm de alto.**
        El chaleco nuevo es más esbelto que el viejo (relación alto/ancho 1,61 frente a 1,33), así
        que con 45 cm de ancho medía 73 de alto y se iba al suelo. A 36 cm vuelve a la mesa.
- [x] ~~**Faltan 14 modelos**~~ — **hecho el 2026-10-28:** el artista entregó los que faltaban;
      los 61 elementos tienen modelo y no queda ningún «!». H07 (gafas rayadas) es el FBX de las
      gafas de seguridad con material dañado (`Module01DamagedGlasses`); H01 (correa cortada) usa
      por ahora el casco retro `df_g_helmet_01`. Lo de abajo es el registro de entonces.
      **Eran estos:** mochila, soporte de móvil, timbre, botella, alforja,
      casco con correa cortada, poncho, gafas rayadas, mitones, tote, paraguas, vaso de café,
      gorra y AirPods. Comprobado contra los 287 FBX de la carpeta: **para esos no hay nada**.
      Mientras tanto van con el «!», que es lo que decidió Charlie el 2026-10-22.
- [ ] **Al buscar modelo, MIRARLOS, no fiarse del nombre.** Renderizando los candidatos en una
      escena de muestra aparecieron dos que nadie había mapeado: **`rompe veintos` no es «otro
      rompevientos»** sino una chaqueta amarillo flúor con bandas reflectivas, o sea O01; y las
      **`gafas` de siempre son oscuras**, así que son las de sol (O08) y no las transparentes de
      impacto (esas son `gafdas de seguridad`). Al revés, `casco` resultó ser un casco **intacto**
      y no servía para «correa cortada» como yo había supuesto por el nombre.
- [ ] **No hay modelo de escenario, y el bono lo necesita.** La hoja dice «suma de bonos
      **aplicables**» y cada recomendado trae su condición: la chaqueta impermeable solo con
      lluvia, las gafas de sol solo en día soleado, la alforja solo con portaequipajes. El
      mecanismo está puesto —`SafetyItemSO.BonusCondition` más el parámetro `conditions` de
      `SelectionScore.Of`— pero **hoy está vacío en todo el catálogo**, así que todos los bonos
      aplican. Falta decidir las cadenas de condición y quién las publica; el sitio natural es
      `Module01Context`, que ya publica `vehicle` y `language`.
- [ ] **Ningún test ata los pesos del bono al documento** (revisión del 2026-10-23).
      `Module01LibraryTests` sí ata el pool esencial (65) y el total de peligros (255) a la hoja,
      pero del bloque del bono no comprueba nada, así que un peso mal tecleado en la tabla pasaría
      sin que nadie se enterara. **La lógica del bono sí está bien cubierta** en
      `SelectionScoreTests` —el tope de 15, el par excluyente (O01 solo 2, O02 solo 3, los dos 3),
      las condiciones y que no toca la nota—; lo que falta es la aserción del **pool de 27**
      contra el documento, en la línea de las otras dos.
- [ ] **El bono no se enseña en ninguna pantalla.** `SelectionScore.PreparednessBonus` ya lo
      calcula, pero el encabezado de «Mi Elección» va justo —«Mi Elección · Conocedor · 100%»— y
      meter un cuarto segmento puede desbordar en español. Hace falta decidir dónde va y un
      término de I2 en los dos idiomas.
- [ ] **Tres recomendados puntúan solo si están BIEN USADOS, no solo elegidos:** el candado
      «solo con transporte seguro», el soporte de móvil «solo con uso pasivo» y la botella «solo
      si está sellada y fijada». Hoy el módulo no distingue «elegido» de «bien colocado», así que
      cobran con elegirlos.
- [ ] **La repetición de la selección no existe.** La hoja pide que al segundo fallo de una
      categoría el aprendiz **repita la selección después del video**. `SelectionScore` ya detecta
      la condición (`EssentialsMissing`, `HazardsTaken`), pero no hay flujo que lo devuelva a la
      mesa: hoy solo se cierra «Continuar al Módulo 2». Es trabajo de `Module01Director`.
- [ ] **La gorra (H12) no resta.** Charlie dijo «la sumatoria de las *Peligrosa visible*», y H12 es
      «Peligrosa condicional», así que quedó fuera del −100. Si tiene que contar, es ponerle peso.
- [ ] **Decidir si los tramos de nota son 4 o 3.** El código parte en `>=75` Conocedor, `>=50`
      Por mejorar, `>=25` Recapacitar y el resto Inexperto, y solo el primero desbloquea
      «Continuar al Módulo 2». Charlie lo describió como tres casos (aprobó / 75-50 / <50). Si
      son tres, es una línea en `SelectionScore.RankOf` y un término que sobra.

- [ ] **Los 5 términos de I2 que faltan: los 3 pantalones y los 2 pares.** Hoy el panel enseña
      la clave cruda (`Module1/Item_TrousersFitted`). Son `Module1/Item_TrousersFitted`,
      `_TrousersLoose`, `_TrousersTech`, **`_ElbowPads`** y **`_KneePads`**, cada una con su
      `_Risk`, en inglés y español. Los pone Charlie en el Drive; el test de PlayMode avisa
      cuando estén para vaciar `Module01SliceTests.SinTraducirTodavia`.
- [ ] **Decidir la categoría de coderas y rodilleras.** Entraron como **Opcional** —se
      recomiendan y no se exigen, igual que las gafas—, y eso es una suposición mía, no una
      decisión de Charlie. Cambiarlas es una línea en `Module01Greybox.Items` más repetir el
      comando. Si fueran de núcleo, omitirlas pasaría a ser omisión crítica y cambiaría el
      veredicto del reporte.
- [ ] **El título de la zona nueva de pantalones en I2.** La estación propia existe desde el
      2026-10-15 y su clave es `Module1/Zone_Trousers`, **sin texto todavía**: en pantalla se ve
      la clave cruda. Hacen falta las dos cadenas, inglés y español. Las pone Charlie.
- [ ] **Pedirle a Daniel las piezas que faltan de la e-bike**: maneta de freno, batería y faro.
      Cada una que llegue es una fila más en `Module01VehicleStaging.Parts`, sin tocar código, y
      un `!` menos. ~~El patinete despiezado~~ **llegó el 2026-10-14**, y con él la maneta de
      freno que la bici no tiene. Del patinete faltaría el faro; la batería va dentro de la
      plataforma y seguramente no tiene sentido sacarla.
- [x] ~~**La estación propia de los pantalones**~~ — **hecha el 2026-10-15**, en el banco
      largo y vacío del fondo derecho (`mesa`, 3.72 m), por decisión de Charlie. Lo que sigue
      abajo es el estudio de la opción de las estanterías, que queda descartada.
      ~~Charlie los quiere **delante de las dos estanterías** de la pared izquierda (`df_g_shelf_01 (2)` y `(3)`, de z=−2.01 a 1.84).
      Medido: ahí **no caben dentro de la zona `clothing`** —desde su ancla, a 3,31 m de la
      pared, el encuadre cubre de z=2.01 a 8.81, y el test falla con `trousers_fitted` en
      viewport x=−0.205—. Hace falta zona nueva: una fila en `Module01Stations`, un `ZoneSO`
      con los tres pantalones sacados de `clothing`, el ancla sale sola, y el recorrido de
      PlayMode pasa de 6 zonas a 7. **Bloqueado por el título de zona en I2 (ES/EN), que lo pone
      Charlie.** Consecuencia de diseño: 4 estaciones personales en vez de 3 y una sección más
      en el reporte. La alternativa sin término nuevo es mover la estación de ropa **entera** a
      las estanterías, que es una sola línea.
- [ ] **`tapabocas` tapa la estación de cascos** y el despeje no encontró hueco libre donde
      apartarlo: avisa y lo deja. Hay que moverlo a mano en la escena.
- [ ] **Pantalón reflectivo o corta-viento**, que pidió Charlie. No existe modelo. Entrará como
      «según condición», igual que el chaleco. **No bloquea esta build**: `jean ajustado` ya es
      el pantalón correcto (núcleo) y la zona ya enseña algo sin él.
- [x] ~~**Pushear `feat/garaje-v6`**~~ — **ya está subida.** Comprobado el 2026-10-14 contra
      `git ls-remote`: el remoto tiene la misma punta que el local. Lo de «3 commits sin subir»
      llevaba tiempo siendo falso. Y **no hay nada que traer de `dev`**: su punta (`718a6e9`) es
      ancestro de esta rama, igual que `main` y `feat/garaje-v5`.
- [x] ~~**Decidir qué hacer con `Feature/tutorial`**~~ — **integrado el 2026-10-14.** De sus 186
      ficheros, 149 caían en `Assets/CITY` con los mismos GUID que los nuestros; comparados uno a
      uno, 126 eran idénticos, 0 nuevos y solo 23 traían contenido distinto. Se copiaron los 16
      que importaban sobre su pareja en `_Project` y se borró `Assets/CITY`. Detalle en §9 y en
      el mensaje del merge.
- [ ] Alinear la hoja de I2 con el asset (la hoja va detrás; ver §6)
- [ ] Voz del módulo 1 y los dos videos. **Bloqueados a propósito:** Charlie quiere dejar
      primero los textos bien en el Drive, y sacar de ahí locución y guion de video.
- [x] ~~Confirmar cuál casco es el dañado~~ — **resuelto el 2026-10-07: el bueno es
      `df_g_helmet_01`.** Estaba al revés, así que `helmet_ok` y `helmet_damaged` intercambiaron
      modelo y etiqueta de escena. Hasta hoy el módulo enseñaba lo contrario.
- [x] ~~Modelo de ropa suelta~~ — **apagado el 2026-10-07.** `clothing_loose` fuera del catálogo;
      su `SafetyItemSO` sigue en disco para reactivarlo. **Consecuencia: la zona `clothing` se
      queda sin ninguna respuesta equivocada**, así que no enseña nada: el aprendiz acepta las
      dos cosas y acierta. La excepción está declarada en `Module01DataTests.ZonesWithoutRisk`
      con su motivo, para que no se olvide.
- [ ] Decidir si entran `luz grontal` y `luz roja 1`. **No se puede consultar el GDD: los dos PDF
      no están en el repo.** Hoy las luces no son un EPP recogible, son el punto de inspección
      `point_lights` ("Luces y reflectivos") de la zona `visibility`. Esos dos modelos son los
      candidatos naturales para colgarlos del vehículo y que ese punto apunte a algo real — que
      era trabajo del tramo 2, ahora congelado.

### Técnico

> La lista viva, con números y nombres, está en `Docs/Pendientes_Reunion_2026-10-12.md`.
> Aquí solo queda lo que sigue abierto y lo que se cerró, para no buscarlo dos veces.

- [x] ~~**El HUD en la capa `Default`**~~ — **resuelto el 2026-10-12.** No se movió
      `BuildUiCamera` —que es lo que disparaba la regresión de la fuente del `BeginButton`—
      sino que se añadió una pasada de capas al final, que era lo único que faltaba.
- [x] ~~**Un casco no se dibuja en Game y sí en Scene**~~ — ya no ocurre: `df_g_helmet_01` sale
      correctamente en las capturas de PlayMode del garaje v6.
- [x] ~~**Los objetos no se apoyan en la mesa**~~ — **resuelto el 2026-10-12.** `ArrangeStations`
      dejó de reparentar, colocar y escalar: ahora solo coloca el punto de vista, derivado de
      donde el arte dejó los objetos. Y el collider lleva un grosor mínimo de 6 cm, que es lo
      que le faltaba a la guaya y al teléfono.
- [x] ~~Escena del vehículo giratorio~~ — **hecha el 2026-10-12.** Existe `anchor_vehicle`, los
      5 puntos cuelgan de mounts en la malla y llevan marcador `!`. Los sitios son aproximados
      y necesitan ojo humano; ver el documento de pendientes.
- [x] ~~**Partir `Module01SceneBuilder` en comandos no destructivos**~~ — hecho: `Module01WorldSwap`
      cambia el mundo sobre la escena abierta, `Module01EppLayout` agrupa el mostrador y
      `Module01VehicleStaging` monta el vehículo. El destructivo ya no hace falta.
- [x] ~~Fondo para el título del reporte~~ — hecho el 2026-10-12: el título y el logo van sobre
      una barra oscura. Los subtítulos siguen sin bajar.
- [x] ~~Panel Vehicle del módulo 0: la barra de confirmación se pisa consigo misma~~ —
      **resuelto el 2026-10-16**: dos líneas a la izquierda de los botones, y las tarjetas se
      ajustan al texto. El solape de título y subtítulo no apareció en las capturas de la v5.
- [ ] **Correr los 6 tests de PlayMode del M1** tras los cambios del 2026-10-16. El puente se
      cuelga con PlayMode, así que se corren desde el Test Runner. Recorren justo las pantallas
      que cambiaron.
- [ ] **`ComposeTheaterVideo` quedó clavado a la cámara de PC** (revisión del 2026-10-23). El
      arreglo del commit es correcto en el fondo: `Find("PF_Module01_UI/Explanation")` era
      ambiguo de verdad —el ayudante `Find` busca descendientes a cualquier profundidad y hay dos
      «Explanation» bajo el prefab, el panel y su caja de texto, sin orden garantizado— y
      resolverlo con un `Transform.Find`, que mira solo hijos directos, lo deja unívoco. Lo que
      sobra es el camino: `Find("Desktop Camera/PF_Module01_UI")` es **la única línea del fichero
      que nombra la cámara**, y se rompe justo cuando se haga el pendiente que declara el mismo
      commit (llevar el M1 a la cámara del visor). Para desacoplarlo basta resolver
      `PF_Module01_UI` sin exigirle ese ancestro.
- [ ] **Al foco le falta un test del tamaño real de la burbuja** (revisión del 2026-10-23).
      `FocusDomeSceneTests` está bien planteado —compara distancias en mundo contra `dome.Radius`
      en las 6 zonas de los 2 vehículos— pero compara contra **el campo serializado**, nunca
      contra lo que mide la esfera dibujada. `FocusDome.Tick` hace
      `transform.localScale = 2 × radio`, que es **local**: si `Module01_Presentation` llegara a
      tener escala distinta de 1, la burbuja saldría de otro tamaño y los tests seguirían verdes.
      Es una aserción de una línea (`lossyScale` del renderer), no un fallo de hoy.
- [ ] **Una sola versión de Unity para el equipo.** El horneado de la v5 hecho en 6000.5.4f1
      **no carga** en 6000.4.9f1 y la escena sale negra (§9). Se rehízo en 6000.4.9f1 el
      2026-10-16 (4 lightmaps, 3 sondas), otra vez el 2026-10-29 (5 lightmaps, 3 sondas, en
      **CPU**: el baker por GPU tumbó el portátil) y el 2026-11-04, tras `77112bb` «update ebake
      y exterior» (~9 min en CPU; darle Play durante el horneado lo cancela); si alguien vuelve a hornear en la otra
      versión, se repite el problema. Hasta decidirlo, el horneado no se commitea.
- [x] ~~`df_g_helmet_01` no tiene collider~~ — **falso, corregido el 2026-10-16**: el collider
      de su raíz está desactivado, pero tiene otro activo en un hijo y el rayo lo alcanza. La
      sonda solo miraba el primero (§9). Con la búsqueda por física el tutorial ya lo cuenta.
- [ ] **La puerta del garaje no tiene collider.** Por eso el EPP de dentro es alcanzable por el
      rayo desde fuera. El tutorial lo esquiva contando solo objetos 3D a menos de 4 m, pero
      el rayo de AutoHand sí llega.
- [ ] **Medir en Quest el coste del tutorial.** Ya no recorre la escena: busca objetos con la
      física a menos de 4 m y botones con la lista de uGUI (`198bb1e`). Falta confirmarlo con el
      Profiler en el visor. Pendientes menores en la revisión final (bitácora 2026-10-15/16).
- [ ] **Decidir con el equipo lo que la auditoría del 2026-10-16 dejó abierto:**
      - **Sacar `RideSafe_Garaje.unity` de la lista de build:** hoy entra en la app con todo el
        tutorial viejo, y `Module01SceneBuilder` la usa de origen. Es el primer paso para
        retirar `Systems/Tutorial`, `Demo/Tutorial`, `Garaje_Test` y sus tests.
      - **Arte sin uso de `CITY`:** unos 176 MB, más el HDRI `furstenstein_4k.exr` de 81 MB.
        Es de Daniel.
      - **Sistemas sin uso en producción:** `CommandSystem`, `SoundSystem`, `Brand` y parte de
        `SharedUtils`. Preguntar si se reutilizan en otros proyectos.
- [ ] **Retirar el tutorial viejo** (`Systems/Tutorial` + `Garaje_Test`) cuando ya no haga falta
      como referencia.
- [x] ~~Integrar `feat/garaje-v6` en `dev`~~ — **hecho el 2026-10-14.** Fue avance directo:
      `dev` no se había movido. **Queda avisar a Cindy.**
- [x] ~~Rehornear la luz~~ — **horneado de verdad el 2026-10-14, y era el fallo que Charlie
      veía.** La escena tenía su `LightingData` **prestado de la escena de arte**, y tras mover
      estaciones y vehículo ese préstamo dejó de corresponder: manchas duras de luz en el suelo
      y paredes apagadas. Ahora tiene el suyo en
      `Assets/_Project/Scene/RideSafe_Garaje_v5/` (2 lightmaps, 3 sondas, 64 MB, 378 de 436
      renderers). **Esto hay que repetirlo cada vez que se mueva el mundo o las estaciones.**
- [ ] **El occlusion sigue pendiente, y ahora también el de la escena de arte.** El de las tres
      escenas jugables es el de siempre, intacto. El de `CITY/scenas/Garage.unity` se perdió al
      integrar: Unity le reasignó el GUID al copiarlo y quedó huérfano, así que se borró. Se
      rehornea desde esa escena cuando haga falta; no está en la lista de build.
- [ ] **Reponer colliders: ni los armarios ni los maniquíes del v6 tienen ninguno.** Además de
      lo obvio, esto hace que toda comprobación de oclusión por raycast mienta (ver §9)
- [ ] **459.652 triángulos visibles** tras el cambio de mundo al v8 —bajan desde los 670.903 del
      v6—, pero siguen por encima del presupuesto de Quest (150–350k)
- [x] ~~**El orden de la lista de build**~~ — corregido el 2026-10-12: la escena del v6 ya es la
      primera. Antes un build habría arrancado en `RideSafe_Garaje.unity`, la vieja. Es un
      cambio en `ProjectSettings`: mirarlo al integrar con Cindy
- [x] ~~Esferas blancas en el pedestal~~ — resuelto el 2026-10-14: enseña la pieza real o el `!`.
- [ ] Unificar `MenuRuntimeTextLocalizer` con `UIText`
- [ ] Autorar los pasos de las 9 `TaskSequenceSO` cuando existan los términos; hoy ninguna
      tiene pasos y nada las ejecuta
- [ ] Ningún nivel de calidad asigna RP asset; `Mobile_RPAsset` sin usar

---

## 9. Trampas conocidas

**Añadidas el 2026-10-28:**

- **Dos FBX idénticos con el mismo GUID.** El artista copió `bolsa.fbx` a `MODELADOS 3d/` y a
  `Materials/` con la misma `.meta`. Unity les da GUID nuevos a los dos y **toda escena que usaba el
  original queda con «Missing Prefab» sin avisar en git** (Garage.unity no abría). Arreglo: devolver
  el GUID original a la copia que se usa y commitear las dos `.meta`.
- **Un evento que reenvía con `value.Invoke` no se puede desuscribir.** `remove` crea otro
  delegado con otro objetivo y no quita nada. Así fue `I2LocalizationProvider.LanguageChanged`
  hasta el 2026-10-28: los textos de escenas cerradas seguían en I2 (`MissingReferenceException`
  en `Module01Text.Refresh`). Hay que guardar el delegado creado y quitar ese
  (`LanguageSubscriptionTests`).
- **`Docs/Module1_I2.csv` no es la fuente de los nombres de los EPP.** Trae los nombres cortos del
  16-10 («Casco íntegro y ajustado»), pero el asset de I2 tiene desde la importación del Excel
  (22-10) los largos («Casco certificado, íntegro, talla correcta y abrochado»), y eso es lo que
  ven el popup y la locución. Para saber qué dice el juego, mirar `I2Languages.asset`.
- **«Mi preparación» deja su `ChecklistView` inactiva.** El binding saca el `ChecklistPanel` a la
  barra que sigue a la cabeza: lo que la vista haga en `Update`/`LateUpdate` no corre nunca, y un
  test que busque filas bajo la vista no encuentra ninguna y pasa en verde sin medir nada. Lo que
  deba vivir con las filas va en las filas (`ChecklistRowFit`), y las filas se buscan en
  `Module01Binding.Sidebar`.
- **I2 guarda el idioma en PlayerPrefs**, también entre tests. Un test que lea textos en un idioma
  lo fija en su SetUp; si no, depende de qué suite corrió antes.
- **Escala negativa (piezas espejadas) y colliders:** una caja en una pieza con escala −1 avisa en
  consola en cada carga, y una `MeshCollider` con escala no uniforme no se cocina en el build
  (malla no legible). Por eso `FitClickShapes` pone la caja en un hijo `clic` que deshace el espejo.

**Añadidas el 2026-10-22:**

- **Reimportar la hoja de I2 rompe el módulo de tres maneras a la vez, y ninguna avisa.** Pasó el
  2026-10-22 y dejó el M1 sin un solo término utilizable: (1) **prefijo duplicado** en 92 términos
  —`Module1/Module1/Confirm`—, porque I2 trata `Module1/` como categoría y lo vuelve a añadir si
  las claves de la hoja ya lo traen; (2) **la categoría volvió de `M1` a `Module1`**, y eso no es
  cosmético porque **la categoría decide la carpeta del audio** (`Resources/Sounds/<categoría>/`,
  que es donde lee `NarrationPlayer`): los 40 mp3 de `Sounds/M1/` habrían quedado huérfanos; y
  (3) los 31 elementos nuevos entraron **con el ID de la biblioteca como clave** (`E01`, `O03`)
  en vez de con la clave del código. **La columna de claves de la hoja debe llevar el nombre sin
  prefijo** (`Item_HelmetOk`), nunca el ID ni la categoría.
  - **No hace falta restaurar desde git y perder los textos:** `RideSafe → Módulo 1 → Arreglar la
    importación de I2` (`Module01I2Repair`) quita el prefijo duplicado, renombra la categoría y
    traduce los IDs a claves. Es idempotente y deja en consola lo que falta.
- **Charlie renumera los IDs de la hoja al pasarlos a I2.** El Excel salta huecos (de O02 a O04,
  de H04 a H06) y él los compacta, así que su `O03` es el `O04` del documento. El mapeo está en
  `Module01I2Repair.Renumbered` y **se verificó fila a fila comparando el español con la columna
  «Elemento»: las 31 coinciden exactas.** No es una suposición sobre el orden.
- **Los textos de la biblioteca son descripciones, no etiquetas.** «Casco certificado, íntegro,
  talla correcta y abrochado» son 54 caracteres donde antes había 24, y el módulo usa ese texto
  para **dos** cosas: el nombre del popup y **lo que se locuta**. Charlie decidió el 2026-10-22
  dejarlos tal cual. Si algún día se parten las líneas en pantalla o la locución se hace larga,
  la salida es un nombre corto para UI y voz y la descripción en el reporte.
- **Una voz inglesa leyendo español suena robótica, y era eso.** El batch de locución usaba
  **Alice** (`Xb7hH8MSUJpSbSDYk0k2`, inglesa) para los dos idiomas. Desde el 2026-10-22 hay una
  voz por idioma: inglés Alice, español **Daniela — Friendly Host** (`ajOR9IDAaubDK5qtLUqQ`).
  Los títulos de estación (`Zone_`) quedan fuera de la locución por decisión de Charlie.
- **Lanzar los tests justo después de editar un `.cs` los corre contra el DLL viejo.** Me pasó y
  lo atribuí a «el dominio no recargó», que es otra trampa distinta. Los síntomas son idénticos:
  los fallos salen **exactamente iguales** que antes del cambio. La diferencia está en que aquí
  no hay error de compilación: basta con esperar y repetir. Para distinguirlo, preguntar al DLL
  vivo por algo que solo exista en el código nuevo.

**Añadidas el 2026-10-16 (noche, 2):**

- **Un objeto que se inspecciona no puede ser *Batching Static*.** En Play, Unity funde su malla
  con la de la escena: el `MeshFilter` pasa a apuntar a `Combined Mesh (root: scene)`, con los
  vértices ya en el mundo. Todo lo que copie o reutilice esa malla (el pedestal, un contorno, un
  halo) dibuja otra cosa o nada. Así salió vacío el calzado cerrado. Lo vigila
  `En_la_v5_ningun_objeto_que_se_inspecciona_se_funde_con_el_static_batching`. El arte puede
  traerlo marcado en cada garaje nuevo.
- **`VehicleStage.MoveToPart` mueve el punto después de `InspectionHighlight.Bind`.** Lo que
  cuelgue del punto se mueve con él. El área de clic de la pieza acabó 0,83 m al lado de la
  rueda hasta que se recolocó sobre la pieza cada vez que se enciende.
- **El puente del editor a veces ejecuta un clic dos veces**, así que recorrer zonas con
  `NextZoneButton` puede saltarse una o llegar hasta «Mi Elección». Para comprobar un caso
  concreto rinde más un método temporal que ponga el estado directamente.

**Añadidas el 2026-10-16 (noche):**

- **Antes de borrar un asset «sin uso», buscar su GUID también en los `.meta`.** Un FBX guarda
  en su `.meta` (`externalObjects`) los materiales que se le reasignaron. Ninguna escena ni
  prefab los nombra, pero sin ellos el modelo sale magenta. Pasó con `OculusControls/Mats`: el
  Touch Plus del tutorial salió sin material y se restauraron desde git.
- **`ServiceLocator` ya no escribe en la consola.** Sus logs pasan por un método
  `[Conditional("RIDESAFE_SERVICE_LOG")]`. Para volver a verlos, añadir ese símbolo en Player
  Settings → Scripting Define Symbols, y solo para depurar: en Quest, un log por petición era un
  tirón visible.
- **Para saber si un objeto tiene collider, no basta `GetComponentInChildren<Collider>()`.**
  Devuelve el primero aunque esté desactivado. `df_g_helmet_01` tiene el de la raíz apagado y
  otro activo en un hijo, y así lo di por no clicable sin serlo.

**Añadidas el 2026-10-16 (tarde):**

- **El puente de MCP rechaza arrancar el Test Framework.** Contesta *«User interactions are not
  supported for MCP tool calls»*, y también si la llamada se aplaza con
  `EditorApplication.delayCall`. Comprobado: `SaveOpenScenes` y `SaveAssets` pasan sin problema,
  así que lo que molesta es `TestRunnerApi.Execute`. La salida es `TestLaunchWatcher`: se deja
  una señal en `Temp/ridesafe-run-tests.txt` (modo en la primera línea, una assembly por línea
  debajo) y el Editor arranca los tests en su propio ciclo, ya fuera de la vigilancia del
  puente. El resultado sigue yendo a `Temp/ridesafe-tests.txt`.
- **Tras una corrida de PlayMode el Editor se queda en la escena del Test Runner**
  (`Assets/InitTestScene<guid>.unity`, una sola raíz). Cualquier medición contra «la escena
  abierta» devuelve cero de todo y parece que el cableado se ha perdido. **Reabrir la v5 antes
  de medir.**
- **Editar un `.cs` mientras corre PlayMode aborta la corrida en silencio.** El recompilado se
  lleva el callback, el fichero de resultado se queda en `RUNNING` para siempre y el Editor
  acaba sin estar en Play. No es un cuelgue: hay que relanzar.
- **Un `ContentSizeFitter` en un panel que no se ve guarda 0 en la escena.** En el editor el
  grupo de layout no mide un panel oculto, el ajuste calcula 0 y eso se serializa como
  sobrescritura de instancia: el texto sale como una columna de letras, el prefab parece
  correcto y **el fallo vuelve cada vez que alguien guarda la escena**. Para una caja de texto
  fija, un número y un test que lo guarde salen más baratos.
- **`LayoutElement` no «sube el mínimo» del ajuste: lo sustituye.** `LayoutUtility` no se queda
  con el mayor de los valores sino con el de **mayor prioridad**, y `LayoutElement` tiene
  `layoutPriority` 1 frente al 0 del grupo de layout. Poner `preferredHeight` para dar un suelo
  clava la caja en ese número y el texto largo vuelve a salirse.
- **La herramienta de audio nombra el fichero con el término SIN categoría.** Hace
  `term.Replace("<categoria>/", "")` y escribe en
  `Resources/Sounds/<categoria>/<idioma>/<nombre>.mp3`, que es justo donde lee `NarrationPlayer`.
  Por eso la categoría de I2 decide la carpeta: un término sin `/` cae en `Default` y el audio
  acabaría en `Sounds/Default/`, mezclado con el del menú.
- **La clave de API de ElevenLabs está escrita en el código** (`ElevenLabsAPIWindow.cs` y
  `GenerateAudio.cs`). Charlie lo da por bueno el 2026-10-16: el repo es solo de él y Cindy, y al
  cliente se le entrega el build, no el proyecto. Si eso cambia, rotarla.

**Añadidas el 2026-10-16 (mañana):**

- **Un horneado de 6000.5.x no carga en 6000.4.9f1 y la escena sale negra.** El log dice
  `Failed to load '…/LightingData.asset'. File may be corrupted or was serialized with a newer
  version of Unity`. Las texturas sí cargan, pero sin `LightingData` los renderers no saben qué
  parte del lightmap usar. La versión va en la cabecera del archivo:
  `head -c 300 LightingData.asset | tr -c '[:print:]' ' '`. Mirar eso antes de culpar a la luz.
- **Una sobrescritura de instancia vieja puede aplastar un panel.** La v5 guardaba `m_SizeDelta
  0×0` en la nota de «Mi Elección», resto de cuando la medía un `ContentSizeFitter`. Al quitar el
  fitter en el prefab, ese 0 ganó y el texto salió como una columna de letras. El prefab estaba
  bien y el test del prefab pasaba; el fallo solo se ve en la escena. Buscar
  `propertyPath: m_SizeDelta` en las modificaciones de la instancia.
- **Un collider en la capa UI no recibe clics.** El `PhysicsRaycaster` de la cámara principal la
  excluye. Por eso el `!` (en capa UI para que lo dibuje la cámara de overlay) lleva su zona de
  clic en un hijo en capa Default.
- **Un MonoBehaviour de un ensamblado de tests de editor no se puede `AddComponent`**: Unity dice
  *«is an editor script»* y devuelve null. En tests, usar un componente de runtime real
  (p. ej. `EventTrigger` como receptor de clic).
- **`Collider.bounds` no se actualiza al mover el objeto** hasta que la física sincroniza
  (`autoSyncTransforms` está apagado). Medido: un cubo movido a z=3 seguía con bounds en (0,0,0).
  Para «dónde está», usar `collider.transform.position`.
- **Un `RectTransform` nuevo bajo un `Transform` normal guarda `m_AnchoredPosition`, no
  `localPosition`.** Asignar solo `localPosition` funciona en memoria y se pierde al guardar.
  Asignar los dos.
- **Un namespace no puede llamarse como una clase pública que se usa desde `RideSafe.*`.** Con
  `RideSafe.TutorialHelp.TutorialHelp`, una llamada `TutorialHelp.Stop()` desde un módulo
  resolvería al namespace. Por eso el tutorial está en `RideSafe.Help`.
- **El puente del editor a veces ejecuta un comando dos veces.** Pasó con clics de la sonda en
  el M1, que avanzaron el recorrido solo hasta el final. Si un clic responde «No active object»
  justo después de funcionar, es la repetición.

**Anteriores:**

- **`UnityEngine.EntityId` choca con el de TaskSequence** en Unity 6. Todo archivo que
  use `EntityId` necesita `using EntityId = RideSafe.TaskSequence.EntityId;`.
- **Los asmdef de tests necesitan las 3 DLL de Sirenix** (`Serialization`, `Utilities`,
  `OdinInspector.Attributes`), porque `TaskSequenceSO` hereda de `SerializedScriptableObject`.
- **Compilar y correr tests en la misma llamada no funciona**: la compilación es asíncrona
  y los tests corren contra las assemblies viejas. Compilar en una llamada, correr en la siguiente.
- **Los callbacks del `TestRunnerApi` no sobreviven a PlayMode**: la recarga de dominio al
  salir se los lleva. El test tiene que escribir su propio resultado a disco.
- **`TaskEntity.OnValidate` avisa "no EntityId set"** al añadir el componente por código,
  antes de `Configure`. Es ruido esperado, no un fallo.
- **`UnityYAMLMerge` puede producir un prefab corrupto** saliendo con éxito y sin
  conflictos. Validar importando en Unity, no solo mirando el YAML.
- **Una zona sin entidad para alguno de sus elementos nunca cierra** y cuelga el módulo.
  El montador de escena lo completa y lo verifica.
- **`UnityEvent<T>` genérico no se serializa**: `ChoicePanel.onContinue` y
  `ComfortSettingsPanel.onStart` hay que cablearlos por código.
- **`CursorManager` esconde el cursor al arrancar**; por eso existe `DesktopCursor`.
- **El proyecto es solo Input System nuevo**; el modo escritorio de AutoHand usa la API vieja.
- **Errores de Odin en consola** (`MissingFieldException: UIElementsUtility`): son del
  Editor dibujando inspectores, no del runtime.
- **Dos copias de un root de UI se ven como un botón muerto.** La escena v5 traía dos
  `PF_Module00_UI` solapados pixel a pixel; `Show()` apagaba el Welcome de uno y el gemelo
  seguía encendido. `Module01PresentationBuilder.RequireUnique` ahora revienta en vez de
  elegir una en silencio.
- **Asignar una propiedad directa sobre un componente que vive en un prefab no persiste.**
  `VideoSurface.texture = rt` se perdía al recargar la escena porque no registraba el
  override. Va por `SerializedObject` + `ApplyModifiedProperties`.
- **`VideoPlayer.Play()` sin preparar se queda en `prepared=true, playing=false`** y la
  pantalla sale en negro. Hay que `Prepare()` y arrancar en `prepareCompleted`. Además
  `waitForFirstFrame` en `false`, porque si no espera a que alguien dibuje la Game View.
- **Un disco 3D se come la UI que tiene debajo, aunque las alturas no se crucen.** El pedestal
  del inspector es un cilindro: su borde cercano se adelanta media anchura hacia la cámara, así
  que en pantalla cuelga mucho más abajo que su centro, y al estar más cerca gana el z-buffer.
  Comparar `y` en el mundo **no lo detecta**: hay que proyectar las 8 esquinas de la caja. El
  popup ya no cuelga de una altura escrita a mano, se deriva de ese borde proyectado.
- **El kit de UI vive en `Assembly-CSharp-Editor` y no se puede meter en un asmdef**, porque
  `UIModules` es una clase parcial y una de sus partes usa `I2.Loc`. Un builder que necesite el
  kit tiene que vivir fuera de todo asmdef (p.ej. `Module01/Scene/Editor/`), no reinventar los
  botones. `UIElements` choca con el namespace `UnityEngine.UIElements`: hace falta alias.
- **`ItemInspector.Translate` no tenía caída a la clave** (al revés que `UIText.Resolve`): un
  término borrado del I2 salía como texto **en blanco**, no como clave visible. Arreglado. Y
  `??` no atrapa la cadena vacía, así que `SetQuestion("")` dejaba la pregunta muda.
- **Un canvas de world space lo atraviesa cualquier malla más cercana.** Se ordenan por
  profundidad junto con la geometría. La capa `UI` la dibuja una **cámara de overlay** en el
  stack de URP (`Module01PresentationBuilder.BuildUiCamera`), que comparte transform con la
  principal. No usar `ScreenSpaceOverlay`: no funciona en VR. El canvas del inspector se queda
  fuera **a propósito**, porque su popup va detrás del modelo que gira sobre el pedestal.
- **Medir los rects en unidades de canvas, nunca en píxeles de pantalla.** Leyendo píxeles
  concluí que un `sizeDelta` no se aplicaba —se aplicaba— y reverté un arreglo correcto. Un
  volcado de `rect.size`, `offsetMin` y `offsetMax` lo resuelve en un minuto. Ojo con las
  plantillas inactivas: no las toca el layout group, así que conservan su 100×100 y una
  etiqueta estirada con offsets grandes sale con **ancho negativo**.
- **El español es más largo que el inglés con el que se diseñó el kit.** Cada panel de ancho
  fijo es un candidato a que el texto se pise. Ya pasó en la lista lateral y sigue pasando en
  el panel Vehicle del módulo 0.
- **Una captura que solo comprueba que el archivo existe miente.** Si el borrado falla, el
  assert pasa sobre la imagen de la corrida anterior y se revisa evidencia caducada. Exigir
  marca de escritura nueva.
- **`VideoPlayer.prepareCompleted` no se vuelve a emitir si el reproductor ya estaba
  preparado.** Arrancar el video desde ese evento deja `prepared=true, playing=false` esperando
  un aviso que no llega, y la pantalla en negro. Es la otra cara de la trampa de arriba: no
  basta con preparar antes de `Play()`, hay que **sondear `isPrepared`** en vez de colgarse del
  evento. Tumbó los dos tests de recorrido completo y no dejó ni una excepción en el log.
- **`Montar escena jugable` no edita v5: la regenera y borra lo que no sepa rehacer.**
  Abre siempre `RideSafe_Garaje`, le trasplanta el mundo del paquete de arte y guarda **encima**
  de `RideSafe_Garaje_v5`. Todo lo que se añadió a v5 después se pierde: el 2026-10-07 se llevó
  28 GameObjects, entre ellos el `Module01Experience` que pone `Module01PresentationBuilder`, y
  dejó la escena con el `XRPlayer` encendido y dos cámaras de juego. El doc decía «idempotente»,
  y lo es solo en el sentido de que siempre produce lo mismo desde la escena de lógica. Para
  cambios acotados, un comando propio sobre la escena abierta (como
  `Cablear los vehículos en la escena abierta`); si hay que regenerar, volver a montar la
  presentación después.
- **Unity sigue con la escena vieja en memoria tras un `git checkout`.** Restaurar el archivo no
  basta: los tests de PlayMode siguieron fallando contra la copia destruida hasta la siguiente
  recarga de dominio. Recompilar antes de creerse el resultado.
- **Importar la pestaña `Module1` a I2 duplica el prefijo de categoría.** I2 trata `Module1/`
  como categoría, así que si las claves de la hoja ya la traen, la vuelve a añadir y quedan
  como `Module1/Module1/Orientation_Title`. El juego no encuentra ninguna y se ve la clave
  cruda en pantalla. Pasó el 2026-10-07 con las 61. **Al importar, la columna de claves debe
  ir sin el `Module1/`**, o hay que quitarlo después. Verificar siempre con un volcado:
  `src.mTerms.Count(t => t.Term.StartsWith("Module1/Module1/"))` tiene que ser 0.
- **Traducir la hoja entera con el traductor automático destroza el inglés.** El inglés es el
  **origen**; el español salió de él. En la misma importación volvieron 36 cadenas inglesas
  retraducidas desde el español: `Yes → "Yeah"`, `Prepare before riding → "Prepare yourself
  before filming"` (por «rodar»), `Secured load → "Cargo insurance"`, `Core item omitted →
  "Omitted nucleus"`. **Traducir solo la columna que falta, nunca la de origen.**
- **El Editor se queda en modo Play tras una corrida de PlayMode que falla.** Y entonces la
  tarea previa del Test Framework (`SaveModifiedSceneTask`) revienta con *"This cannot be used
  during play mode"* y tiñe de rojo un test que no tiene nada que ver — el primero o el último,
  según cuándo se emita. **Antes de lanzar PlayMode, comprobar `EditorApplication.isPlaying` y
  salir si está en true.** Esto explica todos los "fallos intermitentes" del 2026-10-07.
- **`HeadlessTestRunner.Run(null)` mete la assembly de PlayMode en modo EditMode** y revienta con
  `InvalidOperationException: This cannot be used during play mode`. Hay que nombrar las
  assemblies: `RideSafe.Module01.Tests`, `TaskSequence.Tests`, `Tutorial.Tests`.
- **Un atajo de test que apaga medio mundo esconde bugs.** El viejo `StartWithDefaults`
  desactivaba todos los `ModuleUI`, y por eso ningún test vio la escena duplicada durante
  semanas. El test entra pulsando Begin.
- **Un diálogo modal de Unity bloquea el relay de MCP para siempre.** Con la escena sin guardar,
  el Test Framework abre «Scene(s) Have Been Modified» **antes** de empezar, y también al salir
  de PlayMode. Delante de una persona es una pregunta; desde un script es un cuelgue: la ventana
  principal queda deshabilitada y no responde ni un ping. El log no dice nada —acaba en
  «Scanning for USB devices»— así que parece un crash y no lo es. Se detecta enumerando ventanas
  (`EnumWindows`, clase `#32770`) y se despeja mandando `BM_CLICK` al botón `Save`.
  `HeadlessTestRunner` ya guarda las escenas antes de lanzar, pero el de la **salida** sigue
  pudiendo aparecer. Costó media hora la primera vez.
- **`GetComponent<T>() ?? AddComponent<T>()` no funciona.** En el Editor, `GetComponent` de un
  componente ausente devuelve un objeto de diagnóstico que solo es null para el `==`
  sobrecargado de Unity; para C#, y por tanto para `??`, es un objeto válido, así que
  `AddComponent` nunca se llama y la primera línea que toque el componente revienta con
  `MissingComponentException`. **Solo falla cuando el componente falta de verdad**, que es el
  caso que la expresión pretendía cubrir: por eso aguantó ocho veces sin dar la cara. Usar
  `Module01EditorComponents.Ensure<T>`.
- **Nada del paquete de arte tiene collider: comprobar oclusión con un raycast miente.** Ni los
  armarios del mostrador ni los maniquíes. Un rayo del ancla a cada uno de los 7 EPP devolvía
  «despejado» mientras un maniquí tapaba las gafas y el calzado. **Eso solo se ve en una
  captura.** Y por lo mismo, «está en pantalla» no implica «se ve»: el popup de confirmación
  estaba dentro del encuadre (y de 0.03 a 0.26) y enterrado en la madera del armario.
- **Comparar rects del kit sin descontar el padding da falsos solapes.** `Panel()` infla el rect
  por el padding transparente del atlas para que el **arte visible** mida lo pedido. Dos paneles
  cuyos rects se cruzan por 3 unidades pueden estar separados por 3 en lo que se ve. Descontar
  `PadFor(multiplier)` antes de concluir nada.
- **Borrar los `mount_*` del vehículo borra los puntos de inspección**, que cuelgan de ellos.
  Si hay que rehacerlos, después toca `Module01SceneEntities.Apply()`, que recrea las entidades
  que falten.
- **El constructor estático de un `ScriptableObject` no puede llamar a
  `ScriptableObject.CreateInstance`.** `HeadlessTestRunner` lo hacía en su `[InitializeOnLoad]`
  y reventaba con `TypeInitializationException`, dejando el runner inservible justo cuando hacía
  falta. Solo pasaba si quedaba un archivo de resultado en `RUNNING` de una corrida anterior.
  Ahora se aplaza con `EditorApplication.delayCall`.
- **No mover la cámara de juego en una medición sin devolverla.** Un volcado que la colocó en un
  ancla para medir dejó la escena guardada con la cámara ahí, y el test siguiente falló con «el
  jugador debe empezar fuera del garaje». `Module01PresentationBuilder.Build()` la devuelve a
  `(0, 1.45, 9.3)`.
- **El montador de prefabs de UI abre una escena nueva.** `RideSafeUIPrefabBuilder.Build(null)`
  cierra la escena abierta; hay que reabrirla y volver a montar la presentación. Y **no** usar
  `BuildMenu()` desde un script: llama a `SaveCurrentModifiedScenesIfUserWantsTo()`, que es el
  diálogo modal de más arriba.
- **Una regresión de arte no siempre está en un `git diff`.** Dos veces seguidas aquí: el suelo
  blanco no era un fichero cambiado sino **cuál de los tres materiales** llevaba puesto el
  objeto, y las bicis invisibles no eran un fichero borrado sino un `MeshFilter` que se quedó
  **sin malla** al despiezarse el FBX. Buscar «qué fichero cambió» no podía dar con ninguna de
  las dos. Lo que sirve: medir en la escena —qué material lleva cada objeto, qué bounds tiene— y
  comparar **contenido**, no commits.
- **`git diff <commit> -- <ruta>` sobre una ruta que no existe responde «sin cambios».** Me hizo
  afirmar que `interior.fbx` era idéntico al del v8 cuando estaba mirando una ruta inventada —le
  faltaba `MODELADOS 3d/`—. Si la comparación va a sostener una conclusión, comprobar antes que
  la ruta existe. Y para ficheros de LFS, `git show <commit>:<ruta>` da el **puntero**, no el
  contenido: sirve para ver si cambió, no para hashear el modelo. Para comparar de verdad contra
  un `.unitypackage`, extraerlo (es un tar.gz con una carpeta por GUID) y hacer `sha1sum`.
- **El suelo del garaje lo entrega el arte en baldosa blanca, y el acabado bueno es otro.** La
  escena de arte pone en `piso` el material `suelo 1` —`Poliigon_TilesCeramicWhite`, tiling 2×2,
  smoothness 0.90—, que pinta el garaje de blanco con juntas de metro y medio. El acabado del
  proyecto es **`SUELO.mat`**: `plaster_grey_04` a 6×6 y smoothness 0.20, hormigón continuo. Lo
  reaplica `Module01WorldSwap.ApplyGarageFinishes()` después de cada cambio de mundo, porque el
  cambio sustituye el objeto `piso` entero y un ajuste a mano se pierde en la siguiente entrega.
  **Costó una tarde atribuirlo**, porque ni la malla ni los materiales habían cambiado en git —lo
  que había cambiado era *cuál de los tres* llevaba puesto el suelo—, así que parecía «han traído
  otro garaje». Hay tres: `SUELO` (hormigón, el bueno), `suelo 1` (baldosa blanca) y `suelo 2`
  (terrazo, crema). Y ojo: el **techo** también lleva `suelo 1`, y ahí sí está bien.
- **Un `LightingData` prestado de otra escena se ve bien hasta que algo se mueve.** La escena
  de trabajo referenciaba el de la escena de arte —y era gratis: 330 y pico renderers con bake
  sin hornear aquí—. Pero el horneado **es por escena**: en cuanto las estaciones y el vehículo
  cambiaron de sitio, el mapa dejó de corresponder y el garaje salió con manchas duras en el
  suelo y las paredes apagadas. **Se diagnostica mal a ojo:** parecía «otro garaje» o «el suelo
  cambió de material», y no era ninguna de las dos —la malla, el material y la textura del suelo
  llevaban sin tocarse desde el 5 de octubre, y la propia escena de arte de Daniel tiene el suelo
  blanco—. Lo que lo zanja es hornear la escena y mirar.
- **El post-proceso estaba apagado en las tres cámaras base.** El `Box Volume` con su perfil
  —Bloom, ColorAdjustments, WhiteBalance— llevaba ahí todo el tiempo, pero sin
  `renderPostProcessing` en la cámara no se aplica nada, así que el garaje salía lavado. Ojo
  también: ese volumen **no es global**, su caja es el interior del garaje (10.0 × 3.6 × 12.1),
  así que fuera no grada — y el aprendiz empieza fuera, a `z = 9.3`, a propósito.
- **Reimportar el `.unitypackage` de arte puede retroceder trabajo.** Reimportar `garage v8` el
  2026-10-14 no trajo **nada** nuevo —`Garage.unity`, `suelo 1.mat` e `interior.fbx` salieron con
  el mismo hash— y en cambio pisó el `scooter.fbx` despiezado con el de malla única del paquete.
  Antes de reimportar, comparar hashes; después, `git status` y restaurar lo que haya retrocedido.
- **Lo que suba Cindy no se mezcla tal cual: sus importaciones caen en `Assets/CITY`.** Su rama
  nunca tuvo la reestructura a `_Project`, así que cuando importa un paquete de arte, parte de
  los ficheros sobrescriben en sitio y el resto aterriza en el layout viejo —**con los mismos
  GUID que los nuestros**—. Un merge directo deja el proyecto con dos copias de cada asset y
  Unity reasignando GUID por su cuenta. La receta, del 2026-10-14: comparar cada fichero de
  `Assets/CITY/` con su pareja en `_Project` (la mayoría son idénticos: 126 de 149), copiar
  encima solo los que difieren **tras comprobar que el `.meta` lleva el mismo GUID**, y borrar
  `Assets/CITY` entero.
- **Un `.meta` copiado a mano no conserva su GUID si el viejo sigue registrado.** Se intentó
  guardar el `OcclusionCullingData` de Cindy al lado del nuestro copiando su `.meta`; Unity vio
  el GUID todavía registrado en el árbol recién borrado y le asignó uno nuevo, dejando el
  fichero huérfano. Para conservar un GUID hay que **mover** el asset (`AssetDatabase.MoveAsset`),
  no copiarlo a un sitio donde ya vive otro con el mismo id.
- **Un horneado se toma entero o no se toma.** `LightingData` y sus lightmaps son un conjunto
  coherente: resolver el conflicto quedándose el `LightingData` de uno y algún lightmap del otro
  da una iluminación que no corresponde a nada. En el merge del 2026-10-14 se tomaron los 15
  ficheros del lado de Cindy. La comprobación barata de que no se ha roto: que el índice de
  lightmap más alto que pide la escena no se salga de los disponibles —era 1 de 4—.
- **Las dos mallas de vehículo están en espejo, y el giro de zona no es compartible.** La
  e-bike trae el morro en la X local **baja** (`manubrio` en u=0.19) y el patinete en la **alta**
  (`control_de_direccion` en u=0.74), así que el giro que presenta una de frente presenta la otra
  de espaldas. Con el signo `!` daba igual —se colocaba a mano en un hueco despejado—; desde que
  el aviso es el contorno de la pieza real, el giro decide si esa pieza se ve. `Yaws` pasó a ser
  por vehículo, con los del patinete **invertidos**: cockpit −90, wheels 180, visibility 90. Y la
  tabla de *mounts* sí se comparte, pero por casualidad: sus fracciones se escribieron con el
  morro en la X alta y en la bici el punto acaba en el borde correcto porque `MoveToPart` usa
  `Bounds.ClosestPoint`.
- **Un test del vehículo que se para en el onboarding no prueba el vehículo.** El del patinete
  afirmaba el perfil elegido y que la bici quedaba apagada, y ahí terminaba: nunca entró en sus
  tres zonas. Mientras fue malla única no faltaba nada por ver; en cuanto llegó despiezado, todo
  lo nuevo —contornos, giros, el pedestal— quedó sin afirmar y los tests seguían en verde.
- **Con un error de compilación, Unity no recarga el dominio y sigue ejecutando el build
  anterior.** Reconstruye los ensamblados que sí compilan, deja el resto, y por el relay no se
  nota: los comandos funcionan pero corren el código viejo. El 2026-10-15 costó media hora y lo
  atribuí mal dos veces. Los síntomas engañan todos a la vez: `isCompiling` en false, el
  `AssetDatabase` **veía** el texto nuevo del fichero, `Assembly.Location` apuntaba al DLL bueno
  y el DLL del disco **sí** tenía el método nuevo. La causa eran 5 `CS0103` en
  `StationLayoutTests.cs` —unos tests metidos en la clase de al lado, que no tenía los
  ayudantes—. **El detector correcto es la consola** (`GetConsoleLogs` con `logTypes: Error`),
  no `Editor.log`. Y la verdad última es el comportamiento: dejar un `Debug.Log` con un texto
  distinguible y ver qué frase sale. Buscar un **literal de cadena** en un DLL con `grep` da
  falso negativo siempre —van en UTF-16—; los nombres de método sí se encuentran.
- **`Editor.log` es de un solo Editor, y puede no ser el nuestro.** Charlie tiene abierto a
  ratos `Alphatecn-NavalConquestV1`, y `AppData/Local/Unity/Editor/Editor.log` es el del Editor
  que arrancó último. Buscar ahí `error CS` y no encontrar nada **no prueba nada**.
- **Con dos Editores abiertos, el relay puede contestar desde el otro proyecto.** Pasó el
  2026-10-15: un comando reventó con un `DirectoryNotFoundException` sobre una ruta de
  `Alphatecn-NavalConquestV1`, y la escena abierta allí era `Login.unity`. No hubo daño porque
  murió al leer, pero una escritura habría ido al proyecto equivocado. **Comprobar
  `Application.dataPath` antes de escribir nada**, y si no es el nuestro, pedir que cierren el
  otro Editor: desde aquí no se elige.
- **Medir el FBX crudo para decidir una colocación engaña.** El `jean_ajustado_doblado` del v9
  mide 2.56 × 3.17 × 0.48 como asset, y en la escena mide 0.26 × 0.32 × 0.05: la instancia de la
  escena de arte lleva **escala 0.1**. Y encima el arte **rota** las instancias, así que el lado
  largo del objeto no cae por el eje que uno supone —las botas son 0.349 de ancho en el FBX y
  0.295 en la escena, con el otro valor por el eje de la fila—. Con las medidas del FBX calculé
  que los seis de ropa pedían 1.11 m de fila; en la escena pedían 2.81. **Medir siempre la
  instancia, nunca el asset.**
- **Un EPP que el arte entrega por pares es UN elemento del catálogo, no dos.** El v9 trae
  `codera` + `codera (1)` y `rodillera` + `rodillera (1)`. Si cada pieza va suelta, la segunda
  se queda sin entidad y aparece como decorado encima de la mesa. Se agrupan bajo un padre
  (`coderas`, `rodilleras`) y la entidad va en el padre. Y las dos piezas se colocan **a lo
  ancho** de la tapa y alineadas en el eje de la fila: si no, el par pisa dos huecos y no se gana
  sitio. La primera versión solo las alineó a lo ancho y la fila siguió midiendo lo mismo.
- **Un nombre de objeto con un espacio al final deja un EPP fuera del ejercicio en silencio.** El
  v9 entrega `"jean_ajustado_doblado "`. `Module01SceneEntities.Find` comparaba el nombre tal
  cual, así que no lo encontraba y solo quedaba un aviso en consola. Ahora compara con `Trim()`:
  un carácter invisible no puede decidir si un elemento entra al ejercicio.
- **Cuando la fila no cabe en la tapa, la salida es el fondo del mueble, no apretar más.** Con 8
  elementos la zona de ropa pedía 3.51 m sobre una mesa de 2.62, y **los objetos solos ya sumaban
  2.81**: ningún reparto de huecos lo arregla. Lo que sí: **lo plano delante y lo alto detrás.**
  Un pantalón doblado de 5 cm de canto no puede tapar nada —la vista y el rayo del clic le pasan
  por encima—, así que ocupa la fila de delante y libera la de atrás. Al contrario sería peor: el
  chaleco mide 60 cm y esconde detrás de sí cualquier cosa. Quedó en 5 detrás con hueco 0.15 y 3
  planos delante con hueco 0.34, los 8 sobre la tapa y sin una caja solapada.
- **El hueco declarado entre elementos es un máximo cómodo, no una medida sagrada.** Antes, si la
  fila no cabía, arrancaba en el borde del mueble y colgaba por el otro lado. Ahora
  `StationLayout.FittingGap` reparte el sobrante y nunca baja de `MinGap` (10 cm), dejando
  `EdgeInset` (10 cm) libre en cada canto.
- **La Scene View no dibuja el stack de cámaras de URP.** Lo que vive en la capa `UI` —el HUD,
  los marcadores `!`— no sale en una captura de Scene View, aunque en el juego se vea perfecto.
  Para verlo de verdad, la captura de la Game View que deja el test de PlayMode en
  `Docs/verification/module01/`.

---

## 10. El scooter — diseño pendiente

> **Estado: aprobado el 2026-10-07. Tramo 1 hecho y afirmado; tramo 2 pendiente.**
> **2026-10-26 (PO):** el scooter nuevo añade un sexto punto propio, la **plataforma**
> (narrativa §4.8.2); los cinco de siempre se comparten. Ver §11, 2026-10-27.
> Charlie confirmó la premisa: «los mismos items de la inspección de e-bike también para la
> scooter, se revisa casi lo mismo, llantas, luces, frenos». Y eligió hacerlo en dos entregas.

### Lo que decidió Charlie

Los **mismos cinco chequeos** que la e-bike, no unos propios: «las dos tienen frenos, las dos
toca revisar luces, solo que en lugares diferentes». Así que se reutilizan los 5 `SafetyItemSO`,
sus claves de localización y las 3 `ZoneSO`. **Cero términos nuevos en I2.**

Y la puesta en escena cambia: **un solo punto de exhibición en mitad del garaje**, donde aparece
el vehículo elegido. El otro se apaga. Hoy los dos están en el suelo a la vez, en sitios fijos.

### El hallazgo que rompe la spec

**No es «cero líneas de código», como afirman `2026-10-05-modulo-01-ready-to-ride-design.md` §3.2
y el comentario de `Module01Sequences`.** Las *secuencias* sí se filtran solas por
`ContextRequirement`, pero `Module01Director._vehicle` es **un solo** `VehicleProfileSO`
serializado, hoy fijo en el de la e-bike. Las zonas que recorre el director salen de ese campo,
así que con solo crear assets el scooter recorrería las zonas de la bici. Hay que tocar código.

### Tramo 1 — HECHO el 2026-10-07

1. ✅ `Module01Director`: `_vehicle` → `List<VehicleProfileSO> _vehicles` + `SelectVehicle(string)`,
   que llama `Module01Experience.StartZones` antes de `Begin()`.
2. ✅ `SO_VehicleProfile_Escooter`: `escooter`, `scooter.fbx`, **las mismas 3 zonas** que la e-bike.
3. ✅ Tres filas más en `Module01Sequences.Sequences` con `"escooter"`. **Y los `SequenceId` pasaron
   a llevar el vehículo** (`Module01.Vehicle.Ebike.Cockpit`): `TaskSequenceRunner` indexa lo
   completado y el punto de reanudación por ese id, así que dos vehículos con el mismo id
   compartirían estado y cerrar uno daría por hecho el otro.
4. ✅ `VehicleStage` apaga el vehículo no elegido. Cableado por
   `RideSafe → Módulo 1 → Cablear los vehículos en la escena abierta`.
5. ✅ La tarjeta `Option_escooter` **ya existía** y la construye `UIModules.Module00.cs:89`; lo de
   «reactivarla» era falso.
6. ✅ Borrado el `ebike (1)` suelto (era el punto 9 del tramo 2, pero sin él «se apaga el otro»
   era mentira: quedaba una bici flotando).

### Tramo 2 — que los puntos estén donde van (PENDIENTE)

6. Punto de exhibición en `(-0.14, 0, 0.78)`, centro del `piso` (9.54 × 11.28).
7. Las 3 anclas del vehículo dejan de ser la fila fija de `z=2.30` y **orbitan** ese punto:
   `cockpit` de frente, `wheels` de costado, `visibility` por detrás, radio ~2 m.
8. Mounts por vehículo (`mount_point_brakes` y compañía, hijos de cada malla), porque la
   geometría difiere: la bici es larga (`z=1.97`), el scooter alto (`y=1.35`). Posiciones por
   defecto derivadas de los bounds. **Aproximadas: necesitan ojo humano en la escena.**
9. Borrar el `ebike (1)` suelto en `(-4.83, 1.45, 4.39)`, flotando a 1.45 m.

### Pruebas

Un tercer test de PlayMode con `vehicle = escooter`: recorre las zonas del scooter, la e-bike
apagada, el scooter en el punto de exhibición, los 5 puntos colgando de él, y corre la secuencia
de escooter y no la de ebike. El test de la e-bike afirma lo simétrico.

### Datos de la escena que ya medí

| Qué | Dónde |
|---|---|
| `piso` | centro `(-0.14, 0.02, 0.78)`, 9.54 × 11.28 |
| `ebike` | desde el v8, **4 piezas**: `manubrio` (todo el tren delantero, 0.66 × 1.11 × 0.76), `marco`, `pedales`, `rueda_trasera` |
| `scooter` | desde el 2026-10-14, **7 piezas en dos niveles**: `control_de_direccion` (con `freno`, `guardabarros` y `rueda_frontal` dentro) y `cuerpo` (con `rueda_tracera` y `soporte`). Caja igual que antes: 1.27 × 1.35 × 0.55 |
| `scooter.fbx` | `Assets/_Project/Models/CITY/MODELADOS 3d/scooter.fbx` |
| estaciones EPP | `head` mostrador del fondo, `clothing` mesa metálica (izq.), `load` banco (der.) |
| giros por zona | `cockpit` 90°, `wheels` 0°, `visibility` −90° |
| los 5 puntos | cuelgan de `mount_*` en la malla; los 2 con pieza se mudan encima de ella al encender el vehículo |

Los ids de entidad son `module01.{zoneId}.{itemId}`: **no llevan vehículo**, así que una sola
entidad sirve a los dos. Por eso ambos perfiles pueden apuntar a las mismas 3 zonas.

---

## 11. Bitácora

### 2026-12-15 — módulo 2: dos recorridos, retroalimentación corta e insignias (Esteban, reunión del 15-12)

Plan completo y decisiones: `Docs/Plan_M2_MinutoAMinuto_2026-12-14.md` (tabla «Montado el 15-12»). Fuentes: minuto a
minuto del 14-12 (PDF pp. 96–111 y vídeo de Daniel, en `Downloads/Ridesafe - Semana 14 Dic`), GDD v2.5 §7.2 y
narrativa v2.5 §5. **En el código, T1–T3 son P1–P3 del documento (práctica) y E1–E2 son T1–T2 (evaluación).**

**Recorridos.** Dos, distintos, con las marcas de Daniel en `Assets/_Project/Scene/Prueba city/Modulo 2 prueba.unity`
(la ciudad que carga `M02_Ruta`; `M02CityProbe.CityPath`):
- **Práctica, P1 → P2 → P3**, con todas las ayudas, **de corrido desde el 18-12** (ver «Un solo fundido» abajo). P1 vuelve a tener dos esperas: parar antes del andén
  (`FB_T1_DidNotStopBeforeSidewalk`, «Cruzaste el andén sin detenerte») y asomarse hasta que pase el auto. P3 lleva un
  adulto y un menor (provisional: otro peatón a escala 0,62, hasta que Daniel haga el niño).
- **Evaluación, T1 → T2**, natural. Tras P3, fundido y salto 2 (antes de T1); desde el 18-12 sin el aviso «Ahora, la
  evaluación» (la voz `Evaluation_Start` queda sin usar). `RouteJumps` hace los saltos; `RouteArrows` apaga las flechas guía de Daniel a 45 m del evento activo.

**Fallo en la práctica** (solo cambian el texto del popup y el vídeo; Esteban: «qué debía hacer y por qué es para el
vídeo»): tarjeta con **solo lo que hizo** (`EncounterFeedbackSO.WhatYouDid`; se quitaron `WhatToDo` y `Why`) → voz
genérica `Practice_Failed` («Este intento no salió bien. Lee lo que pasó y mira el vídeo para ver cómo hacerlo antes de
intentarlo de nuevo.») → vídeo del evento (sin saltar, como el M1) → checkpoint antes del evento. Los vídeos van en
`Assets/_Project/Module02/Art/Videos/` como `M2_P1.mp4`, `M2_P2.mp4`, `M2_P3.mp4` y `M2_Evaluacion.mp4`: con ese nombre
se conectan solos al regenerar (`M02RouteBuild.VideoFolder`). Sin vídeo, «Video provisional» del M1 y sigue a los 4 s.

**Choque en la evaluación:** solo «Has chocado» (voz `Crashed`) y vuelve al checkpoint antes del evento, que se repite.
Ojo: el GDD pide una variante nueva y no un bucle; se hizo como pidió Esteban y quedó anotado en el plan.

**Cierre (`ModuleClose`), como el M1:** insignias → un solo vídeo de T1 y T2 → «¡Felicitaciones, aprobaste!» o «No
aprobaste» (repite el módulo desde el garaje). Aprueba si T1 y T2 salen bien al primer intento.

#### Insignias del M2 — encargo para Cindy

Acordado con Esteban el 15-12. **Son 3.** Cada una junta una situación de la práctica con la parecida de la evaluación,
y cuenta el **primer intento** de cada evento:

| # | Insignia (texto en la tarjeta) | Práctica | Evaluación | Archivo que se espera |
|---|---|---|---|---|
| 1 | Mirar antes de cruzar una salida | P1 (salir del garaje) | T1 (auto que sale de un acceso) | `M2_Insignia_MirarSalida.png` |
| 2 | Prever al auto que gira | P2 (auto que gira a la izquierda en la T) | T1 | `M2_Insignia_AutoQueGira.png` |
| 3 | Ceder al peatón | P3 (cruce escolar: adulto y niño) | T2 (cebra del parque) | `M2_Insignia_CederPeaton.png` |

Estado de cada una: **gris** si no salió bien ninguna de las dos, **media** (llena hasta la mitad, de abajo arriba) si
salió bien una, **llena** si salieron bien las dos. T1 cuenta en dos insignias.

Qué hay que entregar: **una sola imagen por insignia, a color y completa** (PNG cuadrado con fondo transparente, p. ej.
512×512, importado como *Sprite (2D and UI)*). El gris y la mitad no se dibujan aparte: `BadgeFill.Apply` pinta la misma
imagen en gris de base y encima una copia a color recortada de abajo arriba (`Image.Type.Filled`, vertical). Cómo se
conecta: dejar los tres PNG en `Assets/_Project/Module02/Art/Badges/` con esos nombres y regenerar la escena
(`M02RouteBuild.CreateScene`): se enganchan solos (`M02RouteBuild.BadgeFolder`). Mientras falten, sale la roseta del M1
(`Assets/_Project/UI/Icons/Award_Rosette.png`). No poner las imágenes a mano en el Inspector de `M02_Ruta`: la escena se
regenera y se pierden.

**Entregadas el 16-12** (`Downloads/Ridesafe - Semana 14 Dic/Insignias RideSafe.png`): una lámina RGB de 1536×1024
con las 3 a color arriba y las 3 en gris abajo, con el damero pintado (sin alfa). Las recortamos a 512×512 con fondo
transparente y van en `Module02/Art/Badges/` con los nombres de la tabla; la gris, con el mismo nombre y `_Gris`. Si
existe la gris, `BadgeFill` la usa de base sin teñir; si no, tiñe la de color. **Para cambiarlas: PNG con alfa de verdad,
uno por archivo, mismos nombres**, y regenerar la escena.

El panel hoy es el de las tarjetas de EPP del M1 (`FreezeOverlay.ShowBadges` → `SetCards`; imagen en
`ItemCard.PictureImage`), con su ✓ / – en la esquina. Le sobra una franja gris vacía abajo, heredada del panel del M1:
el rediseño del panel también es de Cindy. Captura: `Docs/verification/module02/ui_insignias.jpg` (no va a git).

**Voces nuevas** (ES Daniela, EN Alice; `M02VoiceBatch`, términos I2 `M2/…`): `Practice_Failed`, `Evaluation_Start`,
`Crashed`, `Module_Passed`, `Module_Failed` y los «Bien» más cortos. Se borraron `T1/T2/T3_Feedback` y `Accident`.

**De paso:** Daniel metió el guardabarros de la e-bike dentro del tenedor (f9ba0230) y `M02InputSpikeBuild.AddBike`
fallaba; ahora lo acepta en los dos sitios.

**Pruebas:** PlayMode `Module02RouteTests` 18/18; EditMode Encounters + Module02 93/93 (nueva `BadgeFillTests`).
Demos regrabadas: `Docs/verification/RideSafe_M2_recorrido_2026-12-15.mp4` (5:45, con errores: insignias media / llena
/ media y repite) y `RideSafe_M2_sin_errores_2026-12-15.mp4` (5:10, aprueba). Visto en el vídeo: en el fundido de los
saltos se sigue viendo el manubrio (el velo va a 0,8 m, detrás de la interfaz).

**2026-12-16 — P1 en la casa nueva de Daniel** (`4c052d94`): movió las marcas de P1 de la casa del barrio (13; 30) a
una casa al sur, junto al óvalo, en (64; −215); la salida pasó de −x a +z y el garaje quedó a 2 m del andén (antes 4,3).
Las demás marcas no cambiaron. Para que funcione con cualquier casa:
- El auto de P1 sale de las marcas (`M02RouteBuild.P1Car`): esquina frente al punto de observación en el carril de la
  marca del auto, salida en el sentido en que viene. Sale con el alumno en el andén o asomado, medido desde el punto de
  observación (`EncounterDirector._goFromConflict`), no mientras sigue en el garaje.
- Parar antes del andén solo cuenta después de haber rodado (`StopBeforeLine`): aparecer quieto a 2 m no es parar.
- ~~Tras P1, fundido y salto a antes de P2~~: anulado el 18-12 (abajo).
- Pruebas sobre la ciudad nueva: EditMode Encounters + Module02 94/94; PlayMode `Module02RouteTests` 19/19 (nueva
  `Passing_P1_jumps_before_P2`). Demos regrabadas: `Docs/verification/RideSafe_M2_recorrido_2026-12-16.mp4` (5:03) y
  `RideSafe_M2_sin_errores_2026-12-16.mp4` (4:30).

**Pendiente de otros:** Daniel (buzón de T1, señales, semáforos, STOP, el niño de P3);
Cindy (las 3 insignias y el panel); vídeos de P1–P3 y de la evaluación; Esteban (confirmar el reparto de recorridos por
saltos, que T1 cuente en dos insignias y el reintento de la evaluación frente al GDD).

**18-12 — un solo fundido y P1 por contacto (Charlie, así lo pide el cliente):**
- La práctica **P1 → P2 → P3 se recorre entera**, sin saltos: de la casa al este por la calle de abajo del óvalo, la
  vuelta por su curva, al oeste por la de arriba, la avenida al norte (PARE de C1), P2, la avenida hasta G, giro al
  tramo B, semáforo de C3 y la zona escolar (P3). Es la ruta de las flechas guía de Daniel.
- **Un solo fundido**, de la práctica a la evaluación: tras P3, fundido y salto 2 (antes de T1). **Sin aviso**: el
  «Ahora, la evaluación» del 15-12 fue idea nuestra y se quitó (Charlie: solo el fundido).
  Como la práctica pasa por las calles de T1 y T2, sus eventos empiezan **cerrados** (`EncounterDirector._startsLocked`)
  y los abre ese salto (`RouteJumps.Jump.Unlock`); al repetir el módulo se vuelven a cerrar.
- **P1 está mal solo si el auto choca de verdad con la persona o si no para antes del andén**
  (`EncounterDirector._contactOnly` con `PathForecast.Touching`: no se congela por prever el choque, y cruzar antes que
  el auto sin tocarlo no es fallo). El auto de P1 recorre 48 m y desaparece antes de la curva del óvalo.
- Las tarjetas del M2 no se pulsan (los mandos van en los soportes del manubrio del cliente): se cierran solas y el botón
  coral hace de cuenta atrás (`FreezeOverlay.ShowCountdown`); con los dos frenos se adelantan.
- Pruebas: EditMode Encounters + Module02 96/96; PlayMode `Module02RouteTests` 19/19
  (`Passing_P1_keeps_riding_without_a_jump`, `T1_the_car_hitting_the_rider_is_explained`,
  `The_practice_rides_past_the_evaluation_without_arming_it`).

### 2026-12-14 — módulo 1: reunión del 09-12

Plan y estado tarea por tarea: `Docs/Plan_Reunion_2026-12-09.md` (lote `Module01Meeting1209`). Lo principal: «USA» en
la selección de país, mesa de la entrada sin huecos por vehículo, teléfono de pie con soporte, botón de la calificación
por encima de la mesa, nuevo orden al cerrar cada sección (enviar → vídeo → puntaje → aprobó o no, también en el
vehículo), puntaje en porcentaje bajo «¡Felicitaciones!», aros más bajos y todos a la vez, ecos en la segunda llanta y
luz, el display de la patineta de Daniel en el podio. Pruebas: EditMode M1 691/692 (1 inconcluso de siempre), PlayMode
M1 6/6 y las 3 demos regrabadas (`Docs/verification/RideSafe_M1_*_2026-12-14.mp4`).

### 2026-12-09 (tarde) — módulo 2: una sola pasada de corrido y T1 al salir a la calle

Apuntes de Charlie tras la demo: el vídeo va **de corrido**; el recorrido completo es el del vuelo de Daniel
(`Downloads/ridesafe_context_module2/WhatsApp Video 2026-12-08 at 9.36.25 PM.mp4`); **T1 estaba mal** (el evento es
al salir a la calle, no antes); lo que se evalúa son los eventos del GDD v2.5 y del minuto a minuto con sus imágenes.

- Se borró `RunSession` (dos pasadas y salto, tecla E): cada evento actúa cuando el alumno llega a él y su modo
  decide si explica (práctica) o solo avisa (evaluación). Orden: T1 → C1 → T2 → E1 → G → C3 → E2 → T3.
- T1 sin la regla de la acera (y sin `FB_T1_DidNotStopBeforeSidewalk`): congela al salir a la calle sin hueco. A toda
  velocidad congela en x≈6 (1 m antes del punto de observación) con el auto a 8 m: ya no puede parar.
- Demo (`Module02RouteDemo.Demo_video_m2_completo`) de corrido, sin `Cut`: barrio por el carril de circulación
  (x=1,2; no hay carril bici y los autos estacionados están en x≈3), STOP en C1, carril bici x=4,7 tras C1, PARE en G
  con giro abierto (esquina en ángulo recto en (5,4; 554,5) y radio mínimo de la bici ~3,8 m: con puntos a 0,7 m
  se quedó 2 min dando vueltas), C3 parando 2 s. Vídeo: `Docs/verification/RideSafe_M2_recorrido_2026-12-09.mp4` (5:53).
- `M02CityProbe.TopDown` (RIDESAFE_TOP="x,z,lado"): foto cenital con rejilla de 1 m para trazar sin adivinar bordillos.
- **Interfaz con la línea gráfica del M1** (Charlie: el M1 es la guía de diseño aprobada; todo en VR o simulación de VR).
  `FreezeOverlay` ya no es velo + texto suelto: `M02EncountersBuild.AddOverlay` copia del prefab `PF_Module01_UI` el
  panel `Achievement` (tarjeta de «Intentémoslo de nuevo»: etiqueta del módulo, marca, título, texto, botón coral) dos
  veces —explicación de práctica, con la caja más alta, y accidente de evaluación, sin texto— y de `PF_Module02_UI` la
  pastilla `CompletionChip` para el «Bien». Canvas en el mundo hijo de la cabeza, como el del M1 (1002×556 px; el M1
  va a 1,8 m y 0,002), aquí a 0,7 m delante del velo y ×1,3 para que en el vídeo ocupe lo mismo que en el del M1.
  Confirmación: dos frenos o Enter (el canvas no lleva GraphicRaycaster: los punteros de las manos dejaban el botón en «hover»). `Module02RouteDemo.Capture_m2_ui` saca fotos de las cinco pantallas.
- **Cierre del módulo (`ModuleClose`)**: tras superar T3, resumen «Resultado de la evaluación» con el panel `Comparison` del
  M1 (`ComparisonView.SetSingleList`, filas M2-C1…C3 de E1 y M2-C4 de E2, Correcto/Incorrecto del M1) según el primer
  intento (`EncounterDirector.FirstAttempt`), y la tarjeta final del M1 (`Achievement` con insignia). Si no aprueba,
  «Repetir el módulo»: `Restart()` de todos los eventos y vuelta al garaje. Trampa: `SetSingleList` mide la lista con
  el layout; con el panel apagado mide 0 y no se ve ninguna fila (el M1 primero muestra y luego llena).
- Dos vídeos: `Demo_video_m2_completo` (con errores; suspende y repite) y `Demo_video_m2_sin_errores` (aprueba).
- Música: la del M1 (`Assets/_Project/Audio/Music/background.mp3`, `BackgroundMusic`, volumen 0,08) en `M02_Ruta`; en los
  vídeos, `make_demo_video.sh <frames> <mp4> <música>` la pone en bucle con fundidos (MUSIC_VOLUME, 0,5 por defecto).
- Pruebas: EditMode 89/89; PlayMode del módulo 2 en verde (la nueva `T1_freezes_when_leaving_into_the_street_not_at_the_sidewalk`
  incluida). Ojo: con `-assemblyNames` en batch también corren los tests `[Explicit]` (la demo y el diagnóstico).

### 2026-12-09 — módulo 2: eventos de entrenamiento y evaluación (noche antes de la reunión con Esteban)

Rama `feat/m2-eventos` (local). Diseño: `Docs/superpowers/specs/2026-12-09-m2-eventos-entrenamiento-evaluacion-design.md`;
plan y registro: `Docs/superpowers/plans/2026-12-09-m2-noche-demo-t2.md`. Fuentes: minuto a minuto (manda),
GDD v2.5 §7.2 y narrativa v2.5 §5, en `Downloads/ridesafe_context_module2/`.

**Reparto (Charlie):** Daniel nivel y horneado (y los NPC niños); Cindy las interfaces; nosotros manejo, confort y
eventos, modulares para M3–M5. Nombres de Charlie: **T1–T3 entrenamiento** (P1–P3 del documento) y **E1–E2
evaluación** (T1–T2 del documento).

**Cómo probarlo:** `Assets/_Project/Module02/Scenes/M02_Ruta.unity` → Play. Montar: mantener S y espacio 2 s.
Vídeo: test explícito `Module02RouteDemo.Demo_video_m2_completo` (PlayMode, batchmode) y después
`Docs/tools/make_demo_video.sh Docs/verification/demo/m2 Docs/verification/<nombre>.mp4`.
W acelera, A/D giran, S y espacio frenan, Enter continúa tras la pantalla gris, E salta a la evaluación,
N cambia de checkpoint (con la bici parada). Vídeo: `Docs/verification/RideSafe_M2_eventos_2026-12-09_editado.mp4` (3:36; la grabación entera de 5:43 es el
mismo nombre sin `_editado`: se le cortaron la salida del garaje, donde el piloto atraviesa un auto aparcado y un árbol,
y 2 min del piloto parado tras el salto a la evaluación).

**Qué hay**
- `M02_Ruta` (generada por `M02RouteBuild.CreateScene`): lo de `M02_Core` (equipo de VR, bici) sobre la ciudad de
  Daniel `prueba modulo 2 ciudad 1`. **`M02_Core` de Cindy no se tocó** (sus tests van atados a `CITY PARTE 1`).
  Sin tráfico de ambiente todavía (la red de Cindy es de la ciudad vieja).
- `RideSafe.Riding` (`IRideVehicle` + adaptador `RideRigVehicle` sobre `RideRigSpike`) y `RideSafe.Encounters`:
  `EncounterRun` (fases y congelado, C# puro), `CollisionForecast` (tiempo a colisión), `TurnPath`,
  `StopBeforeLine`, `ScriptedActor` (autos y peatones), `EncounterDirector`, `RunSession` (dos pasadas),
  `IEncounterPresenter` + `FreezeOverlay` (provisional hasta la interfaz de Cindy).
- Cada evento es una ficha de datos (`M02EncountersBuild.Spec`) que lee las marcas de Daniel por nombre; los
  actores llegan al cruce a la vez que el alumno (ajustan su velocidad) para que la pista salga siempre.
- Nunca hay choque: se congela antes del contacto. Entrenamiento: «qué hiciste / qué debías hacer / por qué» y
  vuelta al checkpoint; al acertar, «Bien: …» sin congelar. Evaluación: solo «Has tenido un accidente».
- T1 exige parar antes de la acera (a menos de 2,5 m de ella). Peatones con zona de no paso de 1,5 m (M2-C4).
- Solo se congela cuando el contacto ya es inevitable aunque el alumno frene a fondo (4 m/s²), avanzando al actor
  por su trayectoria (M2-C1). Quien cede a tiempo nunca ve la pantalla gris.

**Pruebas (09-12, 04:35):** EditMode 89/89 (`RideSafe.Encounters.Tests` y `RideSafe.Module02.Tests`); PlayMode 55/55
(todo `RideSafe.Module02.PlayModeTests`: lo de Cindy en `M02_Core` y los 18 de la ruta). Revisión
independiente de la rama: sin críticos; sus 5 importantes corregidos con test (congelar solo si el contacto es
inevitable frenando a fondo, frenos mantenidos, tecla E con pantalla gris, marca que falta, felicitar solo si cedió).

**Trampas**
- `RunMode` existe en `RideSafe.Module02` (`CheckpointTracker`): en el espacio `RideSafe.Module02.*` hay que
  escribir `global::RideSafe.Encounters.RunMode` (un alias `using` pierde contra el espacio padre).
- En batchmode `WaitForEndOfFrame` no llega: la grabadora de la demo avanza con `yield return null`.
- `RideRigSpike` no acelera tras reaparecer (`MoveTo`/`Mount`) hasta que se suelta el acelerador: un piloto
  automático tiene que soltarlo antes de confirmar la pantalla gris.
- ffmpeg (Windows) no entiende rutas `/d/...` de Git Bash y el demuxer concat resuelve relativo a la lista:
  rutas absolutas con `cygpath -am`.
- Una regla de línea juzgada en toda su prolongación convierte cualquier checkpoint lejano en «cruzó sin parar»:
  `StopBeforeLine` solo cuenta cruces de verdad cerca de su marca.

**Pendiente (revisión evento por evento contra el minuto a minuto)**
- Más reglas: mirar a los lados (cabeza, nunca sola), no salirse del ciclocarril, velocidad en zona escolar,
  acelerar tras la cebra, volver a mirar tras pasar la cola.
- Repetición en dos partes del GDD; resumen de evaluación M2-C1…C4 y regla de dos intentos.
- Niño en T3 (Daniel), peatón en la acera en T1, segundo auto en T2, ruedas y direccional como pista.
- Textos en I2 y voz (Daniela/Alice); interfaz de Cindy; flechas de ruta; tráfico de ambiente; patineta; Quest.

### 2026-12-08 — módulo 2: e-bike por la ciudad, tráfico y peatones 3D

Commit `7e956faf` en `dev`. Plan por fases:
`Docs/superpowers/plans/2026-12-06-m2-mounted-riding-implementation-plan-v1.1.md`.
Unity **6000.5.4f1** y **OpenXR** (no el plugin de Oculus).

**Cómo probarlo**
- Escena `Assets/_Project/Module02/Scenes/M02_Core.unity`; carga `CITY PARTE 1` encima, sin
  modificarla. `CITY PARTE 2` es del módulo 3 y no se usa aquí.
- **Quest:** grip derecho acelera, gatillo derecho freno delantero, gatillo izquierdo freno trasero.
  Asignación provisional, en `RideInputMapSO`.
- **PC:** W acelera, A/D giran, S y espacio frenan, N cambia de punto de salida, C cambia de modo.
- **APK:** `M02CoreBuild.Run` genera `Builds/Quest/RideSafe_M02City.apk` con otro id de aplicación,
  así que no reemplaza a RideSafe.

**Qué hay**
- **Modos**, se eligen antes de arrancar: Normal (hasta 30 km/h) y Confort (hasta 25 km/h, arranque y
  giro suaves, viñeta). Son topes de comodidad contra el mareo, no el límite legal.
- **Tráfico de ambiente:** 8 carros a la vez, al menos 12 modelos, semáforo funcionando. Los carros
  frenan detrás de la bici. Los parqueados solo quedan cerca del garaje. **No puntúa.**
- **Peatones:** 11 personajes 3D del proyecto SimulatorViewy, 62 en total (casa 6, barrio 10, avenida
  22, semáforo 24). Si la bici los toca en marcha, caen (`PedestrianHitter`).
- **Ciudad más ligera de lejos** (`CityLodProcessor`): actúa al compilar y al entrar en Play, sin
  cambiar la escena ni los modelos en disco.

**Rendimiento en Quest 2** (recorrido de 2 min 14 s, objetivo 72): media 65, mínimo 43, 26 % del
tiempo por debajo de 60. La avenida va a 72. El primer minuto, por el barrio de la casa, va casi
siempre entre 43 y 57.

**Pruebas:** EditMode 59/59 y PlayMode 35/35, solo las suites del módulo 2.

**Trampas**
- `M02_Core` se genera por código (`M02CoreBuild.CreateScene`): no editarla a mano, se pierde.
- `OpenXRPackageSettings.asset`: no pulsar «Fix» en Project Validation ni regenerarlo. Compilar en
  batch le cambia referencias; hay que devolverlo.
- Las fachadas y las casas se deforman si se les quitan triángulos: mirar capturas antes de reducir más.

**Pendiente**
- Subir FPS en el barrio. Opción: *foveated rendering*, que cambia XR y necesita el OK de la PO.
- Subir `OpenXRPackageSettings.asset` (perfiles de los controles de Quest) y `packages-lock.json`,
  que no entraron en `7e956faf`.
- Confirmar que la licencia de Fantastic City Generator (carros nuevos) cubre RideSafe.
- Decidir si se ocultan los dos `crash_dummy` (ciclocarril antes del semáforo y colegio).
- Etapa 2 del tráfico: resto del barrio, ciclistas y colegio. Después, situaciones evaluadas y patineta.
- **Daniel:** la flecha de la entrada flota hasta 10 cm, los carros parqueados flotan unos 6 cm y la
  valla de obra invade el carril oeste (x ≈ −88).

### 2026-12-05 — pendientes del video del 04-12 (revisión de diseño e-bike), en batchmode

Plan: `Docs/superpowers/plans/2026-12-04-m1-pendientes-video-04-12.md`. Rama `fix/m1-revision-ebike`,
sobre `3be001aa` (fases 1 y 2 de Cindy). Lote: `Module01Review1204` (entradas sueltas e idempotentes).

- **Aros sobre su pieza:** `Module01VehicleStaging.MountOnPart` lleva cada aro al vértice de su pieza
  más cercano a la fracción declarada (`SnapToMesh`); antes la fracción de la caja caía en el aire
  (dirección 4,5 cm, transmisión 12 cm). Dirección en el tubo de dirección, en la corona: en la unión con
  la potencia pisaba el clic del freno (`HandlebarMarkerSpacingTests`, 10,3 cm < 12). Presión en el
  lateral trasero de la cubierta trasera, lejos del portaequipaje.
- **Miniaturas:** encuadres propios (`PartShot`) para dirección, llantas y luces. `RenderAll` rehace las
  de los dos vehículos: se subieron solo esas tres.
- **Faro (E02):** la mesa y el pedestal llevan el faro de la e-bike (`ebike.fbx#marco/tenedor/luz_delantera`)
  en vez de la linterna. **La fuente es `Module01Library`** (E02 admite `fbx#hijo`; `RealModels` y
  `Greybox` cargan con `VehicleProfiles.LoadPodiumModel`): `Module01DataTests` corre `RealModels.Apply`
  en la suite completa y devolvía la linterna. El faro no tiene abrazadera: el Knog va a Daniel.
- **Entrada del garaje:** el concreto de fuera del portón (`barrio_exterior/concreto`, valor 0,88) se
  leía como la pared (0,80); pasa a `M_Garage_EntranceConcrete` (0,5), solo ese renderer. Jamba y umbral
  ya los había hecho Daniel. Falta la sombra de contacto (rehorneado).
- **No se hizo:** subtítulos del cierre fuera de la bici. Medido: la tarjeta final ocupa ±16° y pide
  subirlos a ~28°; no lo pide el documento.
- **Pruebas:** EditMode 964/966 (1 inconcluso de siempre; el que fallaba se arregló después y su clase
  pasó 82/82). PlayMode 29/33: 3 demos saltadas a propósito y falla
  `GarajeTestSceneTests.PointThenSelect_Shows3DTrigger_AndOnlyTheRealActionCompletes` (módulo 0; nada de
  lo de hoy toca su escena ni su UI; no se corrió contra la base). Unity hace segfault al cerrar el lote
  de EditMode, después de escribir el XML.

### 2026-11-19/22 — reunión del 19-11: lo de Carlos sin el 3D (todo en batchmode)

Plan y estado por tarea: `Docs/Plan_Reunion_2026-11-19.md` (tabla «Avance»). Entrega: vídeo del
módulo 1 el lunes 24-11. Lote: `Module01Meeting1119` (entradas sueltas, no `RunBatch` de la 11-11).

- **Vehículo:** punto naranja que late en vez de la «!», contorno solo al apuntar, de costado desde el
  principio, podio de frenos de la patineta con el manubrio y kit de arrastre de la bici.
- **Puntos del manubrio (2026-11-22):** de costado, el punto de la dirección (en un puño) caía encima
  del de los frenos y este le tapaba el clic (`Demo_video_patinete_completo`). Su mount va ahora al
  centro de su pieza (`tenedor` / `Manubrio`) con `Module01Meeting1119.RemountSteering`. **Los mounts
  guardados ya no cuadran con la caja actual del vehículo** (se ajustaron a mano): no recalcular uno
  solo desde `VehicleProfiles.Mounts`.
- **Demo del fallo:** `Demo_video_fallo_sin_casco` graba sin casco → «Intentémoslo de nuevo» → vuelta
  a la primera parada, en `Docs/verification/demo/fallo`.
- **Pruebas (2026-11-22):** PlayMode del M1 9/9 con las tres demos; EditMode 802/803 (1 inconcluso
  de siempre). La primera corrida de PlayMode se cayó antes del primer test (crash de Unity en
  `SearchDatabase.IncrementalLoad`); al relanzarla pasó.
- **Lo que no es diseño nuevo lo hacemos nosotros** (Charlie, 22-11): a Daniel solo le quedan D2
  (sombrilla cerrada) y D4 (tote tipo bolsa ecológica). Hecho con `Module01Meeting1122`:
  - **Las dos puertas:** había dos `House04` (garaje y copia del barrio, 12 cm desplazada); se apagó
    el portón de la copia. Sus logos laterales siguen duplicados.
  - **Chanclas:** las `Slippers` de Daniel en vez de los Crocs (`Module01Library` H04 ya apunta a ellas).
  - **En vertical:** audífonos, multiherramienta y candado. Miniaturas rehechas solo de esos cuatro
    (`EppThumbnailRenderer.RenderOnly`).
  - **D3, las mesas (2026-11-23):** `Module01Meeting1122.SpreadTables` reparte las mesas del centro,
    del fondo y de herramientas con hueco igual **entre lo que se ve** (el reparto de
    `Module01EppLayout` mide por caja de clic), alternando ancho y estrecho, y tumba el paraguas.
    El `FitBox` medía con la caja de mundo: en lo girado salía el doble de ancha (la de los audífonos
    tapaba la botella). Ahora mide la malla. Si se vuelve a correr `LayoutOpenScene`, deshace esto.
- **Audio (2026-11-23):** corrido `RunMissingAndAccentsAndExit`: 8 audios (6 acentos + «Tote abierto»
  ES/EN). Whisper los detecta todos en español. **No editar un .cs mientras corre un lote en batch:**
  recompila, recarga el dominio y la corrutina muere sin avisar (Unity se queda abierto).
- **Fusión con Daniel y Cindy (2026-11-23):** lo nuestro quedó en la rama local
  `respaldo/reunion-19-11-nuestro` (50b449c6, sin subir) y `dev` se adelantó a `origin/dev`
  (61759eb0). Criterio: **lo de ellos manda**. Escena, `PF_Module01_UI`, `PF_Module00_UI`, I2 y el
  material de las chanclas, los suyos; lo nuestro se rehízo encima con los lotes:
  `Module01Meeting1119.RunBatch` → `RemountSteering` → `Module01Meeting1122.Apply` → `FixLock` →
  `SpreadTables`. Daniel ya había hecho D2 (sombrilla cerrada), D4 (bolsa), el normal map de las
  chanclas y quitado el portón duplicado y el disco de `piezas ebike.fbx`: los lotes se saltan eso.
  Luego llegó `f7a995dc` («chanclas»): Daniel cambió la entidad `H04_sandals` por dos `Slippers`
  sueltos en la raíz, **sin entidad ni caja de clic** (el EPP no se podía elegir).
  `Module01Meeting1122.AdoptDanielSlippers` los deja donde él los puso y les da la entidad
  (`sandals`, id `module01.counter_clothes.sandals`: sin id no se registra y no abre el inspector)
  y la caja; sustituye a nuestro `SandalsToSlippers`. En `dd507b51` Daniel también renombró los
  platos de `piezas ebike.fbx` (`piñon_*` → `plato_grande` / `plato_pequeño`): `PodiumAnimation`
  los busca por `plato`.
  Código: Cindy y nosotros arreglamos a la vez el clic de los signos del vehículo y el cartel de
  la parada. Queda su caja de clic (`InspectionMarker.ClickSize`) al tamaño del punto (10×10 cm) y
  su `SignText`.
- **Logo de la pared (23-11):** el de la mesa de herramientas, 30 % más pequeño y con el borde de abajo
  de 1,47 a 1,75 m (`Module01Meeting1122.ShrinkWallLogo`, también dentro de `Apply`). Era solo escala
  de un `SpriteRenderer` con el PNG existente, así que lo hicimos nosotros.
- **Sonido al elegir EPP:** hecho el 24-11, ver abajo.

### 2026-11-25 — los EPP del mostrador de la ropa, apoyados y fuera del armario

- **Charlie: «unos EPP están como en el aire y no tanto sobre la mesa».** Medido con rayos contra la
  malla de los muebles (`Module01Meeting1125.ProbeRest`; los muebles no tienen collider, se les pone uno
  solo en memoria): la tapa del mostrador de la ropa está a **1,045**, no a 1,08 como decía
  `Module01Stations`, así que los cascos, el chaleco, las gafas de sol, los zapatos y las chanclas flotaban
  3,5–6 cm. Peor: el armario alto de `cabinet` empieza en x 3,35 y la **gorra, el pantalón ajustado y las
  gafas rayadas estaban dentro**, sin verse. En la mesa del centro, bebida, gafas, mitones y tote flotaban 6 mm.
- `Module01Meeting1125.SeatOnTables`: reparte los nueve del mostrador de x −1,30 a 3,30 (vuelve un tramo de
  `cabinet (1)`) con 7 cm entre cada uno, en el mismo orden, y baja lo que flote más de 3 mm. Solo mueve
  (22 valores de posición en la escena). `Module01Stations.counter_clothes` declara ahora 1,045,
  `usableTo: 3.30` en `cabinet` y el tramo de `cabinet (1)`. El test de colocación pasaba antes con el dato
  malo porque comparaba contra la tapa declarada, no contra la malla.
- No se tocan a propósito: el poncho (cuelga), la sombrilla (la correa baja 6 cm) y el impermeable.

### 2026-11-24 — efectos de Daniel y chaqueta reflectiva por jurisdicción

- **Efectos** (`Downloads/Ridesafe_VFX_SFX` de Daniel → `Module01/Art/Feedback/`). Los `.meta` se
  escribieron con los GUID que su `CompleteFX.prefab` ya pedía (check, Star, Flare00, su material y
  RightExam), así que el prefab enlaza sin tocarlo; `ParticlesUnlit.mat` es el de URP.
  `Module01Meeting1124.Apply`: PNG como sprite, partículas con `scalingMode` Hierarchy (con Local no se
  podían encoger), y `CrossFX.prefab` = el mismo con `Cross.png` y `WrongExam_SFX`. El sonido va dentro
  de cada prefab (AudioSource con PlayOnAwake).
  `ExamFeedback` (junto a `Module01Experience`): chulito + RightExam sobre el pedestal cada vez que se
  añade algo a la lista, bueno o malo (`ZoneRunner.Selected`; también los puntos del vehículo), y X +
  WrongExam a 1,2 m delante de la cámara en `onEppFailed` / `onVehicleFailed` (el panel «Retry», tras el
  video). Fotos: `fx-chulito.png` / `fx-x.png` con `Module01Meeting1124.Photo`.
- **Chaqueta reflectiva:** esencial en Colombia (`bogota`), recomendada en EE. UU. (`florida`).
  `SafetyItemSO._essentialIn` / `_essentialWeight`, `CategoryIn` / `WeightIn`; el director recibe
  `Jurisdiction` del contexto y se la pasa a `SelectionGrader.Grade` y `SelectionScore.Of`. Peso
  esencial **15, elegido por nosotros** (el Excel no lo trae; igual que las luces): confirmar con el
  cliente. Tests: `JurisdictionEssentialTests`.

### 2026-11-19 (noche) — podio y «!» del vehículo, tras la prueba de la PO

- **Las manetas de la patineta salían del podio.** Van al podio en un contenedor que se llama
  como la primera («freno_de») y tiene el pivote donde estaba el vehículo. `PodiumAnimation` lo
  tomaba por maneta y lo giraba 18° sobre ese pivote, a más de 2 m. Ahora se salta la raíz
  (`All()`). El test del equipo animaba la patineta entera y no lo veía. Regresión:
  `Las_manetas_de_la_patineta_no_se_salen_del_podio`.
- **Lo del podio ya no se resalta** (ya se mueve). Solo siguen delineadas las manetas sobre el
  manubrio de la bici (`ZoneRunner.OutlinedOnPodium`).
- **El «!» del medio abría el de la derecha** (cabina de la patineta). Cada signo tenía una esfera
  de clic de 12 cm de radio, y la de la dirección, más cerca, tapaba el del display. Ahora es un
  recuadro de 8 × 20 cm que gira con el signo (`InspectionMarker.ClickSize`). La esfera guardada
  en la escena se quita al arrancar. Medido en Play: cada «!» recibe su propio clic.

### 2026-11-19 — se recupera lo del 07-11 sobre el trabajo de la reunión del 11-11

Los cambios del 2026-11-07 no se habían subido. El 19-11, para poder traer `dev` (`da5b43c →
bcf76f4`), se descartaron en GitHub Desktop y fueron a la papelera de Windows (dos rondas: 17:29–17:36,
los modificados; 18:22, los nuevos, como los iconos). Se copiaron de ahí y se compararon con
`da5b43c` (base) y `HEAD` (equipo).

- **Criterio:** manda lo de la reunión del 11-11 con el cliente (entradas del 17 y 18-11): el
  panel «Achievement» con «Intentémoslo de nuevo», la felicitación y el cierre; sin resumen general
  ni «¿qué decides?»; los nombres de EPP del Excel; los textos que el cliente corrigió en su hoja.
  Vuelve lo nuestro que nadie sustituyó.
- **Vuelve:**
  - Iconos: popup ✓ / ✕ y bienvenida ↺ / ▶ (`UIStatusIcons`, `UIComposition.IconInsteadOfLabel`,
    `Module01SceneComposition`, los 4 `IconMono_*`).
  - M0 «Choose your vehicle»: barra con solo Cambiar / Confirmar bajo «RideSafe», tarjetas a los
    lados de la puerta y vitrina a 0.5 (`UIComposition`, `Module00VehicleLabelLayout`,
    `Module00ShowroomSetup`).
  - Cartel de parada con título y subtítulo separados (`Module01Experience.SignText`).
  - Inglés: 32 de las 43 correcciones (`Module01UiTerms.EnglishFixes`). Las otras 11 son términos
    que el cliente reescribió en su hoja o nombres del Excel: `Module01UiTerms.ClientOwned` los salta,
    y `Module01MeetingTerms` se aplica después.
- **No vuelve (sustituido por la reunión):** nuestro panel de entrada al vehículo y de reintento
  (`NarrationPlayer.PlayLine`, `onNarrate`, `M01_VehicleIntro/RetryGear/RetryVehicle`), los nombres
  `_Short` y `ReportPresenter.CardName`, y los 14 audios (el equipo regeneró los suyos).
- **Ajuste en el código del equipo:** `UIAchievementPanel` copia el panel de bienvenida, que ahora
  lleva ▶; `WordsNotIcon` le devuelve su texto al botón (Continuar / Intentar de nuevo / Continuar
  al módulo 2).
- **Builders aplicados** (batch, `TempRestoreBatch`, ya borrado; la vitrina se escala en su sitio con `Module00ShowroomSetup.ApplyDisplayScale`, sin recrearla): `Module01UiTerms` →
  `Module01MeetingTerms` → `UIComposition.ApplyInPlace` → `UIAchievementPanel` →
  `Module01SceneComposition.ApplyToOpenScene` → `Module00ShowroomSetup.ApplyDisplayScale`.
- **Pendiente de la PO:** ¿se quiere de vuelta el panel «Revisa tu vehículo» antes de la primera
  parada del vehículo? Hoy solo suena la voz `M02_Welcome` del cliente.


### 2026-11-18 — módulo 1 listo para la presentación del 19-11 (todo en batchmode)

Fuentes: la grabación de la reunión del 11-11 (`D:\Videos\Ridesafe\Runion 11 nov\`), la hoja del
cliente «Textos Modulo 1» y el Excel de EPP del 2026-11-13, que **es la referencia**: los 32, su
puntaje y su nombre (columna C, palabra por palabra) salen de él. Ver `Docs/EPP_Nomenclatura.md`.

- **Daniel:** se trajeron `7b04738`, `10a2afd` y `ef550e3` conservando la escena local (la suya
  ponía a cero tamaños de la UI). La bici trae `display`, llantas separadas (`caucho`,
  `rueda_tracera1`) y `frenos.fbx` (manubrio con manetas). La patineta trae display, luz trasera
  y `neumatico` delantero. `piezas ebike.fbx` es la transmisión separada.
- **Vehículo:**
  - Solo se resalta la llanta.
  - Los frenos de la bici van al podio con el manubrio y solo las manetas delineadas; solas no
    se veían.
  - Al podio de la transmisión va `piezas ebike.fbx` (`PodiumModels` en `VehicleProfiles`).
  - El resaltado es blanco con halo azul, como la imagen del Excel.
- **Flujo:**
  - Al no aprobar una sección sale «Intentémoslo de nuevo» y se repite al pulsar. Antes se
    reiniciaba sin decir nada.
  - Al aprobar el vehículo sale un solo panel de cierre, con el premio.
  - Se quitó el camino viejo que pintaba la lista con «CORRECTA».
- **Voces (es/en, ElevenLabs):**
  - Bienvenida tras pulsar Iniciar, con el mando derecho y el gatillo animado (`WelcomeTriggerHint`).
  - Instrucción y mecánica con el control al empezar cada sección.
  - Veredictos.
  - Los 32 nombres.
  - Todo se rehace con `M1ItemAudioBatch.RunMissingAndExit`.
- **Tests:** EditMode 786/787 (1 inconcluso de siempre). PlayMode: módulo 1 6/6 y UI 13/13. Sigue
  fallando `GarajeTestSceneTests.PointThenSelect`, en la escena de pruebas del M0 sin tocar desde el
  27-10.

### 2026-11-17 — reunión del 11-11: lo de Carlos y los EPP de la hoja (todo en batchmode)

Plan y estado por tarea: `Docs/Plan_Reunion_2026-11-11.md`. Se trabajó **sin Editor abierto**, con
`Unity.exe -batchmode` (ver la memoria de Claude «unity-batchmode»). Antes se trajo `dev`
(`da5b43c → 12de0c8`, la ciudad y las flechas de Daniel) apartando el churn de fuentes y OpenXR en
el stash «churn editor 2026-11-17».

- **EPP (pedido de Daniel, hecho aquí):** solo los **32 de la hoja**. Fuera los 31 «P» de
  `Module01Library` (quedan en `Module01Library.Retired`), sus `SO_Item_*`, sus miniaturas y sus
  objetos de la v5. **H01** (casco con correa cortada, −30) estaba dentro de
  `enviroment_decoration`, con la raíz apagada: se desempaquetó esa instancia y H01 pasó a `epps`.
  Lo hace `Module01ClientListCleanup` (menú «Dejar solo los EPP de la hoja del cliente»).
- **Reparto:** `Module01EppLayout` pone **una sola fila** cuando todo cabe con 10 cm de aire (dos
  bandas dejaban una pieza delante de otra: lo «encimado» que vio el cliente) y solo mueve lo que
  descansa sobre una tapa o flota encima (el poncho cuelga del borde y no se sube). El mostrador de
  la ropa pierde «cabinet (1)» y la mesa de la entrada se recorta a z ≤ 4,95 (ahí cuelga el poncho).
  Las tres gafas y la chaqueta impermeable pasan a la entrada. «Revisar las mesas» sin solapes
  entre EPP; las fotos desde cada ancla están en el scratchpad de la sesión.
- **Resumen de EPP ordenado:** errores, luego condicionales, luego correctos
  (`ReportPresenter.ReviewOrder`, orden estable dentro de cada grupo).
- **Revisión del vehículo en tarjetas con render:** `VehiclePartRenderer` fotografía cada vehículo
  una vez por punto, gris con la pieza en coral, y lo guarda en `VehicleProfileSO._pointRenders`.
  Lo pequeño (frenos, pantalla, luces) se encuadra de cerca (60 cm).
- **Fuera el resumen general y el «¿qué decides?»:** al aprobar una sección, tras el video, sale
  «¡Felicitaciones! Seleccionaste de manera correcta» (panel `Achievement`, copia del de
  bienvenida); al terminar el vehículo, el mismo panel con la escarapela de premio, «Ya sabes qué
  EPP usar…» y «Continuar al módulo 2» (`onContinueToModule2`). **Interpretación mía del «cuadro»
  del minuto 28:42: el panel de decisión.** Confirmar con la PO.
- **Patineta = bici menos el kit de arrastre:** la bici suma el punto **Transmisión**
  (`point_drivetrain`, zona `drivetrain`, pieza `pedales` hasta que 3D separe cadena y corona); la
  patineta deja la plataforma (`point_deck`).
- **Textos nuevos (I2, `Module01MeetingTerms`):** felicitación, cierre, instrucción de la sección
  de EPP, ayuda del control en la bienvenida, transmisión, y **un nombre corto por EPP** (tabla en
  `EPP_Nomenclatura.md`). La locución de los nombres sigue diciendo el largo.
- **Locuciones nuevas cableadas sin audio:** `Narration_WelcomeController` (bienvenida del M0,
  `onWelcome`) y `Narration_SelectionInstruction` (`onSelectionStarted`), clips
  `M01_WelcomeController` y `M01_SelectionInstruction` por generar. **Música:** `BackgroundMusic`
  en bucle a 0,08, sin pista.
- **Módulo 2, base sin cablear** (`Assets/_Project/Module02/`): `RouteArrowTint` (color de las
  flechas de Daniel por velocidad, `_Color_arrow` y `_Fresnel_Color`; modo neutro para la prueba) y
  `RouteCheckpoints` (práctica: fallo → evento para el video → vuelta al último checkpoint; prueba:
  solo aprobado/no). Con tests de EditMode.
- **Pruebas (batchmode, corridas aquí):** PlayMode del módulo 1 **6/6** (recorre bici y
  patineta pulsando la felicitación, las tarjetas del vehículo y «Continuar al módulo 2»).
  EditMode **777/781**. Los 3 que fallan ya fallaban antes o no son de esto: el estante a 1,75 m
  (`Module01StationsTests`), `rompe veintos` (modelo de O01) que el arte ya no aporta, y el
  alcance del rayo al paraguas (11 %) y al casco agrietado (44 %). Ese último medido contra la
  escena de HEAD: allí daba paraguas 11 %, casco agrietado 33 %, y además bolsa 44 %, casco 44 %,
  luz trasera 44 % y H01 0 %, que ahora pasan. En batchmode las capturas de PlayMode se saltan
  (`Application.isBatchMode`): no hay Game View. También se rehízo la vitrina del M0
  (`Module00ShowroomSetup.RefreshDisplayCopies`), vieja desde `da5b43c`.
- **Segunda pasada (misma fecha, «que quede listo el módulo 1»):**
  - **El rayo sí llega al paraguas y al casco agrietado.** Medido: 100 % de su caja orientada, sin
    nada delante. El test muestreaba la caja del renderer, alineada al mundo, y con el objeto
    girado sus esquinas caen en aire. Ahora usa `mesh.bounds` en el espacio del objeto.
  - **`rompe veintos` (O01) volvía a perderse:** la caja `epps` de la escena de arte dejó de tener
    mayoría de modelos declarados al retirar los 31 P. `Module01ArtEpp` la reconoce por nombre y
    de una caja solo trae lo que está en la hoja, para que los retirados no vuelvan.
  - **Estante de la entrada a 1,75:** se queda (lo pidió la PO); el test admite hasta 1,8 en los
    niveles que no son la tapa principal.
  - **Mesas:** las gafas O07 pasan a la mesa del centro (en la entrada iban delante de la alforja);
    la entrada se recorta a z ≤ 4,90 (la alforja rozaba el poncho); la fila única pide solo el
    hueco mínimo (4 cm), porque `Fila` ya reparte lo que sobra a partes iguales. «Revisar las
    mesas»: ningún solape; quedan `cargo_handheld` y `flat_kit` hundidos 3 cm en su tapa.
  - **La gorra se comía el clic de las gafas rayadas:** las gafas son un objeto instanciado
    («suelto», bajo `Module01_Spawned`) y las coloca `RevealLoose`, que buscaba hueco mirando
    solo las mallas; el collider de la gorra es más grueso. `Occupied` cuenta ahora también las
    cajas de clic. Y `Move` no apuntaba en `Module01LayoutStamp`: a la pasada siguiente las gafas
    parecían movidas a mano y el reparto ya no las tocaba. Ahora apunta y se guarda tras
    `RevealLoose`.
  - **Vistos en las capturas y corregidos:** la revisión del vehículo enseñaba la píldora del
    puntaje vacía (`ComparisonView.SetCards` la apaga si no hay puntaje; afirmado en
    `Module01SliceTests`), y la miniatura de las gafas transparentes era blanco sobre blanco
    (`EppThumbnailRenderer.SeeThrough`: sube el alfa de lo traslúcido y oscurece lo casi blanco;
    afecta también a las gafas rayadas y a los AirPods, que ahora se leen). Miniaturas rehechas.
  - **H02 (casco agrietado) a la escala del artista (1,1):** estaba a 1 desde el garaje v5; salió
    al volver a comparar la caja `epps`.
  - **H01 era estático** (casi todas las marcas, combinación de mallas incluida) por venir del
    decorado: se le quitaron y se **rehorneó la v5** (486 renderers con lightmap, 5 mapas).
  - **El «por qué» en el resumen no se montó:** las tarjetas son de tamaño fijo y la PO pidió
    «solo el título». Espera al documento «Feedback módulo 1».
  - **Pruebas al cerrar:** PlayMode M1 6/6 y EditMode 783/784 (el que falta es el inconcluso de
    siempre, `Un_objeto_fundido_por_el_static_batching…`). Sin fallos.
  - **Capturas de PlayMode en batch:** `Camera.Render` de la cámara principal, metiendo en ella
    las capas y los canvas de la de overlay durante la foto. **El PlayMode en batch se colgaba** al
    recargar el dominio: el relay MCP de la sesión de Claude (`relay_win.exe --mcp`) se conectaba
    al Unity del lote. Hay que cerrarlo antes. Y `WaitForEndOfFrame` no vuelve en batch.

### 2026-11-07 — correcciones de la PO: inglés, iconos, paneles de entrada y M0

> Se quedó sin subir y se perdió al descartar los cambios locales antes del *pull* del 19-11; se
> recuperó de la papelera ese mismo día (ver la entrada del 2026-11-19). Lo que la reunión del 11-11
> sustituyó está marcado como **[sustituido]**.

- **Dónde viven los textos:** en el **I2Languages.asset** (Tools → I2 Localization → Open
  I2Languages.asset), no en `Docs/Module1_I2.csv`. Primero el texto en el asset (vía
  `Module01UiTerms.Apply`), después el audio con Tools → Cachacos → GenerateAudio, cuya clase
  `GenerateAudio` usa también `M1ItemAudioBatch` (mismo mp3 y mismo .json de tiempos).
- **Inglés dañado por el traductor del Drive:** 43 términos (`Yeah`, `Prepare yourself before
  filming`, `Do not circulate`, `Omitted nucleus`, `Wheels and structure`, `Compatible doorbell`…)
  vuelven al inglés escrito para el módulo. Solo donde el español seguía igual; los nombres de EPP
  conservan los de la hoja. Lista en `Module01UiTerms.EnglishFixes`: si una importación de la hoja
  los vuelve a pisar, basta con reaplicar el builder.
- **[sustituido]** **Nombre de tarjeta:** `M1/Item_X_Short` (28 EPP, ES/EN, ≤ 30 caracteres). Lo leen
  `ReportPresenter.CardName` (evaluación, resumen) y la revisión. El popup y su voz siguen con el
  nombre largo de la hoja. Test: `I2TermsTests.Todo_nombre_largo_tiene_un_nombre_de_tarjeta_que_cabe`.
- **Iconos:** popup ✓ / ✕ (`IconMono_Confirm`, `IconMono_Close`); bienvenida ↺ / ▶
  (`IconMono_Replay_Round`, copia blanca del ↺ del video, y `IconMono_Play`, dibujado). Los genera
  `UIStatusIcons.BuildActionIcons`; `UIComposition.IconInsteadOfLabel` deja la etiqueta apagada con
  su término.
- **[sustituido]** **Panel de entrada reutilizado:** el de bienvenida, con otros textos y otra locución
  (`Module01Experience.Intro`). Sale al llegar al vehículo tras aprobar los EPP (`M1/VehicleIntro_*`)
  y después del video al reprobar (`M1/Retry_Title` + `M1/RetryGear_Body` / `M1/RetryVehicle_Body`);
  su ▶ lleva de vuelta a la primera parada. Locución por `onNarrate` → `NarrationPlayer.PlayLine`
  (`M01_VehicleIntro`, `M01_RetryGear`, `M01_RetryVehicle`, ES Daniela / EN Alice).
- **Evaluación reprobada:** se probó una línea roja bajo las tarjetas y la PO la quitó: el panel
  queda como estaba, porque el «Intentémoslo de nuevo» ya lo explica.
- **Cartel de parada:** `Module01Experience.SignText`: título 128 % en negrita con aire debajo
  (line-height 150 %), instrucción 90 % y atenuada (alpha B3).
- **M0 «Choose your vehicle»:** la barra es solo «Cambiar / Confirmar», centrada bajo «RideSafe»
  (`UIComposition.ConfirmationButtonsOnly`, top 530). Las tarjetas se abren a los lados de la
  puerta (centros −30 y 1032, `VehicleCardCentres`) y la vitrina baja a escala 0.5
  (`Module00ShowroomSetup.DisplayScale`, reconstruida con `Build`): con 0.6 la e-bike de lado
  todavía tocaba la «R».
- **[sustituido]** **Audio generado (14):** las 3 locuciones nuevas ES+EN, 4 en inglés con texto corregido
  (`Item_Bell`, `Point_Electrics`, `Point_Steering`, `Point_Wheels`) y los 2 EPP del artista que no
  tenían voz (`Item_HelmetCracked`, `Item_VestGrey`). `DryRunMissing` queda en 0.

### 2026-11-06 (tarde) — prueba de la PO: vehículo y paneles finales

- **Luces como las llantas:** `visibility` usa el mismo giro que `wheels` en los dos vehículos
  (e-bike 0, patineta −90). Por detrás no se veía la luz delantera, y se revisan las dos.
- **Piezas de la patineta:** el FBX de `826c9a2` trae `luz_freontal` (con esa errata) y
  `direccional_de` / `direccional_iz`. **Decisión mía a confirmar con la PO:** luces =
  `luz_freontal`; eléctrico y controles = las dos direccionales, porque no hay pantalla, batería
  ni luz trasera como pieza. Se cambia en `VehicleProfiles` y en `SO_VehicleProfile_Escooter`.
- **Revisión del vehículo sin puntaje:** `ReportPresenter.BuildInspectionEntries` lista todos los
  puntos, ✓ «Revisado» y X «No revisado» (`ComparisonEntry.StateKey`). Decir «No» y no señalarlo es
  lo mismo. La nota sigue por dentro (`SelectionScore`) para decidir si se repite. Se borró
  `SectionScoreNote`, sus tests y los términos `M1/Section_*`.
- **Repetir el vehículo (cambio de regla):** el 2026-11-04 reprobar volvía al inicio de los EPP en
  las dos secciones («repetir la selección completa», documento del equipo). La PO da por hecho que
  el vehículo vuelve a su propia sección, así que ahora es así (`RestartVehicleSection`); los EPP
  reprobados siguen volviendo al inicio. Corte igual: 2 omisiones o más (e-bike: 3 de 5 o menos;
  patineta: 4 de 6 o menos). Si reprueba no se pregunta «¿qué decides?»: tras el video vuelve.
- **Resumen final:** sin «Puntuación final», «N / 100» ni Gear/Vehicle; título `M1/Summary_Title`
  («Resumen · rango») para no confundirse con «Mi Elección»; al pie, si sigue o repite en palabras
  (`M1/FinalScore_MustRepeat` ya no nombra el 70). La nota sigue decidiendo Módulo 2 y el rango.
- **Botones finales fuera de la vista:** con el panel a 1.3× y la caja de la nota, quedaban debajo
  del encuadre. Ahora la lista del resumen topa en 220 (`SetSingleList(…, maxListHeight)`) y los
  botones también van a 1.3× (`FinalButtonsAtPanelScale`). Medido con 14 filas en la cámara de
  escritorio (FOV 60): entre 12 % y 19 % de la altura de la vista.
- **Por qué no daba 100:** no era un error de cálculo. Vehicle 80 = 4 de 5 puntos; Gear 95 cuadra con
  faltar solo la ropa ceñida (peso 5). Con todo bien da 100.
- **Pruebas:** nuevas en `ReportPresenterTests`, `VehiclePartsTests` y `Module01DirectorTests`;
  ajustado `Module01SliceTests.AssertReportLayout`. **Sin correr: las corre la PO.**

### 2026-11-06 (noche) — podio girado y botones finales

- **Podio:** `Module01Podium.PodiumYaw = -80` (PO, con captura). Es la rotación **local**: el pedestal
  cuelga de la cámara, así que el podio enseña la misma cara en todas las paradas. Su captura era
  de una prueba en Play con el objeto movido de sitio, así que no aclara el marco: si en el visor no
  coincide, se ajusta ese número.
- **Botones finales:** «Repetir» a la izquierda y «Continuar» a la derecha, como los demás pares del
  módulo. Más pequeños: 170 y 226 × 42, letra 15, a la escala 1.3 de su panel
  (`Module01SceneComposition.PlaceFinalButtons`; antes 280 y 300 × 48).

### 2026-11-06 — el podio del artista bajo los EPP

- **Qué es:** `Models/CITY/MODELADOS 3d/podium.fbx` (commits `f30feb7` y `4287a11`): un disco de
  40,6 × 40 cm y 4 de alto, pivote al centro, material `podium_Mat` (URP Lit, emisión ×6). **No
  hay prefab ni luces reales:** su «iluminación» es esa emisión.
- **Escena v5:** `InspectorPedestal` deja de ser el cilindro primitivo de 26 cm y es un grupo con
  la instancia del FBX a tamaño real (`Podium`) y `Surface`, su cara de arriba. Lo hace
  `Module01/Scene/Editor/Module01Podium` (menú «Poner el podio del artista bajo los EPP»), llamado
  también desde `Module01SceneComposition.Compose`. Idempotente.
- **Los EPP se apoyan:** `ItemInspector._surface` baja lo presentado hasta que su punto más bajo
  toca el podio. Antes se centraban en el stage y lo plano flotaba. El giro va sobre el eje del
  podio (`_stage.up`), porque la presentación cuelga de la cámara y con el eje del mundo el objeto
  atravesaba el disco al mirar hacia abajo. Se mide con `Renderer.bounds`: una pieza girada en su
  malla puede quedar a poca distancia del disco.
- **El popup no se movió:** el disco más ancho adelanta su borde hacia la cámara, y bajar el popup
  15 dejaba sus botones en el límite de la vista. El podio sube 1,8 cm (centro en −.2123) para que
  ese borde se proyecte donde el del cilindro. Trampa: `LowestRim` del slice test proyectaba el
  cilindro primitivo; ahora usa las medidas de la malla.
- **Pruebas:** `ItemInspectorTests` (apoyo y eje de giro) y
  `FocusDomeSceneTests.ThePedestal_IsTheArtistsPodium_AndItemsRestOnItsTop`. El diff de la escena
  trae además ruido de layout de las tarjetas de muestra (overrides de RectTransform), inofensivo.

### 2026-11-04 — tarjetas de EPP en «Revisa tus elecciones» y «Evaluación de tus elecciones»

Spec: `Docs/superpowers/specs/2026-11-04-epp-card-grid-design.md`. Pedido de la PO con dos capturas
de referencia; solo cambia la presentación, el flujo y la nota se quedan.

- **Decisiones de la PO:** renders propios de los 3D (no las fotos de marca del xlsx: su «Guía
  visual» exige licencia); solo la sección de EPP (vehículo y final siguen en filas); Revisar sin
  icono; Evaluación con ✓ / – / X arriba a la derecha; «Puntaje: N» solo, sin «/ 100», sin bono
  ni veredicto (repetir al reprobar sigue igual, tras el video); solo el título; botones tal cual
  («Seguir eligiendo» / «Enviar elecciones», y «Ver explicación»). Títulos «Revisa tus elecciones»
  y «Evaluación de tus elecciones» (`M1/Evaluation_Title`, `M1/Score_Label` = «Puntaje: {0}»).
- **Runtime:** `UI/Runtime/ItemCard` (prefab `UI/Prefabs/PF_EppCard`: render, nombre a 2 líneas,
  icono; sin render, un marcador) y `CardGrid` (una tarjeta por entrada en un GridLayoutGroup de 3).
  `ComparisonView.SetCards` = modo tarjetas con píldora; `SetSingleList`/`SetContent` vuelven a
  filas. Las tarjetas comparten la ventana de scroll de las filas (se cambia `ScrollRect.content`).
  Revisar ya no tiene `ChecklistView`: `Module01Experience` llama al `CardGrid` del panel.
- **Datos:** ya estaban (los SO tienen id del xlsx, peso, grupo; cada EPP 3D apunta a su SO por
  `_itemId`). Faltaba `SafetyItemSO.Thumbnail`, que ahora rellena el fotógrafo.
- **Fotógrafo** (`RideSafe → Módulo 1 → Fotografiar EPP`, `Module01/Editor/EppThumbnailRenderer`):
  mismo orden que el pedestal (modelo de inspección → copia de la mesa de la v5 → prefab; la copia
  se extrajo a `Flow/VisibleMeshCopy`, que ahora usan los dos), `PreviewRenderUtility` con cámara
  ortográfica 3/4 desde el ancla de la parada y 35° de alto, dos pasadas para encuadrar y fondo
  transparente por doble toma negro/blanco. PNG 512 en `Module01/Art/Thumbnails/RS_M1_{ID}_{id}.png`
  (nomenclatura de la guía del xlsx). **Volver a correrlo cuando el arte cambie.** Trampa: una
  cámara propia en `NewPreviewScene` + `SubmitRenderRequest` salía negra en URP; `PreviewRenderUtility` sí.
- **Composición:** `UI/Editor/UICardGrid` (menú `RideSafe/UI/Tarjetas de EPP`), llamado por
  `UIComposition.ComposeModule01` después de `UIScrollList`. Idempotente.
- **Puente del editor:** nuevo `editgroups Ns.Clase1;Ns.Clase2` para correr solo esas clases.
- **Pruebas:** EditMode nuevas `CardGridTests` (7) y `ComparisonCardModeTests` (3); ajustadas
  `Module01PrefabLayoutTests`, `ScrollListSceneTests`, `ModuleUITests` (PlayMode) y
  `Module01SliceTests.AssertReportLayout` (EPP en tarjetas; el vehículo con su nota de sección del
  4-11, que el test aún no contemplaba). Corrido aquí: 44/45 de las clases tocadas; el rojo es
  `BrandMarkLayoutTests.Comfort_…` (título del M0 movido el 29-10, ya conocido).
- **Más grandes (PO, misma tarde, captura con marca roja):** Revisa, Evaluación (`Comparison`,
  que también es el reporte del vehículo y el final) y el video (`Explanation`) a **1.3×**, crecidos
  desde el centro del cuadro (`UIComposition.ReadingPanels` / `ScaleAboutCentre`, pivote 0.5 y
  posición (501, −278)). Los demás paneles del M1 siguen a 1. La v5 no tiene overrides en esas
  raíces. Test: `Module01PrefabLayoutTests.Los_paneles_de_lectura_son_mas_grandes_y_centrados`.
- **Módulo 0 (PO, misma tarde, dos capturas):** sin la palabra «Selected» en ninguna opción
  (`SelectableStyle._onCaption` vacío; la tarjeta coral, su doblez y el check ya lo dicen) y el
  nombre centrado en la tarjeta de idioma; en ubicación, nombre y bandera reparten el alto. Los
  vehículos solo con su nombre: «E-bike» / «E-scooter» (es: «Bicicleta eléctrica» / «Patineta
  eléctrica»), sin la línea de descripción, en tarjetas de una fila (48) con nombre y check
  centrados; `FitCardToContent` ya no cuenta un texto apagado. Confirmación: «E-scooter selected.»
  Tests: `VehicleLabelLayoutTests.VehicleCard_IsTheNameOnly` y `Options_NeverWriteSelected`.
- **Ajustes, bienvenida y títulos del M0 (PO, misma noche, capturas de una versión vieja):**
  «Ajusta tu comodidad» pasa a **«Ajustes» / «Settings»** y pierde la fila de postura (se queda
  en sentado; `UIComposition.WithoutPosture` sube las otras tres y acorta la caja, una vez). Las
  cuatro cajas de título del M0 tienen **un ancho estándar** (`StandardTitle`: el título más
  largo de los dos idiomas a 34 pt + el sitio del logo a cada lado; 28–34 pt si uno nuevo no
  cabe) y el texto va en la línea central (mismo margen a los dos lados; el logo cuelga a su
  izquierda): ya no cambia de tamaño con el idioma. Se fue el `HugText` de esos títulos; la caja
  de ajustes ya no se encoge al ancho del título (`ContentBox`). Bienvenida del M1: el cuerpo
  mide dos líneas (auto-size si un idioma pide más) y los botones van 22 debajo
  (`OrientationFitsItsBody`). El letrero de la parada ya estaba arreglado desde el 29-10 (su
  captura era anterior). Ojo: el título bilingüe de `Garaje_Test` no cabe en el ancho estándar;
  esa escena no está en el build. Tests: `BrandMarkLayoutTests` (Comfort reescrito, nuevo
  `Module0Titles_ShareOneWidth_TheTextCentred`) y `La_bienvenida_no_deja_hueco_entre_texto_y_botones`.
- **Pose del control en la pista (PO, con foto de producto):** acostado de perfil, aro a la
  derecha, mango hacia abajo a la izquierda, gatillo bajo el aro y solo el borde de la cara de
  botones a la vista. `TouchPlusPrefabBuilder.WritePoses` (menú «Recalcular posturas Touch Plus»):
  pose del gatillo y pose por defecto = vista `left ? side − 0.05·top : −side + 0.12·top`, arriba
  `top − 1.2·front`; el izquierdo se ve por el lado del grip, el derecho por el de fuera, y los dos
  apuntan igual en pantalla. Ojo: el aprendiz mira la vista por su +Z, así que su derecha es −X.
  Las demás poses (grip, botones) no cambian. Test: `Tutorial.Tests.TriggerPoseTests`.
- **Pendiente para la PO:** los nombres de I2 son las descripciones largas del xlsx («Casco
  certificado, íntegro, talla correcta y abrochado») y en tarjeta se cortan a dos líneas; la
  referencia usa nombres cortos. El pantalón ajustado (E05) sale casi blanco: es su textura.

### 2026-10-29 (noche) — iconos del reporte y jerarquía del popup

- **Iconos de estado (PO):** correcto = ✓ verde, incorrecto = X roja (omisión, peligro o
  deteriorado), no necesario = «–» amarillo. La X y el guion no existen en el atlas: los dibuja
  `UIStatusIcons.DrawGlyphs` con el estilo del ✓ (disco relleno, signo recortado, trazo 20 px).
  En las filas pasan de 28 a 34 (`UIElements.StatusIconSize`).
- **Popup del elemento:** el nombre (H1, 22) se encogía a ~17 en dos líneas para caber en 64 y
  quedaba igual que la pregunta. Caja del nombre a 84 (dos líneas a 22, mínimo 20) y la pregunta
  a 22 × 0,7 ≈ 15,4 en naranja (Coral `#FF6042`). Popup 244 → 256.
- **Todo centrado (PO, «todo unificado»):** títulos y subtítulos de «Revisa tus elecciones», de
  las barras «Mi preparación»/«Mi revisión» y de la decisión, centrados; los botones «Seguir
  eligiendo»/«Enviar elecciones» centrados en su caja (`UIComposition.CenterIn`). La decisión deja
  de ir a la izquierda (lo era desde el 21-10). Se quedan como están, a propósito: la barra de
  confirmación del vehículo (diseño original) y los controles del video.
- **Módulo 0 (PO, con captura):** el título de las cuatro pantallas sube encima de la puerta, en
  la pared (`UIComposition.TitleAboveDoor`, caja de −36 a 48; la puerta empieza en ~72) y sin
  subtítulo («no son relevantes»). Atrás/Continuar son iconos ‹ › (`NavIcon`, 88 × 56), copias
  blancas de `Icon_Back`/`Icon_Continue` del atlas en `UI/Icons` que `SelectableStyle._icon` pinta
  como el texto (navy, blanco sobre coral, gris deshabilitado). «Iniciar Módulo 1» conserva el
  texto. Idioma por defecto inglés: `Module01Experience` lo fija al arrancar e I2 ignora el idioma
  del sistema. Pasto y flores: los hace el artista.
- **Pantalla de ubicación (PO, con captura):** título «Elige tu ubicación / Choose your location»;
  las tarjetas se llaman «EE. UU.» y «Latinoamérica» (ids `florida`/`bogota` intactos) y llevan una
  insignia circular con bandera en lugar de la frase del paquete de normas
  (`UIComposition.LocationFlags`, `UI/Icons/Flag_USA.png` y `Flag_LatAm.png`). Banderas de
  flagcdn.com (Wikimedia, dominio público) compuestas a mano: EE. UU. con el cantón a la vista;
  Latinoamérica, collage de las 12 de Sudamérica con Colombia al centro. La referencia de la PO era
  una imagen de Shutterstock con marca de agua: no se usó.
- **Peso visual de las cajas (PO: «deja mucho espacio en las casillas… no tiene buena distribución
  de pesos»):** el logo iba pegado al borde izquierdo y el título centrado reservaba el mismo
  margen a la derecha: izquierda cargada, derecha vacía. Ahora todo título centrado lleva el logo
  **en línea**, a 10 de su primera letra (`TitleMark.ConfigureInline`, `UIBrand.PlaceInline`), y
  logo + título se centran como un bloque. El cartel de la parada y las cajas de título del M0 se
  ajustan a su texto (`UI/Runtime/HugText`): el cartel pasa de 640 a ~568 con 34 a cada lado y la
  sangría solo en el encabezado (`<line-indent>`); «Elige tu idioma» pasa de 549 a 359. Medido en
  el editor simulando el runtime, ES y EN. Trampa: HugText tiene que volver a maquetar el texto a su
  ancho final, o el logo lee las líneas del ancho máximo y cae encima del título.
- **Notas al pie y pantalla final (PO, con capturas):** fuera «Al confirmar se evaluará esta
  sección» de «Revisa tus elecciones» (los botones suben 72 a su sitio y la caja encoge lo mismo) y
  la nota «Los elementos opcionales no penalizan…» bajo la lista de «Mi Elección». Sin nota, su caja
  se apaga (`ComparisonView.ShowNote`). En el reporte final esa caja **es la puntuación**
  (`Module01Experience.ScoreNote`: título, «31 / 100» grande, Equipo · Vehículo, veredicto y, si
  falló el «¿circular?», «Revisa tu decisión antes de circular»); el panel aparte `FinalScore`, que
  se montaba sobre la lista, ya no se enseña. El título final pierde el «· 31 %» (lo dice la nota).
  Los botones finales siguen a la caja (`Comparison/Frame`), así que bajan con la puntuación.

### 2026-10-29 (tarde) — las paradas siguen el reparto del artista en v5

- **Síntoma (PO):** «no todos los elementos son clickeables» tras los commits «luces» y «epps» del
  artista, que **editó v5 directamente** y repartió los EPP por las mesas. Una parada solo deja
  pulsar lo de su lista (`ZoneRunner` busca `module01.{parada}.{elemento}`), y 33 elementos
  estaban en otro mueble. Además duplicó objetos que ya llevaban entidad: con el mismo id, el
  registro rechaza la copia (`DUPLICATE EntityId`).
- **Arreglo:** `Module01Library.Stops` = la mesa donde está cada elemento hoy. El mostrador suma
  `cabinet` (la esquina derecha, x 1,35..4,57) en `Module01Stations`. Ancla del mostrador centrada
  en sus elementos a (0,46; −1,45): la automática quedaba a 5 m por encajar los 8 m del mueble.
- **Variantes del artista (decisión PO):** P31 casco certificado agrietado = peligro 30 como H02
  (`helmet_integrity`); P32 chaleco gris = neutro; P33–P36 copias idénticas (guantes ×2, zapatos,
  chaleco) = neutras, con el nombre y la voz del original (`Entry.SameNameAs`) y explicación propia
  (`Entry.RiskKey`). 63 elementos.
- **Ya no se cumple** «un esencial por parada»: entrada, centro y herramientas no tienen; el fondo
  tiene las dos luces y el mostrador casco, calzado y pantalón. `Module01DataTests` lo va a marcar.
- **Dos bugs del montador corregidos:** (1) lo instanciado bajo `Module01_Spawned` que cambiaba de
  parada se borraba y se recreaba en un sitio por defecto (perdió la pose de H07):
  `CambiarDeParadaSinBorrar` cambia el id en su sitio. (2) Con dos piezas del mismo nombre, una
  dentro de la otra (las Crocs), la semilla podía ser la de dentro y el par quedaba al revés:
  `Semilla` prefiere la de más fuera. `TagArt` ya no recoge por FBX lo que lleva la entidad de
  otro elemento (`EsDeOtroElemento`), que es lo que mantiene separadas las variantes.
- **No correr** «Colocar los EPP como en la escena de arte»: trae la pose de `Garage.unity` y
  pisaría el reparto que el artista hizo en v5. Tampoco «Colocar los signos y el punto de vista»
  sin mirar: recoloca EPP.
- Pendiente: locución de P31/P32 y de las explicaciones de P31–P36 (ElevenLabs).
  P22, P13 y H01 siguen apagados en la escena desde antes (commit fcb9843) y están en su parada.

### 2026-10-29 — luces de la v5 rehorneadas y qué no se sube

- **Luces:** el horneado de la v5 que trajo `dev` venía de 6000.5.4f1 y en 6000.4.9f1 la escena
  salía mal. Rehorneado en local con el Progressive **CPU** (el de GPU ya había colgado el
  portátil): 5 lightmaps y 3 sondas de reflexión en `Scene/RideSafe_Garaje_v5/`. **No se suben.**
- **Al hacer commit desde 6000.4.9f1, quedan fuera:** `Scene/RideSafe_Garaje_v5/` (horneado),
  `UI/Fonts/*.asset` (atlas dinámicos), `ProjectSettings/*` y `Packages/packages-lock.json`
  (bajan los paquetes a 6000.4: collections 6.4, render-pipelines 17.4…),
  `XR/Settings/OpenXRPackageSettings.asset` (solo reordena ids) y `Assets/_Recovery/`
  (copias de un cierre inesperado, se pueden borrar).

### 2026-10-28 (noche, 5) — franja de «Mi preparación» y video sin filtro azul

- **La franja que resalta una fila no casaba con su texto** (PO, con captura). Las filas medían
  40 fijos y el sprite `Checklist_Row_Selected`, troceado a 3, deja 16/3 transparentes arriba y
  abajo: la franja visible medía ~29 y un nombre en dos líneas llenaba los 40 y rozaba la fila
  vecina. Ahora cada fila mide lo que su nombre (`ChecklistRowFit`): la etiqueta va dentro de la
  franja con 4 de aire, la letra se queda en 17 (sin autoajuste) y las de una línea siguen en 40.
  - **Trampa:** el ajuste no puede vivir en `ChecklistView`. «Mi preparación» saca su
    `ChecklistPanel` a la barra que sigue a la cabeza y deja la vista **inactiva**, así que su
    `LateUpdate` nunca corre. Va en un componente de cada fila.
  - Tests: `ChecklistRowFitTests` (EditMode) y en el slice `AssertRowsHoldTheirText`, que exige
    filas a la vista para no dar un falso verde (la primera versión miraba bajo la vista apagada,
    no encontraba filas y pasaba sin medir nada). Captura en `Docs/verification/module01/checklist.png`.
- **Video con filtro azul:** el `RawImage` de `VideoSurface` sale del builder pintado de azul
  marino (relleno sin video) y un RawImage multiplica su textura por ese color: cada fotograma
  salía azul y oscuro. `ExplanationView.ShowVideo` pone la textura y el color en blanco;
  `Module01Experience` la usa. Test `VideoSurfaceColorTests`; capturas `video-epp.png` y
  `video-vehiculo.png`.

### 2026-10-28 (noche, 4) — locución que faltaba

- **52 audios con ElevenLabs** (26 por idioma, Daniela en español y Alice en inglés): los 24
  elementos sin voz, `Point_Deck` y `Item_ClothingLoose`, que decía el nombre viejo. Nuevo modo
  `M1ItemAudioBatch.RunMissing` (solo lo que falta o cambió) y `DryRunMissing` (la lista, sin
  llamar al servicio). Comprobado: la pasada en seco queda en 0 y la importación es igual a la
  de los audios anteriores. EditMode del M1 434/434.
- **Error mío corregido:** creí que `Item_HelmetOk` decía un nombre viejo comparando contra el
  CSV de Docs; el juego usa el nombre largo del asset de I2 y el audio coincide (§9).

### 2026-10-28 (noche, 3) — pruebas completas en el editor abierto

- **GUID duplicado de la bolsa:** `MODELADOS 3d/bolsa.fbx` y `Materials/bolsa.fbx` (idénticos)
  llegaron en 6f7285c con el mismo GUID. Unity les dio GUID nuevos a los dos y Garage.unity, que
  ya trae la bolsa del artista (c71f243, en el suelo delante de la mesa de la entrada), no abría:
  33 tests de escena caían. `MODELADOS 3d/bolsa.fbx.meta` recupera `d1c08750…`; la de
  `Materials/` se queda con su GUID nuevo. **Hay que commitear las dos .meta.**
- **H09 (bolsa):** ya no la crea el código; es la del artista, y su parada es la mesa de la entrada.
- **Piezas espejadas (escala −1, el zapato izquierdo):** su caja va en un hijo `clic` que deshace
  el espejo; con escala negativa PhysX avisaba en consola al cargar la escena.
- **Cartel de la parada** (`StationInstruction`) a x = −230: «Mi preparación» arriba a la derecha
  le tapaba el extremo derecho (`AssertHudDoesNotOverlap`).
- **Tests:** `Module01LibraryTests` cuenta aparte los peligros de la hoja (H, 12 / 255) y los
  evidentes (P24–P30), con sus grupos compartidos. `ClickWorld` baja la mirada a lo que está en el
  suelo y vuelve a mirar al frente después de pulsar.
- **Resultado:** todo en verde. EditMode 703/703 (1 inconclusivo); PlayMode 24/24 con las
  cuatro suites juntas (M0, Tutorial, UI, M1).
- **Bug real del juego — idioma:** `I2LocalizationProvider.LanguageChanged` reenviaba con
  `value.Invoke` y el `remove` creaba otro delegado, así que nadie se desuscribía nunca: cada
  `Module01Text` de una escena cerrada seguía en I2 y el siguiente LocalizeAll lanzaba
  `MissingReferenceException` (y se acumulaban). Ahora guarda el callback de cada oyente y quita
  ese mismo. Test `LanguageSubscriptionTests` (rojo antes del arreglo, verde después).
- **Tests viejos puestos al día (no eran fallos del juego):**
  - `ModuleUITests.Comparison_IsOneListInOneColumn` sustituye al de dos columnas de 4: «Mi
    Elección» es una sola columna desde el 12-10 y el flujo real usa `SetSingleList`. El glifo
    de «no apto» se mira por forma (`*_Retry`): los iconos son los blancos `StatusMono_`.
  - `Icon_Replay_Round.png` (decisión PO 26-10) entra en las texturas permitidas.
  - `ModuleUITests` fija inglés en su SetUp: el slice de M1 deja I2 en español y, corridos
    después, «Off» salía «No».
  - `GarageTutorialSliceTests` (de 29-09): las tarjetas de idioma no llevan anillo, porque
    tienen sus propios estados (`TargetHighlightRule`, 11-10); el recordatorio es el mando a los
    5 s. El aviso de URP por `stereoTargetEye` sale de `Autohand.HandCanvasPointer` y se filtra.

### 2026-10-28 (noche, 2) — clic por la forma, gafas dañadas = material, P06 de vuelta

- **El clic va por la forma** (`Module01SceneEntities.FitClickShapes`, al final de
  `Module01EppLayout.LayoutOpenScene`).
  - **Por qué:** con una sola caja por EPP, el candado suelto no se podía pulsar (0 %, quedaba
    dentro de la caja del candado de cable) y once elementos más tenían menos del 70 %
    alcanzable desde su parada.
  - **Cómo:** las piezas con escala uniforme llevan un `MeshCollider` no convexo con la malla
    del FBX. Las piezas con escala no uniforme llevan una caja propia, porque las mallas no son
    legibles y PhysX no las cocina en el build. Los pequeños (≤ 16 cm) que no tocan a nadie
    conservan su caja.
  - **Collider de la entidad:** el objeto que la lleva conserva siempre uno propio; si su malla
    va en hijos, es la caja de la pieza mayor.
  - **Resultado:** todo ≥ 61 %.
  - El test `Desde_su_parada_el_rayo_llega_a_cada_elemento` ahora mide sobre vértices de la
    superficie (≥ 50 %), no sobre puntos de la caja.
- **H07 gafas dañadas:** son las gafas de seguridad de O07 con el material rayado (el artista
  confirmó que «es un material»).
  - `Module01DamagedGlasses` crea en `Module01/Art/GafasDanadas/` la variante de prefab, el
    material, la textura de grietas y una copia de la malla con UV de caja (el FBX no trae UV).
  - Solo crea lo que falta.
  - Las coloca el código en la mesa de entrada.
- **P06 gafas deportivas** (`gafas_deportivas.fbx`) vuelve como neutral. PO: lo que es de otro
  uso y no está dañado (gafas de construcción, snorkel, deportivas) ni suma ni resta.
- **Soporte de celular → mesa de entrada** (`Moves`): en la del centro lo tapaban los AirPods y
  el candado, y no quedaba hueco. La PO autorizó repartir en otra mesa.

### 2026-10-28 (noche) — sin «!», poncho y casco retro movidos por nosotros

- **Ya no queda ningún «!»** (60 elementos, 60 con modelo). Los tres que faltaban sí tenían
  modelo con otro nombre:
  - H07 gafas dañadas → `EPPS ESCENCIALES/gafas_deportivas.fbx`. Es una deducción: las gafas
    deportivas de P06 desaparecen como elemento propio.
  - H01 correa cortada → `Models/df_g_helmet_01.fbx`, un casco retro sin barboquejo. Es el más
    parecido hasta que el artista haga uno con la correa cortada.
  - H09 bolsa → `MODELADOS 3d/bolsa.fbx`. El artista nunca la colocó en Garage; la pone
    `PlaceLoose` en el mostrador de ropa (hay otra copia idéntica en `Materials/`, sin usar).
- **`Module01ArtEpp.Moves`**: lista de lo que movemos nosotros sobre la pose del artista. Se aplica
  después de copiar y antes de etiquetar.
  - El poncho va al suelo, en la esquina entre la mesa del fondo y el mostrador
    (3.55, 0.04, −3.64), para que deje de tapar los elementos de la mesa del fondo.
  - `df_g_helmet_01` va al mostrador de ropa (`cabinetmid 1`), en un hueco libre junto a (0.75, −4.45).
  - El test de pose exacta deja fuera los movidos.
- Hecho en modo por lotes. Solo queda un aviso de oculto: el pantalón ajustado de table_entrance
  queda tras los pantalones de pie del artista.

### 2026-10-28 (tarde) — entregas «mas cosas», «falta un solo epp» y «listo» del artista

- **Modelos nuevos y a qué elemento van** (por nombre, carpeta y sitio en `Garage.unity`):
  `Crocs` (par, en el suelo delante de `mesa`) → H04, la referencia de la hoja es una Crocs; las
  `Slippers` de antes pasan a P30 «Chanclas de baño», peligro del mismo grupo. `guante
  voluminoso` (par) → H08. `sombrilla` → H10. `Cafe` → H11. `poncho h` (cuelga delante de
  `mesa nueva`) → H06. `gorra_` (estante sobre `mesa`) → H12. `audifonos ipod` → H13. `alforja`
  (suelo, delante de `otra mesa`) → O19. `herramienta` → O13 (la `Tool_Tajima` vuelve al banco).
  `soporte botella bici` rodea al `termo`: es pieza de O18 (`Entry.ExtraModels`). La gorra y el
  poncho están en `Models/CITY/Materials/` (`Module01Library.ArtMaterials`).
- **`bolsa.fbx` (H09) existe pero no está colocada en Garage:** sigue con «!». Quedan 3 «!»:
  correa cortada (H01), gafas dañadas (H07) y bolsa (H09).
- **Fuera la mesa de herramientas como parada:** el kit y la multiherramienta se fueron a la
  mesa del centro; en el banco solo quedan herramientas. `cartuchera_low` y `Tool_Tajima` dejan
  de ser EPP. Fuera `SO_Item_pouch`, `SO_Zone_workbench` y su ancla.
- **El contenedor `epps` de la copia anterior se borra siempre** al traer el arte: si un modelo
  deja de ser EPP, el contenedor ya no estaba «hecho solo de EPP» y se quedaba duplicado.
- **Hecho en modo por lotes** (RideSafe cerrado; el editor abierto era otro proyecto): Unity
  6000.4.9 con `-batchmode -executeMethod`, con un método temporal ya borrado.
- **Aviso del arte:** desde la mesa del fondo, el poncho tapa la luz delantera, el teléfono, las
  gafas de trabajo, la luz roja y los audífonos viejos. Hay que pedir al artista que lo mueva; el
  test `Desde_su_parada_el_rayo_llega_a_cada_elemento` lo marcará.

### 2026-10-28 — entrega «faltan 10» del artista, reglas de vehículo y gorra, Excel a Docs

- **Qué trajo el artista (`bf1dc80`, «faltan 10»):** cinco modelos en `EPPS ESCENCIALES`, todos
  sobre `otra mesa` en `Garage.unity`: `kit compacto` → O12 (sustituye a `cartuchera_low`),
  `soporte celular` → O14, `timbre bici` → O15, `termo` → O18, `diadema` → H03 (audífonos de
  diadema; sustituye a `audifonos`; **supuesto mío por la forma**, confirmar con el artista).
  Quedan 10 «!», como dice su commit. `cartuchera_low` y `audifonos` pasan a `DecorationModels`.
- **Gorra (H12, «Peligrosa condicional»):** `SafetyItemSO.SubstitutesFor = helmet_ok`. Elegida
  junto al casco va a la lista de opcionales del reporte: no resta y sale «No necesario».
- **Por vehículo (PO: solo los de la lista):** `SafetyItemSO.OnlyForVehicle`. Alforja y kit de
  pinchazos solo `ebike`; mochila solo `escooter` (la hoja: «e-scooter o bici sin
  portaequipajes», y la e-bike lleva alforja); timbre con los dos (ninguno trae timbre modelado).
  El director arma la vuelta con `ZoneSO.ForVehicle` y apaga en el garaje lo que no aplica, así
  recorrido, nota y reporte cuadran sin tocar nada más.
- **Excel y su zip movidos a `Docs/`** (estaban en `Assets/` e Unity los importaba).
- Tests nuevos `SheetRulesTests`; actualizados los de biblioteca y escena. No ejecutados (los
  corre la PO).
- **Tras su prueba: «todos los que ha hecho el artista son interactuables»** (PO). Lo que el
  Excel no evalúa pasa a ser **neutral** (peso 0, «No necesario», como N01) y los peligros
  evidentes restan (PO): bufanda, pañuelo, pantalón ancho (doblado y de pie) y tenis con cordones
  sueltos, −15 en un grupo `loose_clothing` (peso propuesto por mí); los audífonos viejos, −20 en
  `auditory_occlusion` como H03. Son `P03`–`P29`. Fuera `DecorationModels` y `RetiredItemIds`
  (quedaban vacías). Las botas rojas viven dentro del prefab de decoración: `TagArt` las encuentra
  por su malla. El casco viejo (`df_g_helmet_01`) no se ve desde ninguna parada y no se tocó.
- **Coderas que no se pulsaban:** el collider se calculaba con la caja del mundo de cada pieza;
  girada (rodilleras a 285°) salía mucho mayor y tapaba lo de detrás. Ahora usa la caja de la
  malla. Test de escena: desde su ancla el rayo llega a cada elemento.
- **«M1/Item_KneePads»:** faltaban los términos en el asset de I2. Están en `Module01UiTerms`
  con los de P03–P29, y un test exige el nombre de cada elemento en I2.
- **Panel «Mi preparación»:** arriba a la derecha (16° sobre los ojos, 28° a la derecha) y
  plegable: plegado muestra el título con «(n) ↓»; al pulsarlo se abre la lista
  (`ChecklistView.MakeCollapsible`).

### 2026-10-27 (madrugada, 2.ª vuelta) — una parada por mueble, de frente y centrada

- **Qué dijo la PO al probarlo:** las anclas «en ángulo» para ver toda una mesa del Excel
  repartida por el garaje no sirven: cada parada debe mostrar **un mueble centrado**, y tiene que
  haber parada donde están los pantalones. Había EPP que no se podían pulsar bien.
- **Decisión (PO):** una parada por mueble, cinco, en orden desde la puerta: mesa de la entrada
  (`mesa`), mesa del centro (`otra mesa`), mesa del fondo (`mesa nueva`), mostrador de la ropa
  (`cabinet (1)` + `cabinetmid 1`, el de los pantalones) y mesa de herramientas (`metal table`,
  propia). Las zonas del catálogo son ahora `Module01Library.Stops`; `Entry.Table` (la mesa del
  Excel) queda solo como trazabilidad. Títulos nuevos `M1/Stop_*` (I2 + CSV).
- **Qué va en cada parada:** lo del artista, por el mueble donde lo dejó (test de escena
  `Cada_EPP_del_artista_esta_en_el_mueble_de_su_parada`). Los «!»: ropa y accesorios al
  mostrador de la ropa, trayecto y bici a la de herramientas; la correa cortada y las gafas
  dañadas a la derecha para que cada parada tenga algo que no se debe llevar.
- **Ancla:** `StationLayout.TryFrontView` — de frente por el lado largo del mueble, centrada, a la
  distancia para que entre entero (FOV 91°, 10 % de aire), ≥1,90 m de cada EPP de la parada y sin
  caer dentro de la bici. Se fue `TryViewPointAmong` (el minimax con giro de cabeza) y los muebles
  de reserva; se borran las anclas y los `SO_Zone_*` de zonas que ya no existen.
- **Aviso que queda (arte):** en la mesa de la entrada el pantalón de pie (`Slim_fit_pants`) tapa
  casi entero el doblado (`Slim_fit_pants_doblado`). La mesa del centro se mira desde 2,9 m porque
  la mochila está en el suelo delante y tiene que quedar fuera de la burbuja.
- **Pruebas:** las corre la PO (pidió no correrlas aquí). Tests actualizados, no ejecutados.
- **Tras su prueba («la mayoría no se pueden seleccionar»):** en la mesa del fondo y el
  mostrador de la ropa casi todo lo que se ve es **decorado** del artista que el Excel no evalúa
  (su decisión anterior): coderas, rodilleras, chaleco/gafas/candado viejos, guantes rojos y
  azules, mascada, tapabocas, tenis, pantalones, la caja de herramientas… El fallo real era mío:
  `cabinet (1)` trae el armario alto del rincón en la misma malla y los «!» flotaban delante de
  sus puertas. `Surface` tiene ahora tramo útil (`usableFrom` −2,89, medido en la malla) y el
  mostrador solo admite 2 signos: manoplas y bebida pasan a la mesa de herramientas.
- **Coderas y rodilleras seleccionables (PO):** «Recomendada condicional» = bono. La hoja no las
  tiene: `P01 elbow_pads` y `P02 knee_pads` (prefijo P = añadido por la PO), +2 como los guantes
  (supuesto mío, a confirmar), Mesa 1 por trazabilidad, parada «Mesa del fondo» (donde las dejó
  el artista, por pares). Salen de `RetiredItemIds` y de `DecorationModels`. Términos I2 ya
  existían.
- **Comparación con el Excel nuevo (`Assets/RideSafe_VR_..._2026-10-19.xlsx`, 27-10 23:38):**
  coinciden los 31 elementos + N01, pesos, mesas, grupos y topes. El Excel se contradice: la
  pestaña «Biblioteca» renumera los recomendados O01–O14 seguidos y «Sistema de puntuación»
  conserva O01, O02, O04, O07… (los nuestros). Reglas de la hoja sin implementar: H12 (gorra)
  solo es peligro si se elige en lugar del casco; aplicabilidad de los bonos por escenario y
  vehículo (alforja solo e-bike con portaequipajes, timbre si el vehículo no tiene, mochila
  scooter o bici sin portaequipajes…).

### 2026-10-27 (madrugada) — los EPP de v5 exactamente como en `Garage.unity`

- **Qué se pidió (PO):** todos los EPP de la escena del artista, con su posición, tamaño,
  proporciones y distancias, iguales en v5; sin tocar `Garage.unity`. Ya se había pedido antes.
- **Decisiones de la PO:** posición exacta y punto de vista recalculado por mesa (se gira la
  cabeza: las mesas del Excel quedan repartidas por el garaje); lo que la hoja no evalúa viene
  **de decorado**, en su sitio, sin clic (gafas, candado, chaleco y casco viejos, gafas
  deportivas, snorkel, tenis, guaya dañada, linterna, coderas, rodilleras, bufanda, pantalones…).
- **Herramienta nueva:** `RideSafe → Módulo 1 → Colocar los EPP como en la escena de arte`
  (`Module01ArtEpp`). Abre Garage aditiva, le **saca** los EPP (raíz `epps` + sueltos de
  esenciales, de la hoja o de `Module01Library.DecorationModels`) y la cierra sin guardar; quita
  la copia anterior de v5 (lo que está hecho solo de modelos de EPP); devuelve a su sitio el
  mobiliario que el despeje de pasillo había movido (gazón, regla, medidor) y el arte viejo apagado
  (botas, casco). Repetible. Pide que Garage esté cerrada.
- **El clic va sobre el objeto del artista**, reconocido por su FBX (no por nombre).
  Varias piezas del mismo modelo (4 zapatos, 2 guantes, 2 chanclas) son un elemento: cuelgan de
  la primera. Fuera `SceneObject`, `RetiredSceneObjects`, `Superseded`, los pares y el reparto
  en fila (`StationLayout.Arrange/ViewPoint/OnFloor…`): código muerto con esto.
- **Los EPP del artista se iluminan con sondas** (sin `ContributeGI`): su horneado no viaja.
- **Mesas:** el ancla se elige con `StationLayout.TryViewPointAmong` mirando **solo** lo del
  artista: primero que nada quede tapado (rayos a 6 puntos de cada objeto, holgura 1 cm, cuentan
  los colliders), luego que el más lejano quede lo más cerca posible, a ≥1,90 m de todo
  (burbuja de foco). Los «!» buscan después un hueco **a la vista de su ancla que no tape nada
  desde ninguna ancla**: en su mueble, y si no en los de reserva (`cabinet`, `metal table`).
  `Station` pasa a tener lista de muebles (control: `otra mesa` y `mesa`).
- **Tests que cambiaron de contrato:** `TutorialHaloReachTests` exige alcance (≤5,5 m), ya no
  «a la vista sin girar»; el PlayMode gira la cámara hacia el EPP antes de pulsar y pulsa un punto
  que se vea; el test del pedestal mide el canto del disco y no su caja.
- **Modo PC:** la cámara de escritorio no gira con el ratón. En VR se gira la cabeza; en el demo
  de PC los EPP fuera del encuadre no se alcanzan. Pendiente de decidir con la PO.
- **Verificado:** EditMode M0+M1+TutorialHelp 512/512 (los 13 de GarajeTest pasan con Garage
  rehorneado en local); PlayMode M1 6/6; capturas en `Docs/verification/module01/estacion-*.png`.
- **Rehorneado local de Garage** (6000.4.9, por CPU; por GPU reinició el portátil): solo para
  verla aquí, **no se sube** (`scenas/Garage/`).

### 2026-10-27 (noche) — reporte final, fuera la patineta vieja, video por vehículo y Hierarchy ordenado

Sin commit. Pedido de la PO tras revisar las fases 1 y 2.

- **Reporte final.** La caja de la nota crece con su texto (`ComparisonView.FitNoteBox`), nunca por
  debajo de lo construido (`ColumnComposition.NoteHeight`): sin casco la nota pedía tres líneas en una
  caja de dos. Y la comprobación de PlayMode que cruza textos ya mide solo lo **visible** a través de
  una ventana con desplazamiento (`RectMask2D`): las filas fuera de la ventana de «Mi Elección» «se
  pisaban» con la nota sin verse. PlayMode del M1: **6/6**.
- **Fuera la patineta vieja de lo nuestro** (PO: «solo lo nuestro»). Código, tests, comentarios, v5 y
  `RideSafe_Garaje_Test` ya no la nombran; `Garaje_Test` usa `E_Scooter` (cambiada con un script de un
  solo uso que se borró). **El FBX `scooter.fbx` y la escena `Garage` del artista no se tocaron:** son
  suyos, y él decide.
- **Todo lo del vehículo en `VehicleProfiles`:** zonas con su giro, piezas, puntos de anclaje y
  **video**. `Module01VehicleStaging` solo lo aplica a la escena. Una zona mal escrita ya no deja un
  hueco silencioso: el generador avisa.
- **Un video de revisión por vehículo** (`VehicleProfileSO.ExplanationVideo`). La bici y la patineta
  se revisan parecido pero son vehículos distintos, cada una con el suyo; hasta que lleguen, los dos
  usan `VideoTest.mp4`. `Module01Experience` reproduce el del vehículo elegido.
- **`VehicleStage.Show(string)` eliminado:** solo se enciende un vehículo por su perfil, así que el
  escenario siempre sabe qué puntos revisa.
- **Hierarchy de v5 por función:** `--- ESCENARIO ---`, `--- ILUMINACION ---`, `--- JUGADOR ---`,
  `--- VEHICULOS ---`, `--- EPP ---` (con `Retirados (apagados)`), `--- UI ---`, `--- LOGICA ---`.
  Comando «RideSafe → Escena → Ordenar el Hierarchy por función» (`SceneHierarchyLayout`, idempotente;
  avisa de lo que no tenga carpeta). Las carpetas llevan `SceneFolder` y están en el origen.
  **Trampa:** para el código las carpetas no existen — quien busque un objeto «de la raíz» usa
  `SceneFolder.TopLevelObjects(scene)` o `SceneFolder.TopLevel(t)`, nunca `GetRootGameObjects()` +
  nombre ni `transform.root`. Ya lo usan `Module01WorldSwap` (que además re-archiva el mundo nuevo),
  `Module01VehicleModels`, `Module00ShowroomSetup`, `TutorialHelpSceneSetup`, `DemoMode`,
  `Module01PresentationBuilder` y `GestureHintView`. Ningún objeto de v5 usa `DontDestroyOnLoad`.
- **Specs borrados:** los de `Docs/superpowers/` se resumieron en el §12 y se borraron.
- **Unity:** 6000.5.4f1 es la versión del artista y del otro desarrollador; aquí se usa 6000.4.9f1
  por espacio. Los 13 fallos de `GarajeTestSceneContractTests` (el `LightingData` de `Garage` horneado
  en 6000.5) son **locales**: no hay que pedir nada al artista.
- **Números:** EditMode M0+M1+TutorialHelp 481 pasan (fallan solo los 13 locales). PlayMode M1 6/6.
  PlayMode UI 11/13: fallan `Comparison_ServesSafetyAndDiagnosticReviews` (el prefab de muestra trae 3
  filas, no 4) y el atlas de `PF_Module01_UI/Icon`, los dos del rediseño del 26-10. Los 2 de
  `GarageTutorialSliceTests` son de la escena vieja `RideSafe_Garaje`.
- **Pendiente de la PO:** mover a mano `mesa nueva` y `gazon_lp`, que tapan la estación de protección.

### 2026-10-27 (tarde) — fase 1: gafas de sol, mochila y candado nuevos

Sin commit. Modelos de `EPPS ESCENCIALES`, instanciados desde el FBX a un ancho declarado en
`Module01Library` (llegan a la escala del export: medían 1,62, 0,75 y 1,03 m de ancho):

- **O08 gafas de sol** → `gafas de sol.fbx`, 0,17 m. Las `gafas` viejas se apagan. O07 no cambia
  (PO: las `gafas_deportivas` no la reemplazan).
- **O09 mochila** → `mochila.fbx`, 0,32 m. Deja de ser «!»: quedan 13 elementos esperando 3D.
- **O11 candado** → el candado con textura que subió arte hoy (`1b19841`), 0,22 m como el viejo,
  que se apaga.
- `Module01SceneEntities` vuelve a crear lo que instanció cuando el catálogo cambia de modelo
  (`ReplaceOutdatedSpawned`): sin eso la mochila se quedaba con el signo.
- Comandos, en orden: «Rehacer el catálogo de EPP desde la biblioteca», «Etiquetar entidades»,
  «Repartir las estaciones de EPP». `mesa nueva` y `gazon_lp` tapan la estación de protección y
  el reparto no encuentra a dónde apartarlos: hay que moverlos a mano.

**Revisión final de la patineta** (revisor nuevo): tres arreglos con test que falló primero —
el catálogo de presentación solo tenía las zonas de la bici (la plataforma se calificaba pero no
salía en «Mi Elección»); «Usar modelos reales» devolvía `scooter.fbx`; `point_deck` quedaba
encendido colgando de la bici en el editor. EditMode 470 pasan (fallan los 13 de `GarajeTest`).

### 2026-10-27 — patineta nueva (`E_Scooter`) y su punto «Plataforma»

Sin commit (pendiente de revisión de la PO). Spec y plan (borrados el 2026-10-27) resumidos en §12, «2026-10-26».

- **Modelo:** `E_Scooter.fbx` (arte, `4537635`) reemplaza a `scooter.fbx` en v5, a ×1.4 —la escala
  del artista: 1,40 m de largo y 1,38 de alto, frente a la bici de 2,01—. El viejo se **borró** de
  la escena para que no entre en la build. Viene con el eje largo en **Z** y el morro en la Z alta.
- **Una sola lista de vehículos:** `VehicleProfiles.Definitions` (perfil, modelo, escala, zonas). La
  leen los comandos de datos, de escena, de cableado y de puesta en escena.
- **Plataforma, solo del scooter** (narrativa §4.8.2, decisión de la PO del 2026-10-26 sobre la de
  Charlie del §10): zona `deck` con `point_deck`. La bici no la recorre, y con la bici encendida
  `VehicleStage` apaga ese punto (`VehicleProfileSO.Inspects`).
- **Mapa de piezas:** dirección → `Manubrio`; frenos → `freno_iz` + `freno_de`; ruedas →
  `llanta_tracera` + `llanta_delantera`; plataforma → `cuerpo`. Luces y eléctrico siguen con «!»:
  no hay faro, y la pantalla es un material del `Manubrio`.
- **Giros:** cockpit 0°, wheels −90°, deck −135° (tres cuartos por detrás), visibility 180°.
- **Contorno de todas las submallas:** el `Manubrio` (y la `pantalla` de la bici) traen dos
  materiales y el contorno solo dibujaba el primero.
- **Mounts por el eje largo de la caja**, X o Z (`Module01VehicleStaging.MountPosition`).
- **Vitrina del M0:** la copia hereda la escala del modelo (×1.4 × 0,6).
- **PlayMode:** los dos tests del 26-10 (`47957d8`) no se habían corrido y fallaban por el test,
  no por el juego: el nombre del popup (autoajuste: `GetPreferredValues` de TMP mide al tamaño
  máximo) y las filas de «Mi Elección», que ahora viven en `LeftColumn/Viewport/Rows`. Corregidos.
- **Números:** EditMode M0+M1+TutorialHelp 457 pasan; fallan 13, los de `GarajeTestSceneContractTests`,
  porque el `LightingData` de `Garage` lo horneó arte con 6000.5. PlayMode: el patinete recorre sus
  cuatro zonas con contornos y califica la plataforma. Los tres recorridos caen después, en el
  **reporte final**: una fila de la lista se cruza con la nota, y sin casco la nota no cabe (54
  de 38). Viene del rediseño de «Mi Elección» del 26-10, no del patinete. **Pendiente.**

### 2026-10-26 — correcciones de Cindy tras recorrer el flujo entero

Salieron al ensayar el video del flujo completo en Modo PC. Sin commit (pendiente de su revisión).

- **Los «M1/…» en pantalla:** la importación de la hoja de `febeb75` borró 24 términos (reporte,
  leyendas, rangos, botones finales, `Decision_Hint`, `TutorialHelp/Select*`) y los títulos de las
  tres mesas y `M1/Remove_Question` nunca existieron. `Module01UiTerms` los repone —los borrados con
  el texto de `febeb75^`— y están en `Docs/Module1_I2.csv`. Siguen sin término los 22 `Item_*_Risk`
  de los EPP nuevos y los retirados (coderas, pantalones…). **`I2TermsTests`** lee el asset como texto
  y falla si una clave que se ve no tiene los dos idiomas.
- **Nombre del EPP en el popup:** dos líneas (540 de ancho, 40 de margen) en vez de una que encogía
  hasta tocar los bordes; el popup crece hacia abajo (232 → 274). `PopupNameLayoutTests`.
- **«Mi Elección» como tabla:** el estado en su columna de ancho fijo (150, alineada a la izquierda)
  y en todas las filas: «Correcto», «No necesario», «Incorrecto». El prefab tenía 5 palabras para 6
  estados y las amarillas salían en blanco (`Module01LayoutFixes.ApplyReportTable`).
- **La nota de Mi Elección pegada a la lista:** se medía la lista con las filas viejas aún dentro
  (`Destroy` espera al final del fotograma: hueco en el reporte del vehículo) y antes de encender el
  aviso de lista vacía (se le montaba encima). `ComparisonNoteFollowsListTests`.
- **Listas con scroll** («Revisa tus elecciones» y «Mi Elección», PO: «que mantenga las
  proporciones»): las filas van en un `Viewport` (RectMask2D, imagen transparente para arrastrar con
  el rayo —`AutoInputModule` envía drag—, ScrollRect vertical sin rebote, barra fina que solo sale si
  no cabe). La caja crece con las filas hasta un tope —`GrowWithContent` con `_scrolledRows`/
  `_maxExtra` (≈330 de ventana) en la revisión, `ComparisonView._maxListHeight` (300) en Mi
  Elección— y vuelve a la primera fila al cambiar la lista. Así los botones finales quedan a la
  vista; sustituye al «subir el panel» que se probó antes. Lo monta `UIScrollList`
  (`RideSafe → UI → Listas con scroll`, y `ComposeModule01` lo llama), que además revierte en la v5
  las sobrescrituras de RectTransform de las filas movidas. `ScrollListSceneTests`.
- **Halo del tutorial sobre los EPP:** `TargetScanner.MaxObjectDistance` 4 → 5,5 m. Las mesas del
  Excel dejaron EPP a 4,05–4,88 m de su estación y no recibían halo; desde fuera del garaje siguen a
  más de 7 m (`TutorialHaloReachTests`). Los EPP con «!» no tienen malla que delinear: los marca el signo.
- **Icono «Repetir» del video redibujado** (`UI/Icons/Icon_Replay_Round.png`, en el atlas): el del
  atlas tenía el aro de 9 px junto a las barras de 15 de la pausa y la flecha suelta.
- **Foco también en las mesas de EPP**, mismo radio: las mesas quedan a 2,60–3,37 m del punto de vista
  (`FocusDomeSceneTests`). Nota añadida al spec del 23-10.
- **`Module01SliceTests`** esperaba las zonas `load` y `visibility`, que ya no existen: no llegaba a la
  revisión. Ahora deriva la última zona de cada sección, toma un opcional (o un peligro, en la corrida
  sin casco) por mesa para que el reporte enseñe los tres estados, y comprueba la tabla, la nota y
  que los botones finales quepan en la vista. **Sin correr todavía** (necesita Unity al frente).
- **EditMode M1 331/331, TutorialHelp 72/72; el resto 265/267** (los 2 de `Garaje_Test`). La escena v5 guardó ~300 sobrescrituras de RectTransform conducidas por
  layout que antes estaban a 0; las recalcula el layout en runtime.

### 2026-10-23 — foco al revisar un punto del vehículo

- **Pedido de Cindy:** con un punto del vehículo abierto se oscurece todo, el vehículo incluido;
  quedan a plena luz el popup, el pedestal y su pieza. Al responder vuelve con fundido. En las mesas
  de EPP no se activa. Diseño resumido en §12, «2026-10-23».
- **Técnica: `FocusDome` (`UI/Runtime`)**, una esfera de Unity vista desde dentro que sigue a la
  cabeza.
  - **Material:** `M_FocusDome`, URP Unlit transparente, cara trasera, cola 2950 (antes de la
    interfaz).
  - **Por qué no `TheaterMode`:** solo funciona con la `UI Camera` superpuesta, que solo está en la
    cámara de PC.
  - **Por qué no desenfoque:** en Quest es caro y marea.
  - **Fundido:** del alpha a 0,88 en 0,45 s con *smoothstep*. Medido frame a frame: entra en 0,41 s
    y sale en 0,43 s, y se oculta solo al llegar a 0.
- **Radio 1,6 m, medido en la v5:**
  - El popup llega a 1,48 m; la e-bike vista desde atrás, a 1,70 m.
  - `FocusDomeSceneTests` lo vigila en las 6 zonas de los 2 vehículos.
  - Oscurece igual que el video: el fondo queda al 25–42 % de brillo, frente al 28–36 % del video.
- **Arreglo de paso en `ComposeTheaterVideo`** (de siyeydev): buscaba el panel `Explanation` con
  `Find`, que devolvía al azar el panel o su caja de texto homónima. En esta máquina caía la caja y
  la composición entera se detenía.
- **PlayMode M1:** 4 de 6 ya fallaban antes de este cambio, por el catálogo del Excel. El nombre del
  EPP no cabe en el popup (753 de ancho frente a 580) y `M1/Legend_Correct` sale sin traducir. Las
  comprobaciones del foco ya están en el recorrido y correrán cuando eso se arregle.
- **EditMode** 581/583 (los 2 de `Garaje_Test`).
- **Pendiente:**
  - Llevar el Módulo 1 a la cámara del visor; hoy cuelga de `Desktop Camera`. Hasta entonces el foco
    se valida en PC.

### 2026-10-21 (noche, 3) — partículas de la vitrina y «Estación anterior»

- **Partículas al volver a Vehículo.** Al soltar un vehículo, su plataforma dejaba de emitir pero
  seguía encendida. Salir de la pantalla apaga la vitrina y volver la enciende, así que toda
  plataforma usada alguna vez arrancaba de nuevo sus partículas: con patineta → e-bike, brillaban
  las dos.
  - `VehiclePreviewController` apaga la plataforma cuando sus partículas terminan, o en seguida si
    la vitrina está apagada.
  - `VehiclePanelPreviewBinding` vuelve a presentar el vehículo elegido al regresar a la pantalla.
- **«Estación anterior»** no hacía nada en la primera estación de cada sección: no se vuelve al M0
  desde la primera de los EPP, ni a los EPP ya enviados desde la primera del vehículo. Ahí ya no se
  muestra (`Module01Director.IsFirstZone`); en las demás vuelve.
- **Tests:**
  - Nuevos: controlador, binding y director.
  - El recorrido de PlayMode afirma dónde aparece «Estación anterior» y la pulsa con clic real en la
    segunda estación.
  - EditMode 525/527, PlayMode M1 6/6. Capturas del cliente rehechas.

### 2026-10-21 (noche, 2) — «Atrás» del módulo 0 no hacía nada

- **Causa:** `Module01Experience` cableaba el «Continuar» de cada pantalla del M0 en la v5 y ningún
  «Atrás». `ChoicePanel` lanzaba `onBack` y nadie lo escuchaba (solo `Module00TutorialBinding`, en
  `Garaje_Test`). Comodidad ni siquiera tenía el evento.
- **Ahora:**
  - Idioma → bienvenida.
  - Normas → Idioma.
  - Comodidad → Vehículo, con su botón `BackButton`.
  - Vehículo no lleva «Atrás»: tiene «Cambiar».
  - Al volver se conserva lo elegido.
- **Test:** el recorrido del M0 de PlayMode (`Module01SliceTests.Onboarding`) pulsa «Atrás» en las
  tres pantallas con clic real y vuelve a avanzar. Estaba en rojo antes del arreglo.
  - PlayMode M1 6/6; EditMode 520/522.

### 2026-10-21 (noche) — el «!» vuelve junto al contorno

- **Qué pidió Cindy:** probando la experiencia, encontrar con la vista todas las piezas delineadas
  costaba. El «!» vuelve en todos los puntos, también en los que tienen pieza.
  - Se pulsa el «!» o la pieza.
  - Revisado, el «!» se pone en verde y se queda visible, igual que el contorno.
- **Código:**
  - `VehicleStage.BindParts` ya no silencia el signo.
  - El signo va con su esfera sobre la pieza delineada; así cae sobre la pieza correcta en los dos
    vehículos, aunque estén en espejo.
  - Se probó dejarlo sobre su mount y no sirvió: en la bici el de ruedas caía bajo el checklist.
- **Mounts reajustados en la v5** (tabla de `Module01VehicleStaging`; recalculados con un script
  temporal, porque `CreateMounts` no mueve los existentes):
  - **Dirección y frenos:** dirección `w .50 → .15`, a un puño; freno `w .18 → .82`, junto a su
    maneta. En la cabina los tres signos se amontonaban en el centro del manubrio. Ahora quedan
    puño, pantalla y maneta.
  - **Ruedas:** `v .18 → .80`. El signo caía dentro de la rueda, naranja sobre los radios naranjas
    del contorno, y no se veía. Ahora queda encima del neumático.
- **Verificado en juego con la bici y la patineta:**
  - Se seleccionaron los 5 puntos de cada una.
  - El rayo de cámara llega sin bloqueos.
  - Los signos están separados y pasan de naranja a verde.
- **Tests:** EditMode 520/522 (los 2 de `Garaje_Test`) y PlayMode M1 6/6. Capturas del cliente rehechas.

### 2026-10-21 (tarde) — e-bike nueva con las piezas para revisar

- **Reemplazo en el mismo archivo:** `Models/CITY/MODELADOS 3d/ebike.fbx` se sobrescribió con el de
  `Docs/capturas/ebike.fbx`. Se conservó el `.meta`, así que se mantienen el GUID, los materiales
  (incluida la Pantalla) y las referencias.
  - Mismo tamaño y posición que el anterior.
  - Piezas: `marco` con `pedales`, `rueda_tracera`, `luz_tracera` y `tenedor`. Del tenedor cuelgan
    `freno_de`, `freno_iz`, `llanta_delantera`, `luz_delantera` y `pantalla`.
  - Ya no existen `manubrio` ni `rueda_trasera`.
- **Puntos de revisión → piezas** (Cindy confirmó la tabla):
  - Dirección → `tenedor`.
  - Frenos → `freno_de` + `freno_iz`.
  - Ruedas → `rueda_tracera` + `llanta_delantera`.
  - Luces → `luz_delantera` + `luz_tracera`.
  - Eléctrico → `pantalla`.
- **Varias piezas por punto** (Cindy: delinear las dos):
  - El perfil declara el punto una vez por pieza (`PartNamesFor`).
  - `InspectionHighlight.BindParts` pone un contorno y un área de clic por pieza.
  - La esfera del punto va a la primera pieza.
- **Pedestal:** muestra solo lo delineado, sin lo que cuelga de cada pieza (`ItemInspector.PresentParts`).
  Con varias piezas las pone una al lado de otra; a su distancia real, las luces y los frenos no se veían.
- **Vitrina del M0:** su copia de la e-bike no es instancia del modelo y apuntaba a mallas borradas. Se
  rehízo en su sitio con el menú nuevo `Rehacer las copias de la vitrina` (`RefreshDisplayCopies`).
- **Bug corregido:** `Module01VehicleWiring.RemoveStrayCopies` borraba la copia de la vitrina del M0
  («ebike (display)») al montar el vehículo del M1, y además fallaba recorriendo objetos ya borrados.
- **Otras escenas:**
  - `Garaje_Test` y `CITY/scenas/Garage.unity` se actualizan solas: no hay mallas perdidas ni hizo
    falta tocar sus archivos.
  - Se borró `_Recovery/0.unity`.
- **Verificado:**
  - EditMode 515/517 (los 2 de `Garaje_Test`) y PlayMode M1 6/6.
  - PlayMode UI 12/13 tras reiniciar el PC. Falla `Comparison_ServesSafetyAndDiagnosticReviews`,
    que es previo: espera «Mi Elección» en dos columnas.
  - Se seleccionaron los 5 puntos en juego: rayo de cámara sin bloqueos, popup, pedestal, verde y
    «Mi preparación». Capturas del cliente rehechas (JPG 9,6 MB).

### 2026-10-21 — isotipo junto a los títulos y módulo 0 reordenado como la pantalla de vehículo

- **«Elige tu vehículo» tiene caja** (pedido de Cindy: el texto se perdía con la pared del garaje).
  - La caja solo envuelve el título y el subtítulo (480 de ancho).
  - Los vehículos y las tarjetas siguen sin caja.
- **Módulo 0 con el título aparte** (Cindy eligió «título en su propia caja» para Idioma, Normas y
  Comodidad).
  - **Cajas de título:** las cuatro pantallas tienen `HeaderFrame` con el azul del cartel de estación
    del M1 (`Panel_Modal_Dark`), título blanco, subtítulo `#D5DEE8` e isotipo blanco. Un tinte azul
    claro sobre la caja clara no se leía como caja de título (Cindy).
  - **Idioma y Normas, como la pantalla de vehículo** (Cindy: «esa sí tiene una distribución acorde»).
    - Las tarjetas van sin caja detrás («los idiomas no tienen fondo»), a los lados del isotipo pintado
      en la puerta (centros 185 / 845, desde y 183). Apretadas bajo el título caían sobre sus barras.
    - La caja del título está a la altura de la de vehículo y mide lo que pide su texto: 480 en Idioma,
      700 en Normas.
    - Atrás va bajo la tarjeta izquierda y Continuar bajo la derecha, en la franja libre entre el
      isotipo y la palabra «RideSafe».
  - **Comodidad:** los ajustes conservan su caja propia (`Frame`), 16 debajo del título y del mismo ancho.
  - **Dos cajas en un panel:** `Enclose` ya no pasa al frente de la fila si delante solo tiene otras
    cajas. Antes las dos se habrían intercambiado en cada frame.
- **Decisión:** la pregunta va alineada a la izquierda junto al isotipo, como «Revisa tus elecciones».
  Tiene 68 de alto para sus dos líneas, y la pista va debajo, en el borde de las respuestas. Centrada,
  la segunda línea pisaba la pista.
- **Bienvenida del M1:** el isotipo se alinea con la línea «MÓDULO 1 · PREPARACIÓN», no con el título
  (`UIBrand.Place(..., alsoClear)` deja el título libre de él).
- **Tamaño del isotipo:** el mismo en todos los paneles, 4,5 cm de alto (22,5 unidades del kit).
- **Isotipo de RideSafe** (barras y punto, sin la palabra) arriba a la izquierda de cada panel, centrado
  en la primera línea del título.
  - **Versiones:** azul en las cajas claras, blanco en las azules (cartel de estación y títulos del M0).
    Están en `UI/Brand/` y entran al SpriteAtlas (55 sprites).
  - **Paneles con isotipo:** Idioma, Normas, Vehículo, Comodidad, bienvenida del M1, «Revisa tus
    elecciones», «Mi Elección», decisión y cartel de estación.
  - **Un solo logo a la vista:** la barra «Mi preparación» y el popup del elemento se abren junto al
    cartel, así que no lo llevan.
  - El logo entero de «Mi Elección» (54 px, la palabra ilegible) se quitó.
- **Cómo se coloca:**
  - `TitleMark` (runtime) busca la primera línea del título en cada frame, porque la traducción la mueve.
  - `UIBrand.Place` (editor) deja al título un margen para no pisarlo; un título centrado pierde lo
    mismo a la derecha y sigue centrado.
  - «¿Qué normas…?» y «Prepárate antes de rodar» se encogen a una línea (28–34 pt) en vez de partirse.
- Capturas del cliente rehechas con la versión final (28; JPG 9,9 MB). Tests: EditMode 504/506 (los 2 de
  `Garaje_Test`); PlayMode UI con los 3 fallos de siempre (esperan inglés y dos columnas), corrido antes
  de las cajas del M0.

### 2026-10-20 — semáforo en los iconos y módulo 0 separado de la puerta

- **Semáforo en los iconos, no en el fondo ni en el texto** (pedido de Cindy, colores de la hoja de
  puntuación del zip `RideSafe_VR_equipment_image_reference_library_2026-10-19`):
  - «Mi Elección» y la explicación: verde correcto, amarillo condicional/opcional, rojo omisión,
    peligro o deteriorado (`StatusGlyphs.Colors`, `UIComposition.StatusSemaphore`).
  - Decisión go/no-go: píldoras neutras y el icono de cada respuesta en verde, amarillo o rojo.
  - Los iconos del atlas son azul marino y un tinte multiplica (azul × verde = casi negro):
    `RideSafe → UI → Crear iconos de estado para el semáforo` genera copias blancas en
    `UI/StatusIcons`, con el detalle interior recortado. Entran al SpriteAtlas (53 sprites).
- **El inicio del aprendiz se aleja 1 m de la puerta** (z 9,3 → 10,3; `Module00ShowroomSetup.
  MoveLearnerStart`). La interfaz del M0 y la vitrina se colocan desde el aprendiz, así que van con
  él: entre los vehículos y la puerta quedan ~1,4 m. Las etiquetas de vehículo se separan
  (centros 200/830) y con ellas los vehículos. «Comenzar» se reajusta al hueco del logo de la puerta.
- El `XRPlayer` (modo VR) sigue colocado dentro del garaje (z 2,64): no es el inicio del M0.
- Capturas para el cliente rehechas en `Docs/capturas/2026-10-20_aprobacion-diseno(_jpg)`.
- Tests: EditMode 345/347 (los 2 de `Garaje_Test`).

**Correcciones de Cindy, misma noche:**
- **La patineta no se separaba:** `VehicleShowroom` apuntaba al `position` de la tarjeta, que el kit
  pivota arriba a la izquierda, así que cada vehículo caía bajo la esquina de su tarjeta. Ahora
  apunta a su centro visible (test `AUiCard_PlacesItsVehicleUnderItsCentre...`).
- **Botones Atrás / Continuar** de Idioma, Normas y Comodidad: 150×56 y 190×56 (Iniciar 220), a
  19 pt. Medían lo mismo que antes, pero junto a la caja compacta se veían perdidos.
- **La decisión vuelve a sus píldoras verde, ámbar y roja** con los iconos del atlas. El semáforo en
  el icono queda solo para las filas de «Mi Elección» y la explicación.
- **Orden del final del módulo 1:** «Mi Elección» del vehículo → su video → decisión → reporte
  final. La decisión se compara con el informe del vehículo guardado (`_vehicleReport`).

### 2026-10-16 (noche, 4) — correcciones de Cindy sobre la revisión de UI

Lo que no le gustó de la tanda anterior, ya cambiado (mismos menús, idempotentes):
- **Regla: los botones de Atrás / Continuar van FUERA de la caja**, sin fondo, alineados a sus
  bordes y con 16 de aire debajo. Idioma, Normas y Comodidad. Las tarjetas de Idioma y Normas
  se acercan al subtítulo y llevan el contenido centrado.
- **Vehículo vuelve a como estaba** (sin caja, barra abajo, etiquetas arriba, «SELECCIONADO»
  debajo de la tarjeta).
- **«Mi Elección»** como «Revisa tus elecciones»: título, lista en su caja, la nota debajo de la
  lista, y «Ver explicación» libre bajo el panel (`FollowBelow` a la caja). Los botones finales
  siguen a la caja.
- **Decisión go/no-go en vertical**: pregunta, pista (`M1/Decision_Hint`, nueva en I2) y las tres
  respuestas apiladas con su icono de estado.
- **«Continuar al Módulo 2» bloqueado**: píldora blanca sólida con texto atenuado. Los sprites
  `*_Disabled` del atlas son translúcidos y se perdían sobre el suelo.
- Sin la etiqueta «Reproduciendo» del video. Subtítulos 17° bajo la mirada (a 14 tocaban el panel
  de bienvenida del M1). Popup del EPP con 35 de aire bajo los botones. Frase del tutorial en dos
  líneas, con margen a los lados.
- Tests: EditMode 343/345 (los 2 de `Garaje_Test`), PlayMode M1 6/6.
- **Los «M1/...» que se veían en el editor:** 11 textos de la escena guardaban la clave de I2 como
  texto («M1/Yes», «M1/Decision_Question»...) y solo se traducían en Play. La composición de escena
  les escribe ahora su texto en español; la clave sigue en su `Module01Text`. En Play no había
  ninguno (comprobado con `TutorialHelpProbe.RawKeys` en cada pantalla del recorrido).
- **`trousers_fitted` en «Revisa tus elecciones»:** `SO_Module01PresentationCatalog` se generó antes
  de la estación de pantalones y no la tenía. La composición de escena lo resincroniza con el
  catálogo.

### 2026-10-16 (noche, 3) — revisión de las UIs: títulos dentro de la caja, tutorial y atlas

Trabajo de Cindy (con Claude), sin subir todavía. Recorrido completo en Play con capturas.

- **El tutorial salía encima del video.** `QuietDetector` solo contaba el video mientras
  `isPlaying`; al pausarlo (botón, foco perdido, menú del Quest) el contador de atasco seguía y a
  los 10 s aparecía la ayuda. Ahora un video pausado a mitad cuenta como video, y tras el video
  la ayuda espera a que la pantalla se asiente. Comprobado: pausado 25 s, sin ayuda.
- **Cada pantalla en una sola caja** (`Enclose`, `UI/Runtime`): un marco `Panel_Modal_Light`
  detrás de título, opciones y botones, con el mismo margen y que sigue a las listas que crecen.
  - M0: Idioma, Normas y Comodidad en su caja (el logo de la puerta queda detrás); en Vehículo la
    caja es solo la cabecera y la barra de confirmación se une a ella al elegir. Ya no tapa la
    bici: las etiquetas bajan junto a su vehículo. «SELECCIONADO» va dentro de la tarjeta.
  - «Mi Elección» en una caja con título azul sobre claro (la barra oscura era translúcida y se
    veía gris). Los botones finales, libres, sin recuadro (lo pidió Cindy).
  - Popup del EPP: el nombre es la cabecera del popup, que conserva su borde superior.
  - Cartel de estación con la zona en negrita y aire; go/no-go sin hueco abajo; botones finales
    centrados.
  - Pausa/repetir del video con los iconos del atlas; ninguna etiqueta de botón salta a dos
    líneas (se encoge antes); «Repetir instrucciones» e «Izquierda» caben.
- **Tutorial:** tarjeta a escala 1,3 y 65 cm (antes ocupaba un tercio de la vista y se cortaba
  abajo en PC), frase dentro de la tarjeta en Inter SemiBold, y el mando inclinado como se
  sostiene, con el gatillo de perfil. Las posturas se recalculan en sitio
  (`RideSafe → Tutorial → Recalcular posturas Touch Plus`).
- **Atlas:** `UI/RideSafe_UI.spriteatlasv2` empaqueta las dos hojas de 4096 (casi vacías) y el
  logo en 3 páginas de 2048 con mipmaps, ASTC 6x6 en Android y sin crunch. Las hojas quedan como
  fuente sin comprimir. `EditorSettings` pasa a *Sprite Atlas V2*.
- **Textos:** `M1/Orientation_Tag` y `M1/Video_Playing` en I2 (salían en inglés). Faltan en la
  hoja de Google. Los `!` usan Manrope a 82 en vez de AmmoText.
- **Cómo se aplica (todo idempotente, sin regenerar):** `RideSafe → UI → Componer paneles en
  sitio`, `RideSafe → Módulo 1 → Componer paneles de la escena`, `RideSafe → UI → Crear o
  actualizar el SpriteAtlas`, `RideSafe → Tutorial Help → Montar en RideSafe_Garaje_v5`. Los
  builders llaman a lo mismo, así que una regeneración no lo pierde.
- **Tests:** EditMode M0+M1+tutorial 343 de 345 (los 2 de `Garaje_Test`); PlayMode M1 6 de 6.
  UI PlayMode 10 de 13: los 3 que fallan ya fallaban con los prefabs de antes (comprobado
  restaurándolos): esperan dos columnas en «Mi Elección» y textos en inglés.

**Para retomar:**
1. Probar en Quest el tamaño y la postura del mando del tutorial.
2. El texto de detalle (13 px) se lee justo en VR: en captura a 1x se pierden letras finas. Subirlo
   a 14–15 es una decisión de la escala tipográfica.
3. Actualizar los 3 tests de UI PlayMode que se quedaron atrás.

### 2026-10-16 (noche, 2) — lo que salió en la prueba: el calzado y la rueda

Trabajo de Cindy (con Claude), sin subir todavía. Dos cosas vistas al probar el M1.

- **El calzado cerrado no aparecía en el pedestal** (estación «Ropa y calzado»).
  - Causa: `botas` estaba marcado *Static* y el static batching le cambia la malla por la
    combinada de la escena (§9).
  - Escena: se quitó solo *Batching Static* a `botas`, `df_g_helmet_01` y
    `jean_ajustado_doblado`; los otros dos no se fundían en el editor, pero podían hacerlo en el
    build. El horneado no cambia.
  - Código: `ItemInspector.CopyOf` devuelve null si la malla viene fundida, y el pedestal usa el
    prefab del catálogo.
  - Tutorial: el halo deja de colgar del objeto (§4), así que tampoco se copia.
- **En «Ruedas y estructura» no se sabía dónde tocar.** Brillaba toda la rueda y solo respondía
  una esfera invisible de 15 cm en el borde de la llanta.
  - `InspectionHighlight` le da al punto un área de clic con la caja de la pieza
    (`PartClickArea`), que solo responde si ese punto es el único por revisar y se apaga al
    resolverse.
  - En la cabina, con tres puntos a la vez, cada uno conserva su esfera: el área del manubrio
    enterraría los frenos.
- **Comprobado en Play:** el calzado aparece en el pedestal con su malla (`Ch20`), y cuatro
  rayos a la rueda (centro, arriba, delante, detrás) llegan a `point_wheels`.
- **Tests:** EditMode **479 de 481** (los 2 de siempre de `Garaje_Test`) y 1 inconcluso: el
  editor no funde mallas fuera de Play, así que el test del pedestal con malla fundida no se
  puede montar ahí. `TutorialHelp.Tests` 70 de 70.
- Al guardar la escena en 6000.4.9f1, un `SpriteRenderer` pasó de `serializedVersion` 3 a 2. Es
  inofensivo.

**Para retomar:**
1. Probar en Quest el calzado y la rueda.
2. Decidir si «Dirección y manubrio» vuelve a mostrar el `!`. Tiene el mismo problema que tenía
   la rueda: brilla el manubrio y solo responde una esfera invisible.
3. Lo que seguía pendiente de la entrada anterior.

### 2026-10-16 (noche) — limpieza de lo que sobraba y optimización para Quest

Trabajo de Cindy (con Claude), subido en `198bb1e`. Antes de tocar nada se auditó el proyecto
en tres frentes: el tutorial viejo, assets y scripts sin uso, y el coste en Quest.

- **Quitado, porque ningún GUID lo referencia:**
  - `Assets/_Recovery/` (3,4 MB de escena de recuperación);
  - `Models/plataform.prefab`: la escena usa otro `plataform`, el de `CITY/FX`;
  - los restos de la plantilla de Unity (`Scenes/SampleScene`, `Readme`, `TutorialInfo`,
    `InitTestScene*`);
  - una carpeta vacía de `CommandSystem` y `TouchPlusPosePreview.cs`.

  El zip de diseño pasó a `Docs/design/`. Queda sin subir el borrado del `.txt` de
  `unityassetcollection`.
- **Un borrado que salió mal y se deshizo:** los materiales de `OculusControls` no los nombraba
  ninguna escena ni prefab, pero los FBX del Touch Plus los usan desde su `.meta`. El control
  salió magenta y se restauraron desde git; la comprobación se repitió sobre los `.meta` y el
  resto estaba limpio (§9).
- **Lo que la auditoría daba por quitable y no lo es:** `ControllerHint3DView`,
  `SpriteTargetHighlight` y `TextBackplate`. Los usa el código del tutorial viejo; se irán
  con él.
- **Optimización:**
  - `ServiceLocator` sin logs por petición, tras el símbolo `RIDESAFE_SERVICE_LOG` (§9), y
    `UIText` guarda el proveedor;
  - el tutorial busca objetos con `Physics.OverlapSphereNonAlloc` a menos de 4 m y botones
    con `Selectable.AllSelectablesNoAlloc`, en vez de recorrer la escena cada segundo;
  - el control lee los canvas con `GraphicRegistry` en lugar de buscar todas las imágenes;
  - `HelpDirector` no redibuja si nada cambió;
  - audio y video se listan cada 5 s, y el panel de Comfort solo hasta encontrarlo;
  - `FollowBelow`, la barra de progreso del video y `GrowWithContent` dejan de rehacer canvas
    sin necesidad;
  - el `!` no trabaja mientras está oculto.
- **El control ya no se aparta por un roce.** En Welcome su borde rozaba «Comenzar» un 1 % de
  la pantalla y saltaba al lado, medio fuera de la vista. Ahora un solape menor del 5 % de la
  tarjeta no cuenta (`HintSpot.Tolerance`).
- **Comprobado en Play:** la ayuda de primera vez en Welcome, el clic aprendido y la ayuda 3D en
  la estación, con el casco negro ya contado como opción.
- **Tests:** EditMode **471 de 473** tras bajar los últimos commits, con los 2 de siempre de
  `Garaje_Test`; `TutorialHelp.Tests` 68 de 68.

**Para retomar:**
1. Subir el borrado del `.txt` de `unityassetcollection`.
2. Correr los 6 tests de PlayMode del M1 desde el Test Runner.
3. Decidir con el equipo lo que dejó abierto la auditoría (§8).

### 2026-10-16 (tarde) — la categoría pasa a `M1/`, el EPP elegido se queda en verde y hay voz

- **El pedestal enseñaba otra cosa que la mesa, y el cliente tenía razón.** Medido: instanciar
  el FBX del catálogo da una pose distinta a la que el arte dejó en la mesa en **12 de los 13**
  EPP —el casco bueno y las gafas a 270° en Y, el jean ajustado a 270° en X con escala 0.1, el
  teléfono a (270,270,0)—, así que un pantalón doblado que en la mesa se ve plano salía de
  canto. Y en los pares (coderas, rodilleras) el FBX es **una** pieza y la mesa tiene **dos**.
  Ahora `ItemInspector` **copia el objeto de la escena** y el prefab del catálogo queda de
  respaldo. Es el mismo camino que ya usaban las piezas del vehículo.
- **El EPP elegido ya no desaparece: se queda marcado en verde.** Lo pidió Charlie. Tres
  estados derivados —apagado en el pedestal, verde si está elegido, normal si no—, con shader y
  material nuevos (`SelectedHolo`), montados como hijos con la misma malla y apagando el
  renderer original, sin tocar un solo material del arte. **De regalo arregla el
  deseleccionar:** un objeto apagado tiene el collider apagado, así que antes no se podía volver
  a pulsar. Ahora el popup pregunta «¿Quitar este elemento de tu preparación?»
  (`M1/Remove_Question`) y el sí lo saca del libro y del checklist.
- **Toda la categoría de I2 pasa de `Module1/` a `M1/`**, por decisión de Charlie. Son 101
  términos, 70 literales en 15 `.cs`, 43 claves en 25 assets, `PresentationTexts.txt`, el prefab,
  las dos escenas y la carpeta de audio (`Sounds/Module1` → `Sounds/M1`, **movida** con
  `MoveAsset` para conservar los GUID). **Las otras categorías no se tocaron:** 86 términos antes
  y 86 después, sin un cambio de texto; se comprobó contra un volcado previo.
- **El asset de I2 se puso al día desde `Docs/Module1_I2.csv`**, que es ahora el único CSV del
  módulo. De 164 términos a **187**: 101 en `M1/` y 86 de los demás módulos. Entraron las 24 que
  faltaban —los 18 `_Risk`, los 3 pantalones, coderas, rodilleras y `Zone_Trousers`—, así que
  **se acabaron las claves crudas en pantalla**: el volcado de textos de PlayMode las enseñaba.
- **El inglés del CSV sale del asset, no de la hoja del Drive.** La hoja volvió del traductor
  automático con el inglés retraducido desde el español: `Yes`→«Yeah», `Secured load`→«Cargo
  insurance», «prepárate antes de **rodar**»→«before **filming**», y «una dirección con
  **juego**»→«a steering system with a **game**». El inglés es el origen.
- **Locución de los 18 elementos en los dos idiomas**, generada con la tool (voz **Alice —
  Clear, Engaging Educator**, la misma de `M01_Welcome`; estabilidad 0,75 · similitud 0,85 ·
  estilo 0,1 · speaker boost). 36 clips con su `.json` de tiempos por palabra.
  `M1ItemAudioBatch` lo deja repetible desde el menú.
- **Y una lección de diseño que costó generar dos veces:** la primera tanda locutaba el **por
  qué** de cada elemento («es la única protección de la cabeza»). Charlie lo paró: eso **sesga
  la elección**, porque le da la respuesta al aprendiz mientras decide. Ahora se locuta **solo el
  nombre**; el motivo se explica al final, con el video. Los 18 textos `_Risk` se quedan como
  **texto de feedback**, no como voz.
- **`Speak` resuelve el clip por idioma** (`Cachacos.LocalizedResource`, genérico: los videos
  van a necesitar lo mismo). El seam `ILocalizationProvider` aprende `CurrentLanguage`. Y el
  `ItemInspector` tiene por fin su `AudioSource` (`ItemVoice`, 2D): sin él se callaba sin
  quejarse.
- **Arreglado el subtítulo del reporte**, que tumbaba 3 de los 6 tests de PlayMode desde el
  commit de Cindy: `ColumnComposition` le activa el ajuste de línea al texto y la caja seguía
  clavada en 60, y en español pedía 36,3 sobre los 34 disponibles. Ahora 64. Lo intenté antes
  con `ContentSizeFitter` y fue peor: ver §9, vuelve en cada guardado.
- **466 de 468 en EditMode** —los 2 de siempre del módulo 0, de la rama del tutorial— y **6 de 6
  en PlayMode**.
- **El horneado no se sube**, para no romperle la escena a Cindy (§3 y §8).

- **«Mi Elección» deja de listar lo omitido.** Charlie lo vio en la demo: salía «Calzado
  cerrado · OMISIÓN» y eso convierte el resumen en un boletín de fallos. Ahora la lista recorre
  **lo que el aprendiz se llevó**, no el catálogo, y en **tres estados y ya**: núcleo →
  *Correcta*, inapropiado → *Incorrecta* (deteriorado o no, se dicen igual), opcional y según
  condición → *No afecta* (`M1/Legend_NoEffect`, término nuevo). Los estados `CoreOmitted` y
  `AtRisk` siguen en el enum pero el reporte ya no los emite.
- **Queda una incoherencia declarada:** la **nota sí cuenta las omisiones**
  (`SelectionScore.Of` juzga cada elemento de núcleo), así que quien se deje el calzado verá
  todas las filas correctas y un «Por mejorar» que la pantalla no explica. Se propuso poner el
  recuento en la nota de arriba y Charlie prefirió los tres estados a secas.
- **La vitrina del módulo 0 sube de 0 a 0,40.** No estaban «bajos»: estaban fuera de cuadro.
  Desde los ojos (y = 1,45), a 2,25 m y con 60° de campo, la vista cubre de **y = 0,15 a 2,75**,
  y los vehículos se apoyaban en 0. Con 0,40 la bici ocupa 0,40–1,07 y el patinete 0,40–1,21:
  25 cm de margen abajo y sin llegar a las tarjetas (1,48). Sube el conjunto, porque las nueve
  partículas de la plataforma simulan en **espacio local** y cuelgan del mismo ancla. El número
  vive en `Module00ShowroomSetup.GroundHeight` y en el componente de la escena.

**Para retomar, por orden:**

1. **Correr PlayMode del M1.** El último cambio —el de «Mi Elección»— se subió con **EditMode
   verde (336/2) y PlayMode sin correr**, porque el Editor estaba cerrado. Toca justo esa
   pantalla.
2. **Decidir dónde se enseña el `_Risk` en el reporte.** Está aprobado que salga **solo en los
   elementos que estuvieron mal**, pero falta montarlo. Hoy la fila dice `Dirección y manubrio ·
   CORRECTA` y nada más.
2. Pegar `Docs/Module1_I2.csv` en la hoja del Drive, como copia de referencia. **No reimportar
   desde la hoja:** el asset ya es la fuente buena.
3. Acordar la versión de Unity y commitear el horneado una sola vez.

### 2026-10-15 / 16 — el tutorial agnóstico y un repaso de paneles del M0 y el M1

Trabajo de Cindy (con Claude) sobre `dev`, **sin commit todavía**.

- **La v5 salía negra en 6000.4.9f1.** Su horneado se había hecho en 6000.5.4f1 y no carga en la
  versión anterior (§9). Se rehízo en 6000.4.9f1 con la misma configuración: 4 lightmaps, 3
  sondas, mismo GUID de `LightingData`, sin tocar la escena. Queda pendiente acordar una versión
  (§8).
- **El tutorial se rehízo desde cero como apoyo agnóstico.** El de la rama `Feature/tutorial` era
  un flujo propio con su copia de las pantallas del M0 y su secuencia de pasos. El nuevo
  (`Systems/TutorialHelp`, namespace `RideSafe.Help`) no conoce módulos: observa la escena y
  muestra el Touch Plus con el gatillo, el resaltado y una frase corta. Las decisiones de
  producto están en la spec: primera vez por tipo, atasco a 10 s, todas las opciones por igual,
  mano dominante, lo aprendido dura la sesión. Detalles que salieron al probarlo en la v5:
  - **El clic se detecta en el propio objetivo** (`ClickWitness`, un componente invisible que no
    se guarda). En PC la escena usa la entrada de Unity, no la de AutoHand, y escuchar solo a
    AutoHand no veía ningún clic.
  - **Solo cuentan los objetos 3D que el rayo alcanza a menos de 4 m.** La puerta del garaje no
    tiene collider y el EPP de dentro contaba ya en la pantalla Welcome.
  - **El cono de visión es de 45°.** Con 35° las gafas de la estación quedaban fuera y solo se
    resaltaba el casco.
  - **En la orientación del M1 el tutorial está en pausa** (lo decidió Cindy): el casco ya está
    en la mesa y nada distingue esa pantalla de una estación.
  - **El control se coloca abajo al centro**, y si ahí tapa un panel se aparta al lado que menos
    tape.
  - **Revisión final independiente:** corregidos tres importantes (resaltar todas las opciones
    aunque una salga de la mirada, restaurar el color de los botones con tinte, avisar una sola
    vez si falta el botón). Quedan como menores: dos pausas superpuestas (gana la última),
    objetivos sin imagen o con malla skinned, gesto sin asignar, objetivo explícito destruido,
    testigo en un Slider, clics fuera del cono, traducción por fotograma. El rendimiento en Quest
    queda por medir.
- **Módulo 0, pantalla de vehículo:**
  - **tarjetas ajustadas al texto** en cada idioma, que crecen para el check al seleccionar;
  - **barra de confirmación en dos líneas**;
  - **vitrina propia** fuera del garaje con las copias girando sobre sus plataformas.

  El prefab se editó en sitio (`Module00VehicleLabelLayout`) y el builder hace lo mismo.
- **Módulo 1:**
  - **los `!` responden** (`ClickArea`);
  - **«Revisa tus elecciones» crece con la lista**;
  - **«Mi Elección» va en una columna** con el título centrado;
  - **los botones finales siguen a la lista**;
  - **la nota de «Mi Elección» se quedaba en 0×0** por una sobrescritura vieja de la escena,
    ya revertida (§9).

  Prefab editado en sitio (`Module01LayoutFixes`), builder y `Module01PresentationBuilder`
  al día.
- **Tests:** EditMode **441 de 443**. Los 2 que fallan son los de siempre de `Garaje_Test`
  (escena de prueba vieja del tutorial). PlayMode del M1 **sin correr** tras los cambios.

**Para retomar, por orden:**

1. Correr los 6 tests de PlayMode del M1 desde el Test Runner.
2. Hacer los commits: tutorial → módulo 0 → módulo 1 + escena.
3. Acordar la versión de Unity antes de commitear el horneado.
4. Grabar el video del recorrido en PC y probar en Quest.
5. Siguen pendientes de Charlie: los 5 términos de I2 y `Module1/Zone_Trousers`.

### 2026-10-15 (mañana) — el garaje v9: pantalones doblados y dos EPP nuevos

Daniel entregó el v9 y Charlie pidió dos cosas: cambiar el garaje y meter los EPP nuevos en la
lista de seleccionables.

- **El v9 no cambia la malla del garaje.** De sus 636 GUID, **589 son byte a byte los que ya
  teníamos**, 14 cambian y 33 son nuevos. `interior.fbx` no se toca —sigue sin cambiar desde el
  v6—. Lo que cambia es la escena de arte (donde Daniel colocó lo nuevo), su horneado,
  `House04.prefab`, `suelo 2.mat` y los dos materiales de pantalón. Se comprobó **antes** de
  importar, hasheando cada entrada del paquete al vuelo por una tubería, sin extraer 1,5 GB a un
  disco que tenía 11 GB libres. Y el patinete despiezado **no se pisó esta vez**: el `scooter.fbx`
  del v9 es idéntico al nuestro, igual que el `ebike.fbx`.
- **Los 33 nuevos son 5 modelos y sus materiales**: los tres pantalones **doblados** y las
  **coderas** y **rodilleras**, estas dos por pares. Cayeron en `Assets/CITY` y se movieron con
  `MoveAsset`, que conserva el GUID.
- **Los pantalones doblados arreglan un apaño.** De pie medían 1,16 m y había una regla para
  plantarlos en el suelo porque no cabían en la tapa; doblados miden 5 cm de canto y se apoyan en
  la mesa como el resto, que es lo que Charlie pedía.
- **Coderas y rodilleras entran al catálogo como Opcional**, en la zona `clothing`. La zona pasa
  de 6 a 8 elementos y el catálogo de 11 a 13. **La categoría es una suposición mía** —se
  recomiendan y no se exigen, igual que las gafas— y está en la lista de pendientes para que
  Charlie la confirme: si fueran de núcleo, omitirlas cambiaría el veredicto.
- **Lo que costó de verdad fue que los 8 no caben en una fila.** Los objetos solos suman 2,81 m
  sobre una mesa de 2,62, así que ningún reparto de huecos lo arregla, y mi primera estimación
  —1,11 m— era mala porque medí los FBX en vez de las instancias, que el arte escala y rota. La
  salida fue usar el **fondo** del mueble: lo plano delante, lo alto detrás. Quedó en 5 detrás con
  hueco 0,15 y 3 planos delante con 0,34, **los 8 sobre la tapa, apoyados en y=0,92 y sin una
  caja solapada**. De paso el hueco entre elementos dejó de ser fijo: se aprieta hasta 10 cm
  antes de dejar la fila colgando, que es lo que hacía antes.
- **Tres cosas del v9 que habrían pasado en silencio:** el objeto del jean ajustado se llama
  `"jean_ajustado_doblado "` **con un espacio al final** y el buscador por nombre no lo
  encontraba; un par de coderas son **un** elemento y no dos, así que hay que agruparlas bajo un
  padre; y `Module01Greybox` seguía declarando la zona de ropa con **dos** elementos desde el
  7 de octubre, así que volver a correr ese comando borraba la bufanda y los tres pantalones.
- **La puerta, otra vez.** El cambio de mundo se llevó `Module01Experience._door`, como en el v8.
  Recableada y con sus partes fuera de estático.
- **488.648 triángulos**, suben desde 459.652 por el decorado nuevo. Sigue por encima del
  presupuesto de Quest.
- **Media hora perdida por un error mío mal diagnosticado:** metí cuatro tests nuevos en la
  clase equivocada de `StationLayoutTests.cs` y, con el error de compilación presente, Unity
  **no recarga el dominio** y sigue ejecutando el build anterior sin que nada lo diga. Lo
  atribuí al relay, y era falso. El detector era la consola, que es lo que no miré. En §9.
- **Los pantalones acabaron con estación propia, y eso lo pidió Charlie al ver el garaje.** En
  vez de apretar ocho elementos en la mesa de ropa, los tres doblados se van al **banco largo y
  vacío del fondo derecho** (`mesa`, 3.72 m, el más largo del garaje) y la ropa se queda en
  cinco. El recorrido pasa de 6 zonas a **7** y el reporte gana una sección. Su tapa **no se
  pudo derivar de lo que el arte dejara encima, porque el banco está vacío**: se midió la malla
  quedándose con la franja horizontal de más área por debajo de la balda alta —2.78 m² mirando
  hacia arriba a **1.02 m**, frente a 1.39 m² a 1.74—. Falta el título de la zona en I2
  (`Module1/Zone_Trousers`), que lo pone Charlie.
- **Los tres pantalones de pie se apagan.** Quedaban en la escena sin entidad, duplicando el
  ejercicio —dos pantalones anchos y solo uno pulsable— y, al no pertenecer ya a ninguna
  estación, nadie los colocaba: el despeje de pasillo arrinconó el ajustado contra la pared del
  fondo. `Module01SceneEntities.HideSuperseded` declara el par (viejo → sustituto) y los apaga,
  **sin borrarlos**, y solo si el sustituto está en la escena.
- **El test del recorrido llevaba la lista de zonas escrita a mano** y por eso, al meter la
  estación nueva, tres tests de PlayMode se quedaron esperando `load` mientras el recorrido
  estaba en `trousers` —y el fallo apuntaba a un sitio que no era—. Ahora la deriva del catálogo
  y del perfil del vehículo, que es justo lo que recorre el director.
- **322 de 322 en EditMode y 6 de 6 en PlayMode, dos corridas seguidas.** Captura nueva:
  `estacion-trousers`. Los 322 son las tres assemblies del módulo 1; el histórico de «347/349»
  incluía además la del módulo 0, con sus 2 fallos de siempre.
- **Horneado rehecho tras mover las estaciones**, y comprobado: **379 de 430** renderers con
  mapa, índice más alto 3 de los 4 disponibles, y post-proceso encendido en las tres cámaras
  base. Son 430 y no 433 porque los tres pantalones de pie quedaron apagados.

**Para retomar, por orden:**

1. Pedirle a Charlie el título de la zona en I2 (`Module1/Zone_Trousers`, ES/EN) y los 5
   términos de elementos que faltan; hoy se ven las claves crudas.
2. Que confirme la categoría de coderas y rodilleras: entraron como **Opcional** y es
   suposición mía.
3. Avisar a Cindy de que `dev` se movió otra vez, que ella trabaja sobre `RideSafe_Garaje.unity`.

### 2026-10-15 (madrugada) — el garaje del v8 en la escena, y la luz vuelve a su sitio

Charlie vio el garaje «distinto» y con la luz rota. Costó varias vueltas porque **no era una
cosa, eran tres**, y ninguna se veía en un `git diff`.

- **La luz: la escena no horneaba la suya, la tomaba prestada de la escena de arte.** Era gratis
  mientras nada se moviera, pero el horneado es por escena: en cuanto las estaciones y el
  vehículo cambiaron de sitio, el mapa dejó de corresponder y salieron manchas duras en el suelo
  con las paredes apagadas. Ahora tiene el suyo en `Assets/_Project/Scene/RideSafe_Garaje_v5/`,
  2 lightmaps y 3 sondas, 378 de 436 renderers. **Hay que repetirlo cada vez que se mueva el
  mundo o las estaciones.**
- **El post-proceso estaba apagado en las tres cámaras base.** El `Box Volume` —Bloom,
  ColorAdjustments, WhiteBalance— llevaba ahí todo el tiempo sin aplicarse.
- **El suelo: no era el material que parecía.** El objeto `piso` llevaba `suelo 1` —baldosa
  cerámica blanca brillante, tiling 2×2— en vez de `SUELO.mat` —`plaster_grey_04` a 6×6, mate,
  hormigón continuo—. Hay tres materiales de suelo y el bueno no lo usaba nadie. Se reaplica
  desde `Module01WorldSwap.ApplyGarageFinishes()` porque el cambio de mundo sustituye el `piso`
  entero y un ajuste a mano se pierde en la siguiente entrega.
- **Cambiado el mundo al del paquete de arte**, con los tres comandos que eso obliga a rehacer
  detrás: entidades, estaciones y vehículo. **459.652 triángulos.** Y hubo que recablear a mano
  `Module01Experience._door`: la puerta es arte, así que el cambio se llevó la instancia. Lo cazó
  PlayMode con una `UnassignedReferenceException`.
- **Vuelven las dos bicis colgadas.** Seguían en la escena y activas pero **invisibles**: eran
  copias de la e-bike de antes del v8 y su `MeshFilter` se quedó sin malla al despiezarse el FBX.
  Bounds `(0,0,0)`. Rehechas desde el `ebike.fbx` actual.
- **Reimportar `garage v8.unitypackage` no trajo nada** y encima pisó el scooter despiezado con
  el de malla única. Comprobado abriendo el paquete por fuera de Unity: `Garage.unity`,
  `interior.fbx` y `suelo 1.mat` son **byte a byte** los que ya había. La malla del garaje no se
  toca desde el **v6** del 12 de octubre: el v7 fue horneado y el v8 fue la e-bike y horneado.
- **Lo que más tiempo costó fue diagnosticar por ojo.** Atribuí el suelo blanco al merge de
  Cindy y me equivoqué; también di por buena una comparación de `git diff` sobre una **ruta que
  no existía** —y git responde «sin cambios»—. Lo que zanjó cada punto fue comparar hashes y
  medir, no mirar capturas. Está en §9.
- 347/349 EditMode y 6/6 PlayMode. `dev` y `feat/garaje-v6` al día en `3dff540`.

### 2026-10-14 (noche, 3) — lo de Cindy entra, y `dev` se pone al día

- **`dev` queda al día y pusheada**, con todo: garaje v8, módulo 1 entero, patinete despiezado y
  los materiales e iluminación de Cindy. Fue avance directo porque `dev` no se había movido, así
  que **no hizo falta hacer checkout de `dev`**: se empujó la referencia con
  `git push origin feat/garaje-v6:dev`, que con Unity abierto evita mover miles de ficheros
  atrás y adelante. `feat/garaje-v6` apunta al mismo commit.
- **El merge de `Feature/tutorial` no se podía hacer tal cual.** 149 de sus 186 ficheros caen en
  `Assets/CITY`, el layout viejo, con los mismos GUID que los nuestros. Comparados uno a uno:
  **126 idénticos, 0 nuevos, 23 distintos**; de esos 23, siete son `.meta` de carpeta que no hay
  que tocar. Se copiaron los 16 que importaban sobre su pareja en `_Project` y se borró
  `Assets/CITY`. Resultado: 24 ficheros, todos en `_Project`, cero duplicados.
- **Los 13 conflictos se resolvieron tomando un lado entero**, nunca fusionando a mano. Las
  cuatro fuentes TMP, las nuestras: medido sobre `Inter-Regular`, lo nuestro tiene 9428 glifos y
  74 caracteres dinámicos y lo suyo 8958 y ninguno, así que lo nuestro es superconjunto. El
  horneado y `House04.prefab`, los suyos. `OpenXRPackageSettings`, el nuestro: solo churn de
  fileID.
- **El garaje se ve distinto, y es a propósito.** El suelo pasa de hormigón gris moteado a
  baldosa blanca —viene de `suelo 2.mat`— y la escena queda más luminosa. Es el cambio de Cindy,
  no una regresión; conviene que Charlie lo mire.
- **Lo que confirma que no se rompió nada:** 0 materiales con shader roto, y el índice de
  lightmap más alto que pide la escena v5 es 1 de los 4 disponibles, así que ninguna referencia
  se sale de rango. Los 112 de 436 renderers con horneado no los cambió el merge: la escena v5
  no está entre los ficheros tocados.
- **Dos trampas nuevas en §9**, las dos caras de lo mismo: copiar un `.meta` a mano no conserva
  el GUID si el viejo sigue registrado —Unity le asignó uno nuevo al occlusion de Cindy y lo
  dejó huérfano, así que se borró—, y un horneado se toma entero o no se toma.
- 347/349 EditMode y 6/6 PlayMode, los mismos números que antes del merge.

### 2026-10-14 (noche, 2) — el patinete despiezado

Daniel entregó el `scooter.fbx` partido, y con él se le hizo al patinete lo mismo que al v8 le
había hecho a la bici: delinear la pieza real en vez de marcarla con un signo flotante.

- **Llega en siete piezas y en dos niveles**, con el GUID intacto, así que el perfil y la
  instancia de la escena lo recogieron solos: `control_de_direccion` (con `freno`,
  `guardabarros` y `rueda_frontal` colgando) y `cuerpo` (con `rueda_tracera` y `soporte`). El
  anidamiento no estorba porque `VehicleStage.FindPart` busca en toda la jerarquía. La caja
  total no cambia —1.27 × 1.35 × 0.55—, así que los cinco mounts siguen valiendo y no hubo que
  recolocar ninguno.
- **Tres de cinco puntos con contorno, uno más que la bici**, porque el patinete sí trae la
  maneta de freno como pieza: `point_steering`→`control_de_direccion`, `point_brakes`→`freno`,
  `point_wheels`→`rueda_tracera`. `point_electrics` y `point_lights` se quedan con el `!`, y es
  la misma decisión que en la bici: la batería va dentro de `cuerpo` —la plataforma entera, 1,16
  m— y delinearla para decir «revisa el sistema eléctrico» enseña algo falso; el faro no existe
  como pieza. Ojo con `rueda_tracera`, con la falta: es como viene en el FBX y se copia tal cual.
- **Lo que no se veía venir: las dos mallas están en espejo.** La bici tiene el morro en la X
  local baja y el patinete en la alta, así que la tabla de giros compartida presentaba el
  patinete **de culo** en la zona de manubrio y con la rueda detrás del checklist en la de
  llantas. `Yaws` pasa a ser por vehículo. Está en §9.
- **El invariante se afirma, no se repite.** `VehiclePartsTests` no comprueba «el giro vale −90»:
  comprueba que, girado para esa zona, la pieza de la dirección queda del lado del aprendiz y la
  rueda del lado libre del checklist, derivándolo de la geometría del FBX. Así una entrega que
  reexporte una malla girada lo rompe. Y otro test exige que cada pieza declarada **exista** en
  su malla: si Daniel renombra una, hoy eso solo dejaba un warning en la consola y el punto caía
  al signo sin que nada fallara.
- **El patinete no lo recorría nadie.** Su único test de PlayMode se paraba en el onboarding. Se
  añadió `El_patinete_recorre_sus_zonas...`, que es `RunFlow` con `escooter`: el helper ya estaba
  parametrizado y `AssertInspectionCues` ya leía el perfil, solo faltaba llamarlo. Las capturas
  llevan sufijo por vehículo para que las dos corridas no se pisen los PNG.
- **El contorno del freno mide 58 × 12 px** de 2560×1440 a los 2,7 m del punto de exhibición —el
  más pequeño con diferencia; el siguiente es la rueda con 125 × 32—. Se ve en la captura, pero
  al delinearse se calla su `!`, así que **es decisión de Charlie** si ese punto se queda con los
  dos avisos. No se tocó: la regla pedida era la de la bici.
- Ninguna esfera blanca encendida en toda la escena: medido, 0.
- 347/349 EditMode y **6/6 PlayMode**, dos corridas seguidas. Capturas nuevas con sufijo
  `-escooter`, entre ellas `vehiculo-contorno-cockpit-escooter` y `-wheels-escooter`.

### 2026-10-14 (madrugada) — repaso de diagramacion, texto por texto

Charlie pidio una revision lenta: «que nada se solape ni quede encima de nada, sobre todo el
panel de seleccion». Se le anadio al recorrido un **volcado** que escribe cada texto visible con
sus medidas a `Temp/ridesafe-textos.txt`, para poder revisarlo renglon a renglon en vez de a ojo
sobre una captura.

- **El resultado del repaso:** ningun texto se sale de su caja en ninguna pantalla, y los
  avisos de cercania que salen son todos filas consecutivas de una lista (4,3 cm entre letras)
  y el pie del video con sus botones. Ningun solape de verdad.
- **Pero salio un fallo que ningun test tocaba, y es del panel de seleccion.** `LeftColumn`
  lleva `ContentSizeFitter` y crece con las filas; el boton «Ver explicacion» estaba clavado en
  `y = -469`. Medido: con 5 filas sobran 62 px y **a partir de 7 la lista se le echa encima**.
  La seccion personal tiene ahora 11 elementos y todos son aceptables, asi que es alcanzable.
  El recorrido solo acepta 5 —nucleo y segun-condicion— y por eso nunca lo destapo.
  Arreglado con `ComparisonView.KeepBelow`: el boton se coloca **debajo de la columna**, no en
  un sitio fijo. Lo guarda un test de PlayMode que llena la lista a 11 filas.
- El separador entre la leyenda y el veredicto pasa de tres espacios a `·`, que es el mismo que
  ya usaba el titulo dos lineas mas abajo. En la captura el hueco se leia como un error.
- 340/342 EditMode y **5/5 PlayMode**, dos corridas seguidas.

### 2026-10-14 (noche) — los pantalones entran al ejercicio y se acaban las esferas blancas

- **Los tres pantalones tapaban la puerta de la casa**, y no era culpa del arte: la regla de
  despeje de una sesión anterior los había empujado a esa pared. `pantalon ancho` estaba justo en
  mitad del vano (`Door_Windowed_Brown (1)`, `z = −2.88`, 1,02 m de hueco) y `pant low` flotaba
  18 cm sobre el suelo.
- **Ahora son parte del ejercicio**, dentro de `clothing` —que literalmente se llama «Ropa y
  calzado»—, con la misma forma que la zona de cascos: `jean ajustado` núcleo, `pantalon ancho`
  inapropiado (la pernera se engancha en la cadena), `pant low` opcional. Charlie pidió además
  uno **reflectivo o corta-viento**: ese modelo no existe, hay que pedírselo a Daniel y entrará
  como «según condición», igual que el chaleco.
- **El montador aprende a apoyar en el suelo.** Lo que mide más de 70 cm se planta en el suelo en
  vez de sobre la tapa, conservando su hueco en la fila. Se probó primero con una franja **por
  delante** de todo el mueble y era peor: un pantalón de 1,16 m plantado delante de unas botas
  que descansan a 0,92 las tapa.
- **Y si la fila no cabe en el mueble, arranca en su borde en vez de centrarse.** Con seis
  elementos la fila de ropa mide 3,62 m y la mesa da 2,62: centrada, las botas quedaban 32 cm
  fuera de la mesa, flotando. Como los altos van al final del catálogo, arrancar por el borde
  deja en la tapa justo a los que les toca.
- **Se acabaron las esferas blancas.** Los cinco puntos del vehículo no tienen modelo propio y
  `ItemInspector` les fabricaba una `PrimitiveType.Sphere`: al pulsar «frenos» lo que giraba en
  el pedestal era una bola. Ahora el pedestal enseña, por orden: su propio modelo, **una copia de
  la pieza real** del vehículo si la hay, o el **`!`**. Y el signo **no gira** —es texto plano y
  al dar media vuelta se queda de canto—. Las esferas que fabrica el montador para entidades que
  faltan nacen con el renderer apagado: son volumen de clic, no se ven.
- **Dos asserts del recorrido daban por hecho que en el pedestal siempre hay un `Renderer`.**
  `AssertModelClearsName` reventaba con `IndexOutOfRange` en cuanto dejó de haber esfera. Ahora
  mide el glifo cuando no hay malla.
- **Los textos de los tres pantalones no están en I2**; los pone Charlie en el Drive. No se
  desactivó la comprobación de «nombre sin traducir»: la deuda está declarada en
  `Module01SliceTests.SinTraducirTodavia`, y el test **avisa cuando ya estén puestos** para
  vaciar la lista.
- 340/342 EditMode y 4/4 PlayMode, dos corridas seguidas. Capturas nuevas:
  `pedestal-con-pieza`, `pedestal-sin-pieza`.

### 2026-10-14 (tarde) — las estaciones repartidas por el garaje

Las tres zonas personales estaban en el mismo mostrador del fondo: el aprendiz se
teletransportaba tres veces para mirar siempre a la misma pared. Charlie: «tenemos un entorno
bonito, podemos usarlo». Ahora cada zona vive en un mueble distinto.

| Zona | Mueble | Tapa | Cómo se midió |
|---|---|---|---|
| `head` | `cabinetmid 1`, pared del fondo | 1.079 | las bases de los 7 EPP que dejó el arte |
| `clothing` | `metal table`, pared izquierda | 0.92 | mesa de una pieza: su caja **es** la tapa |
| `load` | `otra mesa`, banco de la derecha | 1.04 | la regla y el medidor ya apoyados |

- **La estructura ya estaba:** cada zona tenía su ancla desde siempre. Lo que faltaba era que
  el ancla **se derivara** del grupo en vez de ser una posición escrita. Ahora sale del mueble,
  y por eso mover una estación es cambiar una fila de `Module01Stations`.
- **Las tapas son dato, no derivadas, y eso tiene motivo:** cada mueble del garaje es **un solo
  renderer**. No hay sub-malla «tapa» que medir, y la caja del mueble incluye las alacenas —la
  del banco derecho llega a 2.43—. Un test comprueba que la tapa declarada cae dentro de la caja,
  para que una entrega que cambie el mobiliario no pase en silencio.
- **Vuelve `clothing_loose`, con la bufanda.** Existía desde siempre con su clave de I2 ya
  traducida («Ropa o cordones sueltos»); se apagó el 2026-10-07 por no haber modelo y el v7 lo
  trajo. **Cero términos nuevos.** Con esto la zona `clothing` recupera su respuesta equivocada
  —hasta hoy el aprendiz aceptaba las dos cosas y acertaba— y `ZonesWithoutRisk` queda vacía.
- **El despeje de pasillo casi se carga el garaje.** La primera regla cogía la caja que envuelve
  al grupo y al ojo, y apartó **catorce herramientas** del banco de la derecha —regla, martillo,
  machete, segueta—; dos acabaron fuera del garaje. Estaban AL LADO de la estación, no ENTRE el
  aprendiz y ella. Lo correcto: el pasillo empieza **un palmo por delante** del grupo, no en su
  borde, y se mide el **centro** del objeto, no el roce. Y el buscador de hueco se queda dentro
  de la planta del garaje. Se restauró con `git checkout` del `.unity` y se rehizo con los
  comandos, que para eso son idempotentes.
- **Tres mediciones para el encuadre, y las dos primeras mal.** El checklist ocupa de la mitad
  de la pantalla a la derecha, así que un grupo centrado delante del aprendiz pierde lo que cae
  a su derecha: el **casco bueno** desaparecía entero. (1) Empujar el grupo a la izquierda sacó
  las botas por el otro borde. (2) Centrar sobre `cabinet (1)` metió el casco dentro de un
  armario alto: ese módulo abarca de x=−4.14 a −0.80 pero **su tapa útil no llega hasta ahí**,
  y el arte había dejado los EPP entre −2.22 y 2.58. Lo que funciona: **centrar el grupo en la
  mitad limpia** y **alejarse si no cabe**, las dos cosas derivadas del campo de visión
  (`HudClearFraction`, `HalfWidthPerMeter`). La fila de ropa mide 1.70 m y a 1.90 m no cabía.
- La aritmética vive en `StationLayout`, fuera del montador, y se afirma sin abrir una escena:
  13 tests. La captura es lo que caza lo demás.
- 329/331 EditMode y 4/4 PlayMode, dos corridas seguidas. Los 2 de siempre son del módulo 0.

### 2026-10-14 — el garaje v8 y el delineado de la pieza

Daniel entregó el v8 y, con él, **la e-bike despiezada**. Eso es lo que permitió por fin hacer lo
que la reunión del 12 había pedido: delinear la pieza que toca revisar en vez de marcarla con un
signo flotante.

- **El v8 entra prácticamente entero en sitio.** De sus 603 GUID, **595 ya estaban**, así que
  sobrescriben bajo `_Project/Models/CITY` sin duplicar carpeta. Solo 8 ficheros son nuevos
  —seis son la ropa del `E_BAKE`: `e_bike.mat`, sus tres mapas, el AO y `Pantalla.mat`— y caen
  en `Assets/CITY`, el layout viejo; se mueven con `AssetDatabase.MoveAsset`, que arrastra el
  `.meta` y conserva el GUID. Lo demás que cambia es, otra vez, **el horneado**: 4 lightmaps, 2
  sondas, el `LightingData` y la escena de arte.
- **`ebike.fbx` cambió conservando su GUID, y ahora viene en cuatro piezas**: `manubrio`,
  `marco`, `pedales` y `rueda_trasera`. Como el GUID es el mismo, el perfil y la instancia de la
  escena lo recogieron solos: los 5 mounts siguen ahí y no hubo que recablear nada. El
  `E_BAKE.fbx` que Daniel mandó aparte **sobra**: es el mismo archivo con otro nombre.
- **`manubrio` no es el manillar.** Es todo el tren delantero —0,66 × 1,11 × 0,76, con horquilla
  y rueda delantera—, y es el detalle del que cuelga medio diseño. Solo 2 de los 5 puntos tienen
  pieza propia (`point_steering`→`manubrio`, `point_wheels`→`rueda_trasera`); el freno vive
  dentro del manubrio, la batería dentro del marco y el faro no existe. Esos tres se quedan con
  el signo, **y eso es la decisión, no una carencia**: delinear el marco entero para decir
  «revisa el sistema eléctrico» enseña algo falso. El patinete sigue siendo malla única.
- **Dos intentos de hacer clicable la pieza, los dos tumbados por PlayMode.** Conviene no
  repetirlos:
  1. `MeshCollider` sobre la pieza más un reenviador de eventos. Exacto sobre el papel y
     **entierra dos puntos**: al hacerse opaco al raycast, el tren delantero tapa las esferas de
     `point_brakes` y `point_electrics`, que cuelgan por detrás. «Clic bloqueado por manubrio».
  2. Mudar la esfera del punto **al centro de la pieza**. La rueda se iba a su centro, que en la
     vista de llantas cae detrás del checklist: «clic bloqueado por Row · Frenos».
  Lo que funciona es mudarla **al punto de la pieza más cercano a donde ya estaba**
  (`Bounds.ClosestPoint`): si el mount ya caía dentro, no se mueve ni un milímetro, y el ajuste
  a ojo de sesiones anteriores se respeta. Sigue habiendo **un collider por punto**, como
  siempre: no se añade ninguno nuevo al arte.
- **El giro de la zona `wheels` pasó de 180° a 0°.** Con el signo daba igual —estaba colocado a
  mano en un hueco despejado—, pero el contorno va sobre la rueda de verdad, y a 180° la rueda
  trasera queda **detrás del checklist**. El test pasaba igual (el clic iba bien); lo cazó la
  captura. Cambiar el aviso cambió qué encuadres valen.
- **El contorno es un hijo con la misma malla, no un material añadido al renderer del arte.**
  Añadir un material a la lista de un renderer repite solo la *primera* submalla, y la bici tiene
  dos; además así cambiar de vehículo no deja nada que restaurar, se borra el hijo.
- **El shader está fuera del `CBUFFER` de `UnityPerMaterial` a propósito.** El SRP Batcher
  ignora los `MaterialPropertyBlock`: si alguien «arregla» eso metiendo las propiedades dentro,
  los cinco puntos se delinean del mismo color y el verde de resuelto deja de verse.
- 312/314 EditMode y 4/4 PlayMode, dos corridas seguidas. Los 2 que fallan son los de siempre
  del módulo 0 (título bilingüe y `Manrope-SemiBold`), que vienen de la rama del tutorial.

### 2026-10-12 (noche) — el garaje v7

Daniel entregó el v7 y se cambió igual que el v6, pero esta vez las reglas tuvieron que dejar de
depender de los nombres: un paquete nuevo reagrupa las cosas y una lista escrita a mano no
sobrevive a eso.

- **El v7 es, sobre todo, el horneado de luz.** De sus 596 GUID, 434 ya estaban y solo **34
  ficheros cambian**: 4 lightmaps, 2 sondas, el `LightingData` y `generateSecondaryUV` activado en
  `garage/interior.fbx`. Y nos entra gratis porque **nuestra escena ya referenciaba el mismo
  `LightingDataAsset`**: 330 de 423 renderers quedan con bake sin hornear nada aquí. Esto conviene
  no perderlo: si alguna vez se rompe esa referencia, se pierde la iluminación entera.
- **Qué es mundo ya no se decide por el nombre, sino por de qué está hecho.** El v7 reemplaza la
  raíz `enviroment` por tres prefabs y se lleva los maniquíes; con la regla vieja esas raíces no se
  reconocían y la escena se quedaba con **dos garajes encima**. Ahora: lo que son solo mallas de
  `_Project/Models` es mundo. Lo que no tiene mallas (un `Box Volume`, un `GameObject` vacío) ni se
  afirma ni se niega: se avisa.
- **Lo que se planta delante del mostrador se aparta buscando hueco.** El v7 pone seis prendas de
  pie justo delante de la estación de ropa. Tres mediciones, y las dos primeras estaban mal:
  apartar el **cuerpo** del aprendiz no basta (la captura seguía enseñando el mostrador tapado: lo
  que hay que dejar libre es por donde se **mira**), y **un solo rayo al centro** tampoco (pasaba a
  4 cm de la bufanda y daba la estación por despejada). Hay que comparar cajas. Y nada de esto se
  ve con física: el arte llega **sin colliders**, así que cualquier `Raycast` contesta «despejado».
  Además la primera colocación fue a ciegas, en fila a intervalos fijos, y cuatro de las seis
  acabaron dentro de la estantería: el hueco se **busca**.
- **Una regla nuestra se comía arte nuevo sin que nadie se enterara.** `RemoveStrayCopies` borraba
  toda copia `<modelo> (N)`; en el v7 eso son **dos e-bikes de adorno** colgadas de una balda. El
  módulo seguía pasando sus cuatro pruebas y la escena perdía arte recién entregado. Lo cacé
  **contando triángulos por raíz**, no mirando. Ahora solo borra lo que está a menos de 1,5 m del
  punto de exhibición, y dice en voz alta lo que deja estar.
- **Dos trampas del entorno, las dos caras:**
  - Un fichero editado **desde fuera** del Editor puede no verlo el `AssetDatabase.Refresh()` del
    relay. Tocarlo desde dentro (`File.WriteAllText` del mismo contenido + `ImportAsset`) sí lo
    despierta.
  - Y sobre todo: **el relay no avisa de que el proyecto no compila**. Me cargué un helper al
    reemplazar un método, el ensamblado llevaba media hora sin construirse, y cada orden seguía
    corriendo contra el dll viejo con `isCompilationSuccessful: true`. Hay que mirar
    `Logs/Editor.log` buscando `error CS`, no fiarse de `isCompiling`.
- **611.411 triángulos**, no baja: se van los maniquíes (−150.000) pero entra más decorado. El
  39 % es `barrio_exterior`, el vecindario que solo se ve por una ventana.
- **El v7 trae seis prendas que parecen pensadas como EPP** (bufanda, jean, tapabocas, mascada,
  guantes). No están en el catálogo. Añadirlas cambia las respuestas correctas del ejercicio, así
  que es decisión del cliente, no mía.

### 2026-10-12 — el garaje v6 y las tareas de la reunión

Dos cosas a la vez: cambiar el mundo por el del paquete v6 y aplicar las ~40 tareas del acta.
El detalle de lo que quedó pendiente está en `Docs/Pendientes_Reunion_2026-10-12.md`; aquí lo
que conviene recordar.

- **El v6 no venía en la rama del tutorial.** Ese merge trajo código del tutorial, los prefabs
  de los Touch Plus y los atlas de fuentes; cero modelos. El paquete estaba en Descargas.
- **El paquete trae el layout viejo** (`Assets/CITY`), así que 365 de sus 436 GUID sobrescriben
  en sitio y 71 caían fuera de `_Project`. Esos 71 se movieron con su `.meta` al lado, que es
  lo que conserva el GUID.
- **El constructor de escena quedó obsoleto en el momento justo:** v6 agrupó los 7 EPP bajo una
  raíz nueva `epps`, y la lista de nombres escrita a mano ya no los encontraba. De ahí
  `Module01WorldSwap`, que decide qué es mundo preguntándole a la escena de arte en vez de a una
  lista, y contra **toda** su jerarquía: `luz grontal`, `luz roja 1` y los dos `plataform`
  dejaron de ser raíz y comparando solo raíces se quedaban duplicados.
- **v6 trae los EPP casi bien, y eso solo se ve midiendo.** Apoyados en el mostrador y cada uno
  a su altura —mucho mejor que la fila flotante que montaba el presentador—, pero `casco 1`
  tenía la base **16 cm hundida** y otros dos un par de centímetros. Y estaban desparramados:
  la zona `head` ocupaba 4,99 m. La altura de la tapa se deriva ahora de la **mediana** de las
  bases, no de un número escrito: con un objeto hundido, la media se lleva por delante a los
  que estaban bien.
- **Lo que más tiempo costó no fue escribir código, fue un diálogo modal.** Dos veces. Ver §9.
- **Cinco bugs los cazaron los tests y las capturas, no la vista:** el checklist comiéndose el
  popup y luego la navegación, el punto clicable mientras el vehículo aún giraba, el marcador de
  llantas debajo del checklist, el popup **dentro** del armario, y la leyenda en inglés porque
  al renombrar sus objetos el binding —que localiza por nombre— dejó de encontrarlos y callaba.
  Ese último ahora avisa.
- **Tres tests de PlayMode codificaban el comportamiento viejo** y se actualizaron para afirmar
  el nuevo: que el video no se puede saltar, que en las zonas del vehículo el aprendiz no viaja,
  y que por eso hay 4 fundidos y no 6.
- **670.903 triángulos**, casi el doble del presupuesto de Quest. El 39 % se lo llevan tres
  maniquíes en pose T y 22 troncos de árbol, y ninguna de las dos cosas es contenido del módulo.
- 257 EditMode y 4 PlayMode en verde, PlayMode dos corridas seguidas.

**Tanda de la tarde: una sola UI de seleccion y un medidor de legibilidad.**

- El reporte queda en **una sola lista** («Mi Elección»). La segunda tabla, la «referencia para
  este recorrido», se calculaba desde las mismas filas cambiando los estados: no aportaba
  información y duplicaba doce renglones en una pantalla que ya iba justa.
- **Las leyendas se leen, ya no se adivinan.** Cada fila lleva su estado escrito en su propia
  columna a la derecha, no solo el icono de color; y el id crudo (`helmet_certified`) dejó de
  asomar en la columna de detalle.
- **El veredicto del apto / no apto se mudó al panel.** Vivía en un rótulo suelto del HUD y se
  cruzaba con «Ver explicación». Y no bastaba con apagarlo al abrir el reporte: `Decide()`
  avanzaba de zona —lo que abre el reporte— **antes** de pintarlo, así que se encendía después.
  Ahora el informe llega por el evento de sección completada y la frase se compone con la nota.
- **El medidor de textos.** Esto es lo que conviene no perder: el recorrido de PlayMode ahora
  mide, en cada pantalla, que ningún texto se salga de su caja, que el autoajuste no se haya
  hundido hasta lo ilegible, y que **ningún par de textos se pise**. Encontró tres solapes que
  mirando la pantalla no se veían.
  - Compara **el polígono real del glifo** (`textBounds`), no el `RectTransform`: un rect ancho
    con dos palabras cortas se cruza con el vecino sin que las letras se toquen.
  - Y lo compara con el **teorema del eje separador**, no con cajas alineadas: la UI va rotada
    en 3D por el `GazeFollower`, y las cajas alineadas a los ejes daban falso positivo en casi
    todo. Tres errores de medición míos, en fila, antes de que el medidor dijera la verdad.
- Los marcadores `!` ya no se acumulan: el verde de una zona resuelta no se apagaba nunca y, al
  girar el vehículo, acababa cruzándose con el punto que toca mirar ahora.
- **Los 2 EditMode que fallan no son de aquí:** `PF_Module00_UI` trae componentes `Localize` con
  `LocalizeOnAwake`, que reescriben el título bilingüe del panel de idioma —y el test del módulo
  0 avisa de eso textualmente—. Es trabajo en curso de la rama del tutorial; no se tocó.
- 286/288 EditMode y 4/4 PlayMode.

### 2026-10-07 (noche) — tanda de UI sobre lo que Charlie vio corriendo

Charlie recorrió el módulo entero y mandó doce capturas. Salieron once problemas, y **dos
causas explicaban la mitad**.

- **La UI la atravesaba el 3D.** Todos los canvas del módulo 1 son world space, así que se
  ordenaban por profundidad junto con la geometría: el video salía detrás de un objeto y las
  esferas del vehículo perforaban el reporte. La capa `UI` pasa a dibujarla una **cámara de
  overlay en el stack de URP**, que comparte transform con la principal. Elegido así y no con
  `ScreenSpaceOverlay` porque esto también vale en VR. Verificado con captura real.
  **Falta:** el HUD se quedó en `Default` — la cámara se crea al principio del builder y el HUD
  se construye después, así que la asignación de capa no lo alcanza. Moverla al final disparó
  otra regresión (la fuente del `BeginButton`) y se revirtió.
- **La lista lateral partía el texto en trozos de seis letras.** Medido, no supuesto: la
  plantilla de fila mide 100×100 y la etiqueta se estira con 44 por la izquierda y 90 por la
  derecha → **−34 de ancho**. En runtime el binding forzaba el panel a 250, la fila quedaba en
  188 y la etiqueta en 54 px. Panel a 420 y corrido a la derecha. Arreglado y verificado.
- **La leyenda del reporte** estaba escrita a mano en inglés en `UIModules.Module01.cs` y nunca
  pasaba por I2. Ahora se localiza por nombre.
- **El vehículo giratorio**: cada zona declara su giro en `VehicleProfileSO`, por vehículo, y el
  director deja de teletransportar en la sección de vehículo. Queda **tras una guarda**: solo
  actúa si la escena tiene el ancla `vehicle`, que aún no existe.
- Cámara inicial bajada de 1.65 a 1.45.
- **Plantilla de guion para el cliente** en `Docs/Guion_Modulo1_RideSafe_PLANTILLA.docx`, con la
  estructura del guion de Excavaciones y cada hueco atado a su clave de I2.

**Dos errores míos que costaron tiempo y conviene no repetir:**
1. Diagnostiqué el ancho de la lista leyendo **píxeles de pantalla en vez de unidades de
   canvas**, concluí que el `sizeDelta` del binding no se aplicaba y **reverté el arreglo que
   era correcto**. El volcado de rects lo resolvió en un minuto.
2. `Capture()` solo comprobaba que el PNG existiera: si el borrado fallaba daba verde sobre la
   captura de la corrida anterior. Estuve mirando evidencia caducada. Ahora exige escritura
   nueva.

### 2026-10-07 (tarde, 3) — I2: el export estaba a medias y la importación salió mal

- **El export cubría 38 claves de 61.** Las 23 que faltaban son la orientación, la lista
  lateral, el reporte y los botones: viven en `PresentationTexts.txt`, no en código, y por eso
  la lista hecha a mano no las vio. Ahora el export sale del asset por la API de I2.
- Subida a Drive la hoja completa, `RideSafe Module1 terminos COMPLETO (desde I2) 2026-10-07`.
  La hoja original `I2Loc RideSafe Localization` **no está en este Drive**, ni propia ni
  compartida, así que no se pudo alinear.
- **La importación de vuelta rompió la categoría entera**: prefijo duplicado en las 61 e inglés
  retraducido desde el español en 36. Reparado desde el export commiteado; el asset volvió al
  byte con `git checkout` para no meter 650 líneas de ruido en un archivo que luego hay que
  fusionar con el trabajo de Cindy. Las dos trampas quedaron escritas en §9.
- 145 EditMode y 3 PlayMode en verde después de la reparación.

### 2026-10-07 (tarde, 2) — decisiones de contenido de Charlie

- **El scooter se congela** hasta nuevo aviso. El tramo 1 queda entregado; el 2 no se empieza.
- **El casco estaba al revés.** El bueno es `df_g_helmet_01`. Intercambiados modelo y etiqueta
  de escena para `helmet_ok` / `helmet_damaged`.
- **Ropa suelta apagada** por falta de modelo. La zona `clothing` se queda sin respuesta
  equivocada: declarado como excepción con motivo en `Module01DataTests.ZonesWithoutRisk`.
- **Logo y tagline descartados**: el logo vive en la puerta del garaje.
- Voz y videos esperan a que los textos queden bien en el Drive.
- **`Module01SceneEntities`**: etiquetar entidades, crear las que falten y podar huérfanas, ahora
  sobre la escena abierta. Era el primer trozo de «partir el constructor destructivo», y es lo
  que permitió cambiar los cascos sin regenerar la escena. Lo usará también el garaje v6.
- 145 EditMode y 3 PlayMode en verde tras todo esto.

### 2026-10-07 (tarde) — el patinete empieza a significar algo

- **Tramo 1 del scooter, con TDD.** 9 tests nuevos de EditMode sobre la selección de vehículo y
  el escenario, 3 sobre los assets, 1 de PlayMode que entra pulsando Begin con `escooter` y
  afirma que el director usa su perfil, que el patinete se ve y que la bici queda apagada. El
  test de la e-bike afirma lo simétrico. **145 EditMode y 3 PlayMode en verde**, PlayMode dos
  corridas seguidas.
- Los dos perfiles comparten las 3 `ZoneSO`: **cero términos nuevos de I2**, como se decidió.
- Los `SequenceId` del vehículo ahora llevan el vehículo, por el estado compartido del runner.
- **Me cargué la escena y la restauré.** Corrí `Montar escena jugable`, que no edita v5 sino que
  la regenera desde la escena de lógica: se perdieron 28 GameObjects y toda la presentación del
  2026-10-07. `git checkout` del `.unity` y el cableado rehecho con un comando nuevo que trabaja
  sobre la escena abierta. La trampa quedó escrita en §9 y en el comentario de la herramienta.

### 2026-10-07 — la presentación del módulo 1, con la marca del módulo 0

- **Toda la presentación de escena pasa por el kit del atlas.** Los 7 botones (popup,
  navegación, go/no-go) son pastillas `Button_Primary/Secondary_*` con Hover y Pressed, en
  Inter-SemiBold; los paneles son `Panel_Modal_Dark` / `Panel_Modal_Light` 9-sliced. Antes eran
  `Image` de color plano con la fuente por defecto de TMP (que en este proyecto es **AmmoText**,
  no LiberationSans).
- `Module01PresentationBuilder` **movido** a `Module01/Scene/Editor/` para alcanzar el kit;
  `RideSafeUIPrefabBuilder.CreateKit()` extraído para compartir atlas y fuentes.
- El popup se agranda en px en vez de escalar su canvas (está a 0.0015 y el kit a 0.002), así el
  `ItemStage` y el pedestal no se mueven. Los botones del kit se adaptan solos; los paneles no,
  su multiplier va dividido.
- **Arreglado el 3D encima del popup**: el pedestal bajó a 26 cm de diámetro y el popup se
  deriva del borde proyectado del disco. Falló el test con el bug (440 > 385) y pasa con el
  arreglo. **Queda abierto**: el popup termina a −28.3° con el borde de pantalla en −30°; la
  salida medida es alejar el montaje de 1.12/1.15 m a ~1.40 m.
- Los tres botones del go/no-go quedaron **secundarios**: en una evaluación, un pill coral en
  `RoadReady` sugiere la respuesta antes de que el aprendiz lea el texto.
- Tests nuevos que guardan las reglas: `AssertOnBrand` (todo botón con pastilla, estados y
  fuente del kit) y `AssertPedestalClearsPopup`, más que la pregunta nunca salga vacía ni
  empiece por `Module1/`.

### 2026-10-06 — presentación conectada y módulo 0 parametrizable

- **Borrada la segunda copia de `PF_Module00_UI`**, que venía desde `faee601` y hacía que el
  Welcome no se apagara al pulsar Begin. Guard `RequireUnique` en el builder.
- Panel Welcome con solo el botón Begin: el logo vive en la puerta del garaje.
- `Module00SettingsSO` + `SO_Module00_TestSettings` (es-CO / bogota / ebike / subtítulos on).
  Con el asset en `Module01Experience._quickStart`, Begin entra directo al módulo 1; sin él
  corre el onboarding completo. Se acabaron los `"es-CO"` y `"ebike"` escritos en código.
- **Vehicle y Jurisdiction ya publican la elección en `Module01Context`**; antes se tiraban
  con `_ =>` y solo `StartWithDefaults` ponía `vehicle`. Elegir escooter en el módulo 0 corría
  las secuencias de la e-bike.
- `VideoSurface.texture` cableada de verdad, y el video se prepara antes de arrancar.
- El test de PlayMode entra **pulsando Begin** y exige que quede un solo UI de onboarding.
- Por la tarde: diseñado el scooter (§10). Sin aprobar y sin empezar. De paso quedó
  desmentido el «cero líneas de código» de la spec, y corregido lo de los 5 puntos
  «sobre el ebike real», que nunca estuvieron sobre nada.

### 2026-10-05 / 06

- Rama `dev` creada; la reestructura `DriveSafe → _Project` commiteada en 5 commits.
- Merge de `main`: integra TaskSequence y el tutorial de Cindy. `PF_Module00_UI` fusionado
  con UnityYAMLMerge salió corrupto; se tomó la versión de `main` entera.
- Arregladas las rutas del generador de prefabs: cierra el pendiente del "generador roto".
- Módulo 1 construido con TDD en 11 tareas: catálogo, graduador, entidad 3D, binding,
  contexto, inspector, recorrido, reporte, greybox, secuencias, go/no-go y director.
- Importado `garage v5.unitypackage` sin duplicar carpetas.
- Cambiados los 7 elementos con modelo real; perfil apuntando a `ebike.fbx`.
- Montada `RideSafe_Garaje_v5` con un script idempotente.
- 2 tests de PlayMode sobre la escena real: el módulo recorre las 6 zonas y reporta.
- Auditado el cableado de presentación: nada de lo visible está conectado.

### 2026-09-22

- Revisión de escena, navegación de módulos 00 y 01, 35 textos con I2, XR para Link,
  subtítulos con revelado por palabra, narración, pantalla de video, modos VR/PC,
  MeshColliders del garaje.

---

## 12. Diseños aplicados (resumen de los specs borrados)

Los specs y planes de `Docs/superpowers/` se borraron el 2026-10-27 porque ya estaban implementados; esta sección guarda lo que sigue importando (decisiones, porqués, contratos).
El texto completo, con el código de los planes, sigue en git: `git log --oneline -- Docs/superpowers` y `git show <commit>:Docs/superpowers/specs/<archivo>`. **Excepción:** los de 2026-10-26 (patineta y plataforma) nunca se commitearon, así que solo existen en este resumen.

### 2026-10-05 — Módulo 1 «Ready to Ride»

**Qué es:** el módulo responde dos preguntas antes de rodar: *qué debo preparar o evitar* y *qué partes del vehículo debo diagnosticar antes de decidir que está listo*. No hay conducción ni frenado: es selección, reconocimiento, diagnóstico y retroalimentación. Objetivo de esa iteración: jugable de punta a punta **en PC con mouse**, un solo vehículo (e-bike), multimedia de marcador de posición. VR y segundo vehículo entran sin rediseñar.

Ya está en otras secciones (no se repite): quién manda entre GDD y narrativa (§2), el motor `TaskSequence`, la modularidad por contexto, el enlace por nombre y la localización (§5), el catálogo (§6).

**Recorrido (contrato del flujo):**
- El aprendiz **nunca se mueve por su cuenta**: entre zonas, fade out → el rig se reposiciona en el ancla → fade in → arranca la voz. El mismo mecanismo sirve para la entrada al garaje y el salto al vehículo.
- Orden: Orientación → Cabeza → Ropa y calzado → Carga → «Revisar mis elecciones» → Comparación A → Video A → fade al vehículo → zonas del vehículo → decisión go/no-go → Comparación B → Video B → Reporte.
- En cada zona el objeto sale al frente rotando, con un popup arriba (nombre) y otro abajo (confirmación Sí/No). Al confirmar entra en la lista lateral, que solo muestra lo elegido.
- **No** devuelve el objeto a su sitio sin registrar nada y la zona sigue abierta. Un elemento añadido se puede quitar desde la lista mientras no se envíe la sección (`ChecklistView.RemoveItem` / `onItemRemoved`); volver atrás nunca borra elecciones previas.
- **Nada revela si va bien antes de enviar:** sin contador de aciertos, sin check verde, sin checklist completo a la vista. **El color nunca es la única señal** (icono, forma o texto además).

**Reglas de datos y de puntuación:**
- Cada elemento lleva su **categoría real** (Núcleo, Inapropiado, Opcional, Según condición), no un booleano.
- **Lo opcional no penaliza**, ni al elegirlo ni al omitirlo. El chaleco reflectivo solo es exigible si la condición es noche, baja visibilidad o lluvia; la escena es de día claro (§6).
- Se evalúan **dos envíos independientes** (personal y vehículo). El reporte separa, sin mezclar: núcleo acertados, núcleo omitidos, opcionales/condicionales «sin penalización falsa», inapropiados elegidos con su mecanismo de riesgo, componentes del vehículo requeridos elegidos y omitidos, no esenciales añadidos, y la decisión go/no-go.
- El `VehicleProfileSO` cubre los dominios V1–V6 de la narrativa (frenos, ruedas, dirección y estructura, luces y reflectivos, eléctrico y controles, respuesta ante falla) y referencia el modelo: sustituir el greybox por el FBX real no toca lógica ni datos.
- La decisión **go/no-go** entra porque está en los dos documentos (fila 8 de los dos checklists, *universal critical decision*).

**Paneles de `PF_Module01_UI` y su uso:** `Orientation` (explicación y ensayo con objetos neutros), `Preparation` (lista lateral persistente), `ReviewChoices` (cierre de la sección A con doble confirmación), `Diagnostic`, `Comparison` (tableros A y B, cuatro estados con icono+texto+forma), `Explanation` (video). Lo nuevo fue el inspector rotatorio con sus dos popups y el panel go/no-go.

**Criterios de «terminado» (siguen valiendo como regresión, en PC):** flujo completo sin intervención y consola en cero errores; cambiar idioma en el M0 cambia todo el M1; ningún texto visible en código; opcional sin penalización; el reporte distingue las cuatro categorías; los tests de binding pasan contra el prefab regenerado; cambiar `vehicle` en el contexto cambia de perfil sin tocar código (matizado en §5: hace falta `SelectVehicle`).

**Riesgos de revisión que el plan fijó** (cada uno tiene test): opcional elegido/omitido sin penalizar; repintar al cambiar idioma a mitad del módulo; quitar un elemento tras confirmarlo y antes de enviar no lo cuenta; prefab regenerado con nombres distintos falla en el test de binding y no en Play; contexto `vehicle` vacío o desconocido no carga una secuencia equivocada y registra el motivo.

**Fuera de alcance (sigue vigente):** los dos videos de revisión (hay `VideoTest.mp4`), transferencia cambiada (fase 2), gate de montaje y familiarización de controles (posterior y VR puro), telemetría completa, verificación con gafas.

**Decisiones abiertas de entonces:** el primer vehículo fue la **e-bike** sobre un cubo con colliders nombrados (resuelta). Siguen sin cerrar: quién genera los audios con `GenerateAudioFIle`, cuándo se retira `MenuRuntimeTextLocalizer` y cuánto conviven las dos versiones de Unity (§8).

### 2026-10-12 — Garaje v6 y las tareas de la reunión

**Qué se persiguió, y en este orden:** (1) sustituir el garaje v5 por el v6 en `RideSafe_Garaje_v5.unity` conservando la lógica y presentación del M1; (2) aplicar las ~40 tareas de la reunión (fuente: `carlos-rey-tareas-uiux-v3.md`). El orden importa: v6 resuelve solo dos pendientes que la reunión también pedía (objetos apoyados en la mesa, colocación a mano de los EPP); haciendo primero las tareas se habría tirado ese trabajo. Lo que no se pudo construir por falta de assets quedó **listado, no silenciado ni fingido**, en `Docs/Pendientes_Reunion_2026-10-12.md`. La bitácora de ese día está en §11.

**Hallazgos medidos que condicionaron el diseño:**
- **Paquete v6:** 942 MB, 436 assets con rutas `Assets/CITY/…`; 365 GUID ya existían (sobrescriben en sitio, incluido `scenas/Garage.unity`, de donde lee `Module01SceneBuilder.ArtScene`) y 71 eran nuevos. Esos 71 se **mueven desde Unity** a `_Project/Models/CITY/` (mover dentro del editor conserva el GUID); al final `Assets/CITY` queda vacío y se borra.
- **`Module01SceneBuilder.WorldRoots` quedó obsoleto** (19 nombres, v6 conserva 5; los 7 EPP pasaron a la raíz `epps`; aparecen `Camera` y `Main Camera`, que **no** deben pasar: la escena ya tuvo el bug de dos cámaras). Correr «Montar escena jugable» habría regenerado la escena perdiendo la presentación **y** dejándola sin EPP.
- **Por qué `ArrangeStations` dejó de colocar y escalar los EPP:** la fila flotante a 1,5 m y la normalización a 32 cm eran a la vez el bug «los objetos no se apoyan en la mesa», el de «escala 1:1» y lo que hacía enana a una linterna y gigante a un tornillo. v6 trae cada EPP apoyado (una `y` distinta por objeto). Conserva **solo** el ajuste del `BoxCollider` a los bounds reales, más un **volumen mínimo de clic** (la guaya y el teléfono son láminas de 2 cm, invisibles de canto pero con collider). Las anclas de zona sí se siguen colocando: son el punto de vista.
- **El vehículo era malla única:** no había sub-mallas que delinear; no se arregla en código, lo resolvieron después la e-bike despiezada (§11, 2026-10-21) y la patineta nueva. Mientras tanto el highlight iba sobre el marcador del punto.
- **Cero audio** en `Assets/_Project`: se construyó **el enchufe, no el contenido** (campo `AudioClip` en los datos, reproductor y silencio limpio con clip null). Cuando lleguen las voces se arrastran al asset sin tocar código.
- **Ya estaba hecho y no se reconstruyó:** los 3 botones de decisión (`RoadReadyButton`/`NeedsServiceButton`/`DoNotRideButton`), el billboard `RideSafe.UI.GazeFollower`, la plantilla `Docs/Guion_Modulo1_RideSafe_PLANTILLA.docx`, el fade `GuidedTour._fade` y `_videoComplete` en `Module01Experience` (que no se usaba y era el bloqueo de «Continuar»).
- **Conflicto de decisiones:** antes los 3 botones go/no-go eran secundarios a propósito (un pill coral en `RoadReady` sugiere la respuesta). La reunión pidió verde/ámbar/rojo y, por ser posterior, **mandó la reunión**; quedó anotado para que Charlie lo confirme o revierta.

**Diseño por fases (decisiones que siguen explicando el código):**
- **`Module01WorldSwap`** (no destructivo, sobre la escena abierta, en `Module01/Editor/`): verifica que no está en Play, abre la escena de arte en aditivo, borra de la de trabajo **lo que es mundo** y trae las raíces de arte salvo las cámaras. **La lista de mundo sale de la escena de arte, no se escribe a mano** (sobrevive a un v7 que reagrupe) y se compara contra toda la jerarquía, nunca «todo lo que no reconozco» (un objeto de lógica nuevo no debe desaparecer en silencio). Después: re-etiquetar entidades con `Module01SceneEntities` dejándolas **donde el arte las puso**, y reponer MeshColliders y rehornear (el bake es por escena y no viaja con el trasplante).
- **Inspector:** al presentar un item se apaga el objeto de mundo (si no, se ven dos: el original y la copia del pedestal) y se enciende al terminar. Al aceptar un EPP desaparece de la mesa; al quitarlo de la lista reaparece (lo hace `ZoneRunner`, que conoce el libro). Los `DisplayPrefab` sí se normalizan a `DisplaySize` (es una vitrina), los objetos del mundo no; una desproporción en la mesa es del FBX.
- **Vehículo:** ancla `vehicle` única en el centro del `piso` (el código ya estaba guardado tras `_tour.HasAnchor`); yaw por zona (`cockpit` de frente, `wheels` de costado, `visibility` por detrás) **derivados de los bounds y aproximados: necesitan ojo humano**; marcadores `!` colgados de la malla que viajan con el giro; clic valida y no hacer clic cuenta como omisión (`CoreOmitted`). El highlight usa shader URP propio porque `Outline.shader` de AutoHand es del pipeline viejo.
- **Estados del reporte:** se añadió `ItemStatus.AtRisk` (elemento deteriorado elegido, p. ej. `helmet_damaged`) para tener los 4 que pidió la reunión (correcto / incorrecto / omisión / en riesgo). `ConditionDependent` (el chaleco) no es «en riesgo» y se pinta neutro; `NotSuited` queda para la elección equivocada de otra naturaleza (el teléfono en mano). Pendiente de confirmar por Charlie.
- **Nota con rango:** capa de puntuación pura en `Scoring/` (sin Unity, hecha con TDD). Cortes: **≥75 aprobado** y desbloquea «Continuar al Módulo 2»; 50–74, 25–49 y <25 solo «Repetir Módulo». La nota se retiene hasta la pantalla de confirmación final (punto de no retorno).
- **Teatro de video:** «Continuar» bloqueado hasta el 100 % del video (botón no interactuable para que no parezca roto), entorno atenuado con un panel negro en la capa UI (debajo del video, encima del 3D), fade en M0→M1 y reposicionamientos, **sin botón de mute** (pausa y repetir se quedan). El teatro salió de `Module01Experience` a un componente reutilizable (`TheaterMode`) para los módulos 2–5.
- **UI:** el solapamiento del texto en español se mide en **unidades de canvas, nunca en píxeles de pantalla** (equivocarse en esto costó revertir un arreglo correcto); canvas a la derecha y abajo con `GazeFollower` colgado del checklist; descripción en tarjeta blanca con texto negro; H1/H2 en negrita; «Mi Elección» en un único panel sin la tabla de referencia duplicada.
- **Quest:** v5 ya iba en 370k triángulos con presupuesto de 150–350k; v6 sube. No se prometió APK instalado: se configura y mide, y cualquier bloqueo de toolchain se reporta.

**Pruebas (reglas que se mantienen):** EditMode con TDD para lógica pura (rangos, `AtRisk`, visibilidad por libro); EditMode sobre la escena para lo estructural (existen las 12 entidades, ninguna en `Module01_Spawned`, las `y` de los EPP siguen siendo distintas —si vuelven a ser iguales alguien los puso en fila—, una sola cámara); PlayMode entra **pulsando Begin**, no por atajo; capturas exigiendo marca de escritura nueva (una que solo comprueba que el archivo existe miente). Antes de lanzar PlayMode comprobar `EditorApplication.isPlaying`: era la causa de los «fallos intermitentes» del 2026-10-07.

**Fuera de alcance entonces:** voces y videos (no existen), highlight por sub-malla (no había), alinear la hoja de I2 del Drive (la original no está en el Drive y el relay no tiene API de celdas; se exportó lo que había para alinear a mano), APK en el visor.

### 2026-10-15 — Tutorial agnóstico

**Qué es y qué no es:** un **apoyo**, no un flujo. No tiene pantallas ni secuencias y no conoce los módulos: solo conoce **gestos** («seleccionar con el gatillo»). **Los módulos no se modifican** por existir el tutorial; pueden llamarlo con una línea cuando algo no se detecta desde fuera. Se rehízo desde cero: del viejo (`Systems/Tutorial`, sobre `TaskSequence`) solo se reutilizaron los modelos Touch Plus y sus poses; ese código se queda mientras `Garaje_Test` lo use (retirada pendiente, §4).

Qué hace, cuándo, dónde y las llamadas de módulo: ver §4 («Tutorial — agnóstico») y §11 (2026-10-15/16). Lo que sigue es lo que allí no está.

**Reglas de producto:**
- Dos disparadores: **primera vez de cada tipo de interacción** (interfaz u objeto 3D; control + resaltado + frase corta) y **atasco** (10 s sin clic con objetivos visibles; control + resaltado, sin texto). `Show` explícito muestra lo que pida; con el observador detenido (`Stop`) no hay nada automático pero `Show` sí funciona.
- **«Aprendido»** = primer **clic real** del usuario sobre un objetivo de ese tipo con el observador activo. Dura **toda la sesión** (también al repetir un módulo) y se reinicia al cerrar la app: las gafas se comparten y una apertura nueva es un usuario nuevo, así que **no se guarda nada en el dispositivo**. El atasco ayuda siempre, aunque el tipo esté aprendido.
- **Mano:** la dominante elegida en Comfort (`ComfortSettingsPanel.onStart`, UI compartida, no código de módulo); la derecha antes de elegir.
- **Evaluación:** con varias opciones se resaltan **todas por igual**; el tutorial nunca distingue la correcta.
- Un clic durante una pausa (`Stop`) no enseña: la primera interacción 3D con el observador detenido debe dar ayuda en la siguiente parte observada.

**Contrato técnico:**
- Código en `Assets/_Project/Systems/TutorialHelp/`, namespace **`RideSafe.Help`**. No puede ser `RideSafe.TutorialHelp`: desde un módulo en `RideSafe.*`, `TutorialHelp.Stop()` resolvería al namespace y no a la clase.
- Piezas: `TutorialGestureSO` (dato del gesto: control del Touch Plus, animación, clave I2, mano), fachada estática `TutorialHelp` (`Show`/`Stop`/`Resume`/`Pause`, resuelve el gestor por `ServiceLocator`; **sin tutorial en la escena todas las llamadas son inocuas**), `TutorialHelpManager` (uno por escena) sobre lógica sin `MonoBehaviour` (`HelpRules`, `HelpDirector`) para probarla sin escena, observador (`TargetScanner`, `ClickWitness`, `QuietDetector`, `HandTracker`), vista (`GestureHintView`, `TargetPulse`/`TargetHalo`, `HintCaption`) y componentes sin código `TutorialCue`/`TutorialPause`. `Stop`/`Resume` son un interruptor simple: gana la última llamada. `Resume` reinicia el contador de atasco.
- Ensamblados: `TutorialHelp` (runtime, **no depende de AutoHand**; referencia `Tutorial` y `Tutorial.Presentation` solo por los Touch Plus), `TutorialHelp.Editor`, `TutorialHelp.Tests`. Los términos I2 van con un script en `Localization/Editor/` porque I2 no tiene asmdef.
- Detección: objetivos cada 0,2 s (la lista 3D cada 1 s); interfaz = `Selectable` activo e interactuable con canvas visible (botón desactivado no cuenta); 3D = `Collider` activo con `IPointerClickHandler`. Tipo: bajo un `Canvas` es interfaz, si no 3D. Solo cuentan los **canvas en espacio de mundo** (un overlay no tiene posición a la que apuntar). Se excluyen manos, rayo de AutoHand y objetos del propio tutorial. Espera de 1 s tras aparecer objetivos antes de la ayuda de primera vez.
- El contador de atasco **no corre** con `VideoPlayer` reproduciendo, con un `AudioSource` no-bucle de más de 2 s (narración), sin objetivos visibles (fades, teletransportes) ni con el observador detenido; con video o narración tampoco sale la ayuda de primera vez (no hablar encima de la voz). Un audio largo que no es narración también pausa el atasco: aceptado; si molesta, `Stop()` local o ajustar el umbral.
- **Clic real:** `ClickWitness` en el propio objetivo, no en el módulo de entrada (`HideFlags.DontSave`, se retira al cerrar la escena). Se descartó leer el `AutoInputModule` porque no veía los clics de PC (`InputSystemUIInputModule`) ni los de las pruebas.
- Valores que **cambiaron al probar en la v5** (mandan los de §11): cono de visión 45° (el spec decía 35°) y alcance del rayo 3D 4 m (el spec decía 8 m).
- Visual: control abajo y a un lado de la mirada sobre `Panel_Dark_Base`; halo 3D Mint `#A9E2D4`; titileo 2D blanco → gris ≈85 % → blanco en ~1,6 s, sinusoidal, aplicado en el `CanvasRenderer` (no en el color guardado) y restaurado exacto; no interfiere con los estados del botón, que usan SpriteSwap, no color. Texto corto solo la primera vez y nunca repite lo que dice la pantalla. Un gesto que pide un botón que el Touch Plus no tiene oculta la vista y avisa, sin excepción.
- **Escena v5:** se añade la raíz `TutorialHelp` y se retira el `Tutorial` desactivado (con su segunda copia de `PF_Module00_UI`). No se toca nada del M0/M1, el rig de AutoHand (manos, `UIPointer`, `AutoInputModule`), XR ni la iluminación. Modo PC: `DesktopMode` existente; la simulación de entrada vive en pruebas/editor, no en la experiencia. Por eso hay un test de contrato: ningún componente del M0/M1 referencia al tutorial.

**Fuera de alcance:** cambios al M0 (orden Welcome → Language → Jurisdiction → Vehicle → Comfort, tipografía, título bilingüe, tarjetas EN/ES de `Garaje_Test`), práctica Point/Select previa al M0, y gestos distintos de «seleccionar con el gatillo» (p. ej. la puerta de familiarización con el manillar antes del módulo 2: el diseño los admite como datos, no se construyeron).

**Riesgos y cobertura:** si la heurística de «espera acción» falla en una pantalla, `Stop()`/`TutorialPause` ahí; coste en Quest (búsqueda cada 0,2 s, nada si está detenido; **rendimiento en Quest por medir**); titileo que resta contraste al texto (tono suave, ajustado con captura); versiones de Unity distintas (§8).

### 2026-10-23 — Foco al revisar un punto del vehículo

El qué, la técnica, el radio medido y los números están en §11 (2026-10-23). Aquí lo que allí no está.

- **Pidió la PO (Cindy):** se activa solo con un punto abierto y vuelve al elegir «Sí»/«No»; oscurece todo, **incluido el vehículo**; quedan a plena luz popup, pedestal y pieza. **Oscurecer, sin desenfoque** (eligió esa opción frente a desaturar y a desenfoque real). Ampliación del 2026-10-26: también en las **mesas de EPP**, «como con las partes de la e-bike y de la patineta»; mismo componente y radio (el objeto más cercano de cada mesa queda a 3,08/2,60/3,37 m, fuera del 1,6 m; `FocusDomeSceneTests.EveryTableObject_StaysOutsideTheBubble_AtItsStation`).
- **Por qué una esfera y no `TheaterMode`:** el teatro es un panel negro en la capa `UI` pintado por la `UI Camera` superpuesta, lo que tapa también el pedestal, y solo funciona con esa cámara apilada en la de PC; la del visor pinta todo en una pasada. **Por qué no desenfoque:** `Mobile_RPAsset` del Quest no tiene textura de profundidad ni copia de la imagen, y el fondo borroso en VR incomoda (el ojo intenta enfocar y no puede).
- **Cómo funciona (invariante de la técnica):** esfera de Unity vista desde dentro, centrada en la cabeza, material negro semitransparente. Lo más lejano que el radio queda oscurecido; lo cercano no, porque pedestal y pieza son opacos (escriben profundidad y la pared de la esfera no pasa la prueba de profundidad donde ellos están) y popup/interfaz son transparentes y se dibujan después. Geometría real: correcta en estéreo, independiente de qué cámara pinta qué.
- **`FocusDome`** (`UI/Runtime`, `RideSafe.UI`), reutilizable junto a `TheaterMode` para los módulos 2–5. API como `TheaterMode`: `SetOn(bool)` con fundido, `SetOnImmediate`, `IsOn`, `CurrentAlpha`, `ConfigureForTests`. Campos: `_renderer`, `_head` (si vacío, `Camera.main` en cada `LateUpdate`), `_radius`, `_dimAmount` (.88), `_fadeSeconds` (.45). Sigue la posición de la cabeza (la rotación da igual); escala `2 × _radius` (la esfera mide 1 m de diámetro). Opacidad por `MaterialPropertyBlock` (`_BaseColor.a`), sin instanciar el material; con alpha 0 apaga el renderer (no cuesta nada).
- **Fundido, pedido explícito de la PO: nunca de golpe.** Alpha con *smoothstep*, **tiempo no escalado** (una pausa no lo congela), y si se responde mientras aún oscurece, la salida **arranca del alpha de ese momento** (no salta al máximo ni a 0). Solo `SetOnImmediate` cambia sin fundido (montaje y tests).
- **Material `M_FocusDome`** (`UI/Materials/`): URP Unlit, Transparent, Alpha, Render Face *Back*, **render queue 2950** (después de lo opaco, antes de la cola 3000 donde están los canvas). Con 3000 la esfera, centrada en la cámara, se ordenaría la última y oscurecería el popup. Es lo mínimo que permite URP (`_QueueOffset` −50…50).
- **Integración:** `Module01Experience._focus` (opcional, sin asignar no hace nada). Se enciende con `_inspector.Presenting`, se apaga con `Accepted`/`Declined`/`Dismissed`. Montaje idempotente en `Module01SceneComposition`: objeto `FocusDome` bajo `Module01_Presentation`, sin collider ni sombras.
- **Radio: medido, no supuesto.** Debe quedar entre el punto más lejano del pedestal/popup y el más cercano del vehículo en cada zona; el caso crítico es la cabina (la rueda delantera se acerca bastante más que los 2,7 m del centro). Un test lo vigila.
- **Efecto conocido:** el suelo se oscurece a partir del radio y se ve un círculo oscuro bajo el pedestal, bajo la línea de mirada. Si molesta: dos o tres esferas de oscuridad creciente (solo si la PO lo pide).
- **Fuera de alcance / pendiente:** llevar la presentación del M1 (popup, pedestal, interfaz y video) a la cámara del visor (hoy cuelga de `DesktopMode/Desktop Camera`, que el modo VR apaga), por lo que el foco solo está validado en PC; desenfoque, desaturación y suavizado del borde.
- **Pruebas:** `FocusDomeTests` (fundido por pasos intermedios, apagar a mitad parte del alpha actual, el renderer sigue encendido durante la salida, sigue a la cabeza), geometría contra la v5 en las zonas de ambos vehículos con su giro, material (cola 2950, cara trasera, transparente) y PlayMode (se enciende al abrir, se apaga tras Sí/No). Capturas de cada zona antes de dar por terminado.

### 2026-10-26 — Patineta nueva (`E_Scooter`) y su punto «Plataforma»

Resultado y números en §11 (2026-10-27). Aquí el porqué y los contratos.

- **Qué se pidió:** cambiar `scooter.fbx` por `E_Scooter.fbx` (arte, `4537635`) en M0 (vitrina), M1 (punto de exhibición, gira por zona y se delinea como la e-bike) y build (la vieja sale de v5). Y dar al scooter **su propia lista de revisión**: los 5 puntos de hoy + «Plataforma y fijaciones». Escala ×1.4 (la del artista en `Garage`; la PO la ve realista, aunque es ~15 % mayor que un patinete real). Código limpio y SOLID.
- **Qué pide la documentación:** narrativa v2.0 §4.8.2 (checklist del e-scooter de pie) y §4.7 (e-bike y e-scooter usan mapas de componentes y listas **separados**). Se amplía la decisión de Charlie del 2026-10-07 («mismos items»): los cinco se comparten y el scooter suma `point_deck`. El grupo «Estado general» (golpes, cables, alerta) **no es un punto** (es un vistazo) y «Decisión» es la decisión final.
- **Modelo (medido en el FBX):** `cuerpo` (hijos `llanta_tracera`, `soporte`) y `Manubrio` (2 materiales `SCOOTER_mat`/`Pantalla_Mat`; hijos `llanta_delantera`, `freno_iz`, `freno_de`). Eje largo en **Z local** y morro en Z alta (el viejo era X). **Sin faro ni batería propios** (la batería va dentro de `cuerpo`).
- **Mapa de piezas:** `point_steering` → `Manubrio` (contorno de su malla propia, sin hijos); `point_brakes` → `freno_iz`+`freno_de`; `point_wheels` → `llanta_tracera` (primera: lleva la esfera)+`llanta_delantera`; `point_deck` → `cuerpo`; `point_electrics` y `point_lights` sin pieza, con «!».
- **Zonas:** el scooter recorre **cuatro** (`cockpit` → `wheels` → `deck` → `visibility`); la e-bike sus tres. `deck` es un `ZoneSO` nuevo con solo `point_deck`, listado solo por el perfil del scooter. Giros (el aprendiz mira a −Z, el morro está en +Z): 0° / de costado / tres cuartos trasero para ver la superficie / 180°. Los afirma `VehiclePartsTests` desde la geometría y se confirman con capturas (valores finales en §11).
- **Decisiones de diseño por unidad:**
  - `VehicleProfiles` (editor) es **la única lista de perfiles** para las herramientas de editor. Antes `Module01SceneEntities`, `Module01VehicleWiring` y `Module01VehicleStaging` cargaban las rutas a mano y dos de ellos solo la de la e-bike: por eso las zonas del scooter no habrían tenido entidades.
  - `Module01Greybox` sigue siendo la fuente de los datos; cada perfil declara sus zonas.
  - Los *mounts* dejan de suponer que el eje largo es X: toman el eje horizontal más largo de la caja local, válido para cualquier FBX futuro.
  - `VehicleStage` **oculta** un punto que no pertenece al perfil encendido (antes solo avisaba y lo dejaba colgando). Si el punto sí es del perfil, seguir avisando cuando falte el *mount* es correcto.
  - `InspectionHighlight` pone el material en **todas** las submallas (antes solo la primera; afectaba al `Manubrio` y ya afectaba a la `pantalla` de la e-bike).
  - `Module00ShowroomSetup`: `DisplayCopy` conserva la escala del vehículo (×0,6 sobre la que trae, no 0,6 fijo) y `RefreshDisplayCopies` halla la copia vieja por la referencia que guarda la vitrina, no por nombre (con el nombre nuevo dejaría `scooter (display)` huérfana).
- **Textos:** `M1/Point_Deck` «Plataforma y fijaciones» / «Deck and fasteners»; `M1/Point_Deck_Risk` «Una plataforma agrietada o con tornillos flojos puede ceder bajo tu peso.» / «A cracked deck or loose bolts can give way under your weight.»; `M1/Zone_Deck` «Plataforma» / «Deck». Van en `Module01UiTerms` y `Docs/Module1_I2.csv`. Sin locución todavía: `ItemInspector` sigue en silencio si no halla el mp3.
- **Escena v5, regla:** todo cambio se hace corriendo los comandos de menú (son la fuente de verdad), nunca a mano. Orden: instancia de `E_Scooter` ×1.4 → borrar `scooter` y sus *mounts* → «Crear datos de la primera pasada» → «Etiquetar entidades» (nace `module01.deck.point_deck`) → montar punto de exhibición y cablear vehículos → rehacer la copia de la vitrina. Después, `scooter.fbx` solo lo usan `Garage` (arte) y `RideSafe_Garaje_Test`, ninguna en la build; `Garaje_Test` no se toca.
- **Comprobaciones de regresión que fijó el plan:** patineta → bici → patineta debe volver a mostrar `point_deck` en el scooter; un FBX de un solo material mantiene un solo material de contorno; repetir los comandos de escena no duplica `E_Scooter` ni copias de la vitrina; la e-bike no gana `mount_point_deck`; el reporte del scooter lista seis puntos y el de la bici no incluye `point_deck`.
- **Fuera de alcance:** grupos de la e-bike que faltan según §4.8.3 (cadena y pedales, sillín y tija), «Estado general» como punto, locución de `point_deck`, `RideSafe_Garaje_Test` y su builder (`Module00TestSceneBuilder`), y las secuencias de zona (`Module01Sequences`), que ni el runtime ni la escena usan.
