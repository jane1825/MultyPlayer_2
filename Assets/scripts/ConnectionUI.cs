using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class ConnectionUI : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nicknameInput;
    [SerializeField] private Button hostBtn; 
    [SerializeField] private Button clientBtn;

    public static string PlayerNickname { get; private set; } = "Player";

    private void Awake()
    {
        hostBtn.onClick.AddListener(StartAsHost);
        clientBtn.onClick.AddListener(StartAsClient);
    }

    public void StartAsHost()
    {
        SaveNickname();
        NetworkManager.Singleton.StartHost();
        gameObject.SetActive(false);
    }

    public void StartAsClient()
    {
        SaveNickname();
        NetworkManager.Singleton.StartClient();
        gameObject.SetActive(false);
    }

    private void SaveNickname()
    {
        string rawValue = _nicknameInput != null ? _nicknameInput.text : string.Empty;
        PlayerNickname = string.IsNullOrWhiteSpace(rawValue) ? "Player" : rawValue.Trim();
    }
}