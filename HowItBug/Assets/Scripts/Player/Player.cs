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

        DisableNonOwnerComponents();
    }

    private void DisableNonOwnerComponents()
    {
        if (!IsOwner) return;

        _raycastController.enabled = false;
        _targetHealthController.enabled = false;
    }



}
