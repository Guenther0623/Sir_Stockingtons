using DSharpPlus.CommandsNext;
using DSharpPlus.CommandsNext.Attributes;
using DSharpPlus.Entities;
using Newtonsoft.Json.Linq;
using ScottPlot;

//using ScottPlot;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using YahooFinanceApi;

//using YahooFinanceApi;

namespace SirStockingtons.commands
{
    public class MyCommands : BaseCommandModule
    {
        // Declare command in square brackets
        [Command("checkValue")]
        // Design method as intended
        public async Task CheckValue(CommandContext ctx, string ticker)
        {
            await ctx.Channel.SendMessageAsync("Hello");

            try
            {
                var secData = await YahooFinanceApi.Yahoo.Symbols(ticker).Fields(YahooFinanceApi.Field.Symbol, YahooFinanceApi.Field.RegularMarketPrice).QueryAsync();
                await ctx.Channel.SendMessageAsync($"{ticker}: {secData[ticker].RegularMarketPrice}");
            } 
            catch (Exception ex)
            {
                await ctx.Channel.SendMessageAsync("Error: " + ex);
            }
        }


        [Command("getHistory")]
        public async Task GetHistory(CommandContext ctx, string ticker, string hpmSt = "1M")
        {
            //HistoryPlotMode myHPM = HistoryPlotMode.OneMonth;
            //DateTime currDate = DateTime.Now;
            if (ticker.StartsWith("$"))
                ticker = ticker.Substring(1);
            
            //await ctx.Channel.SendMessageAsync(ticker);

            DateTime endDate = DateTime.Today.AddDays(-1);
            DateTime startDate = DateTime.Today;
            TimeSpan mySpan = new TimeSpan();
            String myDesc;
            int totalDays = -1;
            Period candlePeriods = new YahooFinanceApi.Period();

            switch (hpmSt)
            {
                case "1W":
                case "1w":
                    startDate = endDate.AddDays(-7);
                    candlePeriods = YahooFinanceApi.Period.Daily;
                    totalDays = 7;
                    myDesc = "1Week Daily Candle Plot";
                    mySpan = TimeSpan.FromDays(1);
                    break;
                case "1M":
                case "1m":
                    startDate = endDate.AddDays(-30);
                    candlePeriods = YahooFinanceApi.Period.Daily;
                    totalDays = 30;
                    myDesc = "1Month Daily Candle Plot";
                    mySpan = TimeSpan.FromDays(1);
                    break;
                case "3M":
                case "3m":
                    startDate = endDate.AddDays(-90);
                    candlePeriods = YahooFinanceApi.Period.Daily;
                    totalDays = 90;
                    myDesc = "3Month Daily Candle Plot";
                    mySpan = TimeSpan.FromDays(1);
                    //myHPM = HistoryPlotMode.ThreeMonth;
                    break;
                case "1Y":
                case "1y":
                    startDate = endDate.AddDays(-356);
                    candlePeriods = YahooFinanceApi.Period.Weekly;
                    totalDays = 356;
                    myDesc = "1Year Weekly Candle Plot";
                    mySpan = TimeSpan.FromDays(7);
                    //myHPM = HistoryPlotMode.OneYear;
                    break;
                case "3Y":
                case "3y":
                    startDate = endDate.AddDays(-1068);
                    candlePeriods = YahooFinanceApi.Period.Weekly;
                    totalDays = 1068;
                    myDesc = "3Year Weekly Candle Plot";
                    mySpan = TimeSpan.FromDays(7);
                    //myHPM = HistoryPlotMode.ThreeYear;
                    break;

                default:
                    await ctx.Channel.SendMessageAsync("oopsie");
                    return;
            }

            //TimeSpan mySpan = TimeSpan.FromDays(1);

            //endDate = new DateTime(2026, 2, 1);
            //startDate = new DateTime(2026, 1, 1);
            //totalDays = (int)(endDate - startDate).TotalDays;

            try
            {
                var histData = await YahooFinanceApi.Yahoo.GetHistoricalAsync(ticker, startDate, endDate, candlePeriods);
                //await ctx.Channel.SendMessageAsync("Histroy Data Collected");

                var securities = await YahooFinanceApi.Yahoo.Symbols(ticker)
                    .Fields(Field.Symbol, Field.LongName)
                    .QueryAsync();

                string fullName = securities[ticker][Field.LongName];
                //await ctx.Channel.SendMessageAsync(fullName);

                ScottPlot.Plot myPlot = new ScottPlot.Plot();
                
                List<ScottPlot.OHLC> candleData = new List<ScottPlot.OHLC>(totalDays);
                int index = 0;
                foreach (var candle in histData)
                {
                    if (candlePeriods == YahooFinanceApi.Period.Daily)
                    {
                        if (startDate.AddDays(index).DayOfWeek == DayOfWeek.Saturday)
                        {
                            index = index + 2;
                        }
                        else if (startDate.AddDays(index).DayOfWeek == DayOfWeek.Sunday)
                        {
                            index++;
                        }
                    }
                    //see if variable tells us which candleData this is
                    //if it matches histData.Count and close < low and volume > 0, then possible rollover error
                    //may need to code unique ex error code here

                    //await ctx.Channel.SendMessageAsync($"DateTime: {candle.DateTime}, Open: {candle.Open}, High: {candle.High}, Low: {candle.Low}, Close: {candle.Close}");
                    if (candle.Close > candle.Low && candle.Volume != 0)
                    {
                        candleData.Add(new ScottPlot.OHLC(
                        (double)candle.Open,
                        (double)candle.High,
                        (double)candle.Low,
                        (double)candle.Close,
                        candle.DateTime,
                        mySpan));

                        index++;
                    }
                    
                }

                myPlot.Add.Candlestick(candleData);
                myPlot.Axes.DateTimeTicksBottom();
                myPlot.Title(fullName);
                myPlot.XLabel("Date: MM/DD/YYYY");
                myPlot.YLabel("Dollars ($USD)");
                myPlot.FigureBackground.Color = ScottPlot.Color.FromHex("#181818");
                myPlot.DataBackground.Color = ScottPlot.Color.FromHex("#1f1f1f");
                myPlot.Axes.Color(ScottPlot.Color.FromHex("#d7d7d7"));
                myPlot.Grid.MajorLineColor = ScottPlot.Color.FromHex("#404040");

                // WE SHOULD INVESTIGATE IF ITS FASTER TO SAVE IMAGE IN A MEMORY BUFFER AND SEND
                // VERSUS PHYSICALLY SAVING IT AND THEN SENDING AS A LOCAL SERVER ATTACHMENT

                // LOCAL FILE METHOD
                //await Task.Run(() =>
                //{
                myPlot.SavePng("plot.png", 800, 600);
                //});
                string fileName = @"C:/Users/Dylan/source/repos/SirStockingtons/bin/Debug/plot.png";
                var myMsg = new DiscordEmbedBuilder
                {
                    Title = fullName,
                    Description = myDesc,
                    Color = DiscordColor.Green,
                    ImageUrl = $"attachment://plot.png"
                };
                // the using loop guarantees memory attached to our filestream is closed at end of logic
                using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read)) 
                {
                    var myFinalMessage = new DiscordMessageBuilder()
                        .WithEmbed(myMsg)
                        .AddFiles(new Dictionary<string, Stream>() { { "plot.png", fs } });

                    await ctx.Channel.SendMessageAsync(myFinalMessage);
                }

                // MEMORY BUFFER METHOD
                /*
                byte[] imageBytes = myPlot.GetImageBytes(800, 600, ScottPlot.ImageFormat.Png);
                using (MemoryStream memoryStream = new MemoryStream(imageBytes))
                                
                {
                    var myMsg = new DiscordEmbedBuilder
                    {
                        Title = fullName,
                        Description = "30 1D Candle Plot",
                        Color = DiscordColor.Green,
                        ImageUrl = $"attachment://{fileName}"
                    };

                    await ctx.Channel.SendMessageAsync(embed: myMsg);
                }
                
                //var memAttachment = new FileAttachment(memoryStream, "plot.png");
                //await ctx.Channel.SendMessageAsync(embed: myMsg);
                */
            }
            catch (Exception ex)
            {
                await ctx.Channel.SendMessageAsync("Error: " + ex);
            }
        }

        [Command("buy")]
        public async Task Buy(CommandContext ctx, string ticker, int quant)
        {

        }
    }
}
