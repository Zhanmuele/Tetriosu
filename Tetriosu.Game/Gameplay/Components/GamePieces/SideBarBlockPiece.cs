using osu.Framework.Graphics;
using osu.Framework.Graphics.Shapes;
using osuTK;
using Tetriosu.Game.Gameplay.GameSettings;

namespace Tetriosu.Game.Gameplay.Components.GamePieces
{
    public partial class SideBarBlockPiece : Box
    {
        public SideBarBlockPiece(Vector2 startPos, Colour4 colour)
        {
            Size = GameSetupValues.BLOCK_SIZE_V;
            Colour = colour;
            Position = GameSetupValues.BLOCK_SIZE_V * startPos;
        }
    }
}
