namespace PrepareServiceParams.GitHubAction.Constants;

public static class Constants
{
    public const string Prod = "prod";
    public const string Dev = "dev";
    
    public const string DefaultImageVersion = "latest";

    public static readonly HashSet<string> EnvTypes = [Prod, Dev];
}