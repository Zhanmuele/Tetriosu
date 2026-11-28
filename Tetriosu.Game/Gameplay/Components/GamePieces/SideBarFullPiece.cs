using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osuTK;
using Tetriosu.Game.Gameplay.GameSettings;
using Tetriosu.Game.UsefulFunctions;

namespace Tetriosu.Game.Gameplay.Components.GamePieces
{
    public partial class SideBarFullPiece : Container
    {
        private Vector2[] positions;
        private Container box;
        private readonly string pieceType;

        public SideBarFullPiece(string pieceType)
        {
            this.pieceType = pieceType;
            AutoSizeAxes = Axes.Both;
            Anchor = Anchor.TopCentre;
            Origin = Anchor.TopCentre;

            InternalChild = box = new Container()
            {
                AutoSizeAxes = Axes.Both,
                Anchor = Anchor.TopCentre,
                Origin = Anchor.TopCentre,
            };

            positions = new Vector2[GameSetupValues.DEFAULT_FULL_BLOCK_SHAPE_POS[pieceType].Length];
            GameSetupValues.DEFAULT_FULL_BLOCK_SHAPE_POS[pieceType].CopyTo(positions, 0);

            bool hasNegativeX = true;
            while (hasNegativeX)
            {
                hasNegativeX = CollectionFunctions.Vector2ArrayHasNegativeX(ref positions);

                if (hasNegativeX)
                {
                    CollectionFunctions.AddVector2ToVector2Array(ref positions, Vector2.UnitX);
                }
            }

            bool hasNegativeY = true;
            while (hasNegativeY)
            {
                hasNegativeY = CollectionFunctions.Vector2ArrayHasNegativeY(ref positions);

                if (hasNegativeY)
                {
                    CollectionFunctions.AddVector2ToVector2Array(ref positions, Vector2.UnitY);
                }
            }

            int x = 0;
            foreach (Vector2 pos in positions)
            {
                if (x == 0) { x++; continue; }

                box.Add(new SideBarBlockPiece(pos, GameSetupValues.DEFAULT_FULL_BLOCK_COLORS_WHEN_PLACED[pieceType])
                {
                    Anchor = Anchor.TopLeft,
                    Origin = Anchor.TopLeft,
                });
            }
        }

        public override string ToString()
        {
            return $"{base.ToString()}_Type={pieceType}";
        }
    }
}
