using System;
using System.Threading;
using WindowsInput;

public static class SpeedTyper
{
    private static readonly Random Rng = new Random();

    private static int MsPerCharFromWpm(double wpm) => (int)Math.Round(12000.0 / wpm);

    public static void TypeAtWpmRange(InputSimulator sim, string text, double minWpm = 91, double maxWpm = 95)
    {
        double wpm = minWpm + (Rng.NextDouble() * (maxWpm - minWpm));
        int baseDelay = MsPerCharFromWpm(wpm);

        foreach (char ch in text)
        {
            sim.Keyboard.TextEntry(ch);

            int jitter = Rng.Next(-12, 13);
            int delay = Math.Max(0, baseDelay + jitter);

            if (ch == '.' || ch == ',' || ch == ';' || ch == ':' || ch == '!' || ch == '?')
                delay += Rng.Next(40, 90);
            else if (ch == '\n' || ch == '\r')
                delay += Rng.Next(80, 160);

            Thread.Sleep(delay);
        }
    }
}