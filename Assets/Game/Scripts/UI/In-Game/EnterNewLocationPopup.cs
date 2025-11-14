using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.In_Game
{
    public class EnterNewLocationPopup : Popup
    {
        [SerializeField] private TextMeshProUGUI locationNameText;
        [SerializeField] private Button okButton;
        [SerializeField] private Button cancelButton;

        

        public void SetLocationData(Action onOk = null, Action onCancel = null)
        {
            if (onOk == null)
            {
                okButton.interactable = false;
            }
            else
            {
                okButton.onClick.RemoveAllListeners();
                okButton.onClick.AddListener(() =>
                {
                    onOk.Invoke();
                    Hide();
                });
            }
            

            if (onCancel == null)
            {
                cancelButton.interactable = false;
            }
            else
            {
                cancelButton.onClick.RemoveAllListeners();
                cancelButton.onClick.AddListener(() =>
                {
                    onCancel.Invoke();
                    Hide();
                });
            }
            
        }

        public void UpdateLocationUI(string name)
        {
            locationNameText.text = name;
        }
    }
}