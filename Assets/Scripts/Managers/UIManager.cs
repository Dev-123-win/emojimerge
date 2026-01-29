using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Screen Assets")]
    public VisualTreeAsset mainMenuAsset;
    public VisualTreeAsset gameHUDAsset;
    public VisualTreeAsset gameOverAsset;
    public VisualTreeAsset pauseMenuAsset;
    public VisualTreeAsset settingsAsset;

    [Header("UI Images")]
    public Texture2D gameTitleImage;
    public Texture2D pausedTitleImage;
    public Texture2D gameOverTitleImage;

    private UIDocument uiDocument;
    private VisualElement root;
    private VisualElement activeOverlay;

    // SCREEN CACHING
    private System.Collections.Generic.Dictionary<string, VisualElement> screenCache = new System.Collections.Generic.Dictionary<string, VisualElement>();
    private string currentScreen = "";

    void Awake()
    {
        Instance = this;
        uiDocument = GetComponent<UIDocument>();
        root = uiDocument.rootVisualElement;
        
        ApplySafeArea();
    }

    private void ApplySafeArea()
    {
        if (root == null || root.panel == null) return;

        Rect safeArea = Screen.safeArea;

        // Convert safe area from screen pixels to UI Toolkit panel coordinates
        Vector2 leftTop = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(safeArea.xMin, Screen.height - safeArea.yMax));
        Vector2 rightBottom = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(Screen.width - safeArea.xMax, safeArea.yMin));

        // Apply as padding to the root element to keep all screens safe
        root.style.paddingLeft = leftTop.x;
        root.style.paddingTop = leftTop.y;
        root.style.paddingRight = rightBottom.x;
        root.style.paddingBottom = rightBottom.y;
    }

    private VisualElement GetOrCacheScreen(string screenName, VisualTreeAsset asset)
    {
        if (screenCache.ContainsKey(screenName)) return screenCache[screenName];

        var element = asset.Instantiate();
        // FORCE FULL SCREEN OVERLAY
        element.style.position = Position.Absolute;
        element.style.width = Length.Percent(100);
        element.style.height = Length.Percent(100);
        
        element.style.display = DisplayStyle.None;
        root.Add(element);
        screenCache.Add(screenName, element);
        return element;
    }

    private void SwitchScreen(string screenName)
    {
        foreach (var screen in screenCache)
        {
            screen.Value.style.display = screen.Key == screenName ? DisplayStyle.Flex : DisplayStyle.None;
        }
        currentScreen = screenName;
    }

    void Start()
    {
        ApplySafeArea();
        
        GameManager.Instance.OnGameOver.AddListener(ShowGameOver);
        GameManager.Instance.OnPauseToggled.AddListener(OnPauseToggled);
        GameManager.Instance.OnScoreChanged.AddListener(() => {
             if (currentScreen == "GameHUD") UpdateHUD();
        });
        GameManager.Instance.OnHammerCountChanged.AddListener(() => {
             if (currentScreen == "GameHUD") UpdateHUD();
        });
        
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        var menu = GetOrCacheScreen("MainMenu", mainMenuAsset);
        SwitchScreen("MainMenu");
        
        // Assign title image at runtime
        var titleImage = menu.Q<VisualElement>("GameTitleImage");
        if (titleImage != null && gameTitleImage != null)
        {
            titleImage.style.backgroundImage = new StyleBackground(gameTitleImage);
        }
        
        AudioManager.Instance?.PlayMenuMusic();

        var playBtn = menu.Q<Button>("PlayButton");
        var settingsBtn = menu.Q<Button>("SettingsButton");

        if (playBtn != null)
        {
            playBtn.clicked -= ShowMainMenu_Play; // Clean up old listeners
            playBtn.clicked += ShowMainMenu_Play;
        }

        if (settingsBtn != null)
        {
            settingsBtn.clicked -= ShowSettings;
            settingsBtn.clicked += ShowSettings;
        }
        
        // Pop-in animation for card
        var card = menu.Q<VisualElement>(className: "glass-card");
        if (card != null)
        {
            card.style.scale = new StyleScale(new Scale(Vector3.zero));
            LeanTween.value(0, 1, 0.4f).setEaseOutBack().setOnUpdate((float val) => card.style.scale = new StyleScale(new Scale(Vector3.one * val)));
        }

        var highScoreLabel = menu.Q<Label>("HighScoreLabel");
        if (highScoreLabel != null)
            highScoreLabel.text = "BEST: " + GameManager.Instance.HighScore;
    }

    private void ShowMainMenu_Play()
    {
        AudioManager.Instance?.PlaySFX("Click");
        StartGame();
    }

    public void ReturnToMainMenu()
    {
        GameManager.Instance.StopGame();
        
        // Hide Pause Overlay
        if (activeOverlay != null)
        {
            root.Remove(activeOverlay);
            activeOverlay = null;
        }

        // 1. CLEANUP TWEENS (Vital for cleaning up merge animations)
        LeanTween.cancelAll();

        // 2. CLEANUP SPAWNER
        EmojiSpawner spawner = FindObjectOfType<EmojiSpawner>();
        if (spawner != null)
        {
            spawner.CleanUp();
        }

        // 3. CLEANUP ALL POOLED AND SCENE EMOJIS
        if (EmojiPool.Instance != null)
        {
            EmojiPool.Instance.ReturnAllActive();
        }
        else
        {
            // Fallback if pool is missing
            Emoji[] activeEmojis = FindObjectsOfType<Emoji>();
            foreach (Emoji e in activeEmojis) Destroy(e.gameObject);
        }

        ShowMainMenu();
    }

    public void ShowSettings()
    {
        var settings = GetOrCacheScreen("Settings", settingsAsset);
        SwitchScreen("Settings");

        SetupSettingsButtons(settings);
    }

    private bool settingsSetupDone = false;
    private void SetupSettingsButtons(VisualElement settings)
    {
        if (settingsSetupDone) return;
        settingsSetupDone = true;

        var musicBtn = settings.Q<Button>("MusicToggle");
        musicBtn.clicked += () => {
            SettingsManager.MusicEnabled = !SettingsManager.MusicEnabled;
            musicBtn.text = SettingsManager.MusicEnabled ? "ON" : "OFF";
        };

        var sfxBtn = settings.Q<Button>("SFXToggle");
        sfxBtn.clicked += () => {
            SettingsManager.SFXEnabled = !SettingsManager.SFXEnabled;
            sfxBtn.text = SettingsManager.SFXEnabled ? "ON" : "OFF";
        };

        var hapticsBtn = settings.Q<Button>("HapticsToggle");
        hapticsBtn.clicked += () => {
            SettingsManager.HapticsEnabled = !SettingsManager.HapticsEnabled;
            hapticsBtn.text = SettingsManager.HapticsEnabled ? "ON" : "OFF";
        };

        settings.Q<Button>("BackButton").clicked += () => ShowMainMenu();
    }

    private void StartGame()
    {
        GameManager.Instance.StartGame();
        AudioManager.Instance?.PlayGameplayMusic();
        ShowGameHUD();
        FindObjectOfType<EmojiSpawner>()?.RestartSpawner();
    }

    public void ShowGameHUD()
    {
        var hud = GetOrCacheScreen("GameHUD", gameHUDAsset);
        SwitchScreen("GameHUD");

        SetupHUDButtons(hud);
        UpdateHUD();
    }

    private bool hudSetupDone = false;
    private void SetupHUDButtons(VisualElement hud)
    {
        if (hudSetupDone) return;
        hudSetupDone = true;

        hud.Q<Button>("HammerButton").clicked += () => HammerPowerUp.Instance?.ActivateHammer();
        hud.Q<Button>("PauseButton").clicked += () => GameManager.Instance.TogglePause();

        var watchAdBtn = hud.Q<Button>("WatchAdButton");
        if (watchAdBtn != null)
        {
            watchAdBtn.style.display = DisplayStyle.None; 
            if (AdManager.Instance != null)
            {
                AdManager.Instance.OnRewardedAdReady += (ready) => {
                    UnityMainThreadDispatcher.Instance().Enqueue(() => {
                         if (watchAdBtn != null) 
                             watchAdBtn.style.display = ready ? DisplayStyle.Flex : DisplayStyle.None;
                    });
                };
            }
            watchAdBtn.clicked += () => AdManager.Instance?.ShowRewarded();
        }
    }

    private void OnPauseToggled(bool isPaused)
    {
        if (isPaused)
        {
            activeOverlay = pauseMenuAsset.Instantiate();
            // FORCE FULL SCREEN OVERLAY
            activeOverlay.style.position = Position.Absolute;
            activeOverlay.style.width = Length.Percent(100);
            activeOverlay.style.height = Length.Percent(100);
            
            root.Add(activeOverlay);

            var pausedTitle = activeOverlay.Q<VisualElement>("PausedTitleImage");
            if (pausedTitle != null && pausedTitleImage != null)
            {
                pausedTitle.style.backgroundImage = new StyleBackground(pausedTitleImage);
            }

            activeOverlay.Q<Button>("ResumeButton")?.RegisterCallback<ClickEvent>(e => GameManager.Instance.TogglePause());
            
            var homeBtn = activeOverlay.Q<Button>("RestartButton");
            if (homeBtn != null)
            {
                homeBtn.text = "HOME";
                homeBtn.RegisterCallback<ClickEvent>(e => ReturnToMainMenu());
            }

            var oldHomeBtn = activeOverlay.Q<Button>("QuitButton");
            if (oldHomeBtn != null) oldHomeBtn.style.display = DisplayStyle.None;
            
            activeOverlay.style.opacity = 0;
            LeanTween.value(0, 1, 0.2f).setIgnoreTimeScale(true).setOnUpdate((float val) => activeOverlay.style.opacity = val);
        }
        else
        {
            if (activeOverlay != null)
            {
                root.Remove(activeOverlay);
                activeOverlay = null;
            }
        }
    }

    public void UpdateHUD()
    {
        var scoreLabel = root.Q<Label>("ScoreValue");
        if (scoreLabel != null) scoreLabel.text = GameManager.Instance.Score.ToString();

        var hammerCountLabel = root.Q<Label>("HammerCount");
        if (hammerCountLabel != null) hammerCountLabel.text = GameManager.Instance.HammerCount.ToString();
    }

    public void UpdateNextEmojiPreview(Texture2D emojiTexture)
    {
        var nextIcon = root.Q<VisualElement>("NextEmojiIcon");
        if (nextIcon != null && emojiTexture != null)
        {
            nextIcon.style.backgroundImage = new StyleBackground(emojiTexture);
        }
    }

    public void SetHammerButtonVisual(bool isActive)
    {
        var hammerBtn = root.Q<Button>("HammerButton");
        if (hammerBtn == null) return;

        if (isActive)
        {
            hammerBtn.style.backgroundColor = new StyleColor(Color.yellow);
            hammerBtn.style.scale = new StyleScale(new Vector2(1.1f, 1.1f));
        }
        else
        {
            // Reset to default purple/red from USS
            hammerBtn.style.backgroundColor = new StyleColor(StyleKeyword.Null); 
            hammerBtn.style.scale = new StyleScale(new Vector2(1f, 1f));
        }
    }

    // FLOATING SCORE POPUP
    public void ShowScorePopup(Vector3 worldPos, int score)
    {
        var container = root.Q<VisualElement>("ScorePopupContainer");
        if (container == null) return;

        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
        screenPos.y = Screen.height - screenPos.y; // Flip Y for UI Toolkit

        var popup = new Label("+" + score);
        popup.AddToClassList("score-popup");
        popup.style.left = screenPos.x;
        popup.style.top = screenPos.y;
        container.Add(popup);

        // Animate up and fade
        float startY = screenPos.y;
        LeanTween.value(0, 1, 0.8f).setOnUpdate((float t) => {
            popup.style.top = startY - (t * 80);
            popup.style.opacity = 1 - t;
        }).setOnComplete(() => {
            container.Remove(popup);
        });
    }

    // COMBO DISPLAY
    public void ShowCombo(int comboCount)
    {
        var container = root.Q<VisualElement>("ComboContainer");
        var text = root.Q<Label>("ComboText");
        if (container == null || text == null) return;

        text.text = "x" + comboCount;
        container.style.opacity = 1;
        container.style.scale = new StyleScale(new Scale(Vector2.one * 1.5f));

        LeanTween.value(1.5f, 1f, 0.2f).setEaseOutBack().setOnUpdate((float val) => {
            container.style.scale = new StyleScale(new Scale(Vector2.one * val));
        });
    }

    public void HideCombo()
    {
        var container = root.Q<VisualElement>("ComboContainer");
        if (container == null) return;
        
        LeanTween.value(1, 0, 0.3f).setOnUpdate((float val) => {
            container.style.opacity = val;
        });
    }

    public void ShowGameOver()
    {
        var over = GetOrCacheScreen("GameOver", gameOverAsset);
        SwitchScreen("GameOver");

        var gameOverTitle = over.Q<VisualElement>("GameOverTitleImage");
        if (gameOverTitle != null && gameOverTitleImage != null)
        {
            gameOverTitle.style.backgroundImage = new StyleBackground(gameOverTitleImage);
        }

        over.Q<Label>("FinalScoreLabel").text = "SCORE: " + GameManager.Instance.Score;
        over.Q<Label>("BestScoreLabel").text = "BEST: " + GameManager.Instance.HighScore;

        SetupGameOverButtons(over);

        over.style.scale = new StyleScale(new Scale(Vector3.zero));
        LeanTween.value(0, 1, 0.5f).setEaseOutBack().setOnUpdate((float val) => over.style.scale = new StyleScale(new Scale(new Vector3(val, val, 1))));
    }

    private bool gameOverSetupDone = false;
    private void SetupGameOverButtons(VisualElement over)
    {
        if (gameOverSetupDone) return;
        gameOverSetupDone = true;

        over.Q<Button>("RestartButton")?.RegisterCallback<ClickEvent>(e => GameManager.Instance.RestartGame());
        over.Q<Button>("HomeButton")?.RegisterCallback<ClickEvent>(e => ShowMainMenu());
    }

    public bool IsPointerOverUI()
    {
        if (root == null || root.panel == null) return false;
        
        Vector2 panelPos = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y));
        VisualElement picked = root.panel.Pick(panelPos);
        
        if (picked == null || picked == root) return false;
        
        // Check if the picked element or any parent is a button or has "Button" in its name
        VisualElement current = picked;
        while (current != null && current != root)
        {
            if (current is Button || current.name.Contains("Button") || current.usageHints.HasFlag(UsageHints.DynamicTransform)) 
                return true;
            current = current.parent;
        }

        return picked.pickingMode != PickingMode.Ignore && picked.style.backgroundColor.value.a > 0.1f;
    }
}
