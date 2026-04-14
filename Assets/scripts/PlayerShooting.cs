using Unity.Netcode;
using UnityEngine;

public class PlayerShooting : NetworkBehaviour
{
    [SerializeField] private GameObject _projectilePrefab;
    [SerializeField] private Transform _firePoint;
    [SerializeField] private float _cooldown = 0.5f;

    private float _lastShotTime;
    private PlayerNetwork _playerNetwork;

    public override void OnNetworkSpawn()
    {
        _playerNetwork = GetComponent<PlayerNetwork>();
    }

    void Update()
    {
        if (!IsOwner || !_playerNetwork.IsAlive.Value) return;

        if (Input.GetKeyDown(KeyCode.Space) && Time.time > _lastShotTime + _cooldown)
        {
            ShootServerRpc(_firePoint.position, _firePoint.forward);
            _lastShotTime = Time.time;
        }
    }

    [ServerRpc]
    private void ShootServerRpc(Vector3 pos, Vector3 dir, ServerRpcParams rpc = default)
    {
        if (!_playerNetwork.IsAlive.Value) return;

        var projectile = Instantiate(_projectilePrefab, pos, Quaternion.LookRotation(dir));
        var netObj = projectile.GetComponent<NetworkObject>();

        netObj.SpawnWithOwnership(rpc.Receive.SenderClientId);
    }
}