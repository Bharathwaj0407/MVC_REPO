namespace codefirstapproachday2.Interface
{
    public interface IBookAuthor<T> where T : class
    {
        //Index - get all 
        Task<IEnumerable<T>> GetAll();


        Task<T> Getbyid(int id);

        Task<T> add(T t);

        Task<bool> Delete(int id);

    }
}
