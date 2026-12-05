# Pendientes para Daniel — revisión de diseño e-bike (video 04-12)

Solo lo que exige **geometría nueva**. Lo que se arreglaba moviendo, cambiando por un modelo existente o con materiales ya está hecho en `fix/m1-revision-ebike`.

| # | Qué | Por qué | Dónde se ve |
|---|---|---|---|
| 1 | **Faro LED compacto con soporte de manillar** (referencia E02 de la biblioteca: Knog Blinder 900): lente frontal blanca y abrazadera visible | El cliente dijo que la luz «parece una linterna de mano». Mientras tanto, mesa y pedestal usan el faro de la propia e-bike (`ebike.fbx` → `marco/tenedor/luz_delantera`): es un cono sin abrazadera | Mesa del fondo (E02), pedestal, miniatura E02 y el faro de la bici |
| 2 | **Separar `tenedor`** en horquilla y manubrio/potencia | El contorno de «Dirección del manubrio» debe acabar antes de las botellas de la horquilla y la rueda. Hoy `tenedor` es una sola malla (incluye cables) | Inspección, estación cockpit |
| 3 | **Disco y pinza de freno** como mallas propias en `ebike.fbx` | El cliente pide perfilar manetas **y** discos/pinzas al confirmar frenos | Inspección, frenos |
| 4 | **Batería** como pieza aparte | Perfilarla en «Encendido y sistema eléctrico» | Inspección, eléctrico |
| 5 | **Válvula** en la cubierta | El aro de presión podría ir en la válvula; hoy va en el lateral de la cubierta trasera | Inspección, llantas |
| 6 | **Cadena, plato y piñón** en `ebike.fbx` (en `piezas ebike.fbx` ya están) | Perfilar la transmisión en la bici, no solo en el podio | Inspección, transmisión |
| 7 | **Reflectivos de rueda y pedal** | El cliente pide mostrarlos en el detalle de luces si el modelo los trae | Inspección, luces |
| 8 | **Sombra de contacto en el umbral del portón** (rehorneado de v5) | Jamba y umbral ya están; el piso de fuera ya es más oscuro que la pared. Falta la sombra al pie de la puerta | Entrada del garaje desde la primera mesa |

Contexto: `Docs/superpowers/plans/2026-12-04-m1-pendientes-video-04-12.md`.
