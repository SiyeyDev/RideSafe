using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Da versiones ligeras a los modelos pesados de CITY PARTE 1 para cuando están lejos. Trabaja sobre la copia que
/// Unity prepara al compilar o al entrar en Play: la escena y los modelos de arte no cambian en disco.
/// </summary>
internal sealed class CityLodProcessor : IProcessSceneWithReport
{
    private const int MinTriangles = 800;
    private const int MinSubMeshTriangles = 100;
    // Alto en pantalla a partir del cual se usa cada versión, y fracción de triángulos que conserva.
    private const float FirstSwitch = 0.2f, SecondSwitch = 0.07f, Hidden = 0.008f;
    private const float FirstDetail = 0.4f, SecondDetail = 0.12f;
    private const float FoliageFirstDetail = 0.6f, FoliageSecondDetail = 0.3f; // Las hojas recortadas se pelan antes.

    private const float BuildingSize = 11f; // Metros en diagonal.
    // Las fachadas se deforman enseguida: versión única, solo de lejos, y nada en las que ya son sencillas.
    private const int MinBuildingTriangles = 2500;
    private const float BuildingDetail = 0.6f;

    private static readonly Dictionary<(Mesh, int), Mesh> Cache = new Dictionary<(Mesh, int), Mesh>();

    public int callbackOrder => -100; // Antes de que Unity combine las mallas estáticas.

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (scene.path != M02CoreBuild.CityPath)
            return;
        MeshRenderer[] heavy = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<MeshRenderer>(true))
            .Where(IsHeavy).ToArray();
        foreach (MeshRenderer renderer in heavy)
            AddLods(renderer);
        Debug.Log("[CityLod] " + heavy.Length + " objetos con versiones ligeras, " + Cache.Count + " mallas");
    }

    private static bool IsHeavy(MeshRenderer renderer) =>
        renderer.enabled && renderer.TryGetComponent(out MeshFilter filter) && filter.sharedMesh != null
        && renderer.sharedMaterials.Length == filter.sharedMesh.subMeshCount && renderer.sharedMaterials.All(m => m != null)
        && renderer.GetComponentInParent<LODGroup>(true) == null && Triangles(filter.sharedMesh) >= (IsBuilding(renderer) ? MinBuildingTriangles : MinTriangles);

    private static bool IsBuilding(MeshRenderer renderer) =>
        renderer.bounds.size.magnitude > BuildingSize && !renderer.sharedMaterials.Any(IsFoliage);

    private static long Triangles(Mesh mesh)
    {
        long indices = 0;
        for (int i = 0; i < mesh.subMeshCount; i++)
            indices += mesh.GetIndexCount(i);
        return indices / 3;
    }

    private static void AddLods(MeshRenderer near)
    {
        LOD full = new LOD(IsBuilding(near) ? SecondSwitch : FirstSwitch, new Renderer[] { near });
        LOD far = new LOD(Hidden, new Renderer[] { AddVersion(near, 2) });
        LOD[] lods = IsBuilding(near)
            ? new[] { full, far }
            : new[] { full, new LOD(SecondSwitch, new Renderer[] { AddVersion(near, 1) }), far };
        var group = near.gameObject.AddComponent<LODGroup>();
        group.SetLODs(lods);
        group.RecalculateBounds();
    }

    private static MeshRenderer AddVersion(MeshRenderer near, int level)
    {
        var version = new GameObject("Lod" + level) { layer = near.gameObject.layer };
        version.transform.SetParent(near.transform, false);
        version.AddComponent<MeshFilter>().sharedMesh = Reduce(near, level);
        var renderer = version.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = near.sharedMaterials;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = near.receiveShadows;
        renderer.lightProbeUsage = near.lightProbeUsage;
        renderer.reflectionProbeUsage = near.reflectionProbeUsage;
        renderer.renderingLayerMask = near.renderingLayerMask;
        renderer.lightmapIndex = near.lightmapIndex;
        renderer.lightmapScaleOffset = near.lightmapScaleOffset;
        GameObjectUtility.SetStaticEditorFlags(version, GameObjectUtility.GetStaticEditorFlags(near.gameObject));
        return renderer;
    }

    private static Mesh Reduce(MeshRenderer near, int level)
    {
        Mesh source = near.GetComponent<MeshFilter>().sharedMesh;
        if (Cache.TryGetValue((source, level), out Mesh cached) && cached != null)
            return cached;

        Mesh readable = Readable(source);
        var triangles = new List<int[]>();
        for (int i = 0; i < readable.subMeshCount; i++)
            triangles.Add(ReduceSubMesh(readable, i, Detail(near, near.sharedMaterials[i], level)));
        Mesh reduced = Compact(readable, triangles);
        reduced.name = source.name + "_Lod" + level;
        Object.DestroyImmediate(readable);
        Cache[(source, level)] = reduced;
        return reduced;
    }

    // El vidrio de las casas comparte cola transparente con las hojas, pero no es follaje.
    private static bool IsFoliage(Material material) =>
        (material.IsKeywordEnabled("_ALPHATEST_ON") || material.renderQueue >= (int)RenderQueue.AlphaTest)
        && material.name.IndexOf("glass", System.StringComparison.OrdinalIgnoreCase) < 0;

    private static float Detail(MeshRenderer near, Material material, int level)
    {
        if (IsFoliage(material))
            return level == 1 ? FoliageFirstDetail : FoliageSecondDetail;
        if (IsBuilding(near))
            return BuildingDetail;
        return level == 1 ? FirstDetail : SecondDetail;
    }

    /// <summary>Copia en memoria: los modelos se importan sin lectura y no hay que tocar sus ajustes.</summary>
    private static Mesh Readable(Mesh source)
    {
        Mesh copy = Object.Instantiate(source);
        var serialized = new SerializedObject(copy);
        serialized.FindProperty("m_IsReadable").boolValue = true;
        serialized.ApplyModifiedPropertiesWithoutUndo();
        return copy;
    }

    private static int[] ReduceSubMesh(Mesh mesh, int subMesh, float detail)
    {
        int[] original = mesh.GetTopology(subMesh) == MeshTopology.Triangles ? mesh.GetTriangles(subMesh) : new int[0];
        if (original.Length / 3 < MinSubMeshTriangles)
            return original;

        // Cada submesh por separado: GenerateMeshLods cierra Unity si alguno está vacío.
        Mesh part = Compact(mesh, new List<int[]> { original }, out List<int> vertices);
        MeshLodUtility.GenerateMeshLods(part, -1);
        int[] best = original;
        for (int lod = 1; lod < part.lodCount; lod++)
        {
            int[] candidate = part.GetTriangles(0, lod, true);
            if (candidate.Length < original.Length * detail * 0.6f)
                break; // Se pasaría de simple.
            best = candidate.Select(i => vertices[i]).ToArray();
        }
        Object.DestroyImmediate(part);
        return best;
    }

    private static Mesh Compact(Mesh source, List<int[]> subMeshes) => Compact(source, subMeshes, out _);

    /// <summary>Malla con solo los vértices que usan esos triángulos.</summary>
    private static Mesh Compact(Mesh source, List<int[]> subMeshes, out List<int> vertices)
    {
        var order = new List<int>();
        var index = new Dictionary<int, int>();
        foreach (int vertex in subMeshes.SelectMany(t => t))
        {
            if (index.ContainsKey(vertex))
                continue;
            index[vertex] = order.Count;
            order.Add(vertex);
        }

        T[] Pick<T>(T[] values) => values.Length == 0 ? values : order.Select(i => values[i]).ToArray();
        var mesh = new Mesh
        {
            indexFormat = order.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16,
            vertices = Pick(source.vertices), normals = Pick(source.normals), tangents = Pick(source.tangents),
            colors32 = Pick(source.colors32), uv = Pick(source.uv), uv2 = Pick(source.uv2), uv3 = Pick(source.uv3),
            subMeshCount = subMeshes.Count
        };
        for (int i = 0; i < subMeshes.Count; i++)
            mesh.SetTriangles(subMeshes[i].Select(v => index[v]).ToArray(), i);
        mesh.RecalculateBounds();
        vertices = order;
        return mesh;
    }
}
