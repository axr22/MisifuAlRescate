using System;
using System.IO;
using UnityEngine;

namespace MisifuAlRescate.Tools
{
    /// <summary>
    /// Generador procedural de sprites, tilesets, fondos, paneles narrativos estilo Cuphead
    /// y clips de audio WAV con una paleta coherente para "Misifu al rescate".
    /// Funciona tanto en Editor (para guardar PNG/WAV en Assets/_Project/) como en Runtime (fallback).
    /// </summary>
    public static class ProceduralAssetBuilder
    {
        // Paleta coherente del universo "Misifu al rescate"
        public static readonly Color OutlineDark = new Color(0.10f, 0.09f, 0.13f, 1f);
        public static readonly Color MisifuFur = new Color(0.95f, 0.62f, 0.24f, 1f);
        public static readonly Color MisifuFurLight = new Color(1.00f, 0.84f, 0.56f, 1f);
        public static readonly Color MisifuFurDark = new Color(0.75f, 0.42f, 0.14f, 1f);
        public static readonly Color DaytonaRoseGold = new Color(0.92f, 0.64f, 0.54f, 1f);
        public static readonly Color DaytonaHighlight = new Color(1.00f, 0.86f, 0.78f, 1f);
        public static readonly Color MadridWhite = new Color(0.96f, 0.97f, 1.00f, 1f);
        public static readonly Color MadridGold = new Color(0.94f, 0.78f, 0.26f, 1f);
        public static readonly Color MadridNavy = new Color(0.14f, 0.20f, 0.46f, 1f);
        public static readonly Color SaberCyanCore = new Color(0.85f, 0.98f, 1.00f, 1f);
        public static readonly Color SaberCyanGlow = new Color(0.12f, 0.76f, 1.00f, 1f);
        public static readonly Color SaberRedCore = new Color(1.00f, 0.85f, 0.85f, 1f);
        public static readonly Color SaberRedGlow = new Color(0.96f, 0.14f, 0.18f, 1f);
        public static readonly Color RayGunRed = new Color(0.82f, 0.14f, 0.16f, 1f);
        public static readonly Color RayGunSilver = new Color(0.76f, 0.80f, 0.84f, 1f);
        public static readonly Color RayGunGreen = new Color(0.24f, 1.00f, 0.36f, 1f);
        public static readonly Color BarcaBlue = new Color(0.08f, 0.24f, 0.64f, 1f);
        public static readonly Color BarcaGarnet = new Color(0.64f, 0.10f, 0.24f, 1f);
        public static readonly Color AtrTeal = new Color(0.10f, 0.58f, 0.56f, 1f);
        public static readonly Color AtrAmber = new Color(0.95f, 0.72f, 0.16f, 1f);

        #region Texture Drawing Primitives

        private static Texture2D CreateBlankTexture(int width, int height, FilterMode filter = FilterMode.Point)
        {
            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = filter;
            tex.wrapMode = TextureWrapMode.Clamp;
            Color[] clear = new Color[width * height];
            for (int i = 0; i < clear.Length; i++) clear[i] = Color.clear;
            tex.SetPixels(clear);
            return tex;
        }

        private static void SetPixelSafe(Texture2D tex, int x, int y, Color col)
        {
            if (x < 0 || x >= tex.width || y < 0 || y >= tex.height) return;
            if (col.a < 0.999f)
            {
                Color dst = tex.GetPixel(x, y);
                float outA = col.a + dst.a * (1f - col.a);
                if (outA <= 0.0001f) return;
                Color blended = (col * col.a + dst * dst.a * (1f - col.a)) / outA;
                blended.a = outA;
                tex.SetPixel(x, y, blended);
            }
            else
            {
                tex.SetPixel(x, y, col);
            }
        }

        private static void DrawRect(Texture2D tex, int x, int y, int w, int h, Color col)
        {
            for (int px = x; px < x + w; px++)
                for (int py = y; py < y + h; py++)
                    SetPixelSafe(tex, px, py, col);
        }

        private static void DrawRectOutline(Texture2D tex, int x, int y, int w, int h, Color fill, Color outline)
        {
            DrawRect(tex, x, y, w, h, outline);
            if (w > 2 && h > 2)
                DrawRect(tex, x + 1, y + 1, w - 2, h - 2, fill);
        }

        private static void DrawCircle(Texture2D tex, int cx, int cy, int r, Color col)
        {
            int r2 = r * r;
            for (int dx = -r; dx <= r; dx++)
            {
                for (int dy = -r; dy <= r; dy++)
                {
                    if (dx * dx + dy * dy <= r2)
                        SetPixelSafe(tex, cx + dx, cy + dy, col);
                }
            }
        }

        private static void DrawEllipse(Texture2D tex, int cx, int cy, int rx, int ry, Color col)
        {
            if (rx <= 0 || ry <= 0) return;
            for (int dx = -rx; dx <= rx; dx++)
            {
                for (int dy = -ry; dy <= ry; dy++)
                {
                    float nx = (float)dx / rx;
                    float ny = (float)dy / ry;
                    if (nx * nx + ny * ny <= 1f)
                        SetPixelSafe(tex, cx + dx, cy + dy, col);
                }
            }
        }

        private static void DrawLine(Texture2D tex, int x0, int y0, int x1, int y1, Color col, int thickness = 1)
        {
            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                if (thickness <= 1)
                    SetPixelSafe(tex, x0, y0, col);
                else
                    DrawCircle(tex, x0, y0, thickness / 2, col);

                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }

        private static void DrawTriangle(Texture2D tex, Vector2Int a, Vector2Int b, Vector2Int c, Color col)
        {
            int minX = Mathf.Min(a.x, Mathf.Min(b.x, c.x));
            int maxX = Mathf.Max(a.x, Mathf.Max(b.x, c.x));
            int minY = Mathf.Min(a.y, Mathf.Min(b.y, c.y));
            int maxY = Mathf.Max(a.y, Mathf.Max(b.y, c.y));

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (PointInTriangle(x, y, a, b, c))
                        SetPixelSafe(tex, x, y, col);
                }
            }
        }

        private static bool PointInTriangle(int px, int py, Vector2Int a, Vector2Int b, Vector2Int c)
        {
            float d1 = Sign(px, py, a.x, a.y, b.x, b.y);
            float d2 = Sign(px, py, b.x, b.y, c.x, c.y);
            float d3 = Sign(px, py, c.x, c.y, a.x, a.y);
            bool hasNeg = (d1 < 0) || (d2 < 0) || (d3 < 0);
            bool hasPos = (d1 > 0) || (d2 > 0) || (d3 > 0);
            return !(hasNeg && hasPos);
        }

        private static float Sign(int x1, int y1, int x2, int y2, int x3, int y3)
        {
            return (x1 - x3) * (y2 - y3) - (x2 - x3) * (y1 - y3);
        }

        private static void ApplyOutline(Texture2D tex, Color outlineColor)
        {
            int w = tex.width;
            int h = tex.height;
            Color[] src = tex.GetPixels();
            Color[] dst = new Color[src.Length];
            Array.Copy(src, dst, src.Length);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (src[y * w + x].a > 0.1f) continue;

                    bool touchesOpaque = false;
                    for (int ox = -1; ox <= 1 && !touchesOpaque; ox++)
                    {
                        for (int oy = -1; oy <= 1 && !touchesOpaque; oy++)
                        {
                            if (ox == 0 && oy == 0) continue;
                            int nx = x + ox;
                            int ny = y + oy;
                            if (nx >= 0 && nx < w && ny >= 0 && ny < h)
                            {
                                if (src[ny * w + nx].a > 0.5f)
                                    touchesOpaque = true;
                            }
                        }
                    }

                    if (touchesOpaque)
                        dst[y * w + x] = outlineColor;
                }
            }

            tex.SetPixels(dst);
        }

        private static void FillVerticalGradient(Texture2D tex, Color bottom, Color top)
        {
            for (int y = 0; y < tex.height; y++)
            {
                float t = (float)y / Mathf.Max(1, tex.height - 1);
                Color c = Color.Lerp(bottom, top, t);
                for (int x = 0; x < tex.width; x++)
                    tex.SetPixel(x, y, c);
            }
        }

        #endregion

        #region Player Sprites

        public static Texture2D CreateMisifuTexture(bool wearingRealMadrid)
        {
            Texture2D tex = CreateBlankTexture(64, 64);

            // Cola ágil curva estilo Rayman/cartoon
            DrawLine(tex, 18, 22, 10, 32, MisifuFurDark, 4);
            DrawLine(tex, 10, 32, 13, 42, MisifuFur, 4);
            DrawCircle(tex, 13, 43, 3, MisifuFurLight);

            // Piernas y tenis urbanos
            DrawRect(tex, 23, 6, 6, 12, MisifuFurDark);
            DrawRect(tex, 35, 6, 6, 12, MisifuFur);
            DrawRect(tex, 21, 3, 9, 5, new Color(0.18f, 0.22f, 0.30f));
            DrawRect(tex, 34, 3, 10, 5, new Color(0.18f, 0.22f, 0.30f));
            DrawRect(tex, 21, 3, 9, 2, MadridWhite);
            DrawRect(tex, 34, 3, 10, 2, MadridWhite);

            // Torso (pelaje base o camisa del Real Madrid)
            if (wearingRealMadrid)
            {
                DrawEllipse(tex, 32, 26, 12, 12, MadridWhite);
                // Franjas doradas en hombros y escudo
                DrawRect(tex, 22, 33, 20, 3, MadridGold);
                DrawRect(tex, 24, 16, 16, 2, MadridNavy);
                DrawRect(tex, 35, 27, 4, 5, MadridGold); // Escudo
                DrawRect(tex, 25, 23, 10, 2, MadridNavy); // Patrocinador estilizado
            }
            else
            {
                DrawEllipse(tex, 32, 26, 11, 12, MisifuFur);
                DrawEllipse(tex, 33, 25, 6, 8, MisifuFurLight);
            }

            // Brazos
            DrawLine(tex, 22, 30, 17, 21, MisifuFur, 4);
            DrawLine(tex, 42, 30, 48, 23, MisifuFur, 4);

            // Reloj Daytona Rose Gold visible en la muñeca derecha
            DrawRect(tex, 45, 21, 6, 5, DaytonaRoseGold);
            DrawRect(tex, 47, 22, 3, 3, DaytonaHighlight);
            SetPixelSafe(tex, 48, 23, OutlineDark);

            // Cabeza expresiva de Misifu
            DrawEllipse(tex, 32, 44, 13, 11, MisifuFur);
            DrawEllipse(tex, 33, 41, 8, 5, MisifuFurLight); // Hocico

            // Orejas puntiagudas
            DrawTriangle(tex, new Vector2Int(20, 50), new Vector2Int(24, 61), new Vector2Int(29, 53), MisifuFur);
            DrawTriangle(tex, new Vector2Int(22, 52), new Vector2Int(24, 58), new Vector2Int(27, 53), new Color(0.95f, 0.65f, 0.70f));
            DrawTriangle(tex, new Vector2Int(35, 53), new Vector2Int(40, 61), new Vector2Int(44, 50), MisifuFur);
            DrawTriangle(tex, new Vector2Int(37, 53), new Vector2Int(40, 58), new Vector2Int(42, 52), new Color(0.95f, 0.65f, 0.70f));

            // Rayas atigradas en la frente
            DrawRect(tex, 31, 51, 2, 4, MisifuFurDark);
            DrawRect(tex, 28, 50, 2, 3, MisifuFurDark);
            DrawRect(tex, 34, 50, 2, 3, MisifuFurDark);

            // Ojos determinados estilo Rayman
            DrawEllipse(tex, 29, 45, 3, 4, Color.white);
            DrawEllipse(tex, 38, 45, 3, 4, Color.white);
            DrawRect(tex, 30, 44, 2, 3, new Color(0.10f, 0.55f, 0.35f));
            DrawRect(tex, 39, 44, 2, 3, new Color(0.10f, 0.55f, 0.35f));
            SetPixelSafe(tex, 31, 46, Color.white);
            SetPixelSafe(tex, 40, 46, Color.white);

            // Nariz y sonrisa confiada
            DrawRect(tex, 33, 41, 3, 2, new Color(0.90f, 0.42f, 0.46f));
            DrawLine(tex, 31, 39, 36, 39, OutlineDark, 1);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateDaytonaWatchTexture()
        {
            Texture2D tex = CreateBlankTexture(32, 32);
            // Correa rose gold
            DrawRect(tex, 12, 3, 8, 26, DaytonaRoseGold);
            DrawRect(tex, 14, 3, 4, 26, DaytonaHighlight);
            // Caja del reloj
            DrawCircle(tex, 16, 16, 8, DaytonaRoseGold);
            DrawCircle(tex, 16, 16, 6, new Color(0.22f, 0.14f, 0.14f));
            // Subesferas cronógrafo Daytona
            DrawCircle(tex, 13, 16, 2, DaytonaRoseGold);
            DrawCircle(tex, 19, 16, 2, DaytonaRoseGold);
            DrawCircle(tex, 16, 13, 2, DaytonaRoseGold);
            // Manecillas y brillo
            DrawLine(tex, 16, 16, 16, 20, DaytonaHighlight);
            DrawLine(tex, 16, 16, 19, 17, DaytonaHighlight);
            DrawRect(tex, 24, 15, 2, 2, DaytonaRoseGold);
            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateLightsaberTexture(bool isRed)
        {
            Texture2D tex = CreateBlankTexture(64, 16);
            Color glow = isRed ? SaberRedGlow : SaberCyanGlow;
            Color core = isRed ? SaberRedCore : SaberCyanCore;

            // Empuñadura metálica
            DrawRect(tex, 2, 5, 14, 6, new Color(0.32f, 0.35f, 0.40f));
            DrawRect(tex, 4, 6, 3, 4, OutlineDark);
            DrawRect(tex, 9, 6, 3, 4, OutlineDark);
            DrawRect(tex, 14, 4, 4, 8, new Color(0.75f, 0.78f, 0.84f));

            // Halo exterior de plasma
            DrawRect(tex, 18, 3, 43, 10, new Color(glow.r, glow.g, glow.b, 0.45f));
            DrawRect(tex, 18, 5, 42, 6, glow);
            // Núcleo brillante
            DrawRect(tex, 18, 7, 40, 2, core);
            DrawCircle(tex, 59, 8, 2, core);

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateRayGunTexture()
        {
            Texture2D tex = CreateBlankTexture(48, 32);
            // Empuñadura retro futurista
            DrawLine(tex, 10, 6, 14, 16, new Color(0.24f, 0.24f, 0.28f), 5);
            // Cuerpo rojo metálico estilo CoD Zombies
            DrawEllipse(tex, 22, 18, 12, 6, RayGunRed);
            DrawRect(tex, 12, 15, 16, 7, RayGunRed);
            DrawRect(tex, 14, 20, 12, 2, new Color(1f, 0.50f, 0.45f)); // Brillo superior
            // Recámara trasera y aletas plateadas
            DrawCircle(tex, 12, 18, 5, RayGunSilver);
            DrawRect(tex, 28, 16, 12, 4, RayGunSilver);
            // Aros verdes brillantes en el cañón
            DrawRect(tex, 30, 14, 2, 8, RayGunGreen);
            DrawRect(tex, 35, 15, 2, 6, RayGunGreen);
            DrawCircle(tex, 42, 18, 3, RayGunGreen);
            // Mira superior
            DrawRect(tex, 18, 23, 6, 3, RayGunSilver);
            DrawRect(tex, 20, 24, 2, 2, RayGunGreen);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateTroncoDashTexture()
        {
            Texture2D tex = CreateBlankTexture(48, 32);
            Color bark = new Color(0.45f, 0.27f, 0.14f);
            Color barkDark = new Color(0.30f, 0.17f, 0.08f);
            Color woodCut = new Color(0.86f, 0.72f, 0.50f);
            Color woodRing = new Color(0.68f, 0.50f, 0.30f);

            // Tronco cilíndrico estilo sustitución Naruto
            DrawRect(tex, 8, 9, 28, 14, bark);
            DrawEllipse(tex, 8, 16, 4, 7, bark);
            // Vetas de corteza
            DrawLine(tex, 12, 12, 32, 12, barkDark, 1);
            DrawLine(tex, 14, 17, 30, 18, barkDark, 1);
            DrawLine(tex, 11, 20, 26, 20, barkDark, 1);
            // Corte transversal claro
            DrawEllipse(tex, 36, 16, 5, 7, woodCut);
            DrawEllipse(tex, 36, 16, 3, 4, woodRing);
            DrawEllipse(tex, 36, 16, 1, 2, woodCut);
            // Hojita verde caricaturesca
            DrawEllipse(tex, 22, 25, 4, 2, new Color(0.28f, 0.72f, 0.26f));

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateRayGunBulletTexture()
        {
            // Rayo de energía verde con núcleo brillante y estela
            Texture2D tex = CreateBlankTexture(24, 16, FilterMode.Bilinear);
            DrawEllipse(tex, 10, 8, 9, 5, new Color(RayGunGreen.r, RayGunGreen.g, RayGunGreen.b, 0.35f));
            DrawEllipse(tex, 13, 8, 7, 4, RayGunGreen);
            DrawEllipse(tex, 15, 8, 4, 2, new Color(0.85f, 1f, 0.85f));
            tex.Apply();
            return tex;
        }

        #endregion

        #region Enemy Sprites

        public static Texture2D CreateGatoAtrTexture()
        {
            Texture2D tex = CreateBlankTexture(64, 64);
            Color fur = new Color(0.48f, 0.50f, 0.56f);
            Color furLight = new Color(0.72f, 0.74f, 0.80f);

            // Cola
            DrawLine(tex, 46, 22, 54, 34, fur, 4);
            // Piernas
            DrawRect(tex, 24, 5, 6, 12, fur);
            DrawRect(tex, 35, 5, 6, 12, fur);
            DrawRect(tex, 23, 3, 8, 4, OutlineDark);
            DrawRect(tex, 34, 3, 8, 4, OutlineDark);
            // Camisa ATR (verde petróleo + franja ámbar)
            DrawEllipse(tex, 32, 26, 12, 12, AtrTeal);
            DrawRect(tex, 22, 24, 20, 5, AtrAmber);
            // Cabeza de gato callejero
            DrawEllipse(tex, 32, 44, 12, 10, fur);
            DrawEllipse(tex, 32, 41, 7, 4, furLight);
            DrawTriangle(tex, new Vector2Int(21, 50), new Vector2Int(24, 59), new Vector2Int(29, 52), fur);
            DrawTriangle(tex, new Vector2Int(35, 52), new Vector2Int(40, 59), new Vector2Int(43, 50), fur);
            // Ojos amarillos enojados
            DrawRect(tex, 25, 44, 5, 3, AtrAmber);
            DrawRect(tex, 34, 44, 5, 3, AtrAmber);
            DrawLine(tex, 24, 48, 30, 46, OutlineDark, 2);
            DrawLine(tex, 40, 48, 34, 46, OutlineDark, 2);
            // Brazos listos para arañar
            DrawLine(tex, 22, 29, 14, 24, fur, 4);
            DrawLine(tex, 42, 29, 49, 25, fur, 4);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateCholoTexture()
        {
            Texture2D tex = CreateBlankTexture(64, 64);
            Color skin = new Color(0.84f, 0.64f, 0.48f);
            Color flannel = new Color(0.24f, 0.30f, 0.44f);
            Color bandana = new Color(0.78f, 0.14f, 0.18f);
            Color khaki = new Color(0.74f, 0.66f, 0.50f);

            // Pantalón holgado caqui y tenis
            DrawRect(tex, 22, 5, 9, 15, khaki);
            DrawRect(tex, 33, 5, 9, 15, khaki);
            DrawRect(tex, 20, 3, 10, 4, Color.white);
            DrawRect(tex, 33, 3, 10, 4, Color.white);
            // Camisa de cuadros holgada abierta sobre playera blanca
            DrawRect(tex, 20, 19, 24, 18, flannel);
            DrawRect(tex, 28, 19, 8, 18, Color.white);
            // Cuadrícula sutil en camisa
            DrawLine(tex, 24, 19, 24, 37, OutlineDark);
            DrawLine(tex, 40, 19, 40, 37, OutlineDark);
            DrawLine(tex, 20, 26, 44, 26, OutlineDark);
            DrawLine(tex, 20, 32, 44, 32, OutlineDark);
            // Brazos
            DrawLine(tex, 20, 34, 13, 25, skin, 4);
            DrawLine(tex, 44, 34, 51, 30, skin, 4);
            // Cabeza + paliacate/bandana + lentes oscuros
            DrawEllipse(tex, 32, 46, 10, 10, skin);
            DrawRect(tex, 22, 50, 20, 5, bandana);
            DrawLine(tex, 42, 52, 48, 48, bandana, 3); // Nudo trasero
            // Lentes oscuros
            DrawRect(tex, 24, 45, 7, 4, OutlineDark);
            DrawRect(tex, 33, 45, 7, 4, OutlineDark);
            DrawLine(tex, 23, 47, 41, 47, OutlineDark, 1);
            // Bigote / barba candado
            DrawRect(tex, 29, 40, 6, 2, OutlineDark);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreatePiedraTexture()
        {
            Texture2D tex = CreateBlankTexture(24, 24);
            Color rock = new Color(0.55f, 0.54f, 0.52f);
            Color rockLight = new Color(0.72f, 0.70f, 0.66f);
            Color rockDark = new Color(0.36f, 0.35f, 0.34f);

            DrawEllipse(tex, 12, 12, 8, 7, rock);
            DrawEllipse(tex, 10, 14, 4, 3, rockLight);
            DrawEllipse(tex, 15, 9, 4, 3, rockDark);
            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreatePerroManoplaTexture()
        {
            Texture2D tex = CreateBlankTexture(80, 80);
            Color fur = new Color(0.42f, 0.28f, 0.20f);
            Color furChest = new Color(0.62f, 0.46f, 0.34f);
            Color vest = new Color(0.18f, 0.18f, 0.22f);
            Color brass = new Color(0.92f, 0.74f, 0.24f);

            // Piernas robustas
            DrawRect(tex, 24, 4, 12, 16, fur);
            DrawRect(tex, 44, 4, 12, 16, fur);
            DrawRect(tex, 22, 2, 14, 5, OutlineDark);
            DrawRect(tex, 44, 2, 14, 5, OutlineDark);

            // Torso corpulento con chaleco oscuro
            DrawEllipse(tex, 40, 34, 20, 18, vest);
            DrawEllipse(tex, 40, 32, 11, 12, furChest);

            // Brazos enormes con MANOPLAS metálicas doradas
            DrawLine(tex, 22, 42, 10, 26, fur, 9);
            DrawLine(tex, 58, 42, 70, 26, fur, 9);
            // Manopla izquierda y derecha
            DrawRect(tex, 4, 20, 12, 8, brass);
            DrawRect(tex, 64, 20, 12, 8, brass);
            DrawRect(tex, 6, 22, 8, 2, Color.white);
            DrawRect(tex, 66, 22, 8, 2, Color.white);

            // Cabeza bulldog / pitbull intimidante
            DrawEllipse(tex, 40, 58, 15, 13, fur);
            DrawEllipse(tex, 40, 52, 12, 6, furChest); // Mandíbula ancha
            DrawTriangle(tex, new Vector2Int(26, 66), new Vector2Int(28, 75), new Vector2Int(34, 68), fur);
            DrawTriangle(tex, new Vector2Int(46, 68), new Vector2Int(52, 75), new Vector2Int(54, 66), fur);
            // Colmillos
            DrawTriangle(tex, new Vector2Int(33, 50), new Vector2Int(35, 55), new Vector2Int(37, 50), Color.white);
            DrawTriangle(tex, new Vector2Int(43, 50), new Vector2Int(45, 55), new Vector2Int(47, 50), Color.white);
            // Ojos rojos furiosos
            DrawRect(tex, 32, 60, 5, 3, SaberRedGlow);
            DrawRect(tex, 43, 60, 5, 3, SaberRedGlow);
            DrawLine(tex, 30, 64, 38, 61, OutlineDark, 2);
            DrawLine(tex, 50, 64, 42, 61, OutlineDark, 2);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateGatoTuercaBossTexture()
        {
            Texture2D tex = CreateBlankTexture(80, 80);
            Color fur = new Color(0.24f, 0.25f, 0.30f);
            Color furLight = new Color(0.46f, 0.48f, 0.55f);

            // Cola erguida arrogante
            DrawLine(tex, 56, 26, 68, 42, fur, 5);
            DrawLine(tex, 68, 42, 64, 54, fur, 4);

            // Piernas y tachones
            DrawRect(tex, 28, 5, 8, 15, BarcaBlue);
            DrawRect(tex, 44, 5, 8, 15, BarcaBlue);
            DrawRect(tex, 26, 2, 11, 5, OutlineDark);
            DrawRect(tex, 43, 2, 11, 5, OutlineDark);

            // Camisa del Barcelona (franjas azulgrana + acento dorado)
            DrawEllipse(tex, 40, 34, 16, 16, BarcaBlue);
            DrawRect(tex, 28, 20, 5, 28, BarcaGarnet);
            DrawRect(tex, 38, 20, 5, 28, BarcaGarnet);
            DrawRect(tex, 48, 20, 5, 28, BarcaGarnet);
            DrawRect(tex, 44, 36, 5, 5, MadridGold); // Escudo

            // Brazos
            DrawLine(tex, 25, 38, 14, 30, fur, 5);
            DrawLine(tex, 55, 38, 66, 30, fur, 5);

            // Cabeza del Gato Tuerca (cicatriz + tuerca en collar/corona)
            DrawEllipse(tex, 40, 57, 15, 13, fur);
            DrawEllipse(tex, 40, 53, 9, 5, furLight);
            DrawTriangle(tex, new Vector2Int(26, 65), new Vector2Int(29, 77), new Vector2Int(36, 68), fur);
            DrawTriangle(tex, new Vector2Int(44, 68), new Vector2Int(51, 77), new Vector2Int(54, 65), fur);

            // Pequeña tuerca dorada como corona de "Rey de Tepic"
            DrawRect(tex, 35, 69, 10, 6, MadridGold);
            DrawCircle(tex, 40, 72, 2, OutlineDark);

            // Ojos rojos malignos y sonrisa traidora
            DrawRect(tex, 32, 58, 6, 4, SaberRedGlow);
            DrawRect(tex, 42, 58, 6, 4, SaberRedGlow);
            DrawLine(tex, 31, 63, 39, 60, OutlineDark, 2);
            DrawLine(tex, 49, 63, 41, 60, OutlineDark, 2);
            DrawLine(tex, 35, 51, 45, 52, Color.white, 2);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        #endregion

        #region Props & Collectibles

        public static Texture2D CreateHeartTexture()
        {
            Texture2D tex = CreateBlankTexture(32, 32);
            Color heartRed = new Color(0.95f, 0.16f, 0.26f);
            Color heartShine = new Color(1.00f, 0.64f, 0.70f);
            DrawCircle(tex, 11, 20, 6, heartRed);
            DrawCircle(tex, 21, 20, 6, heartRed);
            DrawTriangle(tex, new Vector2Int(5, 18), new Vector2Int(27, 18), new Vector2Int(16, 5), heartRed);
            DrawCircle(tex, 10, 22, 2, heartShine);
            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateCollectibleTexture()
        {
            Texture2D tex = CreateBlankTexture(32, 32);
            // Moneda/emblema dorado brillante con huella de gato
            DrawCircle(tex, 16, 16, 11, MadridGold);
            DrawCircle(tex, 16, 16, 8, new Color(1.00f, 0.90f, 0.45f));
            DrawCircle(tex, 16, 14, 3, new Color(0.75f, 0.50f, 0.10f));
            DrawCircle(tex, 12, 19, 2, new Color(0.75f, 0.50f, 0.10f));
            DrawCircle(tex, 16, 21, 2, new Color(0.75f, 0.50f, 0.10f));
            DrawCircle(tex, 20, 19, 2, new Color(0.75f, 0.50f, 0.10f));
            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateAlexanderTexture()
        {
            Texture2D tex = CreateBlankTexture(64, 64);
            Color skin = new Color(0.92f, 0.74f, 0.58f);
            Color hoodie = new Color(0.18f, 0.48f, 0.86f);
            Color hair = new Color(0.16f, 0.12f, 0.10f);

            // Piernas
            DrawRect(tex, 24, 5, 7, 15, new Color(0.18f, 0.22f, 0.30f));
            DrawRect(tex, 33, 5, 7, 15, new Color(0.18f, 0.22f, 0.30f));
            // Sudadera azul
            DrawRect(tex, 21, 19, 22, 19, hoodie);
            DrawRect(tex, 27, 22, 10, 6, new Color(0.12f, 0.36f, 0.70f));
            // Brazos saludando a Misifu
            DrawLine(tex, 21, 34, 14, 42, hoodie, 4);
            DrawLine(tex, 43, 34, 50, 42, hoodie, 4);
            // Cabeza + pelo
            DrawEllipse(tex, 32, 47, 10, 10, skin);
            DrawEllipse(tex, 32, 54, 11, 5, hair);
            DrawRect(tex, 28, 46, 2, 3, OutlineDark);
            DrawRect(tex, 35, 46, 2, 3, OutlineDark);
            DrawLine(tex, 29, 42, 35, 42, OutlineDark);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateCheckpointFlagTexture()
        {
            // Checkpoint temático de Misifu: sobre morado de Whiskas / croquetas + tazón azul de agua
            Texture2D tex = CreateBlankTexture(64, 56);
            Color whiskasPurple = new Color(0.56f, 0.14f, 0.68f);
            Color whiskasLight = new Color(0.76f, 0.34f, 0.86f);
            Color kibbleBrown = new Color(0.54f, 0.32f, 0.14f);
            Color bowlBlue = new Color(0.18f, 0.52f, 0.88f);
            Color waterCyan = new Color(0.45f, 0.90f, 1.00f);

            // Sobre morado de Whiskas (lado izquierdo, parado sobre el suelo)
            DrawRect(tex, 6, 4, 28, 44, whiskasPurple);
            DrawRect(tex, 6, 42, 28, 6, whiskasLight); // Sello superior del sobre
            DrawRect(tex, 8, 22, 24, 14, Color.white); // Etiqueta blanca frontal
            // Silueta de cabeza de gato + pescadito/croquetas en la etiqueta
            DrawEllipse(tex, 20, 29, 6, 4, whiskasPurple);
            DrawTriangle(tex, new Vector2Int(15, 32), new Vector2Int(16, 36), new Vector2Int(19, 32), whiskasPurple);
            DrawTriangle(tex, new Vector2Int(21, 32), new Vector2Int(24, 36), new Vector2Int(25, 32), whiskasPurple);
            // Franja dorada inferior del sobre
            DrawRect(tex, 8, 10, 24, 5, MadridGold);
            // Croquetitas caídas frente al sobre
            DrawCircle(tex, 12, 6, 2, kibbleBrown);
            DrawCircle(tex, 20, 6, 2, kibbleBrown);
            DrawCircle(tex, 28, 6, 2, kibbleBrown);

            // Tazón de agua fresca (lado derecho)
            DrawRect(tex, 36, 4, 24, 12, bowlBlue);
            DrawEllipse(tex, 48, 16, 12, 4, waterCyan);
            DrawEllipse(tex, 46, 17, 5, 2, Color.white); // Brillo del agua
            // Pequeña gota de agua brillante encima
            DrawCircle(tex, 48, 26, 3, waterCyan);
            DrawTriangle(tex, new Vector2Int(45, 27), new Vector2Int(48, 34), new Vector2Int(51, 27), waterCyan);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateBusStopShelterTexture()
        {
            // Parada de camión urbano (techo metálico, postes, banca y letrero "PARADA")
            Texture2D tex = CreateBlankTexture(96, 80);
            Color metal = new Color(0.26f, 0.30f, 0.38f);
            Color roof = new Color(0.16f, 0.44f, 0.74f);
            Color bench = new Color(0.62f, 0.38f, 0.18f);

            // Postes verticales y techo inclinado
            DrawRect(tex, 10, 4, 5, 62, metal);
            DrawRect(tex, 64, 4, 5, 62, metal);
            DrawRect(tex, 6, 64, 68, 8, roof);
            DrawRect(tex, 6, 62, 68, 3, MadridGold);
            // Panel trasero translúcido
            DrawRect(tex, 15, 16, 49, 46, new Color(0.70f, 0.85f, 0.96f, 0.35f));
            // Banca de espera
            DrawRect(tex, 18, 16, 42, 6, bench);
            DrawRect(tex, 20, 4, 4, 12, metal);
            DrawRect(tex, 54, 4, 4, 12, metal);
            // Poste independiente de señal de parada (derecha)
            DrawRect(tex, 82, 4, 4, 64, new Color(0.75f, 0.78f, 0.84f));
            DrawRectOutline(tex, 74, 54, 20, 20, roof, Color.white);
            DrawRect(tex, 79, 60, 10, 8, MadridGold); // Ícono de bus en la señal

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateUrbanBusTexture()
        {
            // Camión urbano estilo Tepic/México esperando en la parada (puerta abierta + faros)
            Texture2D tex = CreateBlankTexture(192, 96);
            Color bodyMain = new Color(0.94f, 0.95f, 0.97f);
            Color stripeBlue = new Color(0.12f, 0.46f, 0.84f);
            Color stripeGold = new Color(0.95f, 0.72f, 0.16f);
            Color windowGlass = new Color(0.24f, 0.46f, 0.64f);
            Color windowGlow = new Color(0.85f, 0.95f, 1.00f, 0.65f);
            Color tire = new Color(0.14f, 0.14f, 0.16f);
            Color rim = new Color(0.72f, 0.76f, 0.82f);

            // Carrocería principal
            DrawRect(tex, 10, 20, 170, 62, bodyMain);
            DrawRect(tex, 14, 82, 160, 6, stripeBlue); // Techo azul
            // Franjas laterales urbanas
            DrawRect(tex, 10, 32, 170, 12, stripeBlue);
            DrawRect(tex, 10, 44, 170, 5, stripeGold);
            // Defensa metálica
            DrawRect(tex, 6, 18, 178, 6, new Color(0.32f, 0.34f, 0.40f));

            // Ventanas de pasajeros
            for (int i = 0; i < 4; i++)
            {
                int wx = 18 + i * 28;
                DrawRectOutline(tex, wx, 52, 23, 22, windowGlass, OutlineDark);
                DrawLine(tex, wx + 3, 55, wx + 10, 71, windowGlow, 2);
            }

            // Puerta abierta delantera (donde entra Misifú!)
            DrawRectOutline(tex, 134, 24, 22, 50, new Color(0.12f, 0.14f, 0.20f), OutlineDark);
            DrawRect(tex, 136, 26, 18, 46, new Color(1.00f, 0.92f, 0.56f, 0.35f)); // Luz cálida interior invitando a entrar

            // Parabrisas frontal + faro delantero
            DrawRectOutline(tex, 160, 50, 18, 24, windowGlass, OutlineDark);
            DrawRect(tex, 174, 26, 8, 10, new Color(1.00f, 0.94f, 0.55f)); // Faro encendido
            DrawRect(tex, 8, 26, 6, 10, SaberRedGlow); // Luz trasera roja

            // Llantas grandes con rines
            DrawCircle(tex, 42, 18, 14, tire);
            DrawCircle(tex, 42, 18, 7, rim);
            DrawCircle(tex, 144, 18, 14, tire);
            DrawCircle(tex, 144, 18, 7, rim);

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateLightHaloTexture()
        {
            int size = 128;
            Texture2D tex = CreateBlankTexture(size, size, FilterMode.Bilinear);
            float center = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(1f - dist);
                    alpha = alpha * alpha;
                    tex.SetPixel(x, y, new Color(1f, 0.94f, 0.72f, alpha));
                }
            }
            tex.Apply();
            return tex;
        }

        #endregion

        #region Environments, Tilesets, UI & Cutscenes

        public static Texture2D CreateBackgroundTexture(int chapter)
        {
            Texture2D tex = CreateBlankTexture(512, 256, FilterMode.Bilinear);

            if (chapter == 1)
            {
                // Capítulo 1: La Cantera — atardecer cálido de barrio humilde en construcción
                FillVerticalGradient(tex, new Color(0.95f, 0.62f, 0.38f), new Color(0.32f, 0.44f, 0.74f));
                // Sol poniente
                DrawCircle(tex, 410, 195, 32, new Color(1.00f, 0.88f, 0.56f, 0.9f));
                // Cerros lejanos de Tepic
                DrawTriangle(tex, new Vector2Int(-20, 60), new Vector2Int(140, 165), new Vector2Int(300, 60), new Color(0.45f, 0.34f, 0.42f));
                DrawTriangle(tex, new Vector2Int(200, 60), new Vector2Int(380, 155), new Vector2Int(540, 60), new Color(0.38f, 0.28f, 0.38f));
                // Casas en obra negra (ladrillo expuesto + varillas saliendo del techo)
                Color brick = new Color(0.68f, 0.30f, 0.22f);
                Color concrete = new Color(0.56f, 0.55f, 0.54f);
                int[] hx = { 24, 130, 260, 390 };
                int[] hh = { 85, 105, 78, 95 };
                for (int i = 0; i < hx.Length; i++)
                {
                    DrawRect(tex, hx[i], 30, 82, hh[i], i % 2 == 0 ? brick : concrete);
                    // Ventanas sin vidrio (huecos de obra)
                    DrawRect(tex, hx[i] + 14, 30 + hh[i] - 40, 18, 22, new Color(0.18f, 0.14f, 0.16f));
                    DrawRect(tex, hx[i] + 48, 30 + hh[i] - 40, 18, 22, new Color(0.18f, 0.14f, 0.16f));
                    // Varillas sobresaliendo arriba
                    for (int v = 0; v < 5; v++)
                        DrawLine(tex, hx[i] + 8 + v * 16, 30 + hh[i], hx[i] + 8 + v * 16, 30 + hh[i] + 18, OutlineDark, 2);
                }
                // Andamio metálico
                DrawLine(tex, 118, 30, 118, 150, new Color(0.24f, 0.24f, 0.26f), 2);
                DrawLine(tex, 218, 30, 218, 150, new Color(0.24f, 0.24f, 0.26f), 2);
                DrawLine(tex, 118, 90, 218, 90, new Color(0.24f, 0.24f, 0.26f), 2);
                DrawLine(tex, 118, 135, 218, 135, new Color(0.24f, 0.24f, 0.26f), 2);
            }
            else if (chapter == 2)
            {
                // Capítulo 2: 2 de Agosto — calle densa vibra Tepito (puestos, lonas, cables, graffiti)
                FillVerticalGradient(tex, new Color(0.84f, 0.42f, 0.34f), new Color(0.22f, 0.22f, 0.44f));
                // Edificios urbanos apretados
                Color[] walls = { new Color(0.76f, 0.48f, 0.32f), new Color(0.32f, 0.56f, 0.54f), new Color(0.78f, 0.64f, 0.28f), new Color(0.58f, 0.34f, 0.46f) };
                for (int i = 0; i < 6; i++)
                {
                    int x = i * 88;
                    int h = 110 + (i % 3) * 28;
                    DrawRect(tex, x, 30, 84, h, walls[i % walls.Length]);
                    // Puesto callejero con lona colorida (vibra Tepito)
                    Color tarp = (i % 2 == 0) ? new Color(0.92f, 0.20f, 0.38f) : new Color(0.16f, 0.64f, 0.90f);
                    DrawRect(tex, x + 4, 72, 76, 16, tarp);
                    DrawRect(tex, x + 8, 30, 68, 42, new Color(0.16f, 0.14f, 0.20f));
                }
                // Cables aéreos cruzando la calle
                DrawLine(tex, 0, 195, 511, 175, OutlineDark, 2);
                DrawLine(tex, 0, 178, 511, 198, OutlineDark, 1);
                DrawLine(tex, 0, 162, 511, 160, OutlineDark, 1);
            }
            else
            {
                // Capítulo 3: Tierra y Libertad — colonia peligrosa nocturna con faros de luz
                FillVerticalGradient(tex, new Color(0.06f, 0.07f, 0.14f), new Color(0.02f, 0.03f, 0.08f));
                // Luna llena fría
                DrawCircle(tex, 420, 210, 22, new Color(0.86f, 0.90f, 1.00f, 0.9f));
                // Siluetas oscuras de casas nocturnas
                for (int i = 0; i < 8; i++)
                {
                    int x = i * 68;
                    int h = 65 + (i % 4) * 22;
                    DrawRect(tex, x, 20, 64, h, new Color(0.08f, 0.09f, 0.15f));
                    if (i % 3 == 0)
                        DrawRect(tex, x + 18, 45, 10, 14, new Color(0.95f, 0.78f, 0.32f, 0.65f));
                }
                // Postes y conos de faros de luz nocturnos
                int[] poles = { 90, 256, 420 };
                foreach (int px in poles)
                {
                    DrawRect(tex, px - 2, 20, 4, 130, new Color(0.16f, 0.18f, 0.24f));
                    DrawRect(tex, px - 2, 148, 16, 4, new Color(0.16f, 0.18f, 0.24f));
                    DrawTriangle(tex, new Vector2Int(px + 12, 148), new Vector2Int(px - 36, 20), new Vector2Int(px + 60, 20), new Color(1.00f, 0.92f, 0.58f, 0.22f));
                    DrawCircle(tex, px + 12, 146, 5, new Color(1.00f, 0.96f, 0.78f, 0.95f));
                }
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateTilesetTexture(int chapter)
        {
            Texture2D tex = CreateBlankTexture(64, 64);
            if (chapter == 1)
            {
                // Ladrillo expuesto y concreto de obra (La Cantera)
                DrawRect(tex, 0, 0, 64, 64, new Color(0.66f, 0.29f, 0.20f));
                DrawRect(tex, 0, 52, 64, 12, new Color(0.58f, 0.56f, 0.54f)); // Borde de concreto
                Color mortar = new Color(0.45f, 0.42f, 0.38f);
                for (int y = 0; y < 52; y += 13)
                {
                    DrawRect(tex, 0, y, 64, 2, mortar);
                    int offset = ((y / 13) % 2) * 16;
                    for (int x = offset; x < 64; x += 32)
                        DrawRect(tex, x, y, 2, 13, mortar);
                }
            }
            else if (chapter == 2)
            {
                // Banqueta y asfalto callejero (2 de Agosto)
                DrawRect(tex, 0, 0, 64, 64, new Color(0.24f, 0.25f, 0.29f));
                DrawRect(tex, 0, 50, 64, 14, new Color(0.70f, 0.68f, 0.62f)); // Guarnición
                DrawRect(tex, 0, 50, 64, 4, AtrAmber); // Franja amarilla de banqueta
                DrawRect(tex, 10, 22, 18, 4, new Color(0.85f, 0.85f, 0.80f, 0.5f));
                DrawRect(tex, 40, 22, 18, 4, new Color(0.85f, 0.85f, 0.80f, 0.5f));
            }
            else
            {
                // Asfalto nocturno con acento metálico frío (Tierra y Libertad)
                DrawRect(tex, 0, 0, 64, 64, new Color(0.11f, 0.12f, 0.18f));
                DrawRect(tex, 0, 52, 64, 12, new Color(0.24f, 0.28f, 0.38f));
                DrawRect(tex, 0, 52, 64, 2, new Color(0.45f, 0.65f, 0.90f, 0.6f));
                DrawLine(tex, 6, 12, 24, 30, new Color(0.18f, 0.20f, 0.28f), 2);
                DrawLine(tex, 38, 10, 56, 36, new Color(0.18f, 0.20f, 0.28f), 2);
            }

            tex.Apply();
            return tex;
        }

        public static Texture2D CreateMainMenuBgTexture()
        {
            Texture2D tex = CreateBlankTexture(512, 288, FilterMode.Bilinear);
            FillVerticalGradient(tex, new Color(0.14f, 0.08f, 0.22f), new Color(0.05f, 0.10f, 0.26f));
            // Resplandor épico cian (Misifu) vs rojo (Gato Tuerca)
            DrawCircle(tex, 130, 140, 95, new Color(SaberCyanGlow.r, SaberCyanGlow.g, SaberCyanGlow.b, 0.20f));
            DrawCircle(tex, 385, 140, 95, new Color(SaberRedGlow.r, SaberRedGlow.g, SaberRedGlow.b, 0.20f));
            // Skyline de Tepic
            for (int i = 0; i < 10; i++)
            {
                int h = 45 + ((i * 37) % 75);
                DrawRect(tex, i * 54, 0, 50, h, new Color(0.06f, 0.06f, 0.11f));
            }
            // Sables cruzados en el centro
            DrawLine(tex, 190, 80, 322, 220, SaberCyanGlow, 6);
            DrawLine(tex, 190, 80, 322, 220, SaberCyanCore, 2);
            DrawLine(tex, 322, 80, 190, 220, SaberRedGlow, 6);
            DrawLine(tex, 322, 80, 190, 220, SaberRedCore, 2);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateCutscenePanelTexture(Color bgTint, Color accentA, Color accentB)
        {
            // Viñeta vintage estilo Cuphead con marco crema y tinta oscura
            Texture2D tex = CreateBlankTexture(320, 180, FilterMode.Bilinear);
            Color parchment = new Color(0.95f, 0.90f, 0.78f);
            DrawRect(tex, 0, 0, 320, 180, parchment);
            DrawRectOutline(tex, 8, 8, 304, 164, bgTint, OutlineDark);

            // Rayos radiales dramáticos tipo cartel clásico
            for (int i = 0; i < 12; i++)
            {
                float angle = i * Mathf.PI * 2f / 12f;
                int tx = 160 + Mathf.RoundToInt(Mathf.Cos(angle) * 180f);
                int ty = 90 + Mathf.RoundToInt(Mathf.Sin(angle) * 120f);
                DrawLine(tex, 160, 90, tx, ty, new Color(accentA.r, accentA.g, accentA.b, 0.18f), 8);
            }

            // Siluetas expresivas de los personajes de la escena
            DrawCircle(tex, 108, 84, 34, accentA);
            DrawCircle(tex, 212, 84, 34, accentB);
            DrawRectOutline(tex, 8, 8, 304, 164, Color.clear, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreateMapFrameTexture()
        {
            Texture2D tex = CreateBlankTexture(256, 128);
            DrawRectOutline(tex, 0, 0, 256, 128, new Color(0.10f, 0.12f, 0.18f, 0.92f), MadridGold);
            DrawLine(tex, 20, 64, 236, 64, new Color(0.35f, 0.75f, 0.95f, 0.6f), 2);
            tex.Apply();
            return tex;
        }

        public static Texture2D CreatePs5ControllerTexture()
        {
            // Ilustración estilizada estilo Cuphead del control DualSense de PlayStation 5
            Texture2D tex = CreateBlankTexture(320, 200, FilterMode.Bilinear);
            Color shellWhite = new Color(0.95f, 0.96f, 0.98f);
            Color shellShade = new Color(0.82f, 0.85f, 0.90f);
            Color coreBlack = new Color(0.13f, 0.14f, 0.18f);
            Color gripDark = new Color(0.22f, 0.24f, 0.30f);
            Color lightBar = SaberCyanGlow;

            // Gatillos superiores L2/L1 y R2/R1
            DrawRect(tex, 54, 152, 46, 20, gripDark);
            DrawRect(tex, 220, 152, 46, 20, gripDark);
            DrawRect(tex, 58, 168, 38, 12, coreBlack);
            DrawRect(tex, 224, 168, 38, 12, coreBlack);

            // Cuerpo central negro inferior (característico del DualSense)
            DrawEllipse(tex, 160, 96, 86, 48, coreBlack);
            DrawRect(tex, 94, 58, 132, 54, coreBlack);

            // Agarres blancos izquierdo y derecho (curvatura ergonómica PS5)
            DrawEllipse(tex, 74, 114, 48, 44, shellWhite);
            DrawEllipse(tex, 246, 114, 48, 44, shellWhite);
            DrawLine(tex, 56, 108, 38, 40, shellWhite, 34);
            DrawLine(tex, 264, 108, 282, 40, shellWhite, 34);
            DrawCircle(tex, 38, 38, 18, shellShade);
            DrawCircle(tex, 282, 38, 18, shellShade);

            // Puente superior blanco y Touchpad con barra de luz cian
            DrawRect(tex, 80, 118, 160, 42, shellWhite);
            DrawRectOutline(tex, 112, 114, 96, 44, new Color(0.90f, 0.92f, 0.96f), OutlineDark);
            DrawLine(tex, 114, 114, 114, 156, lightBar, 3);
            DrawLine(tex, 206, 114, 206, 156, lightBar, 3);

            // Botón Create (izq) y Options (der)
            DrawRect(tex, 100, 136, 6, 12, gripDark);
            DrawRect(tex, 214, 136, 6, 12, gripDark);

            // Cruceta (D-Pad) a la izquierda
            DrawRect(tex, 66, 112, 14, 34, gripDark);
            DrawRect(tex, 56, 122, 34, 14, gripDark);
            DrawRect(tex, 69, 115, 8, 28, shellShade);
            DrawRect(tex, 59, 125, 28, 8, shellShade);

            // Sticks analógicos simétricos (PS5)
            DrawCircle(tex, 118, 84, 18, gripDark);
            DrawCircle(tex, 118, 84, 13, coreBlack);
            DrawCircle(tex, 202, 84, 18, gripDark);
            DrawCircle(tex, 202, 84, 13, coreBlack);

            // Botón PS central
            DrawCircle(tex, 160, 86, 8, gripDark);
            DrawCircle(tex, 160, 86, 5, lightBar);

            // Botones frontales PlayStation: △ (arriba verde), ○ (der rojo), ✕ (abajo azul), □ (izq rosa)
            DrawCircle(tex, 248, 144, 10, coreBlack);
            DrawCircle(tex, 248, 144, 6, new Color(0.24f, 0.88f, 0.62f)); // △ verde
            DrawCircle(tex, 268, 124, 10, coreBlack);
            DrawCircle(tex, 268, 124, 6, new Color(0.95f, 0.34f, 0.34f)); // ○ rojo
            DrawCircle(tex, 248, 104, 10, coreBlack);
            DrawCircle(tex, 248, 104, 6, new Color(0.36f, 0.64f, 1.00f)); // ✕ azul
            DrawCircle(tex, 228, 124, 10, coreBlack);
            DrawCircle(tex, 228, 124, 6, new Color(0.94f, 0.46f, 0.78f)); // □ rosa

            ApplyOutline(tex, OutlineDark);
            tex.Apply();
            return tex;
        }

        public static Sprite TextureToSprite(Texture2D tex, float pixelsPerUnit = 32f)
        {
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), pixelsPerUnit);
        }

        #endregion

        #region Procedural Audio Synthesis (WAV & AudioClip)

        public static AudioClip CreateMusicClip(string clipName, float[] melodyHz, float bpm, float durationSeconds, float waveMix = 0.5f)
        {
            int sampleRate = 22050;
            int totalSamples = Mathf.RoundToInt(sampleRate * durationSeconds);
            float[] data = new float[totalSamples];
            float beatDuration = 60f / Mathf.Max(40f, bpm);

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                int noteIdx = Mathf.FloorToInt(t / (beatDuration * 0.5f)) % melodyHz.Length;
                float freq = melodyHz[noteIdx];
                float noteLocalT = (t % (beatDuration * 0.5f)) / (beatDuration * 0.5f);
                float env = Mathf.Clamp01(noteLocalT * 18f) * Mathf.Exp(-noteLocalT * 2.5f);

                float sine = Mathf.Sin(2f * Mathf.PI * freq * t);
                float square = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * freq * t)) * 0.45f;
                float bass = Mathf.Sin(2f * Mathf.PI * (freq * 0.5f) * t) * 0.35f;

                float sample = (Mathf.Lerp(sine, square, waveMix) * env + bass * 0.55f) * 0.35f;
                data[i] = Mathf.Clamp(sample, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create(clipName, totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static AudioClip CreateSfxClip(string clipName, string sfxType)
        {
            int sampleRate = 22050;
            float duration = sfxType == "dash" || sfxType == "slash" ? 0.24f : 0.28f;
            int totalSamples = Mathf.RoundToInt(sampleRate * duration);
            float[] data = new float[totalSamples];
            System.Random rng = new System.Random(clipName.GetHashCode());

            for (int i = 0; i < totalSamples; i++)
            {
                float t = (float)i / sampleRate;
                float p = t / duration;
                float sample = 0f;

                switch (sfxType)
                {
                    case "slash":
                        // Sable láser: barrido descendente + zumbido eléctrico
                        float sFreq = Mathf.Lerp(520f, 140f, p);
                        sample = (Mathf.Sin(2f * Mathf.PI * sFreq * t) + 0.4f * Mathf.Sin(2f * Mathf.PI * sFreq * 2.1f * t)) * (1f - p);
                        break;
                    case "raygun":
                        // Ray Gun estilo sci-fi retro: barrido agudo con vibrato
                        float rFreq = Mathf.Lerp(1400f, 220f, p) + Mathf.Sin(t * 140f) * 80f;
                        sample = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * rFreq * t)) * 0.45f * (1f - p * 0.85f);
                        break;
                    case "dash":
                        // Sustitución con tronco: "pop" de madera + humo ninja
                        float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                        float woodPop = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(260f, 95f, p) * t) * Mathf.Exp(-p * 9f);
                        sample = woodPop * 0.7f + noise * 0.35f * Mathf.Exp(-p * 6f);
                        break;
                    case "stone":
                        float stNoise = (float)(rng.NextDouble() * 2.0 - 1.0);
                        sample = (Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.5f + stNoise * 0.5f) * Mathf.Exp(-p * 8f);
                        break;
                    case "manopla":
                        // Golpe pesado grave
                        float mFreq = Mathf.Lerp(180f, 45f, p);
                        sample = Mathf.Sin(2f * Mathf.PI * mFreq * t) * Mathf.Exp(-p * 5f) * 0.9f;
                        break;
                    case "pickup":
                        // Arpegio ascendente brillante
                        float pFreq = p < 0.5f ? 660f : 990f;
                        sample = Mathf.Sin(2f * Mathf.PI * pFreq * t) * (1f - p * 0.5f) * 0.55f;
                        break;
                    default: // damage
                        float dFreq = Mathf.Lerp(240f, 70f, p);
                        float dNoise = (float)(rng.NextDouble() * 2.0 - 1.0);
                        sample = (Mathf.Sign(Mathf.Sin(2f * Mathf.PI * dFreq * t)) * 0.5f + dNoise * 0.3f) * (1f - p);
                        break;
                }

                data[i] = Mathf.Clamp(sample * 0.65f, -0.95f, 0.95f);
            }

            AudioClip clip = AudioClip.Create(clipName, totalSamples, 1, sampleRate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public static byte[] EncodeClipToWavBytes(AudioClip clip)
        {
            float[] samples = new float[clip.samples * clip.channels];
            clip.GetData(samples, 0);

            using (MemoryStream ms = new MemoryStream())
            using (BinaryWriter bw = new BinaryWriter(ms))
            {
                int byteRate = clip.frequency * clip.channels * 2;
                int dataSize = samples.Length * 2;

                // Header RIFF/WAVE PCM 16-bit
                bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                bw.Write(36 + dataSize);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVE"));
                bw.Write(System.Text.Encoding.ASCII.GetBytes("fmt "));
                bw.Write(16);
                bw.Write((short)1); // PCM
                bw.Write((short)clip.channels);
                bw.Write(clip.frequency);
                bw.Write(byteRate);
                bw.Write((short)(clip.channels * 2));
                bw.Write((short)16);
                bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                bw.Write(dataSize);

                for (int i = 0; i < samples.Length; i++)
                {
                    short val = (short)Mathf.Clamp(samples[i] * short.MaxValue, short.MinValue, short.MaxValue);
                    bw.Write(val);
                }

                return ms.ToArray();
            }
        }

        #endregion
    }
}
