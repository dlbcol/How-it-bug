using UnityEngine;

public class TargetHealthControler : MonoBehaviour
{
    private IHasHealth _currentTarget;

    private RaycastController _controller;
    private Camera _camera;


    private void Awake()
    {
        _controller = GetComponent<RaycastController>();
        _camera = GetComponentInChildren<Camera>();
    }

    private void Update()
    {
        if(_currentTarget != null)
        {
            Vector3 direction = _currentTarget.Health.UI.transform.position - _camera.transform.position;
            direction.y = 0f;
            _currentTarget.Health.UI.transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void OnEnable()
    {
        _controller.OnHealthTargetFound += ShowTargetHealth;
        _controller.OnTargetLost += HidePreviousTargetHealth;
    }

    private void OnDisable()
    {
        _controller.OnHealthTargetFound -= ShowTargetHealth;
        _controller.OnTargetLost -= HidePreviousTargetHealth;
    }

    private void ShowTargetHealth(IHasHealth target)
    {
        HidePreviousTargetHealth();

        _currentTarget = target;
        target.Health.UI.Show();
    }

    private void HidePreviousTargetHealth()
    {
        if (_currentTarget != null)
        {
            _currentTarget.Health.UI.Hide();
        }
    }

}
