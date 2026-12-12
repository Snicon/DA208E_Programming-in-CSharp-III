/* Sixten Peterson (AQ9300) 2026-12-12 */
using System.IO;
using System.Security.Cryptography;
using System.Windows;

namespace DA208E_Assignment_5_DuplicateFinder.Files
{
    /// <summary>
    /// Handles everything files, which in this case means getting files, computing file hashes and deleting files.
    /// </summary>
    public static class FileManager
    {
        /// <summary>
        /// Gets files within a path and compiles a list of FileData objects which is returned
        /// </summary>
        /// <param name="path">The path to the folder to get files in</param>
        /// <returns>The list of FileData objects representing each file in the specified folder path</returns>
        public static async Task<List<FileData>> GetFilesAsync(string path)
        {
            return await Task.Run(async () =>
            {
                List<FileData> fileList = new();

                // Validating file path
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
                    MessageBox.Show("Something went wrong while attmepting to get files: " + exception.Message, "Whoops!");
                }

                return fileList;
            });
        }

        /// <summary>
        /// Computes the hash (SHA256) of the file in the specified path and returns it as a Hex String.
        /// 
        /// Note: The following lines of code are heavily inspired from the Cryptography chapter (ch. 20) in C# 12 in a Nutshell (can't cite pages because learning.oreilly.com doesn't show them in their e-book service)
        /// Note to self: https://learning.oreilly.com/library/view/c-12-in/9781098147433/ch20.html#hashing
        /// </summary>
        /// <param name="path">The path of the file to calculate hash for</param>
        /// <returns>The SHA256 hash of the given file as a Hex String</returns>
        public static async Task<string> ComputeFileHashAsync(string path)
        {
            using (Stream fs = File.OpenRead(path))
            {
                byte[] hash;
                hash = await SHA256.Create().ComputeHashAsync(fs);
                return Convert.ToHexString(hash);
            }
        }

        /// <summary>
        /// Attempts to delete each file specified in the provided list of FileData.
        /// </summary>
        /// <param name="filesToDelete">The list of files to delete as a list of FileData objects</param>
        /// <returns>The count of files deleted, or -1 if an exception occured</returns>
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
                    catch (Exception)
                    {
                        return -1; // -1 to indicate something went wrong.
                    }
                }

                return deletedCount;
            });
        }
    }
}
