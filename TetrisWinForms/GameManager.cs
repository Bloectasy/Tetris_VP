using System;
using System.Collections.Generic;
using System.Drawing;

namespace TetrisWinForms
{
    public class GameManager
    {
        public int[,] Grid { get; set; } = new int[20, 10];
        public Tetromino CurrentPiece { get; set; }
        public Tetromino GhostPiece { get; set; }
        public Point CurrentPosition { get; set; }
        public Point GhostPosition { get; set; }
        public Tetromino HoldPiece { get; set; }
        public bool CanHold { get; set; } = true;
        public int Score { get; set; } = 0;

        private readonly Queue<Tetromino> nextPieces = new Queue<Tetromino>();
        private readonly Random rand = new Random();

        private static readonly int[][,] shapes =
        {
            new int[,] { {1, 1, 1, 1} },                   // I
            new int[,] { {1, 1}, {1, 1} },                 // O
            new int[,] { {0, 1, 0}, {1, 1, 1} },           // T
            new int[,] { {1, 1, 0}, {0, 1, 1} },           // S
            new int[,] { {0, 1, 1}, {1, 1, 0} },           // Z
            new int[,] { {1, 0, 0}, {1, 1, 1} },           // J
            new int[,] { {0, 0, 1}, {1, 1, 1} }            // L
        };

        public GameManager()
        {
            for (int i = 0; i < 3; i++)
                nextPieces.Enqueue(RandomPiece());

            SpawnPiece();
        }

        public Tetromino RandomPiece()
        {
            int type = rand.Next(shapes.Length);
            return new Tetromino(shapes[type], (TetrominoType)type);
        }

        public void SpawnPiece()
        {
            if (nextPieces.Count == 0)
                nextPieces.Enqueue(RandomPiece());

            CurrentPiece = nextPieces.Dequeue();
            nextPieces.Enqueue(RandomPiece());

            CurrentPosition = new Point(3, 0);
            CanHold = true;
            UpdateGhost();
        }

        public Tetromino[] GetNextPieces() => nextPieces.ToArray();

        public void UpdateGhost()
        {
            GhostPiece = new Tetromino(CurrentPiece.Shape, CurrentPiece.Type);
            Point ghostPos = new Point(CurrentPosition.X, CurrentPosition.Y);

            while (IsValidPosition(GhostPiece.Shape, new Point(ghostPos.X, ghostPos.Y + 1)))
                ghostPos.Y++;

            GhostPosition = ghostPos;
        }

        public bool IsValidPosition(int[,] piece, Point pos)
        {
            for (int y = 0; y < piece.GetLength(0); y++)
            {
                for (int x = 0; x < piece.GetLength(1); x++)
                {
                    if (piece[y, x] != 0)
                    {
                        int newX = pos.X + x;
                        int newY = pos.Y + y;

                        if (newX < 0 || newX >= 10 || newY < 0 || newY >= 20 || Grid[newY, newX] != 0)
                            return false;
                    }
                }
            }
            return true;
        }

        public bool Move(int dx, int dy)
        {
            Point newPos = new Point(CurrentPosition.X + dx, CurrentPosition.Y + dy);
            if (IsValidPosition(CurrentPiece.Shape, newPos))
            {
                CurrentPosition = newPos;
                UpdateGhost();
                return true;
            }
            return false;
        }

        public bool RotateCW()
        {
            int h = CurrentPiece.Shape.GetLength(0);
            int w = CurrentPiece.Shape.GetLength(1);
            int[,] rotated = new int[w, h];

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    rotated[x, h - y - 1] = CurrentPiece.Shape[y, x];

            if (IsValidPosition(rotated, CurrentPosition))
            {
                CurrentPiece = new Tetromino(rotated, CurrentPiece.Type);
                UpdateGhost();
                return true;
            }
            return false;
        }

        public bool RotateCCW()
        {
            int h = CurrentPiece.Shape.GetLength(0);
            int w = CurrentPiece.Shape.GetLength(1);
            int[,] rotated = new int[w, h];

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    rotated[w - x - 1, y] = CurrentPiece.Shape[y, x];

            if (IsValidPosition(rotated, CurrentPosition))
            {
                CurrentPiece = new Tetromino(rotated, CurrentPiece.Type);
                UpdateGhost();
                return true;
            }
            return false;
        }

        public void HardDrop()
        {
            while (Move(0, 1)) { }
            LockPiece();
            ClearLines();
            SpawnPiece();
        }

        public void Hold()
        {
            if (!CanHold) return;

            if (HoldPiece == null)
            {
                HoldPiece = new Tetromino(CurrentPiece.Shape, CurrentPiece.Type);
                SpawnPiece();
            }
            else
            {
                var temp = HoldPiece;
                HoldPiece = new Tetromino(CurrentPiece.Shape, CurrentPiece.Type);
                CurrentPiece = temp;
                CurrentPosition = new Point(3, 0);
                UpdateGhost();
            }
            CanHold = false;
        }

        public void LockPiece()
        {
            for (int y = 0; y < CurrentPiece.Shape.GetLength(0); y++)
                for (int x = 0; x < CurrentPiece.Shape.GetLength(1); x++)
                    if (CurrentPiece.Shape[y, x] != 0)
                        Grid[CurrentPosition.Y + y, CurrentPosition.X + x] = (int)CurrentPiece.Type + 1;
        }

        public void ClearLines()
        {
            int linesCleared = 0;
            for (int y = 19; y >= 0; y--)
            {
                bool full = true;
                for (int x = 0; x < 10; x++)
                    if (Grid[y, x] == 0) { full = false; break; }
                if (full)
                {
                    linesCleared++;
                    for (int row = y; row > 0; row--)
                        for (int col = 0; col < 10; col++)
                            Grid[row, col] = Grid[row - 1, col];
                    for (int col = 0; col < 10; col++)
                        Grid[0, col] = 0;
                    y++;
                }
            }
            if (linesCleared > 0)
                Score += linesCleared * 100 * linesCleared;
        }
    }
}