using System;
using System.Collections.Generic;
using BlackboardStore = BehaviorTreeLib.Blackboard.Blackboard;
using Xunit;

namespace BehaviorTreeLib.Tests
{
    public class BlackboardTests
    {
        [Fact]
        public void SetAndGet_ReturnsStoredValue()
        {
            BlackboardStore blackboard = new BlackboardStore();

            blackboard.Set("Health", 100);

            Assert.Equal(100, blackboard.Get<int>("Health"));
        }

        [Fact]
        public void SetAndGet_DifferentTypes()
        {
            BlackboardStore blackboard = new BlackboardStore();

            blackboard.Set("Health", 100);
            blackboard.Set("IsEnemyVisible", true);
            blackboard.Set("EnemyName", "Goblin");

            Assert.Equal(100, blackboard.Get<int>("Health"));
            Assert.True(blackboard.Get<bool>("IsEnemyVisible"));
            Assert.Equal("Goblin", blackboard.Get<string>("EnemyName"));
        }

        [Fact]
        public void Set_ExistingKey_OverwritesValue()
        {
            BlackboardStore blackboard = new BlackboardStore();

            blackboard.Set("Health", 100);
            blackboard.Set("Health", 50);

            Assert.Equal(50, blackboard.Get<int>("Health"));
        }

        [Fact]
        public void Set_NullKey_ThrowsArgumentNullException()
        {
            BlackboardStore blackboard = new BlackboardStore();

            Assert.Throws<ArgumentNullException>(() =>
            {
                blackboard.Set<int>(null!, 100);
            });
        }

        [Fact]
        public void Set_NullValue_ThrowsArgumentNullException()
        {
            BlackboardStore blackboard = new BlackboardStore();

            Assert.Throws<ArgumentNullException>(() =>
            {
                blackboard.Set<string>("Name", null!);
            });
        }

        [Fact]
        public void Get_NullKey_ThrowsArgumentNullException()
        {
            BlackboardStore blackboard = new BlackboardStore();

            Assert.Throws<ArgumentNullException>(() =>
            {
                blackboard.Get<int>(null!);
            });
        }

        [Fact]
        public void Get_MissingKey_ThrowsKeyNotFoundException()
        {
            BlackboardStore blackboard = new BlackboardStore();

            Assert.Throws<KeyNotFoundException>(() =>
            {
                blackboard.Get<int>("Unknown");
            });
        }

        [Fact]
        public void Get_WrongType_ThrowsInvalidCastException()
        {
            BlackboardStore blackboard = new BlackboardStore();

            blackboard.Set("Health", 100);

            Assert.Throws<InvalidCastException>(() =>
            {
                blackboard.Get<string>("Health");
            });
        }
    }
}
