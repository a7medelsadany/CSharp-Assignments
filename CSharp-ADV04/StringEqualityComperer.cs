using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__ADV04
{
    internal class StringEqualityComperer : IEqualityComparer<string>
    {
        public new bool Equals(object? x, object? y)
        {
            string? X = x as string;
            string? Y = y as string;
            return X?.ToLower().Equals(Y?.ToLower())??false;
        }


        public bool Equals(string? x, string? y)
        {
            return x?.ToLower().Equals(y?.ToLower()) ?? false;
        }

        public int GetHashCode(object obj)
        {
            string? value = obj as string;
            return value?.GetHashCode() ?? throw new ArgumentException("Object is not string");
        }


        public int GetHashCode([DisallowNull] string value)
        {
            return value.GetHashCode();
        }
    }
}
