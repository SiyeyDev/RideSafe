# Pendientes para Daniel — revisión de diseño e-bike (video 04-12)

Solo lo que exige **geometría nueva**. Lo que se arreglaba moviendo, cambiando por un modelo existente o con materiales ya está hecho en `fix/m1-revision-ebike`.

| # | Qué | Por qué | Dónde se ve |
|---|---|---|---|
| 1 | ~~**Faro LED compacto con soporte de manillar**~~ **Ya estaba:** `EPPS ESCENCIALES/lintarna.fbx`. Desde el 2026-12-05 es E02 en mesa, pedestal y miniatura | — | Si acaso: el faro de la e-bike (`luz_delantera`) sigue siendo un cono sin abrazadera |
| 2 | **Separar `tenedor`** en horquilla y manubrio/potencia | El contorno de «Dirección del manubrio» debe acabar antes de las botellas de la horquilla y la rueda. Hoy `tenedor` es una sola malla (incluye cables) | Inspección, estación cockpit |
| 3 | **Disco y pinza de freno** como mallas propias en `ebike.fbx` | El cliente pide perfilar manetas **y** discos/pinzas al confirmar frenos | Inspección, frenos |
| 4 | **Batería** como pieza aparte | Perfilarla en «Encendido y sistema eléctrico» | Inspección, eléctrico |
| 5 | **Válvula** en la cubierta | El aro de presión podría ir en la válvula; hoy va en el lateral de la cubierta trasera | Inspección, llantas |
| 6 | **Cadena, plato y piñón** en `ebike.fbx` (en `piezas ebike.fbx` ya están) | Perfilar la transmisión en la bici, no solo en el podio | Inspección, transmisión |
| 7 | **Reflectivos de rueda y pedal** | El cliente pide mostrarlos en el detalle de luces si el modelo los trae | Inspección, luces |
| 8 | ~~**Sombra de contacto en el umbral del portón**~~ **Hecha (2026-12-05):** franja transparente en el piso de fuera, pegada al umbral (`Entrance_ContactShadow`, `Module01Review1205.RunEntranceShadowOnly`), sin rehornear | — | Si se rehornea v5, se puede cambiar por sombra horneada |

Contexto: `Docs/superpowers/plans/2026-12-04-m1-pendientes-video-04-12.md`.
