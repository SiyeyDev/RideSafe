using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using RideSafe.TaskSequence;
using EntityId = RideSafe.TaskSequence.EntityId;

namespace RideSafe.Module01.Editor
{
    /// <summary>
    /// Pone las entidades de tarea sobre los objetos del garaje y crea las que falten.
    /// <para>
    /// Separado de <c>Module01SceneBuilder</c> y aplicable a la escena abierta: aquel
    /// <b>regenera</b> la escena desde la de lógica y se lleva por delante la presentación.
    /// Esto se puede repetir sin perder nada, que es lo que hace falta al cambiar un modelo,
    /// añadir un EPP o recibir una versión nueva del garaje.
    /// </para>
    /// </summary>
    public static class Module01SceneEntities
    {
        private const string SpawnedRoot = "Module01_Spawned";

        [MenuItem("RideSafe/Módulo 1/Etiquetar entidades en la escena abierta")]
        public static void ApplyToOpenScene()
        {
            Apply();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }

        /// <summary>Idempotente: reutiliza las entidades que ya estén puestas.</summary>
        public static void Apply()
        {
            TagArt();
            ReplaceOutdatedSpawned();
            CambiarDeParadaSinBorrar();
            FillMissingEntities();
            RemoveOrphanSpawned();
            RemoveStaleEntitiesOnArt();
            UnSoloPulsablePorElemento();
        }

        /// <summary>
        /// Pone al día el id de las entidades cuyo elemento cambió de parada, <b>sin moverlas</b>.
        /// <para>
        /// El id lleva la parada (<c>module01.{parada}.{elemento}</c>). Lo del arte lo vuelve a
        /// etiquetar <see cref="TagArt"/>, pero lo instanciado bajo <c>Module01_Spawned</c> no:
        /// se quedaba con el id viejo, <see cref="FillMissingEntities"/> creaba otro en un sitio
        /// por defecto y <see cref="RemoveOrphanSpawned"/> borraba el bueno. Así se perdió la
        /// colocación de las gafas dañadas (H07) que el artista había puesto en el mostrador
        /// (2026-10-29).
        /// </para>
        /// </summary>
        private static void CambiarDeParadaSinBorrar()
        {
            var quiero = new Dictionary<string, string>();
            foreach (ZoneSO zone in AllZones())
                foreach (SafetyItemSO item in zone.Items)
                    if (item != null)
                        quiero[item.ItemId] = $"module01.{zone.ZoneId}.{item.ItemId}";

            foreach (WorldObjectTaskEntity e in
                     Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (string.IsNullOrEmpty(e.ItemId) || !quiero.TryGetValue(e.ItemId, out string id) || e.Id.Value == id)
                    continue;
                Debug.Log($"[Module01] '{e.name}' cambia de parada: {e.Id.Value} → {id}.");
                GameObject go = e.gameObject;
                bool wasActive = go.activeSelf;
                go.SetActive(false);
                Undo.RecordObject(e, "Cambiar de parada");
                e.Configure(new EntityId(id), e.ItemId);
                go.SetActive(wasActive);
            }
        }

        /// <summary>
        /// Deja <b>una sola</b> entidad por elemento del Excel y apaga las copias.
        /// <para>
        /// El caso real (PO, 2026-10-29): el artista dejó dos «Casco certificado» del mismo FBX
        /// en la mesa de la entrada, a 1,09 m uno del otro. <see cref="TagArt"/> agrupa las
        /// piezas del mismo modelo que están en el mismo montón —medio metro— y éstas estaban
        /// más lejos, así que las tomó por dos cosas distintas y etiquetó las dos. Resultado:
        /// dos objetos pulsables para E01, uno sin <c>EntityId</c>, y el reporte contando la
        /// misma elección dos veces según cuál se pulsara.
        /// </para>
        /// <para>
        /// Se queda la copia <b>más cerca del ancla de su parada</b>, que es la que el jugador
        /// mira de frente, y no la primera que aparezca: el orden de la jerarquía es alfabético
        /// y elegiría al azar. La otra pierde la entidad y se apaga, porque la PO cerró que
        /// sobre las mesas solo esté encendido lo del Excel.
        /// </para>
        /// </summary>
        private static void UnSoloPulsablePorElemento()
        {
            var porElemento = new Dictionary<string, List<WorldObjectTaskEntity>>();
            foreach (WorldObjectTaskEntity e in
                     Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (string.IsNullOrEmpty(e.ItemId))
                    continue;
                if (!porElemento.TryGetValue(e.ItemId, out List<WorldObjectTaskEntity> l))
                    porElemento[e.ItemId] = l = new List<WorldObjectTaskEntity>();
                l.Add(e);
            }

            int apagadas = 0;
            foreach (KeyValuePair<string, List<WorldObjectTaskEntity>> par in porElemento)
            {
                if (par.Value.Count < 2)
                    continue;

                WorldObjectTaskEntity sequeda = MasCercaDeSuParada(par.Key, par.Value);
                foreach (WorldObjectTaskEntity e in par.Value)
                {
                    if (e == sequeda)
                        continue;
                    GameObject go = e.gameObject;
                    Debug.LogWarning($"[Module01] '{par.Key}' estaba pulsable en {par.Value.Count} objetos. "
                                   + $"Se queda '{sequeda.name}' en {sequeda.transform.position.ToString("0.00")}; "
                                   + $"se apaga la copia en {go.transform.position.ToString("0.00")}.");
                    Undo.DestroyObjectImmediate(e);
                    Undo.RecordObject(go, "apagar copia");
                    go.SetActive(false);
                    apagadas++;
                }
            }

            if (apagadas > 0)
                Debug.Log($"[Module01] Copias apagadas para que cada elemento se pulse una sola vez: {apagadas}.");
        }

        /// <summary>
        /// De varias copias del mismo elemento, la que está más cerca del ancla de su parada. Si
        /// la parada no tiene ancla todavía se queda la primera, que al menos es determinista.
        /// </summary>
        private static WorldObjectTaskEntity MasCercaDeSuParada(string itemId,
                                                                List<WorldObjectTaskEntity> copias)
        {
            string stopId = Module01Library.StopOf(itemId);
            Transform ancla = stopId == null ? null : Find("anchor_" + stopId)?.transform;
            if (ancla == null)
                return copias[0];

            WorldObjectTaskEntity mejor = copias[0];
            float menor = float.MaxValue;
            foreach (WorldObjectTaskEntity e in copias)
            {
                float d = Vector3.SqrMagnitude(e.transform.position - ancla.position);
                if (d >= menor)
                    continue;
                menor = d;
                mejor = e;
            }
            return mejor;
        }


        /// <summary>
        /// Lleva el objeto al ancho que declara la biblioteca, si lo declara.
        /// <para>
        /// Los modelos de la carpeta de esenciales llegan a escalas que no son la real —el casco
        /// mide 1,02 m de ancho y el kit de pinchazos 2,06— y así no caben en ninguna tapa del
        /// garaje. Se escala por <b>lo que mide de verdad</b>, no por un factor fijo: cuando 3D
        /// reexporte a escala real, <c>objetivo / medido</c> dará 1 y esto dejará de hacer nada
        /// sin que haya que acordarse de quitarlo.
        /// </para>
        /// <para>
        /// Escala uniforme a propósito: corregir cada eje por separado deformaría el objeto, y
        /// lo que está mal es la escala del export, no las proporciones.
        /// </para>
        /// </summary>
        private static void ScaleToTargetWidth(GameObject go, string itemId)
        {
            float objetivo = 0f;
            foreach (Module01Library.Entry e in Module01Library.All)
                if (e.ItemId == itemId) { objetivo = e.TargetWidth; break; }

            if (objetivo <= 0f)
                return;

            Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
            if (rs.Length == 0)
                return;

            // `Renderer.bounds` de un objeto apagado no vale: devuelve lo que hubiera la última
            // vez que se dibujó, o cero. Y aquí llegan apagados, así que medir sin encender
            // dejaba sin corregir todo lo del artista —las gafas deportivas se quedaron en
            // 1,69 m y la linterna en 1,17 (PO, 2026-10-29)—. Se enciende para medir y se
            // devuelve como estaba.
            bool estaba = go.activeSelf;
            if (!estaba)
                go.SetActive(true);

            Bounds b = rs[0].bounds;
            foreach (Renderer r in rs) b.Encapsulate(r.bounds);

            if (!estaba)
                go.SetActive(false);

            float medido = Mathf.Max(b.size.x, b.size.z);
            if (medido <= 0.0001f)
                return;

            float factor = objetivo / medido;
            if (Mathf.Abs(factor - 1f) < 0.02f)
                return;   // ya llega bien: no se toca la escala por un 2 %

            go.transform.localScale *= factor;
            Debug.Log($"[Module01] {itemId}: medía {medido:F2} m de ancho y la biblioteca pide "
                      + $"{objetivo:F2}; escalado x{factor:F3}. Cuando 3D lo reexporte a escala "
                      + "real este factor será 1.");

            // Escalar x8 o /8 no arregla un export malo: lo disimula. El ancho queda bien y las
            // otras dos medidas se van con él, que es como la chaqueta impermeable acabó midiendo
            // 10 cm de fondo (PO, 2026-10-29). Esto es para pedírselo al artista, no para callarlo.
            if (factor > 3f || factor < 1f / 3f)
                Debug.LogWarning($"[Module01] {itemId} llega a x{factor:F1} de su tamaño real: el FBX " +
                                 "viene a una escala equivocada y lo estamos estirando. Pedir reexport a escala real.");

            Vector3 s = go.transform.lossyScale;
            float mayor = Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
            float menor = Mathf.Min(Mathf.Abs(s.x), Mathf.Abs(s.y), Mathf.Abs(s.z));
            if (menor > 0.0001f && mayor / menor > 1.1f)
                Debug.LogWarning($"[Module01] {itemId} tiene escala NO uniforme {s:F2}: está deformado " +
                                 "y escalarlo por el ancho mantiene la deformación. Hay que arreglar el objeto.");
        }

        /// <summary>
        /// Quita las entidades que quedaron sobre objetos de arte con un id que el catálogo ya
        /// no conoce —por ejemplo <c>module01.head.helmet_ok</c> cuando la zona <c>head</c> pasó
        /// a ser <c>protection</c>—.
        /// <para>
        /// <see cref="RemoveOrphanSpawned"/> no las ve: solo mira bajo <c>Module01_Spawned</c>, y
        /// estas viven en el mueble del arte. Sin esto quedan esferas y modelos que responden al
        /// clic y no pertenecen a ninguna zona, así que el recorrido nunca las cierra.
        /// </para>
        /// </summary>
        private static void RemoveStaleEntitiesOnArt()
        {
            HashSet<string> wanted = new HashSet<string>();
            foreach (ZoneSO zone in AllZones())
                foreach (SafetyItemSO item in zone.Items)
                    if (item != null)
                        wanted.Add($"module01.{zone.ZoneId}.{item.ItemId}");

            GameObject spawned = Find(SpawnedRoot);
            int quitadas = 0;

            foreach (WorldObjectTaskEntity entity in
                     Object.FindObjectsByType<WorldObjectTaskEntity>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                string id = entity.Id.Value;
                if (!id.StartsWith("module01.") || wanted.Contains(id))
                    continue;
                // Lo de dentro de Module01_Spawned ya lo borra RemoveOrphanSpawned, objeto
                // incluido. Aquí solo se quita el componente: el modelo es del arte.
                if (spawned != null && entity.transform.IsChildOf(spawned.transform))
                    continue;

                Debug.Log($"[Module01] Quitada la entidad obsoleta '{id}' de '{entity.name}'.");
                Undo.DestroyObjectImmediate(entity);
                quitadas++;
            }

            if (quitadas > 0)
                Debug.Log($"[Module01] Entidades obsoletas quitadas del arte: {quitadas}.");
        }

        /// <summary>
        /// Pone la entidad de cada elemento sobre el objeto que el artista colocó con su modelo
        /// (ver <see cref="Module01ArtEpp"/>), y quita la copia instanciada si la había.
        /// <para>
        /// El objeto se reconoce por su <b>FBX</b>, no por su nombre: el nombre lo pone el artista y
        /// cambia de una entrega a otra (<c>"jean_ajustado_doblado "</c> llegó con un espacio al
        /// final), el modelo es el que declara la hoja.
        /// </para>
        /// <para>
        /// Si el artista puso varias piezas del mismo modelo —los cuatro zapatos, los dos
        /// guantes, las dos chanclas— son <b>un</b> elemento: las demás cuelgan de la primera, sin
        /// moverse, y el clic, el contorno y el reporte las tratan como una sola cosa.
        /// </para>
        /// </summary>
        private static void TagArt()
        {
            GameObject spawned = Find(SpawnedRoot);
            List<GameObject> art = new List<GameObject>();
            foreach (GameObject go in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (PrefabUtility.IsAnyPrefabInstanceRoot(go) && (spawned == null || !go.transform.IsChildOf(spawned.transform)))
                    art.Add(go);

            foreach (Module01Library.Entry e in Module01Library.All)
            {
                if (e.NeedsMarker)
                    continue;
                List<GameObject> pieces = art.FindAll(g => Module01ArtEpp.SourceOf(g) == e.Model
                                                           && !EsDeOtroElemento(g, e.ItemId));
                if (pieces.Count == 0)
                    pieces = MeshOwners(e.Model, spawned);
                if (pieces.Count == 0)
                    continue;
                pieces.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
                // Lo de otro FBX que es parte del mismo elemento —el portabotella del termo— va
                // detrás: la entidad la lleva siempre una pieza del modelo principal.
                foreach (string extra in e.ExtraModels)
                    pieces.AddRange(art.FindAll(g => Module01ArtEpp.SourceOf(g) == extra));

                // La semilla del montón NO puede ser «la primera por nombre»: para el casco eso
                // era `Casco certificado dañado`, la variante del artista, y el bueno se quedaba
                // fuera y apagado (PO, 2026-10-29). Se siembra por la pieza que ya es este
                // elemento: la que lleva su entidad, o la que ya lleva su nombre del Excel.
                List<GameObject> todas = pieces;
                pieces = SoloLasDelMismoMonton(pieces, Semilla(pieces, e));
                GameObject host = pieces[0];

                // Lo que se quedó pegado en una pasada anterior y ya no es del montón: se suelta.
                // Si no, nunca se separa —deja de ser raíz solo en apariencia— y la caja de la
                // entidad sigue abarcando las dos copias.
                foreach (GameObject suelta in todas)
                {
                    if (pieces.Contains(suelta) || suelta.transform.parent != host.transform)
                        continue;
                    Undo.SetTransformParent(suelta.transform, host.transform.parent, "Soltar pieza lejana");
                    if (!suelta.activeSelf)
                    {
                        Undo.RecordObject(suelta, "Encender pieza suelta");
                        suelta.SetActive(true);
                    }
                    Debug.Log($"[Module01] '{suelta.name}' sale de '{e.ItemId}': está a más de " +
                              $"{MismoMonton:F2} m de sus compañeras.");
                }

                for (int i = 1; i < pieces.Count; i++)
                {
                    foreach (WorldObjectTaskEntity stale in pieces[i].GetComponentsInChildren<WorldObjectTaskEntity>(true))
                        Undo.DestroyObjectImmediate(stale);
                    if (pieces[i].transform.parent != host.transform)
                        Undo.SetTransformParent(pieces[i].transform, host.transform, "Piezas de un EPP");
                }

                // El host tiene que estar encendido: es lo que el jugador ve y pulsa.
                if (!host.activeSelf)
                {
                    Undo.RecordObject(host, "Encender el elemento");
                    host.SetActive(true);
                }

                string id = $"module01.{Module01Library.StopOf(e.ItemId)}.{e.ItemId}";
                RemoveSpawnedCopy(spawned, id);
                Tag(host, id, e.ItemId);
            }
        }

        /// <summary>
        /// Si el objeto ya es <b>otro</b> elemento del catálogo: lleva la entidad de un id que la
        /// biblioteca conoce y no es <paramref name="itemId"/>.
        /// <para>
        /// Las variantes que el artista hizo con el mismo FBX —el casco agrietado, el chaleco gris,
        /// los guantes repartidos por tres mesas (PO, 2026-10-29)— son elementos propios. Sin
        /// esto, el elemento original las recogería por su FBX y les quitaría la entidad.
        /// </para>
        /// </summary>
        private static bool EsDeOtroElemento(GameObject go, string itemId)
        {
            WorldObjectTaskEntity entity = go.GetComponent<WorldObjectTaskEntity>();
            if (entity == null || string.IsNullOrEmpty(entity.ItemId) || entity.ItemId == itemId)
                return false;
            foreach (Module01Library.Entry e in Module01Library.All)
                if (e.ItemId == entity.ItemId)
                    return true;
            return false;
        }

        /// <summary>
        /// Los objetos que llevan una malla de <paramref name="model"/> sin ser una instancia
        /// suelta de ese FBX: las botas rojas vienen <b>dentro</b> del prefab de decoración del
        /// garaje. Solo los de más arriba, para no contar dos veces un objeto y su hijo.
        /// </summary>
        /// <summary>
        /// La copia del modelo de exhibición que se pone en la mesa cuando el arte no lo trae. Un hijo de un
        /// FBX («fbx#hijo», E02) no se instancia como prefab: traería el FBX entero; va solo esa parte, suelta.
        /// </summary>
        public static GameObject InstantiateDisplay(GameObject display) =>
            display.transform.parent == null
                ? (GameObject)PrefabUtility.InstantiatePrefab(display)
                : Object.Instantiate(display);

        private static List<GameObject> MeshOwners(string model, GameObject spawned)
        {
            var owners = new List<GameObject>();
            foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (mf.sharedMesh != null && AssetDatabase.GetAssetPath(mf.sharedMesh) == model
                    && (spawned == null || !mf.transform.IsChildOf(spawned.transform)))
                    owners.Add(mf.gameObject);
            owners.RemoveAll(g => owners.Exists(o => o != g && g.transform.IsChildOf(o.transform)));
            return owners;
        }

        private static void RemoveSpawnedCopy(GameObject spawned, string id)
        {
            if (spawned == null)
                return;
            foreach (WorldObjectTaskEntity copy in spawned.GetComponentsInChildren<WorldObjectTaskEntity>(true))
                if (copy.Id.Value == id)
                {
                    Debug.Log($"[Module01] '{id}' se pulsa ya sobre el objeto del artista; fuera la copia instanciada.");
                    Undo.DestroyObjectImmediate(copy.gameObject);
                }
        }

        /// <summary>
        /// De todas las piezas que comparten modelo, se queda con las que forman <b>un montón</b>:
        /// las que están a menos de <see cref="MismoMonton"/> de alguna de sus compañeras.
        /// <para>
        /// Agrupar por FBX es lo que hace que las dos Crocs, las dos coderas o los cuatro zapatos
        /// sean <b>un</b> elemento, y eso está bien: un par se elige entero. Pero agrupaba sin
        /// mirar la distancia, y el artista hace las variantes deterioradas a partir del mismo
        /// FBX. Resultado (PO, 2026-10-29): el <c>Casco certificado dañado</c> colgaba dentro de
        /// <c>E01_helmet_ok</c>, las <c>gafas_deportivas dañadas</c> dentro de P06, y un segundo
        /// chaleco <b>a 9,74 m</b> dentro de O02 —por eso su caja medía 8,84 m y bloqueaba el rayo
        /// desde medio garaje—. Dos peligros del Excel acabaron apagados y fuera de la partida.
        /// </para>
        /// <para>
        /// Un par de zapatos está a 10-15 cm; una variante del mismo modelo, en otro mueble.
        /// Medio metro separa las dos cosas sin ambigüedad. Lo que queda fuera del montón
        /// <b>no se toca</b>: se queda donde el artista lo puso, y si es otro elemento del
        /// catálogo su propia entrada lo recogerá.
        /// </para>
        /// </summary>
        private static List<GameObject> SoloLasDelMismoMonton(List<GameObject> pieces, GameObject semilla)
        {
            if (pieces.Count <= 1)
                return pieces;

            var monton = new List<GameObject> { semilla };
            bool crecio = true;
            while (crecio)
            {
                crecio = false;
                foreach (GameObject g in pieces)
                {
                    if (monton.Contains(g) || !TryBox(g, out Bounds b))
                        continue;
                    foreach (GameObject dentro in monton)
                    {
                        if (!TryBox(dentro, out Bounds otra))
                            continue;
                        if (Vector3.Distance(b.center, otra.center) > MismoMonton)
                            continue;
                        monton.Add(g);
                        crecio = true;
                        break;
                    }
                }
            }

            if (monton.Count != pieces.Count)
                Debug.Log($"[Module01] '{pieces[0].name}': {pieces.Count - monton.Count} pieza(s) del mismo " +
                          "modelo quedan fuera por estar lejos; no son parte de este elemento.");
            return monton;
        }

        /// <summary>
        /// Por qué pieza empieza el montón: la que <b>ya es</b> este elemento —lleva su entidad o
        /// su nombre del Excel— y, si no hay ninguna, la primera. Empezar por la primera por
        /// nombre metía al casco bueno dentro de la variante dañada del artista.
        /// </summary>
        private static GameObject Semilla(List<GameObject> pieces, Module01Library.Entry e)
        {
            // Primero las de más fuera: si dos piezas comparten nombre y una cuelga de la otra —las
            // Crocs, las dos «H04_sandals» (2026-10-29)—, sembrar por la de dentro daba la vuelta al
            // par: la entidad acababa en la Croc espejada y la otra se quedaba sin clic.
            List<GameObject> fuera = pieces.Where(g => !pieces.Exists(o => o != g && g.transform.IsChildOf(o.transform))).ToList();
            string nombre = e.LibraryId + "_" + e.ItemId;
            foreach (GameObject g in fuera.Concat(pieces))
                if (g.name == nombre)
                    return g;
            foreach (GameObject g in pieces)
            {
                WorldObjectTaskEntity ent = g.GetComponent<WorldObjectTaskEntity>();
                if (ent != null && ent.ItemId == e.ItemId)
                    return g;
            }
            return pieces[0];
        }

        /// <summary>
        /// Lo que separa «un par» de «otra copia»: un par de zapatos está a 10-15 cm; una variante
        /// del mismo modelo, en otro mueble.
        /// </summary>
        private const float MismoMonton = 0.5f;

        private static bool TryBox(GameObject go, out Bounds box)
        {
            box = default;
            Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
            if (rs.Length == 0)
                return false;
            box = rs[0].bounds;
            foreach (Renderer r in rs)
                box.Encapsulate(r.bounds);
            return true;
        }

        private static void Tag(GameObject go, string id, string itemId)
        {
            // El collider se reajusta SIEMPRE, no solo cuando falta: al recibir un garaje
            // nuevo el objeto cambia de escala y de sitio, y un collider heredado del
            // garaje anterior deja el clic desplazado respecto a lo que se ve.
            BoxCollider box = Module01EditorComponents.Ensure<BoxCollider>(go);
            FitCollider(go, box);

            // Los colliders de los hijos se apagan: con dos volúmenes solapados gana el
            // que el raycast toque primero, que no siempre es el que lleva la entidad. Los que
            // traiga el propio objeto se quitan: apagados seguirían siendo «su» collider para
            // GetComponent, con una caja vacía (le pasaba al casco retro del decorado).
            foreach (Collider other in go.GetComponentsInChildren<Collider>(true))
            {
                if (other == box)
                    continue;
                if (other.gameObject == go)
                    Undo.DestroyObjectImmediate(other);
                else
                    other.enabled = false;
            }

            // Lo que se inspecciona viaja al pedestal y se delinea: agrupado estático no puede.
            Module01EditorComponents.ClearBatchingStatic(go);

            bool wasActive = go.activeSelf;
            go.SetActive(false);
            WorldObjectTaskEntity entity = Module01EditorComponents.Ensure<WorldObjectTaskEntity>(go);
            entity.Configure(new EntityId(id), itemId);
            go.SetActive(wasActive);

            NombrarComoElExcel(go, itemId);
        }

        /// <summary>
        /// Renombra el objeto de la escena con el <b>ID del Excel</b> delante:
        /// <c>H02_helmet_damaged</c>, <c>E01_helmet_ok</c>.
        /// <para>
        /// Pedido por la PO el 2026-10-29: «cambiar los nombres de la escena para que sean
        /// iguales al Excel, para que sepas cuál es cuál». En la jerarquía había
        /// <c>casco 1</c>, <c>bufanda 01</c>, <c>guayya dañado</c> —nombres del artista, con
        /// erratas y sin relación con la hoja—, y hacía falta abrir la biblioteca para saber qué
        /// era cada cosa. Con el ID delante, la jerarquía se ordena sola por categoría: primero
        /// los E, luego los H, luego los O.
        /// </para>
        /// <para>
        /// El <b>nombre del FBX no se toca</b>: ése es del artista y cambiarlo rompería su
        /// siguiente entrega. Esto renombra la instancia en la escena de trabajo, nada más.
        /// </para>
        /// </summary>
        private static void NombrarComoElExcel(GameObject go, string itemId)
        {
            string libraryId = null;
            foreach (Module01Library.Entry e in Module01Library.All)
                if (e.ItemId == itemId) { libraryId = e.LibraryId; break; }
            if (string.IsNullOrEmpty(libraryId))
                return;

            string quiero = libraryId + "_" + itemId;
            if (go.name == quiero)
                return;
            Undo.RecordObject(go, "Nombrar como el Excel");
            go.name = quiero;
        }

        /// <summary>
        /// Borra lo que este script instanció para un elemento cuyo modelo cambió después —el
        /// signo «!» de un elemento que ya tiene FBX, o un FBX que el catálogo cambió—, para que
        /// <see cref="FillMissingEntities"/> lo vuelva a crear con el modelo del catálogo.
        /// <para>
        /// Sin esto la entidad ya existe, <see cref="FillMissingEntities"/> se la salta y el
        /// elemento se queda con el signo aunque 3D haya entregado su modelo. Pasó con la mochila
        /// el 2026-10-27.
        /// </para>
        /// </summary>
        private static void ReplaceOutdatedSpawned()
        {
            GameObject spawned = Find(SpawnedRoot);
            if (spawned == null)
                return;

            Dictionary<string, SafetyItemSO> items = new Dictionary<string, SafetyItemSO>();
            foreach (ZoneSO zone in AllZones())
                foreach (SafetyItemSO item in zone.Items)
                    if (item != null)
                        items[item.ItemId] = item;

            int replaced = 0;
            foreach (WorldObjectTaskEntity entity in
                     spawned.GetComponentsInChildren<WorldObjectTaskEntity>(true))
            {
                // Uno que ya no está en ninguna zona lo borra RemoveOrphanSpawned.
                if (!items.TryGetValue(entity.ItemId, out SafetyItemSO item))
                    continue;

                Object shown = PrefabUtility.GetCorrespondingObjectFromSource(entity.gameObject);
                if (shown == item.DisplayPrefab)
                    continue;

                Debug.Log($"[Module01] '{entity.Id.Value}' cambió de modelo; se vuelve a crear.");
                Undo.DestroyObjectImmediate(entity.gameObject);
                replaced++;
            }

            if (replaced > 0)
                Debug.Log($"[Module01] EPP vueltos a crear con su modelo nuevo: {replaced}.");
        }

        /// <summary>
        /// Toda zona debe tener una entidad por elemento, o nunca se cierra y el módulo
        /// se queda esperando. Lo que el equipo de arte no colocó se crea aquí: el
        /// modelo del catálogo si lo tiene, y si no una primitiva gris.
        /// </summary>
        private static void FillMissingEntities()
        {
            Module01CatalogSO catalog = AssetDatabase.LoadAssetAtPath<Module01CatalogSO>(
                "Assets/_Project/Module01/Data/SO_Module01Catalog.asset");

            HashSet<string> present = new HashSet<string>();
            foreach (WorldObjectTaskEntity e in Object.FindObjectsByType<WorldObjectTaskEntity>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
                present.Add(e.Id.Value);

            GameObject spare = Find(SpawnedRoot) ?? new GameObject(SpawnedRoot);
            GameObject bike = Find("ebike");
            int created = 0;

            List<(ZoneSO Zone, bool OnVehicle)> all = new List<(ZoneSO, bool)>();
            if (catalog != null)
                foreach (ZoneSO z in catalog.Zones) if (z != null) all.Add((z, false));
            // Todos los vehiculos, no solo la bici: la plataforma es zona solo del scooter.
            foreach (ZoneSO z in VehicleProfiles.AllInspectionZones())
                all.Add((z, true));

            foreach ((ZoneSO zone, bool onVehicle) in all)
            {
                for (int i = 0; i < zone.Items.Count; i++)
                {
                    SafetyItemSO item = zone.Items[i];
                    if (item == null)
                        continue;

                    string id = $"module01.{zone.ZoneId}.{item.ItemId}";
                    if (present.Contains(id))
                        continue;

                    GameObject go;
                    if (item.DisplayPrefab != null)
                    {
                        go = InstantiateDisplay(item.DisplayPrefab);
                        go.name = item.ItemId;
                        ScaleToTargetWidth(go, item.ItemId);
                    }
                    else
                    {
                        // Esfera SOLO como volumen de clic: el renderer nace apagado. Lo que
                        // se ve es el signo o el contorno de la pieza, nunca una bola blanca.
                        go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                        go.name = item.ItemId;
                        go.transform.localScale = Vector3.one * 0.15f;
                        foreach (MeshRenderer mr in go.GetComponentsInChildren<MeshRenderer>(true))
                            mr.enabled = false;
                    }

                    if (onVehicle && bike != null)
                    {
                        // Marcador sobre el vehiculo real, repartido a lo largo de el.
                        go.transform.SetParent(bike.transform, false);
                        go.transform.localPosition = new Vector3(0f, 0.4f + i * 0.25f, -0.4f + i * 0.4f);
                    }
                    else
                    {
                        go.transform.SetParent(spare.transform, false);
                        go.transform.position = new Vector3(i * 0.6f, 1.0f, 0f);
                    }

                    if (go.GetComponent<Collider>() == null)
                    {
                        BoxCollider box = go.AddComponent<BoxCollider>();
                        FitCollider(go, box);
                    }

                    bool wasActive = go.activeSelf;
                    go.SetActive(false);
                    WorldObjectTaskEntity entity =
                        Module01EditorComponents.Ensure<WorldObjectTaskEntity>(go);
                    entity.Configure(new EntityId(id), item.ItemId);
                    go.SetActive(wasActive);

                    // Sin modelo, el elemento se señala con el signo «!», igual que los puntos
                    // del vehículo que no tienen pieza propia. Sin esto quedaba una esfera
                    // invisible: clicable pero imposible de encontrar.
                    if (item.DisplayPrefab == null)
                        Module01VehicleStaging.BuildMarker(entity);

                    present.Add(id);
                    created++;
                }
            }

            Debug.Log($"[Module01] Entidades creadas para completar las zonas: {created}.");
        }

        /// <summary>
        /// Lo más grande, en metros de mundo, que sigue pulsándose por su caja. La caja de un
        /// objeto pequeño es casi el objeto, y con su engorde (<see cref="MinClickThickness"/>)
        /// las gafas, el cable o un cordón se atinan; en uno grande la caja abarca aire.
        /// </summary>
        private const float SmallItem = .16f;

        /// <summary>
        /// Cada EPP se pulsa por su <b>forma</b> y no por su caja, salvo los pequeños que no
        /// tocan a nadie (PO, 2026-10-28).
        /// <para>
        /// La caja de un objeto abierto abarca aire: la del candado de cable envolvía el candado
        /// suelto que el artista dejó dentro de la espiral, que no había forma de pulsar, y la
        /// chaqueta, los pantalones de pie o las rodilleras se comían el clic de lo de detrás.
        /// Medido desde cada parada: doce elementos con menos del 70 % alcanzable.
        /// </para>
        /// <para>
        /// La forma son <c>MeshCollider</c> no convexos en cada pieza, con la malla del FBX: sin
        /// mallas nuevas. Esas mallas no son legibles, y PhysX solo las cocina en el build si el
        /// collider tiene escala uniforme y opciones por defecto; una pieza con escala no uniforme
        /// o negativa lleva una caja ajustada solo a ella. El objeto que lleva la entidad conserva
        /// siempre un collider propio (lo exige la entidad y lo leen la ayuda y los tests): si su
        /// malla va en hijos, su caja se ajusta a la pieza mayor.
        /// </para>
        /// <para>
        /// Se recalcula desde cero en cada pasada —primero todos con caja— porque los vecinos de
        /// un elemento cambian cuando el artista o la colocación lo mueven.
        /// </para>
        /// </summary>
        public static void FitClickShapes()
        {
            var entities = new List<WorldObjectTaskEntity>();
            foreach (WorldObjectTaskEntity e in Object.FindObjectsByType<WorldObjectTaskEntity>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (e.Id.Value.StartsWith("module01.") && !e.ItemId.StartsWith("point_")
                    && e.GetComponentInChildren<MeshFilter>(true) != null)
                    entities.Add(e);

            var boxes = new Dictionary<WorldObjectTaskEntity, BoxCollider>();
            foreach (WorldObjectTaskEntity e in entities)
            {
                BoxCollider box = Module01EditorComponents.Ensure<BoxCollider>(e.gameObject);
                box.enabled = true;
                FitCollider(e.gameObject, box);
                foreach (Collider other in e.GetComponentsInChildren<Collider>(true))
                    if (other != box)
                        other.enabled = false;
                boxes[e] = box;
            }
            Physics.SyncTransforms();

            // Se decide con todas las cajas puestas y luego se cambia: quitar la caja de uno a
            // mitad de la pasada dejaría a sus vecinos comparándose con una caja destruida.
            var needShape = new List<WorldObjectTaskEntity>();
            foreach (WorldObjectTaskEntity e in entities)
            {
                Vector3 size = boxes[e].bounds.size;
                bool small = Mathf.Max(size.x, size.y, size.z) <= SmallItem;
                if (!small || entities.Exists(o => o != e && Overlap(boxes[e], boxes[o])))
                    needShape.Add(e);
            }

            int meshes = 0, pieceBoxes = 0;
            foreach (WorldObjectTaskEntity e in needShape)
            {
                BoxCollider box = boxes[e];
                List<MeshFilter> pieces = new List<MeshFilter>();
                foreach (MeshFilter mf in e.GetComponentsInChildren<MeshFilter>(false))
                    if (mf.sharedMesh != null && mf.TryGetComponent(out Renderer r) && r.enabled)
                        pieces.Add(mf);
                if (pieces.Count == 0)
                    continue;

                // La pieza que lleva el collider de la entidad: la del propio objeto, o si su
                // malla va en hijos —el candado, el kit— la mayor, con la caja del objeto
                // ajustada solo a ella.
                MeshFilter hostPiece = pieces.Find(mf => mf.gameObject == e.gameObject)
                    ?? pieces.OrderByDescending(mf => Volume(mf.GetComponent<Renderer>().bounds)).First();

                foreach (MeshFilter mf in pieces)
                {
                    if (mf == hostPiece)
                        continue;
                    if (PuedeSerForma(mf)) { Shape(mf); meshes++; }
                    else { PieceBox(mf); pieceBoxes++; }
                }

                if (hostPiece.gameObject == e.gameObject && PuedeSerForma(hostPiece))
                {
                    Shape(hostPiece);
                    meshes++;
                    // Después de la forma: la entidad exige un collider y no deja quitar el
                    // único. Sin la caja, el del objeto es el que devuelve GetComponent<Collider>().
                    Undo.DestroyObjectImmediate(box);
                }
                else
                {
                    FitCollider(e.gameObject, box, new[] { hostPiece.GetComponent<Renderer>() });
                    pieceBoxes++;
                }
            }

            Debug.Log($"[Module01] Clic por la forma: {needShape.Count} EPP ({meshes} piezas por su malla, "
                      + $"{pieceBoxes} por su propia caja); {entities.Count - needShape.Count} pequeños y sueltos con su caja.");
        }

        /// <summary>
        /// Si una pieza puede llevar el clic por su <b>forma</b>: escala uniforme —con escala no
        /// uniforme PhysX no cocina la malla en el build— y malla <b>legible</b>.
        /// <para>
        /// Lo de legible faltaba, y costó la suite entera de PlayMode: un <c>MeshCollider</c> no
        /// convexo necesita leer los vértices, y <c>Casco certificado.fbx</c> viene sin
        /// «Read/Write Enabled». En el editor no se nota; en Play lanza
        /// <i>«Not allowed to access vertices on mesh»</i> en el primer fotograma y se lleva por
        /// delante el recorrido (PO, 2026-10-29: «no sirve el botón de la estación anterior» —
        /// no era el botón, era esto).
        /// </para>
        /// <para>
        /// Sin malla legible se cae a la caja de la pieza, que es peor de precisión pero
        /// funciona. Marcar los FBX como legibles costaría el doble de memoria por malla en
        /// Quest, así que la caja es el canje correcto mientras no haga falta más.
        /// </para>
        /// </summary>
        private static bool PuedeSerForma(MeshFilter piece)
        {
            if (!UniformScale(piece.transform))
                return false;
            if (piece.sharedMesh == null)
                return false;
            if (!piece.sharedMesh.isReadable)
            {
                Debug.LogWarning($"[Module01] La malla '{piece.sharedMesh.name}' no es legible: " +
                                 $"'{piece.name}' se pulsa por su caja. Para pulsar por la forma, " +
                                 "marcar «Read/Write Enabled» en su FBX.");
                return false;
            }
            return true;
        }

        /// <summary>La malla misma, para las piezas con escala uniforme (ver <see cref="FitClickShapes"/>).</summary>
        private static void Shape(MeshFilter piece)
        {
            MeshCollider shape = Module01EditorComponents.Ensure<MeshCollider>(piece.gameObject);
            shape.sharedMesh = piece.sharedMesh;
            shape.convex = false;
            // Las opciones por defecto: con otras, PhysX ya no cocina la malla no legible en el build.
            shape.cookingOptions = MeshColliderCookingOptions.CookForFasterSimulation
                                   | MeshColliderCookingOptions.EnableMeshCleaning
                                   | MeshColliderCookingOptions.WeldColocatedVertices
                                   | MeshColliderCookingOptions.UseFastMidphase;
            shape.enabled = true;
        }

        /// <summary>
        /// Una caja ajustada a la pieza sola, girada con ella: con escala no uniforme la malla no
        /// se cocina en el build, pero la caja de un zapato sigue siendo casi el zapato.
        /// </summary>
        private static void PieceBox(MeshFilter piece)
        {
            BoxCollider box = Module01EditorComponents.Ensure<BoxCollider>(PositiveHolder(piece.transform));
            box.enabled = true;
            FitCollider(box.gameObject, box, new[] { piece.GetComponent<Renderer>() });
        }

        private const string MirrorHolder = "clic";

        /// <summary>
        /// Dónde va la caja de una pieza: en ella, o si el artista la espejó (el zapato izquierdo,
        /// escala −1) en un hijo que deshace el espejo. Una caja con escala negativa funciona, pero
        /// PhysX avisa en la consola cada vez que se carga la escena.
        /// </summary>
        private static GameObject PositiveHolder(Transform piece)
        {
            Vector3 s = piece.lossyScale;
            Transform holder = piece.Find(MirrorHolder);
            if (s.x > 0f && s.y > 0f && s.z > 0f)
            {
                if (holder != null)
                    Undo.DestroyObjectImmediate(holder.gameObject);
                return piece.gameObject;
            }
            if (holder == null)
            {
                holder = new GameObject(MirrorHolder).transform;
                Undo.RegisterCreatedObjectUndo(holder.gameObject, "Caja de la pieza espejada");
                holder.SetParent(piece, false);
            }
            holder.localPosition = Vector3.zero;
            holder.localRotation = Quaternion.identity;
            holder.localScale = new Vector3(Mathf.Sign(s.x), Mathf.Sign(s.y), Mathf.Sign(s.z));
            // La caja vieja de la propia pieza, la de antes de esto, fuera.
            if (piece.TryGetComponent(out BoxCollider old))
                Undo.DestroyObjectImmediate(old);
            return holder.gameObject;
        }

        private static float Volume(Bounds b) => b.size.x * b.size.y * b.size.z;

        private static bool Overlap(BoxCollider a, BoxCollider b) =>
            a.bounds.Intersects(b.bounds)
            && Physics.ComputePenetration(a, a.transform.position, a.transform.rotation,
                                          b, b.transform.position, b.transform.rotation, out _, out float depth)
            && depth > .005f;

        private static bool UniformScale(Transform t)
        {
            Vector3 s = t.lossyScale;
            if (s.x <= 0f || s.y <= 0f || s.z <= 0f)
                return false;
            return Mathf.Abs(s.x - s.y) <= s.x * .01f && Mathf.Abs(s.y - s.z) <= s.y * .01f;
        }

        /// <summary>
        /// Grosor mínimo de un lado del collider, en metros de mundo. La guaya y el teléfono
        /// son láminas de 2 cm: de canto no se ven y el clic falla por un par de milímetros,
        /// que es la mitad del «se hace clic en la nada». Un objeto plano sigue viéndose
        /// plano; lo que se engorda es solo su volumen de acierto.
        /// </summary>
        private const float MinClickThickness = .06f;

        /// <summary>
        /// Ajusta el collider al volumen visible, que los FBX no traen uno.
        /// <para>
        /// Las ocho esquinas de cada renderer se pasan a espacio local <b>antes</b> de
        /// encerrarlas. Tomar <c>bounds.size</c> del mundo y metérselo a <c>box.size</c>,
        /// que es local, deja el collider descolocado en cuanto el objeto tiene escala —y
        /// los objetos que coloca el equipo de arte la tienen casi siempre.
        /// </para>
        /// </summary>
        private static void FitCollider(GameObject go, BoxCollider box) =>
            FitCollider(go, box, go.GetComponentsInChildren<Renderer>(true));

        private static void FitCollider(GameObject go, BoxCollider box, Renderer[] renderers)
        {
            if (renderers.Length == 0)
                return;

            Bounds local = new Bounds();
            bool first = true;
            foreach (Renderer r in renderers)
            {
                // La caja de la propia malla, en su espacio, y no la del mundo: la del mundo de
                // una pieza girada es mucho mayor que la pieza, y el collider que sale de ella
                // tapaba lo de detrás. Medido: las rodilleras, giradas 285°, se comían el clic de
                // las coderas (PO, 2026-10-28).
                Bounds b = MeshBounds(r);
                for (int k = 0; k < 8; k++)
                {
                    Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3(
                        (k & 1) == 0 ? -1 : 1,
                        (k & 2) == 0 ? -1 : 1,
                        (k & 4) == 0 ? -1 : 1));
                    Vector3 p = go.transform.InverseTransformPoint(r.transform.TransformPoint(corner));
                    if (first) { local = new Bounds(p, Vector3.zero); first = false; }
                    else local.Encapsulate(p);
                }
            }
            if (first)
                return;

            box.center = local.center;

            // El mínimo se expresa en mundo, así que se traduce a local por la escala del
            // objeto: si no, en un objeto diminuto el engorde se lo come la escala.
            Vector3 scale = go.transform.lossyScale;
            Vector3 size = local.size;
            size.x = Mathf.Max(size.x, MinClickThickness / Mathf.Max(Mathf.Abs(scale.x), 1e-4f));
            size.y = Mathf.Max(size.y, MinClickThickness / Mathf.Max(Mathf.Abs(scale.y), 1e-4f));
            size.z = Mathf.Max(size.z, MinClickThickness / Mathf.Max(Mathf.Abs(scale.z), 1e-4f));
            box.size = size;
        }

        /// <summary>La caja de la malla en el espacio del renderer; sin malla, la del mundo pasada a él.</summary>
        private static Bounds MeshBounds(Renderer r)
        {
            if (r is SkinnedMeshRenderer skinned)
                return skinned.localBounds;
            MeshFilter filter = r.GetComponent<MeshFilter>();
            if (filter != null && filter.sharedMesh != null)
                return filter.sharedMesh.bounds;
            Bounds world = r.bounds;
            return new Bounds(r.transform.InverseTransformPoint(world.center),
                              r.transform.InverseTransformVector(world.size));
        }

        /// <summary>
        /// Borra las entidades que este script creó para elementos que ya no están en
        /// ninguna zona. Si no, apagar un elemento del catálogo deja su cubo gris en el
        /// garaje: clicable, mudo —no pertenece a ninguna zona— y confuso.
        /// </summary>
        private static void RemoveOrphanSpawned()
        {
            GameObject spawned = Find(SpawnedRoot);
            if (spawned == null)
                return;

            HashSet<string> wanted = new HashSet<string>();
            foreach (ZoneSO zone in AllZones())
                foreach (SafetyItemSO item in zone.Items)
                    if (item != null)
                        wanted.Add($"module01.{zone.ZoneId}.{item.ItemId}");

            int removed = 0;
            foreach (WorldObjectTaskEntity entity in
                     spawned.GetComponentsInChildren<WorldObjectTaskEntity>(true))
            {
                if (wanted.Contains(entity.Id.Value))
                    continue;
                Debug.Log($"[Module01] Borrada la entidad huerfana '{entity.Id.Value}'.");
                Undo.DestroyObjectImmediate(entity.gameObject);
                removed++;
            }

            if (removed > 0)
                Debug.Log($"[Module01] Entidades huerfanas borradas: {removed}.");
        }

        private static IEnumerable<ZoneSO> AllZones()
        {
            Module01CatalogSO catalog = AssetDatabase.LoadAssetAtPath<Module01CatalogSO>(
                "Assets/_Project/Module01/Data/SO_Module01Catalog.asset");
            if (catalog != null)
                foreach (ZoneSO zone in catalog.Zones)
                    if (zone != null)
                        yield return zone;

            foreach (ZoneSO zone in VehicleProfiles.AllInspectionZones())
                yield return zone;
        }

        /// <summary>
        /// Busca por nombre <b>sin los espacios de los bordes</b>.
        /// <para>
        /// El v9 entrega el pantalon ajustado doblado como <c>"jean_ajustado_doblado "</c>, con
        /// un espacio al final. Comparando el nombre tal cual, ese EPP se queda sin entidad y
        /// lo unico que se ve es un aviso en la consola: un caracter invisible no puede decidir
        /// si un elemento entra al ejercicio.
        /// </para>
        /// </summary>
        private static GameObject Find(string name)
        {
            string wanted = name.Trim();
            foreach (GameObject go in Object.FindObjectsByType<GameObject>(
                         FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (go.name.Trim() == wanted)
                    return go;
            return null;
        }
    }
}
