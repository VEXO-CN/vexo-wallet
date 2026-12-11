using System.Threading.Tasks;
using WalletVexo.Fluent.Helpers;
using WalletVexo.Helpers;

namespace WalletVexo.Fluent.Models.FileSystem;

public class FileSystemModel
{
	public Task OpenFileInTextEditorAsync(string filePath)
	{
		FileHelpers.OpenFileInTextEditor(filePath);
		return Task.CompletedTask;
	}

	public void OpenFolderInFileExplorer(string dirPath)
	{
		IoHelpers.OpenFolderInFileExplorer(dirPath);
	}
}
