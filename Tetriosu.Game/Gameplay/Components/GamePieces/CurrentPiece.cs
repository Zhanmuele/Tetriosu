using System;
using System.Collections.Generic;
using System.ComponentModel;
using osu.Framework.Graphics;
using osuTK;
using Tetriosu.Game.Gameplay.GameSettings;
using Tetriosu.Game.Gameplay.Playfield;
using Tetriosu.Game.UsefulFunctions;

namespace Tetriosu.Game.Gameplay.Components.GamePieces
{
    public partial class CurrentPiece : Drawable
    {
        private List<BlockPiece?[]> playfieldData = new List<BlockPiece?[]>((int)GameSetupValues.DEFAULT_ROWS);
        public string PieceType { get; private set; } = "";
        private List<BlockPiece> blockPieces = new List<BlockPiece>(8);

        #region timers (should really create a class for this :P)

        private readonly double dasDelay;
        private readonly double arrDelay;
        private readonly double lockDelay = 500;
        private double? dasDelayTimer;
        private double? arrDelayTimer;
        private double? lockDelayTimer;
        private readonly double gConstant = 16.7;
        private readonly double startingGravityG;
        private double gravityG;
        private readonly double softDropMultiplier;
        private double gravityTimeMs;
        private double softDropGravityTimeMs;
        private double? gravityTimer;

        #endregion

        #region movement variables

        private bool isMoving = false;
        private bool leftMovementKeyHeld = false;
        private bool rightMovementKeyHeld = false;
        private bool rightMovementKeyIsHeldLast = false;
        private bool isSoftDropKeyHeld = false;
        private bool isSoftDropping = false;

        #endregion

        #region rotation variables

        private readonly int rotationModuloValue = 4;
        private int rotationState = 0;
        private bool rotateCwKeyHeld = false;
        private bool rotateCcwKeyHeld = false;
        private bool flipPieceKeyHeld = false;
        private bool hasRotatedCW = false;
        private bool hasRotatedCCW = false;
        private bool hasFlippedPiece = false;

        #endregion

        #region kicktable variables

        private Vector2[][] kicktableCW;
        private Vector2[][] kicktableCCW;
        private Vector2[][] iPieceKicktableCW;
        private Vector2[][] iPieceKicktableCCW;

        #endregion

        #region hard drop, hold piece and lock piece variables

        public string HeldPieceType = "";
        private bool isHardDropKeyHeld = false;
        private bool hasHardDropped = false;
        private bool isHoldPieceKeyHeld = false;
        private bool hasHeldPiece = false;
        private int autoLockCountdown = 15;

        #endregion

        #region piece events

        public event EventHandler<BlockPiece>? PiecePlacedEvent;
        public event EventHandler<List<BlockPiece>>? PieceHeldEvent;
        public event EventHandler<List<BlockPiece[]>>? LineClearEvent;

        #endregion

        public CurrentPiece(double dasDelayValue, double arrDelayValue, double startingGravityValue, double softDropMultiplierValue, RotationSystemAndKicktable kicktableRule)
        {
            dasDelay = dasDelayValue;
            arrDelay = arrDelayValue;
            gravityG = startingGravityG = startingGravityValue;
            softDropMultiplier = softDropMultiplierValue;

            gravityTimeMs = calculateGravityTime();
            softDropGravityTimeMs = calculateSoftDropGravityTime();

            for (int i = 0; i < GameSetupValues.DEFAULT_ROWS; i++)
            {
                playfieldData.Add(new BlockPiece?[(int)GameSetupValues.DEFAULT_COLUMS]);
            }

            switch (kicktableRule)
            {
                case RotationSystemAndKicktable.ClassicSRS:
                case RotationSystemAndKicktable.TetrIoSRS:
                    kicktableCW = Kicktables.CW_KICKTABLE_SRS;
                    kicktableCCW = Kicktables.CCW_KICKTABLE_SRS;
                    break;

                case RotationSystemAndKicktable.None:
                    kicktableCW = Kicktables.NONE;
                    kicktableCCW = Kicktables.NONE;
                    break;

                default: throw new InvalidEnumArgumentException();
            }

            switch (kicktableRule)
            {
                case RotationSystemAndKicktable.ClassicSRS:
                    iPieceKicktableCW = Kicktables.CW_I_PIECE_KICKTABLE_CLASSIC_SRS;
                    iPieceKicktableCCW = Kicktables.CCW_I_PIECE_KICKTABLE_CLASSIC_SRS;
                    break;

                case RotationSystemAndKicktable.TetrIoSRS:
                    iPieceKicktableCW = Kicktables.CW_I_PIECE_KICKTABLE_TETRIO_SRS;
                    iPieceKicktableCCW = Kicktables.CCW_I_PIECE_KICKTABLE_TETRIO_SRS;
                    break;

                case RotationSystemAndKicktable.None:
                    iPieceKicktableCW = Kicktables.NONE;
                    iPieceKicktableCCW = Kicktables.NONE;
                    break;

                default: throw new InvalidEnumArgumentException();
            }
        }

        public void SetPiece(string pieceType, PlayfieldContainer playfield)
        {
            if (!isSoftDropping) { activateGravityTimer(); }
            else { activateSoftDropGravityTimer(); }

            PieceType = pieceType;
            isMoving = false;
            rotationState = 0;
            autoLockCountdown = 15;
            blockPieces.Clear();

            int i = 0;
            foreach (Vector2 blockPos in GameSetupValues.DEFAULT_FULL_BLOCK_SHAPE_POS[PieceType])
            {
                blockPieces.Add(new BlockPiece(blockPos,
                    GameSetupValues.DEFAULT_FULL_BLOCK_COLORS[PieceType],
                    GameSetupValues.DEFAULT_FULL_BLOCK_COLORS_WHEN_PLACED[PieceType],
                    playfield, i));

                i++;
            }
        }

        protected override void Update()
        {
            handleHoldPiece();
            handleHardDrop();
            handlePieceRotation();
            handleVerticalMovement();
            handleHorizontalMovement();
            updateTimers();

            base.Update();
        }

        #region gravity calculation

        private double calculateGravityTime() => Math.Floor(gConstant / gravityG);

        private double calculateSoftDropGravityTime() => Math.Floor(gravityTimeMs / softDropMultiplier);

        #endregion

        #region movement key events

        public void HandleMoveLeftKeyPress()
        {
            leftMovementKeyHeld = true;
            rightMovementKeyIsHeldLast = false;
        }

        public void HandleMoveLeftKeyRelease() => leftMovementKeyHeld = false;

        public void HandleMoveRightKeyPress()
        {
            rightMovementKeyHeld = true;
            rightMovementKeyIsHeldLast = true;
        }

        public void HandleMoveRightKeyRelease() => rightMovementKeyHeld = false;

        public void HandleSoftDropKeyPress() => isSoftDropKeyHeld = true;

        public void HandleSoftDropKeyRelease() => isSoftDropKeyHeld = false;

        #endregion

        #region hard drop, hold piece key events

        public void HandleHardDropKeyPress() => isHardDropKeyHeld = true;

        public void HandleHardDropKeyRelease()
        {
            isHardDropKeyHeld = false;
            hasHardDropped = false;
        }

        public void HandleHoldPieceKeyPress()
        {
            isHoldPieceKeyHeld = true;
        }

        public void HandleHoldPieceKeyRelease()
        {
            isHoldPieceKeyHeld = false;
        }

        #endregion

        #region rotation key events

        public void HandleRotateCwKeypress() => rotateCwKeyHeld = true;

        public void HandleRotateCcwKeyPress() => rotateCcwKeyHeld = true;

        public void HandleFlipPieceKeyPress() => flipPieceKeyHeld = true;

        public void HandleRotateCwKeyRelease()
        {
            rotateCwKeyHeld = false;
            hasRotatedCW = false;
        }

        public void HandleRotateCcwKeyRelease()
        {
            rotateCcwKeyHeld = false;
            hasRotatedCCW = false;
        }

        public void HandleFlipPieceKeyRelease()
        {
            flipPieceKeyHeld = false;
            hasFlippedPiece = false;
        }

        #endregion

        #region horizontal movement 

        private void handleHorizontalMovement()
        {
            if (!leftMovementKeyHeld && !rightMovementKeyHeld)
            {
                deactivateArrTimer();
                isMoving = false;
                return;
            }

            int i = handleHorizontalMovementKeypressPriority();

            if (i == 0) { return; }

            if (!isMoving)
            {
                activateDasTimer();
                attemptHorizontalMovement(i);
            }
            else if ((dasDelayTimer <= 0 || dasDelayTimer == null) && (arrDelayTimer <= 0 || arrDelayTimer == null))
            {
                if (dasDelayTimer != null)
                {
                    if (arrDelay <= 1)
                    {
                        pushPieceToSideOfPlayfield(i);
                        return;
                    }

                    activateArrTimer();
                    arrDelayTimer -= dasDelayTimer;
                    deactivateDasTimer();
                }

                arrDelayTimer += arrDelay;
                attemptHorizontalMovement(i);
            }
        }

        private int handleHorizontalMovementKeypressPriority()
        {
            if (leftMovementKeyHeld && rightMovementKeyHeld)
            {
                return rightMovementKeyIsHeldLast ? 1 : -1;
            }

            if (leftMovementKeyHeld) { return -1; }
            if (rightMovementKeyHeld) { return 1; }
            return 0;
        }

        private void pushPieceToSideOfPlayfield(int x)
        {
            while (attemptHorizontalMovement(x)) { }
        }

        private bool attemptHorizontalMovement(int x)
        {
            if (!horizontalCollisionCheck(x))
            {
                movePieceHorizontally(x);
                autoLockCounterCheck();
                verticalCollisiionCheck(1);

                return true;
            }

            return false;
        }

        private bool horizontalCollisionCheck(int x)
        {
            foreach (BlockPiece p in blockPieces)
            {
                if (p.HorizontalCollisionCheck(p.BlockPosition.X + x, playfieldData))
                {
                    return true;
                }
            }

            return false;
        }

        private void movePieceHorizontally(int x)
        {
            isMoving = true;

            foreach (BlockPiece p in blockPieces)
            {
                p.BlockPosition.X += x;
                p.UpdatePosition();
            }
        }

        #endregion

        #region vertical movement

        private void handleVerticalMovement()
        {
            if (gravityTimeMs <= 1 || (isSoftDropKeyHeld && softDropGravityTimeMs <= 1))
            {
                pushPieceToBottomOfPlayfield();
                return;
            }

            if (isSoftDropKeyHeld && !isSoftDropping)
            {
                attemptVerticalMovement(1);
                activateSoftDropGravityTimer();
                isSoftDropping = true;
            }
            else if (!isSoftDropKeyHeld && isSoftDropping)
            {
                isSoftDropping = false;
                gravityTimer = gravityTimeMs - gravityTimer;
            }

            if (gravityTimer <= 0)
            {
                if (isSoftDropping)
                {
                    gravityTimer += softDropGravityTimeMs;
                }
                else { gravityTimer += gravityTimeMs; }

                attemptVerticalMovement(1);
            }
        }

        private void pushPieceToBottomOfPlayfield()
        {
            while (attemptVerticalMovement(1)) { }
        }

        private bool attemptVerticalMovement(int y)
        {
            if (!verticalCollisiionCheck(y))
            {
                movePieceVertically(y);
                verticalCollisiionCheck(y);

                return true;
            }

            return false;
        }

        private bool verticalCollisiionCheck(int y)
        {
            foreach (BlockPiece p in blockPieces)
            {
                if (p.VerticalCollisionCheck(p.BlockPosition.Y + y, playfieldData))
                {
                    if (autoLockCountdown == 0)
                    {
                        lockAndPlacePiece();
                        return true;
                    }

                    if (lockDelayTimer == null) { activateLoclDelayTimer(); }
                    deactivateGravityTimer();

                    return true;
                }
            }

            if (gravityTimer == null)
            {
                if (isSoftDropping) { activateSoftDropGravityTimer(); }
                else { activateGravityTimer(); }
            }

            return false;
        }

        private void movePieceVertically(int y)
        {
            foreach (BlockPiece p in blockPieces)
            {
                p.BlockPosition.Y += y;
                p.UpdatePosition();
            }
        }

        #endregion

        #region hard drop, hold piece and piece locking

        protected void OnPiecePlaced(BlockPiece p)
        {
            PiecePlacedEvent?.Invoke(this, p);
            performLineClear();
        }

        protected void OnPieceHeld(List<BlockPiece> p)
        {
            PieceHeldEvent?.Invoke(this, p);
        }

        private void handleHardDrop()
        {
            if (hasHardDropped || !isHardDropKeyHeld) { return; }

            hasHardDropped = true;
            pushPieceToBottomOfPlayfield();
            lockAndPlacePiece();
        }

        private void lockAndPlacePiece()
        {
            BlockPiece? pieceToRemove = null;

            foreach (BlockPiece p in blockPieces)
            {
                if (p.IsHidden)
                {
                    pieceToRemove = p;
                    continue;
                }

                playfieldData[(int)p.BlockPosition.Y][(int)p.BlockPosition.X] = p;
                p.UpdatePosition();
                p.PlacePiece();
            }

            hasHeldPiece = false;
            deactivateLockDelayTimer();
            OnPiecePlaced(pieceToRemove!);
        }

        private void handleHoldPiece()
        {
            if (hasHeldPiece || !isHoldPieceKeyHeld) { return; }

            hasHeldPiece = true;
            List<BlockPiece> piecesToRemove = new List<BlockPiece>(blockPieces);
            OnPieceHeld(piecesToRemove);
        }

        private bool autoLockCounterCheck()
        {
            if (lockDelayTimer != null)
            {
                autoLockCountdown--;
                deactivateLockDelayTimer();

                return true;
            }

            return false;
        }

        #endregion

        #region piece rotation

        private void handlePieceRotation()
        {
            if (!rotateCwKeyHeld && !rotateCcwKeyHeld && !flipPieceKeyHeld) { return; }

            if (rotateCwKeyHeld && !hasRotatedCW)
            {
                attemptClockwiseRotation();
            }

            if (rotateCcwKeyHeld && !hasRotatedCCW)
            {
                attemptCounterClockwiseRotation();
            }
        }

        private void attemptClockwiseRotation()
        {
            bool isCollidingAfterRotation = true;
            int failedRotationAttempts = -1;
            rotationState++;
            hasRotatedCW = true;

            Vector2 appliedKick;
            List<Vector2> startingRotatedPositions = rotatePiece(false);
            List<Vector2> rotatedPositions = [.. startingRotatedPositions];

            while (isCollidingAfterRotation)
            {
                isCollidingAfterRotation = rotatedPositionCollisionCheck(rotatedPositions);

                if (isCollidingAfterRotation)
                {
                    failedRotationAttempts++;
                    rotatedPositions = [.. startingRotatedPositions];

                    try
                    {
                        if (PieceType != "I")
                        {
                            appliedKick = kicktableCW[MathFunctions.Modulo(rotationState, rotationModuloValue)][failedRotationAttempts];
                        }
                        else { appliedKick = iPieceKicktableCW[MathFunctions.Modulo(rotationState, rotationModuloValue)][failedRotationAttempts]; }
                    }
                    catch (IndexOutOfRangeException)
                    {
                        rotationState--;
                        return;
                    }

                    applyRotationKicktable(rotatedPositions, appliedKick);
                }
            }

            updateRotatedPiecePositions(rotatedPositions);
            autoLockCounterCheck();
            verticalCollisiionCheck(1);
        }

        private void attemptCounterClockwiseRotation()
        {
            bool isCollidingAfterRotation = true;
            int failedRotationAttempts = -1;
            rotationState--;
            hasRotatedCCW = true;

            Vector2 appliedKick;
            List<Vector2> startingRotatedPositions = rotatePiece(true);
            List<Vector2> rotatedPositions = [.. startingRotatedPositions];

            while (isCollidingAfterRotation)
            {
                isCollidingAfterRotation = rotatedPositionCollisionCheck(rotatedPositions);

                if (isCollidingAfterRotation)
                {
                    failedRotationAttempts++;
                    rotatedPositions = [.. startingRotatedPositions];

                    try
                    {
                        if (PieceType != "I")
                        {
                            appliedKick = kicktableCCW[MathFunctions.Modulo(rotationState, rotationModuloValue)][failedRotationAttempts];
                        }
                        else { appliedKick = iPieceKicktableCCW[MathFunctions.Modulo(rotationState, rotationModuloValue)][failedRotationAttempts]; }
                    }
                    catch (IndexOutOfRangeException)
                    {
                        rotationState++;
                        return;
                    }

                    applyRotationKicktable(rotatedPositions, appliedKick);
                }
            }

            updateRotatedPiecePositions(rotatedPositions);
            autoLockCounterCheck();
            verticalCollisiionCheck(1);
        }

        private List<Vector2> rotatePiece(bool CCW, bool flipPiece = false)
        {
            Vector2 centerOfRotation = blockPieces[0].BlockPosition;
            List<Vector2> rotatedPositions = new List<Vector2>(8);

            foreach (BlockPiece p in blockPieces)
            {
                Vector2 rotPos = p.GetRotatedPosition(centerOfRotation, CCW, flipPiece);
                rotatedPositions.Add(rotPos);
            }

            return rotatedPositions;
        }

        private bool rotatedPositionCollisionCheck(List<Vector2> rotatedPositions)
        {
            foreach (Vector2 pos in rotatedPositions)
            {
                try
                {
                    if (pos.X < 0 || pos.X >= GameSetupValues.DEFAULT_COLUMS || pos.Y < 0 || pos.Y >= GameSetupValues.DEFAULT_ROWS)
                    {
                        return true;
                    }

                    if (playfieldData[(int)pos.Y][(int)pos.X] != null)
                    {
                        return true;
                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    return true;
                }
                catch (IndexOutOfRangeException)
                {
                    return true;
                }
            }

            return false;
        }

        private void applyRotationKicktable(List<Vector2> rotatedPositions, Vector2 appliedKick)
        {
            CollectionFunctions.AddVector2ToVector2List(rotatedPositions, appliedKick);
        }

        private void updateRotatedPiecePositions(List<Vector2> rotatedPositions)
        {
            for (int i = 0; i < blockPieces.Count; i++)
            {
                blockPieces[i].BlockPosition = rotatedPositions[i];
                blockPieces[i].UpdatePosition();
            }
        }

        #endregion

        #region timer handling (should really create a class for this :P)

        private void activateDasTimer() => dasDelayTimer = dasDelay;

        private void activateArrTimer() => arrDelayTimer = arrDelay;

        private void activateLoclDelayTimer() => lockDelayTimer = lockDelay;

        private void activateGravityTimer() => gravityTimer = gravityTimeMs;

        private void activateSoftDropGravityTimer() => gravityTimer = softDropGravityTimeMs;

        private void deactivateDasTimer() => dasDelayTimer = null;

        private void deactivateArrTimer() => arrDelayTimer = null;

        private void deactivateLockDelayTimer() => lockDelayTimer = null;

        private void deactivateGravityTimer() => gravityTimer = null;

        private void updateTimers()
        {
            gravityTimer -= Time.Elapsed;
            if (dasDelayTimer != null) { dasDelayTimer -= Time.Elapsed; }
            if (arrDelayTimer != null) { arrDelayTimer -= Time.Elapsed; }
            if (lockDelayTimer != null) { lockDelayTimer -= Time.Elapsed; }
            if (lockDelayTimer <= 0) { lockAndPlacePiece(); }
        }

        #endregion

        #region perform line clear

        protected void OnLineClear(List<BlockPiece[]> p)
        {
            LineClearEvent?.Invoke(this, p);
        }

        private void performLineClear()
        {
            List<BlockPiece[]> fullRows = getFullRows(out List<int> fullRowsIndexes);

            if (fullRowsIndexes.Count == 0) { return; }

            foreach (int rowIndex in fullRowsIndexes)
            {
                foreach (BlockPiece?[] row in playfieldData)
                {
                    foreach (BlockPiece? piece in row)
                    {
                        if (piece?.BlockPosition.Y < rowIndex)
                        {
                            piece.BlockPosition.Y++;
                            piece.UpdatePosition();
                        }
                    }
                }

                playfieldData.RemoveAt(rowIndex);
                playfieldData.Insert(0, new BlockPiece?[(int)GameSetupValues.DEFAULT_COLUMS]);
            }

            OnLineClear(fullRows);
        }

        private List<BlockPiece[]> getFullRows(out List<int> varFullRowsIndexes)
        {
            List<BlockPiece[]> fullRows = new List<BlockPiece[]>(5);
            List<int> fullRowsIndexes = new List<int>(5);
            int fullRowIndex = -1;
            bool isNotRowFull;

            foreach (BlockPiece?[] row in playfieldData)
            {
                fullRowIndex++;
                isNotRowFull = false;

                foreach (BlockPiece? p in row)
                {
                    if (p == null)
                    {
                        isNotRowFull = true;
                        break;
                    }
                }

                if (isNotRowFull) { continue; }

                fullRowsIndexes.Add(fullRowIndex);
                fullRows.Add(row!);
            }

            varFullRowsIndexes = fullRowsIndexes;
            return fullRows;
        }

        #endregion
    }
}
