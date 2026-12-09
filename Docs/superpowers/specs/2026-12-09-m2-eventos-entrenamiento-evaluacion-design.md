# Módulo 2 — Eventos de entrenamiento y evaluación durante el recorrido

Fecha: 2026-12-09 · Rama base: `fix/m1-revision-ebike` con `dev` fusionado hasta `daba00cd`.
Estado: **diseño para aprobación de Charlie**. No se programa nada hasta su OK.

## 1. Qué es y por qué

El módulo 2 enseña a **ver y hacerse ver en los conflictos**: el permiso para avanzar no garantiza que
el otro te haya visto. El alumno tiene que exponer la línea de visión, mirar, detectar la primera pista,
predecir lo que hará el otro, adaptar velocidad y posición, y entrar solo cuando el conflicto está libre.

Lo pide Esteban (cliente). Charlie quiere montar **ya** la experiencia completa del módulo —
entrenamiento y evaluación— sobre la ciudad que está terminando Daniel, para la e-bike y la patineta.
La moto llega después, cuando Daniel termine su modelo; el diseño debe dejarla entrar sin rehacer nada.

### Reparto y plazo (Charlie, 09-12)

- **Daniel**: diseño de nivel, horneado, arte de la ciudad.
- **Cindy**: las interfaces (panel de retroalimentación, pantalla gris, resumen…), si las hay.
- **Nosotros (Charlie + Claude)**: **pulir el manejo**, el **confort contra el mareo** y el **sistema de
  eventos** de entrenamiento y evaluación.
- **Plazo: ~1 semana** para el módulo 2.
- **Los sistemas se hacen modulares** para reutilizarlos en los módulos 3, 4 y 5 (la narrativa aplica la
  misma gramática —pista, conflicto, congelar, retroalimentación, transferencia— de M2 a M5).

### Fuentes y jerarquía

1. **Momento a Momento** (`Downloads/ridesafe_context_module2/Momento a Momento_diseño_Ridesafe.pdf`):
   manda si choca con lo demás (decisión de Charlie).
2. **Narrativa v2.5 M2–M4** (misma carpeta), §3 (gramática común) y §5 (módulo 2).
3. **Vídeo del recorrido de Daniel** (misma carpeta, 08-12) y su escena con las marcas.
4. One-pager v2.8 (contexto de moto y sedes; fuera de alcance salvo lo que se cita).

### Nombres

Charlie llama **T** al entrenamiento y **E** a la evaluación. Los documentos y las marcas de Daniel usan
**P** (práctica) y **T** (transferencia). En este documento y en la interfaz se usan los de Charlie; en
el código, los ids de las marcas de Daniel se leen tal cual.

| Charlie | Documento / marca de Daniel | Evento |
|---|---|---|
| T1 | P1 | Salida del garaje con vista parcial |
| T2 | P2 | Auto de frente que gira a la izquierda en una T sin semáforo |
| T3 | P3 | Cruce escolar elevado con adulto y menor tras un seto |
| E1 | T1 | Salida comercial: auto tras un muro que cruza el ciclocarril |
| E2 | T2 | Cebra a nivel junto al parque con adulto tras un quiosco |

## 2. La experiencia (decidido con Charlie)

> **Cambio, 09-12-2026 (Charlie, tras ver la demo):** ya no hay dos pasadas ni salto. Es **una sola pasada
> de corrido** por la calle, con los eventos en el orden en que están en la ciudad, como el vuelo de Daniel
> (`Downloads/ridesafe_context_module2/WhatsApp Video 2026-12-08 at 9.36.25 PM.mp4`): T1 (P1) → C1 → T2 (P2)
> → E1 (T1) → G → C3 → E2 (T2) → T3 (P3). Cada evento conserva su modo: los de práctica explican; los de
> evaluación solo dicen «Has tenido un accidente». Y **T1 se juzga al salir a la calle** (paso 2 del guion
> del GDD, «verificar el tráfico»): la regla de parar antes de la acera se quitó, no congela ni se registra.
> Lo que sigue en esta sección sobre pasadas y salto queda como historia.

**Dos pasadas, cada una un recorrido continuo.** Solo hay un salto: de la última T a la primera E.

- **Pasada 1 · Entrenamiento (T1 → T2 → T3).** Empieza en el garaje (`Salto_1_Inicio_P1`) y recorre
  toda la ruta. En las zonas de E1 y E2 no ocurre nada guionizado (solo tráfico de ambiente).
  - Si el alumno **comete un error material** (no para antes de la acera, entra con el auto girando,
    no cede al peatón…) o **va a chocar**: la escena **se congela antes del contacto**, la pantalla se
    pone **gris** y aparece la retroalimentación: **qué hizo**, **qué debía hacer** y **por qué** (voz +
    subtítulo). Luego vuelve al **checkpoint anterior a la primera pista** de ese evento y lo repite, sin
    ayudas, hasta hacerlo bien. Es lo que pide la narrativa v2.5 (retroalimentación inmediata y reintento
    autónomo desde antes de la pista).
  - Si lo hace bien: una confirmación breve de lo que hizo bien (la narrativa lo permite: «nunca inventa
    un error») y sigue.
- **Salto** a `Salto_2_AntesDeT1`.
- **Pasada 2 · Evaluación (E1 → E2).** Sin ayudas, sin flechas en la decisión, sin explicaciones.
  - Si hay **atropello o choque inminente**: se congela antes del contacto, pantalla gris con
    **«Has tenido un accidente»** (nada más) y vuelve al checkpoint anterior. El fallo queda registrado.
  - Los errores que no son accidente (p. ej. no ceder con margen) **no se muestran**; solo se registran.
  - Al terminar E2: **resumen de evaluación** por evento y por conducta crítica (M2-C1…C4), en el estilo
    del cierre del módulo 1, sin humillar.

**Nunca hay choque real**, tampoco con el tráfico o los peatones de ambiente.

### Reglas que vienen de los documentos (no negociables)

- Al arrancar solo se dice «llega al destino y maneja los conflictos con seguridad».
- **Sin velocímetro continuo, sin puntos, sin flechas de «mira aquí»** en ninguna pasada. (Hoy la bici de
  Cindy muestra un número de velocidad sobre el manubrio: se oculta en el módulo 2.)
- Flechas de ruta: discretas, solo en bifurcaciones; **se ocultan antes de la primera pista** de cada
  evento y vuelven al despejar. Si el alumno se desvía, «Volver a la ruta» en una parada segura.
- Todo se dispara **por posición y estado del alumno**, nunca por reloj.
- La telemetría empieza **antes** de que aparezca la primera pista.
- Las manos no sueltan el manubrio: toda confirmación es un control montado (p. ej. mantener los dos
  frenos), como en el montaje de Cindy.
- La dirección de la cabeza es un **indicador indirecto**: no basta sola para dar por adquirida la
  información; se combina con la conducta (bajar velocidad, frenar, esperar).
- Los peatones nunca frenan en seco, retroceden ni esquivan por culpa del alumno: si el alumno los
  obligaría, eso es el error (M2-C4).

## 3. Los cinco eventos

Cada evento tiene fases: **aproximación → primera pista → conflicto → despeje → continuación**. Las
marcas de Daniel (`Tramo_A` en el origen, eje +z; `Tramo_B` en z=560 girado 90°) dan los puntos.

| Evento | Marcas de Daniel | Actores guionizados | Qué debe hacer | Errores que corrige (entrenamiento) / registra (evaluación) |
|---|---|---|---|---|
| **T1** garaje | `P1_Inicio_SalidaGaraje`, `P1_Espera_AntesDeLaAcera`, `P1_Espera_PuntoObservacion`, `P1_Actor_TraficoPorIzquierda` | Autos por la izquierda con un **hueco natural**; peatón en la acera (opcional, ver §8) | Parar antes de la acera, mirar ambos lados de la acera, avanzar al punto de observación sin invadir el carril, mirar a la izquierda, esperar hueco, girar a la **derecha al carril más cercano** sin cruzar la línea central | No paró antes de la acera · no miró la acera · rueda en el carril al esperar · no miró a la izquierda · entró sin hueco (choque inminente) · cruzó la línea central |
| **T2** giro en la T | `P2_Espera_AntesDeLaT`, `P2_Conflicto_GiroIzquierda_T`, `P2_Actor_AutoDeFrente`, `P2_T_SinSemaforo` | Auto de frente que gira a la izquierda hacia el ramal derecho; las **ruedas y la desaceleración** son la pista; direccional solo de apoyo; posible segundo auto | Leer el giro, frenar progresivo, esperar **antes de la envolvente** del auto, tras pasar la cola volver a mirar (otro auto, peatones) y seguir recto **en el mismo ciclocarril** | No bajó velocidad tras la pista · entró en la envolvente (choque inminente) · salió del ciclocarril / esquivó · arrancó sin volver a mirar |
| **T3** cruce escolar | `P3_Espera_AntesDeLaMeseta`, `P3_Conflicto_CruceEscolarElevado`, `P3_Actor_AdultoYMenorTrasSeto`, `P3_CruceElevado` | Adulto y menor medio ocultos por el seto; una parte del cuerpo o el movimiento visible antes de agotar el margen | Bajar velocidad antes de la meseta, mirar ambos accesos, **parar antes de la cebra** si van a cruzar, volver a mirar y seguir a ritmo controlado (pasar la cebra no autoriza a acelerar) | Velocidad alta en zona escolar · no paró y obligó al peatón (M2-C4) · choque inminente · aceleró tras la cebra |
| **E1** salida comercial | `T1_Espera_AntesDelAcceso`, `T1_Conflicto_SalidaComercial`, `T1_Actor_AutoTrasElMuro`, `T1_Muro_Acceso` | Compacto tras el muro: asoma frente/rueda, cruza andén y ciclocarril y gira a su derecha al carril motor | Leer la oclusión, adaptar velocidad, esperar antes del acceso si avanza, sin desviarse al tráfico motor; tras la cola, volver a mirar el acceso y seguir | M2-C1 margen · M2-C2 adquisición · M2-C3 predicción y entrada |
| **E2** cebra del parque | `T2_Espera_AntesDeLaCebra`, `T2_Conflicto_CebraParque`, `T2_Actor_AdultoTrasQuiosco`, `T2_CruceParque` | Adulto que aparece por el borde del quiosco (lado del parque, por la derecha) y cruza | Leer la oclusión, bajar velocidad, ceder antes de la cebra, reanudar tras despejar y volver a mirar | M2-C4 protección peatón + adquisición y margen |

Las demás marcas (`C1` STOP, `G` PARE en todas las vías con giro a la derecha, `C3` semáforo) son
**puntos de la ruta**, no eventos: el alumno debe respetarlos, pero en esta entrega no se califican (ver §6).

Las distancias, ventanas y umbrales son **valores iniciales de prototipo** (lo dicen ambos documentos):
se calibran en el visor y por vehículo, y se guardan en datos, no en código.

## 4. Enfoques considerados

| Enfoque | Qué es | A favor | En contra |
|---|---|---|---|
| **A · Sistema de eventos configurable (elegido)** | Cada evento es un asset de datos (marcas, actores, reglas, textos, calibración por vehículo) que ejecuta un director común; modos entrenamiento/evaluación como estrategias | Los 5 eventos comparten congelar, checkpoints, reglas y retroalimentación; la moto entra con un perfil; la narrativa aplica la misma gramática a M3 y M4; todo probable por partes | Más trabajo al principio |
| B · Un script por evento | Lógica a mano en cada evento | Lo más rápido para 5 eventos | Duplica congelar/checkpoint/feedback; M3 y M4 se rehacen |
| C · Usar el tráfico de ambiente como actores | Forzar giros con carriles dedicados y usar los eventos de choque del paquete | Reutiliza mucho | Los autos no llegan a la pista en el momento justo; los eventos del paquete avisan **después** del contacto y hay que congelar **antes** |

Charlie no objetó A y delegó el cómo; se va con A.

## 5. Arquitectura (enfoque A)

Principios: SOLID, núcleo en C# puro sin escena (probable en EditMode), datos en ScriptableObjects,
nada de coordenadas escritas en código, cero asignaciones por cuadro en el bucle de juego, todo texto
por I2 (EN/ES).

### 5.1 Ensamblados (reutilizables de M2 a M5)

Lo común **no lleva «Module02» en el nombre**: los módulos 3–5 lo usan tal cual y solo aportan datos.

- `RideSafe.Riding` — manejo y confort: `IRideVehicle`, perfiles de vehículo, el controlador pulido y
  las piezas de confort (§5.4). Sin referencias a ningún módulo.
- `RideSafe.Encounters` — el sistema de eventos: datos, director, modos de pasada, checkpoints, actores
  guionizados, telemetría, reglas, guardián anti-choque, congelar, y los **contratos de presentación**
  que implementa la interfaz de Cindy. Referencia `RideSafe.Riding` y el paquete de tráfico
  (`CachacosInteractive.Traffic.Core`, `.Vehicles`, `.Pedestrians`).
- `RideSafe.Encounters.Editor` — paso de generación de la escena y validador de marcas.
- `RideSafe.Module02` (ya existe) — solo lo propio del módulo 2: los assets de los cinco eventos, sus
  reglas específicas si alguna no es genérica, y el montaje en `M02_Core`.
- Pruebas: `RideSafe.Riding.Tests`, `RideSafe.Encounters.Tests` (EditMode, núcleo en C# puro) y un
  PlayMode de humo por evento.
- I2 no tiene asmdef: los textos se piden por **clave** (string) a través del contrato de presentación;
  el puente con I2 vive del lado de la interfaz, en `Assembly-CSharp`.

### 5.2 Piezas

- **`IRideVehicle`** — lo único que los eventos saben del vehículo: velocidad, pose, entradas de freno y
  acelerador, `Freeze()/Resume()`, `PlaceAt(Pose)`. **Adaptador** `RideRigVehicle` sobre `RideRigSpike` de
  Cindy (ya tiene `Speed`, `Input`, `MoveTo`). La moto será otro perfil del mismo adaptador.
- **Perfiles de vehículo** — el modelo (los de la inspección del módulo 1: `ebike.fbx`, `E_Scooter.fbx`),
  el `RideModeSO` (aceleración, giro, frenada) y la calibración de umbrales por evento. El vehículo
  elegido llega de la sesión; mientras no exista el paso M1→M2, un selector de depuración.
- **`EncounterDefinitionSO`** — id, pasada (entrenamiento/evaluación), nombres de las marcas, actores,
  lista de reglas, claves de I2 de cada error y del acierto, calibración por vehículo.
- **`RunDefinitionSO`** — orden de eventos de cada pasada, salto entre pasadas, checkpoints.
- **`EncounterAnchors`** — resuelve las marcas de Daniel por nombre en la escena de la ciudad. Un
  **validador del Editor** lista las que faltan o se movieron (la ciudad seguirá cambiando).
- **`RunDirector`** — máquina de estados de la pasada y de cada evento (inactivo → aproximación → pista →
  conflicto → despeje → hecho), checkpoints (reutiliza `CheckpointTracker` de Cindy), reaparición antes
  de la pista, salto entre pasadas, registro de resultados.
- **Modo de pasada** (estrategia): `TrainingMode` (explica y repite) y `EvaluationMode` (calla, «Has
  tenido un accidente», registra). El director no sabe en qué modo está; solo pregunta a la estrategia.
- **Actores guionizados** (`IEncounterActor`: preparar, disparar, congelar, reiniciar):
  - `ScriptedCar` — sigue su propia trayectoria con perfil de velocidad, gira con las **ruedas
    visibles**, direccional; se dispara por posición/tiempo-a-llegada del alumno para que la pista salga
    siempre en el mismo margen; los autos de ambiente lo ven como obstáculo.
  - `ScriptedPedestrian` — camina una trayectoria con su ritmo, reutiliza los prefabs y animadores de
    peatones de Cindy; nunca reacciona al alumno.
  - Durante un evento, el tráfico de ambiente se aparta de la zona para no ensuciar la pista.
- **Telemetría** — muestreo fijo (~20 Hz, búfer circular) de velocidad, frenos, posición, orientación
  de la cabeza, distancia al conflicto y tiempo a colisión; empieza antes de la pista.
- **Reglas** (`IRule`, puras y probables): parar antes de una línea, velocidad máxima en zona, bajar
  velocidad tras la pista, mirar hacia una zona en una ventana (combinada con la conducta), no entrar en
  la envolvente del actor, esperar hasta despeje y volver a mirar, no salir del carril. Cada regla
  produce un veredicto con **categoría de error** (información, predicción, margen/acción, protección
  del peatón) y la **conducta crítica** que toca (M2-C1…C4). La primera regla rota más temprana es la
  que se explica.
- **Guardián anti-choque** — predice el contacto (tiempo a colisión contra actores guionizados **y** de
  ambiente vía `TrafficObserver`) y congela **antes**. Sustituye al `PedestrianHitter` de Cindy en el
  módulo 2 (que hoy tumba peatones).
- **Congelar** — `Time.timeScale = 0` (el tráfico de Cindy y la bici usan tiempo escalado; la cabeza y
  la interfaz siguen con tiempo sin escalar) + **pantalla gris**. Cómo hacer el gris en Quest (volumen
  de posprocesado activo solo mientras está congelado, o una capa delante de la cámara) se decide midiendo
  FPS en el visor.
- **Presentación = contrato, no interfaz.** Las interfaces las hace Cindy. Nosotros definimos
  `IEncounterPresenter` (mostrar retroalimentación de entrenamiento con claves de I2 de «qué hiciste /
  qué debías hacer / por qué» + clip de voz; mostrar «Has tenido un accidente»; mostrar el resumen de
  evaluación; avisar cuando el alumno confirma con el control montado) y el **gris** como efecto de
  congelado (es parte del confort, ver §5.4). Para poder probar mientras Cindy hace la suya, un
  presentador **provisional mínimo** (texto plano en el mundo), que se tira cuando llegue el de ella.
  Las voces son las **mismas del módulo 1** (Daniela ES, Alice EN).
- **Guía de ruta** — flechas discretas en bifurcaciones (`RouteArrowTint` de Cindy existe pero no está
  en la escena), ocultas desde antes de la pista hasta el despeje; «Volver a la ruta».
- **Resultados** — registro separado de entrenamiento (cada intento) y evaluación; resumen final de
  evaluación; guardado local en JSON para el facilitador.

### 5.3 Escena

`M02_Core` se **genera por código** (`M02CoreBuild.CreateScene`, de Cindy): lo hecho a mano se pierde.
Nuestro montaje se añade con **su propio paso de generación** (nada de editar la escena a mano) y se
acuerda con Cindy cómo encadenarlo. La ciudad pasa a ser `prueba modulo 2 ciudad 1.unity` de Daniel
(hoy `M02_Core` carga `CITY PARTE 1`).

### 5.4 Manejo y confort (nuestro, reutilizable)

Hoy el manejo es el prototipo de Cindy (`RideRigSpike`): cinemático, frena con `max(delantero,
trasero) × 4 m/s²`, rueda libre 0,5 m/s², giro por tasa fija, se pega al suelo por rayo, y ya tiene modos
Normal/Confort (`RideModeSO`) y una viñeta (`RideVignette`). Se pule y se saca a `RideSafe.Riding`:

- **Manejo creíble por vehículo** (perfil de datos por e-bike, patineta y, luego, moto): aceleración y
  asistencia, **frenada combinada** (los dos frenos suman; el trasero solo frena menos; distancias de
  frenado plausibles por vehículo, porque los eventos miden el margen de parada), giro que depende de la
  velocidad (más ágil despacio, más estable rápido), rueda libre, velocidad máxima por modo.
- **Confort contra el mareo** (lo que más pesa en VR):
  - aceleraciones y frenadas **suavizadas** (sin tirones), límite de aceleración lateral en giros;
  - **viñeta dinámica** que se cierra con la aceleración y el giro, no con la velocidad constante;
  - **marco de referencia fijo**: manubrio y vehículo siempre visibles y estables delante del alumno;
  - **horizonte estable**: sin balanceo de cámara ni cabeceo; el vehículo puede inclinarse, la cámara no;
  - **cambios de altura suaves** (bordillos, la meseta del cruce escolar de T3): filtrar el rayo al suelo
    para que no haya saltos verticales;
  - **congelar y reaparecer sin brusquedad**: fundido a gris al congelar (no corte), y fundido breve
    (parpadeo) al volver al checkpoint, nunca un teletransporte a la vista;
  - **mantener 72 FPS** en Quest 2: el congelado y los actores no pueden bajarlo;
  - recentrar y modo sentado/de pie se respetan del montaje de Cindy.
- **Ajustes de confort como datos** (`RideModeSO` ampliado), para que cada módulo y cada alumno elija.

Estos sistemas los usan igual el entrenamiento, la evaluación y los módulos 3–5 (M3 es superficie y
frenada: lo agradecerá el manejo creíble).

## 6. Fuera de alcance (no-objetivos)

- La **moto** (llega después; el diseño la admite con un perfil).
- El paquete **Bogotá** (solo Florida).
- Calificar los puntos de ruta `C1`, `G`, `C3` (STOP, PARE en todas las vías, semáforo) y las reglas
  jurisdiccionales con su remediación web: los documentos las separan del resultado universal.
- La **repetición en vídeo/línea de tiempo** («replay») con anotaciones: la retroalimentación será
  congelado + texto + voz. Si Esteban la exige, es un bloque aparte.
- Segundo intento de evaluación con variante nueva (narrativa §5.11): se registra el fallo y se sigue.
- El paso M1 → M2 dentro de una misma sesión.
- El arte pendiente de Daniel (iluminación, señales, semáforos, decals, postes, tiendita).

**Anti-objetivos** (fallaría aunque funcione): cualquier choque visible; cualquier ayuda o
explicación durante la evaluación; flechas o velocímetro que delaten la respuesta; actores que aparecen
demasiado tarde para reaccionar; peatones que esquivan.

## 7. Plan de trabajo y estimados (1 semana)

Plazo de Charlie: ~1 semana. Ritmo de Charlie + Claude (Claude escribe el código y las pruebas; lo que
manda el tiempo son los ciclos de Unity —compilar, cargar la ciudad ~2 min por prueba— y el visor). Las
interfaces finales son de Cindy y el nivel de Daniel, así que salen de nuestra cuenta.

| Día | Bloque | Contenido | Hecho cuando |
|---|---|---|---|
| **1** | Base + manejo | `M02_Core` carga la ciudad de Daniel y arranca en `Salto_1`. `RideSafe.Riding`: `IRideVehicle`, perfiles e-bike/patineta, frenada combinada, giro según velocidad, suelo suavizado. Velocímetro oculto; `PedestrianHitter` fuera. Tráfico de ambiente solo en el eje de la ruta (los tramos de Daniel son rectas: cada carril es una línea) | Se recorre la ruta entera con las dos máquinas sin saltos de altura |
| **2** | Núcleo de eventos | Datos (`EncounterDefinitionSO`, `RunDefinitionSO`), `RunDirector` con checkpoints y salto entre pasadas, modos entrenamiento/evaluación, auto y peatón guionizados, guardián anti-choque, congelar con fundido a gris, reaparición con parpadeo, `IEncounterPresenter` + presentador provisional | Pruebas EditMode del núcleo en verde; un auto guionizado se congela antes de tocar la bici |
| **3** | Entrenamiento | T1, T2 y T3 con sus reglas, retroalimentación (textos provisionales) y reintento | Se completa la pasada de entrenamiento; cada error conocido congela y explica |
| **4** | Evaluación + confort | E1 y E2, «Has tenido un accidente», resultados M2-C1…C4 y resumen (vía contrato). Viñeta dinámica, aceleraciones suavizadas | Las dos pasadas seguidas de punta a punta en PC |
| **5** | Voz + visor | Textos I2 EN/ES y voces (Daniela/Alice, sin esperar a Esteban); prueba en Quest 2, FPS, ajuste de confort y de umbrales por vehículo; bitácora | Recorrido completo en el visor sin mareo reportado y a ≥72 FPS en los eventos (o la causa medida) |

**Pruebas que sí se hacen**: EditMode del núcleo (reglas, tiempo a colisión, máquina de estados, modos,
frenada y giro del manejo) y un PlayMode de humo por evento (rama correcta y rama que congela).

**Se aplaza** (no cabe en la semana; cada uno es un bloque pequeño después):
el guion `.docx` para Esteban · «Volver a la ruta» y la ocultación fina de flechas · la adquisición fina
por cabeza (queda una comprobación simple combinada con la conducta) · el registro JSON del facilitador ·
calibración fina de umbrales en piloto · retrazar el tráfico de ambiente en toda la ciudad · las
interfaces finales (Cindy).

**Para M3–M5**: los nuevos eventos son assets nuevos y, si hace falta, reglas nuevas que implementan
`IRule`; el manejo, el confort, el director, los modos y el congelado no se tocan.

**Referencia**: la versión completa a ritmo sin Claude se estimó en 33 jornadas (≈6,5 semanas).

## 8. Dependencias y riesgos

- **Cindy**: hace las interfaces sobre `IEncounterPresenter` (hay que pasarle el contrato el día 2).
  Coordinar con ella cómo se encadena nuestro paso de generación con `M02CoreBuild`; el manejo pasa a
  `RideSafe.Riding` y es nuestro, así que hay que avisarle antes de mover `RideRigSpike`.
- **Daniel**: los semáforos que va a poner **no** deben ir en la T de T2 ni en la cebra de E2. La
  «tiendita», si es el quiosco de E2, decide cuándo se ve al adulto. La iluminación pide rehornear la
  escena. Los **NPC niños** para T3 los entrega Daniel durante la semana (Charlie, 09-12); hasta que
  lleguen, T3 va con el adulto y el niño entra como un actor más del asset de T3, sin tocar código.
  (El simulador es siempre para alumnos adultos: el menor es solo un actor.)
- **Cambios de la ciudad a mitad de semana**: los eventos leen las marcas por nombre y el validador avisa
  de las que falten; si Daniel renombra o borra marcas, se rompe el evento correspondiente.
- **Rendimiento**: Quest 2 va hoy a 65 FPS de media (objetivo 72) con la ciudad anterior; la nueva es más
  grande. El gris y los actores guionizados no deben bajarlo.
- **Duración**: el recorrido de entrenamiento es de ~1 km; la narrativa pide 3–3,5 min para el módulo.
  Si queda largo, se decide con Esteban (no se recorta el tiempo de exposición de las pistas).
- **Umbrales**: son de prototipo; la calibración fina es en piloto.
- **Peatón en la acera en T1**: el minuto a minuto pide ceder a quien cruce el acceso; ¿se pone un peatón
  en T1 o basta con comprobar que el alumno mira? Se deja un peatón opcional en los datos.

## 9. Decisiones tomadas tras la revisión del constructor (llamadas de Claude, revisables)

1. **Cuándo se congela en entrenamiento.** Dos momentos:
   - **En cuanto el error es irreversible**: choque inminente, cruzar la línea de espera sin parar,
     entrar en la envolvente del auto, obligar al peatón. Las reglas que lo detectan se evalúan cuadro a
     cuadro.
   - **Al despejar el evento** para los errores que solo se ven tarde: arrancar sin volver a mirar,
     acelerar tras la cebra, salir del ciclocarril. Esas reglas dan su veredicto en el punto de despeje.
   - Si hay varios, se explica el **más temprano**.
   - **La cabeza sola nunca congela**: «no miró» solo se explica junto a un error de conducta; si la
     conducta fue segura, va como nota de mejora en la confirmación.
2. **Evaluación tras «Has tenido un accidente».** Vuelve al checkpoint y se repite el evento (lo dijo
   Charlie). El **primer intento es el que califica**; el evento queda como fallado y la repetición se
   guarda aparte, sin calificar (la narrativa: la transferencia es la respuesta independiente).
3. **Checkpoints.** Uno por evento, **antes de su primera pista**. Se usan las marcas de Daniel donde
   existen (`Salto_1` para T1, `Salto_2` para E1, `Salto_4_AntesZonaEscolar` para T3); para T2 y E2 se
   define en los datos una distancia antes del punto de espera, y se le pide a Daniel una marca
   `Checkpoint_*` para cada uno. `Salto_3_TrasElGiro` queda como checkpoint de ruta tras el giro `G`.
4. **Calificación de la evaluación.** La define la narrativa §5.11: cada conducta crítica M2-C1…C4 es
   **aprobada / no demostrada** por evento; el módulo se aprueba si no hay fallo crítico y se demostraron
   todas las conductas asignadas (E1: C1-C3, E2: C4 + adquisición y margen). Sin puntaje numérico, como
   el módulo 1. Los umbrales son de prototipo.
5. **Primer intento del entrenamiento.** Tampoco lleva ayudas (la narrativa: línea base sin guía). El
   reintento es igual que el primero; no hay que construir ningún «modo con ayuda».
6. **Menor de T3.** Daniel lo entrega esta semana; hasta entonces T3 va solo con el adulto (un adulto
   escalado se vería mal).
7. **Textos y voces.** Los proponemos nosotros y se generan sin esperar aprobación; si Esteban pide
   cambios, avisa a Charlie (Charlie, 09-12). **Las voces son las mismas del módulo 1 y no cambian**:
   español con Daniela (`M1ItemAudioBatch.VoiceDaniela`) e inglés con Alice (`VoiceAlice`); el lote del
   módulo 2 reutiliza esas constantes y el mismo generador, sin voces nuevas. La voz dice qué hizo y qué debía hacer **después** del
   veredicto, nunca durante la decisión (regla del módulo 1: lo que enseña va después).
8. **`M02CoreBuild`.** Lo tocamos nosotros (apuntar a la ciudad nueva y encadenar nuestro paso), con
   aviso a Cindy antes de subirlo.

## 10. Lo que queda al constructor

Nombres de clases y ficheros, la técnica exacta del gris (medida en el visor), la forma de las
trayectorias de los actores, el formato del JSON de resultados, los valores iniciales de los umbrales
(desde los documentos y ajustados en visor), y cómo se reparte el trabajo en tareas.
