using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public class MovingSquare : Form
    {
        int squareSize = 50;
        int squareX;
        int squareY;

        public MovingSquare()
        {
            ClientSize = new Size(500, 500);
            squareX = (this.ClientSize.Width - squareSize) / 2;
            squareY = (this.ClientSize.Height - squareSize) / 2;
            KeyDown += new KeyEventHandler(OnKeyDown);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.FillRectangle(Brushes.Pink, squareX, squareY, squareSize, squareSize);
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (squareY > 0)
                    {
                        squareY -= 5;
                        squareSize -=5;
                    }
                    break;
                case Keys.Down:
                    if (squareY < this.ClientSize.Height - squareSize)
                    {
                        squareY += 5;
                        squareSize -=5;
                    }
                        break;
                case Keys.Left:
                    if (squareX > 0)
                    {
                        squareX -= 5;
                        squareSize +=5;
                    }
                        break;
                case Keys.Right:
                    if (squareX < this.ClientSize.Width - squareSize)
                    {
                        squareX += 5;
                        squareSize -=5;
                    }
                        break;
            }
            Invalidate(); 
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MovingSquare());
        }
    }
}
