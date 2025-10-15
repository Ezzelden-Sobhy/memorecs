using System.ComponentModel.DataAnnotations;

namespace Application.Attribute
{
    public class StringDateValidAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            try
            {
                if(value == "empty") //date time wasn't sent
                    return true;

                Convert.ToDateTime(value);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
