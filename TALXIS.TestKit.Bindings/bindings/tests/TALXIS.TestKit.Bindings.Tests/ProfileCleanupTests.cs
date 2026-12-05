namespace TALXIS.TestKit.Bindings.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Configuration;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using TALXIS.TestKit.Bindings.Configuration;
    using TALXIS.TestKit.Bindings.Hooks;

    /// <summary>
    /// Deleting the browser profiles after a scenario while a browser that is still exiting keeps a file of them locked.
    /// </summary>
    [TestClass]
    public class ProfileCleanupTests
    {
        private string basePath = null!;

        [TestInitialize]
        public void CreateBasePath()
        {
            this.basePath = Path.Combine(Path.GetTempPath(), $"profile-cleanup-{Guid.NewGuid()}");
        }

        [TestCleanup]
        public void DeleteBasePath()
        {
            SetField("testConfig", null);
            Directory.Delete(this.basePath, true);
        }

        [TestMethod]
        public void DoesNotFailTheScenarioWhenATemporaryProfileStaysLocked()
        {
            SetField("testConfig", new TestConfiguration(new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?> { ["ProfilesBasePath"] = this.basePath })
                .Build()));
            var profile = Path.Combine(this.basePath, "profiles", "TempProfiles", Guid.NewGuid().ToString());

            using (Lock(profile))
            {
                AfterScenarioHooks.DisposeTempProfiles();
            }
        }

        [TestMethod]
        public void DeletesTheProfileOnceTheBrowserReleasesItsFiles()
        {
            var profile = Path.Combine(this.basePath, "profiles", "TempProfiles", Guid.NewGuid().ToString());
            var file = Lock(profile);
            var firstFile = Path.Combine(profile, "First Run");
            File.WriteAllText(firstFile, string.Empty);
            SetField("currentProfileDirectory", profile);

            // The browser releases the file once the first attempt to delete the profile got past the files before it.
            var release = Task.Run(() =>
            {
                SpinWait.SpinUntil(() => !File.Exists(firstFile), TimeSpan.FromSeconds(30));
                file.Dispose();
            });
            Browser.Quit();
            release.Wait();

            Assert.IsFalse(Directory.Exists(profile));
        }

        // A file of the profile held open the way an exiting browser holds it.
        private static FileStream Lock(string profile)
        {
            Directory.CreateDirectory(profile);

            return new FileStream(Path.Combine(profile, "visual_model_desktop.tflite"), FileMode.Create, FileAccess.ReadWrite, FileShare.None);
        }

        private static void SetField(string name, object? value) =>
            typeof(PowerAppsStepDefiner).GetField(name, BindingFlags.NonPublic | BindingFlags.Static)!.SetValue(null, value);

        private abstract class Browser : PowerAppsStepDefiner
        {
            public static new void Quit() => PowerAppsStepDefiner.Quit();
        }
    }
}
