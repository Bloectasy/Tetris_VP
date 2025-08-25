using System;
using System.Drawing;


namespace TetrisWinForms
{
    public enum TetrominoType { I, O, T, S, Z, J, L }


    public class Tetromino
    {
        public int[,] Shape { get; private set; }
        public TetrominoType Type { get; private set; }


        public Tetromino(int[,] shape, TetrominoType type)
        {
            Shape = (int[,])shape.Clone();
            Type = type;
        }


        public void RotateClockwise()
        {
            int h = Shape.GetLength(0);
            int w = Shape.GetLength(1);
            int[,] rotated = new int[w, h];


            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    rotated[x, h - y - 1] = Shape[y, x];


            Shape = rotated;
        }


        public void RotateCounterClockwise()
        {
            int h = Shape.GetLength(0);
            int w = Shape.GetLength(1);
            int[,] rotated = new int[w, h];


            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    rotated[w - x - 1, y] = Shape[y, x];


            Shape = rotated;
        }
    }
}