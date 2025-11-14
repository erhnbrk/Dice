using UnityEngine;
using UnityEngine.UI;

public abstract class Popup : UIPanel
{
    [SerializeField] private Image background; // Semi-transparent background
    [SerializeField] private Button closeButton; // Optional close button
    [SerializeField] protected float autoCloseTime = 0f; // Time until auto-close (0 = no auto-close)

    protected override void Awake()
    {
        base.Awake();
        if (closeButton != null)
        {
            AddListener(closeButton, OnCloseButtonClicked);
        }

        if (background != null)
        {
            AddBackgroundClickListener();
        }
    }

    public override void Show(float fadeDuration = 0.3f)
    {
        base.Show(fadeDuration);

        if (autoCloseTime > 0)
        {
            Invoke(nameof(AutoClose), autoCloseTime);
        }
    }

    private void AddBackgroundClickListener()
    {
        // Add an invisible button to the background
        var _button = background.GetComponent<Button>();
        _button.onClick.AddListener(OnCloseButtonClicked);
    }

    private void AutoClose()
    {
        UIManager.Instance.HidePopup(PanelKey);
    }

    protected virtual void OnCloseButtonClicked()
    {
        UIManager.Instance.HidePopup(PanelKey);
    }
}