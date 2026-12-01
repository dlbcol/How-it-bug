using System;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class RaycastController : MonoBehaviour
{
    public event Action<IHasHealth> OnHealthTargetFound;
    public event Action OnTargetLost;

    [SerializeField] private float _raycastDistance = 15f;

    private Camera _camera;
    private Collider _currentTarget;

    private void Awake()
    {
        _camera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        if (Physics.Raycast(_camera.transform.position, _camera.transform.forward, out RaycastHit hit, _raycastDistance))
        {
            HandleRaycastHit(hit);
        }
        else
        {
            LostTarget();
        }
    }

    private void HandleRaycastHit(RaycastHit hit)
    {
        if (_currentTarget == hit.collider) return;

        bool isTarget = false;
        IHasHealth targetHealth = hit.collider.GetComponent<IHasHealth>();
        if (targetHealth != null)
        {
            OnHealthTargetFound.Invoke(targetHealth);
            isTarget = true;
        }

        if(isTarget)
        {
            _currentTarget = hit.collider;
        }
        else
        {
            LostTarget();
        }
    }

    private void LostTarget()
    {
        if(_currentTarget == null) return;
        OnTargetLost?.Invoke();
        _currentTarget = null;
    }

}
