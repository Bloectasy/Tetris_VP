using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace TetrisWinForms
{
    public class TetrisForm : Form
    {
        private GameManager game;
        private Timer gameTimer = new Timer();
        private Panel homePanel;
        private Button btnPlay, btnSettings, btnExit;

        private Dictionary<string, Keys> KeyBindings = new Dictionary<string, Keys>
        {
            {"Left", Keys.Left },
            {"Right", Keys.Right },
            {"Down", Keys.Down },
            {"Rotate", Keys.Up },
            {"HardDrop", Keys.Space },
            {"Hold", Keys.C },
            {"RotateCounter", Keys.Z },
        };

        public TetrisForm()
        {
            TextureManager.LoadTextures();
            game = new GameManager();

            gameTimer.Interval = 500;
            gameTimer.Tick += GameLoop;

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            InitializeMenu();

            this.ClientSize = new Size(700, 600);
            this.Text = "Tetris";
        }

        private void InitializeMenu()
        {
            homePanel = new Panel() { Dock = DockStyle.Fill, BackColor = Color.Black };

            btnPlay = new Button() { Text = "Play", Location = new Point(275, 150), Size = new Size(150, 50), BackColor = Color.LightGray };
            btnSettings = new Button() { Text = "Settings", Location = new Point(275, 220), Size = new Size(150, 50), BackColor = Color.LightGray };
            btnExit = new Button() { Text = "Exit", Location = new Point(275, 290), Size = new Size(150, 50), BackColor = Color.LightGray };

            Label lblTitle = new Label()
            {
                Text = "TETRIS",
                Font = new Font("Arial", 36, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100
            };

            homePanel.Controls.Add(lblTitle);
            homePanel.Controls.Add(btnPlay);
            homePanel.Controls.Add(btnSettings);
            homePanel.Controls.Add(btnExit);
            this.Controls.Add(homePanel);

            btnPlay.Click += (s, e) => { homePanel.Visible = false; this.DoubleBuffered = true; gameTimer.Start(); Invalidate(); };
            btnSettings.Click += (s, e) =>
            {
                using (var settingsForm = new SettingsForm(KeyBindings))
                {
                    if (settingsForm.ShowDialog() == DialogResult.OK)
                        KeyBindings = new Dictionary<string, Keys>(settingsForm.KeyBindings);
                }
            };
            btnExit.Click += (s, e) => { this.Close(); };
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (!game.Move(0, 1))
            {
                game.LockPiece();
                game.ClearLines();
                game.SpawnPiece();

                if (!game.IsValidPosition(game.CurrentPiece.Shape, game.CurrentPosition))
                {
                    gameTimer.Stop();
                    MessageBox.Show($"Game Over! Score: {game.Score}");
                    game = new GameManager();
                    homePanel.Visible = true;
                }
            }
            Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool handled = false;
            if (keyData == KeyBindings["Left"]) handled = game.Move(-1, 0);
            else if (keyData == KeyBindings["Right"]) handled = game.Move(1, 0);
            else if (keyData == KeyBindings["Down"]) handled = game.Move(0, 1);
            else if (keyData == KeyBindings["Rotate"]) handled = game.RotateCW();
            else if (keyData == KeyBindings["RotateCounter"]) handled = game.RotateCCW();
            else if (keyData == KeyBindings["HardDrop"]) { game.HardDrop(); handled = true; }
            else if (keyData == KeyBindings["Hold"]) { game.Hold(); handled = true; }

            if (handled) { Invalidate(); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (homePanel.Visible) return;

            Graphics g = e.Graphics;
            int cellSize = 30;

            int playfieldX = 120;
            int holdX = 10;
            int nextX = 500;

            // Draw locked grid
            for (int y = 0; y < 20; y++)
            {
                for (int x = 0; x < 10; x++)
                {
                    int blockType = game.Grid[y, x];
                    if (blockType != 0)
                        DrawBlock(g, blockType, playfieldX + x * cellSize, y * cellSize, cellSize);

                    g.DrawRectangle(Pens.Black, playfieldX + x * cellSize, y * cellSize, cellSize, cellSize);
                }
            }

            // Ghost
            DrawPiece(g, game.GhostPiece, game.GhostPosition, (int)game.CurrentPiece.Type, playfieldX, cellSize, isGhost: true);
            // Current
            DrawPiece(g, game.CurrentPiece, game.CurrentPosition, (int)game.CurrentPiece.Type, playfieldX, cellSize);

            // Hold
            if (game.HoldPiece != null)
                DrawPiece(g, game.HoldPiece, new Point(0, 1), (int)game.HoldPiece.Type, holdX, cellSize);

            // Next queue
            int nextY = 50;
            foreach (var next in game.GetNextPieces())
            {
                DrawPiece(g, next, new Point(0, nextY / cellSize), (int)next.Type, nextX, cellSize);
                nextY += 100;
            }

            g.DrawString("Hold", this.Font, Brushes.Black, holdX, 10);
            g.DrawString("Next", this.Font, Brushes.Black, nextX, 10);
            g.DrawString("Score: " + game.Score, this.Font, Brushes.Black, 450, 530);
        }

        private void DrawBlock(Graphics g, int blockType, int px, int py, int cellSize)
        {
            if (blockType <= 0 || blockType > TextureManager.Textures.Length) return;
            g.DrawImage(TextureManager.Textures[blockType - 1], px, py, cellSize, cellSize);
            g.DrawRectangle(Pens.Black, px, py, cellSize, cellSize);
        }

        private void DrawPiece(Graphics g, Tetromino piece, Point position, int tetrominoType, int offsetX, int cellSize, bool isGhost = false)
        {
            if (piece == null) return;

            Bitmap texture = isGhost ? TextureManager.Textures[tetrominoType].Clone(new Rectangle(0, 0, TextureManager.Textures[tetrominoType].Width, TextureManager.Textures[tetrominoType].Height), System.Drawing.Imaging.PixelFormat.Format32bppArgb) : TextureManager.Textures[tetrominoType];

            if (isGhost)
            {
                ColorMatrix cm = new ColorMatrix { Matrix33 = 0.3f };
                ImageAttributes ia = new ImageAttributes();
                ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                for (int y = 0; y < piece.Shape.GetLength(0); y++)
                {
                    for (int x = 0; x < piece.Shape.GetLength(1); x++)
                    {
                        if (piece.Shape[y, x] != 0)
                        {
                            int px = offsetX + (position.X + x) * cellSize;
                            int py = (position.Y + y) * cellSize;
                            g.DrawImage(texture, new Rectangle(px, py, cellSize, cellSize), 0, 0, texture.Width, texture.Height, GraphicsUnit.Pixel, ia);
                            g.DrawRectangle(Pens.Black, px, py, cellSize, cellSize);
                        }
                    }
                }
                return;
            }

            for (int y = 0; y < piece.Shape.GetLength(0); y++)
            {
                for (int x = 0; x < piece.Shape.GetLength(1); x++)
                {
                    if (piece.Shape[y, x] != 0)
                    {
                        int px = offsetX + (position.X + x) * cellSize;
                        int py = (position.Y + y) * cellSize;
                        DrawBlock(g, tetrominoType + 1, px, py, cellSize);
                    }
                }
            }
        }
    }
}