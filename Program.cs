using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleGame
{
    public class GameForm : Form
    {
        private const int CharacterSize = 50;
        private const int MoveDistance = 10;

        private Point characterPosition;

        public GameForm()
        {
            Text = "Simple Game";
            Width = 500;
            Height = 500;
            DoubleBuffered = true;

            characterPosition = new Point(ClientSize.Width / 2 - CharacterSize / 2, ClientSize.Height / 2 - CharacterSize / 2);

            KeyDown += GameForm_KeyDown;
            Resize += GameForm_Resize;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.Red, characterPosition.X, characterPosition.Y, CharacterSize, CharacterSize);
        }

        private void GameForm_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    characterPosition.X -= MoveDistance;
                    break;
                case Keys.Right:
                    characterPosition.X += MoveDistance;
                    break;
                case Keys.Up:
                    characterPosition.Y -= MoveDistance;
                    break;
                case Keys.Down:
                    characterPosition.Y += MoveDistance;
                    break;
            }

            KeepInsideWindow();
            Invalidate();
        }

        private void GameForm_Resize(object? sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                return;
            }

            KeepInsideWindow();
            Invalidate();
        }

        // Stops the character at the window's edges instead of letting it move out of sight.
        private void KeepInsideWindow()
        {
            int maxX = Math.Max(0, ClientSize.Width - CharacterSize);
            int maxY = Math.Max(0, ClientSize.Height - CharacterSize);

            characterPosition.X = Math.Clamp(characterPosition.X, 0, maxX);
            characterPosition.Y = Math.Clamp(characterPosition.Y, 0, maxY);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GameForm());
        }
    }
}
