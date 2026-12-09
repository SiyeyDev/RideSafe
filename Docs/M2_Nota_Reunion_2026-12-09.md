# M2 · Nota para la reunión (09-12-2026, 3:30 pm)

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

- **Las pantallas del M2 con la línea gráfica del M1** (guía de diseño aprobada por el cliente). Lo que antes era
  un velo gris con texto suelto ahora es la tarjeta de «Intentémoslo de nuevo» del M1, copiada de su prefab:
  punto coral + «Módulo 2 · Práctica», marca de RideSafe, título en Manrope, texto en Inter, botón coral
  «Intentar de nuevo» y, debajo, «Suelta y mantén los dos frenos para continuar». En evaluación, la misma tarjeta
  solo con «Has tenido un accidente» y «Continuar». El «Bien: …» es la pastilla de confirmación del kit, con el check
  coral, y no detiene la marcha. La vista sigue en gris detrás de la tarjeta mientras está congelada.
- **Cierre del módulo como en el M1.** Al superar el último evento (el cruce escolar) la escena se detiene y sale el
  resumen de la evaluación en el panel «Mi elección» del M1, «Resultado de la evaluación»: una fila por conducta
  crítica con el icono y la palabra del M1 (Correcto / Incorrecto). Cuenta solo el **primer intento** de cada evento de
  evaluación (narrativa v2.5 §5.11): la salida comercial (T1) demuestra M2-C1 margen para frenar, M2-C2 ver lo que
  tapa el muro y M2-C3 prever la trayectoria; la cebra del parque (T2) demuestra M2-C4 ceder al peatón. Después, la
  tarjeta final del M1: si aprueba, «Módulo 2 completado» con la insignia y «Continuar al módulo 3»; si no,
  «Intentémoslo de nuevo», qué no demostró y **«Repetir el módulo»**: vuelve al garaje con todos los eventos
  reiniciados (Charlie: si no pasa la evaluación, repite el módulo).
- **La música de fondo del M1** suena en el M2 con los mismos ajustes (en bucle, muy suave, baja con las voces), y los
  vídeos la llevan debajo (las capturas no graban audio: la pone ffmpeg al montarlos).
- **Sirve en VR y en la simulación de PC:** canvas en el mundo delante de la cabeza, como el del M1, y confirmación
  con los dos frenos del manubrio (las manos no lo sueltan); en PC también con Enter. El botón coral es la acción, no se pulsa con puntero (las manos no sueltan el manubrio).

## Qué enseñar

Dos vídeos, de corrido y sin cortes, desde la bici en la ciudad de Daniel, con la música del M1 (minutos aproximados, ±2 s):

**1 · Sin errores (5:05):** `Docs/verification/RideSafe_M2_sin_errores_2026-12-09.mp4`. Cada evento bien a la
primera: sin congelados, solo las confirmaciones «Bien: …».

| Momento | Qué pasa |
|---|---|
| 0:00–0:09 | **T1 (P1):** para, se asoma, deja pasar el auto de la izquierda → «Bien» → gira al carril más cercano |
| 0:39–0:45 | **STOP en C1** |
| 1:12–1:21 | **T2 (P2):** espera antes de la trayectoria del auto que gira → «Bien» |
| 1:42–1:48 | **E1 · salida comercial (evaluación):** espera mientras el compacto sale tras el muro, sin mensajes |
| 2:09–2:21 | **PARE en G** y giro al tramo B · ~3:09 semáforo **C3** |
| 3:39–3:45 | **E2 · cebra del parque (evaluación):** cede al adulto que sale tras el quiosco |
| 4:33–4:42 | **T3 (P3) · cruce escolar:** se detiene antes de la cebra → «Bien» |
| 4:45 | **Resultado de la evaluación:** las cuatro conductas M2-C1…C4 en «Correcto» |
| 4:54 | **«Módulo 2 completado»** con la insignia y «Continuar al módulo 3» |

**2 · Con errores (6:01):** `Docs/verification/RideSafe_M2_con_errores_2026-12-09.mp4`. Cada evento primero mal y
después bien (tras el error vuelve al checkpoint del evento, como en la experiencia); suspende la evaluación por la
cebra del parque y repite el módulo.

| Momento | Qué pasa |
|---|---|
| 0:03–0:10 | **T1 mal:** sale a la calle sin esperar → tarjeta «Intentémoslo de nuevo» con qué hizo, qué debía hacer y por qué → garaje |
| ~0:18 | **T1 bien** → «Bien» |
| 1:15–1:21 | **T2 mal** → tarjeta con la explicación → 60 m atrás · ~1:48 **T2 bien** → «Bien» |
| 2:15–2:21 | **E1 bien** (cuenta como demostrada) |
| 4:00–4:03 | **E2 mal:** solo «Has tenido un accidente» → checkpoint · 4:24–4:30 cede |
| 4:57–5:03 | **T3 mal** → tarjeta con la explicación · ~5:36 **T3 bien** → «Bien» |
| 5:42 | **Resultado de la evaluación:** M2-C1…C3 «Correcto», M2-C4 ceder al peatón «Incorrecto» |
| 5:48 | **«Intentémoslo de nuevo»:** «no le cediste el paso al peatón en la cebra del parque…» → **«Repetir el módulo»** |
| 5:57 | De vuelta en el garaje, con todos los eventos reiniciados |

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
- Pruebas automáticas (09-12, 13:55): EditMode 89/89; PlayMode del módulo 2 55/55 (las de Cindy, las de la ruta,
  «T1 congela al salir a la calle, no en la acera», «suspender la evaluación repite el módulo» y las dos demos).

## Qué falta (revisión evento por evento contra el GDD y el minuto a minuto)

- Más reglas por evento: mirar a los lados (la cabeza nunca sola), no salirse del ciclocarril, velocidad en zona
  escolar, acelerar tras la cebra, volver a mirar tras pasar la cola.
- Repetición en dos partes del GDD (tu intento / la acción correcta). Las conductas se califican por evento entero
  (una sola señal por evento: congeló o no, cedió o no); afinarlas por conducta pide los sensores de mirada y margen.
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
- Las tarjetas van al tamaño de las del vídeo del M1; en el visor, a la misma escala angular que el panel del M1.
- La tarjeta «Módulo 2 completado» deja un hueco bajo el título (la caja es la misma que la de repetir, que sí lleva texto).
