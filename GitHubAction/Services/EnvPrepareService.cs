using System.Text.RegularExpressions;
using PrepareServiceParams.GitHubAction.Exceptions;

namespace PrepareServiceParams.GitHubAction.Services;

public class EnvPrepareService : IEnvPrepareService
{
    public ActionOutputs PrepareEnvs(ActionInputs actionInputs)
    {
        ValidateInputs(actionInputs);
        
        var actionOutputs = new ActionOutputs();
        
        actionOutputs.EnvType = actionInputs.EnvType.Clear() ?? Constants.Constants.Prod;
        
        actionOutputs.InstanceName = actionInputs.InstanceName.Clear() ?? string.Empty;
        actionOutputs.InstanceNamePostfix = !string.IsNullOrWhiteSpace(actionOutputs.InstanceName) ? $"--{actionOutputs.InstanceName}" : string.Empty;
        
        actionOutputs.RepositoryName = actionInputs.RepositoryName.Clear();
        actionOutputs.RepositoryOwner = actionInputs.RepositoryOwner.Clear();
        actionOutputs.BranchName = actionInputs.BranchName.Clear();
        
        actionOutputs.ImageVersion = actionInputs.ImageVersion.Clear();
        
        actionOutputs.ServiceNetwork = $"{actionOutputs.RepositoryName}-network{actionOutputs.InstanceNamePostfix}";
        
        actionOutputs.ContainerName = $"{actionOutputs.RepositoryName}{actionOutputs.InstanceNamePostfix}";
        actionOutputs.ContainerShortName = actionOutputs.ContainerName.KebabCaseDeleteFirstWord();

        actionOutputs.ServerName = actionInputs.ServerName.Clear();
        actionOutputs.ServerShortName = actionOutputs.ServerName.KebabCaseSecondWord();
        
        actionOutputs.ServiceTargetFolder = $"~/projects/{actionOutputs.ContainerName}";
        
        actionOutputs.DomainName = $"{actionOutputs.ContainerShortName}.{actionOutputs.ServerShortName}.aas";

        return actionOutputs;
    }
    private void ValidateInputs(ActionInputs actionInputs)
    {
        if (actionInputs.EnvType != null
            && !Constants.Constants.EnvTypes.Contains(actionInputs.EnvType))
        {
            throw new DataValidationException($"Invalid environment type property value: '{actionInputs.EnvType}'.");
        }

        if (actionInputs.RepositoryName.Contains("--"))
        {
            throw new DataValidationException($"'--' is not allowed in repository name: '{actionInputs.RepositoryName}'.");
        }

        var instanceName = actionInputs.InstanceName.Clear();

        if (instanceName != null
            && !Regex.IsMatch(instanceName, @"\A[a-z0-9]+(-[a-z0-9]+)*\z"))
        {
            throw new DataValidationException($"Invalid instance name property value: '{actionInputs.InstanceName}'.");
        }
    }
}