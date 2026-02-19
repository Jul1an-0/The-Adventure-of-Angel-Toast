using Raylib_cs;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Toast;
using TheAdventureOfAngelToast;

namespace TheAdventureOfAngelToast
{
    internal class PairOfForks
    {
        public float X;
        public float GapY;
        public float GapSize = 175f;

        public static List<Vector2> widelcePos = new List<Vector2>();

        public static void MakingCutlery()
        {
            int screenW = Raylib.GetScreenWidth();

            for (int i = 0; i < 3; i++)
            {
                Vector2 newPosition = new Vector2(screenW + 500 + (i * 600), 300);
                widelcePos.Add(newPosition);
            }
        }

        public static void MoveCutlery()
        {
            for (int i = 0; i < widelcePos.Count; i++)
            {
                float staraPozycjaX = widelcePos[i].X;

                widelcePos[i] = new Vector2(widelcePos[i].X - 5.0f, widelcePos[i].Y);

                if (staraPozycjaX >= 100 && widelcePos[i].X < 100)
                {
                    Program.Points++;
                }
            }

            widelcePos.RemoveAll(pos => pos.X < -200);
        }

        public PairOfForks(float startX)
        {
            X = startX;
            GapY = Raylib.GetRandomValue(1250, 1250);
        }

        public void Update()
        {
            X -= 3.252525252525252525252525f;
        }
    }
}
