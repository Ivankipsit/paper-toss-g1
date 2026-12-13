using UnityEngine;
using UnityEngine.UI;

namespace PaperToss
{
    /// <summary>
    /// Builds the v0 playable desk scene at runtime so the project works without
    /// hand-authored prefab YAML from the Unity Editor.
    /// Attach this to an empty GameObject in Main.unity (or any boot scene).
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] bool buildOnAwake = true;

        void Awake()
        {
            if (buildOnAwake)
            {
                BuildPlayableScene();
            }
        }

        public void BuildPlayableScene()
        {
            EnsureCamera();
            EnsureLight();

            CreateDesk();
            PaperBall ball = CreatePaperBall(new Vector3(0f, 0.35f, -1.6f));
            CreateBin(new Vector3(0f, 0f, 2.4f));

            var managerGo = new GameObject("GameManager");
            var manager = managerGo.AddComponent<GameManager>();
            var thrower = managerGo.AddComponent<ThrowController>();

            var ui = CreateUi();
            manager.Bind(ball, ui.scoreText, ui.hintText);
            thrower.Bind(ball, Camera.main);
        }

        static void EnsureCamera()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                cam = go.AddComponent<Camera>();
                go.tag = "MainCamera";
                go.AddComponent<AudioListener>();
            }

            cam.transform.position = new Vector3(0f, 2.2f, -4.2f);
            cam.transform.rotation = Quaternion.Euler(28f, 0f, 0f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.72f, 0.88f);
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 50f;
        }

        static void EnsureLight()
        {
            if (FindFirstObjectByType<Light>() != null)
            {
                return;
            }

            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.9f);
            light.intensity = 1.05f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        static void CreateDesk()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Desk";
            floor.transform.position = new Vector3(0f, -0.05f, 0.5f);
            floor.transform.localScale = new Vector3(4.5f, 0.1f, 7f);
            SetColor(floor, new Color(0.72f, 0.55f, 0.38f));

            var backWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backWall.name = "BackWall";
            backWall.transform.position = new Vector3(0f, 1.5f, 4f);
            backWall.transform.localScale = new Vector3(4.5f, 3.2f, 0.15f);
            SetColor(backWall, new Color(0.85f, 0.88f, 0.9f));
        }

        static PaperBall CreatePaperBall(Vector3 position)
        {
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "PaperBall";
            ball.transform.position = position;
            ball.transform.localScale = Vector3.one * 0.28f;
            SetColor(ball, new Color(0.95f, 0.95f, 0.92f));

            var rb = ball.AddComponent<Rigidbody>();
            rb.mass = 0.08f;
            rb.linearDamping = 0.35f;
            rb.angularDamping = 0.5f;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

            var paper = ball.AddComponent<PaperBall>();
            paper.CaptureStartPose();
            paper.PrepareForThrow();
            return paper;
        }

        static void CreateBin(Vector3 position)
        {
            var root = new GameObject("Bin");
            root.transform.position = position;

            // Outer cylinder (visual rim / body).
            var body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.name = "BinBody";
            body.transform.SetParent(root.transform, false);
            body.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            body.transform.localScale = new Vector3(0.85f, 0.45f, 0.85f);
            SetColor(body, new Color(0.25f, 0.28f, 0.32f));
            Object.Destroy(body.GetComponent<Collider>());

            // Invisible floor so the ball can rest if it lands in the mouth poorly.
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            floor.name = "BinFloor";
            floor.transform.SetParent(root.transform, false);
            floor.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            floor.transform.localScale = new Vector3(0.7f, 0.05f, 0.7f);
            SetColor(floor, new Color(0.15f, 0.15f, 0.18f));

            // Score trigger sitting in the mouth of the bin.
            var triggerGo = new GameObject("ScoreTrigger");
            triggerGo.transform.SetParent(root.transform, false);
            triggerGo.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            var trigger = triggerGo.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.32f;
            triggerGo.AddComponent<BinScore>();
        }

        static (Text scoreText, Text hintText) CreateUi()
        {
            var canvasGo = new GameObject("HUD");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasGo.AddComponent<GraphicRaycaster>();

            Text score = CreateLabel(canvasGo.transform, "ScoreText", new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(24f, -24f), new Vector2(420f, 64f), 36, TextAnchor.UpperLeft);
            score.text = "Score: 0";

            Text hint = CreateLabel(canvasGo.transform, "HintText", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(0f, 48f), new Vector2(700f, 56f), 28, TextAnchor.LowerCenter);
            hint.text = "Swipe / drag and release to throw";

            return (score, hint);
        }

        static Text CreateLabel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 anchoredPos, Vector2 size, int fontSize, TextAnchor alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = anchorMin;
            rect.anchoredPosition = anchoredPos;
            rect.sizeDelta = size;

            var text = go.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (text.font == null)
            {
                text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            text.verticalOverflow = VerticalWrapMode.Overflow;

            var outline = go.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.75f);
            outline.effectDistance = new Vector2(1.5f, -1.5f);
            return text;
        }

        static void SetColor(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null)
            {
                return;
            }

            // Built-in RP: create a simple material instance at runtime.
            var shader = Shader.Find("Standard");
            if (shader == null)
            {
                shader = Shader.Find("Diffuse");
            }

            if (shader == null)
            {
                return;
            }

            var mat = new Material(shader) { color = color };
            renderer.material = mat;
        }
    }
}
