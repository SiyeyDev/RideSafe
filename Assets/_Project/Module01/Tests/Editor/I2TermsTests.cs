using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RideSafe.Module01.Editor;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// Que cada clave que el módulo 1 enseña exista en I2, en los dos idiomas.
    /// <para>
    /// Una clave que falta no da error: <c>UIText.Resolve</c> devuelve la clave tal cual y el
    /// aprendiz lee «M1/MyChoice_Title». Pasó el 2026-10-22: la importación de la hoja
    /// (<c>febeb75</c>) borró 24 términos y nadie lo vio hasta recorrer el módulo entero.
    /// </para>
    /// <para>
    /// Se lee el asset como texto porque I2 no tiene asmdef y este ensamblado no puede
    /// referenciarlo.
    /// </para>
    /// </summary>
    public class I2TermsTests
    {
        private const string AssetPath = "Assets/Resources/I2Languages.asset";

        /// <summary>Las que el código pide como literal y no salen de ningún catálogo.</summary>
        private static readonly string[] UiKeys =
        {
            "M1/MyChoice_Title", "M1/MyChoice_Note", "M1/MyChoice_Empty",
            "M1/Legend_Correct", "M1/Legend_Incorrect", "M1/Legend_NoEffect",
            "M1/Legend_Omission", "M1/Legend_AtRisk", "M1/Conditional",
            "M1/Decision_Hint", "M1/ContinueModule2", "M1/RepeatModule",
            "M1/Remove_Question", "M1/Orientation_Tag",
            "TutorialHelp/SelectInterface", "TutorialHelp/SelectObject",
        };

        private static IEnumerable<string> RequiredKeys()
        {
            foreach (string key in UiKeys)
                yield return key;
            foreach (var table in Module01Library.Tables)
                yield return table.TitleKey;
            // El título que se ve en cada parada (2026-10-27: una por mueble).
            foreach (Module01Library.Stop stop in Module01Library.Stops)
                yield return stop.TitleKey;
            // El nombre de cada elemento: sin él el popup enseña la clave. Pasó con las
            // rodilleras, que volvieron al catálogo sin su término (2026-10-28).
            foreach (Module01Library.Entry e in Module01Library.All)
                yield return e.NameKey;
            foreach (PerformanceRank rank in Enum.GetValues(typeof(PerformanceRank)))
            {
                yield return rank.FeedbackKey();
                yield return rank.TitleKey();
            }
        }

        [Test]
        public void Toda_clave_que_se_ve_tiene_texto_en_ingles_y_espanol()
        {
            Dictionary<string, string[]> terms = ReadTerms(File.ReadAllText(AssetPath));
            List<string> missing = RequiredKeys().Distinct()
                .Where(k => !terms.TryGetValue(k, out string[] texts) || texts.Any(string.IsNullOrWhiteSpace))
                .ToList();
            Assert.IsEmpty(missing, "Sin texto en I2 (se verían como clave):\n  " + string.Join("\n  ", missing));
        }

        [Test]
        public void El_estado_no_necesario_se_llama_asi()
        {
            // Lo pidió la PO el 2026-10-26: «correcto, no necesario o incorrecto».
            Assert.AreEqual("No necesario", ReadTerms(File.ReadAllText(AssetPath))["M1/Legend_NoEffect"][1]);
        }

        [TestCase("M1/Point_Deck", "Plataforma y fijaciones", "Deck and fasteners")]
        [TestCase("M1/Zone_Deck", "Plataforma", "Deck")]
        public void La_plataforma_del_scooter_tiene_texto(string key, string es, string en)
        {
            Dictionary<string, string[]> terms = ReadProjectTerms();
            Assert.IsTrue(terms.ContainsKey(key), key + " no existe en I2Languages.");
            CollectionAssert.AreEqual(new[] { en, es }, terms[key], "Idiomas en el orden del asset: [English, Español].");
        }

        [Test]
        public void El_riesgo_de_la_plataforma_tiene_texto()
        {
            Dictionary<string, string[]> terms = ReadProjectTerms();
            Assert.IsTrue(terms.ContainsKey("M1/Point_Deck_Risk"));
            StringAssert.Contains("plataforma", terms["M1/Point_Deck_Risk"][1]);
        }

        /// <summary>
        /// El inglés que el traductor de la hoja del Drive reescribió desde el español (PO,
        /// 2026-11-07: «Yeah», «Do not circulate»…) vuelve al escrito para el módulo. Lo que el cliente
        /// escribió en su hoja (Module01MeetingTerms) no entra aquí: eso es suyo.
        /// </summary>
        [TestCase("M1/Yes", "Yes")]
        [TestCase("M1/DoNotRide", "Do not ride")]
        [TestCase("M1/RoadReady", "Ready to ride")]
        [TestCase("M1/Omitted", "Core item omitted")]
        [TestCase("M1/Zone_Load", "Load and free hands")]
        public void El_ingles_es_el_del_modulo_y_no_el_del_traductor(string key, string english)
        {
            Assert.AreEqual(english, ReadProjectTerms()[key][0]);
        }

        /// <summary>
        /// Los nombres que la revisión de diseño del 24-11 (03:10–03:35) y la PO (30-11) mandaron
        /// corregir. Se lee el asset: es lo que ve el aprendiz, y el builder solo es el camino.
        /// </summary>
        [TestCase("M1/Item_TrousersFitted", "Pantalones ceñidos al cuerpo")]
        [TestCase("M1/Item_GlassesDamaged", "Gafas con lentes muy rayados")]
        [TestCase("M1/Item_Cap", "Cachucha")]
        [TestCase("M1/Item_Reflective", "Chaleco o chaqueta retrorreflectiva")]
        [TestCase("M1/Item_HelmetStrap", "Casco sin correa de barbilla")]
        [TestCase("M1/Item_Headphones", "Audífonos de diadema")]
        [TestCase("M1/Item_Airpods", "Audífonos de botón")]
        public void Nombres_corregidos_en_la_revision_del_24_11(string key, string spanish)
        {
            Assert.AreEqual(spanish, ReadProjectTerms()[key][1]);
        }

        /// <summary>Inglés de EE. UU. para un cliente estadounidense (PO, 2026-12-01).</summary>
        [TestCase("M1/Item_TrousersFitted", "Close-fitting pants")]
        [TestCase("M1/Item_ShoesOk", "Closed-toe shoes")]
        [TestCase("M1/Item_FlatKit", "Flat tire repair kit")]
        [TestCase("M1/Item_CargoSecured", "Bike lock")]
        [TestCase("M1/Item_Drink", "Coffee cup or to-go drink in hand")]
        [TestCase("M1/Item_Headphones", "Over-ear headphones")]
        [TestCase("M1/Item_HelmetStrap", "Helmet without a chin strap")]
        [TestCase("M1/Point_Electrics", "Power and electrical system")]
        [TestCase("M1/Item_Airpods", "Earbuds")]
        public void Ingles_de_Estados_Unidos(string key, string english)
        {
            Assert.AreEqual(english, ReadProjectTerms()[key][0]);
        }

        /// <summary>
        /// Español latinoamericano: los dos peligros auditivos son «Audífonos» (PO, 2026-12-01). H03
        /// es el de diadema (diadema.fbx) y H13 el de botón (audifonos ipod.fbx).
        /// </summary>
        [Test]
        public void Ningun_nombre_usa_auriculares()
        {
            List<string> found = ReadProjectTerms()
                .Where(t => t.Key.StartsWith("M1/Item_") && t.Value[1].IndexOf("Auricular", StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(t => t.Key + " = «" + t.Value[1] + "»")
                .ToList();
            Assert.IsEmpty(found, "Usa «Audífonos»:\n  " + string.Join("\n  ", found));
        }

        [Test]
        public void Ningun_nombre_de_EPP_empieza_en_minuscula()
        {
            Dictionary<string, string[]> terms = ReadProjectTerms();
            List<string> lower = Module01Library.All.Select(e => e.NameKey).Distinct()
                .Where(k => terms.TryGetValue(k, out string[] t) && t[1].Length > 0 && char.IsLower(t[1][0]))
                .Select(k => k + " = «" + terms[k][1] + "»")
                .ToList();
            Assert.IsEmpty(lower, "Nombres en minúscula:\n  " + string.Join("\n  ", lower));
        }

        /// <summary>El subtítulo de la voz de la gorra lleva su nombre como se ve en la ficha.</summary>
        [Test]
        public void El_subtitulo_de_la_gorra_va_en_mayuscula()
        {
            string json = File.ReadAllText("Assets/Resources/Sounds/M1/Español/Item_Cap.json");
            StringAssert.Contains("\"Cachucha\"", json);
            StringAssert.DoesNotContain("\"cachucha\"", json);
        }

        /// <summary>Lenguaje de inspección de la revisión (05:04–06:28), en los dos idiomas.</summary>
        [TestCase("M1/Vehicle_Section_Title", "Pre-ride inspection", "Inspección preoperacional")]
        [TestCase("M1/VehicleReview_Title", "Pre-ride inspection", "Inspección preoperacional")]
        [TestCase("M1/Point_Steering", "Handlebar steering", "Dirección del manubrio")]
        [TestCase("M1/Complete_Status", "Module 1 completed", "Módulo 1 completado")]
        public void Textos_de_inspeccion_y_cierre_de_la_revision(string key, string english, string spanish)
        {
            Dictionary<string, string[]> terms = ReadProjectTerms();
            Assert.IsTrue(terms.ContainsKey(key), key + " no existe en I2Languages.");
            CollectionAssert.AreEqual(new[] { english, spanish }, terms[key], "Idiomas en el orden del asset: [English, Español].");
        }

        /// <summary>Término → [inglés, español] del asset de I2 del proyecto.</summary>
        internal static Dictionary<string, string[]> ReadProjectTerms() => ReadTerms(File.ReadAllText(AssetPath));

        /// <summary>Término → [inglés, español], en el orden de idiomas del asset.</summary>
        private static Dictionary<string, string[]> ReadTerms(string yaml)
        {
            var terms = new Dictionary<string, string[]>();
            string key = null;
            List<string> languages = null;
            bool reading = false;
            int itemIndent = -1;
            foreach (string raw in yaml.Split('\n'))
            {
                string line = raw.TrimEnd('\r');
                string trimmed = line.TrimStart();
                int indent = line.Length - trimmed.Length;
                if (trimmed.StartsWith("- Term: "))
                {
                    Store(terms, key, languages);
                    key = trimmed.Substring("- Term: ".Length).Trim();
                    languages = null;
                    reading = false;
                }
                else if (key != null && trimmed == "Languages:")
                {
                    languages = new List<string>();
                    reading = true;
                    itemIndent = indent;
                }
                else if (reading && trimmed.StartsWith("- ") && indent == itemIndent)
                    languages.Add(trimmed.Substring(2));
                // A long text folds onto deeper-indented lines; YAML joins them with a space.
                else if (reading && languages.Count > 0 && indent > itemIndent && trimmed.Length > 0)
                    languages[languages.Count - 1] += " " + trimmed;
                else
                    reading = false;
            }
            Store(terms, key, languages);
            return terms;
        }

        private static void Store(Dictionary<string, string[]> terms, string key, List<string> languages)
        {
            if (key != null && languages != null && languages.Count >= 2)
                terms[key] = new[] { Clean(languages[0]), Clean(languages[1]) };
        }

        /// <summary>Quita las comillas del YAML y deshace los \xNN de Unity.</summary>
        private static string Clean(string value)
        {
            value = value.Trim();
            if (value.Length >= 2 && (value[0] == '"' || value[0] == '\'') && value[value.Length - 1] == value[0])
                value = value.Substring(1, value.Length - 2);
            return Regex.Replace(value, @"\\x([0-9A-Fa-f]{2})", m => ((char)Convert.ToInt32(m.Groups[1].Value, 16)).ToString());
        }
    }
}
