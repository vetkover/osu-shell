using osu.Framework.Testing;

namespace Charlotte.Game.Tests.Visual
{
    public abstract partial class CharlotteTestScene : TestScene
    {
        protected override ITestSceneTestRunner CreateRunner() => new CharlotteTestSceneTestRunner();

        private partial class CharlotteTestSceneTestRunner : CharlotteTestBase, ITestSceneTestRunner
        {
            private TestSceneTestRunner.TestRunner runner;

            protected override void LoadAsyncComplete()
            {
                base.LoadAsyncComplete();
                Add(runner = new TestSceneTestRunner.TestRunner());
            }

            public void RunTestBlocking(TestScene test) => runner.RunTestBlocking(test);
        }
    }
}
