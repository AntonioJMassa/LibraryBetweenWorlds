using NUnit.Framework;
using LBW.Core;

namespace LBW.Tests
{
    public sealed class RouterTests
    {
        [Test]
        public void Start_RoutesTo_Title()
        {
            var r = new Router();
            AppState? observed = null;
            r.OnStateChanged += s => observed = s;

            r.Start();

            Assert.That(observed, Is.EqualTo(AppState.Title));
        }

        [Test]
        public void Play_FromTitle_RoutesTo_LevelSelect()
        {
            var r = new Router();
            r.Start();

            AppState? observed = null;
            r.OnStateChanged += s => observed = s;

            r.GoTo(AppState.LevelSelect);

            Assert.That(observed, Is.EqualTo(AppState.LevelSelect));
            Assert.That(r.State, Is.EqualTo(AppState.LevelSelect));
        }

        [Test]
        public void FinishLevel_RoutesTo_Results()
        {
            var r = new Router();
            r.GoTo(AppState.Game);
            r.GoTo(AppState.Results);

            Assert.That(r.State, Is.EqualTo(AppState.Results));
        }
    }
}