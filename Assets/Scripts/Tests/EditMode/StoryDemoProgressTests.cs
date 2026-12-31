using LaserTrace.Core;
using NUnit.Framework;

namespace LaserTrace.Tests
{
    public class StoryDemoProgressTests
    {
        [Test]
        public void DemoSeen_PersistsAcrossSaves_AndResetsWithANewStory()
        {
            var store = new InMemoryProgressStore();
            var progress = new GameProgress(TestUtil.Catalog, store);
            Assert.IsFalse(progress.HasSeenStoryDemo("HB1"));
            Assert.IsTrue(progress.MarkStoryDemoSeen("HB1"));
            Assert.IsFalse(progress.MarkStoryDemoSeen("HB1"), "only new the first time");

            var reloaded = new GameProgress(TestUtil.Catalog, store);
            Assert.IsTrue(reloaded.HasSeenStoryDemo("HB1"));
            Assert.IsFalse(reloaded.HasSeenStoryDemo("C0"));

            reloaded.StartNewStory();
            Assert.IsFalse(reloaded.HasSeenStoryDemo("HB1"), "a new story replays the intro demos");
        }
    }
}

