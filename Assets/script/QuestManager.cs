using UnityEngine;

public class QuestManager : MonoBehaviour
{
    [Header("Ingredienser")]
    private bool hasEgg = false;
    private bool hasMilk = false;

    [Header("Cake")]
    public GameObject cakePrefab;
    public Transform cakeSpawnPoint;

    private bool cakeSpawned = false;

    public void CollectIngredient(int ingredientID)
    {
        if (ingredientID == 1)
        {
            hasEgg = true;
            Debug.Log("Ägg upplockat!");
        }

        if (ingredientID == 2)
        {
            hasMilk = true;
            Debug.Log("Mjölk upplockad!");
        }

        CheckIngredients();
    }

    private void CheckIngredients()
    {
        if (CanBakeCake())
        {
            Debug.Log("Alla ingredienser klara! Du kan baka tårtan.");
        }
    }

    public bool CanBakeCake()
    {
        return hasEgg && hasMilk && !cakeSpawned;
    }

    public bool BakeCake()
    {
        if (!hasEgg || !hasMilk)
        {
            Debug.Log("Du behöver fler ingredienser!");
            return false;
        }

        if (cakeSpawned)
        {
            Debug.Log("Tårtan finns redan!");
            return false;
        }

        if (cakePrefab == null || cakeSpawnPoint == null)
        {
            Debug.LogWarning("QuestManager saknar cakePrefab eller cakeSpawnPoint.");
            return false;
        }

        Instantiate(cakePrefab, cakeSpawnPoint.position, Quaternion.identity);

        Debug.Log("Tårta skapad!");

        cakeSpawned = true;

        hasEgg = false;
        hasMilk = false;

        return true;
    }
}