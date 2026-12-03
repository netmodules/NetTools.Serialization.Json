using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace NetTools.Serialization.TestApplication
{
    internal sealed class TestAssertionException : Exception
    {
        public TestAssertionException(string message) : base(message)
        {
        }
    }

    internal sealed class TestRunner
    {
        private readonly List<(int Number, string Name, bool Passed, string Message, long ElapsedMs)> _results = new List<(int, string, bool, string, long)>();
        private int _testNumber;

        public int PassedCount { get; private set; }
        public int FailedCount { get; private set; }
        public int TotalCount => PassedCount + FailedCount;

        public void WriteHeader(string title)
        {
            string line = new string('=', 72);
            WriteLine(line, ConsoleColor.Cyan);
            WriteLine(title, ConsoleColor.Cyan);
            WriteLine($"Runtime: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}", ConsoleColor.DarkGray);
            WriteLine(line, ConsoleColor.Cyan);
            WriteLine(string.Empty);
        }

        public void Run(string name, string description, Action<Action<string>> testAction)
        {
            _testNumber++;
            WriteLine($"[TEST {_testNumber:D2}] {name}", ConsoleColor.White);
            WriteLine($"  Action : {description}", ConsoleColor.Gray);

            var sw = Stopwatch.StartNew();
            try
            {
                testAction(detail => WriteLine($"  Detail : {detail}", ConsoleColor.DarkGray));
                sw.Stop();

                PassedCount++;
                _results.Add((_testNumber, name, true, "OK", sw.ElapsedMilliseconds));
                WriteLine($"  Result : [PASS] ({sw.ElapsedMilliseconds} ms)", ConsoleColor.Green);
            }
            catch (TestAssertionException ex)
            {
                sw.Stop();

                FailedCount++;
                _results.Add((_testNumber, name, false, ex.Message, sw.ElapsedMilliseconds));
                WriteLine($"  Result : [FAIL] ({sw.ElapsedMilliseconds} ms) - {ex.Message}", ConsoleColor.Red);
            }
            catch (Exception ex)
            {
                sw.Stop();

                FailedCount++;
                string msg = $"{ex.GetType().Name}: {ex.Message}";
                _results.Add((_testNumber, name, false, msg, sw.ElapsedMilliseconds));
                WriteLine($"  Result : [FAIL] ({sw.ElapsedMilliseconds} ms) - Unhandled {msg}", ConsoleColor.Red);
            }

            WriteLine(string.Empty);
        }

        public void Assert(bool condition, string failureMessage)
        {
            if (!condition)
            {
                throw new TestAssertionException(failureMessage);
            }
        }

        public void AssertEqual<T>(T expected, T actual, string label)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
            {
                throw new TestAssertionException($"{label}: expected '{expected}', got '{actual}'.");
            }
        }

        public void AssertNotNull(object value, string label)
        {
            if (value == null)
            {
                throw new TestAssertionException($"{label}: expected non-null value, got null.");
            }
        }

        public void WriteSummary()
        {
            string line = new string('=', 72);
            WriteLine(line, ConsoleColor.Cyan);
            WriteLine($"TEST SUMMARY: {PassedCount} passed, {FailedCount} failed, {TotalCount} total", FailedCount == 0 ? ConsoleColor.Green : ConsoleColor.Red);

            if (FailedCount > 0)
            {
                WriteLine("Failed tests:", ConsoleColor.Red);
                foreach (var result in _results)
                {
                    if (!result.Passed)
                    {
                        WriteLine($"  - [TEST {result.Number:D2}] {result.Name}: {result.Message}", ConsoleColor.Red);
                    }
                }
            }

            WriteLine(line, ConsoleColor.Cyan);
        }

        public static void WriteLine(string message, ConsoleColor? color = null)
        {
            if (color.HasValue && !Console.IsOutputRedirected)
            {
                ConsoleColor previous = Console.ForegroundColor;
                Console.ForegroundColor = color.Value;
                Console.WriteLine(message);
                Console.ForegroundColor = previous;
            }
            else
            {
                Console.WriteLine(message);
            }

            Debug.WriteLine(message);
#if !DEBUG
            if (Debugger.IsAttached)
            {
                Debugger.Log(0, "TestApplication", message + Environment.NewLine);
            }
#endif
        }
    }
}
