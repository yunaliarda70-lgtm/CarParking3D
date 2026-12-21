#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

// Klik menu: Car Parking > Bangun Semua Scene
// Otomatis membuat: MainMenu, Level1, Level2, Level3 (lengkap dengan mobil, area parkir, rintangan, UI, script terpasang).
public static class CarParkingBuilder
{
    const string Tag = "Obstacle";

    [MenuItem("Car Parking/Bangun Semua Scene")]
    public static void BuildAll()
    {
        if (TMP_Settings.instance == null)
        {
            EditorUtility.DisplayDialog("TextMeshPro belum siap",
                "Import dulu: Window > TextMeshPro > Import TMP Essential Resources, lalu jalankan menu ini lagi.", "OK");
            return;
        }

        System.IO.Directory.CreateDirectory("Assets/Scenes");
        System.IO.Directory.CreateDirectory("Assets/Materials");
        EnsureTag(Tag);

        BuildMainMenu();
        BuildLevel(1);
        BuildLevel(2);
        BuildLevel(3);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level2.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/Level3.unity", true),
        };
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        EditorUtility.DisplayDialog("Selesai", "4 scene dibuat di Assets/Scenes dan sudah masuk Build Settings.\nBuka MainMenu lalu tekan Play.", "OK");
    }

    // ---------------- LEVEL ----------------
    static void BuildLevel(int n)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        float zx, w, l, time, yaw;
        switch (n)
        {
            case 1: zx = 0f; w = 3.4f; l = 6f; time = 90f; yaw = 0f; break;
            case 2: zx = 6f; w = 2.9f; l = 5.6f; time = 70f; yaw = 0f; break;
            default: zx = -6f; w = 2.6f; l = 5.3f; time = 55f; yaw = 15f; break;
        }
        float zz = 15f;

        // Tanah
        var ground = Prim(PrimitiveType.Plane, "Ground", null, Vector3.zero, new Vector3(6, 1, 6), Mat("Asphalt", new Color(0.18f, 0.18f, 0.2f)), true);
        Prim(PrimitiveType.Plane, "Grass", null, new Vector3(0, -0.02f, 0), new Vector3(14, 1, 14), Mat("Grass", new Color(0.25f, 0.5f, 0.25f)), false);

        // Tembok pembatas area
        Wall(new Vector3(0, 0, 30), new Vector3(60, 3, 1));
        Wall(new Vector3(0, 0, -30), new Vector3(60, 3, 1));
        Wall(new Vector3(30, 0, 0), new Vector3(1, 3, 60));
        Wall(new Vector3(-30, 0, 0), new Vector3(1, 3, 60));

        // Zona parkir tujuan (hijau) + garis putih
        var zone = Prim(PrimitiveType.Cube, "ParkingZone", null, new Vector3(zx, 0.025f, zz), new Vector3(w, 0.05f, l), Mat("Zone", new Color(0.1f, 0.9f, 0.3f)), true);
        var bc = zone.GetComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(1, 40, 1);
        var pz = zone.AddComponent<ParkingZone>(); pz.halfSize = new Vector2(w / 2f - 0.3f, l / 2f - 0.4f);
        Line(zx - w / 2f - 0.1f, zz, 0.12f, l + 0.2f);
        Line(zx + w / 2f + 0.1f, zz, 0.12f, l + 0.2f);
        Line(zx, zz + l / 2f + 0.1f, w + 0.4f, 0.12f);

        // Rintangan per level
        if (n == 1)
        {
            Cone(-3, -10); Cone(3, -4); Cone(-2, 3); Cone(3, 8);
            Barrier(-8, 0, 0); Pole(8, 5); Pole(-8, 10);
        }
        else if (n == 2)
        {
            float off = w / 2f + 0.9f + 0.3f;
            ParkedCar(new Vector3(zx - off, 0, zz), 0, new Color(0.2f, 0.4f, 0.9f));
            ParkedCar(new Vector3(zx + off, 0, zz), 0, new Color(0.9f, 0.8f, 0.1f));
            Cone(-2, -12); Cone(2, -6); Cone(-3, 2); Cone(4, 6); Cone(0, 9);
            Barrier(-6, -2, 0); Barrier(3, -9, 0); Wall(new Vector3(-12, 0, 8), new Vector3(8, 2, 0.5f));
            Pole(10, -3); Pole(-9, 12);
        }
        else
        {
            float off = w / 2f + 0.9f + 0.25f;
            ParkedCar(new Vector3(zx - off, 0, zz), 0, new Color(0.9f, 0.2f, 0.2f));
            ParkedCar(new Vector3(zx + off, 0, zz), 0, new Color(0.8f, 0.8f, 0.8f));
            ParkedCar(new Vector3(2, 0, zz), 0, new Color(0.2f, 0.7f, 0.5f));
            ParkedCar(new Vector3(5.5f, 0, zz), 0, new Color(0.6f, 0.3f, 0.8f));
            Cone(-2, -14); Cone(1, -12); Cone(-4, -8); Cone(4, -6); Cone(-1, -2); Cone(3, 2); Cone(-5, 6); Cone(0, 9);
            Barrier(-6, -4, 0); Barrier(4, -10, 0); Barrier(-2, 5, 90);
            Wall(new Vector3(-12, 0, 6), new Vector3(8, 2, 0.5f)); Wall(new Vector3(10, 0, 0), new Vector3(0.5f, 2, 10));
            Pole(8, 8); Pole(-9, 10); Pole(-3, 11); Pole(6, -2);
        }

        // Mobil pemain
        var car = BuildCar(new Vector3(0, 0.5f, -22), yaw);

        // Kamera
        var cam = Camera.main;
        var cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.target = car.transform;
        cam.transform.position = car.transform.TransformPoint(cf.offset);
        cam.transform.LookAt(car.transform.position + Vector3.up);

        // Managers
        var mg = new GameObject("Managers");
        mg.AddComponent<ScoreManager>();
        var tm = mg.AddComponent<TimerManager>(); tm.totalTime = time;
        var gm = mg.AddComponent<GameManager>(); gm.car = car;
        var ui = mg.AddComponent<UIManager>(); ui.car = car;
        mg.AddComponent<LevelManager>();

        // UI
        var canvas = MakeCanvas();
        ui.scoreText = MakeText(canvas, "ScoreText", "Skor: 100", new Vector2(0, 1), new Vector2(30, -20), new Vector2(400, 60), 40, TextAlignmentOptions.TopLeft);
        ui.timerText = MakeText(canvas, "TimerText", "00:00", new Vector2(0.5f, 1), new Vector2(0, -20), new Vector2(300, 70), 52, TextAlignmentOptions.Top);
        ui.speedText = MakeText(canvas, "SpeedText", "0 km/h", new Vector2(1, 0), new Vector2(-30, 30), new Vector2(400, 60), 40, TextAlignmentOptions.BottomRight);
        MakeText(canvas, "ControlsText", "W/S: Maju/Mundur   A/D: Belok   Space: Rem tangan\nParkir di area HIJAU, hadap lurus, lalu berhenti. Level " + n,
            new Vector2(0, 0), new Vector2(30, 30), new Vector2(900, 90), 26, TextAlignmentOptions.BottomLeft);

        // Panel Level Complete
        var pc = MakePanel(canvas, "LevelCompletePanel");
        MakeText(pc, "Title", "LEVEL SELESAI!", new Vector2(.5f, .5f), new Vector2(0, 140), new Vector2(600, 80), 56, TextAlignmentOptions.Center);
        ui.finalScoreText = MakeText(pc, "FinalScoreText", "Skor Akhir: 0", new Vector2(.5f, .5f), new Vector2(0, 60), new Vector2(600, 60), 40, TextAlignmentOptions.Center);
        MakeButton(pc, "Next Level", new Vector2(0, -40), new Vector2(300, 70), new UnityAction(gm.NextLevel));
        MakeButton(pc, "Main Menu", new Vector2(0, -130), new Vector2(300, 70), new UnityAction(gm.MainMenu));
        ui.levelCompletePanel = pc.gameObject;

        // Panel Game Over
        var pg = MakePanel(canvas, "GameOverPanel");
        MakeText(pg, "Title", "GAME OVER", new Vector2(.5f, .5f), new Vector2(0, 110), new Vector2(600, 80), 60, TextAlignmentOptions.Center);
        MakeButton(pg, "Restart", new Vector2(0, 0), new Vector2(300, 70), new UnityAction(gm.Restart));
        MakeButton(pg, "Main Menu", new Vector2(0, -90), new Vector2(300, 70), new UnityAction(gm.MainMenu));
        ui.gameOverPanel = pg.gameObject;

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Level" + n + ".unity");
    }

    // ---------------- MAIN MENU ----------------
    static void BuildMainMenu()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var cam = Camera.main;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.08f, 0.1f, 0.2f);

        var mg = new GameObject("Managers");
        var lm = mg.AddComponent<LevelManager>();

        var canvas = MakeCanvas();
        MakeText(canvas, "Title", "CAR PARKING 3D", new Vector2(.5f, .5f), new Vector2(0, 220), new Vector2(1000, 120), 90, TextAlignmentOptions.Center);
        MakeButton(canvas, "Play", new Vector2(0, 40), new Vector2(360, 90), new UnityAction(lm.PlayGame));
        MakeButton(canvas, "Exit", new Vector2(0, -80), new Vector2(360, 90), new UnityAction(lm.QuitGame));
        MakeText(canvas, "Info", "W/S: Maju/Mundur   A/D: Belok   Space: Rem tangan", new Vector2(.5f, .5f), new Vector2(0, -230), new Vector2(1000, 60), 30, TextAlignmentOptions.Center);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    // ---------------- MOBIL ----------------
    static CarController BuildCar(Vector3 pos, float yaw)
    {
        var root = new GameObject("Car");
        root.transform.position = pos;
        root.transform.rotation = Quaternion.Euler(0, yaw, 0);
        var rb = root.AddComponent<Rigidbody>(); rb.mass = 1200f;

        Prim(PrimitiveType.Cube, "Body", root.transform, new Vector3(0, 0.6f, 0), new Vector3(1.8f, 0.6f, 4f), Mat("CarBody", new Color(0.85f, 0.1f, 0.1f)), true);
        Prim(PrimitiveType.Cube, "Cabin", root.transform, new Vector3(0, 1.15f, -0.2f), new Vector3(1.5f, 0.5f, 2f), Mat("CarGlass", new Color(0.15f, 0.2f, 0.3f)), false);

        string[] names = { "FL", "FR", "RL", "RR" };
        Vector3[] p = { new Vector3(-0.85f, 0.35f, 1.3f), new Vector3(0.85f, 0.35f, 1.3f), new Vector3(-0.85f, 0.35f, -1.3f), new Vector3(0.85f, 0.35f, -1.3f) };
        var cols = new WheelCollider[4]; var meshes = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            cols[i] = MakeWC(root.transform, names[i] + "_Col", p[i]);
            var m = Prim(PrimitiveType.Cylinder, names[i] + "_Mesh", root.transform, p[i], new Vector3(0.7f, 0.12f, 0.7f), Mat("Tire", new Color(0.05f, 0.05f, 0.05f)), false);
            m.transform.localRotation = Quaternion.Euler(0, 0, 90);
            meshes[i] = m.transform;
        }

        var cc = root.AddComponent<CarController>();
        cc.frontLeft = cols[0]; cc.frontRight = cols[1]; cc.rearLeft = cols[2]; cc.rearRight = cols[3];
        cc.frontLeftMesh = meshes[0]; cc.frontRightMesh = meshes[1]; cc.rearLeftMesh = meshes[2]; cc.rearRightMesh = meshes[3];
        root.AddComponent<CollisionHandler>();
        return cc;
    }

    static WheelCollider MakeWC(Transform parent, string name, Vector3 lp)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = lp;
        var w = go.AddComponent<WheelCollider>();
        w.radius = 0.35f; w.mass = 20f; w.suspensionDistance = 0.2f;
        var s = w.suspensionSpring; s.spring = 35000f; s.damper = 4500f; s.targetPosition = 0.5f; w.suspensionSpring = s;
        var f = w.forwardFriction; f.stiffness = 1.5f; w.forwardFriction = f;
        var sf = w.sidewaysFriction; sf.stiffness = 1.5f; w.sidewaysFriction = sf;
        return w;
    }

    // ---------------- RINTANGAN ----------------
    static void Cone(float x, float z)
    {
        var g = Prim(PrimitiveType.Cylinder, "Cone", null, new Vector3(x, 0.4f, z), new Vector3(0.5f, 0.4f, 0.5f), Mat("Cone", new Color(1f, 0.45f, 0.05f)), true);
        g.tag = Tag; g.AddComponent<Rigidbody>().mass = 3f;
    }
    static void Barrier(float x, float z, float yaw)
    {
        var g = Prim(PrimitiveType.Cube, "Barrier", null, new Vector3(x, 0.35f, z), new Vector3(3f, 0.7f, 0.4f), Mat("Barrier", new Color(0.9f, 0.15f, 0.15f)), true);
        g.transform.rotation = Quaternion.Euler(0, yaw, 0); g.tag = Tag;
    }
    static void Pole(float x, float z)
    {
        var g = Prim(PrimitiveType.Cylinder, "Pole", null, new Vector3(x, 0.9f, z), new Vector3(0.3f, 0.9f, 0.3f), Mat("Pole", new Color(1f, 0.85f, 0.1f)), true);
        g.tag = Tag;
    }
    static void Wall(Vector3 pos, Vector3 size)
    {
        var g = Prim(PrimitiveType.Cube, "Wall", null, new Vector3(pos.x, size.y / 2f, pos.z), size, Mat("Wall", new Color(0.55f, 0.55f, 0.6f)), true);
        g.tag = Tag;
    }
    static void ParkedCar(Vector3 pos, float yaw, Color c)
    {
        var root = new GameObject("ParkedCar"); root.tag = Tag;
        root.transform.position = pos; root.transform.rotation = Quaternion.Euler(0, yaw, 0);
        Prim(PrimitiveType.Cube, "Body", root.transform, new Vector3(0, 0.6f, 0), new Vector3(1.8f, 0.6f, 4f), Mat("Parked_" + ColorUtility.ToHtmlStringRGB(c), c), false);
        Prim(PrimitiveType.Cube, "Cabin", root.transform, new Vector3(0, 1.15f, -0.2f), new Vector3(1.5f, 0.5f, 2f), Mat("CarGlass", new Color(0.15f, 0.2f, 0.3f)), false);
        var bc = root.AddComponent<BoxCollider>(); bc.center = new Vector3(0, 0.8f, 0); bc.size = new Vector3(1.8f, 1.2f, 4f);
    }
    static void Line(float x, float z, float sx, float sz)
    {
        Prim(PrimitiveType.Cube, "Line", null, new Vector3(x, 0.02f, z), new Vector3(sx, 0.02f, sz), Mat("Line", Color.white), false);
    }

    // ---------------- HELPER UMUM ----------------
    static GameObject Prim(PrimitiveType t, string name, Transform parent, Vector3 lp, Vector3 ls, Material m, bool keepCollider)
    {
        var g = GameObject.CreatePrimitive(t);
        g.name = name;
        if (parent != null) g.transform.SetParent(parent, false);
        g.transform.localPosition = lp; g.transform.localScale = ls;
        g.GetComponent<Renderer>().sharedMaterial = m;
        if (!keepCollider) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    static Material Mat(string name, Color c)
    {
        string path = "Assets/Materials/" + name + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (m == null)
        {
            var sh = Shader.Find("Standard");
            if (sh == null) sh = Shader.Find("Universal Render Pipeline/Lit");
            m = new Material(sh);
            AssetDatabase.CreateAsset(m, path);
        }
        m.color = c;
        EditorUtility.SetDirty(m);
        return m;
    }

    static void EnsureTag(string tag)
    {
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var tags = tm.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tm.ApplyModifiedProperties();
    }

    // ---------------- UI ----------------
    static Transform MakeCanvas()
    {
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var c = go.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay;
        var s = go.GetComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080);
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        return go.transform;
    }

    static Transform MakePanel(Transform parent, string name)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f); rt.sizeDelta = new Vector2(750, 520);
        go.GetComponent<Image>().color = new Color(0, 0, 0, 0.8f);
        return go.transform;
    }

    static TMP_Text MakeText(Transform parent, string name, string text, Vector2 anchor, Vector2 pos, Vector2 size, float fs, TextAlignmentOptions al)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = fs; t.alignment = al; t.color = Color.white;
        return t;
    }

    static void MakeButton(Transform parent, string label, Vector2 pos, Vector2 size, UnityAction act)
    {
        var go = new GameObject(label + "Button", typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(.5f, .5f); rt.anchoredPosition = pos; rt.sizeDelta = size;
        go.GetComponent<Image>().color = new Color(0.1f, 0.5f, 0.9f);
        MakeText(go.transform, "Label", label, new Vector2(.5f, .5f), Vector2.zero, size, 32, TextAlignmentOptions.Center);
        UnityEventTools.AddPersistentListener(go.GetComponent<Button>().onClick, act);
    }
}
#endif
