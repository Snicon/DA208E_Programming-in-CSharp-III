/* Sixten Peterson (AQ9300) 2026-12-11 */
using System.IO;

namespace DA208E_Assignment_5_DuplicateFinder.Files
{
    /// <summary>
    /// Contains the bulk of the business logic of the application. FindDuplicateAsync is the entry-point. The rest of the methods are public helpers for testability.
    /// </summary>
    public class DuplicateFinder
    {
        /// <summary>
        /// Turns a list of files into two seperate lists, one containing original files and another containing duplicates. All while keeping search parameters and selected extensions in mind.
        /// </summary>
        /// <param name="fileData">The list of file data to filter by extension and group based on attributes.</param>
        /// <param name="extensions">The extensions to keep after filtering files by extensions as a list of strings</param>
        /// <param name="searchParams">The search parameters of attributes to group by as a FileSearchParam record</param>
        /// <returns>Tuple consisting of the original files list and the duplicate files list (Task)</returns>
        public async Task<(List<FileData> Originals, List<FileData> Duplicates)> FindDuplicateAsync(List<FileData> fileData, List<String> extensions, FileSearchParams searchParams)
        {
            List<FileData> filteredFileData = await FilterByExtensionsAsync(fileData, extensions); // Filter file data to only consist of the wanted file types
            
            return await GroupDuplicatesAsync(filteredFileData, searchParams); // Returned the grouped filtered data
        }

        /// <summary>
        /// Filters the provided file data and only keeps the wanted extensions that are provided as a list of strings. For example [".png", ".jpg"]
        /// </summary>
        /// <param name="files">The file data as a list of FileData</param>
        /// <param name="extensions">The extensions ot keep after filtering as a list of strings (".png", ".jpg", etc, or "*.*" for all files)</param>
        /// <returns></returns>
        public async Task<List<FileData>> FilterByExtensionsAsync(List<FileData> files, List<String> extensions)
        {
            return await Task.Run(() =>
            {
                // Early return if the list is null, doesn't contain any data or containts "*.*"
                if (extensions == null || !extensions.Any() || extensions.Contains("*.*")) // No need to filter if all files are selected.
                {
                    return files;
                }

                // Using LINQ to make a new list of files that should be kept after filtering
                return files.Where(file => extensions.Any(extension => string.Equals(Path.GetExtension(file.FileName), extension, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            });
        }

        /// <summary>
        /// Groups duplicate files like the example image in the assignment. Uses the FileSerachParams record to determine which attributes to group by.
        /// </summary>
        /// <param name="files">The file data that is to be grouped as a list of FileData</param>
        /// <param name="searchParams">The attributes to group by as a FileSearchParams record</param>
        /// <returns>Tuple consisting of the original files list and the duplicate files list (Task)</returns>
        public async Task<(List<FileData> Originals, List<FileData> Duplicates)> GroupDuplicatesAsync(List<FileData> files, FileSearchParams searchParams)
        {
            return await Task.Run(() =>
            {
                var duplicateGroups = files.GroupBy(file => new
                {
                    Name = searchParams.CheckName ? file.FileName.ToLowerInvariant() : null,
                    DateModified = searchParams.CheckModified ? file.DateModified : (DateTime?) null,
                    DateCreated = searchParams.CheckCreated ? file.DateCreated : (DateTime?) null,
                    Size = searchParams.CheckSize ? file.FileSize : (long?)null,
                    Hash = searchParams.CheckHash ? file.Hash : null,
                })
                .Where(group => group.Count() > 1);

                List<FileData> originals = new();
                List<FileData> duplicates = new();

                foreach (var group in duplicateGroups)
                {
                    originals.Add(group.First()); // The first file in the list is considered the original
                    duplicates.AddRange(group.Skip(1)); // The rest are considered duplicates
                }

                return (originals, duplicates);
            });
        }
    }
}
