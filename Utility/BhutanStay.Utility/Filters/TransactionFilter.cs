using System.Transactions;
using BhutanStay.Utility.Controller;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BhutanStay.Utility.Filters;

public class TransactionFilter : ActionFilterAttribute
{
    private const string TransactionId = "transactionToken";

    public override void OnActionExecuting(ActionExecutingContext actionExecutingContext)
    {
        if (actionExecutingContext.Filters.OfType<SkipTransactionFilter>().Any())
        {
            return;
        }

        var actionType = actionExecutingContext.HttpContext.Request.Method.ToUpper();

        if (actionExecutingContext.HttpContext.Request.Headers["Authorization"].Count > 0)
        {
            #pragma warning disable CS8602 // Dereference of a possibly null reference.

            ((BaseController)actionExecutingContext.Controller).Token.AccessToken = actionExecutingContext.HttpContext.Request.Headers["Authorization"].Count >= 1 ? actionExecutingContext.HttpContext.Request.Headers["Authorization"].First().Split().Length > 1 ? actionExecutingContext.HttpContext.Request.Headers["Authorization"].First().Split()[1] : string.Empty : string.Empty;

            #pragma warning restore CS8602 // Dereference of a possibly null reference.

            if (actionExecutingContext.ActionArguments.Count >= 1 && actionType is "POST" or "PUT" or "DELETE")
            {
                var values = actionExecutingContext.HttpContext.Items[TransactionId];
               
                if (actionExecutingContext.HttpContext.Items.ContainsKey(TransactionId) && (values != null))
                {
                    if (values != null)
                    {
                        var transactionToken = Convert.FromBase64String((String)values);
                        var transaction = TransactionInterop.GetTransactionFromTransmitterPropagationToken(transactionToken);
                        var transactionScope = new TransactionScope(transaction, TransactionScopeAsyncFlowOption.Enabled);

                        actionExecutingContext.HttpContext.Items.Add(TransactionId, transactionScope);

                        #pragma warning disable CS8602 // Dereference of a possibly null reference.

                        ((BaseController)actionExecutingContext.Controller).Token.TransactionToken = values as string;

                        #pragma warning restore CS8602 // Dereference of a possibly null reference.
                    }
                }
                else
                {
                    var option = new TransactionOptions
                    {
                        IsolationLevel = IsolationLevel.ReadCommitted,
                        Timeout = TransactionManager.MaximumTimeout
                    };
                    
                    var transactionScope = new TransactionScope(TransactionScopeOption.Required, option, TransactionScopeAsyncFlowOption.Enabled);
                    actionExecutingContext.HttpContext.Items.Add(TransactionId, transactionScope);
                }
            }
        }

        base.OnActionExecuting(actionExecutingContext);
    }

    public override void OnActionExecuted(ActionExecutedContext actionExecutedContext)
    {
        if (actionExecutedContext.Filters.OfType<SkipTransactionFilter>().Any())
        {
            return;
        }

        var actionName = actionExecutedContext.HttpContext.Request.Method.ToUpper();

        if (actionName is "POST" or "PUT" or "DELETE")
        {
            if (actionExecutedContext.HttpContext.Items.Keys.Contains(TransactionId))
            {
                var transactionScope = actionExecutedContext.HttpContext.Items[TransactionId] as TransactionScope;

                if (transactionScope != null)
                {
                    if (actionExecutedContext.Exception != null)
                    {
                        #pragma warning disable CS8602 // Dereference of a possibly null reference.

                        Transaction.Current.Rollback();

                        #pragma warning restore CS8602 // Dereference of a possibly null reference.
                    }
                    else
                    {
                        if (actionExecutedContext.Result is Microsoft.AspNetCore.Mvc.OkObjectResult)
                        {
                            dynamic modelParameterName = ((Microsoft.AspNetCore.Mvc.OkObjectResult)actionExecutedContext.Result).Value;

                            if (modelParameterName.ErrorList.Count > 0)
                            {
                                
                                #pragma warning disable CS8602 // Dereference of a possibly null reference.

                                Transaction.Current.Rollback();
                                
                                #pragma warning restore CS8602 // Dereference of a possibly null reference.
                            }
                            else
                            {
                                transactionScope.Complete();
                            }
                        }
                    }

                    transactionScope.Dispose();
                    actionExecutedContext.HttpContext.Items[TransactionId] = null;
                }
            }
        }

        base.OnActionExecuted(actionExecutedContext);
    }
}