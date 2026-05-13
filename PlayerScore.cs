using System;
using Unity.Netcode;

public struct PlayerScore: INetworkSerializable, IEquatable<PlayerScore>
{
    public ulong clientId;
    public int score;
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref clientId);
        serializer.SerializeValue(ref score);
    }
    public bool Equals(PlayerScore other)
    {
        return clientId == other.clientId && score == other.score;
    }

    public override bool Equals(object obj)
    {
        return obj is PlayerScore other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientId, score);
    }
}
