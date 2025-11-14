using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public abstract class UIPanel : MonoBehaviour
{
    public string PanelKey; // Unique identifier for the panel
    public bool IsPersistent;

    private CanvasGroup canvasGroup;
    private List<UnityAction> listeners = new();

    protected virtual void Awake()
    {
        // Ensure there's a CanvasGroup component
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        // Initialize as hidden
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    protected virtual void Start()
    {
        // Register the panel with the UIManager
        UIManager.Instance.RegisterPanel(this);
    }

    public virtual void Initialize() { }

    public virtual void Show(float fadeDuration = 0.3f)
    {
        StopAllCoroutines();
        StartCoroutine(FadeCanvasGroup(1, fadeDuration));
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        
        Initialize();
    }

    public virtual void Hide(float fadeDuration = 0.3f)
    {
        StopAllCoroutines();
        StartCoroutine(FadeCanvasGroup(0, fadeDuration));
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private IEnumerator FadeCanvasGroup(float targetAlpha, float duration)
    {
        float startAlpha = canvasGroup.alpha;
        float time = 0;

        while (time < duration)
        {
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            time += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
    }

    protected virtual void AddListener(Button button, UnityAction action)
    {
        if (button == null) return;
        button.onClick.AddListener(action);
        listeners.Add(action);
    }

    protected virtual void ClearListeners()
    {
        foreach (var listener in listeners)
        {
            // Remove listeners from all buttons
            foreach (var button in GetComponentsInChildren<Button>())
            {
                button.onClick.RemoveListener(listener);
            }
        }
        listeners.Clear();
    }

    protected virtual void OnDestroy()
    {
        ClearListeners();
        UIManager.Instance.UnregisterPanel(this);
    }
}