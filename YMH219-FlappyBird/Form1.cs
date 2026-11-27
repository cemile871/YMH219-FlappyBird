
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YMH219_FlappyBird
{
    public class PipePair
    {
        public int X { get; set; }
        public int GapY { get; set; }
        public bool Scored { get; set; }

        public PipePair(int x, int gapY)
        {
            X = x;
            GapY = gapY;
        }
    }

    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer gameTimer =
     new System.Windows.Forms.Timer();
        private List<PipePair> pipes = new List<PipePair>();

        private int birdY = 200;
        private int birdVelocity = 0;
        private int gravity = 1;
        private int jumpPower = -11;
        private int score = 0;
        private int pipeSpeed = 5;

        private bool gameOver = false;
        private bool started = false;

        private const int BirdX = 120;
        private const int BirdSize = 30;
        private const int PipeWidth = 65;
        private const int PipeGap = 155;

        private Random random = new Random();

        private Button restartButton = new Button();

        public Form1()
        {
            InitializeComponent();

            Text = "Flappy Bird";
            ClientSize = new Size(800, 500);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            DoubleBuffered = true;
            KeyPreview = true;

            restartButton.Text = "Yeniden Başlat";
            restartButton.Size = new Size(130, 35);
            restartButton.Location = new Point(335, 410);
            restartButton.Visible = false;
            restartButton.Click += (s, e) => StartGame();

            Controls.Add(restartButton);

            gameTimer.Interval = 20;
            gameTimer.Tick += GameLoop;

            StartGame();
        }

        private void StartGame()
        {
            birdY = 200;
            birdVelocity = 0;
            score = 0;
            pipeSpeed = 5;
            gameOver = false;
            started = true;

            pipes.Clear();

            pipes.Add(new PipePair(650, 200));
            pipes.Add(new PipePair(950, 270));

            restartButton.Visible = false;
            gameTimer.Start();

            Focus();
            Invalidate();
        }

        private void GameLoop(object sender, EventArgs e)
        {
            if (gameOver) return;

            birdVelocity += gravity;
            birdY += birdVelocity;

            foreach (PipePair pipe in pipes)
            {
                pipe.X -= pipeSpeed;

                if (!pipe.Scored && pipe.X + PipeWidth < BirdX)
                {
                    score++;
                    pipe.Scored = true;
                }

                if (pipe.X + PipeWidth < 0)
                {
                    pipe.X = 850;
                    pipe.GapY = random.Next(140, 340);
                    pipe.Scored = false;
                }
            }

            CheckCollision();
            Invalidate();
        }

        private void CheckCollision()
        {
            Rectangle bird = new Rectangle(
                BirdX, birdY, BirdSize, BirdSize);

            if (birdY < 0 || birdY + BirdSize > 465)
            {
                EndGame();
                return;
            }

            foreach (PipePair pipe in pipes)
            {
                Rectangle topPipe = new Rectangle(
                    pipe.X, 0, PipeWidth, pipe.GapY - PipeGap / 2);

                Rectangle bottomPipe = new Rectangle(
                    pipe.X,
                    pipe.GapY + PipeGap / 2,
                    PipeWidth,
                    500 - (pipe.GapY + PipeGap / 2));

                if (bird.IntersectsWith(topPipe) ||
                    bird.IntersectsWith(bottomPipe))
                {
                    EndGame();
                    return;
                }
            }
        }

        private void EndGame()
        {
            gameOver = true;
            started = false;
            gameTimer.Stop();
            restartButton.Visible = true;
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Space && !gameOver)
            {
                birdVelocity = jumpPower;
            }

            if (e.KeyCode == Keys.Space && gameOver)
            {
                StartGame();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;

            g.Clear(Color.SkyBlue);

            using (SolidBrush birdBrush = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(birdBrush,
                    BirdX, birdY, BirdSize, BirdSize);
            }

            using (SolidBrush pipeBrush = new SolidBrush(Color.Green))
            {
                foreach (PipePair pipe in pipes)
                {
                    g.FillRectangle(pipeBrush,
                        pipe.X, 0, PipeWidth,
                        pipe.GapY - PipeGap / 2);

                    g.FillRectangle(pipeBrush,
                        pipe.X,
                        pipe.GapY + PipeGap / 2,
                        PipeWidth,
                        500 - (pipe.GapY + PipeGap / 2));
                }
            }

            using (Font font = new Font("Arial", 22, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.Black))
            {
                g.DrawString("Skor: " + score, font, brush, 20, 20);
            }

            if (gameOver)
            {
                using (Font font = new Font("Arial", 32, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.Red))
                {
                    g.DrawString("GAME OVER", font, brush, 265, 180);
                }
            }
            else if (!started)
            {
                using (Font font = new Font("Arial", 18))
                using (SolidBrush brush = new SolidBrush(Color.Black))
                {
                    g.DrawString("SPACE ile oyna", font, brush, 300, 100);
                }
            }
        }
    }
}