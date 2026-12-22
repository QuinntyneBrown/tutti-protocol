using System.Reflection;
using System.Text.Json;
using Tutti.Messages.Adapters;
using Tutti.Messages.Application;

if (args is ["--version"])
{
    Console.WriteLine(Assembly.GetExecutingAssembly().GetName().Version!.ToString(3));
    return 0;
}
if (args.Length != 2)
{
    Console.Error.WriteLine("Usage: tutti-messages <definition.json> <new-directory> | --version");
    return 1;
}

try
{
    var contract = ContractReader.Read(args[0]);
    var outputs = new Generate(new CSharpEmitter(), new AngularEmitter()).Run(contract);
    var destination = Path.TrimEndingDirectorySeparator(Path.GetFullPath(args[1]));
    if (Path.Exists(destination)) throw new InvalidDataException("Output path already exists.");
    var staging = destination + "." + Guid.NewGuid().ToString("N");
    Directory.CreateDirectory(staging);
    try
    {
        foreach (var output in outputs)
        {
            var path = Path.Combine(staging, output.Path);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllText(path, output.Content.ReplaceLineEndings("\n"));
        }
        Directory.Move(staging, destination);
    }
    finally
    {
        if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);
    }
    return 0;
}
catch (InvalidDataException error) { Console.Error.WriteLine(error.Message); }
catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException)
{
    Console.Error.WriteLine("Malformed JSON or invalid definition structure.");
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
{
    Console.Error.WriteLine("Check the input file and output path permissions.");
}
return 1;
