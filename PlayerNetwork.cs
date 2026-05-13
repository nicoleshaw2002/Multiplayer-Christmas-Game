using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerNetwork : NetworkBehaviour
{
    public struct PlayerData : INetworkSerializable
    {
        public string playerName;
        public int score;
        public bool isActive;
        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref playerName);
            serializer.SerializeValue(ref score);
            serializer.SerializeValue(ref isActive);
        }
    }

    private NetworkVariable<PlayerData> _playerData = new NetworkVariable<PlayerData>(
        new PlayerData{playerName = "Tom", score = 15, isActive = true},
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Owner);

    private NetworkVariable<int> _playerRoll = 
        new NetworkVariable<int>(0, NetworkVariableReadPermission.Owner,
        NetworkVariableWritePermission.Owner);

    private NetworkVariable<FixedString32Bytes> _greeting = new NetworkVariable<FixedString32Bytes>
    ("Greetings",NetworkVariableReadPermission.Owner, NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        //Subscribe to changes in _playerRoll
        _playerRoll.OnValueChanged += PlayerRollChanged;
        //Subscribe to changes in _greeting
        _greeting.OnValueChanged += PlayerGreetingChanged;
        
        Debug.Log(_playerData.Value.playerName);
        Debug.Log(_playerData.Value.score);
        Debug.Log(_playerData.Value.isActive);
    }


    public override void OnNetworkDespawn()
    {
        //Unsubscribe to changes in _playerRoll
        _playerRoll.OnValueChanged -= PlayerRollChanged;
        //Unsubscribe to changes in _greeting
        _greeting.OnValueChanged -= PlayerGreetingChanged;
    }

    private void PlayerRollChanged(int prevRoll, int newRoll)
    {
        Debug.Log($"The roll value of {OwnerClientId} has changed from {prevRoll} to {newRoll}");    
    }
    
    private void PlayerGreetingChanged(FixedString32Bytes prevGreet, FixedString32Bytes newGreet)
    {
        Debug.Log($"{newGreet}");    
    }

    private void Update()
    {
        if (!IsOwner) return;
        if (Input.GetKeyDown(KeyCode.R))
        {
            _playerRoll.Value = Random.Range(0, 100);
        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            _greeting.Value = "Happy Halloween!";
        }
    }
}
