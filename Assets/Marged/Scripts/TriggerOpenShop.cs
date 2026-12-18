using StrangeGame.Shop;
using UnityEngine;

public class TriggerOpenShop : MonoBehaviour, IInteractable
{
    [SerializeField] private ShopFacade _shopFacade;

    public void Interact()
    {
        if (_shopFacade.IsOpen)
        {
            _shopFacade.Close();
        }
        else
        {
            _shopFacade.Open();
        }
    }
}
