namespace BhutanStay.Utility.Base;

public interface IBusinessPersister<T> where T : Business<T>
{
    void Save(string accessToken, T businessObject);

    bool Validate(string accessToken, DbPersistenceModeEnum mode, T businessObject);
}