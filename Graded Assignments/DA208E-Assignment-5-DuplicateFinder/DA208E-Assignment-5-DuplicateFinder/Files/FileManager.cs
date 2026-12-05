using System.IO;
using System.Security.Cryptography;

namespace DA208E_Assignment_5_DuplicateFinder.Files
{
    internal static class FileManager
    {
        public static async Task<List<FileData>> GetFilesAsync(string path)
        {
            return await Task.Run(async () =>
            {
                List<FileData> fileList = new();

                // Validating file path,
                if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
                {
                    return fileList; // Returning empty list since file path is invalid
                }

                try
                {
                    DirectoryInfo dirInfo = new(path);

                    FileInfo[] files = dirInfo.GetFiles("*", SearchOption.AllDirectories);

                    foreach (FileInfo file in files)
                    {
                        string hash = await ComputeFileHashAsync(file.FullName);
                        fileList.Add(new(file.Name, file.FullName, file.Length, file.LastWriteTime, file.CreationTime, hash));
                    }
                }
                catch (Exception exception)
                {
                    // TODO: handle exception in some way
                }

                return fileList;
            });
        }

        public static async Task<string> ComputeFileHashAsync(string path)
        {
            // Note: The following lines are heavily inspired from the Cryptography chapter (ch. 20) in C# 12 in a Nutshell (can't cite pages because learning.oreilly.com doesn't show them in their e-book service)
            // Note to self: https://learning.oreilly.com/library/view/c-12-in/9781098147433/ch20.html#hashing

            using (Stream fs = File.OpenRead(path))
            {
                byte[] hash;
                hash = await SHA256.Create().ComputeHashAsync(fs);
                return Convert.ToHexString(hash);
            }
        }

        public static async Task<int> DeleteFilesAsync(List<FileData> filesToDelete)
        {
            return await Task.Run(() =>
            {
                int deletedCount = 0;

                foreach (FileData file in filesToDelete) 
                {
                    try
                    {
                        if (File.Exists(file.FilePath))
                        {
                            File.Delete(file.FilePath);
                            deletedCount++;
                        }
                    }
                    catch (Exception exception)
                    {
                        return -1; // -1 to indicate something went wrong.
                    }
                }

                return deletedCount;
            });
        }
    }
}
