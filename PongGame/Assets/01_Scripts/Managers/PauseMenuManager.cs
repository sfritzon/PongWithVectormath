using UnityEngine;
using UnityEngine.UI;

public class PauseMenuManager : MonoBehaviour
{

    private GameObject menuPanel;
    
    private int selectedIndex = 0;
    private string[] optionLabels;
    private Text[] optionTexts;
    private bool menuActive = false;
    
    private readonly Color retroWhite = new Color(0.9f, 0.9f, 0.85f, 1f);
    private readonly Color retroYellow = new Color(1f,   0.9f, 0.2f,  1f);
    private readonly Color retroGreen = new Color(0.2f, 1f,   0.4f,  1f);
    private readonly Color retroGrey = new Color(0.4f, 0.4f, 0.4f,  1f);
    
    private BallController _ball;
    private ScoreManager scoreManager;
    private ScoreUI scoreUI;
    private ResetManager resetManager;

    void Start()
    {
        _ball = FindObjectOfType<BallController>();
        scoreManager = ScoreManager.Instance;
        scoreUI = FindObjectOfType<ScoreUI>();
        resetManager = FindObjectOfType<ResetManager>();

        BuildPauseMenu();
        HidePauseMenu();
    }

    void Update()
    {
        // Escape pauses game during active gameplay
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuActive)
                OnResumeClicked();
            else if (!scoreManager.isGameOver)
                ShowPauseMenu();
        }

        if (!menuActive) return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedIndex--;
            if (selectedIndex < 0) 
                selectedIndex = optionTexts.Length - 1;
            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selectedIndex++;
            if (selectedIndex >= optionTexts.Length)
                selectedIndex = 0;
            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            ConfirmSelection();
        }
    }


    private void BuildPauseMenu()
    {
        GameObject canvasGO = new GameObject("PauseMenuCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        menuPanel = new GameObject("PausePanel");
        menuPanel.transform.SetParent(canvasGO.transform, false);

        RectTransform panelRT = menuPanel.AddComponent<RectTransform>();
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        menuPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.95f);

        CreateText(menuPanel, "Title", "PAUSED", 80, new Vector2(0, 200), retroYellow);

        optionLabels = new string[] { "RESUME", "RESTART", "QUIT & SAVE" };
        optionTexts = new Text[optionLabels.Length];

        Vector2[] positions = new Vector2[]
        {
            new Vector2(0,  60),
            new Vector2(0, -60),
            new Vector2(0, -180)
        };

        for (int i = 0; i < optionLabels.Length; i++)
        {
            optionTexts[i] = CreateText(
                menuPanel,
                optionLabels[i],
                optionLabels[i],
                40,
                positions[i],
                retroWhite
            );
        }

        CreateText(menuPanel,"NavHint","UP / DOWN TO NAVIGATE", 22, new Vector2(0, -300), retroGrey);
        CreateText(menuPanel,"SelectHint","ENTER TO SELECT", 22, new Vector2(0, -350), retroGrey);
        CreateText(menuPanel,"EscHint","ESC TO RESUME", 22, new Vector2(0, -400), retroGrey);
    }


    private void UpdateSelection()
    {
        for (int i = 0; i < optionTexts.Length; i++)
        {
            if (i == selectedIndex)
            {
                optionTexts[i].text  = $"> {optionLabels[i]} <";
                optionTexts[i].color = retroYellow;
            }
            else
            {
                optionTexts[i].text  = optionLabels[i];
                optionTexts[i].color = retroWhite;
            }
        }
    }


    private void ConfirmSelection()
    {
        switch (selectedIndex)
        {
            case 0: 
                OnResumeClicked();  
                break;
            
            case 1: 
                OnRestartClicked(); 
                break;
            
            case 2: 
                OnQuitClicked();    
                break;
        }
    }


    private void OnResumeClicked()
    {
        HidePauseMenu();
    }
    

    private void OnRestartClicked()
    {
        HidePauseMenu();
        resetManager.ResetGame();
    }
    

    private void OnQuitClicked()
    {
        scoreManager.SaveScores();
        HidePauseMenu();

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }


    public void ShowPauseMenu()
    {
        selectedIndex = 0;
        UpdateSelection();
        menuPanel.SetActive(true);
        menuActive = true;
        Time.timeScale = 0f;
        AudioManager.Instance?.PauseGameMusic();
    }

    public void HidePauseMenu()
    {
        menuPanel.SetActive(false);
        menuActive = false;
        Time.timeScale = 1f;
        AudioManager.Instance?.ResumeGameMusic();
    }
    

    private Text CreateText(GameObject parent, string name, string content, int fontSize, Vector2 position, Color color)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);

        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = position;
        rt.sizeDelta = new Vector2(800, 150);

        Text text = go.AddComponent<Text>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        Font retroFont = Resources.Load<Font>("Fonts/PressStart2P-Regular");
        text.font = retroFont != null
            ? retroFont
            : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        return text;
    }
}