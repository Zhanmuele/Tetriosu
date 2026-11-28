using System.Collections.Generic;
using osuTK;

namespace Tetriosu.Game.UsefulFunctions
{
    public static class Vector2Functions
    {
        public static Vector2 RotateVectorBy90degrees(Vector2 vector, bool CCW)
        {
            if (CCW) { return new Vector2(vector.Y, -vector.X); }

            return new Vector2(-vector.Y, vector.X);
        }

        public static Vector2 RotateVectorBy180degrees(Vector2 vector) => -vector;
    }
}
