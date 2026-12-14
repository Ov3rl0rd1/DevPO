using Microsoft.Maui.Accessibility;
using Microsoft.Maui.Controls;

namespace Task9;
public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
	}

	private void OnCounterClicked(object? sender, EventArgs e)
	{
		count = 10;

		CounterBtn.Text = $"{count}";

		SemanticScreenReader.Announce(CounterBtn.Text);
	}
}
