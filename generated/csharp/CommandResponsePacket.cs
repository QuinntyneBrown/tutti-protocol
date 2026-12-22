namespace Tutti.Station.Messages;

public sealed record CommandResponsePacket(int Sequence, long UtcMs, Guid Node, CommandResponseMessage Body)
    : CcsdsPacket(Sequence, UtcMs, Node)
{
    public override int Apid => 22;
}