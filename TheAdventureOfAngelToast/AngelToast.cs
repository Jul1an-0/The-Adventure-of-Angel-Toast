using Raylib_cs;
using System.Numerics;
using System.Runtime.CompilerServices;
using TheAdventureOfAngelToast;

namespace Toast;

internal class AngelToast
{
    public static Vector2 Pos = new Vector2(100, 200);
    public static float FallsFalling = 0;
    public static float GravityForce = 0.5f;

    public static void Gravity()
    {
        FallsFalling += GravityForce;
    }

    public static void GravityMove()
    {
        Pos.Y += FallsFalling;
    }

    public static void ToastJump()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Space))
        {
            FallsFalling = -8.5f;
        }
    }
}
