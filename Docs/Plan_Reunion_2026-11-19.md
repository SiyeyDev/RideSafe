# Plan de trabajo — reunión del 19 de noviembre de 2026

Fuente: grabación `D:\Videos\Ridesafe\Reunion 19 Nov\2026-11-19 10-39-28.mp4` (69 min) y los comentarios
que Carlos dejó en los dos vídeos del Drive `Flujos Modulos / Modulo 1 - Flujo 19 Nov`
(`RideSafe_M1_patineta_2026-11-19.mp4` y `RideSafe_M1_bici_2026-11-19.mp4`). Asistieron Esteban (cliente),
Daniel (3D) y Carlos. Entrega acordada: **vídeo del flujo completo del módulo 1 con los cambios, el
lunes 24-11** (58:27).

Leyenda: `[v m:ss]` = minuto del vídeo del Drive donde está el comentario · `(mm:ss)` = minuto de la
grabación de la reunión · **C** = Carlos · **D** = Daniel · **E** = Esteban.

## Módulo 1 — Carlos

| # | Tarea | Dónde | Origen |
|---|---|---|---|
| 1 | Bajar el botón «Begin» debajo del logo, no entre el logo y el nombre (D sube el logo, ver D1) | `UIModules.Module00` | patineta [0:00], (12:00) |
| 2 | Bajar el cuadro de subtítulos al inicio: que no tape el logo. Regla: **nada tapa el logo** | `SubtitleView` | patineta [0:03], (46:01) |
| 3 | Hay dos puertas abiertas: revisarlo junto con Daniel | escena del garaje | patineta [0:27], (12:29) |
| 4 | Los textos de detrás de la mesa no salen en la escena (los de traducción) | textos de la mesa / I2 | patineta [0:30], (13:04) |
| 5 | Sonido al seleccionar un EPP (que confirme la elección; quizá otro al quitarlo) | selección de EPP | patineta [1:43], (15:44) |
| 6 | Hay nombres de EPP en inglés con el idioma en español | I2, nombres de los 32 EPP | patineta [1:4x], (16:28) |
| 7 | «Tote abierto de una correa» → **«Tote abierto»**. El cliente lo cambia también en su hoja de puntuación | I2 + `EPP_Nomenclatura.md` + voz | patineta [1:54], (21:53) |
| 8 | Dejar un solo par de zapatos: hoy se encienden los dos | escena / resaltado del calzado cerrado | patineta [3:07], (24:10) |
| 9 | «Ridesafe», el logo de la pared, más pequeño (~30 %) y más arriba: que no choque con los EPP | escena del garaje | patineta [4:29], (29:00 aprox.) |
| 10 | Quitar los signos de exclamación del vehículo | `InspectionMarker` | patineta [5:09], (32:27) |
| 11 | Empezar con el vehículo **de lado** y un poco más adelante, no de frente. Patineta y bici | `VehicleStage` / pose | patineta [5:09], bici [5:10], (33:34) |
| 12 | Contorno **apagado al empezar**. Sale al apuntar (rayo del control) al punto naranja o a la pieza; con el gatillo, contorno + podio | `InspectionHighlight` | patineta [5:09], (34:27-38:59) |
| 13 | En lugar de la exclamación, un **punto naranja que late** (*heartbeat*) sobre cada pieza que hay que revisar | `InspectionMarker` | patineta [5:09], (36:15) |
| 14 | Pieza ya revisada: queda con contorno **verde** (ya lo hace; al cliente le gustó, no tocar) | `InspectionHighlight` | (40:57-41:10) |
| 15 | Frenos de la patineta: el manubrio entero, como en la bici. Daniel lo separó y lo subió el 18-11: hay que hacer pull y elegir la pieza buena entre los ~50 hijos del FBX | `Module01RealModels` / perfil de la patineta | patineta [6:09], (41:23-42:49), (49:07) |
| 16 | Estrella/escarapela del cierre: subirla un poco, que no quede pegada al texto | `UIAchievementPanel` | patineta [4:47], (44:38) |
| 17 | Cuadros de inspección: más aire, y que el H1 y el H2 se diferencien (hoy se parecen en tamaño y peso). Revisarlo en los demás cuadros | kit de UI | bici [5:10], (44:51), (47:22) |
| 18 | Transmisión de la bici: el sistema completo (*kit de arrastre*: pedales, bielas, corona, cadena y piñón trasero). Sacar el disco de freno, que no aplica | `VehicleProfileSO` de la bici | bici [6:07], (50:10-50:56) |
| 19 | Aplicar a la bici todo lo de la patineta (10-14) | — | (51:55) |
| 20 | Puntuación del vehículo: **no** hace falta mostrar puntos (solo hay puntaje en los EPP); lo que importa es que la fórmula funcione por detrás. El comentario de la bici [4:01] «falta la puntuación» queda descartado | — | (52:36-53:53) |
| 21 | Grabar también el camino del fallo: panel «No has cumplido con los requerimientos… repetir esta sección», que vuelve atrás | flujo de repetición | (53:16-54:53) |
| 22 | Vídeo del flujo completo del módulo 1 con todo lo anterior, para el **lunes 24-11** | — | (55:10), (58:27) |

## Módulo 1 — Daniel (3D)

| # | Tarea | Origen |
|---|---|---|
| D1 | Subir el logo junto con el nombre «RideSafe» de la pantalla de inicio (para que Begin quede abajo) | (12:00) |
| D2 | La sombrilla se lee como una lámpara: rehacerla como una sombrilla cerrada | (16:06-16:33) |
| D3 | EPP sobre la mesa, con el mismo espacio entre uno y otro (o proporcional) y realistas: el paraguas flota, el vaso está pegado a la bolsa, las luces pegadas a los audífonos y hay un hueco enorme entre las gafas y la luz | patineta [1:43], (17:01-18:15) |
| D4 | Tote abierto: que sea un bolso tipo bolsa ecológica, no una tula. El cliente pasó la referencia | patineta [1:55], (19:49-20:51) |
| D5 | Cambiar los Crocs por chanclas (sandalias abiertas). Usar las azules que ya tiene y arreglar su *normal map*: hoy parecen de tela y deben verse de goma lisa | patineta [3:42], (24:51-26:00) |
| D6 | Audífonos, multiherramienta y candado, **en vertical** | patineta [4:23], (28:00 aprox.) |
| D7 | Revisar las dos puertas abiertas del garaje (con Carlos) | patineta [0:27] |

## Módulo 2

| # | Quién | Tarea | Origen |
|---|---|---|---|
| M1 | D | Barrio, primer recorrido: luz de mediodía y no de madrugada (sol arriba), ajustar la ciclovía con separadores y línea continua, letrero del colegio, letrero de velocidad, el «policía acostado», línea continua del barrio para circular por la derecha, alargar la cuadra hasta la primera interacción, señales más grandes, nombres de calles (los que sean, sacados de Google Maps) | (0:00-1:57) |
| M2 | D + C | Flechas del suelo (y de pared si hacen falta): intensidad, curvas donde toque, ubicación | (2:15-2:48) |
| M3 | D | Vídeo con estos cambios: dijo «el viernes» (21-11) y al final «mañana» (20-11) | (7:00 aprox.), (fin de la parte del barrio) |
| M4 | E | Pasar a Carlos la voz en off y los textos de la intro (de la salida del garaje a la calle) y de cada evento del recorrido de práctica | (5:30-6:52), (55:55) |
| M5 | E | Pasar a Daniel la ubicación de la señalización (colegios) y referencias de un parque para la evaluación | (6:52), (56:39) |
| M6 | E | GDD actualizado con el módulo 2: imágenes de referencia y una pestaña «Referencias módulo 2» en el Excel | (56:09-56:44) |
| M7 | E | Prompts de los vídeos del módulo 2; Carlos los hace con el entorno y la bici del proyecto | (57:46-58:06) |
| M8 | C | Peatones y carros con el *plugin* de ciudad que encontraron con Cindy; empezar la conducción y la lógica de las pruebas (puntuación) | (56:59-57:24), (59:36) |
| — | — | Evaluación: los mismos eventos de la práctica en otra calle (en vez de un carro que entra, uno que sale; en vez del colegio, un cruce peatonal junto a un parque). Primero se cierran las pruebas prácticas | (3:51-4:55), (59:26) |

## Avance del 2026-11-19 (Carlos + Claude, sin 3D)

Lote: `Module01Meeting1119.RunBatch` (pasos sueltos e idempotentes; no rehace paneles ni poses).

| # | Cómo quedó |
|---|---|
| 1 | Begin a 512 del panel (antes 339, entre símbolo y palabra): `UIComposition.PlaceBegin` |
| 2 | Subtítulos a 25° bajo la mirada (antes 17°) |
| 4 | Los subtítulos los tapaba la mesa: se dibujan sin prueba de profundidad (`SubtitleView.DrawOnTop`), en escritorio y en el visor |
| 5 | Sonido al seleccionar: **espera** el SFX/VFX de Daniel |
| 6 | Whisper oyó con acento de otro idioma «Prenda superior fluorescente» (portugués), «Paraguas de mano», «Campana», «Caramañola», «cachucha» y «Casco deteriorado». `M1ItemAudioBatch.RunMissingAndAccentsAndExit` los rehace con contexto en español (`previous_text`). **Pendiente**: correrlo (gasta créditos de ElevenLabs) |
| 7 | «Tote abierto» / «Open tote» en I2. Su audio se rehace con el lote del 6 |
| 8 | La escena ya tenía apagado el segundo par; el pedestal y el verde de elegido copiaban también lo apagado (`VisibleMeshCopy.Shows`) |
| 9 (23-11, nuestro) | El logo de la pared de la mesa de herramientas (`House04/ridesafe-horizontal-reverse (1)`, un `SpriteRenderer` con el PNG que ya había): 30 % más pequeño con el borde de arriba donde estaba, así que el de abajo sube de 1,47 a 1,75 m y deja aire sobre los EPP (`Module01Meeting1122.ShrinkWallLogo`). No hacía falta arte nuevo: no es de Daniel |
| 10, 13 | Punto naranja que late (dos golpes y pausa) en vez de la «!», a 5 cm de la pieza (`InspectionMarker`) |
| 11 | De costado desde el principio: bici 0°, patineta −90° en todas las zonas |
| 12 | Contorno solo al apuntar (`InspectionHighlight.SetFocused`, desde `FocusChanged` de la entidad) |
| 14 | Verde al revisar: ya estaba |
| 15 | Frenos de la patineta: al podio el manubrio de arriba de `piezas e scooter.fbx` (`PF_Podium_Brakes_Escooter`) |
| 16 | Insignia del cierre 32 más arriba |
| 17 | Caja del título de la estación 653×128 (era 653×111); título al 130 % y la instrucción al 85 % y algo más tenue |
| 10–13 (22-11) | De costado, el punto de la dirección tapaba el clic con el de los frenos: baja al centro de su pieza (`Module01Meeting1119.RemountSteering`) |
| 3 / D7 (22-11) | Eran dos `House04`: la del garaje y la copia del barrio de Daniel, 12 cm desplazada. El módulo levanta el portón de la primera y el de la copia quedaba cerrado detrás. Apagado el de la copia (`Module01Meeting1122.HideDuplicateGarageDoor`) |
| D5 (22-11, nuestro) | Crocs → las `Slippers` azules de Daniel, 28 cm, un FBX por pie; normal map a 0,15 y brillo 0,55 para que parezcan goma (`SandalsToSlippers`, `SlippersAsRubber`) |
| D6 (22-11, nuestro) | Audífonos, multiherramienta y candado de pie, con la cara grande hacia la parada (`StandUpright`). El candado: el plegable abierto de pie, y el cerrado y la llave tumbados delante (`FixLock`) |
| 6, 7 (22-11) | Corrido `M1ItemAudioBatch` (8 audios: los 6 acentos en español + «Tote abierto» ES/EN). Whisper ya los oye todos en español |
| D3 (22-11, nuestro) | Mesas del centro, del fondo y de herramientas: hueco igual entre lo que se ve, de punta a punta, alternando ancho y estrecho; el paraguas tumbado sobre la mesa (`Module01Meeting1122.SpreadTables`). Arreglado de paso: la caja de clic de los audífonos y la multiherramienta era el doble de ancha y tapaba la botella |
| D2, D4 (23-11, Daniel) | Sombrilla cerrada y bolsa ecológica (dd507b51). También rehízo el normal map de las chanclas y quitó el portón duplicado del barrio |
| 21 | `Demo_video_fallo_sin_casco` graba el camino del fallo (sin casco → «Intentémoslo de nuevo» → vuelta atrás) |
| 18 | Podio de la transmisión: `PF_Podium_Drivetrain_Ebike` = cadena, corona y piñones de Daniel + pedales de la bici, sin disco ni manzana; los pedales giran con los platos |

## Opinión general de Esteban (60:48-67:39)

La dirección es la correcta y lo visual está bien, pero la experiencia se siente **plana**: le falta la
«chispa», que se sienta como un juego y no como un vídeo de capacitación. Propone aprovechar los
momentos que ya llaman la atención (el podio de 360°, el contorno «electrificado» de las piezas) y
sumar **efectos de sonido** (no solo la música lofi) y otros efectos *wow*. Carlos lo hablará con el
equipo. No es una tarea concreta para el lunes, pero conviene tenerlo en cuenta en 5, 12, 13 y 14.
