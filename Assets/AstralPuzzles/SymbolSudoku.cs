using System.Collections.Generic;
using UnityEngine;

namespace AstralPuzzles {

public static class SymbolSudoku {
    const string Puzzle = "123450450000034501500204300002000340";
    static readonly int[,] cells = new int[6,6];
    static readonly int[,] clues = new int[6,6];
    static readonly Stack<Move> history = new Stack<Move>();
    struct Move { public int row, col, previous; }
    static int selectedRow = -1, selectedCol = -1;
    public static bool solved;
    public static string feedback = "";
    static readonly string[] names = {"SUN","MOON","STAR","LEAF","DROP","FLAME"};
    static readonly string[] shapes = {
        "0001000/0101010/0011100/1111111/0011100/0101010/0001000",
        "0011110/0111000/1110000/1110000/1110000/0111000/0011110",
        "0001000/0001000/1111111/0111110/0011100/0110110/1100011",
        "0000011/0001111/0011101/0111010/1110100/1101000/1000000",
        "0001000/0011100/0011100/0111110/1111111/1111111/0111110",
        "0001000/0011000/0011010/0111110/1110111/1100011/0111110"
    };
    static readonly Texture2D[] icons = new Texture2D[6];

    public static void Reset() {
        int[] symbols = {1,2,3,4,5,6};
        Shuffle(symbols);
        int[] rows = PermutedGroups(2), cols = PermutedGroups(3);
        for(int r=0;r<6;r++) for(int c=0;c<6;c++) {
            int source = rows[r]*6+cols[c];
            int value = Puzzle[source]-'0';
            clues[r,c] = value==0 ? 0 : symbols[value-1];
        }
        ClearEntries();
    }

    static void Shuffle(int[] values) {
        for(int i=values.Length-1;i>0;i--) {
            int j=Random.Range(0,i+1), tmp=values[i]; values[i]=values[j]; values[j]=tmp;
        }
    }
    static int[] PermutedGroups(int groupSize) {
        int groupCount=6/groupSize;
        int[] groups=new int[groupCount], result=new int[6];
        for(int i=0;i<groupCount;i++) groups[i]=i;
        Shuffle(groups);
        for(int i=0;i<groupCount;i++) {
            int[] within=new int[groupSize];
            for(int j=0;j<groupSize;j++) within[j]=j;
            Shuffle(within);
            for(int j=0;j<groupSize;j++) result[i*groupSize+j]=groups[i]*groupSize+within[j];
        }
        return result;
    }
    static void ClearEntries() {
        System.Array.Copy(clues,cells,clues.Length);
        history.Clear(); selectedRow=selectedCol=-1; solved=false;
        feedback="SELECT AN EMPTY CELL, THEN CHOOSE A SYMBOL.";
    }
    static bool Conflict(int row,int col) {
        int value=cells[row,col];
        return value!=0 && !Fits(cells,row,col,value);
    }
    static bool Fits(int[,] grid,int row,int col,int value) {
        for(int i=0;i<6;i++) {
            if(i!=col && grid[row,i]==value) return false;
            if(i!=row && grid[i,col]==value) return false;
        }
        for(int r=row/2*2;r<row/2*2+2;r++) for(int c=col/3*3;c<col/3*3+3;c++)
            if((r!=row || c!=col) && grid[r,c]==value) return false;
        return true;
    }
    static void Place(int value) {
        if(solved || selectedRow<0 || selectedCol<0 || value<0 || value>6) return;
        if(clues[selectedRow,selectedCol]!=0) { feedback="GOLD CORNERS MARK FIXED CLUES."; return; }
        int previous=cells[selectedRow,selectedCol];
        if(previous==value) return;
        history.Push(new Move {row=selectedRow,col=selectedCol,previous=previous});
        cells[selectedRow,selectedCol]=value;
        feedback=Conflict(selectedRow,selectedCol) ? "REPEATED SYMBOL! CHECK THE ROW, COLUMN AND BOX." : "KEEP EACH ROW, COLUMN AND BOX UNIQUE.";
        CheckWin();
    }
    static void Undo() {
        if(solved || history.Count==0) return;
        Move move=history.Pop(); selectedRow=move.row; selectedCol=move.col;
        cells[move.row,move.col]=move.previous;
        feedback="LAST MOVE UNDONE.";
    }
    static void CheckWin() {
        for(int r=0;r<6;r++) for(int c=0;c<6;c++)
            if(cells[r,c]==0 || Conflict(r,c)) return;
        solved=true; feedback="EVERY SYMBOL HAS FOUND ITS PLACE. GARDEN AWAKENED!";
    }
    static void Hint() {
        if(solved) return;
        for(int r=0;r<6;r++) for(int c=0;c<6;c++)
            if(Conflict(r,c)) { selectedRow=r; selectedCol=c; feedback="FIX THE RED REPEATED SYMBOLS FIRST. ERASE OR UNDO A MOVE."; return; }

        int bestRow=-1,bestCol=-1,bestCount=7; string bestNames="";
        for(int r=0;r<6;r++) for(int c=0;c<6;c++) {
            if(cells[r,c]!=0) continue;
            int count=0; string options="";
            for(int v=1;v<=6;v++) if(Fits(cells,r,c,v)) { count++; options+=(options.Length>0?", ":"")+names[v-1]; }
            if(count<bestCount) { bestCount=count;bestRow=r;bestCol=c;bestNames=options; }
        }
        if(bestRow<0) return;
        selectedRow=bestRow; selectedCol=bestCol;
        feedback=bestCount==0 ? "THIS CELL HAS NO OPTIONS. UNDO AN EARLIER ENTRY."
            : bestCount==1 ? "ONLY "+bestNames+" FITS HERE. CHECK ITS ROW, COLUMN AND BOX."
            : "SELECTED CELL CAN HOLD: "+bestNames+". COMPARE NEARBY CELLS.";
    }

    public static void DrawBoard() {
        GardenPixels.Fill(new Rect(36,218,600,390),GardenPixels.Deep);
        GardenPixels.Text(new Rect(52,228,560,18),"SIX SYMBOLS. NO REPEATS.",1,GardenPixels.Sky,true);
        const float gx=58, gy=254, size=54;
        for(int r=0;r<6;r++) for(int c=0;c<6;c++) {
            Rect cell=new Rect(gx+c*size,gy+r*size,size,size);
            bool selected=r==selectedRow && c==selectedCol;
            bool related=selectedRow>=0 && (r==selectedRow || c==selectedCol || (r/2==selectedRow/2 && c/3==selectedCol/3));
            bool conflict=Conflict(r,c);
            if(GUI.Button(cell,GUIContent.none,GUIStyle.none) && !solved) {
                selectedRow=r;selectedCol=c;
                feedback=clues[r,c]!=0?"THIS IS A FIXED CLUE. SELECT AN EMPTY CELL.":"CHOOSE A SYMBOL, OR ERASE THIS CELL.";
            }
            GardenPixels.Fill(cell,conflict?GardenPixels.Coral:selected?GardenPixels.Teal:related?GardenPixels.Hex("274e48"):GardenPixels.Ink);
            if(cells[r,c]!=0) DrawSymbol(cell.center,cells[r,c],4,clues[r,c]!=0?GardenPixels.Cream:GardenPixels.Sky);
            if(clues[r,c]!=0) GardenPixels.Fill(new Rect(cell.x+4,cell.y+4,3,3),GardenPixels.Gold);
            if(selected) {
                GardenPixels.Fill(new Rect(cell.x+2,cell.y+2,size-4,2),GardenPixels.Gold);
                GardenPixels.Fill(new Rect(cell.x+2,cell.yMax-4,size-4,2),GardenPixels.Gold);
            }
        }
        for(int i=0;i<=6;i++) {
            float verticalWidth=i%3==0?3:1, horizontalWidth=i%2==0?3:1;
            GardenPixels.Fill(new Rect(gx+i*size-1,gy,verticalWidth,324),i%3==0?GardenPixels.Gold:GardenPixels.Moss);
            GardenPixels.Fill(new Rect(gx,gy+i*size-1,324,horizontalWidth),i%2==0?GardenPixels.Gold:GardenPixels.Moss);
        }
        GardenPixels.Text(new Rect(410,258,210,30),"CHOOSE A SYMBOL",1,GardenPixels.Gold,true);
        for(int v=1;v<=6;v++) {
            int index=v-1;
            Rect key=new Rect(410+index%2*105,294+index/2*78,98,70);
            bool editable=!solved && selectedRow>=0 && clues[selectedRow,selectedCol]==0;
            if(GardenPixels.Button(key,"",editable)) Place(v);
            DrawSymbol(new Vector2(key.center.x,key.y+24),v,4,editable?GardenPixels.Cream:GardenPixels.Moss);
            GardenPixels.Text(new Rect(key.x+2,key.y+48,94,18),names[index],2,GardenPixels.Cream,true);
        }
        if(!solved) {
            if(GardenPixels.Button(new Rect(410,544,100,34),"ERASE",selectedRow>=0 && clues[selectedRow,selectedCol]==0,false,1)) Place(0);
            if(GardenPixels.Button(new Rect(520,544,100,34),"UNDO",history.Count>0,false,1)) Undo();
        }
        GardenPixels.Text(new Rect(58,584,560,24),"Gold corner: fixed clue     Blue symbol: your entry",1,GardenPixels.Sky,true);
    }
    public static void DrawPanel() {
        GardenPixels.Text(new Rect(694,230,216,24),"GARDEN RULES",2,GardenPixels.Gold);
        GardenPixels.Text(new Rect(694,272,216,105),"USE EACH OF THE SIX SYMBOLS ONCE IN EVERY ROW, COLUMN AND 2 BY 3 BOX.",1,GardenPixels.Cream);
        GardenPixels.Text(new Rect(694,350,216,64),"SELECT A CELL, THEN A SYMBOL. RED CELLS SHOW REPEATS.",1,GardenPixels.Sky);
        int filled=0; foreach(int value in cells) if(value!=0) filled++;
        GardenPixels.Text(new Rect(694,418,216,24),filled+" / 36 FILLED",2,GardenPixels.Gold);
        if(solved) return;
        if(GardenPixels.Button(new Rect(694,462,216,34),"ASK GUIDE",true,false,1)) Hint();
        if(GardenPixels.Button(new Rect(694,510,216,34),"CLEAR ENTRIES",true,false,1)) ClearEntries();
        if(GardenPixels.Button(new Rect(694,558,216,34),"NEW PUZZLE",true,false,1)) Reset();
    }
    static void DrawSymbol(Vector2 center,int value,int scale,Color color) {
        int index=value-1;
        if(!icons[index]) {
            Texture2D icon=new Texture2D(7,7,TextureFormat.RGBA32,false);
            icon.filterMode=FilterMode.Point; icon.wrapMode=TextureWrapMode.Clamp;
            icon.hideFlags=HideFlags.HideAndDontSave;
            string[] rows=shapes[index].Split('/');
            for(int y=0;y<7;y++) for(int x=0;x<7;x++) icon.SetPixel(x,6-y,rows[y][x]=='1'?Color.white:Color.clear);
            icon.Apply(false,true); icons[index]=icon;
        }
        Color old=GUI.color; GUI.color=color;
        GUI.DrawTexture(new Rect(Mathf.Round(center.x-3.5f*scale),Mathf.Round(center.y-3.5f*scale),7*scale,7*scale),icons[index]);
        GUI.color=old;
    }
}
}
