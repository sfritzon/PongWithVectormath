using UnityEngine;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    private GameObject menuPanel;
    private Text       continueText;
    
    private int selectedIndex = 0;
    private string[] optionLabels;
    private Text[] optionTexts;
    private bool menuActive = false;
    
    private readonly Color retroWhite = new Color(0.9f, 0.9f, 0.85f, 1f);
    private readonly Color retroYellow = new Color(1f,   0.9f, 0.2f,  1f);
    private readonly Color retroGreen = new Color(0.2f, 1f,   0.4f,  1f);
    private readonly Color retroGrey = new Color(0.4f, 0.4f, 0.4f,  1f);
    private readonly Color selectedColor = new Color(1f,   0.9f, 0.2f,  1f);
    
    private BallController ball;
    private ScoreManager scoreManager;
    private ScoreUI scoreUI;

    void Start()
    {
        ball = FindObjectOfType<BallController>();
        scoreManager = ScoreManager.Instance;
        scoreUI = FindObjectOfType<ScoreUI>();

        BuildMainMenu();
        ShowMainMenu();
    }

    void Update()
    {
        if (!menuActive) return;

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            selectedIndex--;

            // Skip continue if no save
            if (selectedIndex == 1 && !scoreManager.HasSaveFile())
                selectedIndex--;

            if (selectedIndex < 0)
                selectedIndex = optionTexts.Length - 1;

            UpdateSelection();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            selectedIndex++;
            
            if (selectedIndex == 1 && !scoreManager.HasSaveFile())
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


    private void BuildMainMenu()
    {
        GameObject canvasGO = new GameObject("MainMenuCanvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGO.AddComponent<GraphicRaycaster>();

        menuPanel = new GameObject("MenuPanel");
        menuPanel.transform.SetParent(canvasGO.transform, false);

        RectTransform panelRT = menuPanel.AddComponent<RectTransform>();
        panelRT.anchorMin = Vector2.zero;
        panelRT.anchorMax = Vector2.one;
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        menuPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 1.0f);

        CreateText(menuPanel, "Title", "PONG", 100, new Vector2(0, 280), retroYellow);

        // Menu options
        optionLabels = new string[] { "START GAME", "CONTINUE", "QUIT" };
        optionTexts = new Text[optionLabels.Length];

        Vector2[] positions = new Vector2[]
        {
            new Vector2(0,  100),
            new Vector2(0,  -20),
            new Vector2(0, -140)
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

        CreateText(menuPanel,"NavHint","UP / DOWN TO NAVIGATE",22, new Vector2(0, -300), retroGrey);
        CreateText(menuPanel,"SelectHint",  "ENTER TO SELECT",22, new Vector2(0, -350), retroGrey);
        CreateText(menuPanel,"ControlHint", "W/S   UP/DOWN   SPACE",22, new Vector2(0, -400), retroGrey);

        continueText = optionTexts[1];
    }


    private void UpdateSelection()
    {
        for (int i = 0; i < optionTexts.Length; i++)
        {
            if (i == selectedIndex)
            {
                optionTexts[i].text  = $"> {optionLabels[i]} <";
                optionTexts[i].color = selectedColor;
            }
            else if (i == 1 && !scoreManager.HasSaveFile())
            {
                // Grey out continue if no save
                optionTexts[i].text  = optionLabels[i];
                optionTexts[i].color = retroGrey;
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
                OnStartClicked()
                    ;break;
            
            case 1: 
                OnContinueClicked(); 
                break;
            
            case 2: 
                OnQuitClicked();    
                break;
        }
    }
    

    private void OnStartClicked()
    {
        scoreManager.ResetScores();
        scoreManager.DeleteSave();
        ball.ResetBall();
        scoreUI.HideWinMessage();
        HideMainMenu();
        AudioManager.Instance.PlayGameMusic();
    }

    private void OnContinueClicked()
    {
        if (!scoreManager.HasSaveFile())
        {
            return;
        }

        scoreManager.LoadScores();
        ball.ResetBall();
        scoreUI.HideWinMessage();
        HideMainMenu();
        AudioManager.Instance?.PlayGameMusic();
    }

    private void OnQuitClicked()
    {
        scoreManager.SaveScores();

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    

    public void ShowMainMenu()
    {
        selectedIndex = 0;
        UpdateSelection();
        menuPanel.SetActive(true);
        menuActive = true;
        AudioManager.Instance?.PlayMenuMusic();
        Time.timeScale = 0f;
    }

    public void HideMainMenu()
    {
        menuPanel.SetActive(false);
        menuActive = false;
        Time.timeScale = 1f;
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