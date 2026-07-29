using UnityEngine;

public class PickUpSpawner : MonoBehaviour
{
    [SerializeField] private GameObject goinCoin, health, stamina;

    public void DropItems()
    {
        int randomNum = Random.Range(1, 5);

        if (randomNum == 1)
        { 
            Instantiate(health, transform.position, Quaternion.identity);
        }
        
        if (randomNum == 2)
        {
            Instantiate(stamina, transform.position, Quaternion.identity);
        }

        if (randomNum == 3)
        {
            int randomAmountGold = Random.Range(1, 10);
            
            for (int i = 0; i < randomAmountGold; i++)
            {
                Instantiate(goinCoin, transform.position, Quaternion.identity);
            }
        }
    }
}
