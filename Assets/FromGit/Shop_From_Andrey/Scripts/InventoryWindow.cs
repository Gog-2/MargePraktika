using UnityEngine;
using UnityEngine.UI;

namespace StrangeGame.Shop
{
    public sealed class InventoryWindow : MonoBehaviour
    {
        [SerializeField] private GameObject _root;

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
    }
}
