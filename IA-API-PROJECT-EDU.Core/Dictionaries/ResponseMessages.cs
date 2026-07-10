namespace IA_API_PROJECT_EDU.Core.Dictionaries;

public static class ResponseMessages
{
    public static readonly Dictionary<string, string> Messages = new()
    {
        ["OK001"] = "Resource created successfully",
        ["VAL001"] = "The story name field is required",
        ["VAL002"] = "The story name cannot contain white spaces",
        ["VAL003"] = "The criteria description field is required",
        ["AUT000"] = "An unexpected error occurred"
    };
}
