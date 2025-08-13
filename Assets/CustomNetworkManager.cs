using UnityEngine;
using Unity.Netcode;

public class CustomNetworkManager : MonoBehaviour
{
    public static CustomNetworkManager Instance;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // bleibt über Szenen hinweg erhalten
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool StartHost()
    {
        if (NetworkManager.Singleton.IsListening)
        {
            Debug.LogWarning("Host läuft bereits. Beende alten Host...");
            NetworkManager.Singleton.Shutdown();
        }

        bool started = NetworkManager.Singleton.StartHost();

        if (started)
            Debug.Log("Host gestartet");
        else
            Debug.LogError("Host konnte nicht gestartet werden!");

        return started;
    }

    public bool StartClient()
    {
        bool started = NetworkManager.Singleton.StartClient();

        if (started)
            Debug.Log("Client gestartet");
        else
            Debug.LogError("Client konnte nicht starten!");

        return started;
    }

    public void Shutdown()
    {
        if (NetworkManager.Singleton.IsListening)
        {
            Debug.Log("Netzwerk wird heruntergefahren...");
            NetworkManager.Singleton.Shutdown();
        }
    }
}
