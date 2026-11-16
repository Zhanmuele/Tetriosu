using System;
using System.Collections.Generic;
using System.Text;

namespace Tetriosu.Game.UsefulFunctions
{
    public static class Collections
    {
        public static void ShuffleStringList(List<string> list)
        {
            Random random = new Random();

            int n = list.Count;
            while (n > 1)
            {
                n--;
                int k = random.Next(n + 1);
                (list[n], list[k]) = (list[k], list[n]);
            }
        }
    }
}
