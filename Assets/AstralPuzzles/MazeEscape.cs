using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace AstralPuzzles {

public static class MazeEscape {

    public const int Cols = 9, Rows = 7;
    const int CW = 60, CH = 46;
    const int OX = 44,  OY = 220;

    static readonly Vector2Int North = new Vector2Int(0, -1);
    static readonly Vector2Int South = new Vector2Int(0, 1);

    static readonly int[,] walls = new int[Cols, Rows];
    public static Vector2Int playerCell  = new Vector2Int(0, 0);
    public static Vector2Int artifactCell;
    public static bool solved;
    static Texture2D spotlight;
    static readonly Color TrailFloor = new Color(.045f, .09f, .075f);
    static readonly Color TrailWall = new Color(.13f, .21f, .17f);
    static readonly bool[,] visitedCells = new bool[Cols, Rows];
    static int steps;
    static Vector2 playerPosition;
    const float MoveSpeed = 145f, PlayerRadius = 11f;
    public static string feedback  = "";
    public static string hintText  = "";
    public static bool   showHint;

    public static void Generate(int seed = 0) {
        Random.InitState(seed == 0 ? System.DateTime.Now.Millisecond : seed);
        for(int c = 0; c < Cols; c++)
            for(int r = 0; r < Rows; r++)
                walls[c, r] = 0xF;

        bool[,] visited = new bool[Cols, Rows];
        var stack = new Stack<Vector2Int>();
        var start = new Vector2Int(0, 0);
        visited[0, 0] = true;
        stack.Push(start);

        while(stack.Count > 0) {
            var cell = stack.Peek();
            var nbrs = UnvisitedNeighbours(cell, visited);
            if(nbrs.Count == 0) { stack.Pop(); continue; }

            var next = nbrs[Random.Range(0, nbrs.Count)];
            RemoveWall(cell, next);
            visited[next.x, next.y] = true;
            stack.Push(next);
        }

        playerCell   = new Vector2Int(0, 0);
        artifactCell = new Vector2Int(Cols - 1, Rows - 1);
        playerPosition = CellRect(0,0).center;
        System.Array.Clear(visitedCells, 0, visitedCells.Length);
        steps = 0;
        Reveal();
        solved   = false;
        feedback = "Hold WASD or the arrow keys to walk. Click the Game view first.";
        hintText = "";
        showHint = false;
    }

    static List<Vector2Int> UnvisitedNeighbours(Vector2Int c, bool[,] visited) {
        var list = new List<Vector2Int>();
        var dirs = new[]{ North, Vector2Int.right, South, Vector2Int.left };
        foreach(var d in dirs) {
            var nb = c + d;
            if(nb.x < 0 || nb.x >= Cols || nb.y < 0 || nb.y >= Rows) continue;
            if(!visited[nb.x, nb.y]) list.Add(nb);
        }
        return list;
    }

    static void RemoveWall(Vector2Int a, Vector2Int b) {
        var d = b - a;
        if(d == North)    { walls[a.x,a.y] &= ~(1<<0); walls[b.x,b.y] &= ~(1<<2); }
        else if(d == Vector2Int.right){ walls[a.x,a.y] &= ~(1<<1); walls[b.x,b.y] &= ~(1<<3); }
        else if(d == South) { walls[a.x,a.y] &= ~(1<<2); walls[b.x,b.y] &= ~(1<<0); }
        else if(d == Vector2Int.left) { walls[a.x,a.y] &= ~(1<<3); walls[b.x,b.y] &= ~(1<<1); }
    }

    public static bool CanMove(Vector2Int cell, Vector2Int dir) {
        var next = cell + dir;
        if(cell.x < 0 || cell.x >= Cols || cell.y < 0 || cell.y >= Rows ||
           next.x < 0 || next.x >= Cols || next.y < 0 || next.y >= Rows) return false;
        if(dir == North)    return (walls[cell.x, cell.y] & (1<<0)) == 0;
        if(dir == Vector2Int.right) return (walls[cell.x, cell.y] & (1<<1)) == 0;
        if(dir == South)  return (walls[cell.x, cell.y] & (1<<2)) == 0;
        if(dir == Vector2Int.left)  return (walls[cell.x, cell.y] & (1<<3)) == 0;
        return false;
    }

    public static bool TryMove(Vector2Int dir) {
        if(solved) return false;
        if(!CanMove(playerCell, dir)) { feedback = "A MOSSY WALL BLOCKS YOUR PATH."; return false; }
        playerCell += dir;
        playerPosition = CellRect(playerCell.x,playerCell.y).center;
        steps++;
        Reveal();
        feedback = "";
        showHint = false;
        if(playerCell == artifactCell) { solved = true; feedback = "THE LEGENDARY ARTIFACT IS YOURS!"; }
        return true;
    }

    public static void Tick(float dt) {
        if(solved || !Application.isFocused) return;
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if(keyboard == null) return;
        float x=(keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed ? 1 : 0)
            -(keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed ? 1 : 0);
        float y=(keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed ? 1 : 0)
            -(keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed ? 1 : 0);
#else
        float x=(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1 : 0)
            -(Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? 1 : 0);
        float y=(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0)
            -(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0);
#endif
        Move(new Vector2(x,y),dt);
    }

    public static void Move(Vector2 direction,float dt) {
        if(solved || dt<=0 || direction.sqrMagnitude==0) return;
        Vector2 delta=Vector2.ClampMagnitude(direction,1)*MoveSpeed*Mathf.Min(dt,.1f);
        int substeps=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/3f));
        delta/=substeps;
        for(int i=0;i<substeps;i++) {
            Vector2 next=playerPosition+new Vector2(delta.x,0);
            if(!Blocked(next)) playerPosition=next;
            next=playerPosition+new Vector2(0,delta.y);
            if(!Blocked(next)) playerPosition=next;
            var cell=new Vector2Int(Mathf.Clamp(Mathf.FloorToInt((playerPosition.x-OX)/CW),0,Cols-1),
                Mathf.Clamp(Mathf.FloorToInt((playerPosition.y-OY)/CH),0,Rows-1));
            if(cell!=playerCell) {
                playerCell=cell; steps++; Reveal(); showHint=false;
                feedback="Your lantern leaves a trail. Keep exploring.";
            }
            if(Vector2.Distance(playerPosition,CellRect(artifactCell.x,artifactCell.y).center)<14) {
                solved=true;feedback="The legendary artifact is yours!";break;
            }
        }
    }

    static bool Blocked(Vector2 position) {
        Rect body=new Rect(position.x-PlayerRadius,position.y-PlayerRadius,PlayerRadius*2,PlayerRadius*2);
        if(body.xMin<OX || body.yMin<OY || body.xMax>OX+Cols*CW || body.yMax>OY+Rows*CH) return true;
        int minCol=Mathf.Max(0,Mathf.FloorToInt((body.xMin-OX)/CW));
        int maxCol=Mathf.Min(Cols-1,Mathf.FloorToInt((body.xMax-OX)/CW));
        int minRow=Mathf.Max(0,Mathf.FloorToInt((body.yMin-OY)/CH));
        int maxRow=Mathf.Min(Rows-1,Mathf.FloorToInt((body.yMax-OY)/CH));
        for(int r=minRow;r<=maxRow;r++) for(int c=minCol;c<=maxCol;c++) {
            Rect cell=CellRect(c,r); int w=walls[c,r];
            if((w&1)!=0 && body.Overlaps(new Rect(cell.x,cell.y,CW,5)))return true;
            if((w&2)!=0 && body.Overlaps(new Rect(cell.xMax-5,cell.y,5,CH)))return true;
            if((w&4)!=0 && body.Overlaps(new Rect(cell.x,cell.yMax-5,CW,5)))return true;
            if((w&8)!=0 && body.Overlaps(new Rect(cell.x,cell.y,5,CH)))return true;
        }
        return false;
    }

    static void Reveal() {
        visitedCells[playerCell.x,playerCell.y] = true;
    }

    public static void RequestHint() {
        if(solved) return;
        if(playerCell==artifactCell) {
            hintText="Walk up to the crystal to collect it.";
            showHint=true; feedback=hintText; return;
        }
        var parent = new Dictionary<Vector2Int, Vector2Int>();
        var queue  = new Queue<Vector2Int>();
        queue.Enqueue(playerCell);
        parent[playerCell] = playerCell;
        var dirs = new[]{ North, Vector2Int.right, South, Vector2Int.left };
        Vector2Int goal = artifactCell;
        bool found = false;
        while(queue.Count > 0 && !found) {
            var cur = queue.Dequeue();
            if(cur == goal) { found = true; break; }
            foreach(var d in dirs) {
                var nb = cur + d;
                if(nb.x < 0 || nb.x >= Cols || nb.y < 0 || nb.y >= Rows) continue;
                if(parent.ContainsKey(nb)) continue;
                if(!CanMove(cur, d)) continue;
                parent[nb] = cur;
                queue.Enqueue(nb);
            }
        }
        if(!found) { hintText = "THE GUIDE IS LOST TOO!"; showHint = true; return; }

        var step = goal;
        while(parent[step] != playerCell) step = parent[step];
        var firstDir = step - playerCell;

        string dirName = firstDir == North    ? "NORTH" :
                         firstDir == Vector2Int.right ? "EAST"  :
                         firstDir == South  ? "SOUTH" : "WEST";

        hintText = "THE ASTRAL GUIDE POINTS " + dirName + ". THE ARTIFACT LIES THAT WAY.";
        showHint  = true;
        feedback  = hintText;
    }

    public static Rect CellRect(int col, int row) =>
        new Rect(OX + col * CW, OY + row * CH, CW, CH);

    public static void Draw(bool mazeActive) {

        for(int r = 0; r < Rows; r++)
            for(int c = 0; c < Cols; c++) {
                Rect cr = CellRect(c, r);
                if(!visitedCells[c,r]) { GardenPixels.Fill(cr,Color.black); continue; }
                GardenPixels.Fill(cr, TrailFloor);
                DrawSpotlight(cr);
                GardenPixels.Fill(new Rect(cr.x+5, cr.y+5, 15, 2), GardenPixels.Teal);
                if(visitedCells[c,r]) GardenPixels.Fill(new Rect(cr.center.x-2,cr.center.y-2,4,4),GardenPixels.Gold);
            }

        int wall = 5;
        for(int r = 0; r < Rows; r++)
            for(int c = 0; c < Cols; c++) {
                Rect cr = CellRect(c, r);
                if(!visitedCells[c,r]) continue;
                int w = walls[c, r];

                if((w & (1<<0)) != 0) GardenPixels.Fill(new Rect(cr.x, cr.y, CW, wall), TrailWall);

                if((w & (1<<1)) != 0) GardenPixels.Fill(new Rect(cr.xMax - wall, cr.y, wall, CH), TrailWall);

                if((w & (1<<2)) != 0) GardenPixels.Fill(new Rect(cr.x, cr.yMax - wall, CW, wall), TrailWall);

                if((w & (1<<3)) != 0) GardenPixels.Fill(new Rect(cr.x, cr.y, wall, CH), TrailWall);
            }

        Rect artCell = CellRect(artifactCell.x, artifactCell.y);
        if(visitedCells[artifactCell.x,artifactCell.y]) GardenPixels.Sprite("crystal", artCell.center, 2);
        GardenPixels.Text(new Rect(48,554,574,24),"Move: WASD or arrow keys    |    Rooms explored: "+ExploredCount()+" / 63",1,GardenPixels.Cream);
        GardenPixels.Text(new Rect(48,582,574,22),"Hold keys to walk. Your lantern follows you.",1,GardenPixels.Sky);

        GardenPixels.Sprite("player", playerPosition, 2);
    }

    static void DrawSpotlight(Rect cell) {
        if(!spotlight) {
            const int size = 64;
            spotlight = new Texture2D(size,size,TextureFormat.RGBA32,false);
            spotlight.name = "Maze Lantern Glow";
            spotlight.filterMode = FilterMode.Bilinear;
            spotlight.wrapMode = TextureWrapMode.Clamp;
            spotlight.hideFlags = HideFlags.HideAndDontSave;
            var pixels = new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++) {
                float distance = Vector2.Distance(new Vector2(x+.5f,y+.5f),new Vector2(size/2f,size/2f))/(size/2f);
                float intensity = Mathf.Clamp01(1f-distance);
                pixels[y*size+x] = new Color(1f,.8f,.38f,intensity*intensity*.65f);
            }
            spotlight.SetPixels(pixels);
            spotlight.Apply(false,true);
        }
        Vector2 center = playerPosition;
        const float radius = 58f;
        Rect glow = new Rect(center.x-radius,center.y-radius,radius*2,radius*2);
        if(!glow.Overlaps(cell)) return;
        GUI.BeginGroup(cell);
        GUI.DrawTexture(new Rect(glow.x-cell.x,glow.y-cell.y,glow.width,glow.height),spotlight);
        GUI.EndGroup();
    }

    static int ExploredCount() {
        int count=0; foreach(bool visited in visitedCells) if(visited)count++; return count;
    }
}
}
