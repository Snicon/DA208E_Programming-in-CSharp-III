using DA208E_Assignment_5_DuplicateFinder.Files;

namespace DA208E_Assignment_5_DuplicateFinderTest
{
    // TODO: Update tests to work with the new functionality

    [TestClass]
    public sealed class DuplicateFinderTests
    {
        // Note to self from p.8 in Unit Testing in C# lecture slides:
        // MethodName_Scenario_ExpectedResult()
        // Triple A -> Arrange, Act, Assert

        [TestMethod]
        public async Task FilterByExtensionAsync_AllFilesShouldBeKept_AllFilesKept()
        {
            // Arrange
            DateTime date = new(2026, 11, 26, 22, 28, 0);
            DuplicateFinder duplicateFinder = new();
            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, date),
                new("Photo2.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo2.jpg", 97089, date),
                new("Assignment5HT26.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Assignment5HT26.pdf", 360556, date)
            };
            List<String> extensions = new()
            {
                ".jpg",
                ".pdf"
            };

            // Act
            List<FileData> filteredExtensions = await duplicateFinder.FilterByExtensionsAsync(files, extensions);

            // Assert
            CollectionAssert.AreEqual(files, filteredExtensions);
        }

        [TestMethod]
        public async Task FilterByExtensionAsync_RemovePdfFiles_OnlyJpgFilesKept()
        {
            // Arrange
            DateTime date = new(2026, 11, 26, 22, 28, 0);
            DuplicateFinder duplicateFinder = new();
            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, date),
                new("Photo2.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo2.jpg", 97089, date),
                new("Assignment5HT26.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Assignment5HT26.pdf", 360556, date)
            };
            List<String> extensions = new()
            {
                ".jpg"
            };
            List<FileData> expected_files = new()
            {
                files[0],
                files[1]
            };

            // Act
            List<FileData> filteredExtensions = await duplicateFinder.FilterByExtensionsAsync(files, extensions);

            // Assert
            CollectionAssert.AreEqual(expected_files, filteredExtensions);
        }
    }
}
