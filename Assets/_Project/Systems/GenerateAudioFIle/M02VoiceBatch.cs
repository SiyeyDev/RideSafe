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

    /// <summary>(nombre del clip y del término M2/…, español, inglés). El español es el de las tarjetas.</summary>
    public static readonly (string Name, string Es, string En)[] Lines =
    {
        ("T1_Feedback",
            "Saliste a la calle sin esperar a que pasara el auto que venía por la izquierda. Desde el punto de observación, mira a la izquierda y espera un hueco antes de girar a la derecha al carril más cercano. Desde el garaje la vista es incompleta: hasta que no ves la calle, no sabes quién viene.",
            "You rode out into the street without waiting for the car coming from your left to pass. From the observation point, look left and wait for a gap before turning right into the nearest lane. From the garage your view is incomplete: until you can see the street, you don't know who is coming."),
        ("T1_WellDone",
            "Bien: te asomaste y esperaste a que pasara el auto antes de salir a la calle.",
            "Well done: you looked out and waited for the car to pass before riding into the street."),
        ("T2_Feedback",
            "Seguiste hacia el cruce mientras el auto de frente empezaba a girar hacia tu carril. Al ver que sus ruedas giran y que frena, baja la velocidad y espera antes de su trayectoria hasta que pase la parte trasera. Que el auto tenga que cederte no significa que te haya visto: lo que cuenta es lo que hace.",
            "You kept going toward the junction while the oncoming car was starting to turn across your lane. When you see its wheels turn and it slows down, reduce your speed and wait before its path until its rear has passed. The car having to give way doesn't mean the driver has seen you: what counts is what it does."),
        ("T2_WellDone",
            "Bien: viste que el auto iba a girar y esperaste antes de su trayectoria hasta que pasó la parte trasera.",
            "Well done: you saw the car was going to turn and waited before its path until its rear had passed."),
        ("T3_Feedback",
            "Seguiste hacia el cruce escolar cuando una persona ya iba a cruzar: habría tenido que frenar o apartarse por ti. Baja la velocidad antes de la meseta, mira los dos accesos y detente antes de la cebra si alguien va a cruzar. El seto tapa a quien se acerca: lo poco que se ve, un movimiento o una cabeza, es la pista para frenar a tiempo.",
            "You kept going toward the school crossing when a person was about to cross: they would have had to stop or step aside for you. Slow down before the raised crossing, check both approaches and stop before the zebra if someone is going to cross. The hedge hides whoever is approaching: the little you can see, a movement or a head, is your cue to brake in time."),
        ("T3_WellDone",
            "Bien: bajaste la velocidad y te detuviste antes de la cebra para que la persona cruzara tranquila.",
            "Well done: you slowed down and stopped before the zebra so the person could cross calmly."),
        ("Accident", "Has tenido un accidente.", "You've had an accident."),
        ("Module_Failed",
            "Intentémoslo de nuevo. No superaste la evaluación. Repite el módulo desde el garaje y aplica lo que practicaste.",
            "Let's try again. You didn't pass the assessment. Repeat the module from the garage and apply what you practised."),
        ("Module_Passed", "¡Felicitaciones! Completaste el módulo 2.", "Congratulations! You completed Module 2."),
    };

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
        data.UpdateDictionary(true);
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();

        int hechos = 0, fallos = 0;
        foreach ((string language, string voiceId) in Languages)
        {
            int idx = data.GetLanguageIndex(language);
            string folder = Folder + "/" + language;
            Directory.CreateDirectory(folder);
            var generator = new GenerateAudio(folder, true, true, new VoiceSettings());
            foreach ((string name, _, _) in Lines)
            {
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
