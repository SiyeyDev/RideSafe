#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace RideSafe.UI.Tests
{
    /// <summary>
    /// Structural contract and runtime behaviour of the three module UI prefabs, driven
    /// through their real components the way gameplay or the XRPlayer ray would.
    /// </summary>
    public class ModuleUITests
    {
        private const string k_Folder = "Assets/_Project/UI/Prefabs/";
        private static readonly string[] s_Modules = { "PF_Module00_UI", "PF_Module01_UI", "PF_Module02_UI" };

        private static readonly HashSet<string> s_AllowedTextures = new HashSet<string>
        {
            "Assets/_Project/UI/RideSafe_UI_Atlas_A_4096.png",
            "Assets/_Project/UI/RideSafe_UI_Atlas_B_4096.png",
            "Assets/_Project/UI/ridesafe-logo.png",
            // The rosette of the Module 1 closing award (client, 2026-11-11; UIAchievementPanel).
            "Assets/_Project/UI/Icons/Award_Rosette.png",
            // White status glyphs for the traffic-light tints, generated from atlas B (UIStatusIcons).
            "Assets/_Project/UI/StatusIcons/StatusMono_Independent.png",
            "Assets/_Project/UI/StatusIcons/StatusMono_Supported.png",
            "Assets/_Project/UI/StatusIcons/StatusMono_Ready.png",
            "Assets/_Project/UI/StatusIcons/StatusMono_Retry.png",
            "Assets/_Project/UI/StatusIcons/StatusMono_Attention.png",
            // X and dash drawn for the report's three states (PO, 2026-10-29; UIStatusIcons.Drawn).
            "Assets/_Project/UI/StatusIcons/StatusMono_Wrong.png",
            "Assets/_Project/UI/StatusIcons/StatusMono_NotNeeded.png",
            // The video's «Repetir»: the atlas's Icon_Replay read as something else (PO, 2026-10-26;
            // UIComposition.ReplayIcon).
            "Assets/_Project/UI/Icons/Icon_Replay_Round.png",
            // White ↻ and ▶ of the module 1 «Repetir audio» / «Comenzar» (2026-11-19; UIStatusIcons.ReplayIcon,
            // UIStatusIcons.PlayIcon; Module01PrefabLayoutTests checks the buttons use them).
            "Assets/_Project/UI/Icons/IconMono_Replay_Round.png",
            "Assets/_Project/UI/Icons/IconMono_Play.png",
            // White chevrons for the icon-only module 0 Back / Continue (PO, 2026-10-29; UIStatusIcons.Navigation).
            "Assets/_Project/UI/Icons/IconMono_Back.png",
            "Assets/_Project/UI/Icons/IconMono_Continue.png",
            // The location cards' flags (PO, 2026-10-29; UIComposition.LocationFlags).
            "Assets/_Project/UI/Icons/Flag_USA.png",
            "Assets/_Project/UI/Icons/Flag_LatAm.png",
            // The company mark beside the panel titles (UIBrand).
            "Assets/_Project/UI/Brand/RideSafe_Mark_Navy.png",
            "Assets/_Project/UI/Brand/RideSafe_Mark_White.png"
        };

        private readonly List<GameObject> _spawned = new List<GameObject>();

        // These tests read English captions. I2 remembers the language in PlayerPrefs, and the
        // Module 1 slice leaves it in Spanish: run after it, "Off" came back as "No".
        [SetUp]
        public void SetUp()
        {
            Cachacos.ServiceLocator.Instance.RequestService<Cachacos.ILocalizationProvider>()?.SetLanguage("en");
            // These tests read panels in the same frame they open: no motion here (ModuleUIMotionTests has its own).
            ModuleUI.InstantTransitions = true;
        }

        [TearDown]
        public void TearDown()
        {
            ModuleUI.InstantTransitions = false;
            foreach (GameObject go in _spawned)
            {
                if (go != null)
                    Object.Destroy(go);
            }
            _spawned.Clear();
        }

        private static GameObject Load(string module)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(k_Folder + module + ".prefab");
            Assert.IsNotNull(prefab, "Missing prefab " + module);
            return prefab;
        }

        /// <summary>Spawns a module and shows one of its panels.</summary>
        private GameObject Open(string module, string panel)
        {
            GameObject instance = Object.Instantiate(Load(module));
            _spawned.Add(instance);
            instance.GetComponent<ModuleUI>().Show(panel);
            return instance.transform.Find(panel).gameObject;
        }

        private static T Child<T>(GameObject root, string path) where T : Component
        {
            Transform child = root.transform.Find(path);
            Assert.IsNotNull(child, "Missing '" + path + "' under " + root.name);
            T component = child.GetComponent<T>();
            Assert.IsNotNull(component, "'" + path + "' has no " + typeof(T).Name);
            return component;
        }

        /// <summary>Las filas de «Mi Elección», dentro de su ventana desde que la lista se desplaza.</summary>
        private static Transform ComparisonRows(Transform panel) =>
            panel.Find("LeftColumn/Viewport/Rows") ?? panel.Find("LeftColumn/Rows");

        private static int ActiveChildren(Transform parent)
        {
            int count = 0;
            foreach (Transform child in parent)
            {
                if (child.gameObject.activeSelf)
                    count++;
            }
            return count;
        }

        #region Contract

        [Test]
        public void ModulesAreClickableWorldCanvasesWithOnePanelActive()
        {
            foreach (string name in s_Modules)
            {
                GameObject prefab = Load(name);
                Assert.AreEqual(RenderMode.WorldSpace, prefab.GetComponent<Canvas>().renderMode, name);
                Assert.IsNotNull(prefab.GetComponent<UnityEngine.UI.GraphicRaycaster>(), name + " needs a GraphicRaycaster.");
                Assert.IsNotNull(prefab.GetComponent<ModuleUI>(), name + " needs ModuleUI.");
                Assert.IsNull(prefab.GetComponentInChildren<UnityEngine.EventSystems.EventSystem>(true),
                              name + " must not ship an EventSystem (AutoHand's AutoInputModule owns it).");
                Assert.AreEqual(1, ActiveChildren(prefab.transform), name + " must be saved with only its first panel active.");
            }
        }

        [Test]
        public void ControlsReceiveRaysTextDoesNotAndImagesUseTheAtlases()
        {
            foreach (string name in s_Modules)
            {
                GameObject prefab = Load(name);
                foreach (UnityEngine.UI.Selectable selectable in prefab.GetComponentsInChildren<UnityEngine.UI.Selectable>(true))
                    Assert.IsTrue(selectable.targetGraphic != null && selectable.targetGraphic.raycastTarget,
                                  name + "/" + selectable.name + " would ignore the XRPlayer ray.");

                foreach (TMP_Text text in prefab.GetComponentsInChildren<TMP_Text>(true))
                    Assert.IsFalse(text.raycastTarget, name + "/" + text.name + " would block rays meant for a control.");

                foreach (UnityEngine.UI.Image image in prefab.GetComponentsInChildren<UnityEngine.UI.Image>(true))
                {
                    if (image.sprite == null)
                    {
                        Assert.AreEqual(0f, image.color.a, name + "/" + image.name + " has no sprite.");
                        continue;
                    }
                    // The sprite's own asset, not sprite.texture: packed by the SpriteAtlas, the texture
                    // is the atlas page, which has no path of its own.
                    Assert.IsTrue(s_AllowedTextures.Contains(AssetDatabase.GetAssetPath(image.sprite)),
                                  name + "/" + image.name + " uses a sprite outside the RideSafe atlases.");
                }

                foreach (Transform child in prefab.GetComponentsInChildren<Transform>(true))
                    Assert.AreEqual(0, GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject),
                                    name + "/" + child.name + " has a missing script.");
            }
        }

        [UnityTest]
        public IEnumerator ShowActivatesOnlyTheRequestedPanel()
        {
            GameObject instance = Object.Instantiate(Load("PF_Module00_UI"));
            _spawned.Add(instance);
            ModuleUI module = instance.GetComponent<ModuleUI>();
            yield return null;

            Assert.AreEqual("Welcome", module.Current, "Start panel must show on enable.");
            module.Show("Comfort");
            Assert.AreEqual(1, ActiveChildren(instance.transform));
            Assert.IsTrue(instance.transform.Find("Comfort").gameObject.activeSelf);
            Assert.IsNotNull(module.Get<ComfortSettingsPanel>("Comfort"));

            LogAssert.Expect(LogType.Error, new Regex("has no panel 'Nope'"));
            module.Show("Nope");
        }

        #endregion

        #region Module 0

        [UnityTest]
        public IEnumerator Language_ContinueIsGatedUntilAChoiceThenReportsIt()
        {
            GameObject panel = Open("PF_Module00_UI", "Language");
            yield return null;

            ChoicePanel choice = panel.GetComponent<ChoicePanel>();
            UnityEngine.UI.Button next = Child<UnityEngine.UI.Button>(panel, "ContinueButton");
            Assert.IsFalse(next.interactable, "Continue must start disabled.");

            string reported = null;
            choice.onContinue.AddListener(id => reported = id);

            UnityEngine.UI.Toggle english = Child<UnityEngine.UI.Toggle>(panel, "Options/Option_en");
            Child<UnityEngine.UI.Toggle>(panel, "Options/Option_es").isOn = true;
            english.isOn = true;
            yield return null;

            Assert.IsTrue(next.interactable);
            Assert.IsFalse(Child<UnityEngine.UI.Toggle>(panel, "Options/Option_es").isOn, "Only one language at a time.");
            Assert.AreEqual("Card_Selected", english.GetComponent<UnityEngine.UI.Image>().sprite.name);
            // Sin la palabra «Selected» (PO, 2026-11-04): la tarjeta coral, su doblez y el check ya lo dicen.
            Assert.IsFalse(english.transform.Find("StateCaption").gameObject.activeSelf);

            next.onClick.Invoke();
            Assert.AreEqual("en", reported);
        }

        [UnityTest]
        public IEnumerator Vehicle_ConfirmationBarAppearsOnChoiceAndChangeClearsIt()
        {
            GameObject panel = Open("PF_Module00_UI", "Vehicle");
            yield return null;

            GameObject bar = panel.transform.Find("ConfirmationBar").gameObject;
            Assert.IsFalse(bar.activeSelf);

            Child<UnityEngine.UI.Toggle>(panel, "VehicleLabels/Option_ebike").isOn = true;
            yield return null;
            Assert.IsTrue(bar.activeSelf);
            Assert.AreEqual("E-bike selected —", Child<TMP_Text>(bar, "SelectedText").text);

            string confirmed = null;
            panel.GetComponent<ChoicePanel>().onContinue.AddListener(id => confirmed = id);
            Child<UnityEngine.UI.Button>(bar, "ConfirmButton").onClick.Invoke();
            Assert.AreEqual("ebike", confirmed);

            Child<UnityEngine.UI.Button>(bar, "ChangeButton").onClick.Invoke();
            yield return null;
            Assert.IsFalse(bar.activeSelf);
            Assert.IsNull(panel.GetComponent<ChoicePanel>().SelectedId);
        }

        [UnityTest]
        public IEnumerator Comfort_ControlsChangeSettingsAndStartReportsThem()
        {
            GameObject panel = Open("PF_Module00_UI", "Comfort");
            yield return null;

            ComfortSettingsPanel comfort = panel.GetComponent<ComfortSettingsPanel>();
            Assert.AreEqual(RidingPosture.Seated, comfort.Current.Posture);
            Assert.AreEqual(110f, comfort.Current.TextScalePercent);
            Assert.AreEqual(DominantHand.Right, comfort.Current.Hand);

            UnityEngine.UI.Toggle subtitles = Child<UnityEngine.UI.Toggle>(panel, "SettingsPanel/SubtitlesSwitch");
            RectTransform knob = Child<RectTransform>(subtitles.gameObject, "Knob");
            float knobOnX = knob.anchoredPosition.x;

            Child<UnityEngine.UI.Toggle>(panel, "SettingsPanel/PostureGroup/StandingOption").isOn = true;
            subtitles.isOn = false;
            Child<UnityEngine.UI.Slider>(panel, "SettingsPanel/TextSizeSlider").value = 130f;
            Child<UnityEngine.UI.Toggle>(panel, "SettingsPanel/HandGroup/LeftOption").isOn = true;
            yield return null;

            ComfortSettings reported = default;
            comfort.onStart.AddListener(settings => reported = settings);
            Child<UnityEngine.UI.Button>(panel, "StartButton").onClick.Invoke();

            Assert.AreEqual(RidingPosture.Standing, reported.Posture);
            Assert.IsFalse(reported.Subtitles);
            Assert.AreEqual(130f, reported.TextScalePercent);
            Assert.AreEqual(DominantHand.Left, reported.Hand);
            Assert.Less(knob.anchoredPosition.x, knobOnX, "Switch knob must slide left when off.");
            Assert.AreEqual("Off", Child<TMP_Text>(panel, "SettingsPanel/SubtitlesState").text);
            Assert.AreEqual("130%", Child<TMP_Text>(panel, "SettingsPanel/TextSizeValue").text);
            Assert.AreEqual(Color.white, Child<TMP_Text>(panel, "SettingsPanel/HandGroup/LeftOption/Label").color);
        }

        #endregion

        #region Module 1

        [UnityTest]
        public IEnumerator Preparation_EmptyStateThenGrowingListThenRemoveByPointing()
        {
            GameObject panel = Open("PF_Module01_UI", "Preparation");
            yield return null;

            ChecklistView list = panel.GetComponent<ChecklistView>();
            GameObject empty = panel.transform.Find("ChecklistPanel/EmptyState").gameObject;
            Transform rows = panel.transform.Find("ChecklistPanel/Rows");
            GameObject counter = panel.transform.Find("ZoneCounter").gameObject;
            Assert.IsTrue(empty.activeSelf);
            Assert.IsFalse(counter.activeSelf);

            list.AddItem("helmet", "Helmet · undamaged");
            list.AddItem("shoes", "Closed-toe shoes");
            list.AddItem("jacket", "Fitted jacket");
            list.AddItem("jacket", "Fitted jacket");
            yield return null;

            Assert.AreEqual(3, list.Count, "Duplicate ids must be ignored.");
            Assert.AreEqual(3, ActiveChildren(rows));
            Assert.IsFalse(empty.activeSelf);
            Assert.IsTrue(panel.transform.Find("ChecklistPanel/Footnote").gameObject.activeSelf);
            Assert.AreEqual("Preparation zone · 3 items", counter.GetComponent<TMP_Text>().text);

            string removed = null;
            list.onItemRemoved.AddListener(id => removed = id);
            rows.Find("Row · Closed-toe shoes").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
            yield return null;

            Assert.AreEqual("shoes", removed, "Pointing at a row and pulling the trigger removes it.");
            Assert.AreEqual(2, list.Count);
        }

        [UnityTest]
        public IEnumerator Diagnostic_SubtitleSwitchesOnceItemsExist()
        {
            GameObject panel = Open("PF_Module01_UI", "Diagnostic");
            yield return null;

            TMP_Text subtitle = Child<TMP_Text>(panel, "ChecklistPanel/Subtitle");
            Assert.AreEqual("Components you check will appear here.", subtitle.text);
            panel.GetComponent<ChecklistView>().AddItem("front-brake", "Front brake lever");
            yield return null;
            Assert.AreEqual("Point a row to remove it.", subtitle.text);
        }

        [UnityTest]
        public IEnumerator ReviewChoices_ShowsOnlyGivenItemsAsCards()
        {
            GameObject panel = Open("PF_Module01_UI", "ReviewChoices");
            yield return null;

            // Tarjetas desde el 2026-11-04 (PO), en la misma ventana que desplazaba las filas.
            Transform cards = panel.transform.Find("Modal/ListBox/Viewport/Cards");
            Assert.IsNotNull(cards, "the cards live in the scrolled window");
            Assert.AreEqual(0, ActiveChildren(cards), "Preview sample cards must not survive into runtime.");
            Assert.IsFalse(panel.transform.Find("Modal/Subtitle").gameObject.activeSelf, "only the title (PO)");

            panel.GetComponent<CardGrid>().Show(new[]
            {
                new ComparisonEntry(ItemStatus.Selected, "Helmet · undamaged") { ItemId = "helmet" },
                new ComparisonEntry(ItemStatus.Selected, "Fitted jacket") { ItemId = "jacket" }
            });
            yield return null;

            Assert.AreEqual(2, ActiveChildren(cards));
            foreach (ItemCard card in panel.GetComponent<CardGrid>().Cards)
                Assert.IsFalse(card.ShowsStatus, "the review does not give the answer away");
            Assert.IsNull(cards.GetComponentInChildren<UnityEngine.UI.Selectable>(), "The recap is read-only.");
        }

        [UnityTest]
        public IEnumerator Comparison_IsOneListInOneColumn()
        {
            // «Mi Elección» is a single list in a single column since 2026-10-12: the second
            // column is still built (the binding finds it by name) but stays off.
            GameObject panel = Open("PF_Module01_UI", "Comparison");
            yield return null;
            Assert.IsFalse(panel.transform.Find("RightColumn").gameObject.activeSelf, "the second column is off");

            panel.GetComponent<ComparisonView>().SetSingleList("My choice", "Your pre-ride check.", new[]
            {
                new ComparisonEntry(ItemStatus.Selected, "Front brake lever"),
                new ComparisonEntry(ItemStatus.CoreOmitted, "Both brake levers", "Front identified, rear not"),
                new ComparisonEntry(ItemStatus.NotSuited, "Bag on handlebar", "Unsafe load")
            });
            yield return null;

            Transform rows = ComparisonRows(panel.transform);
            Assert.AreEqual("My choice", Child<TMP_Text>(panel, "Header/TitleBar/Title").text);
            Assert.AreEqual(3, ActiveChildren(rows), "every entry in the one column");
            Assert.IsFalse(panel.transform.Find("RightColumn").gameObject.activeSelf);
            // The white «StatusMono_» glyphs since the traffic-light tints (UIStatusIcons): the shape
            // is what matters, so a reader who cannot tell the colours apart still can.
            string Glyph(string title) => rows.Find("Row · " + title + "/Icon").GetComponent<UnityEngine.UI.Image>().sprite.name;
            StringAssert.EndsWith("_Wrong", Glyph("Bag on handlebar"), "NotSuited must use its own glyph, not colour alone.");
            Assert.AreNotEqual(Glyph("Front brake lever"), Glyph("Bag on handlebar"));
        }

        [UnityTest]
        public IEnumerator Explanation_ModeAndItemUpdateEveryField()
        {
            GameObject panel = Open("PF_Module01_UI", "Explanation");
            yield return null;

            ExplanationView view = panel.GetComponent<ExplanationView>();
            view.SetMode("Explaining · control {0} of {1}", "The control being explained");
            view.SetItem(1, 3, new ComparisonEntry(ItemStatus.CoreOmitted, "Rear brake lever", "Core control — not identified"),
                         "Both levers are separate controls.", "Testing both levers before you set off.");
            yield return null;

            Assert.AreEqual("Explaining · control 1 of 3", Child<TMP_Text>(panel, "Badge/Text").text);
            Assert.AreEqual("The control being explained", Child<TMP_Text>(panel, "ItemCard/Heading").text);
            Assert.AreEqual("Item 1 of 3", Child<TMP_Text>(panel, "ItemCard/Counter").text);
            Assert.AreEqual("Rear brake lever", Child<TMP_Text>(panel, "ItemCard/Item/Text/Title").text);
            Assert.AreEqual("Both levers are separate controls.", Child<TMP_Text>(panel, "Explanation/Text").text);
        }

        #endregion

        #region Module 2

        [UnityTest]
        public IEnumerator Mounting_StepCardAdvancesAndHasNoFreeHandButton()
        {
            GameObject panel = Open("PF_Module02_UI", "Mounting");
            yield return null;

            Child<CardView>(panel, "StepCard").SetCounter(3, 4);
            yield return null;

            Assert.AreEqual("Step 3 of 4", Child<TMP_Text>(panel, "StepCard/Counter").text);
            Assert.AreEqual("Button_Primary_Default", Child<UnityEngine.UI.Image>(panel, "StepCard/Segments/Segment 3").sprite.name);
            Assert.AreEqual("Status_Pill_Default", Child<UnityEngine.UI.Image>(panel, "StepCard/Segments/Segment 4").sprite.name);
            Assert.IsNull(panel.GetComponentInChildren<UnityEngine.UI.Button>(true),
                          "Mounting is mounted-input only: no free-hand button.");
        }

        [UnityTest]
        public IEnumerator Debrief_RepairStripHighlightsOnlyTheCurrentStage()
        {
            GameObject panel = Open("PF_Module02_UI", "Debrief");
            yield return null;

            Child<ProgressView>(panel, "RepairSequence").SetStep(3);
            Child<CardView>(panel, "BeatCard").SetCounter(2, 4);
            yield return null;

            Assert.AreEqual(FontStyles.Bold, Child<TMP_Text>(panel, "RepairSequence/Stage · Fades").fontStyle);
            Assert.AreEqual(FontStyles.Normal, Child<TMP_Text>(panel, "RepairSequence/Stage · Aid").fontStyle);
            Assert.AreEqual("Beat 2 of 4", Child<TMP_Text>(panel, "BeatCard/Counter").text);
        }

        #endregion
    }
}
#endif
