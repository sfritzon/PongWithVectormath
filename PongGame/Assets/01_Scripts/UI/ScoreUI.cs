using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    private Text _leftPlayerName;
    private Text _rightPlayerName;
    private Text leftScore;
    private Text rightScore;
    private Text winMessage;
    private GameObject winOverlay;
    
    private readonly Color retroWhite = new Color(0.9f, 0.9f, 0.85f, 1f);
    private readonly Color retroYellow = new Color(1f,   0.9f, 0.2f,  1f);
    private readonly Color retroGreen = new Color(0.2f, 1f,   0.4f,  1f);

    [Header("Player Names")]
    public string leftPlayerName = "PLAYER 1";
    public string rightPlayerName = "PLAYER 2";

    
    void Awake()
    {
        BuildCanvas();
        Debug.Log("ScoreUI canvas built");
    }

    
    void Start()
    {
        // Subscribe to ScoreManager events
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged += UpdateScoreDisplay;
            ScoreManager.Instance.OnGameWon += ShowWinMessage;
        }

        UpdateScoreDisplay(0, 0);
    }

    void OnDestroy()
    {
        // Unsubscribe to avoid memory leaks
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnScoreChanged -= UpdateScoreDisplay;
            ScoreManager.Instance.OnGameWon -= ShowWinMessage;
        }
    }
    
    
    private void BuildCanvas()
    {
    // Canvas
        GameObject canvasGO = new GameObject("ScoreCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        BuildScoreDisplay(canvasGO);
        BuildWinMessage(canvasGO);
        BuildCentreDivider(canvasGO);
    }
    

    private void BuildScoreDisplay(GameObject canvas)
    {
        _leftPlayerName = CreateText(
            canvas,
            "LeftPlayerName",
            leftPlayerName,
            40,
            new Vector2(-480, 480),
            retroGreen
        );
        
        leftScore = CreateText(
            canvas,
            "LeftScore",
            "0",
            120,
            new Vector2(-480, 390),
            retroWhite
        );
        
        _rightPlayerName = CreateText(
            canvas,
            "RightPlayerName",
            rightPlayerName,
            40,
            new Vector2(480, 480),
            retroGreen
        );
        
        rightScore = CreateText(
            canvas,
            "RightScore",
            "0",
            120,
            new Vector2(480, 390),
            retroWhite
        );
    }
    
    
    private void BuildCentreDivider(GameObject canvas)
    {
        int dashCount = 18;
        float dashHeight = 30f;
        float dashWidth = 8f;
        float spacing = 55f;
        float startY = -(dashCount * spacing) / 2f;

        for (int i = 0; i < dashCount; i++)
        {
            GameObject dash = new GameObject($"Dash_{i}");
            dash.transform.SetParent(canvas.transform, false);

            RectTransform rt = dash.AddComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(0f, startY + i * spacing);
            rt.sizeDelta = new Vector2(dashWidth, dashHeight);

            Image img = dash.AddComponent<Image>();
            img.color = new Color(retroWhite.r, retroWhite.g, retroWhite.b, 0.4f);
        }
    }
    
    
    private void BuildWinMessage(GameObject canvas)
    {
        GameObject overlay = new GameObject("WinOverlay");
        overlay.transform.SetParent(canvas.transform, false);
        
        RectTransform overlayRT = overlay.AddComponent<RectTransform>();
        overlayRT.anchorMin = Vector2.zero;
        overlayRT.anchorMax = Vector2.one;
        overlayRT.offsetMin = Vector2.zero;
        overlayRT.offsetMax = Vector2.zero;
        
        overlay.AddComponent<Image>().color = new Color(0f, 0f, 0f, 1.0f);
        
        winMessage = CreateText(
            overlay,
            "WinMessage",
            "",
            65,
            new Vector2(5, 5),
            retroYellow
        ); 
        
        overlay.transform.SetAsLastSibling();
        overlay.SetActive(false);
        winOverlay = overlay;
    }


    public void UpdateScoreDisplay(int left, int right)
    {
        leftScore.text = left.ToString();
        rightScore.text = right.ToString();
    }

    public void ShowWinMessage(string winner)
    {
        AudioManager.Instance?.PlayWinnerMusic();
        
        winMessage.text = ($"{winner} WINS!");
        winOverlay.SetActive(true);
        winOverlay.transform.SetAsLastSibling();
    }

    public void HideWinMessage()
    {
        winOverlay.SetActive(false);
    }
    

    private Text CreateText(GameObject parent, string name, string content, int fontSize, Vector2 position, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(800, 200);

        Text text = go.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        
        Font retroFont = Resources.Load<Font>("Fonts/PressStart2P-Regular");

        if (retroFont != null)
        {
            text.font = retroFont;
            text.fontStyle = FontStyle.Normal;
            Debug.Log("Retro font loaded successfully");
        }
        else
        {
            // Font fallback
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontStyle = FontStyle.Bold;
            Debug.LogWarning("Retro font not found, falling back to LegacyRuntime.ttf - check Assets/Resources/Fonts/ folder");
        }
        return text;
    }
}