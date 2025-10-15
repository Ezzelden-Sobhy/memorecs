using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Data.Service
{
    public static class UtilityMethods
    {
        public static string GetPropertyName(Expression expression)
        {
            if (expression is UnaryExpression unary)
            {
                return GetPropertyName(unary.Operand);
            }
            else if (expression is MemberExpression member)
            {
                return member.Member.Name;
            }
            else if (expression is ParameterExpression parameter)
            {
                return parameter.Name;
            }
            else
            {
                return string.Empty;
            }
        }

    }
}
