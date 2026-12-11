using System.Reactive.Disposables;
using System.Reactive.Linq;
using Avalonia;
using Avalonia.Xaml.Interactivity;
using WalletVexo.Discoverability;
using WalletVexo.Fluent.Extensions;
using WalletVexo.Fluent.ViewModels;
using WalletVexo.Fluent.ViewModels.Dialogs;
using WalletVexo.Fluent.Views;

namespace WalletVexo.Fluent.Behaviors;

public class CoordinatorConnectionStringBehavior : DisposingBehavior<MainWindow>
{
	protected override IDisposable OnAttachedOverride()
	{
		if (AssociatedObject is null)
		{
			return Disposable.Empty;
		}
		return AssociatedObject.GetObservable(DataContextProperty)
			.Subscribe(dataContext =>
			{
				if (dataContext is MainViewModel viewModel)
				{
					var uiContext = viewModel.UiContext;
					Observable
						.FromEventPattern(AssociatedObject, nameof(AssociatedObject.Activated))
						.Where(_ => !uiContext.ApplicationSettings.Oobe)
						.SelectMany(async _ =>
						{
							var clipboardValue = await uiContext.Clipboard.GetTextAsync();

							if (!CoordinatorConnectionString.TryParse(clipboardValue, out var coordinatorConnectionString))
							{
								return null;
							}

							await uiContext.Clipboard.ClearAsync();

							var navigationTarget = NewCoordinatorConfirmationDialogViewModel.MetaData.NavigationTarget;
							if (uiContext.Navigate(navigationTarget).CurrentPage is NewCoordinatorConfirmationDialogViewModel currentDialog)
							{
								if (currentDialog.CoordinatorConnection.ToString() == coordinatorConnectionString.ToString())
								{
									return null;
								}

								currentDialog.CancelCommand.ExecuteIfCan();
							}

							return coordinatorConnectionString;
						})
						.WhereNotNull()
						.DoAsync(async coordinatorConnectionString =>
						{
							var accepted = await uiContext.Navigate().To().NewCoordinatorConfirmationDialog(coordinatorConnectionString).GetResultAsync();
							if (!accepted)
							{
								return;
							}

							if (!uiContext.ApplicationSettings.TryProcessCoordinatorConnectionString(coordinatorConnectionString))
							{
								uiContext.Navigate().To().ShowErrorDialog(
									message: "Some of the values were incorrect. See logs for more details.",
									title: "Coordinator detected",
									caption: "");
							}
						})
						.Subscribe();
				}
			});
	}
}
