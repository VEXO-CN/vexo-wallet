using Avalonia.Data.Converters;
using WalletVexo.Client.Wallets.Exchange;
using WalletVexo.Fluent.Extensions;
using WalletVexo.Fluent.Models.Wallets;

namespace WalletVexo.Fluent.Converters;

public static class ExchangeRateConverters
{
	public static readonly IValueConverter ToFiatPerBtc =
		new FuncValueConverter<ExchangeRate?, string?>(r => r switch
		{
			null => null,
			{ Rate: 0m } => "N/A",
			_ => new FiatAmount(r.Rate, r.Ticker).ToFiatFormatted()
		});
}
