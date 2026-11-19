using System.Text;
using DyeDurham.NameSorting;


return await RunCommandLineAsync(args[0]);

static async Task<int> RunCommandLineAsync(string inputPath)
{
    try
    {
        var names = NameSorter.Sort(await File.ReadAllLinesAsync(inputPath));
        var outputPath = Path.Combine(Environment.CurrentDirectory, "sorted-names-list.txt");
        await File.WriteAllLinesAsync(outputPath, names, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

        foreach (var name in names)
        {
            Console.WriteLine(name);
        }

        return 0;
    }
    catch (Exception exception) when (
        exception is IOException
            or UnauthorizedAccessException
            or ArgumentException
            or NotSupportedException
            or FormatException)
    {
        Console.Error.WriteLine(exception.Message);
        return 1;
    }
}
