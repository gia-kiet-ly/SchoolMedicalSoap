namespace SchoolMedicalManagement.Repositories.KietLG.ModelExtensions
{
    public class PaginationResult<T> where T : class
    {
        public T Items { get; set; }
        public int TotalPages { get; set; }
        public int TotalItems { get; set; }
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }

    }
}
