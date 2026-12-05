# Módulo 1: correcciones de la revisión de diseño e-bike (24-nov). Plan de implementación

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** aplicar las correcciones de UI, experiencia, textos y código de la revisión «RideSafe - Módulo 1 - Revisión de diseño e-bike». Las que exigen modelado 3D quedan fuera y se entregan como lista al artista.

**Architecture:** son cambios acotados sobre el flujo existente de Módulo 1 (rama `dev`).
- Los textos van por los builders de I2 (`Module01MeetingTerms`/`Module01UiTerms`) y después a `I2Languages.asset`.
- El cambio grande es el marcador de inspección: aro azul, foco con nombre y contorno azul, y ✓ con contorno cyan translúcido. El feedback va por el SoundSystem existente y la háptica del tutorial (Observer + Adapter). Se hace dentro de `InspectionMarker` e `InspectionHighlight`, con una interfaz nueva y pequeña para el nombre al apuntar (ISP).
- La escena `RideSafe_Garaje_v5` se actualiza en sitio con un builder nuevo, `Module01Review1130`, con el patrón de `Module01Meeting1111`/`Module01LayoutFixes`: el builder es la fuente de verdad y aplica en sitio.

**Tech Stack:**
- Unity **6000.5.4f1**, baseline fijo del proyecto (`ProjectSettings/ProjectVersion.txt`, desde `95933f91`)
- URP
- AutoHand XRPlayer + OpenXR (`OpenXRLoader`; corregido 2026-12-04)
- TextMeshPro
- I2 Localization
- NUnit (Unity Test Framework)
- Editor bridge `Temp/ridesafe-cmd.txt` para compilar, ejecutar menús y sacar capturas

**Spec:** `Docs/RideSafe - Módulo 1 - Revisión de diseño e-bike.docx.pdf`, del video de la versión del 24 de noviembre. Las marcas de tiempo (mm:ss) de cada tarea remiten a ese documento.

**Revisión v2 del plan (30-11, PO):**
- lenguaje de inspección azul/cyan «limpio y tecnológico»;
- sin `Heartbeat`;
- sin partículas en la inspección;
- selección de EPP neutral;
- SFX por el SoundSystem existente;
- háptica solo en acciones confirmadas;
- UI de inspección mínima (encabezado con progreso, aros y etiquetas);
- sin puntuación numérica nueva.

Sustituye las decisiones «Mezcla» (contorno) y «no tocar los efectos» de la v1. Unity 6000.5.4f1, baseline fijo del proyecto.

**Revisión v3 del plan (30-11, PO):**
- se añade «Visual System & Interaction Grammar — RideSafe M1» (G1–G16);
- callouts técnicos;
- encabezado `02 / 06`;
- ficha contextual al lado;
- sin respiración ni animaciones simultáneas;
- tokens compartidos;
- QA con prueba de 2 s;
- skills por fase.

**Revisión v4 del plan (30-11, PO). Plan aprobado.**
- La gramática se reinterpreta como **convergencia** de tres capas: manual = identidad; UI aprobada = sistema base; gramática = capa funcional e interactiva.
- G16 pasa a «Reglas de convergencia».
- El azul/cyan se define como **capa técnica de inspección**, con usos permitidos y prohibidos.
- G2 no sesga decisiones evaluadas: «Sí» y «No» del pedestal con el mismo peso; la navegación de EPP es secundaria.
- Regla de un solo foco (G1).
- La ficha contextual solo se recoloca con un problema demostrado.
- Microcorrección v4.1: regla de equivalencia perceptual de «Sí»/«No» en G12, validada también en Quest.

**Base del código:** `origin/dev` @ `03c23e71` (30-11, 13:20). Incluye `e9125bb2` (23-11, cambios de la reunión del 19-11). El video del 24-11 que revisa el documento ya llevaba `e9125bb2`, así que la revisión **reacciona a esos cambios**. `03c23e71` llegó después del video.

## Estado de partida (lo que ya trae `dev`)

| Área | Cómo está hoy | Consecuencia para este plan |
|---|---|---|
| Marcador | Punto naranja relleno de unos 9 cm, `RawImage` con textura dibujada por código (`InspectionMarker.EnsureDot`, `DotTexture`), latido doble (`Heartbeat`), a 5 cm de la pieza (`DotLift`). Caja de clic de 10×10 cm | T4 parte del `Dot`, no de la «!». El `Heartbeat` **se elimina** (v3: sin respiración, el aro pendiente queda quieto). La caja se queda en 10×10 |
| Contorno | Apagado al empezar; sale **al apuntar** (`InspectionHighlight.SetFocused` ← `FocusChanged`) y en verde lleno al revisar | T6 (v2): contorno azul fino **solo en la pieza enfocada**; lo revisado, ✓ con contorno cyan fino y translúcido |
| Puntos | La dirección se pasó al **centro** de `tenedor` (`RemountSteering`): es lo que la revisión ve «entre los radios». Los mounts guardados **ya no cuadran** con `VehicleProfiles.Mounts` | T7 no recalcula desde `Mounts`. Coloca cada mount en una fracción de la caja **de su pieza**, generalizando `Module01VehicleStaging.MountOnPartCenter` |
| Podio de la transmisión | `PF_Podium_Drivetrain_Ebike`: `cadena`, `plato_grande`, `plato_pequeño` y pedales | T7 delinea esos nombres en el podio |
| Vista del vehículo | De costado desde el principio (bici 0°) | En la cabina se ve una sola maneta; «ambas manetas» las da el podio de frenos |
| Subtítulos | 25° bajo la mirada (antes 17°) y **siempre encima de todo** (`SubtitleView.DrawOnTop`) | T12 sigue siendo necesaria: a 25° y 2 m caen sobre las ruedas, y ahora nada los tapa |
| Logo de la pared | 30 % más pequeño, con el borde de abajo a 1,75 m (`ShrinkWallLogo`) | T10 mide sobre el logo nuevo |
| Efectos (`ExamFeedback`, 30-11) | Chulito, destellos y RightExam sobre el pedestal **cada vez** que algo entra en la lista, bueno o malo, también en los puntos del vehículo. X y WrongExam al reprobar | T6b (v2): fuera chulito y partículas de la selección y la inspección; se queda la X del fallo de sección. El SFX va por T6c |
| Textos | «Tote abierto» ya cambiado. «cachucha» tiene audio nuevo, pero el texto sigue en minúscula | T1 sin cambios; el audio de la gorra no se regenera (ver T1) |
| Sonido | `SoundEnviorementManager` (singleton, `DefaultSounds` → `ScriptableSoundData` en Resources) existe, pero **no está en v5**; la mayoría de sus SO apuntan a clips que faltan. Háptica: `IHapticFeedback.TryPulse` del tutorial (AutoHand) | T6c y T6d lo reutilizan sin manager nuevo |
| Puntuación | La sección de EPP ya muestra «Puntaje: N» (PO 04-11); el vehículo no muestra puntos (cliente 19-11) | **No se añade puntuación numérica en ningún sitio**: los pesos siguen sin definir (p. ej. el 15 de la chaqueta reflectiva). Lo que hay no se toca |
| `SafetyItemSO` | Nuevos `_essentialIn` / `_essentialWeight` por jurisdicción | T11 añade campos al mismo archivo; fusión trivial |

## Global Constraints

- **Gramática visual:** toda tarea de UI cumple «Visual System & Interaction Grammar — RideSafe M1» (abajo):
  - manual de marca = identidad;
  - UI aprobada = sistema base, que se conserva;
  - gramática = capa funcional e interactiva.

  Un componente aprobado no se rediseña para adaptarlo a la gramática (G16).
- **Decisiones evaluadas:** nunca se usa jerarquía visual, color, animación, audio o posición para sugerir la alternativa correcta (G2).
- **Unity 6000.5.4f1, baseline fijo del proyecto.** Todo se valida sobre esa versión:
  - compilación;
  - EditMode y PlayMode;
  - validación visual;
  - builds Android/Quest 3;
  - serialización de ProjectSettings;
  - Package Manager;
  - los ajustes de OpenXR.
- **No se adaptan ni se revierten ProjectSettings** para mantener compatibilidad con otras versiones. Si 6000.5.4f1 vuelve a serializar alguno de estos archivos, se revisa el diff, pero **6000.5.4f1 es la fuente válida**:
  - `ProjectVersion.txt`
  - `ProjectSettings.asset`
  - `PackageManagerSettings.asset`
  - los ajustes de OpenXR
  - `packages-lock.json`
- **XR (corregido 2026-12-04):** el loader activo es **`OpenXRLoader`** (sin paquete Oculus desde ff43a4d6), con AutoHand. No se toca la configuración XR; `OpenXRPackageSettings.asset` no se commitea si su diff es solo reserialización. `com.unity.xr.openxr` está en el manifest, pero no se activa como loader ni se encienden perfiles de interacción. Si se reserializan sus ajustes, solo se revisa el diff.
- **Sin modelado 3D ni assets 3D nuevos.** Se pueden usar las mallas existentes para contornos y resaltados.
- **Sin puntuación numérica nueva.** Los pesos siguen sin definir.
- **Seis puntos en la e-bike, cinco en la patineta**, según la revisión más reciente.
  - El guion `Docs/Guion_Modulo1_RideSafe_PLANTILLA.docx` todavía dice «los mismos cinco chequeos para bicicleta y patinete», sin transmisión.
  - La transmisión la añadió el cliente para la bici el 11-11 (`Docs/memory.md`, «Patineta = bici menos el kit de arrastre») y la revisión del 24-11 la mantiene. Narratives v2.0 §4.8.3 también la incluye («Chain, cranks, pedals, and gears»).
  - **Hay que actualizar el guion**; es tarea del equipo de contenido, no de código.
- **El color nunca es la única señal**: cada estado cambia también de forma, trazo o escala.
- **Sonido sin manager nuevo:** solo `SoundEnviorementManager`. Háptica solo en acciones confirmadas.

- **Rama:** el código de Módulo 1 vive en `dev`; en `main` y en `Feature/trafficSystem` no está. Se trabaja en una rama `fix/m1-revision-ebike` creada desde `dev` (Tarea 0).
- **Pruebas:** la PO corre las suites. El ejecutor escribe y actualiza los tests, compila y aplica los builders, pero **no** corre EditMode ni PlayMode salvo que ella lo pida. Al cerrar cada fase se le dice qué suites correr.
- **Revisión por fases:** al terminar cada fase se para y se reporta con capturas desde la vista del usuario. No se dice que una pantalla «se ve bien» sin captura.
- **Commits:** solo cuando la PO lo pida. Nunca se commitean lightmaps.
- **Textos:** van primero a `Assets/Resources/I2Languages.asset` a través del builder `.cs`, porque re-ejecutar el menú sobrescribe el asset. Las voces se regeneran después con `Tools → Cachacos → GenerateAudio` o `M1ItemAudioBatch`, que reutiliza esa clase.
- **No regenerar desde `Module01DemoSetup`:** `Module01DemoSetup` lee `Data/PresentationTexts.txt` y sobrescribe I2. Si se toca un texto que también está en ese archivo, se corrige en los dos sitios.
- **Producto:** no se alteran las manos de AutoHand ni el UIPointer.
- **Escena compartida con el artista:** el artista edita `RideSafe_Garaje_v5` directamente.
  - Nunca re-ejecutar «Colocar los EPP como en la escena de arte».
  - Nada de heurísticas amplias sobre toda la escena: los cambios por nombre exacto y con un diagnóstico de solo lectura antes.
- **Código:** principios SOLID, clases de una responsabilidad, métodos cortos y nombres claros, sin copiar y pegar. Comentarios en español, como el resto del módulo.
- **Las fotos se rehacen:** tras tocar modelos o encuadres de piezas hay que volver a correr «Fotografiar las piezas…» (`VehiclePartRenderer`) y «Fotografiar EPP» (`EppThumbnailRenderer`) con v5 abierto, fuera de Play.

## Visual System & Interaction Grammar — RideSafe M1

**Objetivo:** que la experiencia se sienta como **«RideSafe convertido en un simulador profesional»**. No debe sentirse como una UI corporativa estática, ni como un HUD futurista genérico, ni como una interfaz cyberpunk, ni como un conjunto de pantallas diseñadas por separado.

El manual de marca, las interfaces aprobadas y la gramática tecnológica **no compiten: trabajan juntas**, cada una en su capa.

| Capa | Qué es | Qué define |
|---|---|---|
| **1. Manual de marca RideSafe** «Florida Dusk» v2.0 (`Docs/design/RideSafe_Brand_Identity_Manual_vF.pdf`) | **Identidad visual del producto** | Colores de marca, tipografía, tono, contraste, personalidad («calm, alert, capable, precise and human») y uso del logo |
| **2. Interfaces ya aprobadas por el cliente** (`PF_Module01_UI`, `UIBuilderKit`, reglas de la PO en `Docs/memory.md` §11) | **Sistema visual base** | Layouts, composición, estructura de cards, posición de botones, jerarquías y componentes. Se conservan salvo un problema **demostrado** de usabilidad, legibilidad, interacción o confort VR (G16) |
| **3. Gramática tecnológica** (esta sección) | **Capa funcional e interactiva** | Callouts, líneas de conexión, outlines, markers, estados de inspección, progreso, motion, feedback contextual, háptica, SFX y jerarquía visual |

El carácter tecnológico sale **de la precisión visual y del comportamiento**, no de llenar la pantalla de azul. Cada elemento técnico existe porque comunica información.

El producto no cita ni copia referencias externas: ningún texto, nombre ni asset de terceros entra en la UI.

### G1. Jerarquía espacial y un solo foco

| Zona | Qué va |
|---|---|
| **CENTER** | Objeto e interacción: vehículo, EPP, pedestal, aros. Lo más limpio posible: sin UI persistente; solo el aro, el callout del enfocado y los outlines, sobre su pieza |
| **TOP / periférico** | Sección y progreso. En el vehículo, el encabezado de inspección (G4). En EPP no hay encabezado persistente: el cliente pidió quitar los carteles de estación (00:48) |
| **BOTTOM** | Instrucciones y subtítulos **temporales**. La instrucción de EPP sale una vez (T9) y va encima de la franja de subtítulos, sin solaparse |
| **SIDE** | Ficha contextual al inspeccionar (G9). En EPP, la lista «Elementos seleccionados» que ya existe |

**Un foco claro de atención.** Nunca se juntan a la vez panel, checklist, instrucción, contador, subtítulo, popup, callout y varios markers animando. Reglas de coexistencia, que ya cumple casi todo el flujo actual (`Module01Experience.Update`) y que se mantienen:

| Estado | Visible | Oculto |
|---|---|---|
| Pedestal o ficha abierta | La ficha y su objeto | Instrucción, lista lateral, navegación y aros (`SetObscured`) |
| Inspección del vehículo sin foco | Encabezado con progreso y aros quietos | Lista lateral (G10) |
| Inspección del vehículo con foco | Lo anterior y un solo callout | — |
| BOTTOM | Como mucho **un** texto temporal a la vez además del subtítulo: la instrucción de EPP, una vez | — |
| Animación | Como mucho **un** elemento animando (G8) | — |

### G2. Una acción visual primaria por estado, y sin sesgar decisiones evaluadas

> Una sola acción visual primaria por estado **no significa que todos los estados deban tener un botón Primary**.

> **Una decisión evaluada nunca utiliza jerarquía visual, color, animación, audio o posición para sugerir cuál alternativa es la correcta.**

| Estado | Primary | Secundaria / neutral |
|---|---|---|
| Orientación | «Iniciar» | Repetir audio |
| Elección libre de EPP | **Ninguna**: la acción dominante es interactuar con los objetos | «Siguiente estación» y «Estación anterior» son **navegación secundaria**. No se usa coral para invitar a saltarse la inspección |
| Pedestal de EPP (**decisión evaluada**) | **Ninguna** | «Sí» y «No» con el **mismo peso visual**: estilo neutral, mismo tamaño, sin animación distinta. El orden y la posición son los aprobados |
| Revisar elecciones | Confirmar | Seguir eligiendo |
| Inspección del vehículo (ficha de un punto) | Confirmar revisión | Cerrar |
| Felicitaciones / Retry / cierre | «Continuar», «Intentar de nuevo» o «Continuar al módulo 2», según el estado | «Repetir módulo» en el cierre |

- En el pedestal de EPP, «Sí» y «No» suenan con la **misma familia de SFX y volumen parecido**: «Sí» con `ItemAdded`, «No» con `UiSelect`. Ninguno es el sonido de acierto. También vibran **igual** (G12, T6c, T6d).
- El ejecutor verifica esta tabla contra `PF_Module01_UI`. Cambiar «Sí» de Primary a neutral, o la navegación de coral a secundaria si hoy lo usa, es una **excepción justificada** de G16: un problema de interacción, porque sesga una evaluación. Se hace solo en el estilo del botón, sin mover el layout.

### G3. Callouts técnicos de inspección

Al entrar en foco: **aro → línea conectora → etiqueta**, y el outline de la pieza.

```
○────── Dirección del manubrio
       │
       └─ outline técnico de la pieza
```

- **Línea:** fina, de 1,5 mm, `ElectricBlue`, con **un quiebre como máximo** (30 mm a 45° y 20 mm en horizontal). Apunta hacia fuera del centro del vehículo, para no tapar la pieza ni el CENTER.
- **Etiqueta:** el nombre exacto de la comprobación, en píldora Beam Navy con texto Clear White (marca) y rol *Label* (G11).
- **Quién la muestra:** solo el elemento enfocado. Al perder el foco desaparece.
- **Al completar:** `✓` + outline cyan discreto. Sin callout, sin partículas, sin flashes y sin efectos celebratorios durante la inspección.
- **Implementación:** dos `UnityEngine.UI.Image` y una TMP en el canvas del propio marcador, sin malla nueva (T5).

### G4. Encabezado de inspección

Durante la inspección no se muestra el checklist completo.

```
INSPECCIÓN PREOPERACIONAL                02 / 06
▬▬▬▬ ▬▬▬▬ ▭▭▭▭ ▭▭▭▭ ▭▭▭▭ ▭▭▭▭
```

- **Contenedor:** el cartel ya aprobado (`StationInstruction`: caja Beam Navy `Panel_Modal_Dark` con la marca inline). **Se conserva como está.** La capa técnica se integra dentro: contador y barra.
- **Título:** el término I2 va en sentence case («Inspección preoperacional»); las mayúsculas las pone el estilo. Va en rol *Meta*.
- **Contador:** `{0:00} / {1:00}`, en rol *Numeral*. `{1}` sale de la zona: 06 en la bici, 05 en la patineta.
- **Barra:** un segmento por punto, 4 px de alto y 4 px entre segmentos. Revisado = relleno `ResolvedCyan`; pendiente = borde `PendingBlue`. Es progreso técnico de inspección, uso permitido de la capa técnica (G6).

### G5. Paneles y cards: se conserva lo aprobado

- Las cards y paneles aprobados **conservan su estructura, composición, distribución de botones, paleta y estilos**: botones centrados fuera de la caja (PO 16-10 y 29-10), paneles claros, cajas de título navy, card grid de EPP (04-11), mi elección y resumen.
- La gramática **no impone** otra posición de botones ni otra estructura de card.
- Lo que la gramática aporta alrededor:
  - motion de entrada y salida (G7);
  - jerarquía y foco (G1, G8);
  - feedback contextual (G12).
- Los elementos **nuevos** (encabezado con progreso, callout, ficha contextual si hiciera falta) siguen el manual de marca y el kit aprobado: mismo padding (`k_Pad`), divisor (`UIBuilderKit.Divider`) y estilos de texto.

### G6. Lenguaje visual

**UI de marca** (paneles, cards, botones, navegación, textos): paleta RideSafe.
- Beam Navy `#002554`, Clear White `#F8FAFC` y Coastal Mist `#E7EEF4` como base.
- Night Ink `#000000` / Word Navy `#07335F` para el texto sobre claro; blanco sobre navy.
- Dusk Coral `#FF6042` **solo** para acciones principales y énfasis. Nunca como estado.
- Proporción de referencia del manual: 50 % blanco/niebla, 35 % navy, 10 % ink y 5 % coral.

**Capa técnica de inspección** (azul/cyan: `PendingBlue`, `ElectricBlue`, `ResolvedCyan`). **No sustituye la paleta RideSafe.**

| Se usa **solo** en | **No** se usa en |
|---|---|
| Aros y markers | CTA principales |
| Outlines | Logos |
| Callouts y líneas conectoras | Fondos generales |
| ✓ de revisado | Cards estándar |
| Progreso técnico de inspección (barra de G4) | Botones de navegación |
| Indicadores directamente asociados al estado de una pieza | Textos largos y decoración sin función |

**Apariencia buscada:** limpia, técnica, precisa, ordenada, profesional, industrial y discreta.

**Se evita:** neón excesivo, glow fuerte (el halo del outline es mínimo; ver la especificación), partículas decorativas, grids, hexágonos, chevrones de alarma, animaciones gratuitas, exceso de HUD, estética arcade o cyberpunk, degradados ornamentales y sombras paralelas.

### G7. Gramática de movimiento

| Movimiento | Tiempo | Curva |
|---|---|---|
| Entrada de panel | **200 ms**, fade + escala .96 → 1 | ease-out |
| Salida de panel | **140 ms**, fade | ease-in |
| Callout y outline | **150 ms** | ease-out |
| Línea conectora | revelado de **180 ms**, del aro hacia fuera | ease-out |
| Etiqueta | entra a los 100 ms de la línea, en 120 ms; sale en 120 ms | — |
| Cambio de estado del aro | **150 ms** | ease-out |
| Aro → ✓ | **180 ms** | ease-out |

- Sin flashes, sin partículas, sin rebotes y sin overshoot. El manual pide «avoid rapid pulses, flashing and aggressive acceleration». Por eso **no hay latido ni respiración**: el aro pendiente está quieto.
- El motion de paneles **se añade a los paneles aprobados sin cambiar su diseño**, en el `ModuleUI.Show/HideAll` que ya existe.
  - `ModuleUI.Current` cambia al instante.
  - Durante la salida se bloquean los clics.
  - En los tests, `ModuleUI.InstantTransitions = true`.

### G8. Jerarquía del foco

Con un elemento enfocado:
- su aro, su callout y su outline ganan prioridad;
- los demás aros pendientes bajan a **alfa .45**, y los ✓ y outlines revisados a **×.5**: siguen visibles pero atenuados;
- **nunca hay dos elementos animando a la vez**: solo anima el que entra en foco, y el que lo pierde y el atenuado cambian al instante.

**Implementación:**
- `IInspectionCue.SetDimmed(bool)`.
- `ZoneRunner` escucha `FocusChanged` de sus entidades y atenúa a las demás.

### G9. Ficha contextual de inspección

- Al abrir una inspección el componente **sigue visible** y la ficha va **al lado**, no encima: explica qué revisar y ofrece la acción del estado (G2) sin ocultar el vehículo.
- Es la ficha emergente **aprobada** de `ItemInspector`. **No se rediseña.** T9b primero **verifica** con capturas si hoy tapa el objeto o queda a más de 20° de él.
  - Si no hay problema, no se toca.
  - Si lo hay (problema demostrado de legibilidad o confort, G16), solo se recoloca a la derecha del modelo, con 4 cm de aire, conservando su diseño.

### G10. Progreso

- Compacto: `02 / 06` más la barra de G4. No se listan los seis puntos de forma permanente: la lista lateral se oculta durante la inspección del vehículo.
- Es un cambio de composición sobre lo aprobado, pero lo pide la revisión del cliente (UI mínima) y la PO lo aprobó. Excepción documentada en G16.
- El resumen final «Inspección preoperacional» sí muestra las seis cards: es la evaluación, no el progreso, y conserva el card grid aprobado.

### G11. Tipografía

- **Estilos aprobados del kit:** se conservan en sus componentes.
- **Elementos nuevos:** siguen el manual. Manrope para títulos, números y botones; Inter para cuerpo y etiquetas; **UI mínima de 16 px**.

| Rol | Estilo | Uso |
|---|---|---|
| *Meta* | Inter SemiBold **16**, mayúsculas, tracking +8 % | Título del encabezado de inspección y metadatos nuevos |
| *Numeral* | Manrope Bold **22** | Contador `02 / 06` |
| *Title* | `H1` / `H1OnDark` del kit (aprobados) | Títulos de panel |
| *Body* | `Body` / `BodyOnDark` 16 del kit | Contenido |
| *Label* | Inter SemiBold **16** | Etiqueta del callout |
| *Button* | `ButtonText` del kit (aprobado) | Botones |

- No se ajustan tamaños pantalla por pantalla. Una excepción necesaria se documenta en el código con su motivo.
- Los textos de instrucción van en sentence case; mayúsculas solo en *Meta*.
- Lo aprobado que se aparta del manual (lista de G16) se documenta y no se cambia en este sprint.

### G12. Personalidad sonora y háptica

- **Una sola familia de SFX:** cortos, limpios, técnicos y poco intrusivos.
  - Cues de interacción ≤ 200 ms (`FocusStable` ≤ 80 ms); `ModuleComplete` ≤ 1,5 s.
  - Sin colas de reverb, sin stingers salvo el cierre y sin sonidos de juego.
- **`FocusStable` no puede volverse ruido:** además del dwell y del cooldown por aro, hay un límite global de **uno cada 400 ms**.
- **Decisiones evaluadas (G2):** ningún SFX ni ninguna vibración distingue la opción «correcta». El sonido de acierto solo suena al completar el módulo.
  - **Dos alternativas neutrales pueden usar cues distintos únicamente para comunicar consecuencias funcionales diferentes**, como «Sí» = el elemento entra en la lista (`ItemAdded`) y «No» = se cierra la ficha (`UiSelect`). Deben mantener **intensidad, duración y valencia perceptual equivalentes**. Ninguna puede sonar más positiva, satisfactoria, correcta o concluyente que la otra.
  - **Se valida también en Quest**, no solo con tests automáticos (checkpoint de la Fase 2).
  - **«Sí» y «No» se mantienen con:**
    - el mismo peso visual;
    - la misma intensidad háptica;
    - ningún color que sugiera la respuesta;
    - ninguna animación diferenciada;
    - ningún sonido de correcto o incorrecto.
- **Háptica:** solo en acciones confirmadas, nunca en hover.
- Si un placeholder no cumple esta personalidad, se cambia **en su SO**, sin tocar código.

### G13. Confort en VR

- Nada importante pegado a los bordes del FOV. La UI importante va dentro de ±30° en horizontal y entre +15° y −35° en vertical respecto a la mirada; los subtítulos del vehículo ya están en el límite (35°).
- Sin vaivén constante de cabeza entre panel y objeto: el callout y la ficha quedan a ≤ 20° de su objeto.
- Ningún texto a menos de 0,75 m.
- Una sola marca RideSafe a la vista.

### G14. Implementación

- No se crea un framework visual general. Se reutilizan los componentes (`ModuleUI`, `ChecklistView`, `ItemInspector`, `StationInstruction`), los builders y los estilos aprobados del kit.
- **`RideSafe.UI.UITokens`** (`UI/Runtime/UITokens.cs`) es la fuente central de colores (marca y capa técnica), spacing, tipografía de los roles nuevos, motion y alfas de atenuado.
  - `UIBuilderKit` toma de ahí sus colores **con los mismos valores**: nada aprobado cambia de aspecto.
  - `MarkerStyles`, `InspectionOutlineStyle` y `FeedbackTiming` leen de `UITokens`.
- Ninguna pantalla define estilos propios.
- **Reglas uGUI** (skill `unity:ui-ugui`):
  - editar en sitio, sin rehacer jerarquías;
  - un cambio cada vez, verificado;
  - tipos UI totalmente calificados;
  - `Raycast Target = false` en todo lo no interactivo;
  - comprobar tamaño no nulo y que el elemento está dentro de su canvas.
- **Patrones de UI** (skill `unity-ui-patterns`):
  - encabezado y progreso se actualizan **por evento**, nunca en `Update`;
  - las transiciones se configuran en un solo sitio;
  - durante una salida no se aceptan clics;
  - un `Show` durante una salida la cancela.

### G15. Validación (QA)

**Capturas** desde la vista del usuario, en `Docs/capturas/2026-11-30_revision/qa/`:
1. orientación;
2. EPP;
3. inspección de un objeto;
4. revisión de elecciones;
5. inspección del vehículo sin foco;
6. inspección del vehículo con foco;
7. 3/6 revisados;
8. 6/6 revisados;
9. resumen;
10. módulo completado.

**Criterios:** cada captura se puntúa de 1 a 5 en jerarquía, legibilidad, consistencia, densidad, foco de atención, alineación y spacing, con una línea de evidencia por criterio.

**Prueba de los 2 segundos** (la hace alguien que no implementó la pantalla). Cada captura debe responder en menos de 2 s:
1. ¿Dónde debo mirar?
2. ¿Qué elemento está activo?
3. ¿Qué puedo hacer ahora?

**Además, debe sentirse:** RideSafe, ordenada, tecnológica, profesional y **coherente con las pantallas anteriores**. **Si parece una interfaz completamente distinta a las ya aprobadas, no está bien integrada**, y se rechaza aunque pase las otras pruebas.

**Chequeo de marca** por captura (checklist de lanzamiento del manual):
- logo correcto, con aire y contraste;
- color sin significado solo cromático;
- lenguaje calmado, sin promesas de certificación;
- la siguiente acción se entiende sin conocer la marca.

**Chequeo de sesgo:** en la captura 3, «Sí» y «No» tienen el mismo peso visual.

### G16. Reglas de convergencia con la UI aprobada y el manual de marca

> **Un componente ya aprobado por el cliente conserva su estructura, composición y lenguaje visual. Las mejoras tecnológicas se integran mediante feedback, motion, callouts, outlines, progreso, jerarquía y comportamiento contextual. No se rediseña una interfaz aprobada únicamente para adaptarla a la nueva gramática.**

Por tanto:
- se conservan los layouts aprobados;
- se conservan las cards aprobadas;
- se conserva la distribución de botones aprobada;
- se conserva la paleta RideSafe en paneles y componentes de marca;
- se conservan las tipografías y los estilos aprobados;
- el manual de marca se aplica a todos los elementos **nuevos**;
- si algo aprobado se aparta del manual, **no se corrige automáticamente en este sprint**: se documenta y se lleva a revisión con el cliente;
- solo se modifica algo aprobado si hay un problema **real** de usabilidad, legibilidad, interacción o confort VR, y se documenta aquí.

**Excepciones que este plan aplica**, cada una con su motivo:

| Cambio sobre lo aprobado | Motivo (problema real) | Tarea |
|---|---|---|
| «Sí» del pedestal de EPP de Primary a neutral, igual que «No»; la navegación de EPP sin coral si hoy lo usa | **Interacción**: sesga una decisión evaluada (G2) | T2b |
| Lista lateral oculta en la inspección del vehículo; progreso en el encabezado | **Usabilidad**: la revisión del cliente pide UI mínima en la inspección (05:04–06:28) | T2 |
| Contador y barra dentro del cartel aprobado `StationInstruction` | No es un rediseño: es capa técnica integrada en un componente aprobado | T2 |
| Ficha contextual recolocada **solo si** la captura demuestra que tapa el objeto o queda a más de 20° | **Legibilidad / confort VR**, demostrado con captura | T9b |
| Instrucción de EPP en BOTTOM, una vez | Los carteles por estación los quita el cliente (00:48); la instrucción única es un elemento temporal **nuevo** | T9 |
| Motion de entrada y salida en paneles aprobados | No cambia el diseño; añade comportamiento (G7) | T2b |

**Desviaciones de lo aprobado respecto al manual**, documentadas para revisión con el cliente; **no se tocan en este sprint**:

| Aprobado | Manual |
|---|---|
| `Caps` 12, `Small` 13, `LabelOnDark` 14, `LabelBold` 15 | UI mínima 16 px |
| `H1` 34 / `H2` 21 | Headlines 32/38, section headings 22/28 |
| `ButtonText` en Inter SemiBold | Manrope para botones |

## Skills por fase

Obligatorio en este proyecto: se invocan las skills que aplican antes de cada fase y se dice cuáles se usaron en el reporte.

| Fase | Skills |
|---|---|
| Todas | `superpowers:executing-plans` (o `subagent-driven-development`), `superpowers:test-driven-development`, `superpowers:systematic-debugging` ante cualquier fallo, `superpowers:verification-before-completion` antes de cada reporte |
| Fase 1: textos, títulos y UI mínima | `unity:ui-ugui` (edición en sitio de `PF_Module01_UI`), `unity-ui-patterns` (encabezado por eventos, transiciones), `unity-testing` |
| Fase 2: marcadores, contornos, SFX y háptica | `unity-xr` (confort, háptica AutoHand), `unity-audio` (SO, PlayOneShot, volúmenes), `unity-3d-math` (geometría del callout, proyección a pantalla), `unity-physics-queries` (áreas de clic), `unity-lifecycle` (suscripciones y limpieza), `unity-testing` |
| Checkpoint Quest | `unity-performance` (coste de contornos y canvas en Quest 3), `unity-platforms` (build Android) |
| Fase 3: EPP, tarjetas y subtítulos | `unity:ui-ugui`, `unity-3d-math` (`AlignBelowMark`, ficha al lado), `unity:optimize-text-mesh-pro` si la etiqueta o la ficha pierden nitidez en VR |
| QA (Fase 5) | `unity:craft-game-floors` (`visual-scorecard`), `superpowers:requesting-code-review` (revisión de toda la rama), `superpowers:finishing-a-development-branch` |

## Orden de ejecución y puntos de parada

```
Fase 1  textos + títulos + UI mínima (T1–T3)
   ↓   PARADA: reporte a la PO
Fase 2  marcadores + outlines + SFX + háptica (T4–T8)
   ↓   PARADA: reporte, capturas y prueba visual en Quest (checkpoint de abajo)
Fase 3  EPP + tarjetas + subtítulos (T9–T12)
   ↓   PARADA: reporte
Fase 5  QA completo (T14)
```

- **Al terminar cada fase se para y se reporta** antes de seguir.
- La Fase 4 (T13) no está en este orden: es un pase de environment/art posterior.
- **Geometría:** no se hace modelado 3D ni se crea o altera geometría de producción. Sí se trabaja sobre las mallas existentes para:
  - `InspectionHighlight`;
  - anclajes (`mount_*`);
  - colliders y áreas de interacción;
  - los encuadres que pide el flujo.
- **Abstracciones:** Clean Code y SOLID, pero **no se añaden abstracciones fuera de las que ya especifica este plan**:
  - `IInspectionLabel`, `StableFocus`, `ISfxPlayer`/`SoundSystemSfxPlayer`, `Module01SoundCues`, `Module01HapticCues`;
  - las clases de estilo y tiempos.

## Especificación visual y de feedback (v2, 30-11)

Lenguaje **limpio y tecnológico**, azul/cyan, **solo como capa técnica de inspección** (G6): aros, outlines, callouts, líneas, ✓ y progreso de inspección. No sustituye la paleta RideSafe: la UI de marca y la aprobada siguen con Beam Navy, Clear White, Coastal Mist, Night Ink / Word Navy y Dusk Coral. Todos los valores viven en `UITokens` (G14). Se apoya en el contorno «blanco/azuloso» que el cliente ya validó (Excel 11-13) y en el navy de la marca. El naranja y el verde salen de la inspección. Estos valores son la única fuente: viven en `MarkerStyles`, `InspectionOutlineStyle` y `FeedbackTiming`.

### Colores

| Token | Hex | RGBA (0–1) | Uso |
|---|---|---|---|
| `PendingBlue` | `#3D8BFF` | (.24,.55,1,.90) | Aro pendiente |
| `ElectricBlue` | `#2F7BFF` → núcleo `#6FB2FF` | (.18,.48,1,1) | Aro con foco |
| `ResolvedCyan` | `#3FE0FF` | (.25,.88,1,1) | ✓ revisado |
| `RingHalo` | Night Ink `#000000` | (0,0,0,.50) | Halo de 1 px por fuera del aro y del ✓: contraste sobre el rojo de la bici y el gris del garaje |
| `LabelPill` | Beam Navy `#002554` | (0,.15,.33,.88) | Píldora del callout, del encabezado y de lo nuevo sobre navy (color de marca) |
| `LabelText` | Clear White `#F8FAFC` | (.97,.98,.99,1) | Texto sobre navy (color de marca) |
| `FocusCore` (contorno) | `#9CCBFF` | (.61,.80,1,.95) | Núcleo del contorno al apuntar |
| `FocusGlow` (contorno) | `#2F7BFF` | (.18,.48,1,.35) | Halo del contorno al apuntar |
| `ResolvedCore` (contorno) | `#3FE0FF` | (.25,.88,1,.45) | Núcleo del contorno revisado |
| `ResolvedGlow` (contorno) | `#3FE0FF` | (.25,.88,1,.12) | Halo del contorno revisado |

### Formas y grosores

| Elemento | Valor |
|---|---|
| Aro: diámetro exterior | **60 mm** |
| Aro pendiente: trazo | **3 mm**, centro abierto, sin relleno |
| Aro con foco: trazo | **4.5 mm**, escala **×1.12** |
| ✓ revisado | **36 mm** de ancho, trazo **4 mm**, sin aro |
| Separación de la pieza | **50 mm** (`InspectionMarker.DotLift = .05f`, el comportamiento actual de `dev`). Se mantiene así al empezar y queda **sujeto a validación visual en Quest** (checkpoint de la Fase 2) |
| Área de clic | 100 × 100 mm (sin cambio) |
| Callout (G3) | Línea de **1,5 mm** `ElectricBlue`, un quiebre como máximo (30 mm a 45° y 20 mm en horizontal), hacia fuera del vehículo. Etiqueta en píldora `LabelPill`, rol *Label* (Inter SemiBold 16) |
| Contorno con foco | núcleo **2.5 mm**, halo **6 mm** |
| Contorno revisado | núcleo **1.5 mm**, halo **3 mm** |
| Contorno en el podio | Sin cambio: 3 mm / 8 mm (`PodiumOutlineWidth/GlowWidth`) |

**Sin el color como única señal.** Pendiente es un aro fino; con foco, el aro se engrosa y crece y aparece el nombre; revisado es otra forma (✓). Se distinguen en escala de grises.

### Tiempos (`FeedbackTiming`)

| Constante | Valor | Qué controla |
|---|---|---|
| `StateTween` | **150 ms**, ease-out | Color, trazo y escala del aro entre estados (G7) |
| `ResolveSwap` | **180 ms** | El aro encoge a ×0.8 y se apaga mientras el ✓ entra de ×0.8 a ×1 |
| `OutlineFade` | **150 ms** | Fundido del contorno al encenderse; al apagarse es inmediato |
| `CalloutLine` | **180 ms** | Revelado de la línea conectora del aro hacia fuera (G7) |
| `LabelIn` / `LabelOut` | **120 ms** (empieza a los 100 ms de la línea) / **120 ms** | Etiqueta del callout (G7) |
| `PanelEnter` / `PanelExit` | **200 ms** (fade + escala .96→1) / **140 ms** | Paneles de `ModuleUI` (G7) |
| `DimAlpha` / `DimResolvedFactor` | **.45** / **×.5** | Atenuado del resto cuando hay un foco (G8); cambio instantáneo |
| — | — | **Sin respiración ni latido** (G7, manual: «avoid rapid pulses»). El aro pendiente está quieto; solo animan las transiciones del elemento enfocado |
| `FocusDwell` | **150 ms** | El foco tiene que sostenerse esto para contar como estable (SFX de foco) |
| `FocusCooldown` | **400 ms** | Mismo marcador: no repite el SFX de foco antes de esto |
| `HapticAmplitude` / `HapticSeconds` | **0.20** / **25 ms** | Pulso en acciones confirmadas |
| `HapticRegisteredAmplitude` | **0.30**, 35 ms | Solo para `Registered`: un punto marcado como revisado |

Sin destellos, sin partículas y sin flashes en ninguna transición de la inspección ni de la selección de EPP.

### Mapa de SFX (`SoundEnviorementManager`, sin manager nuevo)

| Cue (`Module01Cue`) | Cuándo | `DefaultSounds` → SO | Placeholder de UX (solo dentro del SO) | Vol. | Háptica |
|---|---|---|---|---|---|
| `UiSelect` | Clic confirmado en cualquier botón de los paneles de M1 | `M1_UiSelect` (10) | `AutoHand/Examples/Sounds/SwitchSoundOne.wav` | .25 | sí |
| `FocusStable` | El puntero se queda **≥150 ms** sobre un aro pendiente (una vez por entrada) | `M1_FocusStable` (11) | `AutoHand/Examples/Sounds/HighlightSound.mp3` | .10 | **no** |
| `InspectionOpen` | Se abre el pedestal de un EPP o de un punto | `M1_InspectionOpen` (12) | `AutoHand/Examples/Sounds/SlideSound.mp3` | .22 | sí |
| `Registered` | Un punto del vehículo queda revisado (✓) | `M1_Registered` (13) | `AutoHand/Examples/Sounds/SwitchSoundTwo.wav` | .30 | sí (.30) |
| `ItemAdded` | Un EPP entra en la lista: **neutro**, no «correcto» | `M1_ItemAdded` (14) | `AutoHand/Examples/Sounds/Place Sound.mp3` | .25 (igual que `UiSelect`: equivalencia «Sí»/«No», G12) | sí |
| `ItemRemoved` | Un EPP sale de la lista | `M1_ItemRemoved` (15) | `AutoHand/Examples/Sounds/Remove Sound.mp3` | .28 | sí |
| `SectionTransition` | Empieza la sección de EPP o la del vehículo | `M1_SectionTransition` (16) | `AutoHand/Examples/Sounds/TeleportSound.mp3` | .18 | no |
| `ModuleComplete` | Se abre la tarjeta final del módulo | `M1_ModuleComplete` (17) | `Module01/Art/Feedback/RightExam_SFX.mp3` (Daniel) | .55 | no |

- El sonido de acierto (`RightExam`) **solo** suena al completar el módulo, nunca al añadir un elemento.
- El de fallo (`WrongExam`) sigue dentro de `CrossFX`, en el panel «Retry» tras el video. Es evaluación, no inspección.
- **Los clips de AutoHand son placeholders de UX**: sirven para validar momentos y volúmenes. Los definitivos los entrega diseño de sonido (Daniel) y se sustituyen **cambiando el `audioClip` de cada `SO_DataSound_M1_*`, sin tocar código**.
- **Los clips de `AutoHand/Examples` no son una dependencia lógica:**
  - ninguna línea de código ni ningún test nombra su ruta ni su nombre de archivo; la única referencia es el campo `audioClip` de los 8 SO;
  - el código y los tests solo conocen `Module01Cue` → `DefaultSounds` → SO;
  - un SO sin clip (por ejemplo, si un día se quitan los Examples) no lanza excepciones: `ScriptableSoundData.PlayAudio` no hace nada y avisa **una sola vez** por SO;
  - test: `Un_SO_sin_clip_no_rompe_ni_inunda_la_consola` en `Module01SoundCuesTests`.
- Los SO `SO_DataSound_Click/Select/Wrong/Congratulations` que ya existen apuntan a clips **que no están en el proyecto** (GUID rotos). No se usan ni se borran; se avisa al equipo.

## Fuera de alcance: requieren modelado 3D

Se entregan como lista al artista y a Daniel.

| Ítem del documento | Por qué queda fuera |
|---|---|
| 02:12 Faro LED tipo Knog Blinder 900 (E02) en la mesa, el detalle y la bici | Es un modelo nuevo |
| 01:13 Jamba y umbral de la puerta del garaje | Hoy no hay malla; es geometría nueva |
| 05:20 Contorno de dirección que termine antes de las botellas de la horquilla | `tenedor` es una sola malla (horquilla + manubrio); hay que separarla |
| 05:30 Contorno de discos y pinzas de freno | No hay mallas de disco ni de pinza en `ebike.fbx` |
| 05:40 Contorno de la batería | No es una pieza aparte |
| 05:51 Punto en la válvula | No hay válvula; el punto va al lateral de la cubierta |
| 06:04 Contorno de cadena, plato y piñón en la bici | En `ebike.fbx` solo existe `pedales`. En el podio sí se puede, con `piezas ebike.fbx`: ver Tarea 7 |
| 06:16 Reflectivos de rueda o pedal | El modelo no los trae |

La Tarea 13 (contraste piso/pared y sombra de contacto) queda **fuera de la ejecución principal**: pase de environment/art posterior a UI, interacción y feedback.

## Review Focus

1. **Dos aros vecinos en el manubrio** (frenos, eléctrico, dirección): al apuntar a uno solo ese se refuerza, recibe contorno y muestra **su** nombre, y el clic no abre el vecino. Lo pinan `InspectionMarkerFocusTests` y `Solo_el_enfocado_recibe_contorno_azul` (T5, T6).
2. **Seis puntos revisados a la vez:** cada ✓ sigue sobre su pieza y los contornos cyan son finos y translúcidos, sin sumar halos. Lo pinan `Con_seis_revisados_cada_pieza_sigue_legible` (T6) y la captura de T14.
3. **Puntero quieto sobre un aro durante segundos** (la mano apoyada en VR): un solo SFX de foco y ninguna vibración. Lo pinan `StableFocusTests`, `Mantener_el_puntero_sobre_un_aro_no_repite_el_SFX_de_foco` y `El_hover_nunca_vibra` (T5, T6c, T6d).
4. **Elegir un EPP peligroso:** no suena, no vibra ni se ve como «correcto» hasta la evaluación, y «Sí»/«No» del pedestal no sugieren respuesta (G2). Lo pinan también `Si_y_No_del_pedestal_tienen_el_mismo_peso_visual`, `Si_y_No_no_suenan_a_correcto_ni_a_incorrecto` y `Si_y_No_vibran_igual`. Lo pinan `Seleccionar_un_EPP_peligroso_no_hace_que_ExamFeedback_instancie_nada` y `Seleccionar_no_suena_a_correcto` (T6b).
5. **Cambiar de estación o de idioma a mitad de foco:** no queda foco, etiqueta ni contorno colgado, y el nombre cambia de idioma. Lo pinan `Cambiar_de_estacion_limpia_foco_etiqueta_y_contorno` y `La_etiqueta_cambia_con_el_idioma` (T5).

---

## Estructura de archivos

Todas las rutas son relativas a `Assets/_Project/` en la rama `dev`.

**Nuevos**
- `Module01/Runtime/Flow/IInspectionLabel.cs`: el punto recibe el nombre de su comprobación. Un método.
- `Module01/Runtime/Flow/MarkerVisualState.cs`: un enum `Pending/Focused/Resolved`, y una función pura de estilo por estado (color, escala, sprite) que se puede testear sin escena.
- `Module01/Runtime/Flow/AlignBelowMark.cs`: centra un RectTransform bajo una marca del mundo vista desde la cámara. La matemática es una función estática pura.
- `Module01/Runtime/Flow/MarkerTextures.cs`: dibuja por código el anillo de trazo fino con centro abierto y el ✓, con el mismo método que el `DotTexture` actual.
- `Module01/Scene/Editor/Module01Review1130.cs`: menús «RideSafe → Módulo 1 → Revisión 11-30 → …» que aplican en sitio los cambios de escena de este plan.
- `UI/Runtime/UITokens.cs`: paleta de marca, capa técnica, movimiento, roles tipográficos y padding (G14). Única fuente de esos valores.
- `Module01/Runtime/Flow/InspectionProgressBar.cs`: barra segmentada del encabezado (G4).
- `Module01/Runtime/Flow/FeedbackTiming.cs`, `InspectionOutlineStyle.cs` y `StableFocus.cs`: tiempos, contorno por estado y anti-rebote del foco. Puros.
- `Module01/Runtime/Flow/Feedback/`: `Module01Cue.cs`, `ISfxPlayer.cs`, `SoundSystemSfxPlayer.cs`, `Module01SoundCues.cs` y `Module01HapticCues.cs`.
- `Systems/SoundSystem/Runtime/ScriptableSoundData/DataSounds/Resources/SO_DataSound_M1_*.asset` (8): datos de sonido.
- `Module01/Tests/Editor/`:
  - `MarkerVisualStateTests.cs`, `InspectionMarkerFocusTests.cs`, `StableFocusTests.cs`
  - `ExamFeedbackTests.cs`, `Module01SoundCuesTests.cs`, `Module01HapticCuesTests.cs`
  - `AlignBelowMarkTests.cs`, `ItemPresentationTests.cs`, `DecisionNeutralityTests.cs`, `UITokensTests.cs`, `ModuleUIMotionTests.cs`, `ContextCardPlacementTests.cs`

**Modificados**
- `Localization/Editor/Module01MeetingTerms.cs`: nombres de los EPP, encabezado de la sección y estado de cierre.
- `Module01/Data/PresentationTexts.txt`: líneas 23 y 34, «Dirección…», para no pisar I2.
- `Module01/Runtime/Flow/InspectionMarker.cs`: aro y ✓ azul/cyan, foco estable, callout al apuntar, atenuado (G8), sin `Heartbeat`.
- `Module01/Runtime/Flow/InspectionHighlight.cs`: contorno azul solo en la pieza enfocada y cyan translúcido al revisar, con fundido.
- `Module01/Runtime/Flow/ExamFeedback.cs`: sin chulito ni partículas en la selección y la inspección.
- `Systems/SoundSystem/Runtime/SoundEnviorementManager.cs` y `ScriptableSoundData.cs`: 8 sonidos al final del enum, `PlayOneShot` para no-loop, sin el `Debug.Log` de cada reproducción.
- `Module01/Runtime/RideSafe.Module01.asmdef`: referencias a `SoundSystem` y `Tutorial`.
- `UI/Runtime/ModuleUI.cs`: transición de paneles (G7). `UI/Editor/UIBuilderKit.cs`: colores desde `UITokens`.
- `Module01/Runtime/Flow/IInspectionCue.cs`: `SetDimmed(bool)` (G8).
- `Module01/Runtime/Flow/ZoneRunner.cs`: entrega el nombre de cada punto a sus `IInspectionLabel`.
- `Module01/Runtime/Flow/Module01Experience.cs`:
  - cartel de instrucción una sola vez en la sección de EPP;
  - encabezado de la sección del vehículo;
  - título del contador;
  - título del resumen;
  - tarjeta final;
  - perfil de subtítulos.
- `Module01/Scene/Editor/Module01PresentationBuilder.cs` y `Module01SceneComposition.cs`: contador y barra de progreso en el `StationInstruction` (G4); ficha al lado (G9).
- `Module01/Runtime/Data/SafetyItemSO.cs` y `Module01/Editor/Module01Library.cs`: presentación del EPP por elemento (escala real y orientación inicial).
- `Module01/Runtime/Flow/ItemInspector.cs`: usa esa presentación.
- `Module01/Editor/VehicleProfiles.cs`:
  - mounts propios de la e-bike;
  - orden de piezas;
  - piezas que se delinean en el podio;
  - encuadre de foto por punto.
- `Module01/Editor/Module01VehicleStaging.cs`: el marcador nuevo (sprite, etiqueta, altura).
- `Module01/Editor/VehiclePartRenderer.cs`: encuadre por punto.
- `UI/Editor/UIComposition.cs`: constantes del perfil de subtítulos del vehículo.

---

## Tarea 0: rama de trabajo (decisión de la PO antes de empezar)

`git checkout dev` **falla** desde la copia actual. Los archivos sin seguimiento del trial de tráfico (`Assets/_Project/Models/CITY/**`, `Assets/_Project/Scene/Prueba city`, etc.) chocan con archivos que `dev` sí versiona, y algunos tienen contenido distinto (`CITY.meta`, `MODELADOS 3d.meta`).

- [x] **Paso 1:** `git fetch origin`. El `dev` local va 2 commits por detrás de `origin/dev` y no tiene commits propios, así que se parte de `origin/dev`.
- [x] **Paso 2:** **decisión de la PO (30-11): opción B.** Hecho: trial commiteado en local en `Feature/trafficSystem` (`34582541`, sin subir) y rama `fix/m1-revision-ebike` creada desde `origin/dev` (`03c23e71`), sin upstream para que no se suba a `dev` por error.
  - **A (recomendada), worktree aparte:** `git worktree add ../RideSafe-m1 -b fix/m1-revision-ebike origin/dev`, y se abre ese proyecto en Unity. La primera importación es larga, pero no se toca nada del trial de tráfico.
  - **B, guardar el trial y cambiar de rama:** se commitea el trial en `Feature/trafficSystem` o se mueve fuera del repo. Después `git checkout -b fix/m1-revision-ebike origin/dev`.
- [ ] **Paso 3:** **no editar ningún `.cs` mientras corra un lote en batchmode** (`Docs/memory.md`, 23-11): recompila y la corrutina muere sin avisar.
- [ ] **Paso 4:** abrir `Assets/_Project/Scene/RideSafe_Garaje_v5.unity` y comprobar que compila (bridge: `compile`).
- [ ] **Paso 5:** copiar este plan y el PDF de la revisión a `Docs/superpowers/plans/` y `Docs/` de la rama nueva.

---

## FASE 1: textos y títulos (sin riesgo visual)

### Tarea 1: correcciones de español en los nombres de los EPP (03:10–03:35)

**Files:**
- Modify: `Localization/Editor/Module01MeetingTerms.cs` (lista `ShortNames`, E05, H07, H12)
- Modify: `Docs/EPP_Nomenclatura.md` (líneas 17, 37 y 42)
- Test: `Module01/Tests/Editor/I2TermsTests.cs`

**Interfaces:**
- Consumes: nada.
- Produces: los valores es-CO de `M1/Item_TrousersFitted`, `M1/Item_GlassesDamaged` y `M1/Item_Cap`.

- [ ] **Paso 1: test que falla.** Va en `I2TermsTests.cs`. Lee la tabla del builder, sin abrir el asset:

```csharp
[TestCase("TrousersFitted", "Pantalones ceñidos al cuerpo")]
[TestCase("GlassesDamaged", "Gafas con lentes muy rayados")]
[TestCase("Cap", "Cachucha")]
public void Nombres_corregidos_en_la_revision_11_30(string key, string expected)
{
    var row = System.Array.Find(Module01MeetingTerms.ShortNames, r => r.Key == key);
    Assert.AreEqual(expected, row.Es);
}

[Test]
public void Ningun_nombre_de_EPP_empieza_en_minuscula()
{
    foreach (var row in Module01MeetingTerms.ShortNames)
        Assert.IsTrue(char.IsUpper(row.Es[0]), row.Key + ": «" + row.Es + "»");
}
```

- [ ] **Paso 2: corregir las tres filas.** El documento del cliente manda sobre el Excel para estas tres. Se actualiza el comentario de la clase y se cita la revisión del 24-11:

```csharp
("TrousersFitted", "Pantalones ceñidos al cuerpo", "Close-fitting trousers"), // E05 (revisión 24-11)
("GlassesDamaged", "Gafas con lentes muy rayados", "Glasses with badly scratched lenses"), // H07 (revisión 24-11)
("Cap", "Cachucha", "Cap"), // H12 (revisión 24-11)
```

- [ ] **Paso 3:** ejecutar el menú «RideSafe/Módulo 1/Añadir textos de la reunión del 11-11 (I2)» por el bridge. Después comprobar en `I2Languages.asset` con `grep -n "ceñidos\|lentes muy\|Cachucha"` que están los tres.
- [ ] **Paso 4: voces.**
  - Se regeneran solo `Item_TrousersFitted` e `Item_GlassesDamaged` en español, con `M1ItemAudioBatch` y el contexto en español (`previous_text`) que ya usa `RunMissingAndAccentsAndExit`. Esas dos cambian palabras.
  - `Item_Cap` **no se regenera**: se rehízo el 23-11 por el acento y la palabra suena igual. Solo se corrige el texto «cachucha» → «Cachucha» en `Item_Cap.json`, para que el subtítulo salga bien, sin gastar créditos de ElevenLabs.
  - Comprobar que los `.json` de `Resources/Sounds/M1/Español/` traen el texto nuevo.
- [ ] **Paso 4b: inglés de EE. UU.** (cliente estadounidense). Revisar los EN de `ShortNames` y de los términos nuevos con el uso de EE. UU.: «Close-fitting trousers» → «Close-fitting pants». **Aprobado por la PO (30-11).** Se le enseña la lista de cambios antes de escribirla en I2.
- [ ] **Paso 5: pasada de texto** que pide el documento: tildes, mayúscula inicial y nombres en fichas, listas y subtítulos. **Aprobado por la PO (30-11)** para los cuatro ya detectados, que se aplican en `ShortNames` y en sus voces. Cualquier otro hallazgo se lista antes de tocarlo:
  - «retroreflectiva» → «retrorreflectiva» (O02)
  - «Casco con correa de barbilla faltante» → «Casco sin correa de barbilla» (H01)
  - «Tote» es un anglicismo (H09)
  - «Auriculares» (H13) frente a «Audífonos» (H03)

### Tarea 2: encabezado de inspección con progreso y UI mínima (05:04–06:28; G4, G10)

**Files:**
- Modify: `Localization/Editor/Module01MeetingTerms.cs` (`Point_Steering`; términos nuevos)
- Modify: `Module01/Data/PresentationTexts.txt:23,34`
- Modify: `Module01/Runtime/Flow/Module01Experience.cs` (`Arrive` :281-302, `RefreshInstruction` :305-311, `ShowVehicleReview` :430-435)
- Modify: `Module01/Scene/Editor/Module01PresentationBuilder.cs` y `Module01SceneComposition.cs`: añaden al `StationInstruction` existente el contador y la barra segmentada (G4). **Edición en sitio** (`unity:ui-ugui`), sin rehacer el cartel.
- Test: `I2TermsTests.cs`, `Module01SliceTests.cs`

**Interfaces:**
- Produces:
  - `M1/Vehicle_Section_Title` = «Inspección preoperacional» / "Pre-ride inspection". Sentence case en I2; las mayúsculas las pone el estilo (G4).
  - `M1/VehicleReview_Title` = «Inspección preoperacional» / "Pre-ride inspection"
  - `Module01Experience.InspectionProgress(int done, int total) : string` (pura), con formato `{0:00} / {1:00}`, sin término I2
  - `InspectionProgressBar.Set(int done, int total)`: segmentos revisados en `ResolvedCyan`; pendientes, solo borde `PendingBlue`. Es un componente pequeño sobre `Image` del kit, sin malla.
- Consumes: `ZoneRunner` (evento de punto resuelto, el que hoy alimenta `MarkResolved`) y el total de puntos de la zona de vehículo.

**Decisiones:**
- `M1/MyChoice_Title` y `M1/Sidebar_Title` **no se tocan**; los comparte EPP. El contador ya no va en la lista lateral, sino en el encabezado.
- `M1/Zone_Cockpit` se queda como está; deja de verse porque el encabezado del vehículo es uno solo.
- **UI mínima en el vehículo:** se ven el encabezado («INSPECCIÓN PREOPERACIONAL · 02 / 06» con barra), los aros y el callout del enfocado. La lista lateral (`Sidebar`) **se oculta en la sección del vehículo**; en EPP sigue igual.
- **El progreso se actualiza por evento** (punto revisado o zona iniciada), nunca en `Update` (`unity-ui-patterns`).

- [ ] **Paso 1: tests que fallan.**

```csharp
// I2TermsTests
[TestCase("Vehicle_Section_Title", "Inspección preoperacional", "Pre-ride inspection")]
[TestCase("VehicleReview_Title", "Inspección preoperacional", "Pre-ride inspection")]
[TestCase("Point_Steering", "Dirección del manubrio", "Handlebar steering")]
public void Textos_de_inspeccion_de_la_revision_11_30(string key, string es, string en)
{
    var row = System.Array.Find(Module01MeetingTerms.Terms, r => r.Key == key);
    Assert.AreEqual(es, row.Es); Assert.AreEqual(en, row.En);
}

// Module01ExperienceTests (EditMode, función pura)
[TestCase(2, 6, "02 / 06")] [TestCase(0, 5, "00 / 05")] [TestCase(6, 6, "06 / 06")]
public void El_progreso_es_compacto(int done, int total, string expected) =>
    Assert.AreEqual(expected, Module01Experience.InspectionProgress(done, total));

// Module01SliceTests (PlayMode)
[UnityTest] public IEnumerator En_el_vehiculo_solo_encabezado_y_progreso()
{
    yield return EnterVehicleSection();
    Assert.IsFalse(Sidebar.activeSelf, "sin checklist completo durante la inspección");
    StringAssert.Contains("06", HeaderCounter.text);
    yield return ReviewPoint("point_brakes");
    Assert.AreEqual("01 / 06", HeaderCounter.text);
    Assert.AreEqual(1, ProgressBar.FilledSegments);
}
```

`Module01MeetingTerms.Terms` es la tabla de pares que hoy acaba en `Zone_Cockpit`. Si no es pública, se hace `public static readonly`.

- [ ] **Paso 2: términos.**
  - Se añaden dos filas.
  - `Point_Steering` → `("Point_Steering", "Dirección del manubrio", "Handlebar steering")`.
  - En `PresentationTexts.txt`, las líneas 23 y 34 cambian «Dirección y manubrio» por «Dirección del manubrio».
- [ ] **Paso 3: el builder añade al `StationInstruction`** el `Counter` (TMP, rol *Numeral*, alineado a la derecha en la línea del título) y la `ProgressBar` (debajo, dentro de la caja). Reglas:
  - el título lleva `FontStyles.UpperCase` y el rol *Meta*;
  - `raycastTarget = false` en todo;
  - se verifica tamaño no nulo y que el padding es el del kit.
- [ ] **Paso 4: `Module01Experience`.**

```csharp
public const string VehicleSectionTitleKey = "M1/Vehicle_Section_Title";
public static string InspectionProgress(int done, int total) => $"{done:00} / {total:00}";
// Arrive: en el vehículo el encabezado es único y el sidebar no se enseña
_instructionKey = _director.InVehicleSection ? VehicleSectionTitleKey : zone.TitleKey;
_sidebar.SetActive(!_director.InVehicleSection);
// al resolverse un punto (evento del ZoneRunner) y al entrar en una zona del vehículo:
RefreshInspectionProgress();
```

  `Update` ya no enciende el `_sidebar` en el vehículo: la regla de :330 pasa a `!_inspector.IsPresenting && !_director.InVehicleSection`.
- [ ] **Paso 5:** en `ShowVehicleReview`, cambiar `"M1/MyChoice_Title"` por `"M1/VehicleReview_Title"`.
- [ ] **Paso 6:** `SheetRulesTests.cs:85` no cambia (los dos vehículos comparten TitleKey).
- [ ] **Paso 7:** aplicar el menú de términos y regenerar la voz de `Point_Steering` si el batch genera voz de puntos.

### Tarea 2b: tokens compartidos, movimiento de paneles y auditoría de gramática (G2, G5, G7, G11, G14)

**Files:**
- Create: `UI/Runtime/UITokens.cs`
  - paleta de marca (los hex de `UIBuilderKit`);
  - capa técnica de la especificación v2;
  - `Motion` (G7);
  - roles tipográficos (G11);
  - padding;
  - `DimAlpha`.
- Modify: `UI/Editor/UIBuilderKit.cs`: sus `static readonly Color` pasan a leer `UITokens`, con los mismos valores; nada visual cambia.
- Modify: `UI/Runtime/ModuleUI.cs`: `Show`/`HideAll` con fade y escala (`CanvasGroup`) según `UITokens.Motion`.
  - `Current` cambia al instante.
  - `blocksRaycasts = false` durante la salida.
  - Un `Show` durante una salida la cancela.
  - En EditMode, o con `ModuleUI.InstantTransitions = true`, todo es instantáneo.
- Test: Create `UITokensTests.cs` y `ModuleUIMotionTests.cs`; revisar los tests de layout que afirman `activeSelf` justo después de `Show`/`HideAll` y ponerles `InstantTransitions = true` en el `SetUp`.

**Interfaces:**
- Produces:
  - `RideSafe.UI.UITokens` (estático): `BeamNavy`, `WordNavy`, `DuskCoral`, `NightInk`, `ClearWhite`, `CoastalMist`, `PendingBlue`, `ElectricBlue`, `ResolvedCyan`, `LabelPill`, `DimAlpha`, `Pad`;
  - `UITokens.Motion.{PanelEnter, PanelExit, StateTween, OutlineFade, CalloutLine, LabelIn, LabelOut, ResolveSwap}`;
  - `UITokens.Type.{Meta, Numeral, Label}` (tamaño y fuente);
  - `ModuleUI.InstantTransitions`.

- [ ] **Paso 1: tests que fallan.**

```csharp
[Test] public void La_paleta_de_marca_es_la_del_manual()
{
    Assert.AreEqual(Hex("#002554"), UITokens.BeamNavy); Assert.AreEqual(Hex("#07335F"), UITokens.WordNavy);
    Assert.AreEqual(Hex("#FF6042"), UITokens.DuskCoral); Assert.AreEqual(Hex("#F8FAFC"), UITokens.ClearWhite);
    Assert.AreEqual(Hex("#E7EEF4"), UITokens.CoastalMist); Assert.AreEqual(Color.black, UITokens.NightInk);
}
[Test] public void El_kit_no_repite_los_hex() => Assert.AreEqual(UITokens.BeamNavy, UIBuilderKit.BeamNavy);
[Test] public void Los_roles_nuevos_cumplen_el_minimo_de_16() =>
    Assert.That(new[] { UITokens.Type.Meta.Size, UITokens.Type.Label.Size }, Is.All.GreaterThanOrEqualTo(16f));
[Test] public void Los_tiempos_estan_en_los_rangos_de_la_gramatica()
{
    Assert.That(UITokens.Motion.PanelEnter, Is.InRange(.18f, .22f)); Assert.That(UITokens.Motion.PanelExit, Is.InRange(.12f, .16f));
    Assert.That(UITokens.Motion.CalloutLine, Is.InRange(.15f, .20f)); Assert.That(UITokens.Motion.OutlineFade, Is.InRange(.12f, .18f));
}
// ModuleUIMotionTests (PlayMode)
[UnityTest] public IEnumerator Show_entra_con_fade_y_escala_y_Current_cambia_al_instante() { /* Current == id en el mismo frame; alfa 0→1 y escala .96→1 en PanelEnter */ yield break; }
[UnityTest] public IEnumerator Durante_la_salida_no_recibe_clics() { /* blocksRaycasts == false hasta desactivarse */ yield break; }
```

- [ ] **Paso 2: G2 y decisiones evaluadas.** Se recorre la tabla de G2 contra `PF_Module01_UI`. Solo se cambian dos cosas, que son las excepciones de G16 por interacción:
  - «Sí» y «No» del pedestal de EPP pasan al **mismo estilo neutral** (mismo sprite, color, tamaño y animación), conservando su posición y orden aprobados;
  - la navegación de EPP pierde el coral si hoy lo usa.

  Nada más se mueve. Test (`DecisionNeutralityTests`):

```csharp
[Test] public void Si_y_No_del_pedestal_tienen_el_mismo_peso_visual()
{
    var yes = PopupButton("YesButton"); var no = PopupButton("NoButton");
    Assert.AreEqual(Sprite(yes), Sprite(no)); Assert.AreEqual(Color(yes), Color(no));
    Assert.AreEqual(Size(yes), Size(no)); Assert.AreEqual(LabelStyle(yes), LabelStyle(no));
}
[Test] public void La_navegacion_de_EPP_no_usa_el_estilo_primario() =>
    Assert.AreNotEqual(UITokens.DuskCoral, Color(NavButton("NextZoneButton")));
```

  Los nombres reales de los botones se toman del prefab antes de escribir el test.
- [ ] **Paso 3: inventario G5/G11, sin corregir.** Se listan en el reporte los paneles de M1 cuyo padding, divisor o estilo se apartan del kit, y las desviaciones del kit respecto al manual (G16). **No se corrige nada aprobado en este sprint**, salvo un problema real de legibilidad demostrado con captura, que se añade a G16 con su motivo.

### Tarea 3: segunda tarjeta de «¡Felicitaciones!» más corta (06:48–07:06)

**Files:**
- Modify: `Localization/Editor/Module01MeetingTerms.cs` (nuevo `M1/Complete_Status`)
- Modify: `Module01/Runtime/Flow/Module01Experience.cs` (`ShowModuleComplete` :579-584, `ShowAchievement` :586-600)
- Test: `Module01SliceTests.cs:561-572`

**Interfaces:**
- Produces: `M1/Complete_Status` = «Módulo 1 completado» / "Module 1 completed", y `ShowAchievement(..., bool showTag)`.

**Decisión:** `M1/Complete_Body` **se conserva**, porque es lo que lee la narración `M01_ModuleComplete` y el documento pide mantener el repaso en la voz y en los subtítulos. **No se regenera** esa voz. Solo deja de pintarse en la tarjeta.

- [ ] **Paso 1: test que falla** (PlayMode, en el caso existente de :561):

```csharp
TMP_Text body = Find<TMP_Text>(panel, "Body");
Assert.AreEqual("Módulo 1 completado", body.text, "la tarjeta final solo dice el estado");
Assert.IsFalse(Find<TMP_Text>(panel, "ModuleTag").gameObject.activeSelf, "sin «Módulo 1» repetido en la etiqueta");
```

- [ ] **Paso 2:** añadir `Set(data, es, en, "M1/Complete_Status", "Módulo 1 completado", "Module 1 completed");`.
- [ ] **Paso 3: código.**

```csharp
private void ShowModuleComplete()
{
    if (_finalScorePanel != null) _finalScorePanel.SetActive(false);
    // El repaso sigue en la voz (M01_ModuleComplete lee Complete_Body) y en sus subtítulos;
    // la tarjeta solo dice el estado (revisión 11-30, 06:48).
    ShowAchievement("Finished", "M1/Complete_Title", "M1/Complete_Status", "M1/Complete_Continue", true, showTag: false);
    onModuleCompleted.Invoke();
}

private void ShowAchievement(string phase, string titleKey, string bodyKey, string buttonKey, bool award, bool showTag = true)
{
    // … igual que hoy …
    TMP_Text tag = Find<TMP_Text>(panel, "ModuleTag");
    if (tag != null) { tag.gameObject.SetActive(showTag); if (showTag) Label(tag, "M1/Orientation_Tag"); }
    // …
}
```

- [ ] **Paso 4:** aplicar el menú de términos y sacar una captura de la tarjeta final.

**Al cerrar la FASE 1** (incluye T2b: `UITokensTests`, `ModuleUIMotionTests`, `DecisionNeutralityTests`; y las capturas de orientación y del encabezado del vehículo): la PO corre EditMode `I2TermsTests`, `Module01BindingTests` y `SheetRulesTests`, y PlayMode `Module01SliceTests`. Se le entregan capturas de la ficha y la lista con los nombres, el cartel del vehículo, el contador y la tarjeta final.

---

## FASE 2: marcadores, contorno y feedback de la inspección (prioridad principal, 05:04–06:27)

Todos los valores de esta fase salen de la **Especificación visual y de feedback (v2)**. Ningún número se escribe dos veces: las constantes viven en `MarkerStyles`, `InspectionOutlineStyle` y `FeedbackTiming`, y los tests las leen de ahí.

### Tarea 4: lenguaje azul/cyan del marcador (Pending, Focused, Resolved)

**Files:**
- Create: `Module01/Runtime/Flow/MarkerVisualState.cs` (enum `MarkerState`, `MarkerGlyph`, `MarkerStyle`, `MarkerStyles`)
- Create: `Module01/Runtime/Flow/MarkerTextures.cs` (`Ring(strokePx)`, `Check()`; sale de `InspectionMarker.DotTexture`, sin duplicar el bucle de píxeles)
- Create: `Module01/Runtime/Flow/FeedbackTiming.cs` (todos los tiempos y la háptica de la especificación)
- Modify: `Module01/Runtime/Flow/InspectionMarker.cs`
  - `EnsureDot` usa el aro, no el disco relleno;
  - `Repaint` interpola hacia el `MarkerStyle` del estado;
  - el `Heartbeat` **se elimina**: el aro pendiente queda quieto (G7);
  - `SetFocused`.
- Test: Create `MarkerVisualStateTests.cs`; Modify `InspectionMarkerColorTests.cs` (de naranja/verde a azul/cyan) y `NoWhiteSpheresTests.cs:70-76`

**Interfaces:**
- Produces:
  - `enum MarkerState { Pending, Focused, Resolved }`
  - `enum MarkerGlyph { OpenRing, Check }`
  - `readonly struct MarkerStyle { Color Ring; float StrokeMm; float Scale; MarkerGlyph Glyph; }`
  - `static MarkerStyle MarkerStyles.For(MarkerState)`
  - `InspectionMarker.State`, `InspectionMarker.Glyph`, `InspectionMarker.SetFocused(bool)`
  - `bool InspectionMarker.IsAnimating`: si hay un tween en curso. `Heartbeat` se elimina con su test.

- [ ] **Paso 1: tests que fallan** (`MarkerVisualStateTests`):

```csharp
[Test] public void Pending_es_aro_abierto_azul_fino_sin_relleno()
{
    MarkerStyle s = MarkerStyles.For(MarkerState.Pending);
    Assert.AreEqual(MarkerGlyph.OpenRing, s.Glyph);
    Assert.AreEqual(MarkerStyles.PendingBlue, s.Ring);
    Assert.AreEqual(MarkerStyles.PendingStrokeMm, s.StrokeMm, 1e-4f);
    Assert.AreEqual(1f, s.Scale, 1e-4f);
}
[Test] public void Focused_refuerza_trazo_y_escala_en_azul_electrico()
{
    MarkerStyle p = MarkerStyles.For(MarkerState.Pending), f = MarkerStyles.For(MarkerState.Focused);
    Assert.AreEqual(MarkerGlyph.OpenRing, f.Glyph);
    Assert.AreEqual(MarkerStyles.ElectricBlue, f.Ring);
    Assert.Greater(f.StrokeMm, p.StrokeMm); Assert.Greater(f.Scale, p.Scale);
    Assert.LessOrEqual(f.Scale, 1.2f, "refuerzo ligero, no salto");
}
[Test] public void Resolved_cambia_la_forma_no_solo_el_color() =>
    Assert.AreEqual(MarkerGlyph.Check, MarkerStyles.For(MarkerState.Resolved).Glyph);

[Test] public void Los_tres_estados_se_distinguen_sin_color()
{
    // La prueba de alguien que no distingue el azul del cyan: forma, trazo o escala.
    var p = MarkerStyles.For(MarkerState.Pending); var f = MarkerStyles.For(MarkerState.Focused); var r = MarkerStyles.For(MarkerState.Resolved);
    Assert.IsTrue(p.Glyph != r.Glyph && f.Glyph != r.Glyph);
    Assert.IsTrue(p.StrokeMm != f.StrokeMm || p.Scale != f.Scale);
}
[Test] public void En_reposo_ningun_aro_anima()
{
    _marker.SetHighlighted(true);
    _marker.TickForTests(seconds: 2f);               // deja terminar el tween de entrada
    Assert.IsFalse(_marker.IsAnimating, "pendiente quieto: sin latido ni respiración");
}
```

- [ ] **Paso 2: `MarkerStyles`** con los valores exactos de la especificación:
  - colores `PendingBlue`, `ElectricBlue`, `ResolvedCyan` y `LabelPill`;
  - grosores `PendingStrokeMm`, `FocusStrokeMm`, `CheckStrokeMm` y `RingDiameterMm`;
  - `FocusScale = 1.12f`, todos leídos de `UITokens`.
- [ ] **Paso 3: `InspectionMarker`.**
  - La textura del `Dot` sale de `MarkerTextures.Ring(...)` o `MarkerTextures.Check()` según `Glyph`.
  - El grosor se aplica con dos texturas cacheadas (trazo fino y trazo reforzado), no reescalando, para que el aro no engorde con la escala.
  - El color, la escala y el alfa se interpolan con `UITokens.Motion.StateTween`, y solo en el cambio de estado del elemento enfocado. En reposo nada anima.
  - `ConfigureForTests(TMP_Text, Transform)` se mantiene, porque los tests de `dev` lo usan.
- [ ] **Paso 4: actualizar tests de `dev`.**
  - `InspectionMarkerColorTests`: de `Orange`/`Green` a `MarkerStyles.PendingBlue` / `ResolvedCyan`.
  - Se borra el caso de `Heartbeat`; lo sustituye `En_reposo_ningun_aro_anima`.
  - `NoWhiteSpheresTests`: el «!» del pedestal (`ItemInspector.cs:385-395`) pasa al aro `Pending`.

### Tarea 5: nombre exacto al apuntar, foco estable y limpieza por estación

**Files:**
- Create: `Module01/Runtime/Flow/IInspectionLabel.cs`
- Create: `Module01/Runtime/Flow/StableFocus.cs` (clase C# pura: anti-rebote del foco)
- Modify: `Module01/Runtime/Flow/InspectionMarker.cs`
  - implementa `IInspectionLabel`;
  - se engancha a `WorldObjectTaskEntity.FocusChanged` con el patrón de `InspectionHighlight.HookEntity`;
  - refresca la etiqueta en `ILocalizationProvider.LanguageChanged`.
- Modify: `Module01/Runtime/Flow/IInspectionCue.cs` (gana `void SetDimmed(bool value)`: G8)
- Modify: `Module01/Runtime/Flow/ZoneRunner.cs`
  - en `Begin(zone)`, a cada entidad su `NameKey`;
  - escucha `FocusChanged` de sus entidades y atenúa a las demás (G8);
  - en `Begin(null)` y al cambiar de zona, limpieza total (Paso 5).
- Test: Create `InspectionMarkerFocusTests.cs` y `StableFocusTests.cs`; Modify `InspectionMarkerClickAreaTests.cs` (sigue en 10×10 cm) y `ZoneSequenceTests.cs`

**Interfaces:**
- Produces:
  - `interface IInspectionLabel { void SetLabel(string nameKey); }`
  - `sealed class StableFocus { StableFocus(float dwell, float cooldown); bool Tick(bool pointerInside, float now); void Reset(); }`. Devuelve `true` **una sola vez** por entrada sostenida.
  - `event Action<InspectionMarker> InspectionMarker.FocusStabilized`, que consume el SFX de T6c.
  - `InspectionMarker.IsLabelVisible`, `InspectionMarker.LabelText`
- Consumes: `WorldObjectTaskEntity.FocusChanged`, `SafetyItemSO.NameKey`, `UIText.Resolve`, `ILocalizationProvider.LanguageChanged`.

- [ ] **Paso 1: tests que fallan.**

```csharp
// InspectionMarkerFocusTests
[Test] public void Solo_el_enfocado_se_refuerza_y_muestra_su_nombre()
{
    _a.SetHighlighted(true); _b.SetHighlighted(true);
    _a.SetLabel("M1/Point_Brakes"); _b.SetLabel("M1/Point_Electrics");
    _a.SetFocused(true);
    Assert.AreEqual(MarkerState.Focused, _a.State); Assert.AreEqual(MarkerState.Pending, _b.State);
    Assert.IsTrue(_a.IsLabelVisible); Assert.IsFalse(_b.IsLabelVisible);
}
[Test] public void Solo_el_enfocado_muestra_callout_y_desaparece_al_perder_foco()
{
    _a.SetHighlighted(true); _b.SetHighlighted(true);
    _a.SetFocused(true);
    Assert.IsTrue(_a.IsCalloutVisible); Assert.IsFalse(_b.IsCalloutVisible);
    _a.SetFocused(false);
    Assert.IsFalse(_a.IsCalloutVisible);
}
[Test] public void El_callout_tiene_como_maximo_un_quiebre_y_apunta_hacia_fuera()
{
    _a.SetHighlighted(true); _a.SetFocused(true);
    Assert.LessOrEqual(_a.CalloutSegments, 2);
    Assert.Greater(Vector3.Dot(_a.CalloutDirection, _a.OutwardFromVehicleCenter), 0f);
}
[Test] public void Revisado_no_muestra_callout_solo_el_check()
{
    _a.SetHighlighted(true); _a.SetResolved(true); _a.SetFocused(true);
    Assert.IsFalse(_a.IsCalloutVisible); Assert.AreEqual(MarkerGlyph.Check, _a.Glyph);
}
[Test] public void Revisado_no_vuelve_a_foco_al_apuntar()
{
    _a.SetHighlighted(true); _a.SetResolved(true); _a.SetFocused(true);
    Assert.AreEqual(MarkerState.Resolved, _a.State);
}
[TestCase("en", "Brake adjustment")]
[TestCase("es-CO", "Ajuste de frenos")]
public void La_etiqueta_cambia_con_el_idioma(string code, string expected)
{
    _a.SetLabel("M1/Point_Brakes"); _a.SetHighlighted(true); _a.SetFocused(true);
    _localization.SetLanguage(code);   // fake ILocalizationProvider que dispara LanguageChanged
    Assert.AreEqual(expected, _a.LabelText);
}

// StableFocusTests
[Test] public void Dispara_una_vez_tras_el_dwell_aunque_el_foco_siga()
{
    var f = new StableFocus(FeedbackTiming.FocusDwell, FeedbackTiming.FocusCooldown); int n = 0;
    for (float t = 0; t < 2f; t += 1f / 72f) if (f.Tick(true, t)) n++;   // 2 s a 72 fps, puntero quieto
    Assert.AreEqual(1, n, "nada de un SFX por fotograma");
}
[Test] public void Un_roce_mas_corto_que_el_dwell_no_dispara()
{
    var f = new StableFocus(FeedbackTiming.FocusDwell, FeedbackTiming.FocusCooldown);
    Assert.IsFalse(f.Tick(true, 0f));
    Assert.IsFalse(f.Tick(true, FeedbackTiming.FocusDwell * .5f));
    Assert.IsFalse(f.Tick(false, FeedbackTiming.FocusDwell * .6f));
}
[Test] public void Salir_y_volver_dentro_del_cooldown_no_repite()
{
    var f = new StableFocus(.15f, .4f);
    f.Tick(true, 0f); Assert.IsTrue(f.Tick(true, .16f));
    f.Tick(false, .2f); f.Tick(true, .25f);
    Assert.IsFalse(f.Tick(true, .45f), "aún en cooldown");
}

// ZoneSequenceTests
[Test] public void Con_un_foco_los_demas_se_atenuan_y_solo_uno_anima()
{
    _runner.Begin(_cockpit);
    _brakes.Entity.RaiseFocusForTests(true);
    Assert.AreEqual(UITokens.DimAlpha, _electricsMarker.CurrentColor.a, 1e-3f);
    Assert.AreEqual(1, _cockpitMarkers.Count(m => m.IsAnimating), "nunca dos animaciones a la vez");
    _brakes.Entity.RaiseFocusForTests(false);
    Assert.Greater(_electricsMarker.CurrentColor.a, UITokens.DimAlpha);
}
[Test] public void Cambiar_de_estacion_limpia_foco_etiqueta_y_contorno()
{
    _runner.Begin(_cockpit); _brakes.SetFocused(true);
    _runner.Begin(_wheels);
    Assert.AreNotEqual(MarkerState.Focused, _brakesMarker.State);
    Assert.IsFalse(_brakesMarker.IsLabelVisible);
    Assert.IsFalse(_brakesHighlight.IsOutlineVisible);
}
```

- [ ] **Paso 2:** `IInspectionLabel.cs` lleva un método y un comentario sobre por qué va aparte de `IInspectionCue` (ISP: el contorno no tiene etiqueta).
- [ ] **Paso 3: `InspectionMarker`.**
  - Añade el **callout** (G3) en el canvas del propio marcador:
    - dos `UnityEngine.UI.Image` de 1,5 mm para la línea, con un quiebre como máximo;
    - la etiqueta TMP en píldora `LabelPill`, rol *Label*;
    - todo con `raycastTarget = false`.

    La línea se revela con `CalloutLine` (`fillAmount`) y apunta hacia fuera del centro del vehículo (`VehicleStage`).
  - `SetDimmed(bool)` aplica `UITokens.DimAlpha` **al instante**, sin tween.
  - `SetLabel` guarda la clave y resuelve; `LanguageChanged` vuelve a resolver.
  - El callout solo es visible si `State == Focused` y el signo es visible, con `LabelIn`/`LabelOut`. Al perder el foco, la salida es inmediata (G8: solo anima lo que entra).
  - `LateUpdate` pasa el foco por `StableFocus` y lanza `FocusStabilized` una sola vez.
- [ ] **Paso 4: `ZoneRunner.Begin(zone)`.** Donde mapea entidades:

```csharp
foreach (IInspectionLabel label in entity.GetComponents<IInspectionLabel>())
    label.SetLabel(item.NameKey);
```

- [ ] **Paso 5: limpieza completa al cambiar de estación.** En `Begin(null)` y antes de `Begin(otraZona)`, para cada entidad de la zona que se deja:
  - `SetFocused(false)` en marcador y contorno;
  - etiqueta oculta;
  - `StableFocus.Reset()`;
  - contorno de foco apagado.

  Lo `Resolved` se limpia como hoy (`ZoneRunner.Mark`).
- [ ] **Paso 6:** `ClickSize` se queda en `(.1, .1)`. Si dos aros quedan a menos de 10 cm en pantalla, se separan los mounts (T7) y no se encoge el área.

### Tarea 6: contorno azul fino solo en el enfocado, cyan translúcido al revisar

**Files:**
- Create: `Module01/Runtime/Flow/InspectionOutlineStyle.cs` (colores, anchos y alfas del contorno por estado; pura)
- Modify: `Module01/Runtime/Flow/InspectionHighlight.cs` (`Repaint` :366-381, `SetWidths` extraído de `OutlinePodium`, fundido en `LateUpdate`)
- Test: Modify `InspectionHighlightTests.cs`, `InspectionHighlightManyPartsTests.cs` e `InspectionCueWiringTests.cs`

Solo se usan las mallas existentes: el contorno es el casco invertido de `InspectionOutline.shader` sobre las piezas de `ebike.fbx`. No hay assets 3D nuevos.

**Interfaces:**
- Produces: `InspectionOutlineStyle.For(bool focused, bool resolved) : OutlineLook { bool Visible; Color Core; Color Glow; float Width; float GlowWidth; }` e `InspectionHighlight.IsOutlineVisible`.

**Regla:**

| Estado | Contorno |
|---|---|
| Pendiente sin apuntar | ninguno |
| Pendiente apuntado | azul fino, **solo esa pieza** |
| Revisado | cyan fino y translúcido, apunten o no |
| Revisado apuntado | sigue cyan; no cambia a azul |

- [ ] **Paso 1: tests que fallan.**

```csharp
[Test] public void Pendiente_sin_apuntar_no_delinea() =>
    Assert.IsFalse(InspectionOutlineStyle.For(focused: false, resolved: false).Visible);

[Test] public void Solo_el_enfocado_recibe_contorno_azul()
{
    _brakes.SetHighlighted(true); _electrics.SetHighlighted(true);
    _brakes.SetFocused(true);
    Assert.IsTrue(_brakes.IsOutlineVisible); Assert.IsFalse(_electrics.IsOutlineVisible);
    Assert.AreEqual(InspectionOutlineStyle.FocusCore, CoreOf(_brakes));
}
[Test] public void Revisado_es_cyan_fino_y_translucido()
{
    OutlineLook s = InspectionOutlineStyle.For(focused: false, resolved: true);
    Assert.IsTrue(s.Visible);
    Assert.AreEqual(InspectionOutlineStyle.ResolvedWidth, s.Width, 1e-6f);
    Assert.Less(s.Core.a, .6f);
}
// InspectionHighlightManyPartsTests
[Test] public void Con_seis_revisados_cada_pieza_sigue_legible()
{
    foreach (var h in _six) { h.SetHighlighted(true); h.SetResolved(true); }
    foreach (var h in _six)
    {
        Assert.LessOrEqual(WidthOf(h), InspectionOutlineStyle.ResolvedWidth + 1e-6f, "fino: no tapa la pieza");
        Assert.Less(CoreOf(h).a, .6f, "translúcido: la pieza se ve debajo");
        Assert.LessOrEqual(GlowOf(h).a, InspectionOutlineStyle.ResolvedGlow.a + 1e-4f, "halo mínimo: no se suma con el vecino");
    }
}
```

- [ ] **Paso 2: implementación.**
  - `InspectionOutlineStyle` lleva los valores de la especificación.
  - `Repaint` usa `For(_focused && _highlighted && !_resolved, _resolved)` y `SetWidths`.
  - El fundido va de 0 a 1 en `FeedbackTiming.OutlineFade`, y solo al encenderse.
- [ ] **Paso 3:** actualizar los tests de `dev` que afirman el verde lleno (`_resolvedColor`) o el blanco-azul `DefaultActiveColor` del foco. `DefaultActiveColor`/`ActiveGlow` y `PodiumOutlineWidth` se conservan solo para el podio, que no cambia.

### Tarea 6b: sin partículas en la inspección y selección de EPP neutral (`ExamFeedback`)

**Lo exige el documento del cliente** («sin destellos ni partículas en el centro de la escena»). La PO lo pide el 30-11 (v2) y sustituye su decisión anterior de no tocarlo.

**Files:**
- Modify: `Module01/Runtime/Flow/ExamFeedback.cs`
  - `ShowCheck` (`CompleteFX`) **sale** del flujo de selección e inspección;
  - `ShowCross` se queda, porque es el resultado de la evaluación de la sección, tras el video («Retry»).
- Modify: `Module01/Scene/Editor/Module01Review1130.cs` (deja de cablear `_check` en v5)
- Test: Create `ExamFeedbackTests.cs`

**Regla:**
- **Añadir un EPP o revisar un punto:** sin chulito, sin destellos y sin partículas. La confirmación es el SFX neutro de T6c, la háptica de T6d y el cambio en la lista o contador. El juicio de correcto o incorrecto **solo** aparece en «Evaluación de tus elecciones».
- `CompleteFX.prefab` y `check.png` de Daniel se conservan en el proyecto, sin uso en M1. No se borran assets del artista.

- [ ] **Paso 1: tests que fallan.**

```csharp
// Solo se comprueba ExamFeedback: la escena puede tener otros ParticleSystem legítimos
// (ambiente, ciudad) que no son feedback de la inspección.
[Test] public void Seleccionar_un_EPP_peligroso_no_hace_que_ExamFeedback_instancie_nada()
{
    _runner.RaiseSelectedForTests(_hazardItem);
    Assert.IsNull(_feedback.LastSpawned, "ni chulito, ni destellos, ni partículas de CompleteFX");
}
[Test] public void Registrar_un_punto_del_vehiculo_no_hace_que_ExamFeedback_instancie_nada()
{
    _runner.RaiseSelectedForTests(_brakesPoint);
    Assert.IsNull(_feedback.LastSpawned);
}
[Test] public void Seleccionar_no_suena_a_correcto()
{
    // Se comprueba el cue y su entrada del manager, nunca el nombre o la ruta de un clip.
    Assert.AreEqual(SoundEnviorementManager.DefaultSounds.M1_ItemAdded, SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
    Assert.AreNotEqual(SoundSystemSfxPlayer.SoundFor(Module01Cue.ModuleComplete), SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
    Assert.AreNotEqual(SoundEnviorementManager.DefaultSounds.Congratulations, SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
}
[Test] public void Reprobar_la_seccion_sigue_mostrando_la_X()
{
    _experience.onEppFailed.Invoke();
    Assert.IsNotNull(_feedback.LastSpawned);
}
```

`RaiseSelectedForTests` se añade a `ZoneRunner` como `internal`, visible para el ensamblado de tests con `InternalsVisibleTo`, si no existe ya un camino de test.

- [ ] **Paso 2:** se quitan `_runner.Selected += ShowCheck` y su campo; `OnEnable`/`OnDisable` solo enganchan los fallos.

### Tarea 6c: SFX con el SoundSystem existente (`SoundEnviorementManager`)

**Sin manager nuevo.** Se usa `SoundEnviorementManager` (`Systems/SoundSystem/Runtime`): singleton con `DefaultSounds` → `ScriptableSoundData` en `Resources`. Hoy no está en la escena v5; el builder lo añade.

**Files:**
- Modify: `Systems/SoundSystem/Runtime/SoundEnviorementManager.cs`
  - el enum `DefaultSounds` gana valores **al final** (10–17), sin renumerar los existentes;
  - `LoadSounds` mapea los nuevos.
- Modify: `Systems/SoundSystem/Runtime/ScriptableSoundData/ScriptableSoundData.cs`
  - los no-loop van con `PlayOneShot(clip, volume)`, para que dos SFX seguidos no se corten;
  - se quita el `Debug.Log("PLAY ADIO MAMON")`: se ejecuta en cada sonido y no debe estar en un build de Quest;
  - con `audioClip == null` no hace nada y avisa una sola vez por SO.
- Create: 8 `ScriptableSoundData` en `Systems/SoundSystem/Runtime/ScriptableSoundData/DataSounds/Resources/` (`SO_DataSound_M1_*`). Son datos, no un manager.
- Create: en `Module01/Runtime/Flow/Feedback/`:
  - `Module01Cue.cs` (enum de eventos);
  - `ISfxPlayer.cs`;
  - `SoundSystemSfxPlayer.cs` (adaptador hacia `SoundEnviorementManager.PlayAudio`);
  - `Module01SoundCues.cs` (observador: eventos de M1 → `ISfxPlayer`).
- Modify: `Module01/Runtime/RideSafe.Module01.asmdef` (referencia a `SoundSystem`)
- Test: Create `Module01SoundCuesTests.cs` (con `FakeSfxPlayer`, que cuenta llamadas por cue)

**Interfaces:**
- Produces:
  - `enum Module01Cue { UiSelect, FocusStable, InspectionOpen, Registered, ItemAdded, ItemRemoved, SectionTransition, ModuleComplete }`
  - `interface ISfxPlayer { void Play(Module01Cue cue); }`
  - `static SoundEnviorementManager.DefaultSounds SoundSystemSfxPlayer.SoundFor(Module01Cue)`
- Consumes:
  - `ZoneRunner.Selected`
  - quitar de `PreparationList`
  - `ItemInspector.Presenting`
  - `InspectionMarker.FocusStabilized`
  - `Module01Experience.onSelectionStarted`, `onVehicleSectionStarted`, `onModuleCompleted`
  - los `Button.onClick` de los paneles del módulo

**Patrón:** Observer más Adapter. `Module01SoundCues` solo traduce eventos a cues y `SoundSystemSfxPlayer` solo habla con el manager existente (SRP y DIP). Los tests inyectan el fake.

- [ ] **Paso 1: tests que fallan.**

```csharp
[Test] public void Cada_evento_emite_su_SFX_una_sola_vez()
{
    _cues.HandleSelected(_item);
    Assert.AreEqual(1, _fake.Count(Module01Cue.ItemAdded));
    Assert.AreEqual(0, _fake.Count(Module01Cue.Registered), "un EPP no es un registro de inspección");
}
[Test] public void Un_punto_del_vehiculo_emite_Registered_y_no_ItemAdded()
{
    _cues.InVehicle = true; _cues.HandleSelected(_brakesPoint);
    Assert.AreEqual(1, _fake.Count(Module01Cue.Registered));
    Assert.AreEqual(0, _fake.Count(Module01Cue.ItemAdded));
}
[Test] public void Mantener_el_puntero_sobre_un_aro_no_repite_el_SFX_de_foco()
{
    for (int frame = 0; frame < 300; frame++) _marker.TickForTests(pointerInside: true, now: frame / 72f);
    Assert.AreEqual(1, _fake.Count(Module01Cue.FocusStable));
}
[Test] public void Los_cues_de_Si_y_No_tienen_intensidad_y_duracion_equivalentes()
{
    // Se comprueba por SO (volumen y duración del clip asignado), nunca por nombre de clip.
    ScriptableSoundData yes = SoundEnviorementManager.GetSound(SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
    ScriptableSoundData no = SoundEnviorementManager.GetSound(SoundSystemSfxPlayer.SoundFor(Module01Cue.UiSelect));
    Assert.AreEqual(yes.volume, no.volume, .02f, "misma intensidad");
    if (yes.audioClip != null && no.audioClip != null)
        Assert.AreEqual(yes.audioClip.length, no.audioClip.length, .08f, "duración equivalente");
    // La valencia perceptual (que ninguno suene más positivo o concluyente) no se puede probar aquí: se valida en Quest.
}
[Test] public void Si_y_No_no_suenan_a_correcto_ni_a_incorrecto()
{
    _cues.HandleAccepted(_item); _cues.HandleDeclined(_item);
    Assert.AreEqual(1, _fake.Count(Module01Cue.ItemAdded)); Assert.AreEqual(1, _fake.Count(Module01Cue.UiSelect));
    Assert.AreEqual(0, _fake.Count(Module01Cue.ModuleComplete), "el sonido de acierto solo cierra el módulo");
}
[Test] public void Barrer_seis_aros_seguidos_no_encadena_seis_sonidos()
{
    // Seis focos estables en 1 s (barrido rápido): con el límite global de 400 ms suenan 3 como mucho.
    for (int i = 0; i < 6; i++) _cues.HandleFocusStable(_markers[i], now: i * (1f / 6f));
    Assert.LessOrEqual(_fake.Count(Module01Cue.FocusStable), 3);
}
[Test] public void El_mismo_evento_dos_veces_en_un_fotograma_suena_una()
{
    _cues.HandleSectionStarted(); _cues.HandleSectionStarted();
    Assert.AreEqual(1, _fake.Count(Module01Cue.SectionTransition));
}
[Test] public void Un_SO_sin_clip_no_rompe_ni_inunda_la_consola()
{
    var data = ScriptableObject.CreateInstance<ScriptableSoundData>();   // sin audioClip
    LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("sin clip"));
    data.PlayAudio(_manager); data.PlayAudio(_manager);                  // un solo aviso
    LogAssert.NoUnexpectedReceived();
}
[Test] public void Cada_cue_tiene_su_sonido_en_el_manager()
{
    foreach (Module01Cue cue in System.Enum.GetValues(typeof(Module01Cue)))
        Assert.IsNotNull(SoundEnviorementManager.GetSound(SoundSystemSfxPlayer.SoundFor(cue)), cue.ToString());
}
```

- [ ] **Paso 2: `DefaultSounds`.** Se añaden al final: `M1_UiSelect = 10, M1_FocusStable = 11, M1_InspectionOpen = 12, M1_Registered = 13, M1_ItemAdded = 14, M1_ItemRemoved = 15, M1_SectionTransition = 16, M1_ModuleComplete = 17`. `LoadSounds` los mapea con `Resources.Load<ScriptableSoundData>("SO_DataSound_M1_…")`.
- [ ] **Paso 3:** `Module01SoundCues` se suscribe a los eventos y deduplica por `(cue, Time.frameCount)`. `SoundSystemSfxPlayer.Play(cue)` traduce a `DefaultSounds` y llama a `SoundEnviorementManager.PlayAudio`.
- [ ] **Paso 4:** el builder añade a v5, solo si no existe, un `SoundEnviorementManager` con sus dos `AudioSource` (2D, `playOnAwake` off), más el componente `Module01SoundCues`. La voz y la música (`BackgroundMusic`) no cambian. Los SFX van por la fuente no ambiental, sin ducking.

### Tarea 6d: háptica ligera solo en acciones confirmadas

**Files:**
- Create: `Module01/Runtime/Flow/Feedback/Module01HapticCues.cs`. Escucha los mismos eventos que T6c y llama a `IHapticFeedback.TryPulse` (interfaz existente en `Systems/Tutorial/Runtime/Presentation`; implementación `AutoHandTutorialInputService.TryPulse`).
- Modify: `Module01/Runtime/RideSafe.Module01.asmdef` (referencia a `Tutorial`; sin ciclo, porque `Tutorial` no referencia M1)
- Test: Create `Module01HapticCuesTests.cs` (con `FakeHaptics`)

**Regla:** vibra **solo** en `UiSelect`, `InspectionOpen`, `Registered`, `ItemAdded` e `ItemRemoved`, en la mano derecha (la del puntero, como enseña el tutorial del módulo 0). **Nunca** en `FocusStable`, ni en hover, ni en las transiciones o el cierre. En PC, sin implementación, no hace nada.

- [ ] **Paso 1: tests que fallan.**

```csharp
[Test] public void El_hover_nunca_vibra()
{
    for (int i = 0; i < 100; i++) _haptics.Handle(Module01Cue.FocusStable);
    Assert.AreEqual(0, _fake.Pulses);
}
[Test] public void Si_y_No_vibran_igual()
{
    _haptics.Handle(Module01Cue.ItemAdded); float yes = _fake.LastAmplitude;
    _haptics.Handle(Module01Cue.UiSelect); float no = _fake.LastAmplitude;
    Assert.AreEqual(yes, no, 1e-4f, "la vibración no delata la opción correcta");
}
[Test] public void Una_accion_confirmada_vibra_una_vez_y_ligero()
{
    _haptics.Handle(Module01Cue.ItemAdded);
    Assert.AreEqual(1, _fake.Pulses);
    Assert.LessOrEqual(_fake.LastAmplitude, FeedbackTiming.HapticAmplitude);
    Assert.LessOrEqual(_fake.LastSeconds, FeedbackTiming.HapticSeconds);
}
```

- [ ] **Paso 2:** el builder enlaza la referencia `IHapticFeedback` con el `AutoHandTutorialInputService` de v5, como campo `MonoBehaviour` validado con `is IHapticFeedback`. Si no lo encuentra, avisa en consola y no falla.

### Tarea 7: anclajes de los seis puntos en la e-bike

**Seis puntos** (revisión del 24-11): dirección, frenos, eléctrico, llantas, transmisión y luces. El guion todavía dice cinco (ver Global Constraints). La patineta sigue con cinco, sin transmisión. Nada de esta tarea asume el número: los contadores y los tests lo leen de la zona.

**Files:**
- Modify: `Module01/Editor/VehicleProfiles.cs`
  - `Definition`: nuevo `MountOverrides` y `PodiumOutlineParts`
  - orden de piezas en :119-135
- Modify: `Module01/Runtime/Flow/InspectionHighlight.cs` (`OutlinePodium` acepta nombres extra)
- Modify: `Module01/Runtime/Data/VehicleProfileSO.cs` (guarda `PodiumOutlineParts` por punto)
- Modify: `Module01/Runtime/Flow/ZoneRunner.cs:93` (`OutlinedOnPodium` deja de ser solo frenos)
- Create: menú en `Module01Review1130.cs`, «Mover los puntos de la e-bike». **Reescribe** los mounts existentes; hoy solo se crean si faltan.
- Modify: `Module01/Editor/Module01VehicleStaging.cs`. `MountOnPartCenter(pointId)` se generaliza a `MountOnPart(pointId, Vector3 fractionInPartBounds)`, y `MountOnPartCenter` llama a la nueva con `(.5,.5,.5)`.

**Importante (`Docs/memory.md`, 22-11):** los mounts guardados ya no cuadran con la caja del vehículo, así que **no se recalculan desde `VehicleProfiles.Mounts`**. En la tabla de abajo, «Mount inicial» es una **fracción de la caja de la pieza** (`u` a lo largo, `v` en altura, `w` a lo ancho), no de la del vehículo, y `MountOverrides` guarda esas fracciones. Hoy la dirección está en el centro de `tenedor` (`RemountSteering`), que es justo lo que la revisión ve «entre los radios».
- Test: Modify `VehiclePartsTests.cs:152-156,196-201,226-247`; `VehicleMountTests`

**Interfaces:**
- Produces:
  - `Definition.MountOverrides : IReadOnlyDictionary<string, Vector3>`, que tiene prioridad sobre `Mounts` solo para su vehículo, así que la patineta no cambia.
  - `VehicleProfileSO.PodiumOutlinePartsFor(string pointId) : IReadOnlyList<string>`

**Objetivos del documento y lo que se hace con las piezas existentes:**

| Punto | Anclaje (primera pieza + mount) | Contorno al revisar |
|---|---|---|
| Dirección | `tenedor`, en su parte alta (unión de potencia y tubo de dirección). Mount inicial `(.5,.92,.5)` | `tenedor` (corte en las botellas: fuera de alcance) |
| Frenos | `freno_de`, en la punta de la maneta visible. Mount inicial `(.5,.5,.9)` | `freno_de`, `freno_iz` (sin el mando eléctrico); en el podio las dos manetas |
| Eléctrico | `display`, en el botón o la pantalla. Mount inicial `(.5,.6,.5)` | `display`, `pantalla` |
| Llantas | **Implementado: `rueda_tracera1` primero** (la delantera cae bajo el checklist en cockpit; reemplaza el valor inicial `caucho`). Mount `(.5,.95,1)`, en la banda de la cubierta | `caucho`, `rueda_tracera1`, contorno fino |
| Transmisión | `pedales`, en la zona del plato, del lado de la transmisión. Mount inicial `(.5,.5,1)` | bici: `pedales`; podio (`PF_Podium_Drivetrain_Ebike`): `cadena`, `plato_grande`, `plato_pequeño` |
| Luces | `luz_delantera`, en el faro. Mount inicial `(.5,.5,.5)` | `luz_delantera`, `luz_tracera` (una sola comprobación en el resumen, ya es así) |

Los mounts iniciales son el punto de partida: se ajustan con capturas (Paso 5) hasta que cada aro quede sobre su pieza y a más de 9 cm en pantalla del vecino.

- [ ] **Paso 1: tests que fallan** en `VehiclePartsTests`:
  - `point_wheels` empieza por `caucho`;
  - `point_drivetrain` delinea en el podio `cadena` y `plato_grande`;
  - `MountOverrides` de la e-bike existe y la patineta no tiene.
- [ ] **Paso 2:** `Definition` recibe `mountOverrides` y `podiumOutlineParts` como parámetros opcionales al final, para no romper la patineta. La e-bike los rellena con la tabla de arriba.
- [ ] **Paso 3: `OutlinePodium(GameObject podium, IEnumerable<string> extraNames)`.** Une los nombres de `_parts` con los extra. `ZoneRunner` pasa `profile.PodiumOutlinePartsFor(item.ItemId)`, y `OutlinedOnPodium` pasa a «tiene piezas de podio declaradas» en lugar de comparar con frenos.
- [ ] **Paso 4: menú «Mover los puntos de la e-bike».** Diagnóstico de solo lectura primero: lista los `mount_*` actuales de la e-bike en v5 y su pieza. Después, por cada punto de la tabla, `MountOnPart(pointId, fracción)`, **solo en la e-bike** (con un parámetro de perfil, porque `MountOnPartCenter` recorre todos los vehículos), con Undo y marcando la escena sucia. `VehicleStage.MoveToPart` hace el resto en runtime.
- [ ] **Paso 5: captura por punto desde la vista del usuario.** Se usa el probe del bridge con las cuatro zonas del vehículo; las capturas van a `Docs/capturas/2026-11-30_revision/`.
- [ ] **Paso 6:** comprobar que el punto abre la ficha de la pieza que señala. Con el walk de `Module01SliceTests`, que pulsa `tenedor/point_steering`, actualizado si cambian rutas.

### Tarea 8: miniatura propia por comprobación en el resumen (05:04–06:28)

**Files:**
- Modify: `Module01/Editor/VehicleProfiles.cs` (`Definition.Shots`: encuadre por punto)
- Modify: `Module01/Editor/VehiclePartRenderer.cs` (`Photograph`, :82-108)
- Test: `Module01SliceTests.cs:556` (sigue: cada tarjeta con imagen) y uno nuevo en `VehiclePartsTests`, que exige encuadres distintos para frenos y eléctrico.

**Interfaces:**
- Produces: `readonly struct PartShot { float Yaw; float Elevation; float OrthoSize; string[] FocusParts; }` y `Definition.ShotFor(string pointId) : PartShot?`. Con `null` se usa el encuadre actual.

- [ ] **Paso 1: test que falla.**

```csharp
[Test] public void Frenos_y_electrico_no_comparten_encuadre()
{
    var bike = VehicleProfiles.All.First(d => d.AssetSuffix == "Ebike");
    PartShot? brakes = bike.ShotFor("point_brakes"), electrics = bike.ShotFor("point_electrics");
    Assert.IsTrue(brakes.HasValue && electrics.HasValue);
    CollectionAssert.AreNotEquivalent(brakes.Value.FocusParts, electrics.Value.FocusParts);
}
```

- [ ] **Paso 2: encuadres de la e-bike.**
  - **Frenos:** `FocusParts = {"freno_de"}`, de frente y desde arriba, como lo ve el ciclista: yaw 160°, elevación .5 rad, `OrthoSize` .12. Debe leerse como una maneta.
  - **Eléctrico:** `FocusParts = {"display"}`, desde atrás y arriba: yaw 180°, elevación .7 rad, `OrthoSize` .10. Debe leerse como el mando de encendido.
  - Los demás se quedan como hoy.
- [ ] **Paso 3:** `Photograph(prefab, parts, body, part, PartShot? shot)`. Si hay `shot`, la vista se calcula con su yaw y elevación, el foco con `FocusParts` y el tamaño con `OrthoSize`. Si no, el camino actual sin cambios.
- [ ] **Paso 4:** volver a correr «Fotografiar las piezas…» con v5 abierto, fuera de Play. Revisar los PNG de frenos y eléctrico y ponerlos en el reporte.

**Al cerrar la FASE 2:** la PO corre EditMode `MarkerVisualStateTests`, `InspectionMarker*Tests`, `StableFocusTests`, `InspectionHighlight*Tests`, `InspectionCueWiringTests`, `ExamFeedbackTests`, `Module01SoundCuesTests`, `Module01HapticCuesTests`, `ZoneSequenceTests`, `VehiclePartsTests`, `VehicleMountTests` y `NoWhiteSpheresTests`, y PlayMode `Module01SliceTests`. Antes de entregar se prueba en el **Quest**: lectura del aro azul sobre la bici roja, háptica y volumen de los SFX.

Capturas que se entregan:
- los seis puntos pendientes;
- uno con foco y su nombre;
- dos y tres revisados;
- el resumen con sus miniaturas.

### Checkpoint de la Fase 2: capturas y prueba en Quest (antes de la Fase 3)

**Capturas** desde la vista del usuario, en `Docs/capturas/2026-11-30_revision/fase2/`:
- [ ] todos los puntos pendientes (las cuatro zonas del vehículo);
- [ ] un punto enfocado, con su nombre y el contorno azul;
- [ ] 2–3 puntos revisados a la vez;
- [ ] los 6 revisados;
- [ ] la misma vista **sin UI de debug** (sin gizmos, sin overlays del probe ni stats).

**En Quest**, por un recorrido real, hay que validar:
- [ ] que el azul se lee sobre la bicicleta roja;
- [ ] el grosor aparente del aro (3 mm / 4,5 mm a la distancia de la vista);
- [ ] la legibilidad de la etiqueta;
- [ ] el ruido visual con seis ✓;
- [ ] el volumen de `FocusStable`;
- [ ] que el SFX no fatiga al recorrer los puntos;
- [ ] la intensidad de la háptica;
- [ ] que **nada se percibe como «correcto» o «incorrecto» antes de evaluar**;
- [ ] que el SFX y la háptica de **«Sí» y «No» en el pedestal de EPP** se perciben con intensidad, duración y valencia equivalentes: ninguno suena más positivo, satisfactorio, correcto o concluyente (G12). Lo juzga alguien que no conoce qué elemento es correcto;
- [ ] la separación del aro respecto a la pieza (`DotLift` de 5 cm).

Lo que no pase se ajusta en `MarkerStyles`, `InspectionOutlineStyle`, `FeedbackTiming` o el volumen del SO, sin tocar la lógica, y se repite el checkpoint.

---

## FASE 3: experiencia de EPP, tarjetas y subtítulos

### Tarea 9: sin carteles persistentes por estación (00:48 en adelante)

**Files:**
- Modify: `Module01/Runtime/Flow/Module01Experience.cs` (`Arrive` :281-302, `RefreshInstruction` :305-311, `Update` :330, `StartZones` :270)
- Test: `Module01SliceTests.cs:435` (el cartel sigue a la opción de subtítulos), con un caso nuevo

**Interfaces:**
- Produces: `bool _selectionHintShown` y `ShouldShowInstruction()`, una función privada que reúne la regla en un solo sitio.

**Regla:**
- **Sección de EPP:** el cartel sale **una vez**, en la primera parada tras «Iniciar». Solo lleva la instrucción `M1/Choose_Instruction`, sin título de estación: no se inventa un título nuevo. Se apaga al primer movimiento entre estaciones o al abrir un objeto y **no vuelve**, ni al regresar con «Estación anterior» ni al repetir la sección. La voz `Narration_SelectionInstruction` ya da la instrucción al empezar.
- **Zona (G1):** la instrucción de EPP sale en la zona **BOTTOM**, encima de la franja de subtítulos, sin solaparse (`AssertHudDoesNotOverlap`). No en el TOP: en EPP no hay encabezado persistente.
- **Sección del vehículo:** el encabezado «Inspección preoperacional · 02 / 06» de la Tarea 2 (TOP).
- Las claves `M1/Stop_*` quedan en I2; `Module01LibraryTests:315` las sigue exigiendo.

- [ ] **Paso 1: test PlayMode que falla.**

```csharp
[UnityTest] public IEnumerator El_cartel_de_EPP_sale_una_vez_y_no_vuelve_por_estacion()
{
    yield return StartSelection();
    Assert.IsTrue(Instruction.activeSelf, "instrucción al empezar la selección");
    yield return NextZone();
    Assert.IsFalse(Instruction.activeSelf, "libre al cambiar de estación");
    yield return PreviousZone();
    Assert.IsFalse(Instruction.activeSelf, "y no vuelve al regresar");
}
```

Los helpers `StartSelection`, `NextZone` y `PreviousZone` ya existen en la suite o se extraen de los walks actuales.

- [ ] **Paso 2: código.**

```csharp
private bool _selectionHintShown;   // se pone a false solo al reiniciar la sesión, no al repetir la sección

// Arrive: en vez de `_instructionKey = zone.TitleKey; RefreshInstruction();`
_instructionKey = _director.InVehicleSection ? VehicleSectionTitleKey : FirstStopHintKey();
RefreshInstruction();

private string FirstStopHintKey()
{
    if (_selectionHintShown) return null;
    _selectionHintShown = true;
    return SelectionHintKey;
}
public const string SelectionHintKey = "M1/Choose_Instruction";

private void RefreshInstruction()
{
    if (string.IsNullOrEmpty(_instructionKey)) { _instruction.SetActive(false); return; }
    _instructionText.text = _director.InVehicleSection
        ? SignText(UIText.Resolve(_instructionKey), UIText.Resolve("M1/Inspect_Instruction"))
        : SignText(string.Empty, UIText.Resolve(_instructionKey));
    _instruction.SetActive(ShouldShowInstruction());
}

private bool ShouldShowInstruction() =>
    SubtitlesEnabled && !string.IsNullOrEmpty(_instructionKey) && !_inspector.IsPresenting
    && (Phase == "Choosing" || Phase == "Moving");
```

- En `Update`, `_instruction.SetActive(ShouldShowInstruction());`.
- En el `HandlePresenting` del inspector (abrir un objeto) en la sección de EPP: `_instructionKey = null`.
- `SignText` con título vacío no debe dejar la línea del título. Se añade la rama `string.IsNullOrEmpty(title) ? instruction-only`, con su test en `BrandMarkLayoutTests` (:85,227 afirman la marca inline con el título: con título vacío la marca va junto a la instrucción).

- [ ] **Paso 3:** captura de la primera estación con el cartel y de la segunda sin él.

### Tarea 9b: ficha contextual al lado del objeto (G9, G13)

**Files:**
- Modify: `Module01/Runtime/Flow/ItemInspector.cs` (colocación de la ficha emergente que ya existe respecto a los `Bounds` del modelo presentado)
- Modify: `Module01/Scene/Editor/Module01PresentationBuilder.cs:120-140` (anclas de la ficha; edición en sitio)
- Test: Create `ContextCardPlacementTests.cs` (EditMode, función pura) y un caso en `Module01SliceTests` (`AssertHudDoesNotOverlap` ya existe)

**Interfaces:**
- Produces: `static Vector3 ItemInspector.SideOf(Bounds model, Vector3 viewRight, float gap)` (pura): el centro de la ficha a la derecha del modelo, con 4 cm de aire y centrada en altura.

**Regla (G9, G16):** la ficha es un componente **aprobado**. Primero se verifica; solo se recoloca si hay un problema demostrado.
- El componente sigue visible y la ficha **nunca** se superpone al modelo en pantalla.
- La ficha queda a ≤ 20° del objeto y dentro del cono cómodo (G13).
- No se diseña una ficha nueva: si hay que moverla, es la del kit, recolocada, con su diseño intacto.

- [ ] **Paso 0: verificación.** Capturas del pedestal de EPP (incluida la chaqueta de T11) y del podio de un punto, midiendo la superposición en pantalla entre ficha y modelo y el ángulo ficha–objeto.
  - **Sin superposición y a ≤ 20°:** T9b se cierra sin cambios. Los tests de abajo quedan como regresión, sin `SideOf`.
  - **Con problema:** se sigue con los pasos 1 a 3 y se añade la excepción a G16 con la captura.
- [ ] **Paso 1: tests que fallan.**

```csharp
[Test] public void La_ficha_va_a_la_derecha_del_modelo_sin_tocarlo()
{
    var model = new Bounds(Vector3.forward * 1.1f, new Vector3(.6f, .5f, .3f));
    Vector3 c = ItemInspector.SideOf(model, Vector3.right, gap: .04f);
    Assert.Greater(c.x, model.max.x); Assert.AreEqual(model.center.y, c.y, 1e-4f);
}
[UnityTest] public IEnumerator Con_la_chaqueta_grande_la_ficha_no_tapa_la_prenda() { /* rect en pantalla de la ficha ∩ rect del modelo = ∅ */ yield break; }
[UnityTest] public IEnumerator La_ficha_queda_a_menos_de_20_grados_del_objeto() { yield break; }
```

- [ ] **Paso 2:** `PresentWith` coloca la ficha con `SideOf` después de dimensionar el modelo (va antes de la chaqueta de T11, que cambia los `Bounds`).
- [ ] **Paso 3:** capturas del pedestal de EPP y del podio de un punto, con la ficha al lado.

### Tarea 10: primera tarjeta de «¡Felicitaciones!» centrada bajo el logo (04:58–05:02)

**Files:**
- Create: `Module01/Runtime/Flow/AlignBelowMark.cs`
- Modify: `Module01/Runtime/Flow/Module01Experience.cs` (`ShowAchievement`: alinea solo en «Congrats»)
- Modify: `Module01Review1130.cs` (menú «Enlazar la tarjeta con el logo»: busca por nombre exacto `ridesafe-horizontal-reverse (1)` bajo `House04`)
- Test: Create `AlignBelowMarkTests.cs`

**Interfaces:**
- Produces: `static Vector2 AlignBelowMark.OffsetFor(Vector3 markLocal, float markBottomLocal, float panelHalfHeight, float gap, Vector2 limits)` (pura) y `AlignBelowMark.Apply(RectTransform panel, Transform mark, Canvas canvas)`.

**Antes de codificar:** medir en el editor la posición real del logo y del panel. El logo ya se encogió un 30 % y su borde de abajo está a 1,75 m (`Module01Meeting1122.ShrinkWallLogo`), así que se mide sobre la escena de `origin/dev`. El explorador estimó el logo a unos 0,24 m a la derecha del centro de vista desde `anchor_table_tools`; está sin verificar. Si la diferencia viene del anclaje y no del panel, la PO decide entre re-orientar la parada (toca el encuadre de la mesa) y desplazar la tarjeta. Por defecto se desplaza la tarjeta.

- [ ] **Paso 1: tests puros que fallan.**

```csharp
[Test] public void Centra_la_tarjeta_en_x_del_logo()
{
    Vector2 o = AlignBelowMark.OffsetFor(new Vector3(130f, 300f, 0f), 250f, 120f, 20f, new Vector2(400f, 400f));
    Assert.AreEqual(130f, o.x, 1e-3f);
}
[Test] public void Deja_aire_visible_bajo_el_logo()
{
    Vector2 o = AlignBelowMark.OffsetFor(new Vector3(0f, 300f, 0f), 250f, 120f, 20f, new Vector2(400f, 400f));
    Assert.AreEqual(250f - 20f - 120f, o.y, 1e-3f); // borde superior 20 por debajo del borde inferior del logo
}
[Test] public void No_saca_la_tarjeta_de_los_limites()
{
    Vector2 o = AlignBelowMark.OffsetFor(new Vector3(900f, 300f, 0f), 250f, 120f, 20f, new Vector2(400f, 400f));
    Assert.AreEqual(400f, o.x, 1e-3f);
}
```

- [ ] **Paso 2: implementación.** `OffsetFor` es pura (clamp). `Apply` hace dos cosas:
  - proyecta el centro y el borde inferior del logo (sus `bounds` de SpriteRenderer) al plano del canvas, con `canvas.transform.InverseTransformPoint` del punto en el que el rayo cámara→logo corta ese plano;
  - fija `panel.anchoredPosition`.

  Se llama **una vez** al abrir la tarjeta, no cada fotograma: el canvas va con la cabeza.
- [ ] **Paso 3:** en `ShowAchievement`, se aplica solo con `phase == "Congrats"` y `_wallLogo != null`, en un campo serializado nuevo. En los demás casos `anchoredPosition` vuelve a cero.
- [ ] **Paso 4:** captura desde la posición normal del usuario: centro horizontal de la tarjeta igual al del logo, y una franja visible bajo el logo.

### Tarea 11: la prenda fluorescente a escala adulta en el detalle (03:47–03:50)

**Files:**
- Modify: `Module01/Runtime/Data/SafetyItemSO.cs` (`ItemPresentation _presentation`)
- Modify: `Module01/Editor/Module01Library.cs:379-382` (`hiviz_day`) y el constructor de entidades que copia `Entry` → SO
- Modify: `Module01/Runtime/Flow/ItemInspector.cs:206-240` (`PresentWith`)
- Test: Create `ItemPresentationTests.cs`; revisar `ItemInspectorTests.cs:176-186`, `FocusDomeSceneTests.cs:114`, `PopupNameLayoutTests`

**Interfaces:**
- Produces:

```csharp
[System.Serializable] public struct ItemPresentation
{
    [Tooltip("Tamaño del lado mayor en el pedestal, en metros. 0 = el de siempre (ItemInspector.DisplaySize).")]
    public float DisplaySize;
    [Tooltip("Giro inicial en el pedestal, en grados: 0 = de frente al aprendiz.")]
    public float InitialYaw;
    [Tooltip("Cuánto se aleja del aprendiz para caber entero, en metros.")]
    public float ExtraDistance;
}
public ItemPresentation Presentation => _presentation;
```

- `ItemInspector.SizeFor(SafetyItemSO) : float`, pura.

**Valores para `hiviz_day`:** `DisplaySize` de .70 (adulto con mangas abiertas), `InitialYaw` de -30° (tres cuartos) y `ExtraDistance` de .45. Se ajustan con captura hasta ver el torso y las mangas completos. Las demás prendas superiores (O02, O16) se revisan en la misma captura, y la PO decide si llevan lo mismo.

- [ ] **Paso 1: tests que fallan.**

```csharp
[Test] public void Sin_presentacion_usa_el_tamano_de_siempre() =>
    Assert.AreEqual(ItemInspector.DisplaySize, ItemInspector.SizeFor(Item(0f)), 1e-5f);
[Test] public void La_prenda_usa_su_tamano_adulto() =>
    Assert.AreEqual(.70f, ItemInspector.SizeFor(Item(.70f)), 1e-5f);
```

- [ ] **Paso 2: `PresentWith`.**
  - Se reemplaza `DisplaySize / longest` por `SizeFor(item) / longest`.
  - Tras centrar: `model.transform.Rotate(_stage.up, item.Presentation.InitialYaw, Space.World)` y `_instance.transform.localPosition += Vector3.forward * item.Presentation.ExtraDistance`.
  - El giro automático sigue, pero empieza desde esa orientación.
- [ ] **Paso 3: prueba de choques.** Los textos y el popup se ordenan desde `DisplaySize` (`Module01PresentationBuilder.cs:120-140`). Si con la prenda grande el popup choca, la regla de caja se calcula con el tamaño real del modelo, y `AssertHudDoesNotOverlap` del slice debe seguir pasando.
- [ ] **Paso 4:** volver a construir las entidades (menú existente de `Module01SceneEntities`) para que el SO reciba la presentación. Captura del detalle.

### Tarea 12: subtítulos fuera de la silueta de la bici (05:04–05:18)

**Files:**
- Modify: `UI/Editor/UIComposition.cs:25` (constantes del perfil del vehículo junto a `SubtitlePitch`)
- Modify: `Module01/Runtime/Flow/Module01Experience.cs` (al entrar o salir de la sección del vehículo)
- Modify: `Module01/Runtime/Flow/Module01Experience.cs` (campo `GazeFollower _subtitleFollower`, cableado por el builder)
- Test: Create un caso en `Module01SliceTests`: en el vehículo, el rect de subtítulos en pantalla no corta el rect de la bici.

**Interfaces:**
- Consumes: `GazeFollower.Configure(float distance, float pitchDegrees, float yawDegrees)`.
- Produces: `SubtitleProfile.Default (2f, 25f, 0f)` y `SubtitleProfile.Vehicle (1.6f, 35f, 0f)`. Es un `readonly struct` en runtime, porque las constantes de `UIComposition` son de editor.

**Punto de partida:** `origin/dev` ya bajó los subtítulos a 25° (`UIComposition.SubtitlePitch`, «nada tapa el logo») y los dibuja siempre encima (`SubtitleView.DrawOnTop`). Por eso, sobre la bici, el texto tapa las ruedas sin remedio. El perfil por defecto pasa a `(2f, 25f, 0f)`; no se toca la regla del logo.

**Cálculo:** la bici está a 2,7 m. Desde 1,6 m de altura ocupa de unos 10° (manubrio) a unos 31° (suelo bajo las ruedas) por debajo del horizonte. Con los subtítulos a 1,6 m y unos 35° quedan bajo la silueta. **Tope de comodidad en VR: 35°.** Bajar más la vista para leer cansa el cuello y se sale de la zona cómoda de lectura, así que el perfil del vehículo queda en `(1.6f, 35f, 0f)` y **se valida en el Quest**, no solo en la captura de PC. Se ajusta con captura. Si en VR resultan demasiado bajos, la alternativa es desplazarlos en yaw hacia el lado libre; se decide con la PO.

- [ ] **Paso 1:** test PlayMode que falla, comparando los rects en pantalla del `SubtitleView` y de los renderers de la bici.
- [ ] **Paso 2:** en `Arrive`, al entrar en la sección del vehículo, `_subtitleFollower.Configure(Vehicle…)`. Al salir de la sección (`ContinueAfterReview` / `ShowModuleComplete` / repetir), `Default`.
- [ ] **Paso 3:** captura a 05:08 (explicación del vehículo): las ruedas y la transmisión se ven y el texto queda debajo.

**Al cerrar la FASE 3:** la PO corre EditMode `AlignBelowMarkTests`, `ItemPresentationTests`, `ItemInspectorTests`, `BrandMarkLayoutTests` y `FocusDomeSceneTests`, y PlayMode `Module01SliceTests`.

---

## FASE 4, FUERA DE LA EJECUCIÓN PRINCIPAL: entrada del garaje (01:13–01:18)

### Tarea 13: contraste de piso y pared y sombra de contacto en la puerta

**No se ejecuta en este plan (PO, 30-11).** El contraste de piso, el material y la sombra de contacto se revisarán como **pase de environment/art** después de cerrar UI, interacción y feedback. Esta tarea queda solo como referencia para ese pase. La jamba y el umbral siguen siendo del artista.

**Files:**
- Create: `Models/CITY/Materials/suelo_entrada.mat`, una variante más oscura (valor ~.45) del `suelo 1.mat`, solo si se puede asignar por zona. Si no se puede, se oscurece `suelo 1.mat` con aprobación.
- Create: `Module01/Art/M_ContactShadow.mat` (URP Unlit, transparente, degradado radial) sobre un `Quad` primitivo al pie de la puerta. Es un quad plano: no hay modelado.
- Modify: menú «Entrada del garaje» en `Module01Review1130.cs`, por nombre exacto (`Door_Garage_Brown_5x`, `Wall_Door_Garage_B_5x (2)`, `interior/suelo`).

- [ ] **Paso 1:** diagnóstico de solo lectura del suelo: cuántos submeshes y materiales hay bajo `interior.fbx` en la entrada.
- [ ] **Paso 2:** aplicar la variante de material y el quad de sombra con Undo.
- [ ] **Paso 3:** captura desde la primera mesa. La puerta debe leerse como una puerta que llega al suelo y el banner exterior se conserva.
- [ ] **Paso 4:** si el cambio de albedo afecta al GI, se rehornea en local por CPU y **los lightmaps no se commitean**.

---

## FASE 5: aprobación visual (cierre)

### Tarea 14: recorrido de aprobación desde la vista del usuario

- [ ] **Paso 1:** con el bridge y DesktopMode, recorrer EPP → video → «¡Felicitaciones!» → vehículo → resumen → final, con capturas en `Docs/capturas/2026-11-30_revision/` nombradas con la marca de tiempo del documento (`0048_estacion.png`, `0458_felicitaciones.png`, `0508_subtitulos.png`, …).
- [ ] **Paso 2:** por cada uno de los seis puntos:
  - el aro abre la ficha de la pieza que señala;
  - con varios confirmados, cada ✓ deja identificable qué se revisó.
- [ ] **Paso 2b: puntuación visual** (skill `unity:craft-game-floors`, `references/visual-scorecard.md`), acotada a lo que se tocó:
  - **Superficies:** aros y ✓ del vehículo, cartel de instrucción, tarjetas de «¡Felicitaciones!», detalle de la chaqueta y subtítulos en el vehículo.
  - **Ejes:** disciplina de paleta, intencionalidad de la UI y visibilidad del feedback, del 1 al 5, con una línea de evidencia por eje (`eje: n/5 — evidencia`).
  - Antes de cada captura puntuada se renderiza un fotograma de calentamiento y se descarta.
  - Lo que quede por debajo de 3 se arregla antes de cerrar.
  - Consola sin errores.
- [ ] **Paso 2d: QA de la gramática (G15).**
  - Las 10 capturas de G15, en `Docs/capturas/2026-11-30_revision/qa/`.
  - Cada una puntuada de 1 a 5 en jerarquía, legibilidad, consistencia, densidad, foco de atención, alineación y spacing, con una línea de evidencia.
  - La **prueba de los 2 segundos** la hace alguien que no implementó la pantalla. Si la captura no deja claro dónde mirar, qué está activo y qué puede hacer el usuario, se rechaza.
  - **Chequeo de marca** por captura: logo y aire, color sin significado solo cromático, lenguaje calmado sin promesas de certificación, la siguiente acción se entiende sin conocer la marca.
  - Una captura que no pase se corrige y se repite antes de cerrar.
- [ ] **Paso 2c: referencia de producto** de la PO: «RISK SIMULATOR DEMO REEL» (https://youtu.be/wy2CCJIX_ko, canal de Daniel Arturo Machado Mejía). Se compara el acabado de los marcadores, las tarjetas y el feedback con lo que la PO señale del video. **Es solo referencia interna: nada del video (textos, nombres, assets) entra en el producto.** El agente no puede ver el video: necesita los minutos o capturas que ella elija.
- [ ] **Paso 3:** tabla de cobertura en el reporte a la PO: ítem del documento → tarea → estado (hecho / parcial / fuera de alcance, con el motivo).
- [ ] **Paso 4:** entregar la lista «Fuera de alcance» al artista y a Daniel. Ofrecer grabar el video de flujo; no se graba sin que ella lo pida.
- [ ] **Paso 5:** la PO corre las suites completas, EditMode y PlayMode. Los commits van solo cuando ella lo pida, con un mensaje por fase.

---

## Cobertura del documento

| Documento | Tarea |
|---|---|
| 01:13 Acceso del garaje | Pase de environment/art posterior (T13 como referencia); jamba y umbral, artista |
| 00:48 Banners por estación | T9 |
| 04:58 Tarjeta 1 centrada | T10 |
| 02:12 Faro LED | Fuera de alcance (modelo) |
| 03:47 Prenda a escala | T11 |
| 03:10 / 03:22 / 03:35 Español | T1 |
| Marcadores: pendiente, al apuntar, revisado (azul/cyan) | T4, T5, T6 |
| «Sin destellos ni partículas»; selección neutral | T6b |
| SFX y háptica (pedido de la PO, v2) | T6c, T6d |
| Visual System & Interaction Grammar (PO, v3) | T2 (G4, G10), T2b (G2, G5, G7, G11, G14), T5 (G3, G8), T6c (G12), T9 (G1), T9b (G9, G13), T14 (G15) |
| 05:04 Encabezado y «Dirección del manubrio» | T2 |
| 05:04 Subtítulos sobre la bici | T12 |
| Ubicación de los 6 puntos | T7 (anclajes; contornos parciales donde el FBX no separa piezas) |
| Aprobación visual | T14 |
| Contador y resumen, miniaturas | T2, T8 |
| 06:48 Tarjeta 2 simplificada | T3 |

> **Nota 2026-12-04 — «6 ✓ simultáneos»:** sin cambio de runtime. La inspección es por estación (ZoneRunner limpia los aros al cambiar), así que el checkpoint se valida como: encabezado 06/06, 6 segmentos de progreso, ✓ en los puntos visibles de cada estación, resumen final con los seis y sin estado colgado.
