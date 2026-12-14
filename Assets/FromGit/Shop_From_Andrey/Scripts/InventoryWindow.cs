using UnityEngine;
using UnityEngine.UI;

namespace StrangeGame.Shop
{
    public sealed class InventoryWindow : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _closeButton;

        private void Awake()
        {
            _openButton.onClick.AddListener(Toggle);
            _closeButton.onClick.AddListener(Hide);
        }

        private void Start()
        {
            Hide();
        }

        public void Toggle()
        {
            if (_root.activeSelf)
            {
                Hide();
            }
            else
            {
                Show();
            }
        }

        public void Show()
        {
            _root.SetActive(true);
        }

        public void Hide()
        {
            _root.SetActive(false);
        }

        private void OnDestroy()
        {
            _openButton.onClick.RemoveListener(Toggle);
            _closeButton.onClick.RemoveListener(Hide);
        }
    }
}
