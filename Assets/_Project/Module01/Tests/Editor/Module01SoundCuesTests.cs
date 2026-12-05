using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RideSafe.Module01.Tests
{
    /// <summary>
    /// SFX con el <see cref="SoundEnviorementManager"/> que ya existe (plan de la revisión del 24-11,
    /// T6c; G12): cada evento suena una vez, «Sí» y «No» suenan equivalentes y ninguno a acierto, el
    /// foco no encadena sonidos, y un SO sin clip ni rompe ni inunda la consola. Se comprueba por cue y
    /// por SO (volumen, duración), nunca por el nombre o la ruta de un clip.
    /// </summary>
    public class Module01SoundCuesTests : CatalogFixture
    {
        private sealed class FakeSfxPlayer : ISfxPlayer
        {
            private readonly List<Module01Cue> _played = new List<Module01Cue>();
            public void Play(Module01Cue cue) => _played.Add(cue);
            public int Count(Module01Cue cue) => _played.FindAll(c => c == cue).Count;
        }

        private readonly List<GameObject> _objects = new List<GameObject>();
        private FakeSfxPlayer _fake;
        private Module01SoundCues _cues;
        private InspectionMarker[] _markers;
        private SafetyItemSO _item;
        private SafetyItemSO _brakesPoint;

        [SetUp]
        public void SetUp()
        {
            _item = Item("helmet_ok", SafetyItemCategory.Core);
            _brakesPoint = Item("point_brakes", SafetyItemCategory.Core);
            _markers = new InspectionMarker[6];
            for (int i = 0; i < _markers.Length; i++)
            {
                var point = Keep(new GameObject("point_" + i));
                var billboard = new GameObject("Marker");
                billboard.transform.SetParent(point.transform, false);
                _markers[i] = point.AddComponent<InspectionMarker>();
                _markers[i].ConfigureForTests(null, billboard.transform);
                _markers[i].SetHighlighted(true);
            }
            _fake = new FakeSfxPlayer();
            _cues = Keep(new GameObject("cues")).AddComponent<Module01SoundCues>();
            _cues.ConfigureForTests(_fake, _markers);
        }

        [TearDown]
        public void TearDown()
        {
            foreach (GameObject go in _objects)
                Object.DestroyImmediate(go);
            _objects.Clear();
        }

        private GameObject Keep(GameObject go)
        {
            _objects.Add(go);
            return go;
        }

        [Test]
        public void Cada_evento_emite_su_SFX_una_sola_vez()
        {
            _cues.HandleSelected(_item);
            Assert.AreEqual(1, _fake.Count(Module01Cue.ItemAdded));
            Assert.AreEqual(0, _fake.Count(Module01Cue.Registered), "un EPP no es un registro de inspección");
        }

        [Test]
        public void Un_punto_del_vehiculo_emite_Registered_y_no_ItemAdded()
        {
            _cues.HandleSelected(_brakesPoint);
            Assert.AreEqual(1, _fake.Count(Module01Cue.Registered));
            Assert.AreEqual(0, _fake.Count(Module01Cue.ItemAdded));
        }

        [Test]
        public void Quitar_de_la_lista_emite_ItemRemoved()
        {
            _cues.HandleRemoved("helmet_ok");
            Assert.AreEqual(1, _fake.Count(Module01Cue.ItemRemoved));
        }

        [Test]
        public void Abrir_la_ficha_emite_InspectionOpen()
        {
            _cues.HandlePresenting(_brakesPoint);
            Assert.AreEqual(1, _fake.Count(Module01Cue.InspectionOpen));
        }

        [Test]
        public void Mantener_el_puntero_sobre_un_aro_no_repite_el_SFX_de_foco()
        {
            for (int frame = 0; frame < 300; frame++)
                _markers[0].TickForTests(pointerInside: true, now: frame / 72f);
            Assert.AreEqual(1, _fake.Count(Module01Cue.FocusStable));
        }

        [Test]
        public void Barrer_seis_aros_seguidos_no_encadena_seis_sonidos()
        {
            // Seis focos estables en 1 s (barrido rápido): con el límite global de 400 ms, 3 como mucho.
            for (int i = 0; i < 6; i++)
                _cues.HandleFocusStable(_markers[i], now: i * (1f / 6f));
            Assert.LessOrEqual(_fake.Count(Module01Cue.FocusStable), 3);
            Assert.GreaterOrEqual(_fake.Count(Module01Cue.FocusStable), 1);
        }

        [Test]
        public void Si_y_No_no_suenan_a_correcto_ni_a_incorrecto()
        {
            _cues.HandleSelected(_item);   // «Sí»
            _cues.HandleButton();          // «No»: un botón neutro más
            Assert.AreEqual(1, _fake.Count(Module01Cue.ItemAdded));
            Assert.AreEqual(1, _fake.Count(Module01Cue.UiSelect));
            Assert.AreEqual(0, _fake.Count(Module01Cue.ModuleComplete), "el sonido de acierto solo cierra el módulo");
        }

        [Test]
        public void Seleccionar_no_suena_a_correcto()
        {
            Assert.AreEqual(SoundEnviorementManager.DefaultSounds.M1_ItemAdded, SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
            Assert.AreNotEqual(SoundSystemSfxPlayer.SoundFor(Module01Cue.ModuleComplete), SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
            Assert.AreNotEqual(SoundEnviorementManager.DefaultSounds.Congratulations, SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
        }

        [Test]
        public void El_mismo_evento_dos_veces_en_un_fotograma_suena_una()
        {
            _cues.HandleSectionStarted();
            _cues.HandleSectionStarted();
            Assert.AreEqual(1, _fake.Count(Module01Cue.SectionTransition));
        }

        [Test]
        public void Cerrar_el_modulo_suena_a_completado()
        {
            _cues.HandleModuleCompleted();
            Assert.AreEqual(1, _fake.Count(Module01Cue.ModuleComplete));
        }

        [Test]
        public void Cada_cue_tiene_su_sonido_en_el_manager()
        {
            SoundEnviorementManager.LoadSounds();
            foreach (Module01Cue cue in System.Enum.GetValues(typeof(Module01Cue)))
            {
                ScriptableSoundData data = SoundEnviorementManager.GetSound(SoundSystemSfxPlayer.SoundFor(cue));
                Assert.IsNotNull(data, cue.ToString());
                Assert.IsNotNull(data.audioClip, cue + " sin clip");
                Assert.IsFalse(data.loop, cue + ": un SFX no se repite");
                Assert.IsFalse(data.isAmbiental, cue + ": va por la fuente de SFX, no por la ambiental");
            }
        }

        [Test]
        public void Los_cues_de_Si_y_No_tienen_intensidad_y_duracion_equivalentes()
        {
            SoundEnviorementManager.LoadSounds();
            ScriptableSoundData yes = SoundEnviorementManager.GetSound(SoundSystemSfxPlayer.SoundFor(Module01Cue.ItemAdded));
            ScriptableSoundData no = SoundEnviorementManager.GetSound(SoundSystemSfxPlayer.SoundFor(Module01Cue.UiSelect));
            Assert.AreEqual(yes.volume, no.volume, .02f, "misma intensidad");
            Assert.AreEqual(yes.audioClip.length, no.audioClip.length, .08f, "duración equivalente");
            // La valencia perceptual (que ninguno suene más positivo o concluyente) se valida en Quest.
        }

        [Test]
        public void Un_SO_sin_clip_no_rompe_ni_inunda_la_consola()
        {
            var data = ScriptableObject.CreateInstance<ScriptableSoundData>();   // sin audioClip
            var manager = Keep(new GameObject("manager")).AddComponent<SoundEnviorementManager>();
            try
            {
                LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("sin clip"));
                data.PlayAudio(manager);
                data.PlayAudio(manager);   // un solo aviso
                LogAssert.NoUnexpectedReceived();
            }
            finally
            {
                Object.DestroyImmediate(data);
            }
        }
    }
}
