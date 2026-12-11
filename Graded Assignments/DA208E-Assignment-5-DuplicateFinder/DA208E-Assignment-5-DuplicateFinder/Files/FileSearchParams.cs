namespace DA208E_Assignment_5_DuplicateFinder.Files
{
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
