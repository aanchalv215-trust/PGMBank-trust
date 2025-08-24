using CommunityToolkit.Maui.Views;

namespace PMEGPCUSTOMERBank;

public partial class ApplicationForNewUnit : ContentPage
{
	public ApplicationForNewUnit()
	{
		InitializeComponent();
	}
    private void OnExpanderChanged(object sender, CommunityToolkit.Maui.Core.ExpandedChangedEventArgs e)
    {
        if (sender is not Expander openedExpander || !openedExpander.IsExpanded)
            return;

        foreach (var child in ExpanderContainer.Children)
        {
            if (child is Expander expander && expander != openedExpander)
            {
                expander.IsExpanded = false;
            }
        }
    }
}