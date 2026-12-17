# Plan — Módulo 2 contra el minuto a minuto del 14-12-2026

Fuentes:
- `Downloads/Ridesafe - Semana 14 Dic/Momento a Momento_diseño_Ridesafe.pdf`. Las págs. 96–111 son la «Revisión final del video del 14 de diciembre» del M2 (Florida). Las págs. 15–30 son el guion aprobado de T1 y T2, y las págs. 1–14, la revisión anterior (23-11).
- El vídeo `WhatsApp Video 2026-12-14 at 10.46.20 AM.mp4` dura 4:07,6 y no tiene voz. Es el vuelo de cámara de Daniel por la escena `Modulo 2 prueba.unity`, con las esferas de colores: azul = práctica, naranja = evaluación, rojo = parada, magenta = inicio de actor y verde = salto.
- Las marcas se midieron en batch con `M02CityProbe.Run` (`RIDESAFE_CITY`), en la escena vieja y en la nueva, el 15-12.

Nombres: el documento dice P1–P3 (práctica) y T1–T2 (evaluación). En nuestro código son T1–T3 (entrenamiento) y E1–E2 (evaluación). Abajo va siempre primero el nombre del documento.

## Lo que encontramos

1. **Hoy la ruta no carga.** Daniel renombró `prueba modulo 2 ciudad 1.unity` a `Modulo 2 prueba.unity` (10484c21, 12-12). Los afectados:
   - `M02CityProbe.CityPath`, y con él `M02RouteBuild`;
   - el `_scenePath` guardado en `M02_Ruta.unity`.

   Los dos siguen apuntando al nombre viejo.
2. **Las marcas no se movieron.** Las 30 marcas de eventos, esperas, saltos, C1, G y C3 tienen las mismas coordenadas en las dos escenas. El orden en la calle también es el mismo, y coincide con nuestra pasada única: P1 → C1 → P2 → T1 → G → C3 → T2 → P3 → fin.
3. **Lo nuevo de la escena de Daniel:**
   - La salida es `House04` con el exterior del garaje del M1 (`barrio_exterior`, `P1_Jardin_Casa_Inicio`). La casa está en (22,4; 22,5) y el acceso sigue en z = 30.
   - Hay flechas guía con un shader animado (`FLECHAS GUIA DE RUTA`, `arrow suelo`), áreas de oclusión horneadas y APV.
   - Está el paradero de bus `A4_Paradero_Bus` y semáforos con nombre por brazo en C3: `SemaforoVehicular_Ruta_Aprox/Contraria`, `_Avenida_Izq/Der` y 4 peatonales.
   - Colliders: de 3.869 bajan a 123. Nuestra bici rueda sobre su propio plano, pero hay que comprobarlo.
   - No hay modelo de niño (solo hay señales W15) ni bus.
4. **El vuelo de cámara no es la ruta del alumno.** Entre 0:15 y 1:03 la cámara da una vuelta por el barrio y vuelve a pasar por la calle del garaje: a 0:52 se ve la esfera magenta de P1 (`P1_Actor_TraficoPorIzquierda`) y los autos estacionados de P1 (z 24 y 36). El alumno va del garaje a C1 directo (178 m). Los tiempos del documento sirven para ubicar cada comentario, no para cronometrar.

## Decidido con Charlie (15-12, lo que pide Esteban)

Este apartado sustituye la pasada única del 09-12.

- **Dos recorridos distintos.**
  1. **Práctica: P1 → P2 → P3 seguidas**, con **todas las ayudas y la retroalimentación**: congelado, qué hiciste, qué debías hacer, reintento y confirmación al acertar.
  2. **Evaluación: T1 → T2, de forma natural.** Sin ayudas ni retroalimentación durante el recorrido. Lo que se mide es si el alumno sabe de qué estar pendiente. **Solo al final** se dice si aprobó o no.
- **Recorridos distintos (propuesta del 15-12, por confirmar con Esteban), con los saltos que Daniel ya marcó.** Así el alumno no ve en la práctica el muro ni el quiosco de la evaluación:
  - **Práctica:** garaje (`Salto_1`) → P1 → C1 STOP → P2 → *fundido* → `Salto_4_AntesZonaEscolar` (x 383,6) → P3 → cierre de la práctica.
  - **Evaluación:** *fundido* → `Salto_2_AntesDeT1` (z 442) → T1 → G (STOP en todas las vías y giro a la derecha) → C3 semáforo → T2 → fin antes de `Salto_4`. `Salto_3_TrasElGiro` (x 40) sirve de punto de control a mitad de camino.
  - Se descarta ir de corrido por la misma calle: P3 está al final, detrás de T1 y T2, y la práctica pasaría por los dos sitios de la evaluación.
- **La retroalimentación, más corta**, tanto el panel como la locución. Las voces se regeneran con las mismas (Daniela ES y Alice EN).
- **Cierre con insignias:** una por cada cosa bien hecha, en gris si falta, al estilo de las tarjetas de EPP y del vehículo del M1. **Las arma Cindy** (interfaz). Nosotros le pasamos qué se logró y qué no.
- **Vídeos (15-12):**
  - **Práctica.** Si el alumno falla o tiene un accidente en P1, P2 o P3, se le muestra **el vídeo de ese error**: tres vídeos, uno por evento. Todavía los están haciendo. Mientras tanto se deja el hueco con el aviso «vídeo pendiente», como con los EPP del M1 (`VideoClip` vacío → `VideoPlaceholder`), y se conectan cuando lleguen.
  - **Evaluación**, mismo orden que en el M1: **insignias conseguidas → un solo vídeo de T1 y T2 → «¡Felicitaciones, aprobaste!» o «No aprobaste»**.
- **Error o choque en P1–P3 (15-12), en este orden:** la retroalimentación **solo con «qué hiciste»** en el texto (Esteban: «qué debías hacer» y «por qué» van en el vídeo). La **voz es genérica, una sola para P1–P3** (Charlie, 15-12): ES «Este intento no salió bien. Lee lo que pasó y mira el video para ver cómo hacerlo antes de intentarlo de nuevo.» / EN «That attempt didn't go well. Read what happened and watch the video to see how to do it before you try again.» → **el vídeo de cómo se hace o de en qué falló** (hueco con «vídeo pendiente» hasta que llegue) → vuelta al punto de control antes del evento para repetirlo.
- **Choque en T1 o T2 (15-12):** solo se dice **«Has chocado»**, sin explicar nada, y vuelve al punto de control antes de ese evento para repetirlo. El primer intento queda registrado. Hoy hace lo mismo pero dice «Has tenido un accidente»: hay que cambiar el texto y la voz.
- **Tres insignias (15-12).** Cada una junta una situación de la práctica con la que se le parece en la evaluación: **una bien = media insignia, las dos = llena, ninguna = gris**. «Bien» es acertar al primer intento, como ya cuenta `ModuleClose`, porque en la práctica se repite hasta acertar. Emparejamiento propuesto, **por confirmar con Esteban**:

  | Insignia | Práctica | Evaluación | Conducta (GDD) |
  |---|---|---|---|
  | Mirar antes de cruzar una salida | P1 (salida del garaje) | T1 (salida comercial tras el muro) | M2-C1 margen, C2 ver lo oculto |
  | Prever al auto que gira | P2 (el auto de frente gira y cruza el carril) | T1 (el auto cruza el carril y gira) | M2-C3 predicción |
  | Ceder al peatón | P3 (adulto y menor en el cruce escolar) | T2 (peatón tras el quiosco) | M2-C4 |

  T1 cuenta para dos insignias, igual que hoy demuestra C1, C2 y C3. Aprobar o no lo deciden T1 y T2, como ahora.

## Lo que dicen el GDD v2.5 (§7.2) y la narrativa v2.5 (§5), revisados el 15-12

Están en `Downloads/ridesafe_context_module2`. El minuto a minuto de esa carpeta está desactualizado y no se usa.

- **Orden aprobado:** primero P1–P3 (práctica inicial) y después T1–T2, que son la evaluación «changed transfer», en otro contexto. Coincide con lo que pide Esteban. Ninguno de los dos documentos dice por qué calles va cada recorrido; los saltos son decisión nuestra.
- **Fallo en la práctica:** retroalimentación inmediata, antes del siguiente evento. Se repite la jugada del alumno marcando su primer error y se muestra la respuesta segura completa (eso es el vídeo). Después se reinicia **ese mismo evento antes de su primera pista**, sin ayudas, cuantas veces haga falta (narrativa §5.4, 5.5 y 5.9). Coincide con lo decidido. Al final de la práctica puede haber un resumen opcional.
- **P1 tiene que llevar las dos esperas:** parar antes del andén y mirar a los dos lados de la acera, cediendo a quien pase; después avanzar al punto de observación sin meter la rueda en el carril (GDD §7.2, P1). Esto resuelve la decisión 1: vuelve la parada antes del andén, que se quitó el 09-12.
- **P3 lleva adulto y niño** (GDD §7.2, P3).
- **Evaluación:** solo se da el destino, sin ayudas ni flechas en el evento. Aprobar depende únicamente de T1 y T2; la práctica no cuenta.
- **Conflicto con lo decidido para el choque en T1 y T2.** El GDD y la narrativa (§5.11) dicen: «tras un primer fallo de la evaluación, se repite y señala el error, se muestra la acción correcta y se presenta **una variante nueva**. Tras un segundo fallo crítico, se registra como no demostrado y se sigue. **No crear un bucle de reintentos ilimitado**». Volver al punto de control y repetir el mismo evento hasta pasarlo choca con eso. **Hay que confirmarlo con Esteban.**
- **Nunca se muestra el choque:** a lo sumo bocina, frenazo o el peatón que duda. Nuestro congelado antes del contacto cumple.
- **C3 y semáforos:** el STOP, el ceda o el semáforo son el envoltorio legal de P2, no un cuarto evento. El escenario común usa una T sin semáforo. C3 no tiene por qué calificarse; si tiene luces, que sean coherentes.
- **Insignias:** no aparecen en los documentos, son de Esteban. El emparejamiento propuesto coincide con el GDD: T1 es el «changed transfer» de P1 (cambia el papel del ciclista) y evalúa C1–C3, que incluye la predicción de P2. T2 es el cambio de P3 y evalúa C4.

## Minuto a minuto → marca → lo que tenemos → qué falta

Dueño: **nos** = nosotros (manejo, eventos, mover o girar lo que ya existe, ver la memoria «A Daniel solo lo nuevo»). **Daniel** = modelo o arte nuevo. **Charlie** = decisión.

| Min. del vídeo | Momento | Marcas (mundo) | Lo que tenemos hoy | Qué pide el documento | Tarea | Dueño |
|---|---|---|---|---|---|---|
| 0:00–0:10 | **P1** · antes de cruzar el andén | `P1_Inicio_SalidaGaraje` (13; 30), `P1_Espera_AntesDeLaAcera` (8,7; 30) | T1 sale del garaje. La acera no se juzga (Charlie, 09-12) | **Dos esperas.** La primera, dentro de la entrada y antes del andén, para mirar a los peatones. El andén sigue recto frente al garaje | **Decidir** si vuelve la parada antes de la acera (el `StopLine` ya existe en `EncounterDirector`) y si sale un peatón por el andén (en el GDD, opcional) | Charlie → nos |
| 0:10–0:15 | **P1** · entrada a la calle | `P1_Espera_PuntoObservacion` (5,3; 30), `P1_Actor_TraficoPorIzquierda` (2; −15) | Se congela si entra sin hueco, 1 m después del punto de observación. El auto llega por la izquierda | La bici espera justo antes del asfalto y ve venir el carro. Una flecha corta a la derecha aparece **solo cuando hay hueco**, y la caneca no debe tapar la vista | 1) Apagar las flechas de P1 hasta que pase el auto y encenderlas después. 2) Mover `P1_Trashbin (1)` (4,73; 25,58), que está justo a la izquierda del punto de observación, por donde llega el auto | nos |
| 0:39–1:03 | P1 · autos estacionados y sombra | `P1_Auto_Estacionado_Norte/Sur` | Los autos son de Daniel | Que desde la espera se vea venir el primer carro. Aclarar las sombras que tapan carros y marcas | Medir con una foto desde el punto de observación (`M02CityProbe.TopDown` y una toma a la altura de la bici). Si el auto estacionado sur tapa al que llega, moverlo | nos (sombra: Daniel) |
| 0:28 / 1:03 / 1:17 | Cruces residenciales y **C1** STOP | `C1_Espera_LineaPare_STOP` (2,2; 208,5) | C1 es un punto de la ruta y no se califica | STOP de frente a quien llega, raya antes de la cebra, cebras que terminan en rampas, la flecha sobre la calle | Arte. Girar o mover un STOP que ya existe es nuestro; poner señales o rampas nuevas es de Daniel | Daniel / nos |
| 1:30–1:44 | **P2** · el carro de frente gira y cruza el carril | `P2_Espera_AntesDeLaT` (4,7; 312,4), `P2_Conflicto_GiroIzquierda_T` (4,7; 320), `P2_Actor_AutoDeFrente` (−1,7; 365) | T2 está hecho: el auto de frente gira a su izquierda hacia el ramal derecho | Igual a lo nuestro. El usuario lo ve y espera dentro de su carril | Solo comprobarlo en la escena nueva: que el ramal derecho siga en z = 320 y que no haya obstáculos nuevos | nos |
| 1:58–2:05 | Paradero previo a T1 | `A4_Paradero_Bus` | Nada; nuestra ruta pasa de largo | Decidir dónde para el bus y dónde se cruza el carril bici; el exclusivo se pinta como tal | Que la bici no choque con nada en el tramo «BUS ONLY». Un bus con pasajeros sería un actor nuevo y no está en el GDD | Charlie (¿va o no?) |
| 2:05–2:15 | **T1** · salida comercial oculta | `T1_Espera_AntesDelAcceso` (4,7; 473,4), `T1_Conflicto_SalidaComercial` (4,7; 480), `T1_Actor_AutoTrasElMuro` (19; 478,2), muro (15,3; 476,1) | E1 está hecho: el compacto sale del muro, cruza el andén y el carril y gira a su derecha | Primero asoma por la esquina. Se pide **mover el buzón** si tapa la primera vista, y que haya tiempo para frenar | 1) Mover el buzón azul de la esquina del muro. 2) Medir desde la bici cuándo se ve el auto por primera vez y cuánto margen de frenado deja; ajustar la salida (`StartOffset`) | nos |
| 2:15–2:43 | Cruce tras T1 · **G** (STOP en todas las vías y giro a la derecha) | `G_Espera_LineaPare_TodasLasVias` (4,1; 547,4) | G es un punto de la ruta. El piloto gira | STOP de frente, raya, cebras, **quitar las flechas que se montan sobre la cebra**; 25 mph legible | Apagar (no borrar) las flechas que pisan cebras. El resto es arte | nos / Daniel |
| 2:24 | Salto 3 | `Salto_3_TrasElGiro` (40; 555,3) | Ya no saltamos: la pasada es una sola | — | Nada | — |
| 2:50–3:04 | **C3** · semáforo junto al parque | `C3_Espera_LineaPare_Semaforo` (197,4; 555,3) y los semáforos nombrados | Punto de la ruta, sin fases | Que se entienda **qué luz le corresponde a cada calle** | **Decidir** si C3 lleva ciclo de luces (rojo y luego verde) y si el alumno debe esperar. Sin ciclo, la pregunta del documento no tiene respuesta en el juego. Los objetos ya tienen nombre por brazo, así que bastaría con cambiarles el color | Charlie → nos |
| 3:04–3:23 | **T2** · peatón oculto junto al parque | `T2_Espera_AntesDeLaCebra` (296,3; 555,3), `T2_Conflicto_CebraParque` (300; 555,3), `T2_Actor_AdultoTrasQuiosco` (298,5; 545,6), quiosco (295,4; 548,4) | E2 está hecho: el adulto sale de detrás del quiosco y cruza | Un costado sólido del puesto entre el peatón y la bici; asoma primero parte del cuerpo, con tiempo para frenar | Medir la primera vista desde la bici (igual que en T1). Si el quiosco no tapa, girarlo o moverlo es nuestro; un costado nuevo es de Daniel | nos / Daniel |
| 3:30 | Salto 4 | `Salto_4_AntesZonaEscolar` (383,6; 555,3) | Ya no saltamos | — | Nada | — |
| 3:42–3:56 | **P3** · cruce escolar elevado | `P3_Espera_AntesDeLaMeseta` (473,9; 555,3), `P3_Conflicto_CruceEscolarElevado` (480; 555,3), `P3_Actor_AdultoYMenorTrasSeto` (476,5; 546,1) | T3 está hecho, **solo con el adulto**. El código asume que «el menor llega con los NPC niños de Daniel» y en la escena **no hay ningún niño** | **Adulto y menor** que cruzan; recortar el seto para que se vean a tiempo; meseta con la cebra encima | 1) Agregar el menor como segundo actor pegado al adulto. Si hay un personaje infantil en el proyecto, es nuestro; si no, Daniel tiene que modelarlo. 2) Medir la primera vista y recortar o mover el seto | nos / Daniel |
| 3:56–4:07 | Salida escolar y cierre | `Fin_Recorrido_M2` (700; 555,3) | `ModuleClose` cierra cuando T3 pasa | Cerrar **después de que la bici despeje el paso** | Comprobar que el resumen no salga con la bici sobre la cebra; si sale, cerrar al pasar la marca de conflicto + N m | nos |

## Transversal

- **Flechas guía.** Las reglas del GDD (en nuestra especificación, §2) y el documento coinciden: se ocultan antes de la primera pista de cada evento y vuelven al despejar. Hoy son de Daniel y siempre están encendidas. Tarea: un componente que apague por zona los renderers de `FLECHAS GUIA DE RUTA` y `arrow suelo`, controlado por las fases de cada `EncounterDirector`. También se apagan las que pisan cebras. **nos.**
- **Esferas y leyenda.** `RouteMarks.HideDebugMarks` solo apaga las esferas que tienen etiqueta `_Texto`. Hay que comprobar en una captura de PlayMode que la `Leyenda` y el grupo `PUNTOS DE INTERACCIÓN M2` no se vean. **nos.**
- **Escena nueva y luz.** Hay que comprobar con capturas de PlayMode:
  - que la oclusión y las APV de `Modulo 2 prueba` funcionen al cargarla aditiva desde `M02_Ruta`;
  - que la bici no flote ni se hunda en el jardín de `House04`.

  Lo vimos: con la escena del M1 el horneado es por escena (memoria «El horneado es por escena»). **nos.**

## Montado el 15-12 (nuestro lado; lo de Daniel se reemplaza cuando termine)

| Qué | Dónde |
|---|---|
| Ruta sobre `Modulo 2 prueba.unity` | `M02CityProbe.CityPath`; `M02RouteBuild.CreateScene` regenera `M02_Ruta` |
| Dos recorridos con fundido: P2 → salto 4; P3 → aviso «Ahora, la evaluación» → salto 2 | `RouteJumps` |
| Fallo en práctica: tarjeta solo con «qué hiciste» + voz genérica → vídeo del evento → checkpoint | `EncounterDirector`, `FreezeOverlay.ShowVideo` (el panel de vídeo del M1) |
| Vídeos: se conectan solos si están en `Assets/_Project/Module02/Art/Videos/` con el nombre `M2_P1.mp4`, `M2_P2.mp4`, `M2_P3.mp4` y `M2_Evaluacion.mp4` (y se vuelve a generar la escena). Sin ellos, el aviso «Video provisional» del M1 | `M02RouteBuild.VideoFolder` |
| Choque en la evaluación: solo «Has chocado» → checkpoint | `EncounterDirector._accidentMessage`, voz `Crashed` |
| P1 con las dos esperas: vuelve la parada antes del andén («Cruzaste el andén sin detenerte.») | `StopLines` de P1 |
| P3 con el menor: provisional, un peatón a escala 0,62 junto al adulto | `ScriptedActor` (compañero), `Spec.Companion` |
| Flechas guía apagadas a 45 m del evento activo | `RouteArrows` |
| Cierre: insignias (3, por mitades) → vídeo de la evaluación → «¡Felicitaciones, aprobaste!» o «No aprobaste» | `ModuleClose`, `FreezeOverlay.ShowBadges`, `BadgeFill` |
| Insignias: tarjetas de EPP del M1 con la roseta provisional. Cindy cambia la imagen en `ModuleClose._badges[i].Image` (o `M02RouteBuild.BadgePlaceholder`) | — |
| Voces nuevas: `Practice_Failed`, `Crashed`, `Evaluation_Start`, `Module_Passed`/`Failed`, `T1_WellDone`. Se retiran `T*_Feedback` y `Accident` | `M02VoiceBatch` (`RIDESAFE_M2_VOICES` para regenerar solo esas) |

Falta, de Daniel o de la escena: mover la caneca de P1 y el buzón de T1, las señales, los semáforos y las sombras. Se hace cuando Daniel termine.

## Orden propuesto

1. **Reapuntar a `Modulo 2 prueba.unity`.** Cambiar `CityPath`, regenerar `M02_Ruta` (`M02RouteBuild.CreateScene`) y correr los tests del M2. Es el bloqueo: sin esto no hay nada que grabar.
2. **Los dos recorridos.**
   - `M02RouteBuild` pasa a práctica (P1–P3) → salto a `Salto_2_AntesDeT1` → evaluación (T1–T2) → cierre.
   - Acortar los textos de la retroalimentación y regenerar sus voces.
   - Dejarle a Cindy, de `ModuleClose`, el resultado por insignia (logrado o no) para su pantalla de insignias.
   - Después, las decisiones pendientes (ver abajo).
3. **Lo que es nuestro y no depende de nadie:**
   - flechas por fase;
   - mover la caneca de P1 y el buzón de T1;
   - medir la primera vista en P1, T1, T2 y P3;
   - cierre tras despejar;
   - comprobar P2.
4. **P1 con dos esperas y P3 con el menor**, según lo que decida Charlie.
5. **Lista para Daniel:** solo lo nuevo, como el niño y el costado del quiosco si girarlo no basta; las señales, rayas y rampas, y las sombras.
6. **Grabar lo que pide el documento para la siguiente entrega** (pág. 111):
   - **una vuelta de las tres prácticas** (P1, P2, P3) y **otra de las dos pruebas** (T1, T2), a la altura del ciclista;
   - en la de práctica, las dos esperas de P1, el giro del carro de frente y el cruce del adulto con el menor;
   - en la de evaluación, cuánto se ve del carro tras el muro y desde dónde aparece el peatón del parque;
   - del cruce C3 hacen falta el dibujo desde arriba con el semáforo de cada calle y la toma desde el primer carro detenido, que son de Daniel.

   Hoy tenemos dos vídeos, «con errores» y «sin errores», de una sola pasada. Hay que ajustar los tests de la demo a estas dos vueltas.

## Decisiones para Charlie

1. ~~P1, primera espera~~: el GDD la exige, así que vuelve. Queda por decidir si ponemos un peatón en el andén (el GDD dice que se ceda «a quien cruce el acceso»).
2. ~~Vídeos~~: decidido el 15-12, dos recorridos. Falta decidir:
   - **Choque en la evaluación.** Si en T1 o T2 el alumno va a chocar, ¿se congela y se repite desde antes del evento (como hoy, solo con «Has tenido un accidente»), o sigue sin decir nada y solo cuenta al final?
   - **Insignias.** ¿Una por evento (T1 y T2), o una por conducta crítica (M2-C1 margen, C2 ver lo oculto, C3 prever al auto, C4 ceder al peatón)? ¿Hay también insignias de la práctica?
3. **C3.** ¿Semáforo con ciclo, con el alumno esperando en rojo, o se queda como decorado?
4. **Paradero.** ¿Bus con pasajeros, o solo decorado y la bici pasa de largo?
5. **El menor de P3.** ¿Lo modela Daniel, o usamos un personaje que ya exista a escala reducida mientras tanto?
