/* Sixten Peterson (AQ9300) 2026-11-26 */
namespace DA208E_Assignment_5_DuplicateFinder.Files
{
    /// <summary>
    /// A data model of a file. Essentialy a representation of a file consisting of any data of interest for our application, such as, FileName, FilePath, FileSize and DateModified, etc.
    /// </summary>
    public class FileData
    {
        #region Properties
        public String FileName { get; set; }
        public String FilePath { get; set; }
        public long FileSize { get; set; }
        public DateTime DateModified { get; set; }
        public DateTime DateCreated { get; set; }
        public string Hash { get; set; }
        #endregion

        #region Constructor
        public FileData(string fileName, string filePath, long fileSize, DateTime dateModified, DateTime dateCreated, string hash)
        {
            FileName = fileName;
            FilePath = filePath;
            FileSize = fileSize;
            DateModified = dateModified;
            DateCreated = dateCreated;
            Hash = hash;
        }
        #endregion
    }
}
