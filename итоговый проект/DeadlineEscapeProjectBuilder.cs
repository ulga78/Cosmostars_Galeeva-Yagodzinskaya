using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[InitializeOnLoad]
public static class DeadlineEscapeProjectBuilder
{
    private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string GameScenePath = "Assets/Scenes/GameScene.unity";
    private const string FontSourcePath = "Assets/Fonts/DejaVuSans.ttf";
    private const string FontAssetPath = "Assets/Fonts/DeadlineEscape-SDF.asset";
    private const string IcoMeshPath = "Assets/Models/Generated/LowPolyIcosphere.asset";
    private const string ConeMeshPath = "Assets/Models/Generated/LowPolyCone.asset";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Krasotulechka.prefab";
    private const string WallPrefabPath = "Assets/Prefabs/Environment/WallSegment.prefab";
    private const string ExitPrefabPath = "Assets/Prefabs/Environment/Exit.prefab";
    private const string DeadlinePrefabPath = "Assets/Prefabs/DeadlineCube.prefab";

    private const int MazeSize = 8;
    private const float CellSize = 2.25f;
    private const float WallHeight = 2.05f;
    private const float WallThickness = 0.22f;

    private static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();
    private static TMP_FontAsset fontAsset;
    private static Mesh icoMesh;
    private static Mesh coneMesh;

    private sealed class ItemDefinition
    {
        public string id;
        public string name;
        public string fileName;
        public string style;

        public ItemDefinition(string itemId, string itemName, string prefabName, string itemStyle)
        {
            id = itemId;
            name = itemName;
            fileName = prefabName;
            style = itemStyle;
        }
    }

    private sealed class MazeCell
    {
        public readonly bool[] walls = { true, true, true, true };
    }

    static DeadlineEscapeProjectBuilder()
    {
        EditorApplication.delayCall += EnsureProjectAssets;
    }

    [MenuItem("Tools/DEADLINE ESCAPE/Generate Project Assets")]
    public static void GenerateProjectAssets()
    {
        EnsureFolders();
        AssetDatabase.Refresh();

        if (File.Exists(MenuScenePath) && File.Exists(GameScenePath))
        {
            Debug.Log("DEADLINE ESCAPE scenes already exist. The generator did not overwrite them.");
            ConfigureBuildScenes();
            return;
        }

        LoadOrCreateFont();
        CreateMaterials();
        LoadOrCreateMeshes();
        CreateWallPrefab();
        CreatePlayerPrefab();
        CreateCollectiblePrefabs();
        CreateDeadlinePrefab();
        CreateExitPrefab();
        CreateMainMenuScene();
        CreateGameScene();
        ConfigureBuildScenes();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene(MenuScenePath, OpenSceneMode.Single);
        Debug.Log("DEADLINE ESCAPE assets generated. Open Assets/Scenes/MainMenu.unity to play.");
    }

    private static void EnsureProjectAssets()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += EnsureProjectAssets;
            return;
        }

        if (!File.Exists(MenuScenePath) || !File.Exists(GameScenePath))
            GenerateProjectAssets();
    }

    private static void EnsureFolders()
    {
        string[] folders =
        {
            "Assets/Scenes",
            "Assets/Scripts",
            "Assets/Editor",
            "Assets/Fonts",
            "Assets/Materials",
            "Assets/Models",
            "Assets/Models/Generated",
            "Assets/Prefabs",
            "Assets/Prefabs/Player",
            "Assets/Prefabs/Collectibles",
            "Assets/Prefabs/Environment",
            "Assets/Art",
            "Assets/Art/References",
            "Assets/Audio"
        };

        for (int i = 0; i < folders.Length; i++)
        {
            if (AssetDatabase.IsValidFolder(folders[i]))
                continue;

            int slash = folders[i].LastIndexOf('/');
            string parent = folders[i].Substring(0, slash);
            string name = folders[i].Substring(slash + 1);
            if (AssetDatabase.IsValidFolder(parent))
                AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static void LoadOrCreateFont()
    {
        fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (fontAsset != null)
            return;

        Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(FontSourcePath);
        if (sourceFont == null)
            sourceFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

        if (sourceFont == null)
        {
            Debug.LogWarning("No source font was found. Import TMP Essential Resources in the Unity Editor before playing.");
            fontAsset = TMP_Settings.defaultFontAsset;
            return;
        }

        TMP_FontAsset generatedFont = TMP_FontAsset.CreateFontAsset(sourceFont);
        if (generatedFont == null)
        {
            fontAsset = TMP_Settings.defaultFontAsset;
            return;
        }

        generatedFont.name = "DeadlineEscape-SDF";
        generatedFont.atlasPopulationMode = AtlasPopulationMode.Dynamic;
        AssetDatabase.CreateAsset(generatedFont, FontAssetPath);

        if (generatedFont.material != null && !AssetDatabase.Contains(generatedFont.material))
            AssetDatabase.AddObjectToAsset(generatedFont.material, generatedFont);
        if (generatedFont.atlasTexture != null && !AssetDatabase.Contains(generatedFont.atlasTexture))
            AssetDatabase.AddObjectToAsset(generatedFont.atlasTexture, generatedFont);

        AssetDatabase.SaveAssets();
        fontAsset = generatedFont;
    }

    private static void CreateMaterials()
    {
        Materials.Clear();
        CreateMaterial("Floor", new Color(0.13f, 0.17f, 0.22f));
        CreateMaterial("WallWarm", new Color(0.72f, 0.69f, 0.59f));
        CreateMaterial("WallCool", new Color(0.38f, 0.47f, 0.54f));
        CreateMaterial("Raven", new Color(0.055f, 0.075f, 0.12f));
        CreateMaterial("RavenWing", new Color(0.12f, 0.16f, 0.22f));
        CreateMaterial("Beak", new Color(0.94f, 0.39f, 0.13f));
        CreateMaterial("Eye", new Color(0.96f, 0.9f, 0.7f));
        CreateMaterial("Pupil", new Color(0.035f, 0.045f, 0.07f));
        CreateMaterial("Red", new Color(0.82f, 0.11f, 0.12f));
        CreateMaterial("RedBright", new Color(1f, 0.28f, 0.21f), true);
        CreateMaterial("Cream", new Color(0.93f, 0.88f, 0.72f));
        CreateMaterial("Paper", new Color(0.82f, 0.8f, 0.69f));
        CreateMaterial("Blue", new Color(0.075f, 0.22f, 0.52f));
        CreateMaterial("BlueLight", new Color(0.23f, 0.46f, 0.78f));
        CreateMaterial("Coffee", new Color(0.39f, 0.23f, 0.13f));
        CreateMaterial("Orange", new Color(0.96f, 0.34f, 0.07f));
        CreateMaterial("Green", new Color(0.14f, 0.43f, 0.28f));
        CreateMaterial("GreenLight", new Color(0.27f, 0.61f, 0.33f));
        CreateMaterial("Gold", new Color(0.94f, 0.65f, 0.19f), true);
        CreateMaterial("Teal", new Color(0.2f, 0.48f, 0.49f));
        CreateMaterial("Black", new Color(0.025f, 0.03f, 0.04f));
        CreateMaterial("Silver", new Color(0.55f, 0.61f, 0.66f));
        CreateMaterial("Window", new Color(0.29f, 0.56f, 0.68f), true);
        CreateMaterial("Olive", new Color(0.57f, 0.63f, 0.26f));
        CreateMaterial("Carrot", new Color(0.92f, 0.39f, 0.11f));
        CreateMaterial("Pea", new Color(0.34f, 0.56f, 0.22f));
        CreateMaterial("Page", new Color(0.88f, 0.84f, 0.7f));
    }

    private static Material CreateMaterial(string name, Color color, bool emission = false)
    {
        string path = "Assets/Materials/" + name + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            Shader shader = Shader.Find("Standard");
            if (shader == null)
                shader = Shader.Find("Diffuse");
            material = new Material(shader);
            material.name = name;
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;
        if (material.HasProperty("_Glossiness"))
            material.SetFloat("_Glossiness", 0.08f);
        material.enableInstancing = true;
        if (emission && material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * 0.32f);
        }

        Materials[name] = material;
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material Mat(string name)
    {
        Material material;
        if (Materials.TryGetValue(name, out material) && material != null)
            return material;

        material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + name + ".mat");
        if (material != null)
            Materials[name] = material;
        return material;
    }

    private static void LoadOrCreateMeshes()
    {
        icoMesh = LoadOrCreateMesh(IcoMeshPath, BuildFlatIcosphere);
        coneMesh = LoadOrCreateMesh(ConeMeshPath, BuildLowPolyCone);
    }

    private static Mesh LoadOrCreateMesh(string path, Func<Mesh> build)
    {
        Mesh mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh != null)
            return mesh;

        mesh = build();
        mesh.name = Path.GetFileNameWithoutExtension(path);
        AssetDatabase.CreateAsset(mesh, path);
        return mesh;
    }

    private static Mesh BuildFlatIcosphere()
    {
        float t = (1f + Mathf.Sqrt(5f)) / 2f;
        Vector3[] points =
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1)
        };
        int[] faces =
        {
            0,11,5, 0,5,1, 0,1,7, 0,7,10, 0,10,11,
            1,5,9, 5,11,4, 11,10,2, 10,7,6, 7,1,8,
            3,9,4, 3,4,2, 3,2,6, 3,6,8, 3,8,9,
            4,9,5, 2,4,11, 6,2,10, 8,6,7, 9,8,1
        };

        Vector3[] flatVertices = new Vector3[faces.Length];
        int[] triangles = new int[faces.Length];
        for (int i = 0; i < faces.Length; i++)
        {
            flatVertices[i] = points[faces[i]].normalized;
            triangles[i] = i;
        }

        Mesh mesh = new Mesh();
        mesh.vertices = flatVertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Mesh BuildLowPolyCone()
    {
        const int segments = 7;
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        for (int i = 0; i < segments; i++)
        {
            float angleA = Mathf.PI * 2f * i / segments;
            float angleB = Mathf.PI * 2f * (i + 1) / segments;
            Vector3 a = new Vector3(Mathf.Cos(angleA) * 0.5f, -0.5f, Mathf.Sin(angleA) * 0.5f);
            Vector3 b = new Vector3(Mathf.Cos(angleB) * 0.5f, -0.5f, Mathf.Sin(angleB) * 0.5f);
            Vector3 tip = new Vector3(0f, 0.6f, 0f);

            int start = vertices.Count;
            vertices.Add(a);
            vertices.Add(tip);
            vertices.Add(b);
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);

            start = vertices.Count;
            vertices.Add(new Vector3(0f, -0.5f, 0f));
            vertices.Add(b);
            vertices.Add(a);
            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
        }

        Mesh mesh = new Mesh();
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void CreateWallPrefab()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(WallPrefabPath) != null)
            return;

        GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.name = "WallSegment";
        wall.GetComponent<Renderer>().sharedMaterial = Mat("WallWarm");
        PrefabUtility.SaveAsPrefabAsset(wall, WallPrefabPath);
        UnityEngine.Object.DestroyImmediate(wall);
    }

    private static void CreatePlayerPrefab()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath) != null)
            return;

        GameObject root = new GameObject("Krasotulechka");
        root.tag = "Player";
        CharacterController controller = root.AddComponent<CharacterController>();
       controller.height = 1.48f;
       controller.radius = 0.68f;
       controller.center = new Vector3(0f, 0.74f, 0f);
       controller.stepOffset = 0.25f;
       controller.slopeLimit = 45f;
       controller.skinWidth = 0.03f;
       controller.minMoveDistance = 0.001f;

        GameObject visualObject = new GameObject("Low Poly Crow");
        visualObject.transform.SetParent(root.transform, false);
        Transform visual = visualObject.transform;

        AddIcoSphere(visual, "Body", new Vector3(0f, 0.7f, 0f), new Vector3(0.58f, 0.45f, 0.78f), Mat("Raven"));
        AddIcoSphere(visual, "Chest", new Vector3(0f, 0.64f, 0.34f), new Vector3(0.38f, 0.34f, 0.38f), Mat("RavenWing"));
        AddIcoSphere(visual, "Head", new Vector3(0f, 1.08f, 0.34f), new Vector3(0.4f, 0.37f, 0.4f), Mat("Raven"));
        AddVisualPrimitive(visual, PrimitiveType.Cube, "Beak", new Vector3(0f, 1.02f, 0.58f), new Vector3(0.2f, 0.13f, 0.24f), Mat("Beak"), new Vector3(8f, 0f, 0f));

        AddIcoSphere(visual, "Left Wing", new Vector3(-0.42f, 0.72f, -0.02f), new Vector3(0.27f, 0.31f, 0.63f), Mat("RavenWing"), new Vector3(0f, 0f, -18f));
        AddIcoSphere(visual, "Right Wing", new Vector3(0.42f, 0.72f, -0.02f), new Vector3(0.27f, 0.31f, 0.63f), Mat("RavenWing"), new Vector3(0f, 0f, 18f));
        AddVisualPrimitive(visual, PrimitiveType.Cube, "Tail Feather A", new Vector3(-0.15f, 0.67f, -0.72f), new Vector3(0.16f, 0.12f, 0.5f), Mat("Raven"), new Vector3(-10f, 0f, -8f));
        AddVisualPrimitive(visual, PrimitiveType.Cube, "Tail Feather B", new Vector3(0f, 0.7f, -0.78f), new Vector3(0.16f, 0.12f, 0.57f), Mat("RavenWing"));
        AddVisualPrimitive(visual, PrimitiveType.Cube, "Tail Feather C", new Vector3(0.15f, 0.67f, -0.72f), new Vector3(0.16f, 0.12f, 0.5f), Mat("Raven"), new Vector3(10f, 0f, 8f));

        AddIcoSphere(visual, "Left Eye White", new Vector3(-0.17f, 1.16f, 0.64f), Vector3.one * 0.095f, Mat("Eye"));
        AddIcoSphere(visual, "Right Eye White", new Vector3(0.17f, 1.16f, 0.64f), Vector3.one * 0.095f, Mat("Eye"));
        AddIcoSphere(visual, "Left Pupil", new Vector3(-0.17f, 1.16f, 0.72f), Vector3.one * 0.045f, Mat("Pupil"));
        AddIcoSphere(visual, "Right Pupil", new Vector3(0.17f, 1.16f, 0.72f), Vector3.one * 0.045f, Mat("Pupil"));
        AddCylinderBetween(visual, "Left Leg", new Vector3(-0.19f, 0.15f, 0.08f), new Vector3(-0.19f, 0.35f, 0.08f), 0.075f, Mat("Beak"));
        AddCylinderBetween(visual, "Right Leg", new Vector3(0.19f, 0.15f, 0.08f), new Vector3(0.19f, 0.35f, 0.08f), 0.075f, Mat("Beak"));
        AddVisualPrimitive(visual, PrimitiveType.Cube, "Left Foot", new Vector3(-0.19f, 0.12f, 0.2f), new Vector3(0.27f, 0.07f, 0.25f), Mat("Beak"));
        AddVisualPrimitive(visual, PrimitiveType.Cube, "Right Foot", new Vector3(0.19f, 0.12f, 0.2f), new Vector3(0.27f, 0.07f, 0.25f), Mat("Beak"));

        GameObject sensor = new GameObject("Trigger Sensor");
        sensor.transform.SetParent(root.transform, false);
        sensor.transform.localPosition = new Vector3(0f, 0.76f, 0f);
        SphereCollider sensorCollider = sensor.AddComponent<SphereCollider>();
        sensorCollider.isTrigger = true;
        sensorCollider.radius = 0.58f;
        Rigidbody sensorBody = sensor.AddComponent<Rigidbody>();
        sensorBody.isKinematic = true;
        sensorBody.useGravity = false;
        sensorBody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;

        PlayerController playerController = root.AddComponent<PlayerController>();
        playerController.characterController = controller;
        playerController.visualRoot = visual;
        playerController.moveSpeed = 4.8f;

        PrefabUtility.SaveAsPrefabAsset(root, PlayerPrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static void CreateCollectiblePrefabs()
    {
        ItemDefinition[] items = GetItemDefinitions();
        for (int i = 0; i < items.Length; i++)
        {
            string path = "Assets/Prefabs/Collectibles/" + items[i].fileName + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
                CreateCollectiblePrefab(items[i], path);
        }
    }

    private static ItemDefinition[] GetItemDefinitions()
    {
        return new[]
        {
            new ItemDefinition("coffee", "Кофе", "Coffee", "coffee"),
            new ItemDefinition("tangerine", "Мандарин", "Tangerine", "tangerine"),
            new ItemDefinition("macbook", "MacBook", "MacBook", "macbook"),
            new ItemDefinition("headphones", "Наушники Marshall", "MarshallHeadphones", "headphones"),
            new ItemDefinition("pass", "Пропуск ВШЭ", "HSEPass", "pass"),
            new ItemDefinition("tote", "Шоппер ВШЭ", "HSETote", "tote"),
            new ItemDefinition("capital", "Капитал", "Capital", "capital"),
            new ItemDefinition("living-word", "Слово живое и мёртвое", "LivingWord", "living-word"),
            new ItemDefinition("write-less", "Пиши, сокращай", "WriteLess", "write-less"),
            new ItemDefinition("olivier", "Оливье", "Olivier", "olivier")
        };
    }

    private static void CreateCollectiblePrefab(ItemDefinition item, string path)
    {
        GameObject root = new GameObject(item.fileName);
        SphereCollider trigger = root.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 0.52f, 0f);
        trigger.radius = 0.76f;

        Collectible collectible = root.AddComponent<Collectible>();
        collectible.collectibleId = item.id;
        collectible.displayName = item.name;
        collectible.popupMessage = GameMessages.GetCollectibleMessage(item.id);

        GameObject visualObject = new GameObject("Model");
        visualObject.transform.SetParent(root.transform, false);
        Transform visual = visualObject.transform;

        switch (item.style)
        {
            case "coffee":
                AddVisualPrimitive(visual, PrimitiveType.Cylinder, "Paper Cup", new Vector3(0f, 0.46f, 0f), new Vector3(0.62f, 0.44f, 0.62f), Mat("Cream"));
                AddVisualPrimitive(visual, PrimitiveType.Cylinder, "Coffee Sleeve", new Vector3(0f, 0.48f, 0f), new Vector3(0.64f, 0.2f, 0.64f), Mat("Coffee"));
                AddVisualPrimitive(visual, PrimitiveType.Cylinder, "Lid", new Vector3(0f, 0.91f, 0f), new Vector3(0.67f, 0.08f, 0.67f), Mat("Black"));
                AddWorldText(visual, "COFFEE", new Vector3(0f, 0.5f, -0.325f), new Vector3(0f, 180f, 0f), new Vector2(3f, 0.7f), 3.5f, Mat("Cream"), 0.11f);
                break;
            case "tangerine":
                AddIcoSphere(visual, "Tangerine", new Vector3(0f, 0.56f, 0f), new Vector3(0.57f, 0.52f, 0.57f), Mat("Orange"));
                AddVisualPrimitive(visual, PrimitiveType.Cylinder, "Stem", new Vector3(0f, 1.08f, 0f), new Vector3(0.08f, 0.1f, 0.08f), Mat("Green"));
                AddIcoSphere(visual, "Leaf", new Vector3(0.1f, 1.08f, 0f), new Vector3(0.18f, 0.05f, 0.09f), Mat("GreenLight"), new Vector3(0f, 0f, -25f));
                break;
            case "macbook":
                AddVisualPrimitive(visual, PrimitiveType.Cube, "Laptop Base", new Vector3(0f, 0.17f, 0f), new Vector3(0.9f, 0.09f, 0.68f), Mat("Silver"));
                AddVisualPrimitive(visual, PrimitiveType.Cube, "Screen Frame", new Vector3(0f, 0.49f, 0.25f), new Vector3(0.88f, 0.07f, 0.61f), Mat("Silver"), new Vector3(73f, 0f, 0f));
                AddVisualPrimitive(visual, PrimitiveType.Cube, "Screen", new Vector3(0f, 0.5f, 0.235f), new Vector3(0.75f, 0.025f, 0.5f), Mat("Blue"), new Vector3(73f, 0f, 0f));
                AddWorldText(visual, "HSE", new Vector3(0f, 0.53f, 0.01f), new Vector3(-90f, 0f, 0f), new Vector2(4f, 1.5f), 4f, Mat("Cream"), 0.1f);
                break;
            case "headphones":
                AddVisualPrimitive(visual, PrimitiveType.Cylinder, "Left Ear Cup", new Vector3(-0.48f, 0.54f, 0f), new Vector3(0.24f, 0.2f, 0.28f), Mat("Black"), new Vector3(0f, 0f, 90f));
                AddVisualPrimitive(visual, PrimitiveType.Cylinder, "Right Ear Cup", new Vector3(0.48f, 0.54f, 0f), new Vector3(0.24f, 0.2f, 0.28f), Mat("Black"), new Vector3(0f, 0f, 90f));
                AddCylinderBetween(visual, "Band Left", new Vector3(-0.47f, 0.72f, 0f), new Vector3(-0.36f, 1.12f, 0f), 0.08f, Mat("Black"));
                AddCylinderBetween(visual, "Band Crown A", new Vector3(-0.36f, 1.12f, 0f), new Vector3(0f, 1.26f, 0f), 0.08f, Mat("Black"));
                AddCylinderBetween(visual, "Band Crown B", new Vector3(0f, 1.26f, 0f), new Vector3(0.36f, 1.12f, 0f), 0.08f, Mat("Black"));
                AddCylinderBetween(visual, "Band Right", new Vector3(0.36f, 1.12f, 0f), new Vector3(0.47f, 0.72f, 0f), 0.08f, Mat("Black"));
                AddIcoSphere(visual, "Marshall Badge L", new Vector3(-0.48f, 0.54f, -0.13f), Vector3.one * 0.07f, Mat("Cream"));
                AddIcoSphere(visual, "Marshall Badge R", new Vector3(0.48f, 0.54f, -0.13f), Vector3.one * 0.07f, Mat("Cream"));
                break;
            case "pass":
                AddVisualPrimitive(visual, PrimitiveType.Cube, "Blue Student Pass", new Vector3(0f, 0.45f, 0f), new Vector3(0.96f, 0.09f, 0.62f), Mat("Blue"));
                AddVisualPrimitive(visual, PrimitiveType.Cube, "Pass Emblem", new Vector3(-0.3f, 0.51f, 0f), new Vector3(0.18f, 0.025f, 0.3f), Mat("BlueLight"));
                AddWorldText(visual, "СТУДЕНЧЕСКИЙ\nБИЛЕТ", new Vector3(0.12f, 0.51f, -0.02f), new Vector3(-90f, 0f, 0f), new Vector2(5f, 2f), 3.4f, Mat("Cream"), 0.1f);
                break;
            case "tote":
                AddVisualPrimitive(visual, PrimitiveType.Cube, "Canvas Tote", new Vector3(0f, 0.47f, 0f), new Vector3(0.82f, 0.78f, 0.25f), Mat("Paper"));
                AddCylinderBetween(visual, "Left Handle", new Vector3(-0.25f, 0.83f, -0.02f), new Vector3(-0.25f, 1.32f, -0.02f), 0.075f, Mat("Cream"));
                AddCylinderBetween(visual, "Handle Top", new Vector3(-0.25f, 1.32f, -0.02f), new Vector3(0.25f, 1.32f, -0.02f), 0.075f, Mat("Cream"));
                AddCylinderBetween(visual, "Right Handle", new Vector3(0.25f, 1.32f, -0.02f), new Vector3(0.25f, 0.83f, -0.02f), 0.075f, Mat("Cream"));
                AddWorldText(visual, "ВШЭ", new Vector3(0f, 0.52f, -0.132f), new Vector3(0f, 180f, 0f), new Vector2(3f, 1.5f), 5f, Mat("Blue"), 0.1f);
                break;
            case "capital":
                CreateBook(visual, "Red Book", Mat("Red"), "КАПИТАЛ", Mat("Gold"));
                break;
            case "living-word":
                CreateBook(visual, "Living Word Book", Mat("Teal"), "СЛОВО ЖИВОЕ\nИ МЁРТВОЕ", Mat("Cream"));
                break;
            case "write-less":
                CreateBook(visual, "Write Less Book", Mat("RedBright"), "ПИШИ,\nСОКРАЩАЙ", Mat("Cream"));
                break;
            case "olivier":
                AddVisualPrimitive(visual, PrimitiveType.Cylinder, "Salad Bowl", new Vector3(0f, 0.23f, 0f), new Vector3(0.78f, 0.26f, 0.78f), Mat("Blue"));
                AddIcoSphere(visual, "Salad Base", new Vector3(0f, 0.43f, 0f), new Vector3(0.59f, 0.2f, 0.59f), Mat("Olive"));
                AddIcoSphere(visual, "Carrot Piece 1", new Vector3(-0.25f, 0.52f, 0.12f), Vector3.one * 0.12f, Mat("Carrot"));
                AddIcoSphere(visual, "Carrot Piece 2", new Vector3(0.2f, 0.51f, -0.22f), Vector3.one * 0.12f, Mat("Carrot"));
                AddIcoSphere(visual, "Pea 1", new Vector3(0.12f, 0.55f, 0.16f), Vector3.one * 0.1f, Mat("Pea"));
                AddIcoSphere(visual, "Pea 2", new Vector3(-0.17f, 0.54f, -0.23f), Vector3.one * 0.1f, Mat("Pea"));
                AddIcoSphere(visual, "Potato 1", new Vector3(0.32f, 0.52f, 0.04f), Vector3.one * 0.13f, Mat("Page"));
                AddIcoSphere(visual, "Potato 2", new Vector3(-0.01f, 0.53f, -0.08f), Vector3.one * 0.11f, Mat("Page"));
                break;
        }

        PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static void CreateBook(Transform parent, string name, Material cover, string title, Material titleColor)
    {
        AddVisualPrimitive(parent, PrimitiveType.Cube, name + " Pages", new Vector3(0f, 0.23f, 0f), new Vector3(0.86f, 0.22f, 0.64f), Mat("Page"));
        AddVisualPrimitive(parent, PrimitiveType.Cube, name + " Cover", new Vector3(0f, 0.37f, 0f), new Vector3(0.92f, 0.08f, 0.7f), cover);
        AddVisualPrimitive(parent, PrimitiveType.Cube, name + " Spine", new Vector3(-0.43f, 0.25f, 0f), new Vector3(0.09f, 0.24f, 0.7f), cover);
        AddWorldText(parent, title, new Vector3(0f, 0.415f, 0f), new Vector3(-90f, 0f, 0f), new Vector2(5.8f, 2.8f), 4f, titleColor, 0.1f);
    }

    private static void CreateDeadlinePrefab()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(DeadlinePrefabPath) != null)
            return;

        GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cube);
        root.name = "DeadlineCube";
        root.GetComponent<Renderer>().sharedMaterial = Mat("Red");
        BoxCollider trigger = root.GetComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.size = Vector3.one * 1.08f;
        DeadlineController controller = root.AddComponent<DeadlineController>();
        AddWorldText(root.transform, "DEADLINE", new Vector3(0f, 0f, -0.51f), new Vector3(0f, 180f, 0f), new Vector2(5f, 1.4f), 4.5f, Mat("Cream"), 0.1f);
        PrefabUtility.SaveAsPrefabAsset(root, DeadlinePrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static void CreateExitPrefab()
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(ExitPrefabPath) != null)
            return;

        GameObject root = new GameObject("Exit");
        BoxCollider trigger = root.AddComponent<BoxCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 1.05f, 0f);
        trigger.size = new Vector3(2.25f, 2.25f, 1.1f);
        root.AddComponent<ExitZone>();

        AddVisualPrimitive(root.transform, PrimitiveType.Cube, "Left Post", new Vector3(-0.93f, 1.05f, 0f), new Vector3(0.22f, 2.1f, 0.32f), Mat("Gold"));
        AddVisualPrimitive(root.transform, PrimitiveType.Cube, "Right Post", new Vector3(0.93f, 1.05f, 0f), new Vector3(0.22f, 2.1f, 0.32f), Mat("Gold"));
        AddVisualPrimitive(root.transform, PrimitiveType.Cube, "Header", new Vector3(0f, 2.08f, 0f), new Vector3(2.1f, 0.24f, 0.32f), Mat("Gold"));
        AddVisualPrimitive(root.transform, PrimitiveType.Cube, "Portal Glow", new Vector3(0f, 1.04f, 0.05f), new Vector3(1.58f, 1.78f, 0.06f), Mat("Window"));
        AddWorldText(root.transform, "ВЫХОД", new Vector3(0f, 2.15f, -0.19f), new Vector3(0f, 180f, 0f), new Vector2(4f, 1f), 4.5f, Mat("Cream"), 0.1f);

        PrefabUtility.SaveAsPrefabAsset(root, ExitPrefabPath);
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static void CreateMainMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetSceneLighting();
        CreateCameraWithRotation(new Vector3(0f, 4.2f, -9f), new Vector3(16f, 0f, 0f), new Color(0.035f, 0.055f, 0.1f));
        CreateDirectionalLight();
        CreateMenuDiorama();

        Canvas canvas = CreateCanvas("Main Menu Canvas");
        AddEventSystem();
        AddUiImage(canvas.transform, "Menu Backdrop", new Color(0.035f, 0.055f, 0.1f, 0.94f), Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        AddUiImage(canvas.transform, "Menu Card", new Color(0.055f, 0.085f, 0.14f, 0.94f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1320f, 900f), Vector2.zero);
        AddUiImage(canvas.transform, "Top Accent", new Color(0.94f, 0.35f, 0.17f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1320f, 8f), new Vector2(0f, 444f));

        CreateUiText(canvas.transform, "Game Title", GameMessages.GameTitle, 64f, new Color(0.97f, 0.78f, 0.35f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1120f, 100f), new Vector2(0f, 337f));
        CreateUiText(canvas.transform, "Menu Heading", GameMessages.MenuHeading, 36f, new Color(0.94f, 0.9f, 0.78f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1120f, 72f), new Vector2(0f, 245f));
        CreateUiText(canvas.transform, "Menu Description", GameMessages.MenuDescription, 25f, new Color(0.85f, 0.88f, 0.91f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1050f, 310f), new Vector2(0f, 44f));

        Button startButton = CreateUiButton(canvas.transform, GameMessages.StartButton, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(440f, 88f), new Vector2(0f, -230f));
        CreateUiText(canvas.transform, "Controls Hint", GameMessages.MenuHint, 18f, new Color(0.63f, 0.72f, 0.8f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1000f, 48f), new Vector2(0f, -342f));

        GameObject controllerObject = new GameObject("Main Menu Controller");
        MainMenuController menuController = controllerObject.AddComponent<MainMenuController>();
        menuController.startButton = startButton;

        EditorSceneManager.SaveScene(scene, MenuScenePath);
    }

    private static void CreateMenuDiorama()
    {
        GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
        platform.name = "Menu Display Platform";
        platform.transform.position = new Vector3(3.3f, -0.25f, 0.7f);
        platform.transform.localScale = new Vector3(4.4f, 0.5f, 3.4f);
        platform.GetComponent<Renderer>().sharedMaterial = Mat("Floor");

        GameObject cube = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(DeadlinePrefabPath));
        if (cube != null)
        {
            cube.name = "Menu Deadline Cube";
            cube.transform.position = new Vector3(3.25f, 0.75f, 0.8f);
            cube.transform.localScale = Vector3.one * 1.1f;
        }

        GameObject orange = new GameObject("Menu Tangerine");
        AddIcoSphere(orange.transform, "Tangerine", Vector3.zero, Vector3.one * 0.65f, Mat("Orange"));
        orange.transform.position = new Vector3(4.8f, 0.6f, -0.15f);
    }

    private static void CreateGameScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SetSceneLighting();
        CreateDirectionalLight();

        GameObject environment = new GameObject("Kanatnyi Workshop Maze");
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        floor.name = "Twenty by Twenty Floor";
        floor.transform.SetParent(environment.transform, false);
        floor.transform.position = new Vector3(0f, -0.22f, 0f);
        floor.transform.localScale = new Vector3(20f, 0.44f, 20f);
        floor.GetComponent<Renderer>().sharedMaterial = Mat("Floor");

        GameObject wallPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(WallPrefabPath);
        MazeCell[,] maze = BuildMaze();
        BuildMazeWalls(environment.transform, maze, wallPrefab);
        AddWorkshopDecor(environment.transform);

        GameObject playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        GameObject playerObject = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
        playerObject.name = "Krasotulechka";
        playerObject.transform.position = CellPosition(0, 0);
        PlayerController player = playerObject.GetComponent<PlayerController>();

        Camera camera = CreateCamera(
    playerObject.transform.position + new Vector3(0f, 9f, -9f),
    Vector3.zero,
    new Color(0.14f, 0.2f, 0.28f));

CameraFollow follow = camera.gameObject.AddComponent<CameraFollow>();
follow.target = playerObject.transform;
follow.pitch = 45f;
follow.yaw = 0f;
follow.distance = 12.7f;
follow.smoothTime = 0.16f;

camera.fieldOfView = 72f;
camera.farClipPlane = 55f;

        GameObject managerObject = new GameObject("Game Systems");
        AudioSource audioSource = managerObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
        AudioManager audioManager = managerObject.AddComponent<AudioManager>();
        audioManager.audioSource = audioSource;
        GameManager manager = managerObject.AddComponent<GameManager>();
        manager.startingTimeSeconds = 60f;
        manager.startingLives = 3;
        manager.requiredCollectibles = 10;
        manager.player = player;
        manager.audioManager = audioManager;
        player.gameManager = manager;

        Canvas canvas = CreateCanvas("Gameplay Canvas");
        AddEventSystem();
        UIManager ui = CreateGameplayUi(canvas);
        manager.uiManager = ui;
        ui.gameManager = manager;

        List<Collider> gameplayTriggers = new List<Collider>();
        SpawnCollectibles(gameplayTriggers);
        SpawnDeadlineCubes(gameplayTriggers);
        SpawnExit(gameplayTriggers);
        manager.gameplayTriggerColliders = gameplayTriggers.ToArray();

        EditorSceneManager.SaveScene(scene, GameScenePath);
    }

    private static MazeCell[,] BuildMaze()
    {
        MazeCell[,] cells = new MazeCell[MazeSize, MazeSize];
        for (int x = 0; x < MazeSize; x++)
            for (int z = 0; z < MazeSize; z++)
                cells[x, z] = new MazeCell();

        System.Random random = new System.Random(20261205);
        bool[,] visited = new bool[MazeSize, MazeSize];
        Stack<Vector2Int> stack = new Stack<Vector2Int>();
        stack.Push(new Vector2Int(0, 0));
        visited[0, 0] = true;
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

        while (stack.Count > 0)
        {
            Vector2Int current = stack.Peek();
            List<int> available = new List<int>();
            for (int direction = 0; direction < directions.Length; direction++)
            {
                Vector2Int next = current + directions[direction];
                if (InsideMaze(next) && !visited[next.x, next.y])
                    available.Add(direction);
            }

            if (available.Count == 0)
            {
                stack.Pop();
                continue;
            }

            int chosen = available[random.Next(available.Count)];
            Vector2Int step = directions[chosen];
            Vector2Int neighbor = current + step;
            cells[current.x, current.y].walls[chosen] = false;
            cells[neighbor.x, neighbor.y].walls[(chosen + 2) % 4] = false;
            visited[neighbor.x, neighbor.y] = true;
            stack.Push(neighbor);
        }

        // Add fixed-seed loops to keep the maze exploratory without breaking connectivity.
        for (int i = 0; i < 14; i++)
        {
            int x = random.Next(MazeSize);
            int z = random.Next(MazeSize);
            int direction = random.Next(4);
            Vector2Int neighbor = new Vector2Int(x, z) + directions[direction];
            if (!InsideMaze(neighbor))
                continue;

            cells[x, z].walls[direction] = false;
            cells[neighbor.x, neighbor.y].walls[(direction + 2) % 4] = false;
        }

        return cells;
    }

    private static bool InsideMaze(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < MazeSize && cell.y >= 0 && cell.y < MazeSize;
    }

    private static Vector3 CellPosition(int x, int z)
    {
        float half = MazeSize * CellSize * 0.5f;
        return new Vector3(-half + CellSize * (x + 0.5f), 0f, -half + CellSize * (z + 0.5f));
    }

    private static void BuildMazeWalls(Transform parent, MazeCell[,] maze, GameObject wallPrefab)
    {
        float half = CellSize * 0.5f;
        for (int x = 0; x < MazeSize; x++)
        {
            for (int z = 0; z < MazeSize; z++)
            {
                Vector3 center = CellPosition(x, z);
                MazeCell cell = maze[x, z];

                if (cell.walls[0])
                    AddWall(parent, wallPrefab, "Wall North " + x + " " + z, new Vector3(center.x, WallHeight * 0.5f, center.z + half), new Vector3(CellSize + 0.025f, WallHeight, WallThickness), x + z);
                if (cell.walls[1])
                    AddWall(parent, wallPrefab, "Wall East " + x + " " + z, new Vector3(center.x + half, WallHeight * 0.5f, center.z), new Vector3(WallThickness, WallHeight, CellSize + 0.025f), x + z + 1);
                if (z == 0 && cell.walls[2])
                    AddWall(parent, wallPrefab, "Wall South " + x + " " + z, new Vector3(center.x, WallHeight * 0.5f, center.z - half), new Vector3(CellSize + 0.025f, WallHeight, WallThickness), x + z + 1);
                if (x == 0 && cell.walls[3])
                    AddWall(parent, wallPrefab, "Wall West " + x + " " + z, new Vector3(center.x - half, WallHeight * 0.5f, center.z), new Vector3(WallThickness, WallHeight, CellSize + 0.025f), x + z);
            }
        }
    }

    private static void AddWall(Transform parent, GameObject prefab, string name, Vector3 position, Vector3 scale, int colorSeed)
    {
        GameObject wall = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        wall.name = name;
        wall.transform.SetParent(parent, false);
        wall.transform.position = position;
        wall.transform.localScale = scale;
        wall.GetComponent<Renderer>().sharedMaterial = colorSeed % 4 == 0 ? Mat("WallCool") : Mat("WallWarm");
    }

    private static void AddWorkshopDecor(Transform parent)
    {
        // High framing and glazing suggest the workshop hall while leaving the maze open to view.
        AddVisualPrimitive(parent, PrimitiveType.Cube, "Workshop Cross Beam", new Vector3(0f, 3.45f, 0f), new Vector3(18.3f, 0.18f, 0.26f), Mat("WallCool"));
        AddVisualPrimitive(parent, PrimitiveType.Cube, "Workshop Long Beam", new Vector3(0f, 3.55f, 0f), new Vector3(0.24f, 0.2f, 18.3f), Mat("WallCool"));
        AddVisualPrimitive(parent, PrimitiveType.Cube, "North Window Glow", new Vector3(0f, 2.9f, 9.35f), new Vector3(14f, 1.2f, 0.08f), Mat("Window"));
        AddVisualPrimitive(parent, PrimitiveType.Cube, "East Window Glow", new Vector3(9.35f, 2.9f, 0f), new Vector3(0.08f, 1.2f, 14f), Mat("Window"));

        AddHolidayTree(parent, new Vector3(CellPosition(3, 3).x + 0.64f, 0f, CellPosition(3, 3).z + 0.62f));

        for (int i = 0; i < 8; i++)
        {
            float x = -7f + i * 2f;
            AddIcoSphere(parent, "Holiday Light " + i, new Vector3(x, 3.25f, -8.9f), Vector3.one * 0.13f, i % 2 == 0 ? Mat("Gold") : Mat("RedBright"));
        }

        AddVisualPrimitive(parent, PrimitiveType.Cube, "HSE Entry Sign", new Vector3(-7.9f, 2.75f, -8.95f), new Vector3(2.2f, 0.65f, 0.12f), Mat("Blue"));
        AddWorldText(parent, "ВШЭ · КАНАТНЫЙ ЦЕХ", new Vector3(-7.9f, 2.78f, -9.02f), new Vector3(0f, 180f, 0f), new Vector2(7f, 1.4f), 3.6f, Mat("Cream"), 0.1f);

        AddVisualPrimitive(parent, PrimitiveType.Cube, "Exit Marker Backing", new Vector3(7.9f, 2.9f, 8.95f), new Vector3(2.6f, 0.7f, 0.14f), Mat("Blue"));
        AddWorldText(parent, "HOLIDAY MODE", new Vector3(7.9f, 2.93f, 8.86f), new Vector3(0f, 180f, 0f), new Vector2(6f, 1.3f), 3.4f, Mat("Gold"), 0.1f);
    }

    private static void AddHolidayTree(Transform parent, Vector3 position)
    {
        GameObject tree = new GameObject("Low Poly Holiday Tree");
        tree.transform.SetParent(parent, false);
        tree.transform.position = position;
        AddMeshVisual(tree.transform, "Lower Tier", coneMesh, new Vector3(0f, 0.4f, 0f), new Vector3(1.05f, 0.85f, 1.05f), Mat("Green"));
        AddMeshVisual(tree.transform, "Middle Tier", coneMesh, new Vector3(0f, 0.95f, 0f), new Vector3(0.78f, 0.78f, 0.78f), Mat("GreenLight"));
        AddMeshVisual(tree.transform, "Top Tier", coneMesh, new Vector3(0f, 1.45f, 0f), new Vector3(0.54f, 0.72f, 0.54f), Mat("Green"));
        AddVisualPrimitive(tree.transform, PrimitiveType.Cylinder, "Trunk", new Vector3(0f, 0.12f, 0f), new Vector3(0.22f, 0.22f, 0.22f), Mat("Coffee"));
        AddIcoSphere(tree.transform, "Tree Star", new Vector3(0f, 2.08f, 0f), Vector3.one * 0.22f, Mat("Gold"));
        AddIcoSphere(tree.transform, "Tree Ornament A", new Vector3(0.32f, 0.8f, -0.22f), Vector3.one * 0.12f, Mat("RedBright"));
        AddIcoSphere(tree.transform, "Tree Ornament B", new Vector3(-0.28f, 1.22f, 0.15f), Vector3.one * 0.11f, Mat("Gold"));
    }

    private static void SpawnCollectibles(List<Collider> triggers)
    {
        ItemDefinition[] items = GetItemDefinitions();
        Vector2Int[] cells =
        {
            new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(2, 2), new Vector2Int(4, 0), new Vector2Int(5, 2),
            new Vector2Int(6, 4), new Vector2Int(1, 5), new Vector2Int(3, 6), new Vector2Int(5, 6), new Vector2Int(6, 1)
        };

        for (int i = 0; i < items.Length; i++)
        {
            string path = "Assets/Prefabs/Collectibles/" + items[i].fileName + ".prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = items[i].fileName;
            instance.transform.position = CellPosition(cells[i].x, cells[i].y);
            Collider trigger = instance.GetComponent<Collider>();
            if (trigger != null)
                triggers.Add(trigger);
        }
    }

    private static void SpawnDeadlineCubes(List<Collider> triggers)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(DeadlinePrefabPath);
        Vector2Int[] cells = { new Vector2Int(3, 0), new Vector2Int(4, 4), new Vector2Int(6, 6) };

        for (int i = 0; i < cells.Length; i++)
        {
            GameObject cube = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            cube.name = "Deadline Cube " + (i + 1);
            Vector3 position = CellPosition(cells[i].x, cells[i].y);
            position.y = 0.58f;
            cube.transform.position = position;
            triggers.Add(cube.GetComponent<Collider>());
        }
    }

    private static void SpawnExit(List<Collider> triggers)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ExitPrefabPath);
        GameObject exit = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        exit.name = "Exit Zone";
        exit.transform.position = CellPosition(7, 7);
        triggers.Add(exit.GetComponent<Collider>());
    }

    private static UIManager CreateGameplayUi(Canvas canvas)
    {
        GameObject gameplayRoot = new GameObject("Gameplay HUD", typeof(RectTransform));
        gameplayRoot.transform.SetParent(canvas.transform, false);
        RectTransform gameplayRect = gameplayRoot.GetComponent<RectTransform>();
        SetRect(gameplayRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
      
      AddUiImage(
          gameplayRoot.transform,
         "Inventory Panel",
          new Color(0.035f, 0.055f, 0.09f, 0.9f),
          new Vector2(0.5f, 0f),
          new Vector2(0.5f, 0f),
          new Vector2(0.5f, 0f),
          new Vector2(1580f, 86f),
          new Vector2(0f, 18f));

      TMP_Text inventoryText = CreateUiText(
          gameplayRoot.transform,
          "Inventory Text",
          "ИНВЕНТАРЬ: пока пусто",
          20f,
          new Color(0.92f, 0.91f, 0.82f),
          TextAlignmentOptions.Center,
          new Vector2(0.5f, 0f),
          new Vector2(0.5f, 0f),
          new Vector2(0.5f, 0f),
          new Vector2(1500f, 70f),
          new Vector2(0f, 24f));

        AddUiImage(gameplayRoot.transform, "Timer Panel", new Color(0.035f, 0.055f, 0.09f, 0.86f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(310f, 78f), new Vector2(26f, -24f));
        TMP_Text timerText = CreateUiText(gameplayRoot.transform, "Timer", "01:00", 42f, new Color(1f, 0.78f, 0.32f), TextAlignmentOptions.Center, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(290f, 70f), new Vector2(36f, -28f));

        AddUiImage(gameplayRoot.transform, "Collection Panel", new Color(0.035f, 0.055f, 0.09f, 0.86f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(420f, 78f), new Vector2(-26f, -24f));
        TMP_Text collectedText = CreateUiText(gameplayRoot.transform, "Collected Counter", "COLLECTED: 0 / 10", 28f, new Color(0.92f, 0.91f, 0.82f), TextAlignmentOptions.Center, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(400f, 70f), new Vector2(-36f, -28f));

        Image[] lives = new Image[3];
        for (int i = 0; i < lives.Length; i++)
        {
            Image diamond = AddUiImage(gameplayRoot.transform, "Life " + (i + 1), new Color(1f, 0.31f, 0.24f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(28f, 28f), new Vector2((i - 1) * 48f, 130f));
            diamond.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            lives[i] = diamond;
        }

        GameObject popupPanel = new GameObject("Popup Message", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        popupPanel.transform.SetParent(gameplayRoot.transform, false);
        Image popupBackground = popupPanel.GetComponent<Image>();
        popupBackground.color = new Color(0.035f, 0.055f, 0.09f, 0.9f);
        popupBackground.raycastTarget = false;
        RectTransform popupRect = popupPanel.GetComponent<RectTransform>();
        SetRect(popupRect, new Vector2(0.5f, 0.56f), new Vector2(0.5f, 0.56f), new Vector2(0.5f, 0.5f), new Vector2(960f, 118f), Vector2.zero);
        CanvasGroup popupGroup = popupPanel.AddComponent<CanvasGroup>();
        popupGroup.alpha = 0f;
        popupGroup.blocksRaycasts = false;
        TMP_Text popupText = CreateUiText(popupPanel.transform, "Popup Text", string.Empty, 31f, new Color(0.97f, 0.9f, 0.72f), TextAlignmentOptions.Center, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(-36f, -18f), Vector2.zero);
        PopupMessage popup = popupPanel.AddComponent<PopupMessage>();
        popup.messageText = popupText;
        popup.canvasGroup = popupGroup;

        GameObject victoryRoot;
        TMP_Text victoryLabel;
        TMP_Text victoryHeading;
        TMP_Text victoryBody;
        TMP_Text victoryCaption;
        Button victoryRetry;
        BuildResultPanel(canvas.transform, "Victory Screen", out victoryRoot, out victoryLabel, out victoryHeading, out victoryBody, out victoryCaption, out victoryRetry);
        victoryRetry.GetComponentInChildren<TMP_Text>().text = GameMessages.VictoryButton;
        victoryRoot.SetActive(false);

        GameObject incompleteRoot;
        TMP_Text incompleteLabel;
        TMP_Text incompleteHeading;
        TMP_Text incompleteBody;
        TMP_Text incompleteExtra;
        Button incompleteRetry;
        BuildResultPanel(canvas.transform, "Incomplete Screen", out incompleteRoot, out incompleteLabel, out incompleteHeading, out incompleteBody, out incompleteExtra, out incompleteRetry);
        incompleteRetry.GetComponentInChildren<TMP_Text>().text = GameMessages.IncompleteButton;
        incompleteRoot.SetActive(false);

        GameObject gameOverRoot;
        TMP_Text gameOverLabel;
        TMP_Text gameOverHeading;
        TMP_Text gameOverBody;
        TMP_Text gameOverReason;
        Button gameOverRetry;
        BuildResultPanel(canvas.transform, "Game Over Screen", out gameOverRoot, out gameOverLabel, out gameOverHeading, out gameOverBody, out gameOverReason, out gameOverRetry);
        TMP_Text gameOverImpact = CreateUiText(gameOverRoot.transform, "Final Deadline Message", string.Empty, 22f, new Color(1f, 0.58f, 0.42f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(940f, 48f), new Vector2(0f, -222f));
        gameOverReason.rectTransform.anchoredPosition = new Vector2(0f, -277f);
        gameOverRetry.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -365f);
        gameOverRoot.SetActive(false);

        GameObject flashObject = new GameObject("Damage Flash", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        flashObject.transform.SetParent(canvas.transform, false);
        Image flashImage = flashObject.GetComponent<Image>();
        flashImage.color = new Color(0.95f, 0.035f, 0.04f, 0.36f);
        flashImage.raycastTarget = false;
        RectTransform flashRect = flashObject.GetComponent<RectTransform>();
        SetRect(flashRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        CanvasGroup flashGroup = flashObject.AddComponent<CanvasGroup>();
        flashGroup.alpha = 0f;
        flashGroup.blocksRaycasts = false;

        UIManager ui = new GameObject("UI Manager").AddComponent<UIManager>();
        ui.gameplayRoot = gameplayRoot;
        ui.victoryRoot = victoryRoot;
        ui.incompleteRoot = incompleteRoot;
        ui.gameOverRoot = gameOverRoot;
        ui.timerText = timerText;
        ui.collectedText = collectedText;
        ui.inventoryText = inventoryText;
        ui.lifeIndicators = lives;
        ui.popupMessage = popup;
        ui.damageFlash = flashGroup;
        ui.victoryLabel = victoryLabel;
        ui.victoryHeading = victoryHeading;
        ui.victoryBody = victoryBody;
        ui.victoryCaption = victoryCaption;
        ui.incompleteLabel = incompleteLabel;
        ui.incompleteHeading = incompleteHeading;
        ui.incompleteBody = incompleteBody;
        ui.gameOverLabel = gameOverLabel;
        ui.gameOverHeading = gameOverHeading;
        ui.gameOverBody = gameOverBody;
        ui.gameOverReason = gameOverReason;
        ui.gameOverImpact = gameOverImpact;
        ui.restartButtons = new[] { victoryRetry, incompleteRetry, gameOverRetry };

        return ui;
    }

    private static void BuildResultPanel(Transform canvas, string name, out GameObject root, out TMP_Text label, out TMP_Text heading, out TMP_Text body, out TMP_Text extra, out Button retry)
    {
        root = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        root.transform.SetParent(canvas, false);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        SetRect(rootRect, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        Image overlay = root.GetComponent<Image>();
        overlay.color = new Color(0.025f, 0.04f, 0.075f, 0.96f);

        AddUiImage(root.transform, "Result Card", new Color(0.055f, 0.085f, 0.14f, 0.98f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1180f, 850f), Vector2.zero);
        label = CreateUiText(root.transform, "Screen Label", "", 24f, new Color(0.98f, 0.72f, 0.28f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1000f, 46f), new Vector2(0f, 320f));
        heading = CreateUiText(root.transform, "Ending Heading", "", 46f, new Color(0.96f, 0.91f, 0.8f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(1040f, 90f), new Vector2(0f, 228f));
        body = CreateUiText(root.transform, "Ending Body", "", 26f, new Color(0.86f, 0.89f, 0.91f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(980f, 340f), new Vector2(0f, 18f));
        extra = CreateUiText(root.transform, "Ending Extra", "", 21f, new Color(0.76f, 0.81f, 0.84f), TextAlignmentOptions.Center, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(980f, 64f), new Vector2(0f, -240f));
        retry = CreateUiButton(root.transform, GameMessages.GameOverButton, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(460f, 82f), new Vector2(0f, -355f));
    }

    private static Canvas CreateCanvas(string name)
    {
        GameObject canvasObject = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        return canvas;
    }

    private static void AddEventSystem()
    {
        if (UnityEngine.Object.FindFirstObjectByType<EventSystem>() != null)
            return;

        GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
    }

    private static TMP_Text CreateUiText(Transform parent, string name, string value, float size, Color color, TextAlignmentOptions alignment,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 rectSize, Vector2 position)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, pivot, rectSize, position);

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.font = fontAsset != null ? fontAsset : TMP_Settings.defaultFontAsset;
        text.fontSize = size;
        text.color = color;
        text.alignment = alignment;
        text.enableWordWrapping = true;
        text.raycastTarget = false;
        text.margin = new Vector4(10f, 8f, 10f, 8f);
        return text;
    }

    private static Button CreateUiButton(Transform parent, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Vector2 position)
    {
        GameObject buttonObject = new GameObject(label + " Button", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, pivot, size, position);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.85f, 0.24f, 0.14f, 1f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.9f, 0.27f, 0.16f);
        colors.highlightedColor = new Color(1f, 0.39f, 0.23f);
        colors.pressedColor = new Color(0.68f, 0.16f, 0.12f);
        button.colors = colors;

        TMP_Text text = CreateUiText(buttonObject.transform, "Button Label", label, 24f, Color.white, TextAlignmentOptions.Center,
            Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(-20f, -12f), Vector2.zero);
        return button;
    }

    private static Image AddUiImage(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Vector2 position)
    {
        GameObject imageObject = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        imageObject.transform.SetParent(parent, false);
        RectTransform rect = imageObject.GetComponent<RectTransform>();
        SetRect(rect, anchorMin, anchorMax, pivot, size, position);
        Image image = imageObject.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 size, Vector2 position)
    {
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    private static TMP_Text AddWorldText(Transform parent, string value, Vector3 position, Vector3 euler, Vector2 size, float fontSize, Material colorMaterial, float scale, string objectName = "Label")
    {
        GameObject textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = position;
        textObject.transform.localEulerAngles = euler;
        textObject.transform.localScale = Vector3.one * scale;

        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        text.text = value;
        text.font = fontAsset != null ? fontAsset : TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.color = colorMaterial != null ? colorMaterial.color : Color.white;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = true;
        text.rectTransform.sizeDelta = size;
        return text;
    }

    private static GameObject AddVisualPrimitive(Transform parent, PrimitiveType primitive, string name, Vector3 position, Vector3 scale, Material material, Vector3? euler = null)
    {
        GameObject item = GameObject.CreatePrimitive(primitive);
        item.name = name;
        item.transform.SetParent(parent, false);
        item.transform.localPosition = position;
        item.transform.localScale = scale;
        if (euler.HasValue)
            item.transform.localEulerAngles = euler.Value;

        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = material;
        Collider collider = item.GetComponent<Collider>();
        if (collider != null)
            UnityEngine.Object.DestroyImmediate(collider);
        return item;
    }

    private static GameObject AddIcoSphere(Transform parent, string name, Vector3 position, Vector3 scale, Material material, Vector3? euler = null)
    {
        return AddMeshVisual(parent, name, icoMesh, position, scale, material, euler);
    }

    private static GameObject AddMeshVisual(Transform parent, string name, Mesh mesh, Vector3 position, Vector3 scale, Material material, Vector3? euler = null)
    {
        GameObject item = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
        item.transform.SetParent(parent, false);
        item.transform.localPosition = position;
        item.transform.localScale = scale;
        if (euler.HasValue)
            item.transform.localEulerAngles = euler.Value;
        item.GetComponent<MeshFilter>().sharedMesh = mesh;
        item.GetComponent<MeshRenderer>().sharedMaterial = material;
        return item;
    }

    private static GameObject AddCylinderBetween(Transform parent, string name, Vector3 start, Vector3 end, float diameter, Material material)
    {
        GameObject rod = AddVisualPrimitive(parent, PrimitiveType.Cylinder, name, (start + end) * 0.5f, new Vector3(diameter, Vector3.Distance(start, end) * 0.5f, diameter), material);
        rod.transform.localRotation = Quaternion.FromToRotation(Vector3.up, end - start);
        return rod;
    }

    private static void CreateCameraWithRotation(Vector3 position, Vector3 euler, Color background)
    {
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = position;
        cameraObject.transform.rotation = Quaternion.Euler(euler);
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = background;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 60f;
    }

    private static Camera CreateCamera(Vector3 position, Vector3 lookAt, Color background, bool lookAtTarget = true)
    {
        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = position;
        if (lookAtTarget)
            cameraObject.transform.LookAt(lookAt);
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = background;
        camera.nearClipPlane = 0.1f;
        camera.farClipPlane = 60f;
        return camera;
    }

    private static void CreateDirectionalLight()
    {
        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        light.color = new Color(1f, 0.88f, 0.72f);
        lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
    }

    private static void SetSceneLighting()
    {
        RenderSettings.ambientLight = new Color(0.35f, 0.4f, 0.48f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.2f, 0.27f, 0.34f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 16f;
        RenderSettings.fogEndDistance = 42f;
    }

    private static void ConfigureBuildScenes()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true)
        };
        PlayerSettings.companyName = "DEADLINE ESCAPE";
        PlayerSettings.productName = "DEADLINE ESCAPE";
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.defaultIsNativeResolution = false;
    }
}
