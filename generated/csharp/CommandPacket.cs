namespace Tutti.Station.Messages;

public sealed record CommandPacket(int Sequence, long UtcMs, Guid Node, CommandMessage Body)
    : CcsdsPacket(Sequence, UtcMs, Node)
{
    public override int Apid => 100;
}