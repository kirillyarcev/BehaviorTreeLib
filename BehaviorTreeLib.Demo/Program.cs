using BehaviorTreeLib.Demo.AI;
using BehaviorTreeLib.Demo.World;

GameWorld world = new GameWorld();
GuardAI guard = new GuardAI(world);

Console.WriteLine("=== GuardAI ===");

for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"\n--- Шаг {i + 1} ---");
    guard.Tick();
}

Console.WriteLine("\n=== Обнаружение врага ===");

world.IsEnemyVisible = true;

for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"\n--- Шаг {i + 1} ---");
    guard.Tick();
}

Console.WriteLine("\n=== Конец симуляции ===");