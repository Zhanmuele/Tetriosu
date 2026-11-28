namespace Tetriosu.Game.UsefulFunctions
{
    public static class MathFunctions
    {
        // go to heck truncated modulo
        public static int Modulo(int dividend, int divisor) => ((dividend % divisor) + divisor) % divisor;
    }
}
