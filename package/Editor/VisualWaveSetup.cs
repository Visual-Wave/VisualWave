using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VisualWaveUnityLib;

namespace VisualWave.EditorTools
{
    // VisualWave > Setup Project: copies the starter files, builds the prefabs and the starter scene,
    // and registers the MCP server. Files that already exist are left as they are.
    public static class VisualWaveSetup
    {
        private const string StarterFolder = "Assets/VisualWaveStarter";
        private const string ScriptFolder = "Assets/StreamingAssets/VisualWaveScript";
        private const string ResourceRoot = "Assets/Resources/VisualWave";
        private const string StarterResources = ResourceRoot + "/Starter";
        private const string HandlerFolder = ResourceRoot + "/Handlers";
        private const string ScenePath = StarterFolder + "/VisualWaveStarter.unity";
        private const string PendingKey = "VisualWave.Setup.Pending";
        private const string FontImportKey = "VisualWave.Setup.FontImport";

        [MenuItem("VisualWave/Setup Project", priority = 0)]
        public static void SetupProject()
        {
            string starter = Path.Combine(PackagePath(), "Starter~");

            CopyNewFiles(Path.Combine(starter, "Scripts"), StarterFolder + "/Scripts");
            CopyNewFiles(Path.Combine(starter, "StreamingAssets"), ScriptFolder);
            CopyNewFiles(Path.Combine(starter, "Resources"), StarterResources);

            SessionState.SetBool(PendingKey, true);
            SessionState.SetBool(FontImportKey, false);
            AssetDatabase.Refresh();
            Schedule();
        }

        // Not delayCall: that is not invoked while the editor window is in the background,
        // which left the setup half done whenever someone switched away during the compile.
        private static void Schedule()
        {
            EditorApplication.update -= Continue;
            EditorApplication.update += Continue;
        }

        [MenuItem("VisualWave/Install AI Server (MCP)", priority = 20)]
        public static void InstallServer()
        {
            string source = Path.Combine(PackagePath(), "Server~");
            string project = ProjectPath();
            if (!Directory.Exists(source))
            {
                Debug.LogWarning("[VisualWave] The package has no Server~ folder, so the MCP server was not installed.");
                return;
            }

            string target = Path.Combine(project, ".visualwave", "server");
            try
            {
                Directory.CreateDirectory(target);
                foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
                {
                    string destination = Path.Combine(target, Path.GetRelativePath(source, file));
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.Copy(file, destination, true);
                }
            }
            catch (IOException exception)
            {
                Debug.LogWarning($"[VisualWave] Could not update the MCP server. Close the AI tool that is using it and try again. {exception.Message}");
                return;
            }

            RegisterServer(project);
            IgnoreInGit(project);
        }

        [InitializeOnLoadMethod]
        private static void ResumeAfterReload()
        {
            if (SessionState.GetBool(PendingKey, false))
            {
                Schedule();
            }
        }

        // Runs on every editor update until the setup can finish.
        private static void Continue()
        {
            if (!SessionState.GetBool(PendingKey, false))
            {
                EditorApplication.update -= Continue;
                return;
            }

            // Scenes cannot be built in play mode, and the starter scripts have to be compiled first.
            if (EditorApplication.isPlayingOrWillChangePlaymode
                || EditorApplication.isCompiling
                || EditorApplication.isUpdating
                || !EnsureTextMeshProResources()
                || StarterType("StarterGameDriver") == null)
            {
                return;
            }

            EditorApplication.update -= Continue;
            SessionState.SetBool(PendingKey, false);
            BuildPrefabs();
            BuildScene();
            InstallServer();
            Debug.Log($"[VisualWave] Setup finished. Open {ScenePath} and press Play.");
        }

        // TextMeshPro needs its settings and default font inside Assets.
        private static bool EnsureTextMeshProResources()
        {
            if (AssetDatabase.FindAssets("t:TMP_Settings").Length > 0)
            {
                return true;
            }

            if (!SessionState.GetBool(FontImportKey, false))
            {
                SessionState.SetBool(FontImportKey, true);
                var ugui = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui");
                AssetDatabase.ImportPackage(Path.Combine(ugui.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage"), false);
            }

            return false;
        }

        private static void BuildPrefabs()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { StarterResources + "/Art" }))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.mipmapEnabled = false;
                    importer.SaveAndReimport();
                }
            }

            GameObject lineBox = Prefab(StarterResources + "/LineBackground.prefab", BuildLineBox);
            GameObject choice = Prefab(StarterResources + "/BranchItem.prefab", BuildChoice);
            Prefab(StarterResources + "/CustomEffect_Black.prefab", () => BuildCover("CustomEffect_Black", Color.black));
            Prefab(StarterResources + "/CustomEffect_White.prefab", () => BuildCover("CustomEffect_White", Color.white));

            Handler("Audio", root =>
            {
                Component handler = Add(root, "StarterAudioHandler");
                AudioSource music = root.AddComponent<AudioSource>();
                AudioSource effects = root.AddComponent<AudioSource>();
                music.playOnAwake = false;
                effects.playOnAwake = false;
                Set(handler, "m_music", music);
                Set(handler, "m_effects", effects);
            });

            Handler("Background", root =>
            {
                Component handler = Add(root, "StarterBackgroundHandler");
                Set(handler, "m_back", Picture("Back", root.transform, false));
                Set(handler, "m_front", Picture("Front", root.transform, false));
            });

            Handler("CGEffect", root => Set(Add(root, "StarterCGHandler"), "m_picture", Picture("Picture", root.transform, false)));

            Handler("Character", root => Add(root, "StarterCharacterHandler"));
            Handler("PropEffect", root => Add(root, "StarterPropEffectHandler"));
            Handler("CameraEffect", root => Add(root, "StarterCameraEffectHandler"));
            Handler("PostProcess", root => Add(root, "StarterPostProcessHandler"));
            Handler("CustomEffect", root => Add(root, "StarterCustomEffectHandler"));

            Handler("Line", root =>
            {
                Component handler = Add(root, "StarterLineHandler");
                var box = (GameObject)PrefabUtility.InstantiatePrefab(lineBox, root.transform);
                box.SetActive(false);
                Set(handler, "m_box", box.GetComponent(StarterType("StarterLineBox")));
            });

            Handler("Branch", root =>
            {
                Component handler = Add(root, "StarterBranchHandler");
                RectTransform list = Rect("List", root.transform);
                list.sizeDelta = new Vector2(920f, 520f);
                list.anchoredPosition = new Vector2(0f, 110f);
                var layout = list.gameObject.AddComponent<VerticalLayoutGroup>();
                layout.childAlignment = TextAnchor.MiddleCenter;
                layout.spacing = 22f;
                layout.childControlWidth = false;
                layout.childControlHeight = false;
                layout.childForceExpandHeight = false;
                Set(handler, "m_list", list);
                Set(handler, "m_itemPrefab", choice.GetComponent(StarterType("StarterBranchItem")));
            });

            Asset<HandlerPrefabPathTable>(ResourceRoot + "/Configs/HandlerPrefabPathTable.asset");
            Asset<BasesPrefabPathTable>(ResourceRoot + "/Configs/BasesPrefabPathTable.asset");
            Prefab(ResourceRoot + "/Bases/VisualWaveBase.prefab", BuildBase);
            AssetDatabase.SaveAssets();
        }

        private static GameObject BuildLineBox()
        {
            RectTransform box = Rect("LineBackground", null);
            box.anchorMin = new Vector2(0f, 0f);
            box.anchorMax = new Vector2(1f, 0f);
            box.pivot = new Vector2(0.5f, 0f);
            box.anchoredPosition = new Vector2(0f, 36f);
            box.sizeDelta = new Vector2(-160f, 290f);
            Fill(box.gameObject, new Color(0.07f, 0.08f, 0.11f, 0.9f), false);

            TextMeshProUGUI speaker = Text("Name", box, 40f, new Color(1f, 0.82f, 0.48f), TextAlignmentOptions.TopLeft);
            Inset(speaker.rectTransform, 60f, 60f, 26f, 190f);
            TextMeshProUGUI body = Text("Body", box, 36f, Color.white, TextAlignmentOptions.TopLeft);
            Inset(body.rectTransform, 60f, 60f, 96f, 30f);

            Component line = Add(box.gameObject, "StarterLineBox");
            Set(line, "m_name", speaker);
            Set(line, "m_body", body);
            return box.gameObject;
        }

        private static GameObject BuildChoice()
        {
            RectTransform choice = Rect("BranchItem", null);
            choice.sizeDelta = new Vector2(920f, 96f);
            Image face = Fill(choice.gameObject, Color.white, true);
            var button = choice.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            ColorBlock colors = button.colors;
            colors.normalColor = new Color(0.10f, 0.12f, 0.18f, 0.95f);
            colors.highlightedColor = new Color(0.20f, 0.25f, 0.38f, 0.98f);
            colors.selectedColor = colors.normalColor;
            colors.pressedColor = new Color(0.30f, 0.37f, 0.55f, 1f);
            button.colors = colors;

            TextMeshProUGUI label = Text("Label", choice, 36f, Color.white, TextAlignmentOptions.Center);
            Inset(label.rectTransform, 32f, 32f, 8f, 8f);

            Component item = Add(choice.gameObject, "StarterBranchItem");
            Set(item, "m_button", button);
            Set(item, "m_label", label);
            return choice.gameObject;
        }

        private static GameObject BuildCover(string name, Color color)
        {
            RectTransform cover = Rect(name, null);
            Stretch(cover);
            Fill(cover.gameObject, color, false);
            cover.gameObject.AddComponent<CanvasGroup>();
            return cover.gameObject;
        }

        private static GameObject BuildBase()
        {
            var root = new GameObject("VisualWaveBase");
            root.AddComponent<ChiefVisualWaveManager>();

            var screen = new GameObject("Screen", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            screen.transform.SetParent(root.transform, false);
            screen.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = screen.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var control = screen.AddComponent<VisualWaveScreenControl>();
            Set(control, "m_handlerPathTable", AssetDatabase.LoadAssetAtPath<HandlerPrefabPathTable>(ResourceRoot + "/Configs/HandlerPrefabPathTable.asset"));

            // Sibling order is draw order.
            foreach (string name in new[] { "Audio", "Background", "CGEffect", "Character", "PropEffect", "CameraEffect", "PostProcess", "Line", "", "Branch", "CustomEffect" })
            {
                if (name.Length == 0)
                {
                    RectTransform catcher = Rect("ClickToContinue", screen.transform);
                    Stretch(catcher);
                    Fill(catcher.gameObject, Color.clear, true);
                    Add(catcher.gameObject, "StarterGameDriver");
                    continue;
                }

                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{HandlerFolder}/Default{name}Handler.prefab");
                var handler = (GameObject)PrefabUtility.InstantiatePrefab(prefab, screen.transform);
                handler.name = $"Default{name}Handler";
            }

            return root;
        }

        private static void BuildScene()
        {
            if (File.Exists(ScenePath))
            {
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                Debug.LogWarning("[VisualWave] The starter scene was not created. Run VisualWave > Setup Project again when your scene is saved.");
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0f, 0f, -10f);
            var view = camera.GetComponent<Camera>();
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Color.black;
            view.orthographic = true;

            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ResourceRoot + "/Bases/VisualWaveBase.prefab"), scene);

            // Use the Input System module when that package is installed.
            var events = new GameObject("EventSystem", typeof(EventSystem));
            Type inputModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            events.AddComponent(inputModule ?? typeof(StandaloneInputModule));

            EditorSceneManager.SaveScene(scene, ScenePath);
            if (EditorBuildSettings.scenes.All(entry => entry.path != ScenePath))
            {
                EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(ScenePath, true)).ToArray();
            }
        }

        private static void RegisterServer(string project)
        {
            string path = Path.Combine(project, ".mcp.json");
            JObject config;
            try
            {
                config = File.Exists(path) ? JObject.Parse(File.ReadAllText(path)) : new JObject();
            }
            catch (JsonException)
            {
                Debug.LogWarning("[VisualWave] .mcp.json is not valid JSON, so it was left unchanged.");
                return;
            }

            if (config["mcpServers"] is not JObject servers)
            {
                config["mcpServers"] = servers = new JObject();
            }

            const string root = "${CLAUDE_PROJECT_DIR:-.}";
            servers["visualwave"] = new JObject
            {
                ["command"] = "dotnet",
                ["args"] = new JArray(root + "/.visualwave/server/VisualWaveServer.dll", "--mcp", root + "/" + ScriptFolder),
            };

            File.WriteAllText(path, config.ToString(Formatting.Indented) + "\n");
        }

        private static void IgnoreInGit(string project)
        {
            string path = Path.Combine(project, ".gitignore");
            if (File.Exists(path) && !File.ReadAllText(path).Contains(".visualwave/"))
            {
                File.AppendAllText(path, "\n# Visual Wave MCP server, reinstalled by VisualWave > Install AI Server\n.visualwave/\n");
            }
        }

        private static string PackagePath()
        {
            return UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(VisualWaveSetup).Assembly).resolvedPath;
        }

        private static string ProjectPath()
        {
            return Path.GetDirectoryName(Application.dataPath);
        }

        private static void CopyNewFiles(string source, string assetFolder)
        {
            foreach (string file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
            {
                if (file.EndsWith(".meta"))
                {
                    continue;
                }

                string destination = Path.Combine(ProjectPath(), assetFolder, Path.GetRelativePath(source, file));
                if (!File.Exists(destination))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(destination));
                    File.Copy(file, destination);
                }
            }
        }

        private static Type StarterType(string name)
        {
            return TypeCache.GetTypesDerivedFrom<MonoBehaviour>().FirstOrDefault(type => type.FullName == "VisualWave.Starter." + name);
        }

        private static Component Add(GameObject target, string starterTypeName)
        {
            return target.AddComponent(StarterType(starterTypeName));
        }

        private static void Set(UnityEngine.Object target, string field, UnityEngine.Object value)
        {
            var serialized = new SerializedObject(target);
            serialized.FindProperty(field).objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string assetPath)
        {
            Directory.CreateDirectory(Path.Combine(ProjectPath(), Path.GetDirectoryName(assetPath)));
            AssetDatabase.Refresh();
        }

        private static GameObject Prefab(string path, Func<GameObject> build)
        {
            var existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            EnsureFolder(path);
            GameObject instance = build();
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(instance, path);
            UnityEngine.Object.DestroyImmediate(instance);
            return saved;
        }

        private static void Handler(string name, Action<GameObject> configure)
        {
            Prefab($"{HandlerFolder}/Default{name}Handler.prefab", () =>
            {
                RectTransform root = Rect($"Default{name}Handler", null);
                Stretch(root);
                configure(root.gameObject);
                return root.gameObject;
            });
        }

        private static void Asset<T>(string path) where T : ScriptableObject
        {
            if (AssetDatabase.LoadAssetAtPath<T>(path) == null)
            {
                EnsureFolder(path);
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), path);
            }
        }

        private static RectTransform Rect(string name, Transform parent)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static void Inset(RectTransform rect, float left, float right, float top, float bottom)
        {
            Stretch(rect);
            rect.offsetMin = new Vector2(left, bottom);
            rect.offsetMax = new Vector2(-right, -top);
        }

        private static Image Fill(GameObject target, Color color, bool bisClickable)
        {
            var image = target.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = bisClickable;
            return image;
        }

        private static Image Picture(string name, Transform parent, bool bisVisible)
        {
            RectTransform rect = Rect(name, parent);
            Stretch(rect);
            Image image = Fill(rect.gameObject, Color.white, false);
            image.enabled = bisVisible;
            return image;
        }

        private static TextMeshProUGUI Text(string name, Transform parent, float size, Color color, TextAlignmentOptions alignment)
        {
            var text = Rect(name, parent).gameObject.AddComponent<TextMeshProUGUI>();
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }
    }
}
