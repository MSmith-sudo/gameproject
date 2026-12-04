using UnityEngine;
namespace BuriedShardsAdventure
{
    public static class LivingLayout
    {
        public struct Coin
        {
            public Vector2 Feet; public CoinKind Kind;
            public Coin(float x, float y, CoinKind kind = CoinKind.One) { Feet = new Vector2(x,y); Kind = kind; }
        }
        public static readonly Coin[] Coins = {
            new Coin(-7,0), new Coin(-5,0), new Coin(-3,0), new Coin(0,0), new Coin(3,0),
            new Coin(-6,1.8f), new Coin(-4.5f,1.8f), new Coin(-2,3.6f), new Coin(0,3.6f),
            new Coin(1.1f,5.4f), new Coin(4,5.4f), new Coin(6.5f,5.4f), new Coin(6,9.1f),
            new Coin(8,9.1f), new Coin(1.5f,10.9f), new Coin(3.5f,10.9f), new Coin(-3,12.7f),
            new Coin(-1,12.7f), new Coin(-5.6f,14.5f), new Coin(-8.7f,14.5f),
            new Coin(-9,18.3f), new Coin(-7,18.3f), new Coin(-4.7f,20.1f), new Coin(0.5f,21.9f),
            new Coin(-8.7f,0,CoinKind.Star), new Coin(-1,3.6f,CoinKind.Star),
            new Coin(7,9.1f,CoinKind.Star), new Coin(-4,14.5f,CoinKind.Star), new Coin(-8,18.3f,CoinKind.Star),
            new Coin(6.8f,0,CoinKind.Heart), new Coin(7.9f,5.4f,CoinKind.Heart),
            new Coin(-9.5f,14.5f,CoinKind.Heart), new Coin(3.7f,21.9f,CoinKind.Heart)
        };
        public static readonly Vector2[] Shards = {
            new Vector2(-6,0), new Vector2(-1,3.6f), new Vector2(7.4f,5.4f),
            new Vector2(2.5f,10.9f), new Vector2(-4,14.5f), new Vector2(2,21.9f)
        };
        public struct Enemy
        {
            public EnemyKind Kind; public float Left, Right, Floor;
            public Enemy(EnemyKind kind,float left,float right,float floor) { Kind=kind; Left=left; Right=right; Floor=floor; }
        }
        public static readonly Enemy[] Enemies = {
            new Enemy(EnemyKind.Tree,-1.5f,1.2f,0), new Enemy(EnemyKind.Lantern,3.5f,6.2f,0),
            new Enemy(EnemyKind.Lantern,2.5f,5.5f,5.4f), new Enemy(EnemyKind.Tree,7.4f,7.8f,5.4f),
            new Enemy(EnemyKind.Lantern,-7.5f,-5.3f,14.5f), new Enemy(EnemyKind.Tree,-3.4f,-2.6f,20.1f)
        };
    }
}
