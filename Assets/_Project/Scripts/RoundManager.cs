using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[DefaultExecutionOrder(10000)]
public sealed class RoundManager : MonoBehaviour
{
    public enum RoundState { Countdown, Fighting, Paused, Result }
    public enum RoundResult { None, PlayerWin, OpponentWin, Draw }

    [SerializeField, Min(0f)] private float countdownDuration = 3f;
    [SerializeField, Min(1f)] private float roundDuration = 60f;

    private FighterHealth playerHealth;
    private FighterHealth opponentHealth;
    private FighterMovement playerMovement;
    private FighterMovement opponentMovement;
    private FighterCombat playerCombat;
    private FighterCombat opponentCombat;
    private Rigidbody2D playerBody;
    private Rigidbody2D opponentBody;
    private Vector3 playerStartPosition;
    private Vector3 opponentStartPosition;
    private Quaternion playerStartRotation;
    private Quaternion opponentStartRotation;
    private float countdownRemaining;
    private float timeRemaining;
    private RoundState stateBeforePause;
    private Canvas hudCanvas;
    private GameObject overlay;
    private TMP_Text playerLabel;
    private TMP_Text opponentLabel;
    private TMP_Text timerLabel;
    private TMP_Text overlayLabel;
    private Button resumeButton;
    private Button replayButton;
    private bool resumeCallbackConfigured;
    private bool replayCallbackConfigured;

    public static RoundManager Instance { get; private set; }
    public RoundState State { get; private set; }
    public RoundResult Result { get; private set; }
    public float TimeRemaining => timeRemaining;
    public bool CanReceiveInput => State == RoundState.Fighting;

    private void Awake()
    {
        Instance = this;
        FindFighters();
    }

    private void Start()
    {
        if (playerHealth == null || opponentHealth == null)
        {
            Debug.LogError("RoundManager needs a player and an opponent with FighterHealth.", this);
            enabled = false;
            return;
        }

        playerStartPosition = playerHealth.transform.position;
        opponentStartPosition = opponentHealth.transform.position;
        playerStartRotation = playerHealth.transform.rotation;
        opponentStartRotation = opponentHealth.transform.rotation;
        playerBody = playerHealth.GetComponent<Rigidbody2D>();
        opponentBody = opponentHealth.GetComponent<Rigidbody2D>();

        BuildHud();
        ResetFighters();
        timeRemaining = roundDuration;
        countdownRemaining = countdownDuration;
        State = RoundState.Countdown;
        Result = RoundResult.None;
        Time.timeScale = 0f;
        RefreshHud();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;
        }
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame &&
            State != RoundState.Result)
            TogglePause();

        if (State == RoundState.Countdown)
        {
            countdownRemaining = Mathf.Max(0f, countdownRemaining - Time.unscaledDeltaTime);
            if (countdownRemaining <= 0f)
            {
                State = RoundState.Fighting;
                Time.timeScale = 1f;
            }
        }
        else if (State == RoundState.Fighting)
        {
            timeRemaining = Mathf.Max(0f, timeRemaining - Time.unscaledDeltaTime);
            if (timeRemaining <= 0f)
                ResolveTimeout();
        }

        RefreshHud();
    }

    private void FixedUpdate()
    {
        if (State != RoundState.Fighting)
            return;

        // This runs after both FighterCombat components, so simultaneous knockouts draw.
        if (playerHealth.IsDefeated || opponentHealth.IsDefeated)
        {
            if (playerHealth.IsDefeated && opponentHealth.IsDefeated)
                EndRound(RoundResult.Draw);
            else
                EndRound(playerHealth.IsDefeated ? RoundResult.OpponentWin : RoundResult.PlayerWin);
        }
    }

    public void TogglePause()
    {
        if (State == RoundState.Paused)
            ResumeRound();
        else if (State == RoundState.Countdown || State == RoundState.Fighting)
            PauseRound();
    }

    public void PauseRound()
    {
        if (State != RoundState.Countdown && State != RoundState.Fighting)
            return;

        stateBeforePause = State;
        State = RoundState.Paused;
        Time.timeScale = 0f;
        RefreshHud();
    }

    public void ResumeRound()
    {
        if (State != RoundState.Paused)
            return;

        State = stateBeforePause;
        Time.timeScale = State == RoundState.Fighting ? 1f : 0f;
        RefreshHud();
    }

    public void ReplayRound()
    {
        Time.timeScale = 0f;
        ResetFighters();
        timeRemaining = roundDuration;
        countdownRemaining = countdownDuration;
        Result = RoundResult.None;
        State = RoundState.Countdown;
        stateBeforePause = RoundState.Countdown;
        RefreshHud();
    }

    private void ResolveTimeout()
    {
        if (playerHealth.CurrentHealth == opponentHealth.CurrentHealth)
            EndRound(RoundResult.Draw);
        else
            EndRound(playerHealth.CurrentHealth > opponentHealth.CurrentHealth
                ? RoundResult.PlayerWin
                : RoundResult.OpponentWin);
    }

    private void EndRound(RoundResult result)
    {
        if (State == RoundState.Result)
            return;

        Result = result;
        State = RoundState.Result;
        Time.timeScale = 0f;
        RefreshHud();
    }

    private void FindFighters()
    {
        FighterHealth[] fighters = FindObjectsByType<FighterHealth>(FindObjectsSortMode.None);
        foreach (FighterHealth fighter in fighters)
        {
            if (fighter.GetComponent<PlayerInputController>() != null)
                playerHealth = fighter;
            else if (opponentHealth == null)
                opponentHealth = fighter;
        }

        if (playerHealth == null || opponentHealth == null)
            return;

        playerMovement = playerHealth.GetComponent<FighterMovement>();
        opponentMovement = opponentHealth.GetComponent<FighterMovement>();
        playerCombat = playerHealth.GetComponent<FighterCombat>();
        opponentCombat = opponentHealth.GetComponent<FighterCombat>();
    }

    private void ResetFighters()
    {
        playerHealth.ResetForRound();
        opponentHealth.ResetForRound();

        playerHealth.transform.SetPositionAndRotation(playerStartPosition, playerStartRotation);
        opponentHealth.transform.SetPositionAndRotation(opponentStartPosition, opponentStartRotation);
        if (playerBody != null)
            playerBody.position = playerStartPosition;
        if (opponentBody != null)
            opponentBody.position = opponentStartPosition;

        playerMovement?.ResetForRound();
        opponentMovement?.ResetForRound();
        playerCombat?.ResetForRound(1);
        opponentCombat?.ResetForRound(-1);
    }

    private void BuildHud()
    {
        GameObject canvasObject = new GameObject("RoundHud");
        hudCanvas = canvasObject.AddComponent<Canvas>();
        hudCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<InputSystemUIInputModule>();
        }

        playerLabel = CreateHudLabel("PlayerHealth", hudCanvas.transform,
            new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(24f, -24f),
            new Vector2(360f, 72f), TextAlignmentOptions.Center);
        timerLabel = CreateHudLabel("RoundClock", hudCanvas.transform,
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -24f),
            new Vector2(240f, 72f), TextAlignmentOptions.Center);
        opponentLabel = CreateHudLabel("OpponentHealth", hudCanvas.transform,
            new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-24f, -24f),
            new Vector2(360f, 72f), TextAlignmentOptions.Center);

        overlay = CreatePanel("RoundOverlay", hudCanvas.transform, Vector2.zero, Vector2.one,
            Vector2.zero, new Color(0.04f, 0.05f, 0.06f, 0.82f));
        overlayLabel = CreateHudLabel("RoundMessage", overlay.transform, Vector2.one * 0.5f,
            Vector2.one * 0.5f, new Vector2(0f, 96f), new Vector2(900f, 120f), TextAlignmentOptions.Center);
        overlayLabel.fontSize = 56f;
        resumeButton = CreateButton("ResumeButton", overlay.transform, new Vector2(0f, -12f), "Tiep tuc");
        replayButton = CreateButton("ReplayButton", overlay.transform, new Vector2(0f, -100f), "Choi lai");
        overlay.SetActive(true);
    }

    private TMP_Text CreateHudLabel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Vector2 size, TextAlignmentOptions alignment)
    {
        GameObject panel = CreatePanel(name, parent, anchorMin, anchorMax, position,
            new Color(0.08f, 0.09f, 0.08f, 0.88f));
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.sizeDelta = size;
        TMP_Text text = CreateText(panel.transform, alignment, 34f);
        return text;
    }

    private GameObject CreatePanel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 position, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = (anchorMin + anchorMax) * 0.5f;
        rect.anchoredPosition = position;
        rect.offsetMin = anchorMin == Vector2.zero && anchorMax == Vector2.one ? Vector2.zero : rect.offsetMin;
        rect.offsetMax = anchorMin == Vector2.zero && anchorMax == Vector2.one ? Vector2.zero : rect.offsetMax;
        panel.GetComponent<Image>().color = color;
        return panel;
    }

    private TMP_Text CreateText(Transform parent, TextAlignmentOptions alignment, float fontSize)
    {
        GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(12f, 6f);
        rect.offsetMax = new Vector2(-12f, -6f);
        TMP_Text text = textObject.GetComponent<TextMeshProUGUI>();
        text.font = TMPro.TMP_Settings.defaultFontAsset;
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.alignment = alignment;
        text.color = Color.white;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        return text;
    }

    private Button CreateButton(string name, Transform parent, Vector2 position, string label)
    {
        GameObject buttonObject = CreatePanel(name, parent, Vector2.one * 0.5f, Vector2.one * 0.5f,
            position, new Color(0.58f, 0.31f, 0.10f, 1f));
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(280f, 68f);
        Button button = buttonObject.AddComponent<Button>();
        button.targetGraphic = buttonObject.GetComponent<Image>();
        TMP_Text text = CreateText(buttonObject.transform, TextAlignmentOptions.Center, 30f);
        text.text = label;
        return button;
    }

    private void RefreshHud()
    {
        if (hudCanvas == null || playerHealth == null || opponentHealth == null)
            return;

        playerLabel.text = $"Ga Dieu {playerHealth.CurrentHealth} HP";
        opponentLabel.text = $"Ga Xam {opponentHealth.CurrentHealth} HP";
        timerLabel.text = Mathf.CeilToInt(timeRemaining).ToString("00");

        bool showOverlay = State != RoundState.Fighting;
        overlay.SetActive(showOverlay);
        ConfigureButton(resumeButton, State == RoundState.Paused, ResumeRound, ref resumeCallbackConfigured);
        ConfigureButton(replayButton, State == RoundState.Paused || State == RoundState.Result,
            ReplayRound, ref replayCallbackConfigured);

        if (State == RoundState.Countdown)
            overlayLabel.text = countdownRemaining > 0f
                ? $"San sang trong {Mathf.CeilToInt(countdownRemaining)}"
                : "Bat dau!";
        else if (State == RoundState.Paused)
            overlayLabel.text = "Tam dung";
        else if (State == RoundState.Result)
            overlayLabel.text = Result == RoundResult.Draw ? "Hoa tran!" :
                Result == RoundResult.PlayerWin ? "Ga Dieu thang!" : "Ga Xam thang!";
        else
            overlayLabel.text = string.Empty;
    }

    private void ConfigureButton(Button button, bool visible, UnityEngine.Events.UnityAction callback,
        ref bool callbackConfigured)
    {
        if (button.gameObject.activeSelf != visible)
        {
            button.gameObject.SetActive(visible);
            callbackConfigured = false;
        }

        if (!callbackConfigured)
        {
            button.onClick.RemoveListener(callback);
            button.onClick.AddListener(callback);
            callbackConfigured = true;
        }
    }
}
