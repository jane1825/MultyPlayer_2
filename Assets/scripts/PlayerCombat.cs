using Unity.Netcode;
using UnityEngine;

public class PlayerCombat : NetworkBehaviour
{
    [SerializeField] private PlayerNetwork _playerNetwork;
    [SerializeField] private int _damage = 10;

    void Update()
    {
        if (!IsOwner) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, 3f);
            foreach (var hit in hitColliders)
            {
                if (hit.TryGetComponent(out PlayerNetwork target) && target != _playerNetwork)
                {
                    TryAttack(target);
                    break;
                }
            }
        }
    }

    public void TryAttack(PlayerNetwork target)
    {
        if (!IsOwner || target == null)
            return;

        DealDamageServerRpc(target.NetworkObjectId, _damage);
    }

    [ServerRpc]
    private void DealDamageServerRpc(ulong targetObjectId, int damage)
    {
        if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetObjectId, out NetworkObject targetObject))
            return;

        PlayerNetwork targetPlayer = targetObject.GetComponent<PlayerNetwork>();
        if (targetPlayer == null || targetPlayer == _playerNetwork)
            return;

        int nextHp = Mathf.Max(0, targetPlayer.HP.Value - damage);
        targetPlayer.HP.Value = nextHp;
    }
}