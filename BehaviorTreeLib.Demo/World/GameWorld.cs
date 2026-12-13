namespace BehaviorTreeLib.Demo.World
{
    public class GameWorld
    {
        public bool IsEnemyVisible { get; set; } = false;
        public float EnemyDistance { get; set; } = 100f;
        public int EnemyHealth { get; set; } = 100;
        public bool IsAtPost { get; set; } = true;
    }
}