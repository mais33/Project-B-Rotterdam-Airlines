public interface IDataAccess<T>
{
    T? GetById(Int64 id);
    void Write(T model);
}