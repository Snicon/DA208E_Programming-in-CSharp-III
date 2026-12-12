/* Sixten Peterson (AQ9300) 2026-12-13 */
using DA208E_Assignment_5_DuplicateFinder.Files;

namespace DA208E_Assignment_5_DuplicateFinderTest
{
    /// <summary>
    /// The MSTest testing projects testing class for DuplicateFinder.
    /// 
    /// I assume it is okay not to comment each test method since they should be self-descibing.
    /// </summary>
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
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);

            DuplicateFinder duplicateFinder = new();
            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo2.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo2.jpg", 97089, dateModified, dateCreated, "3EDBF3429C91A2174B78C048E40DD4B3FDFDF8751CF76335349BE47EC9A86107"),
                new("Assignment5HT26.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Assignment5HT26.pdf", 360556, dateModified, dateCreated, "88CB0E7D97B3AA1CB2E0D830C95998F9EC49F5EF2D49922A42D3FDBEB22C2DB7")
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
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            DuplicateFinder duplicateFinder = new();
            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo2.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo2.jpg", 97089, dateModified, dateCreated, "3EDBF3429C91A2174B78C048E40DD4B3FDFDF8751CF76335349BE47EC9A86107"),
                new("Assignment5HT26.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Assignment5HT26.pdf", 360556, dateModified, dateCreated, "88CB0E7D97B3AA1CB2E0D830C95998F9EC49F5EF2D49922A42D3FDBEB22C2DB7")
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

        [TestMethod]
        public async Task GroupDuplicateAsync_MatchingNameAndSize_FirstGroupOccurenceReturnedInOriginals()
        {
            // Arrange
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            FileSearchParams searchParams = new(CheckName: true, CheckSize: true);
            DuplicateFinder duplicateFinder = new();

            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\folder\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo2.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo2.jpg", 97089, dateModified, dateCreated, "3EDBF3429C91A2174B78C048E40DD4B3FDFDF8751CF76335349BE47EC9A86107"),
            };

            List<FileData> expected = new()
            {
                files[0]
            };

            // Act
            (List<FileData> originals, List<FileData> _) = await duplicateFinder.GroupDuplicatesAsync(files, searchParams);

            // Assert
            CollectionAssert.AreEqual(expected, originals);
        }

        [TestMethod]
        public async Task GroupDuplicateAsync_MatchingNameAndSize_RemainingGroupOccurencesReturnedInDuplicates()
        {
            // Arrange
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            FileSearchParams searchParams = new(CheckName: true, CheckSize: true);
            DuplicateFinder duplicateFinder = new();

            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\folder\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo2.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo2.jpg", 97089, dateModified, dateCreated, "3EDBF3429C91A2174B78C048E40DD4B3FDFDF8751CF76335349BE47EC9A86107"),
            };

            List<FileData> expected = new()
            {
                files[1]
            };

            // Act
            (List<FileData> _, List<FileData> duplicates) = await duplicateFinder.GroupDuplicatesAsync(files, searchParams);

            // Assert
            CollectionAssert.AreEqual(expected, duplicates);
        }

        [TestMethod]
        public async Task FindDuplicateAsync_FilteredExtensionsAndMatchingSize_ReturnsExpectedOriginals()
        {
            // Arrange
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            FileSearchParams searchParams = new(CheckSize: true);
            DuplicateFinder duplicateFinder = new();

            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo1_Copy.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1_Copy.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("PDFSameSizeAsPhoto1.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\PDFSameSizeAsPhoto1.pdf", 83730, dateModified, dateCreated, "3EDBF3429C91A2174B78C048E40DD4B3FDFDF8751CF76335349BE47EC9A86107"),
            };
            List<String> extensions = new()
            {
                ".jpg",
                ".png"
            };

            List<FileData> expected = new()
            {
                files[0]
            };

            // Act
            (List<FileData> originals, List<FileData> _) = await duplicateFinder.FindDuplicateAsync(files, extensions, searchParams);


            // Assert
            CollectionAssert.AreEqual(expected, originals);
        }

        [TestMethod]
        public async Task FindDuplicateAsync_FilteredExtensionsAndMatchingSize_ReturnsExpectedDuplicates()
        {
            // Arrange
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            FileSearchParams searchParams = new(CheckSize: true);
            DuplicateFinder duplicateFinder = new();

            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo1_Copy.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1_Copy.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("PDFSameSizeAsPhoto1.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\PDFSameSizeAsPhoto1.pdf", 83730, dateModified, dateCreated, "3EDBF3429C91A2174B78C048E40DD4B3FDFDF8751CF76335349BE47EC9A86107"),
            };
            List<String> extensions = new()
            {
                ".jpg",
                ".png"
            };

            List<FileData> expected = new()
            {
                files[1],
            };

            // Act
            (List<FileData> _, List<FileData> duplicates) = await duplicateFinder.FindDuplicateAsync(files, extensions, searchParams);


            // Assert
            CollectionAssert.AreEqual(expected, duplicates);
        }

    }
}
