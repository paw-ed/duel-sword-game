using UnityEngine;

public class AudioManagers : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public static AudioManagers Instance { get; private set; }
    public AudioSource audioSource;
    void Start()
    {
        Instance = this;
    }

    


}
