using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class MultiplayerUI : MonoBehaviour


{
    public Button hostButton;
    public Button joinButton;
    public GameObject plantplayUI;
    public GameObject worldRoot;

    void Start()
    {
        hostButton.onClick.AddListener(OnHostClicked);
        joinButton.onClick.AddListener(OnJoinClicked);

        plantplayUI.SetActive(false);
        worldRoot.SetActive(false);
    }

    private void OnHostClicked()
    {
        bool started = CustomNetworkManager.Instance.StartHost();

        if (started)
        {
            hostButton.gameObject.SetActive(false);
            joinButton.gameObject.SetActive(false);
            plantplayUI.SetActive(true);
            worldRoot.SetActive(true);
        }
    }

    private void OnJoinClicked()
    {
        bool started = CustomNetworkManager.Instance.StartClient();

        if (started)
        {
            hostButton.gameObject.SetActive(false);
            joinButton.gameObject.SetActive(false);
            plantplayUI.SetActive(false);
        }
    }
}
