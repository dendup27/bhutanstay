namespace BhutanStay.IDal.Base;

public interface IPersister<T>
{
    void Insert(T item);

    void Update(T item);

    void Delete(T item);
}