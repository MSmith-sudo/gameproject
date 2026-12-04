using System.Collections.Generic;
using UnityEngine;

namespace AstralPuzzles {

public static class ConstellationConnect {

    public static bool   solved;
    public static string feedback  = "";
    public static string hintText  = "";
    public static bool   showHint;

    static readonly Rect board      = new Rect(36, 218, 600, 390);
    static readonly Rect rightPanel = new Rect(674, 207, 258, 410);
    const float STAR_RADIUS = 16f;

    struct Constellation {
        public string    name;
        public Vector2[] stars;
        public int[]     order;
        public string[]  starHints;
        public int       timeLimit;
    }

    static readonly Constellation[] constellations = new Constellation[] {

        new Constellation {
            name = "ORION",
            stars = new Vector2[] {
                new Vector2(300, 190),
                new Vector2(160, 100),
                new Vector2(440, 100),
                new Vector2(160, 310),
                new Vector2(440, 310),
            },
            order = new int[] { 1, 2, 0, 3, 4 },
            starHints = new string[] {
                "CLICK THE STAR IN THE UPPER-LEFT PART OF THE MAP",
                "CLICK THE STAR IN THE UPPER-RIGHT PART OF THE MAP",
                "CLICK THE STAR AT THE CENTRE OF THE MAP",
                "CLICK THE STAR IN THE LOWER-LEFT PART OF THE MAP",
                "CLICK THE STAR IN THE LOWER-RIGHT PART OF THE MAP",
            },
            timeLimit = 20,
        },

        new Constellation {
            name = "DIPPER",
            stars = new Vector2[] {
                new Vector2(480, 300),
                new Vector2(380, 270),
                new Vector2(200, 310),
                new Vector2(310, 310),
                new Vector2(310, 160),
            },
            order = new int[] { 0, 1, 3, 2, 4 },
            starHints = new string[] {
                "CLICK THE STAR AT THE FAR RIGHT OF THE MAP",
                "CLICK THE STAR SLIGHTLY LEFT OF CENTRE-RIGHT",
                "CLICK THE STAR IN THE CENTRE-RIGHT, LOWER AREA",
                "CLICK THE STAR IN THE LOWER-LEFT PART OF THE MAP",
                "CLICK THE STAR IN THE UPPER-CENTRE PART OF THE MAP",
            },
            timeLimit = 25,
        },

        new Constellation {
            name = "CROWN",
            stars = new Vector2[] {
                new Vector2(300,  80),
                new Vector2(190, 150),
                new Vector2( 90, 260),
                new Vector2(410, 150),
                new Vector2(510, 260),
            },
            order = new int[] { 2, 1, 0, 3, 4 },
            starHints = new string[] {
                "CLICK THE STAR AT THE UPPER-LEFT EDGE OF THE MAP",
                "CLICK THE STAR SLIGHTLY UPPER-LEFT OF CENTRE",
                "CLICK THE STAR AT THE TOP CENTRE OF THE MAP",
                "CLICK THE STAR SLIGHTLY UPPER-RIGHT OF CENTRE",
                "CLICK THE STAR AT THE UPPER-RIGHT EDGE OF THE MAP",
            },
            timeLimit = 25,
        },

        new Constellation {
            name = "ARROW",
            stars = new Vector2[] {
                new Vector2( 90, 200),
                new Vector2(280, 200),
                new Vector2(500, 200),
                new Vector2(380, 110),
            },
            order = new int[] { 0, 1, 2, 3 },
            starHints = new string[] {
                "CLICK THE STAR AT THE FAR LEFT OF THE MAP",
                "CLICK THE STAR IN THE CENTRE-LEFT, MID-HEIGHT AREA",
                "CLICK THE STAR AT THE FAR RIGHT, MID-HEIGHT",
                "CLICK THE STAR ABOVE AND LEFT OF THE TIP",
            },
            timeLimit = 20,
        },
    };

    static readonly Vector2[] bgStars = new Vector2[] {
        new Vector2( 48,  40), new Vector2(130,  58), new Vector2(222,  34),
        new Vector2(310,  72), new Vector2(410,  28), new Vector2(490,  62),
        new Vector2(558,  44), new Vector2( 70, 110), new Vector2(174,  96),
        new Vector2(248, 125), new Vector2(362, 108), new Vector2(450,  98),
        new Vector2(530, 118), new Vector2(580,  86), new Vector2( 90, 178),
        new Vector2(200, 158), new Vector2(390, 162), new Vector2(500, 150),
        new Vector2(540, 182), new Vector2(100, 230),
    };

    static int   constellationIndex;
    static int   clickedCount;
    static int[] clickedOrder;
    static float timer;
    static int   puzzlesSolved;

    static ConstellationConnect() {
        Reset();
    }

    public static void Reset() {
        constellationIndex = 0;
        puzzlesSolved      = 0;
        solved             = false;
        feedback           = "";
        hintText           = "";
        showHint           = false;
        ResetCurrentConstellation();
    }

    public static void Tick(float dt) {
        if (solved) return;
        timer -= dt;
        if (timer <= 0f) {
            timer    = constellations[constellationIndex].timeLimit;
            clickedCount  = 0;
            clickedOrder  = new int[constellations[constellationIndex].order.Length];
            feedback = "TIME IS UP! TRY AGAIN.";
            showHint = false;
        }
    }

    public static void HandleClick(Vector2 boardLocalPos) {
        if (solved) return;

        var c = constellations[constellationIndex];

        int hitIndex = -1;
        for (int i = 0; i < c.stars.Length; i++) {
            if (Vector2.Distance(boardLocalPos, c.stars[i]) < STAR_RADIUS) {
                hitIndex = i;
                break;
            }
        }

        if (hitIndex < 0) return;

        int expected = c.order[clickedCount];
        if (hitIndex == expected) {
            clickedOrder[clickedCount] = hitIndex;
            clickedCount++;
            showHint = false;

            if (clickedCount >= c.order.Length) {

                puzzlesSolved++;
                feedback = "CONSTELLATION COMPLETE!";

                if (puzzlesSolved >= constellations.Length) {
                    solved   = true;
                    feedback = "ALL CONSTELLATIONS TRACED!";
                } else {
                    constellationIndex++;
                    ResetCurrentConstellation();
                }
            } else {
                feedback = "GOOD! KEEP GOING.";
            }
        } else {

            feedback     = "WRONG STAR! START OVER";
            clickedCount = 0;
            clickedOrder = new int[c.order.Length];
            showHint     = false;
        }
    }

    public static void RequestHint() {
        if (solved) return;
        var c = constellations[constellationIndex];
        if (clickedCount < c.order.Length) {
            hintText  = c.starHints[clickedCount];
            showHint  = true;
            feedback  = "THE GUIDE POINTS THE WAY.";
        }
    }

    public static void DrawBoard() {

        GardenPixels.Fill(board, GardenPixels.Hex("0a1020"));

        foreach (var bs in bgStars) {
            GardenPixels.Fill(
                new Rect(board.x + bs.x, board.y + bs.y, 2, 2),
                GardenPixels.Gold);
        }

        var c = constellations[constellationIndex];

        Color dimGold = GardenPixels.Hex("7a5f20");
        for (int i = 0; i + 1 < c.order.Length; i++) {
            Vector2 a = board.position + c.stars[c.order[i]];
            Vector2 b = board.position + c.stars[c.order[i + 1]];
            PixelLine(a, b, dimGold, 2);
        }

        for (int i = 0; i + 1 < clickedCount; i++) {
            Vector2 a = board.position + c.stars[clickedOrder[i]];
            Vector2 b = board.position + c.stars[clickedOrder[i + 1]];
            PixelLine(a, b, GardenPixels.Gold, 4);
        }

        bool allDone = (clickedCount >= c.order.Length);
        int  nextExpected = allDone ? -1 : c.order[clickedCount];
        bool pulse = Mathf.Sin(Time.time * 4f) > 0f;

        for (int i = 0; i < c.stars.Length; i++) {
            Vector2 centre = board.position + c.stars[i];

            if (i == nextExpected && pulse) {
                GardenPixels.Fill(new Rect(centre.x - 16, centre.y - 16, 32, 32), GardenPixels.Gold);
            }

            GardenPixels.Fill(new Rect(centre.x - 12, centre.y - 12, 24, 24), GardenPixels.Ink);
            GardenPixels.Fill(new Rect(centre.x -  9, centre.y -  9, 18, 18), GardenPixels.Sky);
            GardenPixels.Fill(new Rect(centre.x -  4, centre.y -  4,  8,  8), GardenPixels.Cream);

            GardenPixels.Text(
                new Rect(centre.x - 10, centre.y - 26, 20, 10),
                (i + 1).ToString(),
                1,
                GardenPixels.Gold,
                true);
        }

        if (allDone && !solved) {
            Vector2 constellationCentre = board.position + GetConstellationCentre(c);
            GardenPixels.Sprite("star", constellationCentre, 3);
            GardenPixels.Text(
                new Rect(board.x + 60, board.y + board.height * 0.5f - 10, 480, 20),
                "CONSTELLATION COMPLETE",
                2,
                GardenPixels.Gold,
                true);
        }

        if (solved) {
            GardenPixels.Sprite("crystal", new Vector2(board.x + board.width * 0.5f, board.y + board.height * 0.5f), 4);
            GardenPixels.Text(
                new Rect(board.x + 60, board.y + board.height * 0.5f + 50, 480, 20),
                "ALL CONSTELLATIONS TRACED!",
                2,
                GardenPixels.Gold,
                true);
        }
    }

    public static void DrawPanel() {
        float px = rightPanel.x;
        float py = rightPanel.y;

        GardenPixels.Text(new Rect(px + 8, py + 18, 242, 16), "STAR CHART", 2, GardenPixels.Gold);
        GardenPixels.Fill(new Rect(px + 8, py + 38, 240, 2), GardenPixels.Moss);

        var c = constellations[constellationIndex];
        GardenPixels.Text(new Rect(px + 8, py + 48, 242, 16), c.name, 2, GardenPixels.Cream);

        GardenPixels.Text(
            new Rect(px + 8, py + 70, 242, 16),
            "PUZZLE " + (constellationIndex + 1) + " OF 4",
            2,
            GardenPixels.Sky);

        float timerBarW = 240f;
        float timerBarH = 14f;
        float timerBarY = py + 94;
        GardenPixels.Fill(new Rect(px + 8, timerBarY, timerBarW, timerBarH), GardenPixels.Ink);
        float timerFraction = Mathf.Clamp01(timer / c.timeLimit);
        Color barColor = timerFraction > 0.4f ? GardenPixels.Teal : GardenPixels.Coral;
        GardenPixels.Fill(new Rect(px + 8, timerBarY, timerBarW * timerFraction, timerBarH), barColor);

        int secondsLeft = Mathf.CeilToInt(timer);
        GardenPixels.Text(
            new Rect(px + 8, timerBarY + 18, 242, 14),
            "TIME: " + secondsLeft + "S",
            1,
            timer < 8f ? GardenPixels.Coral : GardenPixels.Gold);

        GardenPixels.Text(
            new Rect(px + 8, py + 140, 242, 16),
            clickedCount + " OF " + c.order.Length + " STARS",
            2,
            GardenPixels.Cream);

        if (!string.IsNullOrEmpty(feedback)) {
            GardenPixels.Text(
                new Rect(px + 8, py + 164, 242, 50),
                feedback,
                1,
                GardenPixels.Coral);
        }

        if (showHint && !string.IsNullOrEmpty(hintText)) {
            GardenPixels.Panel(new Rect(px + 4, py + 220, 250, 72));
            GardenPixels.Text(
                new Rect(px + 12, py + 228, 234, 60),
                hintText,
                1,
                GardenPixels.Gold);
        }

        if (!solved) {
            if (GardenPixels.Button(new Rect(px + 8, py + 304, 242, 36), "ASK GUIDE", true, false, 1)) {
                RequestHint();
            }
        }

        if (!solved) {
            if (GardenPixels.Button(new Rect(px + 8, py + 348, 242, 36), "RESET", true, false, 1)) {
                ResetCurrentConstellation();
                feedback = "CONSTELLATION RESET.";
            }
        }
    }

    static void ResetCurrentConstellation() {
        var c = constellations[constellationIndex];
        timer        = c.timeLimit;
        clickedCount = 0;
        clickedOrder = new int[c.order.Length];
        showHint     = false;
        if (!solved) feedback = "";
    }

    static Vector2 GetConstellationCentre(Constellation c) {
        Vector2 sum = Vector2.zero;
        foreach (var s in c.stars) sum += s;
        return sum / c.stars.Length;
    }

    static void PixelLine(Vector2 a, Vector2 b, Color color, int dotSize) {
        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(a, b) / 4f));
        for (int i = 0; i <= steps; i++) {
            Vector2 p = Vector2.Lerp(a, b, (float)i / steps);
            GardenPixels.Fill(
                new Rect(
                    Mathf.Round(p.x) - dotSize / 2,
                    Mathf.Round(p.y) - dotSize / 2,
                    dotSize,
                    dotSize),
                color);
        }
    }
}
}
