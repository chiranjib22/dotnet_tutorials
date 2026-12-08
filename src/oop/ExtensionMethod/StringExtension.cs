using System;
using System.Collections.Generic;
using System.Text;

namespace ExtensionMethod
{
    public static class StringExtension
    {
        public static int GetWordCount(this string inputValue)
        {
            if(!string.IsNullOrWhiteSpace(inputValue))
            {
                string[] countWords = inputValue.Split(' ');
                return countWords.Count();
            }
            return 0;
        }

    }
}
