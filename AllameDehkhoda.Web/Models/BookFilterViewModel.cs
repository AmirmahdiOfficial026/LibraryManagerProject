using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Web.Models;

public class BookFilterViewModel
{
    public int StatusValue { get; set; }
    public int CategoryValue { get; set; }
    public string CategoryName { get; set; }
    public List<BookDTO> BookDtos { get; set; }
    public List<CategoryDTO> CategorieDtos { get; set; }
}
