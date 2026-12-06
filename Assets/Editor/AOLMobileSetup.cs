#if UNITY_EDITOR
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu: AOL-HD > Add Mobile Controls
// Adds a touch joystick (bottom-left) and a Grab button (bottom-right) to the Gameplay scene and wires them up.
// Safe to run more than once.
public static class AOLMobileSetup
{
    const string GameplayPath = "Assets/Scenes/Gameplay.unity";

    [MenuItem("AOL-HD/Add Mobile Controls")]
    public static void AddMobileControls()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        Scene scene = EditorSceneManager.OpenScene(GameplayPath, OpenSceneMode.Single);
        Sprite circle = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");

        // Canvas (its own, drawn above the game's UI)
        GameObject canvasGo = FindRoot(scene, "MobileControlsCanvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("MobileControlsCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            SceneManager.MoveGameObjectToScene(canvasGo, scene);
            canvasGo.layer = LayerMask.NameToLayer("UI");
        }
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Root that gets shown/hidden
        GameObject root = Child(canvasGo.transform, "Controls");
        RectTransform rootRt = root.GetComponent<RectTransform>();
        rootRt.anchorMin = Vector2.zero; rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero; rootRt.offsetMax = Vector2.zero;

        // Joystick base + handle
        GameObject stick = Child(root.transform, "JoystickBase");
        Image stickImg = GetOrAdd<Image>(stick);
        stickImg.sprite = circle;
        stickImg.color = new Color(1f, 1f, 1f, 0.3f);
        Place(stick, new Vector2(0f, 0f), new Vector2(240f, 240f), new Vector2(280f, 280f));

        GameObject handle = Child(stick.transform, "JoystickHandle");
        Image handleImg = GetOrAdd<Image>(handle);
        handleImg.sprite = circle;
        handleImg.color = new Color(1f, 1f, 1f, 0.8f);
        handleImg.raycastTarget = false;
        Place(handle, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(120f, 120f));

        // Grab button
        GameObject grab = Child(root.transform, "GrabButton");
        Image grabImg = GetOrAdd<Image>(grab);
        grabImg.sprite = circle;
        grabImg.color = new Color(0.3f, 0.75f, 1f, 0.6f);
        Place(grab, new Vector2(1f, 0f), new Vector2(-220f, 240f), new Vector2(200f, 200f));
        GetOrAdd<MobileButton>(grab);

        GameObject label = Child(grab.transform, "Label");
        TextMeshProUGUI tmp = GetOrAdd<TextMeshProUGUI>(label);
        tmp.text = "GRAB";
        tmp.fontSize = 40f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;
        RectTransform labelRt = label.GetComponent<RectTransform>();
        labelRt.anchorMin = Vector2.zero; labelRt.anchorMax = Vector2.one;
        labelRt.offsetMin = Vector2.zero; labelRt.offsetMax = Vector2.zero;

        // Controller + wiring
        MobileControls controls = GetOrAdd<MobileControls>(canvasGo);
        SerializedObject so = new SerializedObject(controls);
        so.FindProperty("controlsRoot").objectReferenceValue = root;
        so.FindProperty("joystickHandle").objectReferenceValue = handle.GetComponent<RectTransform>();
        so.ApplyModifiedPropertiesWithoutUndo();

        MobileJoystick joystick = GetOrAdd<MobileJoystick>(stick);
        SerializedObject jso = new SerializedObject(joystick);
        jso.FindProperty("controls").objectReferenceValue = controls;
        jso.ApplyModifiedPropertiesWithoutUndo();

        // Touch needs an EventSystem
        bool hasEventSystem = false;
        foreach (GameObject g in scene.GetRootGameObjects())
        {
            if (g.GetComponentInChildren<EventSystem>(true) != null) hasEventSystem = true;
        }
        if (!hasEventSystem)
        {
            GameObject es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            SceneManager.MoveGameObjectToScene(es, scene);
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("AOL-HD", "Mobile controls added to the Gameplay scene.\n\nTo see them in the Editor, select MobileControlsCanvas and tick Always Show.", "OK");
    }

    static GameObject FindRoot(Scene scene, string name)
    {
        foreach (GameObject g in scene.GetRootGameObjects()) if (g.name == name) return g;
        return null;
    }

    static GameObject Child(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null) return t.gameObject;
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        return go;
    }

    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static void Place(GameObject go, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }
}
#endif
