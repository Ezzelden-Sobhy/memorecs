using Microsoft.IdentityModel.Tokens;

namespace Application.Helper
{
    public class FilterHelper
    {
        public static string CleanFilterString(string prop)
        {
            if(!prop.IsNullOrEmpty())
                return prop.Trim().ToLower();
            return prop;
        }
    }
}
