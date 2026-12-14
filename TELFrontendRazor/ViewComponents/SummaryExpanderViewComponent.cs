namespace TELFrontendRazor.ViewComponents
{
    using Microsoft.AspNetCore.Mvc;
    using NHSUKFrontendRazor.ViewModels;
    using TELFrontendRazor.ViewModels;

    /// <summary>
    /// A ViewComponent that renders a summary expander with tags in the summary header.
    /// </summary>
    /// 
    public class SummaryExpanderViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(
            string expanderTitle,
            SummaryListViewModel summaryList,
            bool isAdmin = false,
            bool displayOpen = false,
            List<TagViewModel>? tags = null,
            List<ButtonViewModel>? buttons = null
            )
        {

            var model = new SummaryExpanderViewModel
            {
                ExpanderTitle = expanderTitle,
                SummaryList = summaryList,
                IsAdmin = isAdmin,
                DisplayOpen = displayOpen,
                Tags = tags ?? new(),
                Buttons = buttons ?? new()
            };

            return View(model);
        }
    }
}
