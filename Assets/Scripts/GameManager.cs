using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [Header("persist")] 
    public GameObject[] persistGameObjects;
    void Awake()
    {
        if (instance != null)
        {
            CleanUpAndDestpry();
            return;
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(instance);
            MakePersistGameObjects();
        }
    }
    private void MakePersistGameObjects()
    {
        foreach (var obj in persistGameObjects)
        {
            if (obj != null)
            {
                DontDestroyOnLoad(obj);
            }
        }
    }
    private void CleanUpAndDestpry()
    {
        foreach (var obj in persistGameObjects)
        {
            Destroy(obj);
        }
        Destroy(gameObject);
    }
}
