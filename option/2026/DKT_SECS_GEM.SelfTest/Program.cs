using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using DktSecsGem.SelfTest.Tests;
using DktSecsGem.SelfTest.Wire;

namespace DktSecsGem.SelfTest
{
    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            if (HasArgument(args, "--live-control"))
            {
                string ip;
                string output;
                string expectedSoftwareRevision;
                int port;
                int timeoutSeconds;
                if (!TryGetStringOption(args, "--ip", "127.0.0.1", out ip) ||
                    !TryGetStringOption(args, "--output", null, out output) ||
                    !TryGetStringOption(args, "--expected-softrev", null, out expectedSoftwareRevision) ||
                    !TryGetIntOption(args, "--port", 5000, 1, ushort.MaxValue, out port) ||
                    !TryGetIntOption(args, "--timeout", 10, 1, 3600, out timeoutSeconds))
                    return 2;

                return LiveHostTestRunner.RunControlOnly(
                    ip,
                    port,
                    TimeSpan.FromSeconds(timeoutSeconds),
                    output,
                    expectedSoftwareRevision);
            }

            if (HasArgument(args, "--live-host"))
            {
                string ip;
                string output;
                string expectedSoftwareRevision;
                int port;
                int timeoutSeconds;
                if (!TryGetStringOption(args, "--ip", "127.0.0.1", out ip) ||
                    !TryGetStringOption(args, "--output", null, out output) ||
                    !TryGetStringOption(args, "--expected-softrev", null, out expectedSoftwareRevision) ||
                    !TryGetIntOption(args, "--port", 5000, 1, ushort.MaxValue, out port) ||
                    !TryGetIntOption(args, "--timeout", 90, 1, 3600, out timeoutSeconds))
                    return 2;

                return LiveHostTestRunner.Run(
                    ip,
                    port,
                    TimeSpan.FromSeconds(timeoutSeconds),
                    output,
                    expectedSoftwareRevision);
            }

            if (args != null && (args.Any(a => string.Equals(a, "--wire", StringComparison.OrdinalIgnoreCase)) ||
                                 args.Any(a => string.Equals(a, "--wire-timer", StringComparison.OrdinalIgnoreCase))))
            {
                var output = args.SkipWhile(a => !string.Equals(a, "--output", StringComparison.OrdinalIgnoreCase)).Skip(1).FirstOrDefault();
                var waitForTimer = args.Any(a => string.Equals(a, "--wire-timer", StringComparison.OrdinalIgnoreCase));
                return LocalWireTestRunner.Run(output, waitForTimer);
            }
            if (args != null && args.Any(a => string.Equals(a, "--test", StringComparison.OrdinalIgnoreCase)))
            {
                var result = ContractTestSuite.RunAll();
                return result.Passed ? 0 : 1;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SelfTestForm());
            return 0;
        }

        private static bool HasArgument(string[] args, string name)
        {
            return args != null && args.Any(a => string.Equals(a, name, StringComparison.OrdinalIgnoreCase));
        }

        private static bool TryGetStringOption(string[] args, string name, string defaultValue, out string value)
        {
            value = defaultValue;
            if (args == null) return true;
            for (var index = 0; index < args.Length; index++)
            {
                if (!string.Equals(args[index], name, StringComparison.OrdinalIgnoreCase)) continue;
                if (index + 1 >= args.Length || string.IsNullOrWhiteSpace(args[index + 1]) || args[index + 1].StartsWith("--", StringComparison.Ordinal))
                    return false;
                value = args[index + 1];
                return true;
            }
            return true;
        }

        private static bool TryGetIntOption(string[] args, string name, int defaultValue, int minimum, int maximum, out int value)
        {
            value = defaultValue;
            string raw;
            if (!TryGetStringOption(args, name, null, out raw)) return false;
            if (raw == null) return true;
            if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)) return false;
            return value >= minimum && value <= maximum;
        }
    }
}
