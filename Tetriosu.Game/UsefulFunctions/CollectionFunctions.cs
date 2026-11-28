using System;
using System.Collections.Generic;
using osuTK;

namespace Tetriosu.Game.UsefulFunctions
{
    public static class CollectionFunctions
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

        public static void AddVector2ToVector2List(List<Vector2> vectorList, Vector2 vectorToSumWith)
        {
            for (int i = 0; i < vectorList.Count; i++)
            {
                vectorList[i] += vectorToSumWith;
            }
        }

        public static void AddVector2ToVector2Array(ref Vector2[] vectorArray, Vector2 vectorToSumWith)
        {
            for (int i = 0; i < vectorArray.Length; i++)
            {
                vectorArray[i] += vectorToSumWith;
            }
        }

        public static bool Vector2ArrayHasNegativeX(ref Vector2[] positions)
        {
            foreach (Vector2 pos in positions)
            {
                if (pos.X < 0) { return true; }
            }

            return false;
        }

        public static bool Vector2ArrayHasNegativeY(ref Vector2[] positions)
        {
            foreach (Vector2 pos in positions)
            {
                if (pos.Y < 0) { return true; }
            }

            return false;
        }
    }
}
