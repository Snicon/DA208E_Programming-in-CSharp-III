/* Sixten Peterson (AQ9300) 2026-12-13 */
using DA208E_Assignment_5_DuplicateFinder.Files;

namespace DA208E_Assignment_5_DuplicateFinderXUnitTest
{
    /// <summary>
    /// The xUnit testing projects testing class for DuplicateFinder.
    /// 
    /// I assume it is okay not to comment each test method since they should be self-descibing.
    /// </summary>
    public class DuplicateFinderTests
    {
        [Fact]
        public async Task FilterByExtensionsAsync_RemoveJpgFiles_OnlyPdfFilesKept()
        {
            // Arrange
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);

            DuplicateFinder duplicateFinder = new();

            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo2.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo2.jpg", 97089, dateModified, dateCreated, "3EDBF3429C91A2174B78C048E40DD4B3FDFDF8751CF76335349BE47EC9A86107"),
                new("Assignment5HT26.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Assignment5HT26.pdf", 360556, dateModified, dateCreated, "88CB0E7D97B3AA1CB2E0D830C95998F9EC49F5EF2D49922A42D3FDBEB22C2DB7")
            };

            List<string> extensions = new()
            {
                ".pdf"
            };

            List<FileData> expected = new()
            {
                files[2]
            };

            // Act
            List<FileData> filtered = await duplicateFinder.FilterByExtensionsAsync(files, extensions);

            // Assert
            Assert.Equal(expected, filtered);
        }

        [Fact]
        public async Task GroupDuplicatesAsync_MatchingHash_ReturnsExpectedDuplicate()
        {
            // Arrange
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);

            DuplicateFinder duplicateFinder = new();

            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\folder\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Assignment5HT26.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Assignment5HT26.pdf", 360556, dateModified, dateCreated, "88CB0E7D97B3AA1CB2E0D830C95998F9EC49F5EF2D49922A42D3FDBEB22C2DB7")
            };

            FileSearchParams searchParams = new(CheckHash: true);
            List<FileData> expected = new()
            {
                files[1]
            };

            // Act
            (List<FileData> _, List<FileData> duplicates) = await duplicateFinder.GroupDuplicatesAsync(files, searchParams);
        
            // Assert
            Assert.Equal(expected, duplicates);
        }

        [Fact]
        public async Task FindDuplicateAsync_NoDuplicatesFound_ReturnsEmptyList()
        {
            // Arrange
            DateTime dateModified = new(2026, 12, 06, 12, 32, 0);
            DateTime dateCreated = new(2026, 11, 26, 22, 28, 0);

            DuplicateFinder duplicateFinder = new();
            List<FileData> files = new()
            {
                new("Photo1.jpg", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Photo1.jpg", 83730, dateModified, dateCreated, "B1EA52FC811ACB1B4DF4DD3637A7148F2653F5D457643BA585E93692B4FC346A"),
                new("Assignment5HT26.pdf", "C:\\Users\\Sixten Peterson\\Development\\testing_files\\Assignment5HT26.pdf", 360556, dateModified, dateCreated, "88CB0E7D97B3AA1CB2E0D830C95998F9EC49F5EF2D49922A42D3FDBEB22C2DB7")
            };

            List<string> extensions = new() { ".jpg" };
            FileSearchParams searchParams = new(CheckSize: true, CheckName: true, CheckHash: true);

            // Act
            (List<FileData> originals, List<FileData> duplicates) = await duplicateFinder.FindDuplicateAsync(files, extensions, searchParams);

            // Assert
            Assert.Equal((0, 0), (originals.Count, originals.Count)); // Both lists should be empty given that there are no duplicates
        }
    }
}
