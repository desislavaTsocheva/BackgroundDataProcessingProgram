using DataBackgroundProcessing.Models;

namespace DataBackgroundProcessing.Tests
{
    public class StateGroupingAndSummingTest
    {
        [Fact]
        public void Test_StateGroupingAndSumming()
        {
            var features = new List<Feature>
        {
            new Feature { attributes = new Attributes { STATE_NAME = "TestState", POPULATION = 100 } },
            new Feature { attributes = new Attributes { STATE_NAME = "TestState", POPULATION = 200 } },
            new Feature { attributes = new Attributes { STATE_NAME = "Other", POPULATION = 50 } }
        };

            var result = features
                .GroupBy(f => f.attributes.STATE_NAME)
                .Select(g => new { State = g.Key, Total = g.Sum(f => f.attributes.POPULATION ?? 0) })
                .ToList();

            Assert.Equal(2, result.Count);
            Assert.Equal(300, result.First(r => r.State == "TestState").Total);
        }
    }
}