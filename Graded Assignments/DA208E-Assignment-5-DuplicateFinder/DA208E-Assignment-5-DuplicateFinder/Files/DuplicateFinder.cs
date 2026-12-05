using System;
using System.IO;
using System.Windows.Documents;

namespace DA208E_Assignment_5_DuplicateFinder.Files
{
    public class DuplicateFinder
    {
        public async Task<(List<FileData> Originals, List<FileData> Duplicates)> FindDuplicateAsync(string path, List<String> extensions, bool checkModified, bool checkName, bool checkSize, bool checkCreated, bool checkHash)
        {
            List<FileData> allFileData = await FileManager.GetFilesAsync(path);
            List<FileData> filteredFileData = await FilterByExtensionsAsync(allFileData, extensions);
            
            return await GroupDuplicatesAsync(filteredFileData, checkModified, checkName, checkSize, checkCreated, checkHash);
        }

        public async Task<List<FileData>> FilterByExtensionsAsync(List<FileData> files, List<String> extensions)
        {
            return await Task.Run(() =>
            {
                if (extensions == null || !extensions.Any() || extensions.Contains("*.*")) // No need to filter if all files are selected.
                {
                    return files;
                }

                return files.Where(file => extensions.Any(extension => string.Equals(Path.GetExtension(file.FileName), extension, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            });
        }

        public async Task<(List<FileData> Originals, List<FileData> Duplicates)> GroupDuplicatesAsync(List<FileData> files, bool checkModified, bool checkName, bool checkSize, bool checkCreated, bool checkHash)
        {
            return await Task.Run(() =>
            {
                var duplicateGroups = files.GroupBy(file => new
                {
                    Name = checkName ? file.FileName.ToLowerInvariant() : null,
                    DateModified = checkModified ? file.DateModified : (DateTime?) null,
                    DateCreated = checkCreated ? file.DateCreated : (DateTime?) null,
                    Size = checkSize ? file.FileSize : (long?)null,
                    Hash = checkHash ? file.Hash : null,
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
