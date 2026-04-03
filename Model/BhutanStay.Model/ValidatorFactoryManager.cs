using FluentValidation;

namespace BhutanStay.Model;

[Serializable]
public static class ValidatorFactoryManager
{
    public static IValidator GetValidator(string validatorClassName)
    {
        string validatorName;
        var myType = typeof(ValidatorFactoryManager);
        var assemblyName = myType.Namespace;
        var validatorFlagName = "";

        if (Type.GetType(assemblyName + "." + validatorClassName + "Validator" + validatorFlagName) != null)
        {
            validatorName = validatorClassName + "Validator" + validatorFlagName;
        }
        else
        {
            validatorName = validatorClassName + "Validator";
        }

        return (IValidator)Activator.CreateInstance(Type.GetType(assemblyName + "." + validatorName));
    }
}