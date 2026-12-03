using System;
using NUnit.Framework;
using TheFirstKing.Editor.Art;

namespace TheFirstKing.Tests.EditMode.Editor
{
    public sealed class ArtPathsTests
    {
        [Test]
        public void ToAssetPath_PathFromTheArtFolder_PutsItInsideTheArtFolder()
        {
            Assert.That(ArtPaths.ToAssetPath("Units/Player/portugues_soldado.png"),
                Is.EqualTo("Assets/_Project/Art/Units/Player/portugues_soldado.png"));
        }

        [Test]
        public void ToAssetPath_WindowsSeparatorsAndSpaces_AreTidied()
        {
            Assert.That(ArtPaths.ToAssetPath(@"  Units\Enemy\mouro_soldado.PNG "),
                Is.EqualTo("Assets/_Project/Art/Units/Enemy/mouro_soldado.PNG"));
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase(null)]
        [TestCase("/Units/Player/a.png")]
        [TestCase("C:/Arte/a.png")]
        [TestCase("Units/../Player/a.png")]
        [TestCase("Units//a.png")]
        [TestCase("Units/Player/a.jpg")]
        [TestCase("Units/Player/a")]
        public void ToAssetPath_InvalidPath_ThrowsArgument(string path)
        {
            Assert.Throws<ArgumentException>(() => ArtPaths.ToAssetPath(path));
        }

        [Test]
        public void TryToAssetPath_InvalidPath_SaysWhatIsWrong()
        {
            bool isValid = ArtPaths.TryToAssetPath("Units/Player/a.jpg", out string assetPath, out string problem);

            Assert.That(isValid, Is.False);
            Assert.That(assetPath, Is.Null);
            Assert.That(problem, Does.Contain(".png"));
        }

        [Test]
        public void TryToAssetPath_ValidPath_HasNoProblem()
        {
            bool isValid = ArtPaths.TryToAssetPath("Village/quartel.png", out string assetPath, out string problem);

            Assert.That(isValid, Is.True);
            Assert.That(assetPath, Is.EqualTo("Assets/_Project/Art/Village/quartel.png"));
            Assert.That(problem, Is.Null);
        }
    }
}
