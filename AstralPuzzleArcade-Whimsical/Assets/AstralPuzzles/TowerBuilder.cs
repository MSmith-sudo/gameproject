using System.Collections.Generic;
using UnityEngine;
namespace AstralPuzzles {

public static class TowerBuilder {

    static readonly Rect boardRect = new Rect(36f, 218f, 600f, 390f);
    static readonly Rect panelRect = new Rect(674f, 207f, 258f, 410f);

    const float boardW = 600f;
    const float boardH = 390f;

    const float playX0    = 50f;
    const float playX1    = 550f;
    const float playY0    = 20f;
    const float floorY    = 360f;
    const float targetY   = 60f;
    const float crystalY  = 20f;

    const float blockW    = 50f;
    const float blockH    = 30f;
    const int   colCount  = 10;

    const float slideXMin = 50f;
    const float slideXMax = 500f;

    const float slideY    = 20f;

    const float fallSpeed = 400f;

    public static bool   solved;
    public static bool   won;
    public static bool   lost;
    public static string feedback;
    public static string hintText;
    public static bool   showHint;

    static int[]  columnHeight;

    static List<Color>[] columnBlocks;

    static int   blocksPlaced;
    static float slideX;
    static float slideDir;
    static float slideSpeed;
    static int   colourIndex;

    static bool  isFalling;
    static float fallX;
    static float fallY;
    static int   fallCol;
    static Color fallColour;

    static float spawnDelay;

    static int   hintIndex;

    static readonly Color[] blockColours = {
        GardenPixels.Gold,
        GardenPixels.Teal,
        GardenPixels.Coral,
        GardenPixels.Leaf,
        GardenPixels.Sky
    };

    static readonly string[] hints = {
        "AIM FOR THE COLUMN WITH THE TALLEST STACK TO KEEP GROWING UPWARD.",
        "THE CRYSTAL IS AT THE TOP. STACK BLOCKS IN THE MIDDLE COLUMNS TO REACH IT.",
        "SPEED INCREASES WITH EVERY BLOCK. STAY CALM AND TIME YOUR DROP."
    };

    public static void Reset() {
        solved       = false;
        won          = false;
        lost         = false;
        feedback     = "DROP BLOCKS TO BUILD A TOWER AND REACH THE CRYSTAL!";
        hintText     = "";
        showHint     = false;
        hintIndex    = 0;
        blocksPlaced = 0;
        colourIndex  = 0;
        slideSpeed   = 80f;
        spawnDelay   = 0f;

        columnHeight = new int[colCount];
        columnBlocks = new List<Color>[colCount];
        for (int i = 0; i < colCount; i++)
            columnBlocks[i] = new List<Color>();

        isFalling = false;
        SpawnSlider();
    }

    static void SpawnSlider() {
        slideX   = slideXMin;
        slideDir = 1f;
        isFalling = false;
        spawnDelay = 0f;
    }

    public static void Tick(float dt) {
        if (solved || won || lost) return;

        if (spawnDelay > 0f) {
            spawnDelay -= dt;
            if (spawnDelay <= 0f) SpawnSlider();
            return;
        }

        if (isFalling) {

            fallY += fallSpeed * dt;

            float stackTopY = floorY - columnHeight[fallCol] - blockH;

            if (fallY >= stackTopY) {

                fallY = stackTopY;
                LandBlock();
            }
        } else {

            slideX += slideDir * slideSpeed * dt;

            if (slideX >= slideXMax) {
                slideX   = slideXMax;
                slideDir = -1f;
            } else if (slideX <= slideXMin) {
                slideX   = slideXMin;
                slideDir = 1f;
            }
        }
    }

    public static void HandleClick() {
        if (solved || won || lost) return;
        if (isFalling) return;
        if (spawnDelay > 0f) return;

        Drop();
    }

    static void Drop() {

        float centre = slideX + blockW * 0.5f;

        int col = Mathf.Clamp(Mathf.FloorToInt((centre - playX0) / blockW), 0, colCount - 1);

        fallCol   = col;
        fallX     = playX0 + col * blockW;
        fallY     = slideY;
        fallColour = blockColours[colourIndex % blockColours.Length];
        isFalling  = true;
    }

    static void LandBlock() {
        isFalling = false;

        columnBlocks[fallCol].Add(fallColour);
        columnHeight[fallCol] += (int)blockH;

        blocksPlaced++;
        colourIndex++;

        slideSpeed = Mathf.Min(200f, 80f + (blocksPlaced - 1) * 10f);

        for (int i = 0; i < colCount; i++) {
            if (columnHeight[i] >= 300) {
                won      = true;
                solved   = true;
                feedback = "THE TOWER REACHES THE CRYSTAL! BRILLIANT!";
                return;
            }
        }

        if (blocksPlaced >= 15) {
            lost     = true;
            feedback = "15 BLOCKS PLACED. THE CRYSTAL REMAINS OUT OF REACH. TRY AGAIN!";
            return;
        }

        feedback = "BLOCK PLACED! " + blocksPlaced + " / 15";

        spawnDelay = 0.3f;
    }

    public static void DrawBoard() {
        float ox = boardRect.x;
        float oy = boardRect.y;

        float midY = oy + boardH * 0.5f;
        GardenPixels.Fill(new Rect(ox, oy, boardW, boardH * 0.5f), GardenPixels.Deep);
        GardenPixels.Fill(new Rect(ox, midY, boardW, boardH * 0.5f), GardenPixels.Teal);

        GardenPixels.Fill(new Rect(ox + playX0, oy + floorY, playX1 - playX0, 4f), GardenPixels.Stone);

        for (float dx = playX0; dx < playX1; dx += 8f)
            GardenPixels.Fill(new Rect(ox + dx, oy + targetY, 4f, 2f), GardenPixels.Gold);

        for (int col = 0; col < colCount; col++) {
            float colX = playX0 + col * blockW;
            int   rows = columnBlocks[col].Count;
            for (int row = 0; row < rows; row++) {

                float by = floorY - (row + 1) * blockH;
                Rect  br = new Rect(ox + colX, oy + by, blockW, blockH);
                GardenPixels.StoneTile(br, columnBlocks[col][row] == GardenPixels.Gold);

                Color bc = columnBlocks[col][row];
                GardenPixels.Fill(new Rect(ox + colX + 6f, oy + by + 6f, blockW - 12f, blockH - 12f), bc);

                GardenPixels.Fill(new Rect(ox + colX + 2f, oy + by + 2f, blockW - 4f, 2f), GardenPixels.Cream);
            }
        }

        {
            Color cur = blockColours[colourIndex % blockColours.Length];

            if (spawnDelay <= 0f) {
                float bx, by;
                if (isFalling) {
                    bx = fallX;
                    by = fallY;
                } else {
                    bx = slideX;
                    by = slideY;
                }

                Rect br = new Rect(ox + bx, oy + by, blockW, blockH);
                GardenPixels.Fill(br, cur);

                GardenPixels.Fill(new Rect(ox + bx + 2f, oy + by + 2f, blockW - 4f, 2f), GardenPixels.Cream);

                GardenPixels.Fill(new Rect(ox + bx, oy + by, blockW, 2f), GardenPixels.Ink);
                GardenPixels.Fill(new Rect(ox + bx, oy + by, 2f, blockH), GardenPixels.Ink);
                GardenPixels.Fill(new Rect(ox + bx + blockW - 2f, oy + by, 2f, blockH), GardenPixels.Ink);
                GardenPixels.Fill(new Rect(ox + bx, oy + by + blockH - 2f, blockW, 2f), GardenPixels.Ink);
            }
        }

        GardenPixels.Sprite("crystal", new Vector2(ox + 300f, oy + crystalY), 2);

        bool canDrop = !isFalling && spawnDelay <= 0f && !won && !lost;
        Rect dropBtn = new Rect(ox + (boardW - 200f) * 0.5f, oy + boardH - 50f, 200f, 36f);
        if (GardenPixels.Button(dropBtn, "DROP", canDrop) && canDrop)
            HandleClick();
    }

    public static void DrawPanel() {
        float px = panelRect.x;
        float py = panelRect.y;
        float pw = panelRect.width;

        GardenPixels.Text(new Rect(px + 10f, py + 18f, pw - 20f, 20f),
            "TOWER GUIDE", 2, GardenPixels.Gold);
        GardenPixels.Fill(new Rect(px + 10f, py + 44f, pw - 20f, 2f), GardenPixels.Moss);

        GardenPixels.Text(new Rect(px + 10f, py + 54f, pw - 20f, 18f),
            "BLOCKS PLACED", 1, GardenPixels.Sky);
        GardenPixels.Text(new Rect(px + 10f, py + 72f, pw - 20f, 24f),
            blocksPlaced + " / 15", 2, GardenPixels.Cream);

        GardenPixels.Text(new Rect(px + 10f, py + 104f, pw - 20f, 18f),
            "SPEED", 1, GardenPixels.Sky);
        GardenPixels.Text(new Rect(px + 10f, py + 122f, pw - 20f, 24f),
            Mathf.RoundToInt(slideSpeed) + " PX/S", 2, GardenPixels.Cream);

        int tallest = 0;
        for (int i = 0; i < colCount; i++)
            if (columnHeight[i] > tallest) tallest = columnHeight[i];
        GardenPixels.Text(new Rect(px + 10f, py + 154f, pw - 20f, 18f),
            "BEST HEIGHT", 1, GardenPixels.Sky);
        GardenPixels.Text(new Rect(px + 10f, py + 172f, pw - 20f, 24f),
            tallest + " / 300 PX", 2, tallest >= 240 ? GardenPixels.Gold : GardenPixels.Cream);

        if (showHint && !string.IsNullOrEmpty(hintText)) {
            GardenPixels.Panel(new Rect(px + 6f, py + 206f, pw - 12f, 80f));
            GardenPixels.Text(new Rect(px + 14f, py + 214f, pw - 28f, 66f),
                hintText, 1, GardenPixels.Gold);
        }

        if (!string.IsNullOrEmpty(feedback)) {
            float fy = showHint ? py + 294f : py + 210f;
            GardenPixels.Text(new Rect(px + 10f, fy, pw - 20f, 60f),
                feedback, 1, GardenPixels.Cream);
        }

        float btnY = py + 358f;
        if (GardenPixels.Button(new Rect(px + 10f, btnY, pw - 20f, 36f),
            "ASK GUIDE", !won && !lost, false, 1))
            RequestHint();

        float btn2Y = btnY + 44f;
        if (GardenPixels.Button(new Rect(px + 10f, btn2Y, pw - 20f, 36f),
            "NEW GAME", true, false, 1))
            Reset();
    }

    public static void RequestHint() {
        hintText  = hints[hintIndex % hints.Length];
        showHint  = true;
        hintIndex = (hintIndex + 1) % hints.Length;
        feedback  = "THE ASTRAL GUIDE WHISPERS...";
    }
}
}
