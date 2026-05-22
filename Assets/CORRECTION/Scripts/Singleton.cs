using UnityEngine;


/// <summary>
/// Classe Singleton generique pour reutilisation
/// </summary>
/// <typeparam name="T">Le type generique qui doit etre le nom de la classe qu'on veut rendre Singleton</typeparam>
public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T instance;

    public static T Instance
    {
        get { return instance; }
    }

    public static bool IsInitialized
    {
        get { return instance != null; }
    }

    protected virtual void Awake()
    {
        if (IsInitialized)
        {
            // Destroy new game object created on scene load
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        instance = (T) this;
    }
}

