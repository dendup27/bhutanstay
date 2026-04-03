namespace BhutanStay.IDal.Base;

public interface IFetch<T>
{
    List<T> FetchList(bool isActive = true);

    T FetchById(Guid id, bool isActive = true);

    List<T> FetchListById(Guid id, bool isActive = true);
}