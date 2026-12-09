# M2 · Nota para la reunión con Esteban (09-12-2026, 9:00)

## Qué enseñar

**Vídeo (3:36):** `Docs/verification/RideSafe_M2_eventos_2026-12-09_editado.mp4` — vista desde la bici, en la ciudad de
Daniel, las dos pasadas completas. Es la grabación de 5:43 (`RideSafe_M2_eventos_2026-12-09.mp4`, sin tocar) con dos
cortes del piloto automático (ver «Al ver el vídeo»). Respaldo (solo el entrenamiento, 14:48 sin cortes):
`Docs/verification/RideSafe_M2_respaldo_entrenamiento_2026-12-09.mp4`.

1. **Entrenamiento (T1 → T2 → T3)**, cada evento con un intento mal y otro bien:
   - **T1 · salida del garaje.** Sale sin parar en la acera → se congela, pantalla gris: «Cruzaste la acera sin
     detenerte», qué debía hacer y por qué → vuelve al garaje. Segundo intento: para antes de la acera, se asoma,
     deja pasar el auto que viene por la izquierda y sale → «Bien: …».
   - **T2 · auto de frente que gira en la T sin semáforo.** Sin ceder → se congela con la explicación → vuelve 60 m
     atrás. Cediendo → el auto pasa → «Bien: …».
   - **T3 · cruce escolar elevado.** Sin ceder al adulto que sale tras el seto → se congela antes de obligarlo a
     frenar (zona de no paso) → explicación. Cediendo → «Bien: …».
2. **Salto automático a la evaluación** al superar T1–T3 (el único salto del módulo).
3. **Evaluación (E1 → E2)**, sin ayudas ni explicaciones:
   - **E1 · salida comercial**: el compacto sale tras el muro; el alumno espera antes del acceso.
   - **E2 · cebra del parque**: sin ceder → solo «Has tenido un accidente» → vuelve al checkpoint.

**Nunca hay choque.** Se congela solo cuando el contacto ya sería inevitable aunque frenara a fondo (GDD v2.5:
«freezes or cuts away before impact»; M2-C1, margen de parada recuperable). Quien cede a tiempo no ve la pantalla gris.

## Cómo probarlo en el Editor (PC)

Escena `Assets/_Project/Module02/Scenes/M02_Ruta.unity` → Play (la ciudad tarda en cargar).
- Montar: mantener **S y espacio** a la vez 2 s.
- **W** acelera · **A/D** giran · **S** freno delantero · **espacio** freno trasero.
- Tras la pantalla gris: **Enter** (a los 3 s de leer) o soltar y mantener S + espacio 1 s.
- **E** salta a la evaluación · **N** pasa al siguiente checkpoint (con la bici parada).

## Qué está hecho

- `M02_Ruta`: lo de `M02_Core` (equipo de VR, bici) sobre la ciudad `prueba modulo 2 ciudad 1` de Daniel. La
  `M02_Core` de Cindy no se tocó.
- Sistema de eventos modular (`RideSafe.Encounters`, `RideSafe.Riding`) pensado para M3–M5: cada evento es una
  ficha de datos que lee las marcas de Daniel por nombre; en M3 un evento nuevo es otra ficha.
- Los 5 eventos con su actor (autos y peatones guionizados que llegan al cruce a la vez que el alumno), congelado,
  explicación (entrenamiento) o accidente (evaluación), checkpoint, confirmación al acertar y la regla de parar antes
  de la acera en T1.
- Pruebas automáticas: EditMode 89/89 y PlayMode 55/55 (incluidas las de Cindy del módulo 2, que siguen en verde).
  Revisión independiente del código sin fallos críticos; sus puntos importantes, corregidos con prueba.

## Qué falta (revisión evento por evento contra el minuto a minuto)

- Más reglas por evento: mirar a los lados (la cabeza nunca sola), no salirse del ciclocarril, velocidad en zona
  escolar, acelerar tras la cebra, volver a mirar tras pasar la cola.
- Repetición en dos partes del GDD (tu intento / la acción correcta), resumen de evaluación M2-C1…C4, dos intentos.
- El niño de T3 (Daniel lo trae esta semana), peatón en la acera en T1, segundo auto en T2, ruedas y direccional.
- Textos en I2 (ES/EN) y voces (Daniela / Alice); interfaz final (Cindy); flechas de ruta; tráfico de ambiente en
  la ciudad nueva; patineta en el módulo 2; prueba en Quest 2.
- Los umbrales (cuándo sale cada actor, zona del peatón, frenada) son de prototipo: se calibran en el visor.

## Al ver el vídeo

- Lo conduce un piloto automático. Se cortaron dos tramos suyos: al salir del garaje tras el «Bien» de T1 giraba
  cerrado y atravesaba un auto aparcado y un árbol, y tras el salto a la evaluación se quedó 2 minutos parado con
  el manillar girado a tope antes de arrancar hacia E1. Ninguno de los dos es del evento.
- Ojo si se conduce en vivo: en la grabación sin cortes la bici atravesó un auto aparcado y un árbol de la ciudad
  (no chocan con ella). Los actores de los eventos sí congelan antes del contacto.
- Los textos de la pantalla gris y de «Bien: …» se ven pequeños a 1280×720: están colocados para el visor.
- Los saltos de un evento al siguiente (T1 → T2 → T3, E1 → E2) son cortes de edición para que el vídeo dure
  menos; en la experiencia se llega conduciendo. El salto de T3 a E1 sí es el de la experiencia (solo se quitó la
  espera del piloto después).
