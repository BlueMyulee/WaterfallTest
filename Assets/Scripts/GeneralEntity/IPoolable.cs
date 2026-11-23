using UnityEngine;

public interface IPoolable
{
    void Spawn();
    void Despawn();

    int GetTypeIndex();
}
