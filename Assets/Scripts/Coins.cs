using UnityEngine;
using UnityEngine.UI;
public class Coins : MonoBehaviour
{
    [SerializeField] private int coins;

    [SerializeField] private Text coinsText;


    public void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "CosinsTag")
        {
            coins++;
            coinsText.text = coins.ToString();
            Destroy(collision.gameObject);
        }
    }

    private void UpdateUI()
    {
        coinsText.text = coins.ToString();
    }
}