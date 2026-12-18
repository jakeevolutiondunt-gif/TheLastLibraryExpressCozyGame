using UnityEngine;
using UnityEngine.UI;

public class CozyHudUI : MonoBehaviour
{
    private Text _orderText;
    private Text _promptText;
    private Text _statusText;
    private float _statusTimer;

    private void Awake()
    {
        BuildCanvasIfNeeded();
        SetOrderText(null);
        SetPromptText(string.Empty);
        SetStatusMessage(string.Empty, 0f);
    }

    private void Update()
    {
        if (_statusTimer > 0f)
        {
            _statusTimer -= Time.deltaTime;
            if (_statusTimer <= 0f && _statusText != null)
            {
                _statusText.text = string.Empty;
            }
        }
    }

    public void SetOrderText(BookData activeOrder)
    {
        if (_orderText == null) return;

        if (activeOrder == null)
        {
            _orderText.text = "Заказ: не принят\nНаведите на стойку заказа и нажмите [E]";
        }
        else
        {
            _orderText.text = $"Текущий заказ: «{activeOrder.bookTitle}»\n{activeOrder.cozyNote}";
        }
    }

    public void SetPromptText(string prompt)
    {
        if (_promptText != null)
        {
            _promptText.text = prompt ?? string.Empty;
        }
    }

    public void SetStatusMessage(string message, float duration = 3.5f)
    {
        if (_statusText == null) return;
        _statusText.text = message ?? string.Empty;
        _statusTimer = duration;
    }

    private void BuildCanvasIfNeeded()
    {
        Canvas canvas = GetComponentInChildren<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("CozyHUDCanvas");
            canvasObj.transform.SetParent(transform, false);
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            canvasObj.AddComponent<GraphicRaycaster>();
        }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");

        GameObject dotObj = new GameObject("Crosshair");
        dotObj.transform.SetParent(canvas.transform, false);
        Text dot = dotObj.AddComponent<Text>();
        dot.font = font;
        dot.text = "•";
        dot.fontSize = 28;
        dot.alignment = TextAnchor.MiddleCenter;
        dot.color = new Color(1f, 0.90f, 0.65f, 0.85f);
        RectTransform dotRt = dot.GetComponent<RectTransform>();
        dotRt.anchorMin = new Vector2(0.5f, 0.5f);
        dotRt.anchorMax = new Vector2(0.5f, 0.5f);
        dotRt.sizeDelta = new Vector2(40f, 40f);

        GameObject orderPanel = new GameObject("OrderPanel");
        orderPanel.transform.SetParent(canvas.transform, false);
        Image panelImg = orderPanel.AddComponent<Image>();
        panelImg.color = new Color(0.08f, 0.07f, 0.11f, 0.72f);
        RectTransform panelRt = orderPanel.GetComponent<RectTransform>();
        panelRt.anchorMin = new Vector2(0f, 1f);
        panelRt.anchorMax = new Vector2(0f, 1f);
        panelRt.pivot = new Vector2(0f, 1f);
        panelRt.anchoredPosition = new Vector2(28f, -28f);
        panelRt.sizeDelta = new Vector2(520f, 118f);

        GameObject orderTextObj = new GameObject("OrderText");
        orderTextObj.transform.SetParent(orderPanel.transform, false);
        _orderText = orderTextObj.AddComponent<Text>();
        _orderText.font = font;
        _orderText.fontSize = 22;
        _orderText.color = new Color(1f, 0.94f, 0.80f, 1f);
        _orderText.alignment = TextAnchor.UpperLeft;
        RectTransform orderRt = _orderText.GetComponent<RectTransform>();
        orderRt.anchorMin = Vector2.zero;
        orderRt.anchorMax = Vector2.one;
        orderRt.offsetMin = new Vector2(18f, 14f);
        orderRt.offsetMax = new Vector2(-18f, -14f);

        GameObject promptObj = new GameObject("PromptText");
        promptObj.transform.SetParent(canvas.transform, false);
        _promptText = promptObj.AddComponent<Text>();
        _promptText.font = font;
        _promptText.fontSize = 23;
        _promptText.color = new Color(1f, 0.86f, 0.48f, 1f);
        _promptText.alignment = TextAnchor.MiddleCenter;
        Outline promptOutline = promptObj.AddComponent<Outline>();
        promptOutline.effectColor = new Color(0f, 0f, 0f, 0.75f);
        RectTransform promptRt = _promptText.GetComponent<RectTransform>();
        promptRt.anchorMin = new Vector2(0.5f, 0.5f);
        promptRt.anchorMax = new Vector2(0.5f, 0.5f);
        promptRt.anchoredPosition = new Vector2(0f, -44f);
        promptRt.sizeDelta = new Vector2(720f, 50f);

        GameObject statusObj = new GameObject("StatusText");
        statusObj.transform.SetParent(canvas.transform, false);
        _statusText = statusObj.AddComponent<Text>();
        _statusText.font = font;
        _statusText.fontSize = 22;
        _statusText.color = new Color(0.88f, 0.95f, 0.85f, 1f);
        _statusText.alignment = TextAnchor.MiddleCenter;
        Outline statusOutline = statusObj.AddComponent<Outline>();
        statusOutline.effectColor = new Color(0f, 0f, 0f, 0.75f);
        RectTransform statusRt = _statusText.GetComponent<RectTransform>();
        statusRt.anchorMin = new Vector2(0.5f, 0f);
        statusRt.anchorMax = new Vector2(0.5f, 0f);
        statusRt.pivot = new Vector2(0.5f, 0f);
        statusRt.anchoredPosition = new Vector2(0f, 36f);
        statusRt.sizeDelta = new Vector2(960f, 52f);
    }
}