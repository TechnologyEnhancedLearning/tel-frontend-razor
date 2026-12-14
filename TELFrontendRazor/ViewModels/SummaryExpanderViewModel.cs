namespace TELFrontendRazor.ViewModels
{
    using NHSUKFrontendRazor.ViewModels;

    public class SummaryExpanderViewModel
    {

        public bool DisplayOpen { get; set; } = false;

        public string ExpanderTitle { get; set; } = "";


        public bool IsAdmin { get; set; } = false;

        public List<TagViewModel> Tags { get; set; } = new List<TagViewModel>();

        public SummaryListViewModel SummaryList { get; set; } = new SummaryListViewModel(new List<SummaryListItemViewModel>(), false);

        public List<ButtonViewModel> Buttons { get; set; } = new List<ButtonViewModel>();



    }
}
