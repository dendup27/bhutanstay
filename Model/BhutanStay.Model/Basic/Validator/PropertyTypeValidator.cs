using FluentValidation;
using BhutanStay.Model.Basic.Model;

namespace BhutanStay.Model.Basic.Validator;

[Serializable]
public class PropertyTypeValidator : AbstractValidator<PropertyType>
{
    public PropertyTypeValidator()
    {
        //RuleFor(m => m.Name).NotEmpty().WithMessage(_ => "Name is mandatory").Must(CsvFormulaPrevention.ValidateCsvOperator).WithMessage("Due to security reasons please do not enter '+' or '-' or '=' or '@' operator at beginning of textbox");
    }
}