using UnityEngine;
using Mirror;
using VContainer.Unity;

public class LevelNetworkManager : NetworkManager
{
    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        using (LifetimeScope.EnqueueParent(LifetimeScope.Find<GameLifetimeScope>()))
        {
            base.OnServerAddPlayer(conn);
        }
    }

    public override void OnStartClient()
    {
        NetworkClient.UnregisterPrefab(playerPrefab);
        NetworkClient.RegisterPrefab(playerPrefab, SpawnPlayer, UnspawnPlayer);
    }

    public override void OnServerDisconnect(NetworkConnectionToClient conn)
    {
        if (conn.identity != null && conn.identity.TryGetComponent(out CharacterNetwork character))
        {
            character.ServerReleaseCarryOnDisconnect();
        }

        base.OnServerDisconnect(conn);
    }

    private GameObject SpawnPlayer(SpawnMessage msg)
    {
        using (LifetimeScope.EnqueueParent(LifetimeScope.Find<GameLifetimeScope>()))
        {
            return Instantiate(playerPrefab, msg.position, msg.rotation);
        }
    }

    private void UnspawnPlayer(GameObject spawned)
    {
        Destroy(spawned);
    }
}
