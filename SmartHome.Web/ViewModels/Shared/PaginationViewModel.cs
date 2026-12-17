namespace SmartHome.Web.ViewModels.Shared
{
    // Универсален модел за partial изгледа _Pagination
    public class PaginationViewModel
    {
        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }

        public string Action { get; set; } = "Index";

        public IDictionary<string, string> RouteValues { get; set; } = new Dictionary<string, string>();

        public bool HasPrevious => CurrentPage > 1;

        public bool HasNext => CurrentPage < TotalPages;

        // Запазва текущите филтри и сменя само номера на страницата
        public IDictionary<string, string> ForPage(int page)
        {
            return new Dictionary<string, string>(RouteValues)
            {
                ["page"] = page.ToString()
            };
        }
    }
}