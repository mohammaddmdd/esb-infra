using System;
using System.Collections.Generic;
using System.Linq.Expressions;


namespace Test.Unit.Mediators.Cbi.Sayah.TransferAccountOwner.Helpers
{
    public class HelperBox
    {
        public static string GetPropertyFullPath<T>(Expression<Func<T, object>> pathExpression)
        {
           var body = pathExpression.Body;
            if(body.NodeType == ExpressionType.Convert)
                body = ((UnaryExpression)body).Operand;

            var getMemberNameFunc = new Func<Expression, MemberExpression>(expression => expression as MemberExpression);
            var memberExpression = getMemberNameFunc(body);
            var names = new Stack<string>();

            while (memberExpression != null)
            {
                names.Push(memberExpression.Member.Name);
                memberExpression = getMemberNameFunc(memberExpression.Expression);
            }

            return string.Join('.', names);
        }

    }
}
