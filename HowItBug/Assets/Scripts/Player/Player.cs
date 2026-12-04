using Unity.Netcode;
using UnityEngine;
public class Player : NetworkBehaviour
{
    private RaycastController _raycastController;
    private TargetHealthControler _targetHealthController;

    private void Awake()
    {
        _raycastController = GetComponent<RaycastController>();
        _targetHealthController = GetComponent<TargetHealthControler>();
    }

    public override void OnNetworkSpawn()
    {
        Debug.Log(
    $"Player spawned | " +
    $"IsOwner: {IsOwner} | " +
    $"IsServer: {IsServer} | " +
    $"LocalClientId: {NetworkManager.LocalClientId} | " +
    $"OwnerClientId: {OwnerClientId}"
);

        DisableNonOwnerComponents();
    }

    private void DisableNonOwnerComponents()
    {
        if (IsOwner) return;

        _raycastController.enabled = false;
        _targetHealthController.enabled = false;
    }



}
