namespace Tutti.Station.Messages;

public abstract record CcsdsPacket(int Sequence, long UtcMs, Guid Node)
{
    public abstract int Apid { get; }
}