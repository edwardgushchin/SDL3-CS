using SDL3;

const SDL.InitFlags events = SDL.InitFlags.Events;

if (!SDL.Init(events))
{
    Console.Error.WriteLine($"SDL.Init failed: {SDL.GetError()}");
    return 1;
}

try
{
    int version = SDL.GetVersion();
    if (version / 1_000_000 != 3 || SDL.WasInit(events) != events)
    {
        Console.Error.WriteLine($"Expected SDL 3 with events initialized. SDL version: {version}.");
        return 1;
    }

    Console.WriteLine($"SDL Native AOT smoke test passed. SDL version: {version}.");
    return 0;
}
finally
{
    SDL.Quit();
}
