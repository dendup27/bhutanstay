using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Reflection;
using BhutanStay.Utility.Logging.Logger;

namespace BhutanStay.Utility.Base;

[Serializable]
public abstract class BusinessPersister<T> : IDisposable, IBusinessPersister<T> where T : Business<T>
{
    private Mutex _lock = new();

    protected abstract void Insert(string accessToken, T businessObject);

    protected abstract void Update(string accessToken, T businessObject);

    protected abstract void Delete(string accessToken, T businessObject);

    protected abstract string GenerateDocumentNumber(string accessToken, T businessObject);
    
    public virtual bool Validate(string accessToken, DbPersistenceModeEnum mode, T businessObject) => true;

    #region Concrete implementation to be consumed by application

    public virtual void Save(string accessToken, T businessObject)
    {
        var context = new ValidationContext(this, null, null);
        var errorsList = new List<ValidationResult>();

        try
        {
            // New multithreading locking mechanism
            _lock.WaitOne();
            
            businessObject.LogInfo ??= new LogInfo();

            businessObject.LogInfo.Layer = "Business Persister";
            businessObject.LogInfo.ClassName = GetType().Name;
            businessObject.LogInfo.MethodName = MethodBase.GetCurrentMethod()?.Name;

            if (businessObject.IsDeleted)
            {
                if (!CheckPk.IsEmpty(businessObject.PrimaryKeyValue))
                {
                    var isValid = Validator.TryValidateObject(this, context, errorsList, true);
                    if (isValid && Validate(accessToken, DbPersistenceModeEnum.Delete, businessObject))
                    {
                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "'Entering...'", businessObject.LogInfo.MethodName);

                        businessObject.LogInfo.MethodName = "Delete";
                        businessObject.LogInfo.ClassName = businessObject + "Persister";
                        businessObject.LogInfo.Layer = "Business Persister Concrete Implementation";

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "Entering...", "Delete");

                        Delete(accessToken, businessObject);

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "Ending", "Delete");

                        businessObject.Message = $"Deleted existing record, Record No is '{businessObject.PrimaryKeyValue}'";

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "'Ending...'", businessObject.LogInfo.MethodName);
                    }
                    else
                    {
                        BuildErrors(businessObject, errorsList);
                    }
                }
            }
            else
            {
                if (!CheckPk.IsEmpty(businessObject.PrimaryKeyValue))
                {
                    var isValid = Validator.TryValidateObject(this, context, errorsList, true);

                    if (isValid && Validate(accessToken, DbPersistenceModeEnum.Update, businessObject))
                    {
                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "'Entering...'", businessObject.LogInfo.MethodName);

                        businessObject.LogInfo.MethodName = "Update";
                        businessObject.LogInfo.ClassName = businessObject + "Persister";
                        businessObject.LogInfo.Layer = "Business Persister Concrete Implementation";

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "Entering...", "Update");

                        Update(accessToken, businessObject);

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "Ending...", "Update");

                        businessObject.Message = $"New record updated, Record No is '{businessObject.PrimaryKeyValue}'";

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "'Ending...'", businessObject.LogInfo.MethodName);
                    }
                    else
                    {
                        BuildErrors(businessObject, errorsList);
                    }
                }
                else
                {
                    var isValid = Validator.TryValidateObject(this, context, errorsList, true);

                    if (isValid && Validate(accessToken, DbPersistenceModeEnum.Insert, businessObject))
                    {
                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "'Entering...'", businessObject.LogInfo.MethodName);

                        businessObject.LogInfo.MethodName = "Insert";
                        businessObject.LogInfo.ClassName = businessObject + "Persister";
                        businessObject.LogInfo.Layer = "Business Persister Concrete Implementation";

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "Entering...", "Insert");

                        businessObject.DocumentNumber = GenerateDocumentNumber(accessToken, businessObject);

                        Insert(accessToken, businessObject);

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "Ending...", "Insert");

                        businessObject.Message = $"New record inserted, Record No is '{businessObject.PrimaryKeyValue}'";

                        LogManager.GetLogger().LogInformation(businessObject.LogInfo, "'Ending...'", businessObject.LogInfo.MethodName);
                    }
                    else
                    {
                        BuildErrors(businessObject, errorsList);
                    }
                }
            }
        }
        finally
        {
            // Releasing new multithreading locking
            _lock.ReleaseMutex();
        }
    }

    private static string GetCallForExceptionThisMethod(MethodBase methodBase, Exception e)
    {
        var trace = new StackTrace(e);
        StackFrame previousFrame = null;

        foreach (var frame in trace.GetFrames())
        {
            if (frame.GetMethod() == methodBase)
            {
                break;
            }

            previousFrame = frame;
        }

        return previousFrame?.GetMethod()?.Name;
    }

    private static void BuildErrors(T businessObject, List<ValidationResult> errors)
    {
        foreach (var item in errors)
        {
            //var msg = item.ErrorMessage;
            var memberNames = item.MemberNames.ToString();

            businessObject.ErrorList.Add(new Error(ErrorType.ValidationError, item.ErrorMessage, memberNames));
        }
    }

    #endregion

    #region Dispose Mechanism

    // To detect redundant calls
    private bool _disposed;

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // The following is an example of how a disposable object needs to be disposed of.

                //if (populatedObject != null)
                //{
                //    populatedObject.Dispose();
                //    populatedObject = null;
                //}
            }

            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    #endregion
}