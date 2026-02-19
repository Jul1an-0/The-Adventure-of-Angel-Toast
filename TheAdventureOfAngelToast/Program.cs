using Raylib_cs;
using System.Numerics;
using Toast;

namespace TheAdventureOfAngelToast
{
    class Program
    {
        public static int Points;

        static void Main()
        {
            int gameState = 0; //0 - Menu Główne, 1 - Gra, 2 - Game Over

            int monitor = Raylib.GetCurrentMonitor();
            int screenW = Raylib.GetMonitorWidth(monitor);
            int screenH = Raylib.GetMonitorHeight(monitor);

            Raylib.InitWindow(screenW, screenH, "The Adventure of Angel Toast");
            Raylib.ToggleFullscreen();

            Raylib.SetTargetFPS(60);

            Texture2D tloTex = Raylib.LoadTexture("kuchnia.jpg");
            Texture2D tostTex = Raylib.LoadTexture("AngelTost.png");
            Texture2D widelecTex = Raylib.LoadTexture("widelec.png");

            Raylib.SetTextureFilter(tostTex, TextureFilter.Point);
            Raylib.SetTextureFilter(widelecTex, TextureFilter.Point);

            PairOfForks.widelcePos.Add(new Vector2(1000, 300));

            float timer = 0.0f;

            while (!Raylib.WindowShouldClose())
            {
                bool ifFail = false;

                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.LightGray);

                if (gameState == 0)
                {
                    float skalaX = (float)Raylib.GetScreenWidth() / tloTex.Width;
                    float skalaY = (float)Raylib.GetScreenHeight() / tloTex.Height;
                    float finalnaSkala = Math.Max(skalaX, skalaY);

                    Raylib.DrawTextureEx(tloTex, new Vector2(0, 0), 0.0f, finalnaSkala, Color.White);

                    Raylib.DrawText("THE ADVENTURE OF ANGEL TOAST", 200, 300, 50, Color.White);
                }
                else if (gameState == 1 || gameState == 2)
                {
                    Raylib.DrawTextureEx(tostTex, AngelToast.Pos, 0.0f, 8.0f, Color.White);
                }

                if (gameState == 0 && Raylib.IsKeyPressed(KeyboardKey.Enter))
                {
                    gameState = 1;
                }

                if (gameState == 1)
                {
                    AngelToast.Gravity();
                    AngelToast.ToastJump();
                    AngelToast.GravityMove();

                    PairOfForks.MoveCutlery();

                    timer += Raylib.GetFrameTime();

                    if (timer >= 1.5f)
                    {
                        PairOfForks.widelcePos.Add(new Vector2(screenW + 2000, Raylib.GetRandomValue(300, 600)));
                        
                        timer = 0.0f;
                    }

                    if (ifFail)
                    {
                        PairOfForks.widelcePos.Clear();
                        AngelToast.Pos = new Vector2(100, 200);
                        AngelToast.FallsFalling = 0;
                    }

                    if (Points >= 50)
                    {
                        gameState = 3;
                    }
                }

                if (gameState == 1 || gameState == 2)
                {
                    Raylib.DrawTextureEx(tostTex, AngelToast.Pos, 0.0f, 8.0f, Color.White);
                }

                Rectangle toastRec = new Rectangle(AngelToast.Pos.X, AngelToast.Pos.Y, tostTex.Width * 8, tostTex.Height * 8);

                foreach (Vector2 pos in PairOfForks.widelcePos)
                {
                    Rectangle goraRec = new Rectangle(pos.X, pos.Y - 500, widelecTex.Width * 8, widelecTex.Height * 8);
                    Rectangle dolRec = new Rectangle(pos.X, pos.Y + 200, widelecTex.Width * 8, widelecTex.Height * 8);

                    if (Raylib.CheckCollisionRecs(toastRec, goraRec) || Raylib.CheckCollisionRecs(toastRec, dolRec))
                    {
                        ifFail = true;
                    }
                }

                if (AngelToast.Pos.Y > screenH + 1000 || AngelToast.Pos.Y < -75)
                {
                    ifFail = true;
                }

                if (gameState == 1 || gameState == 2)
                {
                    foreach (Vector2 pos in PairOfForks.widelcePos)
                    {

                        Rectangle source = new Rectangle(0, 0, widelecTex.Width, -widelecTex.Height);
                        Rectangle dest = new Rectangle(pos.X, pos.Y - 500, widelecTex.Width * 8, widelecTex.Height * 8);
                        Raylib.DrawTexturePro(widelecTex, source, dest, new Vector2(0, 0), 0.0f, Color.White);

                        Raylib.DrawTextureEx(widelecTex, new Vector2(pos.X, pos.Y + 200), 0.0f, 8.0f, Color.White);
                    }
                }
                

                if (gameState == 2)
                {
                    Raylib.ClearBackground(new Color(255, 0, 0, 150));
                    Raylib.DrawText("GAME OVER", 400, 300, 80, Color.White);
                    Raylib.DrawText("Nacisnij R, aby zagrac ponownie" +
                        "   (R jak Restart :D)", 450, 400, 20, Color.Yellow);
                }

                Raylib.DrawText($"PUNKTY: {Points}", 20, 20, 30, Color.White);

                Raylib.EndDrawing();


                if (ifFail)
                {
                    gameState = 2;

                    if (Raylib.IsKeyPressed(KeyboardKey.R))
                    {
                        gameState = 1;
                        Points = 0;
                        PairOfForks.widelcePos.Clear();
                        AngelToast.Pos = new Vector2(100, 200);
                        AngelToast.FallsFalling = 0;
                    }
                }

            }

            Raylib.UnloadTexture(tostTex);
            Raylib.UnloadTexture(widelecTex);
            Raylib.CloseWindow();
        }
    }
}