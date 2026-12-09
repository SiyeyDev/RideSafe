# M2 · Nota de estado (09-12-2026, tras los apuntes de Charlie)

## Qué cambió tras la reunión

Apuntes de Charlie (09-12): el vídeo tiene que ser **el viaje de corrido**, el recorrido completo es el del vuelo de
Daniel (`Downloads/ridesafe_context_module2/WhatsApp Video 2026-12-08 at 9.36.25 PM.mp4`), y **T1 estaba mal**: el
evento ocurre al salir a la calle, no antes. Lo que se evalúa y revisa son los eventos tal como los presentan el GDD
v2.5 y el minuto a minuto, con sus imágenes.

- **Una sola pasada, sin saltos.** Los cinco eventos en el orden de la calle: T1 (P1) → C1 STOP → T2 (P2) → E1 (T1)
  → G PARE → C3 semáforo → E2 (T2) → T3 (P3). Los de práctica explican; los de evaluación solo dicen «Has tenido un
  accidente». Ya no hay salto a la evaluación ni tecla E.
- **T1 se juzga al salir a la calle** (GDD P1, paso 2 «Verificar el tráfico»). Se quitó la regla de parar antes de la
  acera: ya no congela ni se registra. Si sale con prisa, se congela en el borde de la calle cuando ya no puede parar
  antes del auto que viene por la izquierda (en la prueba: 1 m antes del punto de observación, con el auto a 8 m).

## Qué enseñar

**Vídeo (5:53, de corrido, sin cortes):** `Docs/verification/RideSafe_M2_recorrido_2026-12-09.mp4`. Vista desde la
bici, en la ciudad de Daniel, del garaje al final de la zona escolar. Cada error vuelve al checkpoint del evento, como
en la experiencia; no hay cortes de edición.

| Momento | Qué pasa |
|---|---|
| 0:02–0:12 | **T1 mal:** sale a la calle sin esperar → gris: «Saliste a la calle sin esperar a que pasara el auto…» → vuelve al garaje |
| 0:14–0:24 | **T1 bien:** para, se asoma, deja pasar el auto → «Bien: te asomaste y esperaste…» → gira a la derecha al carril más cercano |
| 0:26–0:58 | Barrio por el carril de circulación (no hay carril bici) y **STOP en C1** |
| ~1:16 | **T2 mal:** sigue mientras el auto de frente gira → gris con la explicación → vuelve 60 m atrás |
| ~1:50 | **T2 bien:** espera antes de la trayectoria del auto → «Bien: …» |
| 2:14–2:20 | **E1 (evaluación):** el compacto amarillo sale tras el muro; espera antes del acceso, sin mensajes |
| 2:40–2:56 | **PARE en G** y giro a la derecha al tramo B (abre el giro: la esquina es en ángulo recto) |
| 3:40–3:44 | Para en el semáforo **C3** |
| ~4:00 | **E2 mal:** no cede en la cebra del parque → solo «Has tenido un accidente» → checkpoint |
| 4:22–4:30 | **E2 bien:** cede y el adulto cruza |
| ~4:56 | **T3 mal:** no cede en el cruce escolar → gris con la explicación |
| ~5:38 | **T3 bien:** se detiene antes de la cebra → «Bien: …» → sigue hasta el final |

**Nunca hay choque.** Se congela solo cuando el contacto ya sería inevitable aunque frenara a fondo (GDD v2.5:
«freezes or cuts away before impact»; M2-C1). Quien cede a tiempo no ve la pantalla gris.

## Cómo probarlo en el Editor (PC)

Escena `Assets/_Project/Module02/Scenes/M02_Ruta.unity` → Play (la ciudad tarda en cargar).
- Montar: mantener **S y espacio** a la vez 2 s.
- **W** acelera · **A/D** giran · **S** freno delantero · **espacio** freno trasero.
- Tras la pantalla gris: **Enter** (a los 3 s de leer) o soltar y mantener S + espacio 1 s.
- **N** pasa al siguiente checkpoint (con la bici parada).

## Qué está hecho

- `M02_Ruta`: lo de `M02_Core` (equipo de VR, bici) sobre la ciudad `prueba modulo 2 ciudad 1` de Daniel. La
  `M02_Core` de Cindy no se tocó.
- Sistema de eventos modular (`RideSafe.Encounters`, `RideSafe.Riding`) pensado para M3–M5: cada evento es una
  ficha de datos que lee las marcas de Daniel por nombre; en M3 un evento nuevo es otra ficha.
- Los 5 eventos con su actor (autos y peatones guionizados que llegan al cruce a la vez que el alumno), congelado,
  explicación (práctica) o accidente (evaluación), checkpoint y confirmación al acertar.
- Pruebas automáticas (09-12, tras el cambio): EditMode 89/89; PlayMode del módulo 2 en verde, incluida la nueva
  «T1 congela al salir a la calle, no en la acera» y las de Cindy.

## Qué falta (revisión evento por evento contra el GDD y el minuto a minuto)

- Más reglas por evento: mirar a los lados (la cabeza nunca sola), no salirse del ciclocarril, velocidad en zona
  escolar, acelerar tras la cebra, volver a mirar tras pasar la cola.
- Repetición en dos partes del GDD (tu intento / la acción correcta), resumen de evaluación M2-C1…C4, dos intentos.
- El niño de T3 (Daniel lo trae esta semana), peatón en la acera en T1 (paso 1 del guion P1), segundo auto en T2,
  ruedas y direccional.
- Textos en I2 (ES/EN) y voces (Daniela / Alice); interfaz final (Cindy); flechas de ruta; tráfico de ambiente en
  la ciudad nueva; patineta en el módulo 2; prueba en Quest 2.
- Los umbrales (cuándo sale cada actor, zona del peatón, frenada) son de prototipo: se calibran en el visor.

## Al ver el vídeo

- Lo conduce un piloto automático. En el semáforo C3 para siempre 2 s: no lee la fase del semáforo.
- En G la bici abre el giro y pasa un momento por el carril de autos del tramo B: la esquina es en ángulo recto y la
  bici gira con un radio mínimo de ~3,8 m, así que no puede girar directa al carril bici sin pisar la acera.
- Ojo si se conduce en vivo: los autos estacionados y los árboles de la ciudad no chocan con la bici, se atraviesan.
  Los actores de los eventos sí congelan antes del contacto.
- Los textos de la pantalla gris y de «Bien: …» se ven pequeños a 1280×720: están colocados para el visor.
