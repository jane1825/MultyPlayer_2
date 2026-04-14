using System.Collections;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using Unity.Netcode.Components; 

public class PlayerNetwork : NetworkBehaviour
{
    public NetworkVariable<FixedString32Bytes> Nickname = new(default, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> HP = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> IsAlive = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [SerializeField] private GameObject _visualModel;

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            SubmitNicknameServerRpc(ConnectionUI.PlayerNickname);
            MoveToInitialSpawnPoint();
        }
        else
        {
            var cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
        }

        HP.OnValueChanged += OnHpChanged;
        IsAlive.OnValueChanged += OnIsAliveChanged;
        ToggleVisuals(IsAlive.Value);
    }


    private void MoveToInitialSpawnPoint()
    {
        var cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

   
        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
        if (spawnPoints.Length > 0)
        {
            int idx = Random.Range(0, spawnPoints.Length);
            transform.position = spawnPoints[idx].transform.position;
        }
        else
        {
    
            transform.position = new Vector3(Random.Range(-3f, 3f), 2f, Random.Range(-3f, 3f));
        }

        if (cc != null) cc.enabled = true;
    }

    public override void OnNetworkDespawn()
    {
        HP.OnValueChanged -= OnHpChanged;
        IsAlive.OnValueChanged -= OnIsAliveChanged;
    }

    private void OnHpChanged(int prev, int next)
    {
        if (!IsServer) return;
        if (next <= 0 && IsAlive.Value)
        {
            IsAlive.Value = false;
            StartCoroutine(RespawnRoutine());
        }
    }

    private void OnIsAliveChanged(bool prev, bool next) => ToggleVisuals(next);

    private void ToggleVisuals(bool isVisible)
    {
        if (_visualModel != null) _visualModel.SetActive(isVisible);
        
        var cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = isVisible;
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(3f);

        Vector3 targetPos = new Vector3(Random.Range(-5, 5), 2f, Random.Range(-5, 5));
        GameObject[] spawnPoints = GameObject.FindGameObjectsWithTag("SpawnPoint");
        if (spawnPoints.Length > 0)
        {
            targetPos = spawnPoints[Random.Range(0, spawnPoints.Length)].transform.position;
        }

        HP.Value = 100;
        IsAlive.Value = true;

        RespawnClientRpc(targetPos);
    }

    [ClientRpc]
    private void RespawnClientRpc(Vector3 newPos)
    {
        if (IsOwner)
        {
            var cc = GetComponent<CharacterController>();
            var nt = GetComponent<ClientNetworkTransform>();

            if (cc != null) cc.enabled = false;

            if (nt != null)
            {
                nt.Teleport(newPos, Quaternion.identity, transform.localScale);
            }


            transform.position = newPos;


            Physics.SyncTransforms();

            if (cc != null) cc.enabled = true;

            Debug.Log("Респавн завершен: позиция синхронизирована.");
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void SubmitNicknameServerRpc(string nickname)
    {
        Nickname.Value = string.IsNullOrWhiteSpace(nickname) ? $"Player_{OwnerClientId}" : nickname.Trim();
    }
}