using System;
using Unity.Netcode;

public class EnemyController : NetworkBehaviour, IHasHealth
{

    public EnemyData Data;
    public event Action<EnemyController> OnDeath;

    public string Name => Data.Name;
    public float MaxHealth => Data.MaxHealth;
    public Health Health { get; private set; }

    private NetworkObject _networkObject;

    private void Awake()
    {
        Health = GetComponent<Health>();
        _networkObject = GetComponent<NetworkObject>();

        Health.OnDeath += EnemyDied;
    }

    public void Spawn()
    {
        gameObject.SetActive(true);
        _networkObject.Spawn();
        Health.Initialize(this);
    }

    public void Despawn()
    {
        if (!IsServer) return;
        _networkObject.Despawn(false);
        gameObject.SetActive(false);
    }

    private void EnemyDied()
    {
        if (!IsServer) return;
        OnDeath?.Invoke(this);
    }

}
