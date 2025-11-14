using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    private Dictionary<string, UIPanel> panels = new(); // Use string keys
    private Stack<UIPanel> panelStack = new();
    private Stack<Popup> popupStack = new(); // Stack for managing popups

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private IEnumerator Start()
    {
        if (SceneManager.GetActiveScene().name.Contains("Menu")) yield break;
        
        yield return new WaitForSeconds(.5f);
        
    }

    public void RegisterPanel(UIPanel panel)
    {
        if (!panels.TryAdd(panel.PanelKey, panel))
        {
            Debug.LogWarning($"Panel with key {panel.PanelKey} is already registered.");
            return;
        }

        panel.Hide(0); // Hide the panel immediately after registration
    }

    public void UnregisterPanel(UIPanel panel)
    {
        if (panels.ContainsKey(panel.PanelKey))
        {
            panels.Remove(panel.PanelKey);
        }
    }
    
    public bool IsPanelVisible(string panelKey)
    {
        if (panels.TryGetValue(panelKey, out var panel))
        {
            return panel.gameObject.activeSelf;
        }

        Debug.LogWarning($"Panel {panelKey} not found.");
        return false;
    }

    public T ShowPanel<T>(string panelKey, bool hidePrevious = true, float fadeDuration = 0.3f) where T : UIPanel
    {
        if (!panels.ContainsKey(panelKey))
        {
            Debug.LogWarning($"Panel {panelKey} not found.");
            return null;
        }

        if (hidePrevious && panelStack.Count > 0)
            panelStack.Peek().Hide(fadeDuration);

        var _panel = panels[panelKey] as T;
        _panel.Show(fadeDuration);
        panelStack.Push(_panel);

        return _panel;
    }

    public void HidePanel(string panelKey, float fadeDuration = 0.3f)
    {
        if (panels.TryGetValue(panelKey, out var _panel))
        {
            _panel.Hide(fadeDuration);
        }
    }

    public void GoBack(float fadeDuration = 0.3f)
    {
        if (panelStack.Count <= 1) return;

        var _current = panelStack.Pop();
        _current.Hide(fadeDuration);

        var _previous = panelStack.Peek();
        _previous.Show(fadeDuration);
    }

    // ========================
    // Popup Management
    // ========================

    public T ShowPopup<T>(string popupKey, float fadeDuration = 0.3f) where T : Popup
    {
        if (!panels.ContainsKey(popupKey))
        {
            Debug.LogWarning($"Popup {popupKey} not found.");
            return null;
        }

        var _popup = panels[popupKey] as T;
        _popup.Show(fadeDuration);
        popupStack.Push(_popup);

        // Disable interaction with underlying panels
        if (panelStack.Count > 0)
        {
            panelStack.Peek().GetComponent<CanvasGroup>().interactable = false;
        }

        return _popup;
    }

    public void HidePopup(string popupKey, float fadeDuration = 0.3f)
    {
        // Find the popup in the stack
        var _popupToHide = popupStack.FirstOrDefault(p => p.PanelKey == popupKey);
    
        if (_popupToHide == null)
        {
            Debug.LogWarning($"Popup {popupKey} not found in stack.");
            return;
        }

        // Remove the popup from the stack
        popupStack = new Stack<Popup>(popupStack.Where(p => p != _popupToHide).Reverse());

        // Hide the popup
        _popupToHide.Hide(fadeDuration);

        // Re-enable interaction with underlying panels
        if (panelStack.Count > 0)
        {
            panelStack.Peek().GetComponent<CanvasGroup>().interactable = true;
        }
    }

    public void HideTopPopup(float fadeDuration = 0.3f)
    {
        if (popupStack.Count == 0) return;

        var _popup = popupStack.Pop();
        _popup.Hide(fadeDuration);

        // Re-enable interaction with underlying panels
        if (panelStack.Count > 0)
        {
            panelStack.Peek().GetComponent<CanvasGroup>().interactable = true;
        }
    }
}