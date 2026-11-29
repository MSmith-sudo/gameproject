using System.Collections.Generic;
using UnityEngine;

namespace AstralPuzzles {

public enum Phase { PickCategory, Board, Question }

public static class JeopardyChallenge {

    struct Question {
        public string   text;
        public string[] options;
        public int      correct;
        public string   explanation;
        public string   hint;
    }

    static readonly string[] CategoryNames = {
        "GREEK MYTHS",
        "DETECTIVE CASES",
        "SPACE SCIENCE",
        "ANCIENT EGYPT",
        "OCEAN LIFE",
        "WORLD HISTORY"
    };

    static readonly Question[,] Bank = {

        {
            new Question {
                text        = "WHO FLEW TOO CLOSE TO THE SUN AND MELTED HIS WAX WINGS?",
                options     = new[]{ "A. DAEDALUS", "B. ICARUS", "C. HERMES", "D. ORION" },
                correct     = 1,
                explanation = "DAEDALUS BUILT THE WINGS. ICARUS IGNORED HIS FATHER'S WARNING AND FLEW TOO HIGH.",
                hint        = "HIS FATHER CRAFTED THE WINGS. THE SON IGNORED THE ADVICE."
            },
            new Question {
                text        = "WHICH HERO CLEANED THE AUGEAN STABLES AS ONE OF HIS TWELVE LABOURS?",
                options     = new[]{ "A. ACHILLES", "B. THESEUS", "C. HERCULES", "D. PERSEUS" },
                correct     = 2,
                explanation = "HERCULES DIVERTED TWO RIVERS TO FLUSH THE ENORMOUS STABLES IN A SINGLE DAY.",
                hint        = "HE IS FAMOUS FOR TWELVE IMPOSSIBLE TASKS."
            },
            new Question {
                text        = "WHAT DID PANDORA RELEASE INTO THE WORLD FROM HER FAMOUS BOX?",
                options     = new[]{ "A. GOLD AND RICHES", "B. ALL THE EVILS", "C. IMMORTAL GODS", "D. OCEAN WAVES" },
                correct     = 1,
                explanation = "PANDORA OPENED THE JAR (BOX) AND RELEASED SICKNESS, DEATH AND ALL EVILS. ONLY HOPE REMAINED.",
                hint        = "AFTER IT OPENED, THE WORLD WAS NEVER THE SAME. ONE THING STAYED INSIDE."
            }
        },

        {
            new Question {
                text        = "WHAT IS SHERLOCK HOLMES'S FAMOUS PHRASE WHEN HE SOLVES A CASE?",
                options     = new[]{ "A. CASE CLOSED", "B. ELEMENTARY, MY DEAR WATSON", "C. I DEDUCED IT", "D. GAME OVER" },
                correct     = 1,
                explanation = "THE PHRASE 'ELEMENTARY, MY DEAR WATSON' IS HIS BEST-KNOWN REMARK, THOUGH CONAN DOYLE RARELY WROTE IT EXACTLY.",
                hint        = "IT BEGINS WITH A WORD MEANING 'SIMPLE' AND MENTIONS HIS PARTNER."
            },
            new Question {
                text        = "WHICH BELGIAN DETECTIVE CREATED BY AGATHA CHRISTIE IS FAMOUS FOR HIS 'LITTLE GREY CELLS'?",
                options     = new[]{ "A. HERCULE POIROT", "B. INSPECTOR MORSE", "C. MISS MARPLE", "D. SAM SPADE" },
                correct     = 0,
                explanation = "HERCULE POIROT USES HIS FAMOUS 'LITTLE GREY CELLS' — HIS TERM FOR CAREFUL LOGICAL THINKING.",
                hint        = "HE IS BELGIAN, METICULOUSLY NEAT, AND HAS A VERY FINE MOUSTACHE."
            },
            new Question {
                text        = "IN FORENSICS, WHAT TECHNIQUE MATCHES SUSPECTS TO CRIME SCENES VIA BIOLOGICAL SAMPLES?",
                options     = new[]{ "A. HANDWRITING ANALYSIS", "B. DNA PROFILING", "C. LIE DETECTOR TEST", "D. FACIAL RECOGNITION" },
                correct     = 1,
                explanation = "DNA PROFILING (GENETIC FINGERPRINTING) COMPARES BIOLOGICAL SAMPLES LIKE HAIR OR BLOOD TO IDENTIFY INDIVIDUALS.",
                hint        = "EVERY HUMAN HAS A UNIQUE SEQUENCE IN THEIR CHROMOSOMES."
            }
        },

        {
            new Question {
                text        = "HOW LONG DOES LIGHT FROM THE SUN TAKE TO REACH EARTH?",
                options     = new[]{ "A. 8 SECONDS", "B. 8 MINUTES", "C. 8 HOURS", "D. 8 DAYS" },
                correct     = 1,
                explanation = "LIGHT TRAVELS AT 300,000 KM/S. THE SUN IS ABOUT 150 MILLION KM AWAY, SO IT TAKES ROUGHLY 8 MINUTES.",
                hint        = "IT IS MUCH LESS THAN AN HOUR BUT MORE THAN A FEW SECONDS."
            },
            new Question {
                text        = "WHAT IS THE NAME OF THE LARGEST PLANET IN OUR SOLAR SYSTEM?",
                options     = new[]{ "A. SATURN", "B. NEPTUNE", "C. JUPITER", "D. URANUS" },
                correct     = 2,
                explanation = "JUPITER IS THE LARGEST PLANET, WITH A MASS MORE THAN TWO TIMES ALL OTHER PLANETS COMBINED.",
                hint        = "IT HAS A FAMOUS GIANT STORM CALLED THE GREAT RED SPOT."
            },
            new Question {
                text        = "WHAT FORCE KEEPS PLANETS IN ORBIT AROUND THE SUN?",
                options     = new[]{ "A. MAGNETISM", "B. NUCLEAR FORCE", "C. GRAVITY", "D. DARK ENERGY" },
                correct     = 2,
                explanation = "GRAVITY IS THE ATTRACTIVE FORCE BETWEEN MASSES. THE SUN'S MASSIVE GRAVITY HOLDS EVERY PLANET IN ORBIT.",
                hint        = "AN APPLE FALLING FROM A TREE DEMONSTRATED THE SAME PRINCIPLE TO NEWTON."
            }
        },

        {
            new Question {
                text        = "WHICH STRUCTURE AT GIZA IS ONE OF THE SEVEN WONDERS OF THE ANCIENT WORLD?",
                options     = new[]{ "A. THE SPHINX", "B. THE GREAT PYRAMID", "C. THE VALLEY TEMPLE", "D. THE MORTUARY TEMPLE" },
                correct     = 1,
                explanation = "THE GREAT PYRAMID OF GIZA IS THE OLDEST OF THE SEVEN ANCIENT WONDERS AND THE ONLY ONE STILL LARGELY INTACT.",
                hint        = "IT WAS BUILT AS A TOMB FOR PHARAOH KHUFU."
            },
            new Question {
                text        = "WHAT DID ANCIENT EGYPTIANS USE TO PRESERVE BODIES FOR THE AFTERLIFE?",
                options     = new[]{ "A. SALT AND LINEN WRAPPING", "B. CLAY MOULDS", "C. OLIVE OIL", "D. BEESWAX COATING" },
                correct     = 0,
                explanation = "MUMMIFICATION USED NATRON SALT TO DRY THE BODY AND LINEN STRIPS TO WRAP IT, PRESERVING IT FOR ETERNITY.",
                hint        = "THE PROCESS IS CALLED MUMMIFICATION AND TOOK ABOUT 70 DAYS."
            },
            new Question {
                text        = "WHICH EGYPTIAN QUEEN IS FAMOUS FOR HER ALLIANCES WITH JULIUS CAESAR AND MARK ANTONY?",
                options     = new[]{ "A. NEFERTITI", "B. HATSHEPSUT", "C. CLEOPATRA VII", "D. ANKHESENAMUN" },
                correct     = 2,
                explanation = "CLEOPATRA VII FORMED POWERFUL ALLIANCES WITH JULIUS CAESAR AND LATER MARK ANTONY TO KEEP EGYPT INDEPENDENT.",
                hint        = "SHE WAS THE LAST ACTIVE RULER OF THE PTOLEMAIC KINGDOM."
            }
        },

        {
            new Question {
                text        = "WHICH OCEAN IS THE LARGEST ON EARTH?",
                options     = new[]{ "A. ATLANTIC", "B. INDIAN", "C. ARCTIC", "D. PACIFIC" },
                correct     = 3,
                explanation = "THE PACIFIC OCEAN COVERS ABOUT 165 MILLION SQUARE KILOMETRES, ROUGHLY HALF THE WORLD'S OCEAN SURFACE.",
                hint        = "IT LIES BETWEEN THE AMERICAS AND ASIA/AUSTRALIA."
            },
            new Question {
                text        = "WHAT STRUCTURE DO CORAL REEFS PROVIDE FOR ABOUT 25 PERCENT OF ALL MARINE SPECIES?",
                options     = new[]{ "A. FEEDING GROUND", "B. HABITAT", "C. NURSERY", "D. MIGRATION ROUTE" },
                correct     = 1,
                explanation = "CORAL REEFS ARE CALLED THE RAINFORESTS OF THE SEA BECAUSE THEY PROVIDE HABITAT FOR A QUARTER OF ALL MARINE SPECIES.",
                hint        = "THINK OF IT AS A HOME — WHERE CREATURES LIVE, FEED, AND SHELTER."
            },
            new Question {
                text        = "WHICH DEEP-SEA CREATURE CAN REGROW A LOST ARM AND HAS EIGHT?",
                options     = new[]{ "A. JELLYFISH", "B. STARFISH", "C. OCTOPUS", "D. CUTTLEFISH" },
                correct     = 2,
                explanation = "OCTOPUSES HAVE EIGHT ARMS AND CAN REGENERATE A LOST ONE. THEY ARE ALSO HIGHLY INTELLIGENT MOLLUSCS.",
                hint        = "IT HAS THREE HEARTS, BLUE BLOOD, AND INCREDIBLE CAMOUFLAGE."
            }
        },

        {
            new Question {
                text        = "IN WHAT YEAR DID WORLD WAR TWO END?",
                options     = new[]{ "A. 1943", "B. 1944", "C. 1945", "D. 1946" },
                correct     = 2,
                explanation = "WORLD WAR TWO ENDED IN 1945: GERMANY SURRENDERED IN MAY AND JAPAN IN SEPTEMBER AFTER THE ATOMIC BOMBINGS.",
                hint        = "BOTH VE DAY AND VJ DAY HAPPENED IN THE SAME CALENDAR YEAR."
            },
            new Question {
                text        = "WHICH EXPLORER FIRST CIRCUMNAVIGATED THE GLOBE, COMPLETING THE VOYAGE IN 1522?",
                options     = new[]{ "A. CHRISTOPHER COLUMBUS", "B. VASCO DA GAMA", "C. JUAN SEBASTIAN ELCANO", "D. FERDINAND MAGELLAN" },
                correct     = 2,
                explanation = "MAGELLAN STARTED THE VOYAGE BUT DIED IN THE PHILIPPINES. JUAN SEBASTIAN ELCANO COMPLETED IT AND RETURNED TO SPAIN.",
                hint        = "MAGELLAN GETS THE CREDIT BUT ANOTHER CAPTAIN FINISHED THE JOURNEY."
            },
            new Question {
                text        = "THE FRENCH REVOLUTION BEGAN WITH THE STORMING OF WHICH FAMOUS PARIS FORTRESS?",
                options     = new[]{ "A. THE LOUVRE", "B. THE BASTILLE", "C. VERSAILLES", "D. NOTRE-DAME" },
                correct     = 1,
                explanation = "ON 14 JULY 1789 PARISIAN CROWDS STORMED THE BASTILLE PRISON, MARKING THE SYMBOLIC START OF THE FRENCH REVOLUTION.",
                hint        = "FRANCE STILL CELEBRATES THIS DATE AS A NATIONAL HOLIDAY."
            }
        }
    };

    public static Phase  phase;
    public static bool   solved;
    public static string feedback;

    static int    catIndex;
    static int    activePoints;
    static int    activeRow;
    static int    totalScore;
    static bool[] answered;

    static int    chosenAnswer;
    static bool   answeredThisQ;
    static bool   wasCorrect;

    static string hintText;
    static bool   showHint;

    static readonly Rect BoardArea = new Rect(36,  218, 600, 390);
    static readonly Rect PanelArea = new Rect(674, 207, 258, 410);

    static readonly int[] PointValues = { 100, 200, 300 };

    public static void Reset() {
        phase         = Phase.PickCategory;
        solved        = false;
        feedback      = "CHOOSE A CATEGORY TO BEGIN.";
        catIndex      = 0;
        activePoints  = 0;
        activeRow     = 0;
        totalScore    = 0;
        answered      = new bool[3];
        chosenAnswer  = -1;
        answeredThisQ = false;
        wasCorrect    = false;
        hintText      = "";
        showHint      = false;
    }

    public static void DrawBoard() {
        switch(phase) {
        case Phase.PickCategory: DrawPickCategory(); break;
        case Phase.Board:        DrawScoreBoard();   break;
        case Phase.Question:     DrawQuestion();     break;
        }
    }

    public static void DrawPanel() {
        float px = PanelArea.x + 18;
        float py = PanelArea.y + 18;
        float pw = PanelArea.width - 36;

        string catLabel = phase == Phase.PickCategory
            ? "NO CATEGORY YET"
            : CategoryNames[catIndex];
        GardenPixels.Text(new Rect(px, py, pw, 20), "CATEGORY", 1, GardenPixels.Sky);
        py += 20;
        GardenPixels.Fill(new Rect(px, py, pw, 2), GardenPixels.Moss);
        py += 6;
        GardenPixels.Text(new Rect(px, py, pw, 22), catLabel, 2, GardenPixels.Gold);
        py += 30;

        GardenPixels.Text(new Rect(px, py, pw, 20), "SCORE", 1, GardenPixels.Sky);
        py += 20;
        GardenPixels.Fill(new Rect(px, py, pw, 2), GardenPixels.Moss);
        py += 6;
        GardenPixels.Text(new Rect(px, py, pw, 22), totalScore + " PTS", 2, GardenPixels.Cream);
        py += 34;

        if(phase == Phase.Question && !answeredThisQ) {
            if(GardenPixels.Button(new Rect(px, py, pw, 36), "ASK GUIDE", true, false, 1))
                RequestHint();
            py += 46;
        }

        if(showHint && !string.IsNullOrEmpty(hintText)) {
            GardenPixels.Panel(new Rect(px - 6, py, pw + 12, 116));
            GardenPixels.Text(new Rect(px, py + 8, pw, 100), "HINT: " + hintText, 1, GardenPixels.Gold);
            py += 126;
        }

        if(solved) {
            GardenPixels.Sprite("star", new Vector2(PanelArea.x + PanelArea.width * 0.5f, py + 30), 3);
        }
    }

    public static void RequestHint() {
        if(phase != Phase.Question || answeredThisQ) return;
        hintText = Bank[catIndex, activeRow].hint;
        showHint = true;
        feedback = "THE GUIDE WHISPERS A CLUE...";
    }

    static void DrawPickCategory() {

        GardenPixels.Fill(BoardArea, GardenPixels.Deep);

        GardenPixels.Text(
            new Rect(BoardArea.x + 10, BoardArea.y + 12, BoardArea.width - 20, 22),
            "CHOOSE YOUR CATEGORY",
            2, GardenPixels.Gold, true);

        float btnW   = 268f;
        float btnH   =  88f;
        float gapX   =  16f;
        float gapY   =  14f;
        float startX = BoardArea.x + (BoardArea.width  - (btnW * 2 + gapX)) * 0.5f;
        float startY = BoardArea.y + 50f;

        for(int i = 0; i < 6; i++) {
            int col = i % 2;
            int row = i / 2;
            float bx = startX + col * (btnW + gapX);
            float by = startY + row * (btnH + gapY);
            Rect r = new Rect(bx, by, btnW, btnH);

            if(GardenPixels.Button(r, CategoryNames[i], true, false, 2)) {
                catIndex     = i;
                answered     = new bool[3];
                totalScore   = 0;
                hintText     = "";
                showHint     = false;
                feedback     = "CATEGORY: " + CategoryNames[i] + ". PICK A POINT VALUE.";
                phase        = Phase.Board;
            }
        }
    }

    static void DrawScoreBoard() {
        GardenPixels.Fill(BoardArea, GardenPixels.Deep);

        GardenPixels.Panel(new Rect(BoardArea.x + 10, BoardArea.y + 10, BoardArea.width - 20, 46));
        GardenPixels.Text(
            new Rect(BoardArea.x + 20, BoardArea.y + 22, BoardArea.width - 40, 24),
            CategoryNames[catIndex],
            2, GardenPixels.Gold, true);

        float btnW   = BoardArea.width - 60;
        float btnH   = 64f;
        float gapY   = 14f;
        float startY = BoardArea.y + 72f;
        float startX = BoardArea.x + 30f;

        for(int i = 0; i < 3; i++) {
            Rect r = new Rect(startX, startY + i * (btnH + gapY), btnW, btnH);
            bool done = answered[i];
            string label = done ? "ANSWERED" : PointValues[i] + " POINTS";

            if(GardenPixels.Button(r, label, !done, done, 2) && !done) {
                activeRow     = i;
                activePoints  = PointValues[i];
                chosenAnswer  = -1;
                answeredThisQ = false;
                wasCorrect    = false;
                showHint      = false;
                hintText      = "";
                feedback      = "QUESTION FOR " + activePoints + " POINTS.";
                phase         = Phase.Question;
            }
        }

        bool allDone = answered[0] && answered[1] && answered[2];
        if(allDone) {
            GardenPixels.Text(
                new Rect(BoardArea.x + 20, BoardArea.y + 310, BoardArea.width - 40, 30),
                "TOTAL SCORE: " + totalScore + " POINTS",
                2, GardenPixels.Cream, true);
            GardenPixels.Sprite("star", new Vector2(BoardArea.x + 60, BoardArea.y + 345), 3);
            GardenPixels.Sprite("star", new Vector2(BoardArea.x + 540, BoardArea.y + 345), 3);
            solved   = true;
            feedback = "WELL DONE! FINAL SCORE: " + totalScore + " POINTS.";
        }
    }

    static void DrawQuestion() {
        GardenPixels.Fill(BoardArea, GardenPixels.Deep);

        Question q = Bank[catIndex, activeRow];

        Rect qPanelRect = new Rect(BoardArea.x + 10, BoardArea.y + 10, BoardArea.width - 20, 110);
        GardenPixels.Panel(qPanelRect, true);
        GardenPixels.Text(
            new Rect(qPanelRect.x + 12, qPanelRect.y + 10, qPanelRect.width - 24, 90),
            q.text, 1, GardenPixels.Ink);

        GardenPixels.Text(
            new Rect(BoardArea.x + 10, BoardArea.y + 128, 160, 18),
            PointValues[activeRow] + " POINTS",
            1, GardenPixels.Gold);

        string[] labels = { "A", "B", "C", "D" };
        float btnW   = (BoardArea.width - 50) * 0.5f;
        float btnH   = 48f;
        float gapX   = 10f;
        float gapY   = 10f;
        float startX = BoardArea.x + 15f;
        float startY = BoardArea.y + 152f;

        for(int i = 0; i < 4; i++) {
            int col = i % 2;
            int row = i / 2;
            float bx = startX + col * (btnW + gapX);
            float by = startY + row * (btnH + gapY);
            Rect r = new Rect(bx, by, btnW, btnH);

            bool isCorrect  = (i == q.correct);
            bool isChosen   = (i == chosenAnswer);

            bool selected = answeredThisQ && isCorrect;

            if(GardenPixels.Button(r, q.options[i], !answeredThisQ, selected, 1) && !answeredThisQ) {
                chosenAnswer  = i;
                answeredThisQ = true;
                wasCorrect    = isCorrect;
                if(wasCorrect) {
                    totalScore += activePoints;
                    feedback    = "CORRECT! +" + activePoints + " POINTS.";
                } else {
                    feedback = "NOT QUITE. THE ANSWER WAS " + labels[q.correct] + ".";
                }
                answered[activeRow] = true;
            }

            if(answeredThisQ && isChosen && !isCorrect) {
                GardenPixels.Fill(new Rect(r.x + 3, r.y + 3, r.width - 6, r.height - 6), new Color(GardenPixels.Coral.r, GardenPixels.Coral.g, GardenPixels.Coral.b, 0.55f));
                GardenPixels.Text(new Rect(r.x + 4, r.y + (r.height - 7) * 0.5f, r.width - 8, r.height), q.options[i], 1, GardenPixels.Cream, true);
            }
        }

        if(answeredThisQ && !wasCorrect) {
            Rect expRect = new Rect(BoardArea.x + 10, BoardArea.y + 268, BoardArea.width - 20, 70);
            GardenPixels.Panel(expRect);
            GardenPixels.Text(
                new Rect(expRect.x + 12, expRect.y + 8, expRect.width - 24, 54),
                q.explanation, 1, GardenPixels.Coral);
        }

        if(answeredThisQ && wasCorrect) {
            GardenPixels.Text(
                new Rect(BoardArea.x + 10, BoardArea.y + 268, BoardArea.width - 20, 22),
                "CORRECT! +" + activePoints + " POINTS. TOTAL: " + totalScore,
                2, GardenPixels.Leaf, true);
        }

        if(answeredThisQ) {
            bool allDone = answered[0] && answered[1] && answered[2];
            string contLabel = allDone ? "SEE FINAL SCORE" : "CONTINUE";
            if(GardenPixels.Button(
                    new Rect(BoardArea.x + 150, BoardArea.y + 342, 300, 40),
                    contLabel, true, true, 2)) {
                showHint  = false;
                hintText  = "";
                phase     = Phase.Board;
                feedback  = allDone
                    ? "FINAL SCORE: " + totalScore + " POINTS."
                    : "PICK YOUR NEXT QUESTION.";
            }
        }
    }
}
}
