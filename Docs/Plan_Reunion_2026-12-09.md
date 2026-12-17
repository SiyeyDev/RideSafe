# Plan de trabajo — reunión del 9 de diciembre de 2026 (módulo 1)

Fuente: apuntes de la reunión que pasó Charlie el 2026-12-13. Rama `fix/m1-reunion-12-09`.
Lote: `Module01Meeting1209` (pasos sueltos e idempotentes, como los de las reuniones anteriores).

## Módulo 1 — general

| # | Tarea | Dónde | Estado |
|---|---|---|---|
| 1 | «EE. UU.» → «USA» en la selección de país | I2 `M0/Location_Florida` (es) | Hecho: «USA» en español; en inglés sigue «United States» (`Module01Meeting1209.Terms`) |
| 2 | Revisar otra vez los espacios: algunas cosas volvieron a quedar mal acomodadas | mesa de la entrada (`Module01Meeting1209.FillEntrance`) | Hecho (aclarado por Charlie el 14-12: la mesa de la puerta, la de la chaqueta grande; las demás gustaron). El hueco era el sitio de la mochila con la bici y el de la alforja con la patineta: cada una sale con un solo vehículo (`onlyForVehicle`). Ahora comparten sitio junto al poncho y la chaqueta se reparte con ellas, 17 cm entre cada uno. Comprobado en PlayMode con los dos vehículos (`estacion-table_entrance*.png`) |
| 3 | El teléfono de pie, con un soporte. Revisar los demás objetos planos para dejarlos de pie | `N01_cargo_handheld` y los EPP tumbados | Hecho: teléfono de pie, pantalla a la parada, 15° atrás, sobre un soporte de escritorio hecho con primitivas, sin collider (`StandPhone`, `M_PhoneStand`). El kit de despinche, también de pie. Gafas, guantes y ropa doblada se quedan apoyados como en una mesa real. Un soporte con modelo propio sería de Daniel |
| 4 | El botón de la calificación de EPP queda tapado por la mesa | panel `Comparison`, `ExplainButton` | Hecho: el botón se dibuja por encima de la geometría, como la navegación de estación (`SubtitleView.DrawOnTop`) |
| 5 | Nuevo orden al cerrar cada sección: enviar elecciones → video → puntaje → aprobó o no. También en la revisión del vehículo | `Module01Experience` | Hecho: tras «Enviar elecciones», el video; luego el puntaje (botón «Continuar»); luego aprobó o no. El vehículo también pasa ahora por «enviar» (`M1/VehicleReviewChoices_*`) |
| 6 | Bajo «¡Felicitaciones!», el puntaje obtenido frente al total de la tabla del Excel, en porcentaje | panel de logro, `M1/Congrats_ScoreBody` | Hecho: «Tu puntaje: 89 % (85 de 95 puntos)», con el total esencial de la hoja para la jurisdicción. Sustituye a «Seleccionaste de manera correcta» |

## E-bike

| # | Tarea | Dónde | Estado |
|---|---|---|---|
| 7 | Bajar un poco los círculos; todos a la vez; la dirección en el tenedor, delante | `InspectionMarker.DotLift`, zonas del vehículo, mount de la dirección | Hecho: el aro a 2 cm de la pieza (antes, 5). Las zonas del vehículo se funden en una sola parada (todas giraban igual). La dirección baja a la horquilla, bajo la corona: estaba a 3 cm del aro del faro |
| 8 | 8 círculos para los mismos 6 puntos: uno en cada llanta y en cada luz | `InspectionMarker` (eco) | Hecho: un eco del aro en la segunda llanta y la segunda luz, en espejo (`InspectionMarker.Echo`) |
| 9 | El ✓ en las dos llantas y en las dos luces | eco del aro | Hecho: el eco copia el ✓ |
| 10 | El ✓ de un punto revisado se queda siempre | `ZoneRunner` | Hecho: los ✓ solo se borran al repetir la sección o al pasar a otra |
| 11 | «Encendido y sistema eléctrico» empieza de espaldas en el podio: que salga de frente | podio | Hecho: la pantalla sale como la ve el ciclista, 90° más que antes (`VehicleProfileSO.PodiumPoseFor`, declarado en `VehicleProfiles`; `Module01Meeting1209.PodiumPoses`) |

## Patineta

| # | Tarea | Dónde | Estado |
|---|---|---|---|
| 12 | Puntos «al azar»: ubicarlos donde son, y todos a la vez | mounts de la patineta | Hecho: frenos, display y faro sobre su pieza y separados entre sí (estaban en la plataforma y en el aire); todos a la vez |
| 13 | Los manillares empiezan de espaldas en el podio y casi no se distinguen | podio de dirección / frenos | Hecho: el podio de los frenos (el manubrio de arriba) salía visto desde el piloto, de canto, como una línea; ahora sale de tres cuartos por delante (145°), como el de la bici. La dirección no cambia: sale igual que en la bici |
| 14 | El display empieza de espaldas, está sobredimensionado; revisar el FBX del display | podio, tamaño | Hecho con el display de Daniel (`Display_scooter.fbx`, f9ba0230, 14-12): exportado en su sitio, cuelga del `Manubrio` sin moverlo y apaga la caja de botones (`VehicleProfiles.LooseParts`, `Module01Meeting1209.ScooterDisplay`). En el podio, al tamaño de siempre e inclinado 50° hacia el aprendiz (`Tilt` de la pose del podio): la pantalla mira casi al cielo y de solo girarla se veía de canto. El FBX trae consola y mando del puño en una malla: en el podio se apoya el mando y la consola queda al lado, más alta. Así se queda: display y mando son una sola pieza (Charlie, 14-12) |
| 15 | Las llantas se ven de tamaños distintos; si va el motor en una, la otra con su rin | partes de `point_wheels` | Hecho: la delantera va con su rin (`aro`). Medido en la escena: la trasera mide 0,297 m y el neumático delantero 0,331 m. En el podio ya se ven del mismo tamaño: hubo que mantener el rin pegado a su neumático (`ItemInspector.SideBySide`) |

## Pruebas (2026-12-14, batch)

- EditMode `RideSafe.Module01.Tests`: 691/692 (1 inconcluso de siempre, `ItemInspectorTests`).
- PlayMode `RideSafe.Module01.PlayModeTests`, los 6 normales (sin las demos): 6/6. Capturas en `Docs/verification/module01/` (no van a git): `vehiculo-todos-los-aros`, `vehiculo-todos-revisados`, `enviar-vehiculo`, `pedestal-point_*`, `felicitacion-epp`.
- Demos en vídeo regrabadas (3/3 pasan): `Docs/verification/RideSafe_M1_{bici,patineta,fallo-sin-casco}_2026-12-14.mp4`, montadas con `Docs/tools/make_demo_video.sh` (ahora mezcla el `audio.txt` del M1). La voz de la felicitación (`M01_EppPassed`, ES y EN) se regeneró: dice «¡Felicitaciones! Este es tu puntaje.» en lugar de «Seleccionaste de manera correcta», que ya no casaba con un puntaje menor de 100.
