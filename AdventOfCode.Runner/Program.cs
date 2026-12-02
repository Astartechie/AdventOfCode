using AdventOfCode.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;
using System.CommandLine;
using System.Reflection;

namespace AdventOfCode.Runner;

internal class Program(ILogger<Program> logger)
{
    private static int Handle(IServiceProvider serviceProvider, string[] args)
    {
        var yearOption = new Option<int>("--year", "-y")
        {
            Description = "The Year of the Puzzle",
            Required = true
        };

        var dayOption = new Option<int>("--day", "-d")
        {
            Description = "The Day of the Puzzle",
            Required = true
        };

        var partOption = new Option<int>("--part", "-p")
        {
            Description = "The Part of the Puzzle (1 or 2)",
            Required = true
        };

        var inputOption = new Option<string>("--input", "-i")
        {
            Description = "The Path of the Input File",
            Required = true
        };

        var rootCommand = new RootCommand("Advent of Code Runner")
        {
            yearOption,
            dayOption,
            partOption,
            inputOption
        };

        rootCommand.SetAction(parseResult =>
            {
                var program = serviceProvider.GetRequiredService<Program>();
                return program.Run(
                    parseResult.GetValue(yearOption),
                    parseResult.GetValue(dayOption),
                    parseResult.GetValue(partOption),
                    parseResult.GetValue(inputOption)
                );
            }
        );

        return rootCommand.Parse(args).Invoke();
    }

    private static int Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        var serviceCollection = new ServiceCollection();
        serviceCollection.AddLogging(loggingBuilder => loggingBuilder.AddSerilog());

        serviceCollection.AddSingleton<Program>();

        var serviceProvider = serviceCollection.BuildServiceProvider();

        return Handle(serviceProvider, args);
    }

    public int Run(int year, int day, int part, string? inputPath)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            throw new ArgumentNullException(nameof(inputPath));
        }

        var assemblyName = $"AdventOfCode.Year{year}";

        Assembly assembly;
        try
        {
            assembly = Assembly.Load(assemblyName);
        }
        catch (Exception)
        {
            throw new InvalidOperationException($"Year {year} is not available.");
        }
        
        var typeName = $"{assemblyName}.Day{day:D2}";
        var type = assembly.GetType(typeName);
        if (type is null || !type.IsAssignableTo(typeof(IPuzzle)))
        {
            throw new InvalidOperationException($"Day {day} is not available for Year {year}.");
        }

        var puzzle = (IPuzzle)Activator.CreateInstance(type)!;

        var output = part switch
        {
            1 => puzzle.FirstChallenge(File.ReadAllText(inputPath)),
            2 => puzzle.SecondChallenge(File.ReadAllText(inputPath)),
            _ => throw new ArgumentException(nameof(part))
        };

        logger.LogInformation(output);
        return 0;
    }
}