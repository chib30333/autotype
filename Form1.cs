using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsInput;
using WindowsInput.Native;

namespace AutoTyperWinForms
{
    public partial class Form1 : Form
    {
        private readonly InputSimulator sim = new InputSimulator();
        private CancellationTokenSource cts;

        private const double MinWpm = 91.0;
        private const double MaxWpm = 95.0;

        private readonly Random rng = new Random();

        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            txtScript.Text =
                "Should interest. Leave from, that some; fact then, you - many since between all old wouldn't such leave (high) own hand, no too world. Fact stand use, never call, small that'll 'word'";
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            btnStop.Enabled = true;

            cts?.Cancel();
            cts = new CancellationTokenSource();
            var token = cts.Token;

            try
            {
                await Task.Delay(800, token);

                bool focused = WindowFocus.FocusFirstWindowOfProcess("chrome", "msedge", "firefox");
                if (!focused)
                {
                    MessageBox.Show("Browser not found. Open Chrome/Edge/Firefox first, then try again.");
                    return;
                }

                await Task.Delay(250, token);

                sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_L);
                await Task.Delay(80, token);
                sim.Keyboard.TextEntry("https://monkeytype.com");
                sim.Keyboard.KeyPress(VirtualKeyCode.RETURN);

                await Task.Delay(2500, token);

                await Task.Delay(1500, token);

                string script = txtScript.Text;

                await Task.Run(() => TypeScriptHumanLike(script, token), token);
            }
            catch (OperationCanceledException)
            {
                
            }
            finally
            {
                btnStart.Enabled = true;
                btnStop.Enabled = false;
            }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
        }
        private void TypeScriptHumanLike(string script, CancellationToken token)
        {
            double wpm = MinWpm + (rng.NextDouble() * (MaxWpm - MinWpm));
            int baseDelayMs = MsPerCharFromWpm(wpm); 

            foreach (var part in ParseScript(script))
            {
                token.ThrowIfCancellationRequested();

                if (part.Kind == ScriptPartKind.Text)
                {
                    TypeTextHumanLike(part.Value, baseDelayMs, token);
                }
                else
                {
                    ExecuteToken(part.Value, token);
                }
            }
        }

        private static int MsPerCharFromWpm(double wpm)
        {
            return (int)Math.Round(12000.0 / wpm);
        }

        private void TypeTextHumanLike(string text, int baseDelayMs, CancellationToken token)
        {
            foreach (char ch in text)
            {
                token.ThrowIfCancellationRequested();

                sim.Keyboard.TextEntry(ch);

                int jitter = rng.Next(-12, 13);
                int delay = Math.Max(0, baseDelayMs + jitter);

                if (ch == '.' || ch == ',' || ch == ';' || ch == ':' || ch == '!' || ch == '?')
                    delay += rng.Next(40, 90);
                else if (ch == '\n' || ch == '\r')
                    delay += rng.Next(80, 160);

                Thread.Sleep(delay);
            }
        }

        private void ExecuteToken(string tokenText, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            tokenText = tokenText.Trim();
            string upper = tokenText.ToUpperInvariant();

            if (upper == "ENTER") { sim.Keyboard.KeyPress(VirtualKeyCode.RETURN); return; }
            if (upper == "TAB") { sim.Keyboard.KeyPress(VirtualKeyCode.TAB); return; }
            if (upper == "BACKSPACE" || upper == "BACK") { sim.Keyboard.KeyPress(VirtualKeyCode.BACK); return; }

            if (upper == "CTRL+V") { sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_V); return; }
            if (upper == "CTRL+A") { sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_A); return; }
            if (upper == "CTRL+C") { sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_C); return; }
            if (upper == "CTRL+X") { sim.Keyboard.ModifiedKeyStroke(VirtualKeyCode.CONTROL, VirtualKeyCode.VK_X); return; }

            if (upper.StartsWith("DELAY:", StringComparison.Ordinal))
            {
                var msText = tokenText.Substring("DELAY:".Length).Trim();
                if (int.TryParse(msText, out int ms) && ms >= 0)
                    Thread.Sleep(ms);
                return;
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

                    string token = script.Substring(i + 1, end - (i + 1));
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