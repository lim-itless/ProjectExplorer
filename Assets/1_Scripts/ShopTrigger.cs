using UnityEngine;

public class ShopTrigger : MonoBehaviour
{
    [SerializeField] private ShopUI ShopUI;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == null)
        {
            return;
        }

        ShopUI.SetCanOpen(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerHealth>() == null)
        {
            return;
        }

        ShopUI.SetCanOpen(false);
        ShopUI.CloseShop();
    }
}