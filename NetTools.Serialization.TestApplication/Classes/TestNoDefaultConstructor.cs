using System;
using System.Collections.Generic;
using System.Text;

namespace NetTools.Serialization.TestApplication
{
    public class TestNoDefaultConstructor
    {
        string Str;

        public static int ConstructorCallCount { get; set; }

        public string S { get; private set; }
        public bool B { get; private set; }
        public int I { get; private set; }


        public TestNoDefaultConstructor(string s, bool b, int i)
        {
            ConstructorCallCount++;
            TestRunner.WriteLine("  Detail : Non-default constructor invoked.", ConsoleColor.DarkGray);
            S = s;
            B = b;
            I = i;

            //Str = $"{S} {S} {S} {S}";
        }
    }
}
