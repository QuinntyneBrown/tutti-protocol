using Tutti.Messages.Domain;

namespace Tutti.Messages.Application;

public record FileOutput(string Path, string Content);

public interface IEmitter
{
    IEnumerable<FileOutput> Emit(Contract contract);
}

public class Generate(params IEmitter[] emitters)
{
    public IEnumerable<FileOutput> Run(Contract contract)
    {
        contract.Validate();
        return emitters.SelectMany(emitter => emitter.Emit(contract));
    }
}
