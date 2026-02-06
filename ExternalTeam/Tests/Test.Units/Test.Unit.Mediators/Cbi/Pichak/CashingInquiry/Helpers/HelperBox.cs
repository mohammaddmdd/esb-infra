using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Mediator.Pichak.CashingInquiry;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Test.Unit.Mediators.Cbi.Pichak.CashingInquiry.Helpers
{
    public class PropertyPathHelper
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
