using System.Collections.Generic;
using PirateCove.Core;
using PirateCove.Game;
using SlotKit;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace PirateCove.Editor
{
    // Builds every generated asset and the game scene. Change this, not the scene.
    public static partial class PirateCoveBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/PirateCove.unity";

        private const string Materials = "Assets/_Project/Art/Materials";
        private const string Prefabs = "Assets/_Project/Prefabs";
        private const string Fonts = "Assets/_Project/Art/Fonts";
        private const float ReelSpacing = 1.5f;
        private const int ViewsPerReel = 6;
        private const float BackdropDistance = 180f;
        // Lens of the Blender cameras, on a 36 mm wide sensor
        private const float SensorWidth = 36f;
        private const float GameLens = 42f;
        private const float BackdropLens = 28f;

        private static readonly Vector3 CameraPosition = new Vector3(-1.9f, 0.9f, -17f);
        private static readonly Vector3 CameraTarget = new Vector3(0.12f, 0.42f, 0f);

        private static readonly Dictionary<string, Mesh> Meshes = new Dictionary<string, Mesh>();
        private static Material symbolMaterial;
        private static Material machineMaterial;
        private static Material winMaterial;
        private static Material sandMaterial;
        private static Material backdropMaterial;
        private static TMP_FontAsset font;

        [MenuItem("Pirate Cove/Build Everything")]
        public static void BuildEverything()
        {
            // First, because opening a scene unloads assets that are only held here
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateFolders();
            ApplyProjectSettings();
            PirateCoveImporter.Apply();
            LoadMeshes();
            BuildMaterials();
            font = BuildFont("Cinzel-Bold");
            SymbolSet symbols = BuildSymbolSet();
            SymbolView symbolPrefab = BuildSymbolPrefab();
            BuildScene(scene, symbols, symbolPrefab);
            AssetDatabase.SaveAssets();
            Debug.Log("[PirateCove] Build Everything finished");
        }

        [MenuItem("Pirate Cove/Open Game Scene")]
        public static void OpenGameScene()
        {
            EditorSceneManager.OpenScene(ScenePath);
        }

        private static void CreateFolders()
        {
            foreach (string folder in new[] { Materials, Prefabs, "Assets/_Project/Scenes", "Assets/_Project/ScriptableObjects" })
            {
                System.IO.Directory.CreateDirectory(folder);
            }

            AssetDatabase.Refresh();
        }

        private static void ApplyProjectSettings()
        {
            PlayerSettings.productName = "Pirate Cove";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            QualitySettings.antiAliasing = 4;
            QualitySettings.shadowDistance = 45f;
            QualitySettings.shadows = ShadowQuality.All;
            QualitySettings.shadowResolution = ShadowResolution.High;
        }

        private static void LoadMeshes()
        {
            Meshes.Clear();
            foreach (string model in new[] { "Symbols", "Machine" })
            {
                foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(PirateCoveImporter.Art + "/Models/" + model + ".fbx"))
                {
                    if (asset is Mesh mesh)
                    {
                        Meshes[mesh.name] = mesh;
                    }
                }
            }
        }

        private static void BuildMaterials()
        {
            symbolMaterial = AtlasMaterial("Symbols");
            machineMaterial = AtlasMaterial("Machine");
            winMaterial = PlainMaterial("WinTile", new Color(1f, 0.62f, 0.16f), 0.1f, 0.6f);
            winMaterial.EnableKeyword("_EMISSION");
            winMaterial.SetColor("_EmissionColor", new Color(0.75f, 0.36f, 0.05f));
            sandMaterial = PlainMaterial("Sand", new Color(0.62f, 0.40f, 0.17f), 0f, 0.2f);
            backdropMaterial = SaveMaterial("Backdrop", Shader.Find("Unlit/Texture"));
            backdropMaterial.mainTexture = Texture("T_Backdrop.png");
        }

        private static Material AtlasMaterial(string atlas)
        {
            Material material = SaveMaterial(atlas, Shader.Find("Standard"));
            material.mainTexture = Texture("T_" + atlas + "_Albedo.png");
            material.SetTexture("_MetallicGlossMap", Texture("T_" + atlas + "_Surface.png"));
            material.EnableKeyword("_METALLICGLOSSMAP");
            material.SetFloat("_GlossMapScale", 0.95f);
            material.enableInstancing = true;
            return material;
        }

        private static Material PlainMaterial(string name, Color colour, float metallic, float smoothness)
        {
            Material material = SaveMaterial(name, Shader.Find("Standard"));
            material.color = colour;
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Glossiness", smoothness);
            return material;
        }

        private static Material SaveMaterial(string name, Shader shader)
        {
            string path = Materials + "/M_" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = shader;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture Texture(string file)
        {
            return AssetDatabase.LoadAssetAtPath<Texture>(PirateCoveImporter.Art + "/Textures/" + file);
        }

        private static TMP_FontAsset BuildFont(string name)
        {
            string path = Fonts + "/" + name + " SDF.asset";
            var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (existing != null)
            {
                return existing;
            }

            TMP_FontAsset created = TMP_FontAsset.CreateFontAsset(AssetDatabase.LoadAssetAtPath<Font>(Fonts + "/" + name + ".ttf"));
            created.name = name + " SDF";
            AssetDatabase.CreateAsset(created, path);
            created.atlasTexture.name = name + " Atlas";
            created.material.name = name + " Material";
            AssetDatabase.AddObjectToAsset(created.atlasTexture, created);
            AssetDatabase.AddObjectToAsset(created.material, created);
            created.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 .,!-+x");
            EditorUtility.SetDirty(created);
            AssetDatabase.SaveAssets();
            return created;
        }

        private static SymbolSet BuildSymbolSet()
        {
            const string Path = "Assets/_Project/ScriptableObjects/PirateSymbols.asset";
            var symbols = AssetDatabase.LoadAssetAtPath<SymbolSet>(Path);
            if (symbols == null)
            {
                symbols = ScriptableObject.CreateInstance<SymbolSet>();
                AssetDatabase.CreateAsset(symbols, Path);
            }

            SymbolDefinition[] definitions = PirateMachine.Create().Symbols;
            var models = new Mesh[definitions.Length];
            for (int symbol = 0; symbol < definitions.Length; symbol++)
            {
                string id = definitions[symbol].Id;
                models[symbol] = Meshes[char.ToUpperInvariant(id[0]) + id.Substring(1)];
            }

            symbols.Setup(models);
            EditorUtility.SetDirty(symbols);
            return symbols;
        }

        private static SymbolView BuildSymbolPrefab()
        {
            GameObject root = new GameObject("Symbol_root");
            MeshRenderer tile = AddMesh(root.transform, "Tile_mesh", "Tile", machineMaterial, new Vector3(0f, 0f, -0.03f));
            Transform model = AddGroup(root.transform, "Model_root");
            MeshRenderer body = AddMesh(model, "Body_mesh", "Chest", symbolMaterial, Vector3.zero);
            MeshRenderer lid = AddMesh(model, "Lid_mesh", "ChestLid", symbolMaterial, new Vector3(0f, 0.08f, 0.32f));
            var view = root.AddComponent<SymbolView>();
            view.Setup(body.GetComponent<MeshFilter>(), model, lid.transform, tile, machineMaterial, winMaterial);
            view.ResetPose();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, Prefabs + "/P_Symbol.prefab");
            Object.DestroyImmediate(root);
            return prefab.GetComponent<SymbolView>();
        }

        private static void BuildScene(Scene scene, SymbolSet symbols, SymbolView symbolPrefab)
        {
            BuildLighting();
            BuildScenery();

            Transform game = AddGroup(null, "Game_root");
            var tweens = AddGroup(game, "Tweens_root").gameObject.AddComponent<TweenRunner>();
            Camera camera = BuildCamera(game, tweens, out CameraRig rig);
            MachineView machine = BuildMachine(game, symbols, symbolPrefab, tweens);
            SpinButton button = BuildSpinButton(game, tweens);
            CoinBurst coins = BuildCoinBurst(game);
            HudView hud = BuildHud(game, camera, tweens);

            var presenter = AddGroup(game, "WinPresenter_root").gameObject.AddComponent<WinPresenter>();
            presenter.Setup(machine, hud, coins, rig, tweens);
            game.gameObject.AddComponent<GameBootstrap>().Setup(machine, button, hud, presenter);
            new GameObject("EventSystem_root", typeof(EventSystem), typeof(StandaloneInputModule));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void BuildLighting()
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.52f, 0.66f);
            RenderSettings.ambientEquatorColor = new Color(0.58f, 0.44f, 0.40f);
            RenderSettings.ambientGroundColor = new Color(0.36f, 0.25f, 0.16f);
            RenderSettings.defaultReflectionMode = DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = Texture("T_Reflections.hdr");
            RenderSettings.reflectionIntensity = 1f;
            Transform lights = AddGroup(null, "Lights_root");
            AddLight(lights, "Sun_light", new Vector3(-7f, 8f, -12f), new Color(1f, 0.87f, 0.70f), 1.25f, LightShadows.Soft);
            AddLight(lights, "Sky_light", new Vector3(9f, 4f, -9f), new Color(0.70f, 0.82f, 1f), 0.35f, LightShadows.None);
            AddLight(lights, "Sunset_light", new Vector3(-6f, 7f, 10f), new Color(1f, 0.58f, 0.30f), 0.6f, LightShadows.None);
        }

        private static void AddLight(Transform parent, string name, Vector3 from, Color colour, float intensity, LightShadows shadows)
        {
            var light = AddGroup(parent, name).gameObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.LookRotation(-from);
            light.color = colour;
            light.intensity = intensity;
            light.shadows = shadows;
            light.shadowStrength = 0.75f;
        }

        private static Camera BuildCamera(Transform parent, TweenRunner tweens, out CameraRig rig)
        {
            rig = AddGroup(parent, "Camera_root").gameObject.AddComponent<CameraRig>();
            var camera = AddGroup(rig.transform, "Main_cam").gameObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.localPosition = CameraPosition;
            camera.transform.localRotation = Quaternion.LookRotation(CameraTarget - CameraPosition);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.42f, 0.28f, 0.42f);
            camera.nearClipPlane = 0.5f;
            camera.farClipPlane = 300f;
            float height = SensorWidth * 9f / 16f;
            camera.fieldOfView = 2f * Mathf.Atan(height * 0.5f / GameLens) * Mathf.Rad2Deg;
            camera.gameObject.AddComponent<AudioListener>();
            camera.gameObject.AddComponent<PhysicsRaycaster>();
            rig.Setup(camera, tweens, camera.fieldOfView);
            return camera;
        }

        private static MachineView BuildMachine(Transform parent, SymbolSet symbols, SymbolView symbolPrefab, TweenRunner tweens)
        {
            Transform root = AddGroup(parent, "Machine_root");
            AddMesh(root, "Frame_mesh", "Frame", machineMaterial, Vector3.zero);
            AddMesh(root, "Sign_mesh", "Sign", machineMaterial, Vector3.zero);
            AddMesh(root, "Drum_mesh", "Drum", machineMaterial, Vector3.zero);
            MeshRenderer skull = AddMesh(root, "Skull_mesh", "Skull", symbolMaterial, new Vector3(-4.28f, 3.42f, -0.15f));
            skull.transform.localRotation = Quaternion.Euler(0f, 14f, 0f);
            AddMesh(root, "Anchor_mesh", "Anchor", symbolMaterial, new Vector3(4.28f, 3.55f, -0.15f));

            var reels = new ReelView[5];
            for (int reel = 0; reel < reels.Length; reel++)
            {
                reels[reel] = BuildReel(root, reel, symbols, symbolPrefab, tweens);
            }

            var machine = root.gameObject.AddComponent<MachineView>();
            machine.Setup(reels);
            return machine;
        }

        private static ReelView BuildReel(Transform parent, int reel, SymbolSet symbols, SymbolView symbolPrefab, TweenRunner tweens)
        {
            Transform root = AddGroup(parent, "Reel" + (reel + 1) + "_root");
            root.localPosition = new Vector3((reel - 2) * ReelSpacing, 0f, 0f);
            var views = new SymbolView[ViewsPerReel];
            for (int viewIndex = 0; viewIndex < ViewsPerReel; viewIndex++)
            {
                views[viewIndex] = (SymbolView)PrefabUtility.InstantiatePrefab(symbolPrefab, root);
                views[viewIndex].name = "Symbol" + (viewIndex + 1) + "_root";
            }

            var view = root.gameObject.AddComponent<ReelView>();
            view.Setup(views, tweens, symbols);
            return view;
        }

        private static SpinButton BuildSpinButton(Transform parent, TweenRunner tweens)
        {
            Transform root = AddGroup(parent, "Spin_btn");
            root.localPosition = new Vector3(5.8f, -1.55f, -1.3f);
            // The button looks straight at the player, so its label stays centred
            root.localRotation = Quaternion.LookRotation(root.position - CameraPosition);
            AddMesh(root, "Base_mesh", "ButtonBase", machineMaterial, Vector3.zero);
            Transform cap = AddGroup(root, "Cap_root");
            AddMesh(cap, "Cap_mesh", "ButtonCap", machineMaterial, Vector3.zero);
            AddMesh(cap, "Label_mesh", "ButtonLabel", machineMaterial, Vector3.zero);
            Transform arrows = AddGroup(cap, "Arrows_root");
            AddMesh(arrows, "Arrows_mesh", "ButtonArrows", machineMaterial, Vector3.zero);
            var area = root.gameObject.AddComponent<SphereCollider>();
            area.radius = 1.05f;
            var button = root.gameObject.AddComponent<SpinButton>();
            button.Setup(cap, arrows, tweens);
            return button;
        }

        private static CoinBurst BuildCoinBurst(Transform parent)
        {
            Transform root = AddGroup(parent, "Coins_root");
            var particles = AddGroup(root, "Coins_vfx").gameObject.AddComponent<ParticleSystem>();
            particles.transform.localRotation = Quaternion.Euler(-68f, 0f, 0f);
            ParticleSystem.MainModule main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.4f, 2.4f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.7f, 1.1f);
            main.startRotation3D = true;
            var anyAngle = new ParticleSystem.MinMaxCurve(0f, 2f * Mathf.PI);
            main.startRotationX = anyAngle;
            main.startRotationY = anyAngle;
            main.startRotationZ = anyAngle;
            main.gravityModifier = 0.9f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 700;
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 24f;
            shape.radius = 0.25f;
            ParticleSystem.RotationOverLifetimeModule turning = particles.rotationOverLifetime;
            turning.enabled = true;
            turning.separateAxes = true;
            turning.x = new ParticleSystem.MinMaxCurve(-9f, 9f);
            turning.y = new ParticleSystem.MinMaxCurve(-9f, 9f);
            var drawing = particles.GetComponent<ParticleSystemRenderer>();
            drawing.renderMode = ParticleSystemRenderMode.Mesh;
            drawing.mesh = Meshes["Coin"];
            drawing.sharedMaterial = symbolMaterial;
            drawing.shadowCastingMode = ShadowCastingMode.Off;
            var burst = root.gameObject.AddComponent<CoinBurst>();
            burst.Setup(particles);
            return burst;
        }

        private static void BuildScenery()
        {
            Transform root = AddGroup(null, "Scenery_root");
            AddMesh(root, "Sand_mesh", "Sand", sandMaterial, Vector3.zero);
            AddMesh(root, "Treasure_mesh", "Treasure", symbolMaterial, Vector3.zero);
            AddProp(root, "PalmFarLeft_mesh", "Palm", machineMaterial, new Vector3(-10.6f, -3.6f, 6f), 0f, 1.25f);
            AddProp(root, "PalmLeft_mesh", "Palm", machineMaterial, new Vector3(-8.4f, -3.6f, 9f), -30f, 1.05f);
            AddProp(root, "PalmRight_mesh", "Palm", machineMaterial, new Vector3(10.6f, -3.6f, 7f), 180f, 1.25f);
            AddProp(root, "PalmFarRight_mesh", "Palm", machineMaterial, new Vector3(13.5f, -3.6f, 13f), -150f, 1f);
            AddProp(root, "BarrelRight_mesh", "Barrel", machineMaterial, new Vector3(6.7f, -1.9f, 3.2f), 0f, 1.25f);
            AddProp(root, "BarrelFarRight_mesh", "Barrel", machineMaterial, new Vector3(8.6f, -2.3f, 2.6f), -30f, 1.1f);
            AddProp(root, "BarrelLeft_mesh", "Barrel", machineMaterial, new Vector3(-8.6f, -2.1f, 2.8f), -30f, 1.2f);
            AddProp(root, "Compass_mesh", "Compass", symbolMaterial, new Vector3(-4.4f, -2.75f, -2.6f), -14f, 0.9f);
            AddProp(root, "Bomb_mesh", "Bomb", symbolMaterial, new Vector3(4.1f, -2.65f, -2.3f), 0f, 0.8f);
            Transform chest = AddProp(root, "Chest_mesh", "Chest", symbolMaterial, new Vector3(-6.2f, -1.75f, 0.1f), -22f, 2.1f);
            MeshRenderer lid = AddMesh(chest, "Lid_mesh", "ChestLid", symbolMaterial, new Vector3(0f, 0.08f, 0.32f));
            lid.transform.localRotation = Quaternion.Euler(105f, 0f, 0f);
            foreach (Transform item in root.GetComponentsInChildren<Transform>())
            {
                item.gameObject.isStatic = true;
            }

            BuildBackdrop(root);
        }

        private static void BuildBackdrop(Transform parent)
        {
            GameObject backdrop = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(backdrop.GetComponent<Collider>());
            backdrop.name = "Backdrop_mesh";
            backdrop.transform.SetParent(parent, false);
            Quaternion facing = Quaternion.LookRotation(CameraTarget - CameraPosition);
            backdrop.transform.SetPositionAndRotation(CameraPosition + facing * Vector3.forward * BackdropDistance, facing);
            float width = BackdropDistance * SensorWidth / BackdropLens;
            backdrop.transform.localScale = new Vector3(width, width * 9f / 16f, 1f);
            var drawing = backdrop.GetComponent<MeshRenderer>();
            drawing.sharedMaterial = backdropMaterial;
            drawing.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static Transform AddProp(Transform parent, string name, string mesh, Material material, Vector3 position, float yaw, float scale)
        {
            Transform prop = AddMesh(parent, name, mesh, material, position).transform;
            prop.localRotation = Quaternion.Euler(0f, yaw, 0f);
            prop.localScale = Vector3.one * scale;
            return prop;
        }

        private static MeshRenderer AddMesh(Transform parent, string name, string mesh, Material material, Vector3 position)
        {
            Transform holder = AddGroup(parent, name);
            holder.localPosition = position;
            holder.gameObject.AddComponent<MeshFilter>().sharedMesh = Meshes[mesh];
            var drawing = holder.gameObject.AddComponent<MeshRenderer>();
            drawing.sharedMaterial = material;
            return drawing;
        }

        private static Transform AddGroup(Transform parent, string name)
        {
            Transform group = new GameObject(name).transform;
            group.SetParent(parent, false);
            return group;
        }
    }
}
