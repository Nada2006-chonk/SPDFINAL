using UnityEngine;

public class QuestChecker : MonoBehaviour
{
    public static QuestChecker Instance;

    [Header("Quest Status")]
    public bool hasPickedUpCake = false;

    private void Awake()
    {
        Instance = this;
    }

    public void PickUpCake()
    {
        hasPickedUpCake = true;
        Debug.Log("Cake picked up! Door is now unlocked.");
    }

    public bool CanGoToNextLevel()
    {
        return hasPickedUpCake;
    }
}