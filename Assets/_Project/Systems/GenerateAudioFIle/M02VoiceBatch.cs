#if UNITY_EDITOR
using System.Collections;
using System.IO;
using I2.Loc;
using Unity.EditorCoroutines.Editor;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Locución del módulo 2 (Charlie, 09-12: «refuerzo auditivo hecho con I2 en español e inglés»): las mismas frases
/// de las tarjetas, como términos <c>M2/…</c> de I2, locutadas con las voces del M1 (Daniela en español, Alice en
/// inglés) con la herramienta de siempre (<see cref="GenerateAudio"/>). Los mp3 quedan en
/// <c>Assets/Resources/Sounds/M2/&lt;idioma&gt;/&lt;nombre&gt;.mp3</c>.
/// <para>
/// Lo que enseña va después del veredicto (regla del M1): explican el error ya congelado o confirman lo que salió
/// bien; ninguna se dice mientras el alumno decide.
/// </para>
/// -executeMethod M02VoiceBatch.RunAndExit (sin -quit: sale solo al terminar).
/// </summary>
public static class M02VoiceBatch
{
    public const string ResultPath = "Temp/ridesafe-m2-audio.txt";
    public const string Folder = "Assets/Resources/Sounds/M2";
    private const string UrlStart = "https://api.elevenlabs.io/v1/text-to-speech/";
    private const string UrlEnd = "/with-timestamps";

    /// <summary>
    /// (nombre del clip y del término M2/…, español, inglés). Desde el 15-12 (Esteban) la voz de un fallo de práctica es
    /// una sola para P1–P3; lo que cambia por evento es el texto de la tarjeta y su vídeo. En la evaluación solo
    /// «Has chocado».
    /// </summary>
    public static readonly (string Name, string Es, string En)[] Lines =
    {
        ("Practice_Failed",
            "Este intento no salió bien. Lee lo que pasó y mira el video para ver cómo hacerlo antes de intentarlo de nuevo.",
            "That attempt didn't go well. Read what happened and watch the video to see how to do it before you try again."),
        ("T1_WellDone",
            "Bien: paraste antes del andén, te asomaste y esperaste a que pasara el auto antes de salir.",
            "Well done: you stopped before the sidewalk, looked out and waited for the car to pass before riding out."),
        ("T2_WellDone",
            "Bien: viste que el auto iba a girar y esperaste antes de su trayectoria hasta que pasó la parte trasera.",
            "Well done: you saw the car was going to turn and waited before its path until its rear had passed."),
        ("T3_WellDone",
            "Bien: bajaste la velocidad y te detuviste antes de la cebra para que la persona cruzara tranquila.",
            "Well done: you slowed down and stopped before the zebra so the person could cross calmly."),
        ("Evaluation_Start",
            "Ahora, la evaluación. Llega al destino y maneja con seguridad lo que encuentres en el camino.",
            "Now, the assessment. Reach your destination and safely handle whatever you find on the way."),
        ("Crashed", "Has chocado.", "You crashed."),
        ("Module_Failed",
            "No aprobaste. Repite el módulo desde el garaje y aplica lo que practicaste.",
            "You didn't pass. Repeat the module from the garage and apply what you practised."),
        ("Module_Passed", "¡Felicitaciones, aprobaste el módulo 2!", "Congratulations, you passed Module 2!"),
    };

    /// <summary>Términos y clips que ya no se usan (15-12: la explicación larga pasó al vídeo).</summary>
    private static readonly string[] Retired = { "T1_Feedback", "T2_Feedback", "T3_Feedback", "Accident" };

    private static readonly (string Language, string VoiceId)[] Languages =
    {
        ("Español", M1ItemAudioBatch.VoiceDaniela),
        ("English", M1ItemAudioBatch.VoiceAlice),
    };

    public static void RunAndExit() => EditorCoroutineUtility.StartCoroutineOwnerless(ThenExit());

    private static IEnumerator ThenExit()
    {
        yield return EditorCoroutineUtility.StartCoroutineOwnerless(Batch());
        string result = File.Exists(ResultPath) ? File.ReadAllText(ResultPath) : string.Empty;
        EditorApplication.Exit(result.Contains("fallos=0") ? 0 : 1);
    }

    private static IEnumerator Batch()
    {
        Directory.CreateDirectory("Temp");
        File.WriteAllText(ResultPath, "RUNNING\n");
        var asset = AssetDatabase.LoadAssetAtPath<LanguageSourceAsset>("Assets/Resources/I2Languages.asset");
        LanguageSourceData data = asset.SourceData;

        // Términos de I2: el texto de cada idioma, para que la interfaz y la voz salgan de la misma fuente.
        foreach ((string name, string es, string en) in Lines)
        {
            TermData term = data.GetTermData("M2/" + name) ?? data.AddTerm("M2/" + name);
            term.Languages[data.GetLanguageIndex("Español")] = es;
            term.Languages[data.GetLanguageIndex("English")] = en;
        }
        foreach (string name in Retired)
        {
            data.RemoveTerm("M2/" + name);
            foreach ((string language, _) in Languages)
                foreach (string extension in new[] { ".mp3", ".json" })
                    AssetDatabase.DeleteAsset(Folder + "/" + language + "/" + name + extension);
        }
        data.UpdateDictionary(true);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();

        // RIDESAFE_M2_VOICES="A,B": solo esas locuciones (las demás ya están y no cambian). Sin él, todas.
        string only = System.Environment.GetEnvironmentVariable("RIDESAFE_M2_VOICES");

        int hechos = 0, fallos = 0;
        foreach ((string language, string voiceId) in Languages)
        {
            int idx = data.GetLanguageIndex(language);
            string folder = Folder + "/" + language;
            Directory.CreateDirectory(folder);
            var generator = new GenerateAudio(folder, true, true, new VoiceSettings());
            foreach ((string name, _, _) in Lines)
            {
                if (!string.IsNullOrEmpty(only) && System.Array.IndexOf(only.Split(','), name) < 0)
                    continue;
                string text = data.GetTermData("M2/" + name).Languages[idx];
                yield return EditorCoroutineUtility.StartCoroutineOwnerless(generator.Generate(UrlStart + voiceId + UrlEnd, text, name));
                bool ok = File.Exists(folder + "/" + name + ".mp3");
                if (ok) hechos++; else fallos++;
                Log((ok ? "ok " : "FALLO ") + language + "/" + name);
            }
        }
        AssetDatabase.Refresh();
        File.AppendAllText(ResultPath, "DONE hechos=" + hechos + " fallos=" + fallos + "\n");
        Debug.Log("[M2 audio] hechos=" + hechos + " fallos=" + fallos);
    }

    private static void Log(string line)
    {
        File.AppendAllText(ResultPath, line + "\n");
        Debug.Log("[M2 audio] " + line);
    }
}
#endif
