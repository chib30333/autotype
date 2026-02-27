using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using WindowsInput;
using WindowsInput.Native;

namespace AutoTyper
{
    internal static class Program
    {
        private static readonly InputSimulator Sim = new InputSimulator();
        private static readonly Random Rng = new Random();


        private const int BaseDelayMs = 90;  
        private const int JitterMs = 10; 
        private const int BurstMinChars = 12;
        private const int BurstMaxChars = 28;

        private const double MinWpm = 95.0;
        private const double MaxWpm = 98.0;

        static void Main()
        {
            Console.WriteLine("AUTO TYPER (InputSimulator)");
            Console.WriteLine("Click inside the target app (browser textbox, Notepad, etc.).");
            Console.WriteLine("Typing starts in 4 seconds...");
            Thread.Sleep(4000);

            string script =
                "Use thing, word where program end just get increase this problem that haven.t long home. We kept see both open, school also, life program? Form house - child never many off: feel - be now, more may, he'd dont' do: open state school";

            TypeScript(script);
        }

        private static void TypeScript(string script)
        {
            double wpm = MinWpm + (Rng.NextDouble() * (MaxWpm - MinWpm));
            int baseDelayMs = MsPerCharFromWpm(wpm); 

            foreach (var part in ParseScript(script))
            {
                if (part.Kind == ScriptPartKind.Text)
                {
                    TypeTextHumanLike(part.Value, baseDelayMs);
                }
                else
                {
                    ExecuteToken(part.Value);
                }
            }
        }

        private static int MsPerCharFromWpm(double wpm) => (int)Math.Round(12000.0 / wpm);

        private static void TypeTextHumanLike(string text, int baseDelayMs)
        {
            int burstLeft = Rng.Next(BurstMinChars, BurstMaxChars);
            for(int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                Sim.Keyboard.TextEntry(ch);

                burstLeft--;
                if (burstLeft <= 0)
                {
                    Thread.Sleep(Rng.Next(20, 100));
                    burstLeft = Rng.Next(BurstMinChars, BurstMaxChars);
                }

                int delay = BaseDelayMs + Rng.Next(-JitterMs, JitterMs + 1);
                if (delay < 0) delay = 0;

                if (ch == '.' || ch == ',' || ch == ';' || ch == ':' || ch == '!' || ch == '?')
                {
                    delay += Rng.Next(10, 45);
                }
                else if (ch == '\n' || ch == '\r')
                {
                    delay += Rng.Next(5, 20);
                }

                Thread.Sleep(delay);
            }
        }

        private static void ExecuteToken(string token)
        {
            token = token.Trim();
            string upper = token.ToUpperInvariant();

            switch (upper)
            {
                case "ENTER":
                    Sim.Keyboard.KeyPress(VirtualKeyCode.RETURN);
                    return;

                case "TAB":
                    Sim.Keyboard.KeyPress(VirtualKeyCode.TAB);
                    return;

                case "BACKSPACE":
                case "BACK":
                    Sim.Keyboard.KeyPress(VirtualKeyCode.BACK);
                    return;

                case "CTRL+V":
                    Sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_V);
                    return;

                case "CTRL+A":
                    Sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_A);
                    return;

                case "CTRL+C":
                    Sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C);
                    return;

                case "CTRL+X":
                    Sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_X);
                    return;
            }

            if (upper.StartsWith("DELAY:", StringComparison.Ordinal))
            {
                string msText = token.Substring("DELAY:".Length).Trim();
                if (int.TryParse(msText, out int ms) && ms >= 0)
                    Thread.Sleep(ms);
            }
        }

        private enum ScriptPartKind { Text, Token }

        private readonly struct ScriptPart
        {
            public ScriptPartKind Kind { get; }
            public string Value { get; }
            public ScriptPart(ScriptPartKind kind, string value)
            {
                Kind = kind;
                Value = value;
            }
        }

        private static IEnumerable<ScriptPart> ParseScript(string script)
        {
            var buf = new StringBuilder();
            int i = 0;

            while (i < script.Length)
            {
                if (script[i] == '{' && i + 1 < script.Length && script[i + 1] == '{')
                {
                    buf.Append('{');
                    i += 2;
                    continue;
                }

                if (script[i] == '}' && i + 1 < script.Length && script[i + 1] == '}')
                {
                    buf.Append('}');
                    i += 2;
                    continue;
                }

                if (script[i] == '{')
                {
                    if (buf.Length > 0)
                    {
                        yield return new ScriptPart(ScriptPartKind.Text, buf.ToString());
                        buf.Clear();
                    }

                    int end = script.IndexOf('}', i + 1);
                    if (end == -1)
                    {
                        buf.Append(script.Substring(i));
                        break;
                    }

                    string token = script.Substring(i + 1, end - i - 1);
                    yield return new ScriptPart(ScriptPartKind.Token, token);
                    i = end + 1;
                    continue;
                }

                buf.Append(script[i]);
                i++;
            }

            if (buf.Length > 0)
                yield return new ScriptPart(ScriptPartKind.Text, buf.ToString());
        }
    }
}