using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PickupManager : NetworkBehaviour
{
    [SerializeField] private GameObject _healthPickupPrefab;
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private float _respawnDelay = 10f;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        foreach (var point in _spawnPoints) SpawnPickup(point.position);
    }

    public void RequestRespawn(Vector3 pos) => StartCoroutine(RespawnRoutine(pos));

    private IEnumerator RespawnRoutine(Vector3 pos)
    {
        yield return new WaitForSeconds(_respawnDelay);
        SpawnPickup(pos);
    }

    private void SpawnPickup(Vector3 pos)
    {
        var go = Instantiate(_healthPickupPrefab, pos, Quaternion.identity);
        go.GetComponent<HealthPickup>().Init(this);
        go.GetComponent<NetworkObject>().Spawn();
    }
}