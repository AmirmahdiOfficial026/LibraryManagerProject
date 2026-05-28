using AllameDehkhoda.Application.DTO;
using AllameDehkhoda.Application.DTO;

namespace AllameDehkhoda.Web.Models;
public class EditBookViewModel
{
    public BookDTO BookDto { get; set; }
    public List<CategoryDTO> CategoryDtos { get; set; }

}
