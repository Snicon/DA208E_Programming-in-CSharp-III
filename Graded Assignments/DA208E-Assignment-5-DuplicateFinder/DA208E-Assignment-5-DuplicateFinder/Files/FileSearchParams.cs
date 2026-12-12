/* Sixten Peterson (AQ9300) 2026-12-11 */
namespace DA208E_Assignment_5_DuplicateFinder.Files
{
    /// <summary>
    /// A simple record used to avoid code smells by having loads of bool parameters in methods.
    /// </summary>
    /// <param name="CheckModified">Wheter to check for duplicate modified date</param>
    /// <param name="CheckName">Wheter to check for duplicate names</param>
    /// <param name="CheckSize">Wheter to check for duplicate size</param>
    /// <param name="CheckCreated">Wheter to check for duplicate created date</param>
    /// <param name="CheckHash">Wheter to check for duplicate hash</param>
    public record FileSearchParams
    (
        bool CheckModified = false,
        bool CheckName = false,
        bool CheckSize = false,
        bool CheckCreated = false,
        bool CheckHash = false
    )
    {
        public bool HasAnyAttributeSelected => CheckModified || CheckName || CheckSize || CheckCreated || CheckHash;
    };
}
