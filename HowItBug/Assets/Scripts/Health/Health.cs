using System;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class Health : NetworkBehaviour
{
    public NetworkVariable<float> CurrentHealth = new(0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public NetworkVariable<float> MaxHealth = new(10f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);
    public NetworkVariable<FixedString64Bytes> EntityName = new(string.Empty,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    public IHasHealth Entity { get; private set; }
    public bool IsDead => CurrentHealth.Value <= 0f;
    public HealthUI UI {  get; private set; }

    public event Action OnDeath;
    public event Action<float> OnHealthChanged;

    public override void OnNetworkSpawn()
    {
        CurrentHealth.OnValueChanged += NotifyHealthChanged;
        UI = GetComponentInChildren<HealthUI>();
    }

    public override void OnNetworkDespawn()
    {
        CurrentHealth.OnValueChanged -= NotifyHealthChanged;
    }

    public void Initialize(IHasHealth entity)
    {
        Entity = entity;
        CurrentHealth.Value = entity.MaxHealth;
        MaxHealth.Value = entity.MaxHealth;
        EntityName.Value = entity.Name;
    }

    public void TakeDamage(float damage)
    {
        if (!IsServer) return;
        if (IsDead) return;

        CurrentHealth.Value = Mathf.Clamp(CurrentHealth.Value - damage, 0, MaxHealth.Value);

        if (CurrentHealth.Value <= 0)
        {
            OnDeath?.Invoke();
        }
    }

    private void NotifyHealthChanged(float previousValue, float newValue) => OnHealthChanged?.Invoke(newValue);


}
