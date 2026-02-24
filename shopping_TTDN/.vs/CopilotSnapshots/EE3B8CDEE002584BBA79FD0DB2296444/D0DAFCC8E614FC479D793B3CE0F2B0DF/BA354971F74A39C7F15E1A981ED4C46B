using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace shopping_TTDN.Respository.Components
{
    public class PublishersViewComponent : ViewComponent
    {
        private readonly DataContext _dataContext;
        public PublishersViewComponent(DataContext Context)
        {
            _dataContext = Context;
        }
        public async Task<IViewComponentResult> InvokeAsync() => View(await _dataContext.Publishers.ToListAsync());
    }
}
