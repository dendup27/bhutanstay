using FluentValidation;
using BhutanStay.Model.Basic.Model;

namespace BhutanStay.Model;

public class ModelValidatorFactory : ValidatorFactoryBase
{
    private static readonly Dictionary<Type, IValidator> Validators = new();

    static ModelValidatorFactory()
    {
        Validators.Add(typeof(IValidator<User>), ValidatorFactoryManager.GetValidator("User"));
        Validators.Add(typeof(IValidator<PropertyType>), ValidatorFactoryManager.GetValidator("PropertyType"));
    }

    public override IValidator CreateInstance(Type validatorType)
    {
        if (Validators.TryGetValue(validatorType, out var validator))
            return validator;

        return validator;
    }
}