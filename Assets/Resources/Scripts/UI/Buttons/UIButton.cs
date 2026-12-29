using System;
using UnityEngine;
using UnityEngine.UI;

namespace scrbyy.FpsTemplate.UI.Buttons
{
    [RequireComponent(typeof(Button))]
    public abstract class UIButton : MonoBehaviour
    {
        public event Action OnButtonClickedEvent;

        [SerializeField] protected Button _button;

        protected virtual void OnButtonClicked()
        {
            OnButtonClickedEvent?.Invoke();
        }

        private void Awake()
        {
            if (_button == null)
            {
                _button = GetComponent<Button>();
            }
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(OnButtonClicked);
        }
        private void OnDisable()
        {
            _button.onClick.RemoveListener(OnButtonClicked);
        }
    }
}
