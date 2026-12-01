using UnityEngine;

public class TargetHealthControler : MonoBehaviour
{
    private IHasHealth _currentTarget;

    private RaycastController _controller;

    private void Awake()
    {
        _controller = GetComponent<RaycastController>();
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
