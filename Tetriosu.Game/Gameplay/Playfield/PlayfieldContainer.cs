using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osuTK.Graphics;
using Tetriosu.Game.Configuration.Input.Keybinds;
using Tetriosu.Game.Gameplay.Components.BagGenerator;
using Tetriosu.Game.Gameplay.Components.GamePieces;
using Tetriosu.Game.Gameplay.GameSettings;
using Tetriosu.Game.Gameplay.Playfield.SideBar;

namespace Tetriosu.Game.Gameplay.Playfield
{
    public partial class PlayfieldContainer : CompositeDrawable, IKeyBindingHandler<FullPieceActions>
    {
        private CurrentPiece currentPiece;
        private Container blockPiecesContainer;
        private Container ghostPiecesContainer;
        private BagGenerator bagGenerator;
        private NextPiecesSideBar nextPiecesSideBar;
        private HeldPieceSideBar heldPieceSideBar;
        private List<KeyBindingPressEvent<FullPieceActions>> keyPressEventsQueue;
        private List<KeyBindingReleaseEvent<FullPieceActions>> keyReleaseEventsQueue;

         public PlayfieldContainer()
        {
            keyPressEventsQueue = new List<KeyBindingPressEvent<FullPieceActions>>();
            keyReleaseEventsQueue = new List<KeyBindingReleaseEvent<FullPieceActions>>();

            Size = GameSetupValues.DEFAULT_PLAYFIELD_SIZE;
            Anchor = Anchor.Centre;
            Origin = Anchor.Centre;
            Y = -GameSetupValues.BLOCK_SIZE * (GameSetupValues.DEFAULT_ROWS - GameSetupValues.DEFAULT_VISIBLE_ROWS) / 2;

            InternalChildren = new Drawable[]
            {
                new Box()
                {
                    Size = GameSetupValues.DEFAULT_VISIBLE_PLAYFIELD_SIZE,
                    Colour = Color4.Black,
                    Anchor = Anchor.BottomCentre,
                    Origin = Anchor.BottomCentre,
                },
                ghostPiecesContainer = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                },
                blockPiecesContainer = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                },
                currentPiece = new CurrentPiece(120, 16.7, 0.0167, 32, RotationSystemAndKicktable.TetrIoSRS),
                bagGenerator = new BagGenerator(NewBagGenerationRules.SevenBag),
                nextPiecesSideBar = new NextPiecesSideBar(5)
                {
                    Anchor = Anchor.BottomRight,
                    Origin = Anchor.TopLeft,
                    X = 10,
                    Y = -GameSetupValues.DEFAULT_VISIBLE_PLAYFIELD_SIZE.Y,
                },
                heldPieceSideBar = new HeldPieceSideBar()
                {
                    Anchor = Anchor.BottomLeft,
                    Origin = Anchor.TopRight,
                    X = -10,
                    Y = -GameSetupValues.DEFAULT_VISIBLE_PLAYFIELD_SIZE.Y,
                }
            };

            currentPiece.PiecePlacedEvent += onPiecePlaced;
            currentPiece.PieceHeldEvent += onPieceHeld;
            currentPiece.LineClearEvent += onLineClear;
        }

        protected override void LoadComplete()
        {
            nextPiecesSideBar.LoadNextPiecesSideBar();
            setNewCurrentPiece(bagGenerator.GetNextPieceType());
            updateNextPiecesSideBar();

            base.LoadComplete();
        }

        protected override void Update()
        {
            for (int pE = keyPressEventsQueue.Count - 1; pE >= 0; pE--)
            {
                handleKeybindingPressEvent(keyPressEventsQueue[pE]);
                keyPressEventsQueue.RemoveAt(pE);
            }

            for (int rE = keyReleaseEventsQueue.Count - 1; rE >= 0; rE--)
            {
                handleKeyBindingReleaseEvent(keyReleaseEventsQueue[rE]);
                keyReleaseEventsQueue.RemoveAt(rE);
            }

            base.Update();
        }

        #region keybinding

        public bool OnPressed(KeyBindingPressEvent<FullPieceActions> e)
        {
            if (e.Repeat) { return true; }
            keyPressEventsQueue.Add(e);

            return true;
        }

        public void OnReleased(KeyBindingReleaseEvent<FullPieceActions> e) => keyReleaseEventsQueue.Add(e);

        private void handleKeybindingPressEvent(KeyBindingPressEvent<FullPieceActions> e)
        {
            switch (e.Action)
            {
                case FullPieceActions.MoveLeft:
                    currentPiece.HandleMoveLeftKeyPress();
                    break;

                case FullPieceActions.MoveRight:
                    currentPiece.HandleMoveRightKeyPress();
                    break;

                case FullPieceActions.SoftDrop:
                    currentPiece.HandleSoftDropKeyPress();
                    break;

                case FullPieceActions.HardDrop:
                    currentPiece.HandleHardDropKeyPress();
                    break;

                case FullPieceActions.RotateClockWise:
                    currentPiece.HandleRotateCwKeypress();
                    break;

                case FullPieceActions.RotateCounterClockwise:
                    currentPiece.HandleRotateCcwKeyPress();
                    break;

                case FullPieceActions.FlipPiece:
                    currentPiece.HandleFlipPieceKeyPress();
                    break;

                case FullPieceActions.HoldPiece:
                    currentPiece.HandleHoldPieceKeyPress();
                    break;

                default:
                    break;
            }

        }

        private void handleKeyBindingReleaseEvent(KeyBindingReleaseEvent<FullPieceActions> e)
        {
            switch (e.Action)
            {
                case FullPieceActions.MoveLeft:
                    currentPiece.HandleMoveLeftKeyRelease();
                    break;

                case FullPieceActions.MoveRight:
                    currentPiece.HandleMoveRightKeyRelease();
                    break;

                case FullPieceActions.SoftDrop:
                    currentPiece.HandleSoftDropKeyRelease();
                    break;

                case FullPieceActions.HardDrop:
                    currentPiece.HandleHardDropKeyRelease();
                    break;

                case FullPieceActions.RotateClockWise:
                    currentPiece.HandleRotateCwKeyRelease();
                    break;

                case FullPieceActions.RotateCounterClockwise:
                    currentPiece.HandleRotateCcwKeyRelease();
                    break;

                case FullPieceActions.FlipPiece:
                    currentPiece.HandleFlipPieceKeyRelease();
                    break;

                case FullPieceActions.HoldPiece:
                    currentPiece.HandleHoldPieceKeyRelease();
                    break;

                default:
                    break;
            }
        }

        #endregion

        #region events 

        private void onPiecePlaced(object? sender, BlockPiece pieceToRemove)
        {
            removeBlockPieces(pieceToRemove);
            setNewCurrentPiece(bagGenerator.GetNextPieceType());
            updateNextPiecesSideBar();
        }

        private void onPieceHeld(object? sender, List<BlockPiece> fullPieceToRemove)
        {
            string trash = currentPiece.PieceType;
            removeBlockPieces(fullPieceToRemove);

            if (currentPiece.HeldPieceType != "")
            {
                setNewCurrentPiece(currentPiece.HeldPieceType);
                currentPiece.HeldPieceType = trash;
            }
            else
            {
                setNewCurrentPiece(bagGenerator.GetNextPieceType());
                updateNextPiecesSideBar();
                currentPiece.HeldPieceType = trash;
            }

            heldPieceSideBar.UpdateShownPiece(currentPiece.HeldPieceType);
        }

        private void onLineClear(object? sender, List<BlockPiece[]> fullRowsToRemove)
        {
            foreach (BlockPiece[] fullRow in fullRowsToRemove)
            {
                removeBlockPieces(fullRow);
            }
        }

        #endregion

        #region piece removal

        public void AddBlockPiece(BlockPiece blockPiece) => blockPiecesContainer.Add(blockPiece);

        private void removeBlockPieces(BlockPiece pieceToRemove) => blockPiecesContainer.Remove(pieceToRemove, true);

        private void removeBlockPieces(List<BlockPiece> fullPieceToRemove) => blockPiecesContainer.RemoveRange(fullPieceToRemove, true);

        private void removeBlockPieces(BlockPiece[] fullRowToRemove) => blockPiecesContainer.RemoveRange(fullRowToRemove, true);

        private void setNewCurrentPiece(string pieceType) => currentPiece.SetPiece(pieceType, this);

        #endregion

        private void updateNextPiecesSideBar() => nextPiecesSideBar.UpdateShownPieces();
    } 
}
