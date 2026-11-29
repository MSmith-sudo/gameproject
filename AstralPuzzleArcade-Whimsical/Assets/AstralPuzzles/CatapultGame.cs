using System.Collections.Generic;
using UnityEngine;
namespace AstralPuzzles {

public static class CatapultGame {

    static readonly Rect boardRect  = new Rect(36,  218, 600, 390);
    static readonly Rect panelRect  = new Rect(674, 207, 258, 410);

    const float boardW = 600f;
    const float boardH = 390f;

    static readonly Vector2 catapultPos = new Vector2(60f, 300f);

    const float gravity = 400f;
    static float ShotGravity => projectileType == "wind" ? gravity * .55f : gravity;

    public static bool   won;
    public static bool   lost;
    public static bool   artifactCollected;
    public static int    score;
    public static int    shotsLeft;
    public static int    level;
    public static string feedback;
    public static string hintText;
    public static bool   showHint;

    struct Block  { public Rect   rect;   public bool alive; public int hp; public bool armored; }
    struct Enemy  { public Vector2 pos;   public bool alive; }

    static Block[]  blocks;
    static Enemy[]  enemies;
    static Vector2  artifactPos;
    static string   projectileType;
    static int      hitBlocks;
    static int layoutSeed;
    static readonly HashSet<int> struckBlocks = new HashSet<int>();
    static int piercedBlocks;
    static Vector2 impact;
    static float impactLife;
    static int GuardiansLeft { get { int count=0; foreach(var enemy in enemies) if(enemy.alive) count++; return count; } }
    static GUIStyle labelStyle, buttonStyle;

    static bool    projectileActive;
    static Vector2 projPos;
    static Vector2 projVel;

    static Vector2 aimTarget;
    static bool    hasAimTarget;

    static readonly string[] hints = {
        "Click the target itself. Drag to adjust, then press Launch.",
        "Fire breaks armored stone. Water pierces two timber blocks.",
        "The crystal stays shielded until all three guardians are defeated."
    };
    static int hintIndex;

    public static void Reset() {
        won              = false;
        lost             = false;
        artifactCollected = false;
        score            = 0;
        shotsLeft        = 7;
        level            = 1;
        feedback         = "LAUNCH A SHOT AT THE ARTIFACT!";
        hintText         = "";
        showHint         = false;
        hintIndex        = 0;
        projectileActive = false;
        hasAimTarget     = false;
        hitBlocks        = 0;
        GenerateLevel(Random.Range(1, int.MaxValue));
    }

    public static void GenerateLevel(int seed) {
        layoutSeed = seed;
        var previousRandomState = Random.state;
        Random.InitState(seed);

        won              = false;
        lost             = false;
        artifactCollected = false;
        shotsLeft        = 7;
        projectileActive = false;
        hasAimTarget     = false;
        hitBlocks        = 0;
        score = 0;
        impactLife = 0;
        feedback = "Defeat all three guardians to break the crystal shield.";
        hintText         = "";
        showHint         = false;
        hintIndex        = 0;

        var towerBlocks = new List<Block>();
        enemies = new Enemy[3];
        for(int tower=0;tower<3;tower++) {
            float x=220+tower*130+Random.Range(-10,11);
            int height=Random.Range(3,6);
            for(int row=0;row<height;row++) {
                bool armor=row<height-1 && (row+tower)%2==0;
                towerBlocks.Add(new Block {
                    rect=new Rect(x,370-(row+1)*32,48,32),
                    alive=true, armored=armor, hp=armor?2:1
                });
            }
            enemies[tower]=new Enemy {pos=new Vector2(x+24,370-height*32-18),alive=true};
        }
        blocks=towerBlocks.ToArray();
        artifactPos=new Vector2(566,332);
        projectileType="fire";
        Random.state = previousRandomState;
        aimTarget = enemies[0].pos;
        hasAimTarget = true;
    }

    public static void Tick(float dt) {
        impactLife=Mathf.Max(0,impactLife-dt);
        if(!projectileActive || won || lost || dt<=0) return;
        while(dt>0 && projectileActive) {
            float step=Mathf.Min(dt,1f/120f);
            Advance(ref projPos,ref projVel,step);
            CheckCollisions();
            dt-=step;
        }
    }

    static void Advance(ref Vector2 position,ref Vector2 velocity,float dt) {
        position += velocity*dt + new Vector2(0,.5f*ShotGravity*dt*dt);
        velocity.y += ShotGravity*dt;
    }

    static void CheckCollisions() {
        Rect projRect = new Rect(projPos.x - 8f, projPos.y - 8f, 16f, 16f);
        for (int i = 0; i < blocks.Length; i++) {
            if (!blocks[i].alive) continue;
            if (projRect.Overlaps(blocks[i].rect)) {
                if(!struckBlocks.Add(i)) continue;
                impact=projPos; impactLife=.35f;
                bool armor=blocks[i].armored;
                DamageBlock(i,projectileType=="fire"?2:1);
                if(projectileType=="fire") Blast(projPos,i);
                projectileActive=projectileType=="water" && !armor && ++piercedBlocks<=2;
                SettleTowers();
                feedback=armor && blocks[i].alive ? "Stone cracked! Another hit will break it."
                    : projectileActive ? "Water pierces the timber!" : "Tower hit!";
                CheckEndCondition();
                if(!projectileActive) return;
            }
        }

        for (int i = 0; i < enemies.Length; i++) {
            if (!enemies[i].alive) continue;
            if (Vector2.Distance(projPos, enemies[i].pos) < 20f) {
                enemies[i].alive = false;
                score += 100;
                impact=projPos; impactLife=.35f;
                if(projectileType == "fire") Blast(projPos,-1);
                projectileActive = false;
                SettleTowers();
                feedback = GuardiansLeft==0 ? "Shield broken! Now collect the crystal." : "Guardian defeated! "+GuardiansLeft+" remaining.";
                CheckEndCondition();
                if(!projectileActive) return;
            }
        }

        if (Vector2.Distance(projPos, artifactPos) < 28f) {
            if(GuardiansLeft>0) {
                projectileActive=false; impact=artifactPos; impactLife=.35f;
                feedback="The crystal is shielded. Defeat all guardians first.";
                CheckEndCondition(); return;
            }
            artifactCollected = true;
            score += 300;
            projectileActive = false;
            won = true;
            feedback = "ARTIFACT COLLECTED! BRILLIANT SHOT!";
            return;
        }

        if (projPos.x < 0f || projPos.x > boardW ||
            projPos.y <= 0f || projPos.y >= boardH - 20f) {
            projectileActive = false;
            feedback = "SHOT MISSED! " + shotsLeft + " SHOTS REMAINING.";
            CheckEndCondition();
        }
    }

    public static void HandleClick(Vector2 boardLocalPos) {
        if(won || lost || projectileActive || shotsLeft<=0) return;
        aimTarget=new Vector2(Mathf.Clamp(boardLocalPos.x,110,580),Mathf.Clamp(boardLocalPos.y,65,345));
        hasAimTarget=true;
        feedback="Target set. Follow the dotted path, then press Launch.";
    }

    static Vector2 LaunchVelocity(Vector2 target) {
        float flightTime=Mathf.Clamp((target.x-catapultPos.x)/380f,.45f,1.35f);
        return (target-catapultPos)/flightTime-new Vector2(0,.5f*ShotGravity*flightTime);
    }

    static void Fire(Vector2 target) {
        if(won || lost || projectileActive || shotsLeft<=0) return;
        struckBlocks.Clear(); piercedBlocks=0;
        projPos=catapultPos;
        projVel=LaunchVelocity(target);
        projectileActive=true;
        shotsLeft--;
        feedback="Shot away!";
    }

    static void CheckEndCondition() {
        if (artifactCollected) { won = true; return; }
        if (shotsLeft <= 0 && !projectileActive && !artifactCollected) {
            lost     = true;
            feedback = "OUT OF SHOTS! TRY AGAIN.";
        }
    }

    static bool StopsAt(Vector2 point) {
        if(point.x<0 || point.x>boardW || point.y<0 || point.y>=boardH-20) return true;
        Rect body=new Rect(point.x-8,point.y-8,16,16);
        foreach(var block in blocks)
            if(block.alive && body.Overlaps(block.rect) && (projectileType!="water" || block.armored)) return true;
        foreach(var enemy in enemies) if(enemy.alive && Vector2.Distance(point,enemy.pos)<20) return true;
        return Vector2.Distance(point,artifactPos)<28 && GuardiansLeft>0;
    }

    static Vector2[] PredictTrajectory(Vector2 target) {
        var points=new List<Vector2>();
        var pierced=new HashSet<int>();
        Vector2 position=catapultPos, velocity=LaunchVelocity(target);
        for(int i=0;i<360;i++) {
            Advance(ref position,ref velocity,1f/120f);
            bool end=StopsAt(position) || Vector2.Distance(position,artifactPos)<28;
            if(projectileType=="water") {
                Rect body=new Rect(position.x-8,position.y-8,16,16);
                for(int b=0;b<blocks.Length;b++) if(blocks[b].alive && body.Overlaps(blocks[b].rect)) pierced.Add(b);
                end |= pierced.Count>2;
            }
            if(i%6==0 || end) points.Add(position);
            if(end) break;
        }
        return points.ToArray();
    }

    public static void Text(Rect rect,string text,int size=18, bool bold=false) {
        if(labelStyle==null) labelStyle=new GUIStyle(GUI.skin.label);
        labelStyle.fontSize=size; labelStyle.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        labelStyle.wordWrap=true; labelStyle.normal.textColor=GardenPixels.Cream;
        labelStyle.alignment=TextAnchor.UpperLeft;
        GUI.Label(rect,text,labelStyle);
    }

    static bool Button(Rect rect,string text,bool enabled=true,bool selected=false) {
        if(buttonStyle==null) buttonStyle=new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize=18; buttonStyle.fontStyle=FontStyle.Bold;
        bool previous=GUI.enabled; GUI.enabled=previous && enabled;
        Color old=GUI.backgroundColor;
        GUI.backgroundColor=selected?GardenPixels.Gold:GardenPixels.Teal;
        bool clicked=GUI.Button(rect,text,buttonStyle);
        GUI.backgroundColor=old; GUI.enabled=previous;
        return clicked;
    }

    public static void DrawBoard() {
        float ox = boardRect.x;
        float oy = boardRect.y;

        float midY = oy + boardH * 0.5f;
        GardenPixels.Fill(new Rect(ox, oy, boardW, boardH * 0.5f), GardenPixels.Deep);
        GardenPixels.Fill(new Rect(ox, midY, boardW, boardH * 0.5f), GardenPixels.Teal);

        GardenPixels.Fill(new Rect(ox, oy + boardH - 20f, boardW, 20f), GardenPixels.Stone);

        for(int i=0;i<8;i++) {
            float x=ox+150+i*58, height=45+(i*37)%90;
            GardenPixels.Fill(new Rect(x,oy+370-height,32,height),GardenPixels.Hex("23524c"));
            GardenPixels.Fill(new Rect(x-4,oy+366-height,40,8),GardenPixels.Hex("306158"));
        }
        Text(new Rect(52,230,560,30),"Break the siege. Defeat the three guardians.",20,true);
        Text(new Rect(52,263,560,26),"Guardians: "+GuardiansLeft+" / 3    Crystal: "+(GuardiansLeft>0?"shielded":"unlocked"),18);

        for (int i = 0; i < blocks.Length; i++) {
            if (!blocks[i].alive) continue;
            Rect r = blocks[i].rect;
            Rect tile=new Rect(ox+r.x,oy+r.y,r.width,r.height);
            GardenPixels.Fill(tile,GardenPixels.Ink);
            GardenPixels.Fill(new Rect(tile.x+2,tile.y+2,tile.width-4,tile.height-4),blocks[i].armored?GardenPixels.Hex("78908d"):GardenPixels.Stone);
            GardenPixels.Fill(new Rect(tile.x+4,tile.y+4,tile.width-8,3),blocks[i].armored?GardenPixels.Sky:GardenPixels.Gold);
            if(blocks[i].armored) {
                GardenPixels.Fill(new Rect(tile.x+3,tile.y+16,tile.width-6,2),GardenPixels.Ink);
                GardenPixels.Fill(new Rect(tile.center.x,tile.y+5,2,11),GardenPixels.Ink);
                if(blocks[i].hp==1) {
                    GardenPixels.Fill(new Rect(tile.x+14,tile.y+4,3,12),GardenPixels.Ink);
                    GardenPixels.Fill(new Rect(tile.x+17,tile.y+14,3,14),GardenPixels.Ink);
                }
            } else {
                GardenPixels.Fill(new Rect(tile.x+9,tile.y+3,3,26),GardenPixels.Ink);
                GardenPixels.Fill(new Rect(tile.xMax-12,tile.y+3,3,26),GardenPixels.Ink);
            }
        }

        for (int i = 0; i < enemies.Length; i++) {
            if (!enemies[i].alive) continue;
            float ex = ox + enemies[i].pos.x;
            float ey = oy + enemies[i].pos.y;

            GardenPixels.Fill(new Rect(ex-15,ey-10,30,24),GardenPixels.Ink);
            GardenPixels.Fill(new Rect(ex-12,ey-8,24,19),GardenPixels.Coral);
            GardenPixels.Fill(new Rect(ex-16,ey-19,6,13),GardenPixels.Gold);
            GardenPixels.Fill(new Rect(ex+10,ey-19,6,13),GardenPixels.Gold);
            GardenPixels.Fill(new Rect(ex-8,ey-3,5,5),GardenPixels.Cream);
            GardenPixels.Fill(new Rect(ex+3,ey-3,5,5),GardenPixels.Cream);
            GardenPixels.Fill(new Rect(ex-6,ey+7,12,3),GardenPixels.Ink);
        }

        if (!artifactCollected) {
            GardenPixels.Panel(new Rect(ox+artifactPos.x-24,oy+artifactPos.y+22,48,26));
            if(GuardiansLeft>0) {
                for(int i=0;i<24;i++) {
                    float angle=i*Mathf.PI/12;
                    GardenPixels.Fill(new Rect(ox+artifactPos.x+Mathf.Cos(angle)*30-2,oy+artifactPos.y+Mathf.Sin(angle)*30-2,4,4),GardenPixels.Sky);
                }
            }
            GardenPixels.Sprite("crystal",
                new Vector2(ox + artifactPos.x, oy + artifactPos.y), 2);
        }

        float cx = ox + catapultPos.x;
        float cy = oy + catapultPos.y;
        GardenPixels.Fill(new Rect(cx - 20f, cy + 10f, 40f, 8f),  GardenPixels.Stone);
        GardenPixels.Fill(new Rect(cx - 4f,  cy - 14f, 8f,  24f), GardenPixels.Stone);
        GardenPixels.Fill(new Rect(cx - 4f,  cy - 14f, 20f, 6f),  GardenPixels.Gold);

        GardenPixels.Fill(new Rect(cx-26,cy+16,52,8),GardenPixels.Stone);
        GardenPixels.Fill(new Rect(cx-22,cy+22,12,12),GardenPixels.Ink);
        GardenPixels.Fill(new Rect(cx+10,cy+22,12,12),GardenPixels.Ink);
        GardenPixels.Fill(new Rect(cx-18,cy+26,4,4),GardenPixels.Gold);
        GardenPixels.Fill(new Rect(cx+14,cy+26,4,4),GardenPixels.Gold);
        GardenPixels.Fill(new Rect(cx+12,cy-22,18,8),GardenPixels.Cream);
        if(impactLife>0) {
            float radius=(.35f-impactLife)*100+8;
            for(int i=0;i<12;i++) {
                float angle=i*Mathf.PI/6;
                GardenPixels.Fill(new Rect(ox+impact.x+Mathf.Cos(angle)*radius-3,oy+impact.y+Mathf.Sin(angle)*radius-3,6,6),GardenPixels.Gold);
            }
        }

        if (!projectileActive && hasAimTarget && !won && !lost) {
            Vector2[] pts = PredictTrajectory(aimTarget);
            for (int i = 0; i < pts.Length; i++) {
                GardenPixels.Fill(
                    new Rect(ox + pts[i].x - 2f, oy + pts[i].y - 2f, 4f, 4f),
                    GardenPixels.Gold);
            }
            Vector2 last=pts[pts.Length-1]+boardRect.position;
            GardenPixels.Fill(new Rect(last.x-5,last.y-5,10,10),StopsAt(pts[pts.Length-1])?GardenPixels.Coral:GardenPixels.Leaf);
            Vector2 target=aimTarget+boardRect.position;
            GardenPixels.Fill(new Rect(target.x-10,target.y-1,20,2),GardenPixels.Cream);
            GardenPixels.Fill(new Rect(target.x-1,target.y-10,2,20),GardenPixels.Cream);
        }

        if (projectileActive) {
            GardenPixels.Sprite(projectileType,
                new Vector2(ox + projPos.x, oy + projPos.y), 2);
        }

    }

    static void DamageBlock(int index,int damage) {
        if(!blocks[index].alive) return;
        blocks[index].hp-=damage;
        if(blocks[index].hp<=0) {blocks[index].alive=false;score+=50;hitBlocks++;}
    }

    static void Blast(Vector2 center,int directBlock) {
        for(int i=0;i<blocks.Length;i++)
            if(i!=directBlock && blocks[i].alive && Vector2.Distance(center,blocks[i].rect.center)<68f) DamageBlock(i,1);
        for(int i=0;i<enemies.Length;i++)
            if(enemies[i].alive && Vector2.Distance(center,enemies[i].pos)<68f) {enemies[i].alive=false;score+=100;}
    }

    static void SettleTowers() {
        for(int tower=0;tower<enemies.Length;tower++) {
            float top=370;
            for(int b=0;b<blocks.Length;b++) {
                if(!blocks[b].alive || Mathf.Abs(blocks[b].rect.center.x-enemies[tower].pos.x)>1) continue;
                top-=blocks[b].rect.height;
                Rect rect=blocks[b].rect;rect.y=top;blocks[b].rect=rect;
            }
            enemies[tower].pos.y=top-18;
        }
    }

    public static void DrawPanel() {
        Text(new Rect(694,230,216,30),"Catapult controls",22,true);
        Text(new Rect(694,272,216,28),"Shots left: "+shotsLeft,20);
        Text(new Rect(694,302,216,28),"Score: "+score,20);
        if(won) return;
        string[] types={"fire","water","wind"};
        string[] labels={"Fire","Water","Wind"};
        for(int i=0;i<3;i++)
            if(Button(new Rect(688+i*76,342,72,42),labels[i],!projectileActive && !lost,projectileType==types[i]))
                projectileType=types[i];
        string power=projectileType=="fire"?"Fire breaks stone and blasts nearby targets."
            :projectileType=="water"?"Water pierces 2 timber blocks; stone stops it.":"Wind flies flat. Aim at exposed guardians.";
        Text(new Rect(694,394,216,48),power,18);
        if(lost) {
            if(Button(new Rect(694,450,216,48),"Retry this layout")) GenerateLevel(layoutSeed);
        } else if(Button(new Rect(694,450,216,48),projectileActive?"Flying...":"Launch",!projectileActive && hasAimTarget)) Fire(aimTarget);
        if(Button(new Rect(694,510,216,36),"Help",!projectileActive)) RequestHint();
        if(Button(new Rect(694,558,216,36),"New layout",!projectileActive)) {
            level++; GenerateLevel(Random.Range(1,int.MaxValue));
        }
    }

    public static void RequestHint() {
        hintText=hints[hintIndex++%hints.Length];
        showHint=true; feedback=hintText;
    }
}
}
