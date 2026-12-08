using System;
using System.Threading;
using System.Collections.Concurrent;
using Intrinio.Realtime;
using Intrinio.Realtime.Equities;
using Serilog;
using Serilog.Core;

namespace SampleApp;

public class EquitiesSampleApp
{
    private static IEquitiesWebSocketClient client = null;
	private static CandleStickClient _candleStickClient = null;
	private static Timer timer = null;
	private static readonly ConcurrentDictionary<string, ulong> trades = new(Environment.ProcessorCount, 15_000);
	private static readonly ConcurrentDictionary<string, ulong> quotes = new(Environment.ProcessorCount, 15_000);
	private static ulong maxTradeCount = 0UL;
	private static ulong maxQuoteCount = 0UL;
	private static Trade maxCountTrade;
	private static Quote maxCountQuote;
	private static UInt64 _tradeCandleStickCount = 0UL;
	private static UInt64 _tradeCandleStickCountIncomplete = 0UL;
	private static UInt64 _AskCandleStickCount = 0UL;
	private static UInt64 _AskCandleStickCountIncomplete = 0UL;
	private static UInt64 _BidCandleStickCount = 0UL;
	private static UInt64 _BidCandleStickCountIncomplete = 0UL;
	private static bool _useTradeCandleSticks = false;
	private static bool _useQuoteCandleSticks = false;
	private static bool _stopped = false;

	static void OnQuote(Quote quote)
	{
		string key = quote.Symbol + ":" + quote.Type;
		quotes.AddOrUpdate<Quote>(
			key,
			static (_, _) => 1UL,
			static (_, prevValue, quote) =>
			{
				if (prevValue + 1UL > maxQuoteCount)
				{
					maxQuoteCount = prevValue + 1UL;
					maxCountQuote = quote;
				}
				return prevValue + 1UL;
			},
			quote);
		
		if (_useQuoteCandleSticks && _candleStickClient != null)
		{
			ConditionFlags conditions = ConditionMapper.Map(quote);
			if (conditions.HasFlag(ConditionFlags.UpdateVolumeConsolidated) && conditions.HasFlag(ConditionFlags.UpdateHighLowConsolidated) && conditions.HasFlag(ConditionFlags.UpdateLastConsolidated))
			{
				_candleStickClient.OnQuote(quote);
			}
		}
	}

	static void OnTrade(Trade trade)
	{
		string key = trade.Symbol;
		trades.AddOrUpdate<Trade>(
			key,
			static (_, _) => 1UL,
			static (_, prevValue, trade) =>
			{
				if (prevValue + 1UL > maxTradeCount)
				{
					maxTradeCount = prevValue + 1UL;
					maxCountTrade = trade;
				}
				return prevValue + 1UL;
			},
			trade);

		if (_useTradeCandleSticks && _candleStickClient != null)
		{
			ConditionFlags conditions = ConditionMapper.Map(trade);
			if (conditions.HasFlag(ConditionFlags.UpdateVolumeConsolidated) && conditions.HasFlag(ConditionFlags.UpdateHighLowConsolidated) && conditions.HasFlag(ConditionFlags.UpdateLastConsolidated))
			{
				_candleStickClient.OnTrade(trade);
			}
		}
	}
	
	static void OnTradeCandleStick(TradeCandleStick tradeCandleStick)
	{
		if (tradeCandleStick.Complete)
		{
			Interlocked.Increment(ref _tradeCandleStickCount);
		}
		else
		{
			Interlocked.Increment(ref _tradeCandleStickCountIncomplete);
		}
	}
	
	static void OnQuoteCandleStick(QuoteCandleStick quoteCandleStick)
	{
		if (quoteCandleStick.QuoteType == QuoteType.Ask)
			if (quoteCandleStick.Complete)
				Interlocked.Increment(ref _AskCandleStickCount);
			else
				Interlocked.Increment(ref _AskCandleStickCountIncomplete);
		else
			if (quoteCandleStick.Complete)
				Interlocked.Increment(ref _BidCandleStickCount);
			else
				Interlocked.Increment(ref _BidCandleStickCountIncomplete);
	}

	static void TimerCallback(object obj)
	{
		IEquitiesWebSocketClient client = (IEquitiesWebSocketClient) obj;
		ClientStats stats = client.GetStats();
		Log("Socket Stats - Grouped Messages: {0}, Text Messages: {1}, Queue Depth: {2}%, Drops: {3}, PriorityQueue Depth: {7}%; PriorityQueue Drops: {8}, Individual Events: {4}, Trades: {5}, Quotes: {6}, Mps: {9}",
			stats.SocketDataMessages,
			stats.SocketTextMessages,
			(stats.QueueDepth * 100) / stats.QueueCapacity,
			stats.DroppedCount,
			stats.EventCount,
			client.TradeCount,
			client.QuoteCount,
			(stats.PriorityQueueDepth * 100) / stats.PriorityQueueCapacity,
			stats.PriorityQueueDroppedCount,
			stats.MessagesPerSecond);
		if (maxTradeCount > 0)
		{
			Log("Most active trade: {0} ({1} updates)", maxCountTrade, maxTradeCount);
		}
		if (maxQuoteCount > 0)
		{
			Log("Most active quote: {0} ({1} updates)", maxCountQuote, maxQuoteCount);
		}
		if (_useTradeCandleSticks)
			Log("TRADE CANDLESTICK STATS - TradeCandleSticks = {0}, TradeCandleSticksIncomplete = {1}", _tradeCandleStickCount, _tradeCandleStickCountIncomplete);
		if (_useQuoteCandleSticks)
			Log("QUOTE CANDLESTICK STATS - Asks = {0}, Bids = {1}, AsksIncomplete = {2}, BidsIncomplete = {3}", _AskCandleStickCount, _BidCandleStickCount, _AskCandleStickCountIncomplete, _BidCandleStickCountIncomplete);
	}

	static void Cancel(object sender, ConsoleCancelEventArgs args)
	{
		Log("Stopping sample app");
		try
		{
			timer.Dispose();
		}
		catch (Exception e)
		{
			
		}
		client.Stop().Wait();
		if (_useTradeCandleSticks || _useQuoteCandleSticks)
		{
			_candleStickClient.Stop();
		}

		_stopped = true;
	}

	[MessageTemplateFormatMethod("messageTemplate")]
	static void Log(string messageTemplate, params object[] propertyValues)
	{
		Logging.Log(LogLevel.INFORMATION, messageTemplate, propertyValues);
	}

	public static async Task Run(string[] _)
	{
		Log("Starting sample app");
		Action<Trade> onTrade = OnTrade;
		Action<Quote> onQuote = OnQuote;
		
		// //Subscribe the candlestick client to trade and/or quote events as well.  It's important any method subscribed this way handles exceptions so as to not cause issues for other subscribers!
		// _useTradeCandleSticks = true;
		// _useQuoteCandleSticks = true;
		// _candleStickClient = new CandleStickClient(OnTradeCandleStick, OnQuoteCandleStick, IntervalType.OneMinute, true, null, null, 0, false, true);
		// _candleStickClient.Start();

		// //You can either automatically load the config.json by doing nothing, or you can specify your own config and pass it in.
		// //If you don't have a config.json, don't forget to also give Serilog a config so it can write to console
		// Log.Logger = new LoggerConfiguration().WriteTo.Console(restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information).CreateLogger();
		// Config config = new Config();
		// config.Provider = Provider.REALTIME;
		// config.ApiKey = "API_KEY_HERE";
		// config.Symbols = new[] { "AAPL", "MSFT" };
		// config.NumThreads = 2;
		// config.TradesOnly = false;
		// config.BufferSize = 2048;
		// config.OverflowBufferSize = 4096;
		// client = new Client(onTrade, onQuote, config);
		
		client = new EquitiesWebSocketClient(onTrade, onQuote);
		await client.Start();
		timer = new Timer(TimerCallback, client, 60000, 60000);
		await client.Join(); //Load symbols from your config or config.json
		// await client.Join(new string[] { "AAPL", "GOOG", "MSFT" }, false); //Specify symbols at runtime
		// await client.JoinFirehose(false);
		
		// //You can also simulate a trading day by replaying a particular day's data. You can do this with the actual time between events, or without.
		// DateTime yesterday = DateTime.Today - TimeSpan.FromDays(1);
		// client = new ReplayClient(onTrade, onQuote, yesterday, false, true, false, "data.csv"); //A client to replay a previous day's data
		// await client.Start();
		// timer = new Timer(TimerCallback, replayClient, 10000, 10000);
		// await client.Join(); //Load symbols from your config or config.json
		// // await client.Join(new string[] { "AAPL", "GOOG", "MSFT" }, false); //Specify symbols at runtime
		
		Console.CancelKeyPress += new ConsoleCancelEventHandler(Cancel);

		while (!_stopped)
			await Task.Delay(1000);
		
		Environment.Exit(0);
	}
}
