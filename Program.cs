using System;
using System.Diagnostics;

namespace TimingDemo
{
    public sealed class StopwatchService
    {
        private readonly Stopwatch _watch = new();
        private bool _isRunning;

        /// <summary>Starts (or restarts) the stopwatch. Fails if already running.</summary>
        public void Start()
        {
            if (_isRunning)
                throw new InvalidOperationException("Stopwatch is already running.");

            _watch.Restart(); // Resets to zero and starts
            _isRunning = true;
        }

        /// <summary>Stops the stopwatch and returns the elapsed time. Fails if not running.</summary>
        public TimeSpan Stop()
        {
            if (!_isRunning)
                throw new InvalidOperationException("Stopwatch is not running.");

            _watch.Stop();
            _isRunning = false;
            return _watch.Elapsed;
        }

        /// <summary>Returns the current elapsed time without stopping.</summary>
        public TimeSpan Elapsed => _watch.Elapsed;

        /// <summary>Indicates if the stopwatch is running.</summary>
        public bool IsRunning => _isRunning;
    }

    internal static class Program
    {
        private static void Main()
        {
            var stopwatch = new StopwatchService();
            Console.WriteLine("Stopwatch\nCommands: S=start, T=stop, E=elapsed, Q=quit");

            while (true)
            {
                Console.Write("> ");
                var key = Console.ReadKey(intercept: true);

                try
                {
                    switch (char.ToUpperInvariant(key.KeyChar))
                    {
                        case 'S':
                            stopwatch.Start();
                            Console.WriteLine("Started.");
                            break;

                        case 'T':
                            var elapsed = stopwatch.Stop();
                            Console.WriteLine($"Stopped. Elapsed = {Format(elapsed)}");
                            break;

                        case 'E':
                            Console.WriteLine($"Elapsed = {Format(stopwatch.Elapsed)}"
                                              + (stopwatch.IsRunning ? " (running)" : " (stopped)"));
                            break;

                        case 'Q':
                            Console.WriteLine("Goodbye.");
                            return;

                        default:
                            Console.WriteLine("Unknown command. Use S, T, E, or Q.");
                            break;
                    }
                }
                catch (InvalidOperationException ex)
                {
                    // Fail-fast with a clear message (from our guard checks)
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }

        private static string Format(TimeSpan ts) => ts.ToString(@"hh\:mm\:ss\.fff");
    }
}
