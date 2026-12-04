using System.Collections.Generic;
using UnityEngine;

namespace AstralPuzzles {

public static class CipherDecoder {

    static readonly Rect boardRect  = new Rect(36,  218, 600, 390);
    static readonly Rect panelRect  = new Rect(674, 207, 258, 410);

    const float boardW = 600f;
    const float boardH = 390f;

    struct Puzzle {
        public string plaintext;
        public string flavour;
        public string hint;
    }

    static readonly Puzzle[] puzzles = new Puzzle[] {
        new Puzzle {
            plaintext = "STARLIGHT",
            flavour   = "THE GLOW THAT GUIDES SAILORS HOME AT NIGHT",
            hint      = "THINK OF SOMETHING THAT BURNS BRIGHT IN THE DARKEST SKY."
        },
        new Puzzle {
            plaintext = "MOONSTONE",
            flavour   = "A GEM THAT SHIMMERS LIKE A SILVER LANTERN",
            hint      = "THE NIGHT HOLDS ITS OWN LIGHT. LOOK TO THE HEAVENS."
        },
        new Puzzle {
            plaintext = "ANCIENTKEY",
            flavour   = "IT OPENS DOORS THAT TIME HAS FORGOTTEN",
            hint      = "SOMETHING OLD AND METALLIC THAT UNLOCKS GREAT SECRETS."
        },
        new Puzzle {
            plaintext = "DRAGONFIRE",
            flavour   = "THE BREATH OF A GREAT BEAST FROM LEGEND",
            hint      = "BLAZING AND FEARSOME. A CREATURE OF MYTH EXHALES THIS."
        },
        new Puzzle {
            plaintext = "CRYSTALVAULT",
            flavour   = "TREASURES LOCKED WITHIN WALLS OF PURE GEMSTONE",
            hint      = "PRECIOUS AND TRANSPARENT. HOLDS WHAT MUST NOT BE LOST."
        },
    };

    public static bool   solved;
    public static string feedback;
    public static string hintText;
    public static bool   showHint;

    static int    puzzleIndex;
    static int    puzzlesSolved;
    static int    shift;
    static string ciphertext;
    static string attemptText;
    static bool   attemptCorrect;
    static bool   hasAttempt;
    static int    wrongCount;
    static int    hintStep;

    public static void Reset() {
        puzzleIndex   = 0;
        puzzlesSolved = 0;
        solved        = false;
        feedback      = "DECODE THE CIPHER. CHOOSE THE SHIFT VALUE!";
        hintText      = "";
        showHint      = false;
        LoadPuzzle();
    }

    static void LoadPuzzle() {
        shift         = Random.Range(1, 10);
        ciphertext    = Encode(puzzles[puzzleIndex].plaintext, shift);
        attemptText   = "";
        hasAttempt    = false;
        attemptCorrect = false;
        wrongCount    = 0;
        hintStep      = 0;
        showHint      = false;
        hintText      = "";
    }

    static string Encode(string plain, int s) {
        var sb = new System.Text.StringBuilder(plain.Length);
        foreach (char c in plain)
            sb.Append((char)(('A' + (c - 'A' + s) % 26)));
        return sb.ToString();
    }

    static string Decode(string cipher, int s) {
        var sb = new System.Text.StringBuilder(cipher.Length);
        foreach (char c in cipher)
            sb.Append((char)(('A' + (c - 'A' - s + 26) % 26)));
        return sb.ToString();
    }

    static void TryShift(int guessedShift) {
        if (solved || hasAttempt && attemptCorrect) return;

        string decoded = Decode(ciphertext, guessedShift);
        attemptText    = decoded;
        hasAttempt     = true;

        if (decoded == puzzles[puzzleIndex].plaintext) {
            attemptCorrect = true;
            puzzlesSolved++;
            feedback = "CORRECT! THE MESSAGE IS: " + decoded;

            if (puzzlesSolved >= puzzles.Length) {
                solved = true;
                feedback = "ALL CIPHERS BROKEN! THE ARCADE SECRETS ARE YOURS!";
            } else {

            }
        } else {
            attemptCorrect = false;
            wrongCount++;
            feedback = "WRONG SHIFT. THAT GIVES: " + decoded;
        }
    }

    static void AdvancePuzzle() {
        puzzleIndex = (puzzleIndex + 1) % puzzles.Length;
        hasAttempt  = false;
        feedback    = "NEW CIPHER LOADED. FIND THE SHIFT!";
        LoadPuzzle();
    }

    public static void RequestHint() {
        switch (hintStep) {
            case 0: {

                char encodedFirst = ciphertext[0];
                char plainFirst   = puzzles[puzzleIndex].plaintext[0];
                hintText = "THE FIRST LETTER " + encodedFirst + " ENCODES TO " + plainFirst;
                break;
            }
            case 1: {
                hintText = (shift % 2 == 1)
                    ? "THE SHIFT IS ODD"
                    : "THE SHIFT IS EVEN";
                break;
            }
            case 2: {

                int lo = Mathf.Max(1, shift - 1);
                int hi = Mathf.Min(9, shift + 1);
                hintText = "THE SHIFT IS BETWEEN " + lo + " AND " + hi;
                break;
            }
            default: {
                hintText = "THE GUIDE HAS NO MORE SECRETS.";
                break;
            }
        }
        showHint = true;
        hintStep++;
        feedback = "THE ASTRAL GUIDE WHISPERS...";
    }

    public static void DrawBoard() {
        float ox = boardRect.x;
        float oy = boardRect.y;

        GardenPixels.Fill(boardRect, GardenPixels.Deep);

        float tileW = 50f;
        for (float tx = ox; tx < ox + boardW; tx += tileW) {
            GardenPixels.StoneTile(new Rect(tx, oy, tileW, 50f));
        }

        GardenPixels.Text(
            new Rect(ox + 20f, oy + 62f, boardW - 40f, 14f),
            "ENCODED MESSAGE",
            1, GardenPixels.Sky, true);

        Rect cipherPanel = new Rect(ox + 30f, oy + 80f, boardW - 60f, 56f);
        GardenPixels.Panel(cipherPanel, false);
        GardenPixels.Text(
            new Rect(cipherPanel.x + 10f, cipherPanel.y + 10f,
                     cipherPanel.width - 20f, cipherPanel.height - 20f),
            ciphertext, 3, GardenPixels.Gold, true);

        if (hasAttempt) {
            Color attemptColor = attemptCorrect ? GardenPixels.Leaf : GardenPixels.Coral;
            string attemptLabel = attemptCorrect
                ? "DECODED: " + attemptText
                : "ATTEMPT: " + attemptText;
            GardenPixels.Text(
                new Rect(ox + 30f, oy + 148f, boardW - 60f, 20f),
                attemptLabel, 2, attemptColor, true);
        }

        float gridStartX = ox + boardW * 0.5f - 108f;
        float gridStartY = oy + 180f;
        float btnW = 64f;
        float btnH = 36f;
        float btnGapX = 8f;
        float btnGapY = 8f;

        bool buttonsEnabled = !solved && !(hasAttempt && attemptCorrect);

        for (int i = 0; i < 9; i++) {
            int col = i % 3;
            int row = i / 3;
            float bx = gridStartX + col * (btnW + btnGapX);
            float by = gridStartY + row * (btnH + btnGapY);
            Rect btnRect = new Rect(bx, by, btnW, btnH);
            string label = (i + 1).ToString();
            if (GardenPixels.Button(btnRect, label, buttonsEnabled, false, 2)) {
                TryShift(i + 1);
            }
        }

        if (hasAttempt && attemptCorrect) {
            Rect solvedPanel = new Rect(ox + 30f, oy + 316f, boardW - 60f, 50f);
            GardenPixels.Panel(solvedPanel, true);
            GardenPixels.Text(
                new Rect(solvedPanel.x + 36f, solvedPanel.y + 10f,
                         solvedPanel.width - 72f, solvedPanel.height - 20f),
                attemptText, 3, GardenPixels.Leaf, true);

            GardenPixels.Sprite("star",
                new Vector2(solvedPanel.x + 18f, solvedPanel.y + 25f), 1);
            GardenPixels.Sprite("star",
                new Vector2(solvedPanel.xMax - 18f, solvedPanel.y + 25f), 1);

            Rect nextBtn = new Rect(ox + boardW * 0.5f - 90f, oy + boardH - 50f, 180f, 36f);
            if (!solved) {
                if (GardenPixels.Button(nextBtn, "NEXT PUZZLE", true, true)) {
                    AdvancePuzzle();
                }
            } else {
                GardenPixels.Button(nextBtn, "ALL DONE", false, true);
            }
        }
    }

    public static void DrawPanel() {
        float px = panelRect.x;
        float py = panelRect.y;
        float pw = panelRect.width;

        GardenPixels.Text(
            new Rect(px + 10f, py + 14f, pw - 20f, 16f),
            "CIPHER GUIDE", 2, GardenPixels.Gold, true);

        GardenPixels.Fill(new Rect(px + 10f, py + 36f, pw - 20f, 2f), GardenPixels.Moss);

        GardenPixels.Text(
            new Rect(px + 10f, py + 46f, pw - 20f, 14f),
            "PUZZLE " + (puzzleIndex + 1) + " OF " + puzzles.Length,
            1, GardenPixels.Sky, true);

        GardenPixels.Panel(new Rect(px + 6f, py + 66f, pw - 12f, 76f), false);
        GardenPixels.Text(
            new Rect(px + 14f, py + 74f, pw - 28f, 60f),
            puzzles[puzzleIndex].flavour,
            1, GardenPixels.Cream);

        GardenPixels.Text(
            new Rect(px + 10f, py + 152f, pw - 20f, 14f),
            "WRONG GUESSES", 1, GardenPixels.Sky);
        GardenPixels.Text(
            new Rect(px + 10f, py + 170f, pw - 20f, 20f),
            wrongCount.ToString(), 2, wrongCount > 0 ? GardenPixels.Coral : GardenPixels.Cream);

        GardenPixels.Text(
            new Rect(px + 10f, py + 198f, pw - 20f, 14f),
            "SOLVED", 1, GardenPixels.Sky);
        GardenPixels.Text(
            new Rect(px + 10f, py + 214f, pw - 20f, 20f),
            puzzlesSolved + " / " + puzzles.Length, 2, GardenPixels.Cream);

        if (showHint && !string.IsNullOrEmpty(hintText)) {
            GardenPixels.Panel(new Rect(px + 6f, py + 242f, pw - 12f, 76f), false);
            GardenPixels.Text(
                new Rect(px + 14f, py + 250f, pw - 28f, 60f),
                hintText, 1, GardenPixels.Gold);
        }

        if (!string.IsNullOrEmpty(feedback)) {
            float fy = showHint ? py + 326f : py + 248f;
            GardenPixels.Text(
                new Rect(px + 10f, fy, pw - 20f, 50f),
                feedback, 1, GardenPixels.Cream);
        }

        float btnY = py + 362f;
        bool guideEnabled = !solved && hintStep < 4;
        if (GardenPixels.Button(
                new Rect(px + 10f, btnY, pw - 20f, 36f),
                "ASK GUIDE", guideEnabled, false, 1)) {
            RequestHint();
        }
    }
}

}
