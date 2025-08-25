using System.Drawing;


namespace TetrisWinForms
{
    public static class TextureManager
    {
        public static Bitmap[] Textures { get; private set; }


        public static void LoadTextures()
        {
            Textures = new Bitmap[7];
            Textures[0] = new Bitmap("textures/block_I.png");
            Textures[1] = new Bitmap("textures/block_O.png");
            Textures[2] = new Bitmap("textures/block_T.png");
            Textures[3] = new Bitmap("textures/block_S.png");
            Textures[4] = new Bitmap("textures/block_Z.png");
            Textures[5] = new Bitmap("textures/block_J.png");
            Textures[6] = new Bitmap("textures/block_L.png");
        }
    }
}