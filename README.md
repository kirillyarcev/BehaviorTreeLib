# BehaviorTreeLib

Кросс-платформенная библиотека на C# для построения деревьев поведения (Behavior Trees) и управления автономными агентами: NPC, роботами и другими игровыми или моделируемыми объектами.

Библиотека предназначена для повторного использования в .NET-приложениях и Unity. Она реализована на **.NET Standard 2.1** и не имеет внешних зависимостей.

## Возможности

- Базовая модель узлов дерева поведения: `Node` и `NodeStatus`.
- Композитные узлы `Sequence` и `Selector` для построения логики из нескольких дочерних узлов.
- Декораторы `Inverter`, `Repeat` и `Cooldown`.
- Базовые классы пользовательских действий и условий: `ActionNode` и `ConditionNode`.
- `Blackboard` — общее хранилище данных узлов на основе `Dictionary<string, object>`.
- Демонстрационное консольное приложение GuardAI.
- Демонстрационный Unity-проект.

## Архитектура

Исходный код разделён на следующие части:

| Раздел | Назначение |
|---|---|
| `Core` | Базовый класс `Node` и перечисление `NodeStatus` |
| `Composite` | Композитные узлы `Composite`, `Sequence`, `Selector` |
| `Decorator` | Декораторы `Inverter`, `Repeat`, `Cooldown` |
| `Leaf` | Базовые классы `ActionNode` и `ConditionNode` |
| `Blackboard` | Общее хранилище данных `Blackboard` |

### Результаты выполнения узлов

Каждый узел возвращает одно из трёх значений `NodeStatus`:

- `Success` — узел успешно завершил выполнение.
- `Failure` — узел завершился неудачей.
- `Running` — выполнение узла ещё продолжается.

### Композитные узлы

- **Sequence** — выполняет дочерние узлы по порядку. Возвращает `Failure` при первой неудаче, `Running` при незавершённом дочернем узле и `Success`, если все дочерние узлы завершились успешно.
- **Selector** — проверяет дочерние узлы по порядку. Возвращает `Success` при первом успешном узле, `Running` при незавершённом узле и `Failure`, если все дочерние узлы завершились неудачей.

Дочерние узлы добавляются методом `AddChild()`, который возвращает текущий композитный узел.

### Декораторы

- **Inverter** — меняет местами результаты `Success` и `Failure`; `Running` оставляет без изменений.
- **Repeat** — повторяет выполнение дочернего узла заданное количество раз.
- **Cooldown** — ограничивает частоту выполнения дочернего узла с помощью временного интервала, заданного в секундах.

### Blackboard

`Blackboard` позволяет обмениваться данными между узлами дерева:

- `Set<T>(string key, T value)` — сохранить значение.
- `Get<T>(string key)` — получить значение по ключу.

## Пример использования

Для создания собственного действия нужно унаследоваться от `ActionNode` и реализовать метод `Tick()`.

```csharp
using System;
using BehaviorTreeLib.Core;
using BehaviorTreeLib.Leaf;
using BehaviorTreeLib.Composite;

public class LogAction : ActionNode
{
    private readonly string _message;

    public LogAction(string message)
    {
        _message = message;
    }

    public override NodeStatus Tick()
    {
        Console.WriteLine(_message);
        return NodeStatus.Success;
    }
}

public static class Program
{
    public static void Main()
    {
        var sequence = new Sequence();
        sequence.AddChild(new LogAction("Проверка условий"));
        sequence.AddChild(new LogAction("Выполнение действия"));

        var root = new Selector();
        root.AddChild(sequence);
        root.AddChild(new LogAction("Резервное действие"));

        NodeStatus result = root.Tick();
        Console.WriteLine($"Результат дерева: {result}");
    }
}
```

Дерево строится из экземпляров узлов библиотеки и пользовательских классов. Для выполнения дерева вызывается `Tick()` у корневого узла.

### Использование Blackboard

```csharp
using BehaviorTreeLib.Blackboard;

var blackboard = new Blackboard();

blackboard.Set<int>("Health", 100);
int health = blackboard.Get<int>("Health");
```

## Структура репозитория

- `BehaviorTreeLib/` — библиотека классов.
- `BehaviorTreeLib.Tests/` — модульные тесты на xUnit.
- `BehaviorTreeLib.Demo/` — консольное приложение GuardAI.
- `UnityDemo/` — проект Unity с демонстрационной сценой.

## Сборка и запуск

Для сборки библиотеки и запуска тестов необходим установленный .NET SDK.

Из корневой директории репозитория выполните:

```bash
dotnet build BehaviorTreeLib/BehaviorTreeLib.csproj
dotnet test BehaviorTreeLib.Tests/BehaviorTreeLib.Tests.csproj
dotnet run --project BehaviorTreeLib.Demo/BehaviorTreeLib.Demo.csproj
```

Библиотека собирается для `.NET Standard 2.1`. Проекты тестов и консольного примера используют .NET 10.

## Подключение к Unity

В репозитории находится готовый проект `UnityDemo`, в котором библиотека подключена как DLL.

Чтобы подключить библиотеку к другому Unity-проекту:

1. Соберите проект `BehaviorTreeLib` с целевой платформой `.NET Standard 2.1`.
2. Найдите собранный файл `BehaviorTreeLib.dll` в каталоге `BehaviorTreeLib/bin/Release/netstandard2.1/`.
3. Скопируйте DLL в каталог `Assets/Plugins/` Unity-проекта.
4. В C#-скриптах Unity подключите необходимые пространства имён, например `BehaviorTreeLib.Core` и `BehaviorTreeLib.Composite`.
5. Создайте собственные узлы, унаследованные от `ActionNode` или `ConditionNode`, и собирайте из них дерево поведения.

Unity-специфичные узлы (например, перемещение, проверка дистанции и атака) относятся к коду Unity-проекта, а не к ядру библиотеки.

## Демонстрационные проекты

### Консольное приложение GuardAI

Консольная демонстрация показывает дерево поведения стражника. В зависимости от состояния игрового мира стражник патрулирует, обнаруживает врага, выполняет атаку и возвращается на пост. Действия выводятся в консоль.

### Unity Demo

Unity-сцена демонстрирует использование DLL для управления NPC: патрулирование, обнаружение врага, преследование и атаку. Поведение реализуется Unity-специфичными узлами без изменения исходного кода библиотеки.

## Тестирование

Для проверки библиотеки используется **xUnit**. Тесты охватывают композитные узлы, декораторы и Blackboard, включая основные результаты выполнения (`Success`, `Failure`, `Running`), пустые списки дочерних узлов и обработку недопустимых аргументов.

## Технологии

- C#
- .NET Standard 2.1
- .NET 10 — тесты и консольное демо
- xUnit
- Unity

## Репозиторий

[https://github.com/kirillyarcev/BehaviorTreeLib](https://github.com/kirillyarcev/BehaviorTreeLib)
