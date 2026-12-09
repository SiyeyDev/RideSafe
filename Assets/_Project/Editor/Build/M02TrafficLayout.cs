using UnityEngine;

/// <summary>
/// Trazado del tráfico de ambiente de M02_Core, medido sobre CITY PARTE 1. Carriles de un solo sentido, por la
/// derecha y en circuito cerrado: un carril sin salida deja una fila de carros parados.
/// </summary>
internal static class M02TrafficLayout
{
    public const float RoadHeight = -0.06f;
    public const float SidewalkWidth = 0.8f;
    private const float AvenueKmh = 35f;
    private const float ResidentialKmh = 20f;
    private const float CitySidewalk = 0.04f;
    private const float ResidentialSidewalk = 0.112f;

    // Plan por defecto del paquete. Los peatones del 2 cruzan la calle este-oeste y los del 3 la norte-sur.
    public const int NorthSouthCars = 0, EastWestCars = 1, CrossEastWest = 2, CrossNorthSouth = 3;

    public static readonly Lane North = new Lane("North", AvenueKmh, -106.5f, -68.5f, -106.5f, 20.8f);
    public static readonly Lane[] Lanes =
    {
        North,
        new Lane("WestLoop", AvenueKmh, -114.6f, 36.2f, -198f, 36.2f, -207f, 34f, -212f, 27f, -212f, -74f, -209f, -81f,
            -202f, -84f, -116.5f, -84f),
        new Lane("AvenueEast", AvenueKmh, -90.5f, -84f, 100f, -84f),
        // Por la misma línea que las flechas de la ruta: los carros esperan detrás del usuario en vez de rozarlo.
        new Lane("AvenueWest", AvenueKmh, 100f, -78f, -90.5f, -78f),
        new Lane("ResidentialOut", ResidentialKmh, 108.7f, -93.5f, 109f, -125f, 109f, -142f, 110.5f, -150f, 116f, -160f,
            121.5f, -165f, 132f, -171.7f, 145f, -176.3f, 152f, -178f, 225f, -178.3f),
        new Lane("ResidentialBack", ResidentialKmh, 225f, -178.3f, 240f, -175.5f, 250f, -167f, 253.5f, -155f, 251.8f, -138f, 245.5f, -128f,
            236f, -124.6f, 150f, -125.5f, 135f, -125.5f, 125f, -123.5f, 119.8f, -118f, 118.3f, -110f, 118.3f, -93.5f)
    };

    public static readonly Junction[] Junctions =
    {
        new Junction("AvenueCorner", -104f, -81f, 15.5f),
        new Junction("SignalCorner", -102.5f, 31.7f, 14f),
        new Junction("ResidentialCorner", 110f, -84f, 14f)
    };

    // Esquinas del cruce con semáforo, por el lado libre de los postes.
    private static readonly Vector2 NW = new Vector2(-112.6f, 39.7f), NE = new Vector2(-92.6f, 39.7f);
    private static readonly Vector2 SW = new Vector2(-112.6f, 23.3f), SE = new Vector2(-92.6f, 23.3f);

    public static readonly Crossing[] Crossings =
    {
        new Crossing("Crossing_North", NW, NE, CrossNorthSouth),
        new Crossing("Crossing_South", SW, SE, CrossNorthSouth),
        new Crossing("Crossing_West", SW, NW, CrossEastWest),
        new Crossing("Crossing_East", SE, NE, CrossEastWest)
    };

    private static readonly Walk[] SignalWalks =
    {
        new Walk("NW_North", CitySidewalk, NW.x, NW.y, -112.6f, 85f),
        new Walk("NW_West", CitySidewalk, NW.x, NW.y, -160f, 39.7f),
        new Walk("NE_North", CitySidewalk, NE.x, NE.y, -92.6f, 85f),
        new Walk("NE_East", CitySidewalk, NE.x, NE.y, -50f, 39.7f),
        new Walk("SW_South", CitySidewalk, SW.x, SW.y, -113.4f, 21.5f, -113.4f, -65f),
        new Walk("SW_West", CitySidewalk, SW.x, SW.y, -160f, 22.8f),
        new Walk("SE_South", CitySidewalk, SE.x, SE.y, -92f, 22f, -92f, 20f, -92.5f, 15f, -92.5f, -68f, -88f, -71.5f),
        new Walk("SE_East", CitySidewalk, SE.x, SE.y, -50f, 23f)
    };

    private static readonly Walk[] AvenueWalks =
    {
        new Walk("Avenue_North", CitySidewalk, -88f, -71.5f, 100f, -71.5f),
        new Walk("Avenue_South", CitySidewalk, -88f, -89.2f, 96f, -89.2f, 101.5f, -95f)
    };

    // Pasa 3 m delante del punto de salida: el usuario ve gente desde el principio.
    private static readonly Walk[] HomeWalks = { new Walk("Home", ResidentialSidewalk, 152f, -184f, 214f, -184f) };

    private static readonly Walk[] ResidentialWalks =
    {
        new Walk("Residential_Link", CitySidewalk, 101.5f, -95f, 101.5f, -105f),
        new Walk("Residential_South", ResidentialSidewalk, 101.5f, -105f, 101.5f, -140f, 104f, -152f, 112.4f, -166.5f,
            127.4f, -177f, 145f, -183f, 152f, -184f),
        new Walk("Residential_North", ResidentialSidewalk, 135f, -115.4f, 225f, -115.2f, 235f, -116.3f, 243f, -119.5f)
    };

    /// <summary>Cada zona reserva su gente: con un solo cupo se juntaban todos en la avenida.</summary>
    public static readonly Crowd[] Crowds =
    {
        new Crowd("HomePedestrians", 6, HomeWalks),
        new Crowd("ResidentialPedestrians", 10, ResidentialWalks),
        new Crowd("AvenuePedestrians", 22, AvenueWalks),
        new Crowd("SignalPedestrians", 24, SignalWalks)
    };

    public const float LampSpacing = 0.291f;
    public const float LampSize = 0.22f;
    public const float PedestrianLampSize = 0.34f;

    // Lámpara roja de cada cabeza de los semáforos del arte; las otras dos van debajo.
    public static readonly Lamp[] CarLamps =
    {
        new Lamp(new Vector3(-96.651f, 5.485f, 40.747f), Vector3.back, NorthSouthCars),
        new Lamp(new Vector3(-95.148f, 5.741f, 40.747f), Vector3.back, NorthSouthCars),
        new Lamp(new Vector3(-93.143f, 5.741f, 24.198f), Vector3.left, EastWestCars),
        new Lamp(new Vector3(-93.143f, 5.485f, 25.701f), Vector3.left, EastWestCars)
    };

    public static readonly Lamp[] PedestrianLamps =
    {
        new Lamp(new Vector3(-112.067f, 2.703f, 22.157f), Vector3.forward, CrossEastWest),
        new Lamp(new Vector3(-111.617f, 2.703f, 21.697f), Vector3.right, CrossNorthSouth),
        new Lamp(new Vector3(-112.329f, 2.803f, 40.802f), Vector3.back, CrossEastWest),
        new Lamp(new Vector3(-111.869f, 2.803f, 41.252f), Vector3.right, CrossNorthSouth)
    };

    /// <summary>Barrio, visto desde arriba (x, z): aquí los carros quietos se quedan parqueados.</summary>
    public static readonly Rect ParkedCarsArea = Rect.MinMaxRect(125f, -400f, 400f, -110f);

    private static Vector3[] Path(float height, params float[] xz)
    {
        var points = new Vector3[xz.Length / 2];
        for (int i = 0; i < points.Length; i++)
            points[i] = new Vector3(xz[i * 2], height, xz[i * 2 + 1]);
        return points;
    }

    public readonly struct Lane
    {
        public readonly string Name;
        public readonly float SpeedKmh;
        public readonly Vector3[] Points;

        public Lane(string name, float speedKmh, params float[] xz)
        {
            Name = name;
            SpeedKmh = speedKmh;
            Points = Path(RoadHeight, xz);
        }
    }

    public readonly struct Walk
    {
        public readonly string Name;
        public readonly Vector3[] Points;

        public Walk(string name, float height, params float[] xz)
        {
            Name = name;
            Points = Path(height, xz);
        }
    }

    public readonly struct Crowd
    {
        public readonly string Name;
        public readonly int Count;
        public readonly Walk[] Walks;

        public Crowd(string name, int count, Walk[] walks)
        {
            Name = name;
            Count = count;
            Walks = walks;
        }
    }

    public readonly struct Crossing
    {
        public readonly string Name;
        public readonly Vector3[] Points;
        public readonly int Group;

        public Crossing(string name, Vector2 from, Vector2 to, int group)
        {
            Name = name;
            Points = Path(RoadHeight, from.x, from.y, to.x, to.y);
            Group = group;
        }
    }

    public readonly struct Junction
    {
        public readonly string Name;
        public readonly Vector3 Center;
        public readonly float Radius;

        public Junction(string name, float x, float z, float radius)
        {
            Name = name;
            Center = new Vector3(x, RoadHeight, z);
            Radius = radius;
        }
    }

    public readonly struct Lamp
    {
        public readonly Vector3 Position;
        public readonly Vector3 Facing;
        public readonly int Group;

        public Lamp(Vector3 position, Vector3 facing, int group)
        {
            Position = position;
            Facing = facing;
            Group = group;
        }
    }
}
