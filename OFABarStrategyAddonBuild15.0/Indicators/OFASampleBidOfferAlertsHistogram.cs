
//
// Copyright (C) 2019, Order Flow Analytics Inc <www.orderflowanalytics.com>.
// OFA reserves the right to modify or overwrite this NinjaScript component with each release.
//
// By installing, using in whole or in part any sample code from Order Flow Analytics you agree to fully indemnify and hold harmless OrderFlowAnalytics, Inc 
// and its affiliates from and against any claims, losses, liabilities and expenses that may be incurred 
// as a result having downloaded and/or used any or all of the available code.
// Do thoroughly test any code & modifications for indicators and strategies in Replay Test mode

#region Using declarations
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;  
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Xml.Serialization;
using NinjaTrader.Cbi;
using NinjaTrader.Gui;
using NinjaTrader.Gui.Chart;
using NinjaTrader.Gui.SuperDom;
using NinjaTrader.Gui.Tools;
using NinjaTrader.Data;
using NinjaTrader.NinjaScript;
using NinjaTrader.NinjaScript.Strategies;
using NinjaTrader.NinjaScript.MarketAnalyzerColumns;
using NinjaTrader.NinjaScript.Indicators;
using NinjaTrader.Core.FloatingPoint;
using NinjaTrader.NinjaScript.DrawingTools;
using NinjaTrader.OFA;
#endregion

//This namespace holds Indicators in this folder and is required. Do not change it. 
namespace NinjaTrader.NinjaScript.Indicators
{
	public class OFASampleBidOfferAlertsHistogram : Indicator
	{
		private OFAIndicatorSTCORE OFAIndicatorSTCORE1;
	
		//private Series<double>	POCCalculation;    // Data series to store any calculation on the OFA data.
		
		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description									= @"Enter the description for your new custom Indicator here.";
				Name										= "OFASampleBidOfferAlertsHistogram";
				Calculate									= Calculate.OnBarClose;
				IsOverlay									= false;
				DisplayInDataBox							= true;
				DrawOnPricePanel							= false;
				DrawHorizontalGridLines						= false;
				DrawVerticalGridLines						= false;
				PaintPriceMarkers							= true;
				ScaleJustification							= NinjaTrader.Gui.Chart.ScaleJustification.Right;
				//Disable this property if your indicator requires custom values that cumulate with each new market data event. 
				//See Help Guide for additional information.
				IsSuspendedWhileInactive					= false;
				
				//AddPlot(Brushes.Cyan, "Pocline");
				AddPlot(new Stroke(Brushes.Lime, 8), PlotStyle.Bar, "BidOfferAlertHist");
			}
			else if (State == State.Configure)
			{
				
				//POCCalculation = new Series<double>(this);
			}
			
			else if (State == State.DataLoaded)
			{				
				
				OFAIndicatorSTCORE1	= OFAIndicatorSTCORE(Close, 30, 70, NinjaTrader.OFA.OFAColorLogic.POC);  
				
			}
		}

		protected override void OnBarUpdate()
		{
			//Add your custom indicator logic here
//			if (BarsInProgress != 0) 
//				return;  

			if (CurrentBars[0] < 1)
				return;
			
			// Option if user wants to do any calculation on the POC price ...
			// commented out for now ..
			
			// POCCalculation[0] = OFAIndicatorSTCORE1.OFAPocPrice[0];
			
			//if (OFAIndicatorSTCORE1 >= 0)
			BidOfferAlertHist[0] = Math.Abs(OFAIndicatorSTCORE1.OFABarBidAlertTotal[0] - OFAIndicatorSTCORE1.OFABarOfferAlertTotal[0]);
			//else if (OFAIndicatorSTCORE1.OFABarCOTVolume[0] < 0)
			//	POCVolHist[0] = -1*OFAIndicatorSTCORE1.OFABarCOTVolume[0];
			
			if (OFAIndicatorSTCORE1.OFABarOfferAlertTotal[0] > OFAIndicatorSTCORE1.OFABarBidAlertTotal[0])
				PlotBrushes[0][0] = Brushes.Lime;
			else if (OFAIndicatorSTCORE1.OFABarOfferAlertTotal[0] < OFAIndicatorSTCORE1.OFABarBidAlertTotal[0])
				PlotBrushes[0][0] = Brushes.Red;
			else
				PlotBrushes[0][0] = Brushes.White;
			
		}

		#region Properties

		[Browsable(false)]
		[XmlIgnore]
		public Series<double> BidOfferAlertHist
		{
			get { return Values[0]; }
		}
		
		#endregion
		

	}
}

#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private OFASampleBidOfferAlertsHistogram[] cacheOFASampleBidOfferAlertsHistogram;
		public OFASampleBidOfferAlertsHistogram OFASampleBidOfferAlertsHistogram()
		{
			return OFASampleBidOfferAlertsHistogram(Input);
		}

		public OFASampleBidOfferAlertsHistogram OFASampleBidOfferAlertsHistogram(ISeries<double> input)
		{
			if (cacheOFASampleBidOfferAlertsHistogram != null)
				for (int idx = 0; idx < cacheOFASampleBidOfferAlertsHistogram.Length; idx++)
					if (cacheOFASampleBidOfferAlertsHistogram[idx] != null &&  cacheOFASampleBidOfferAlertsHistogram[idx].EqualsInput(input))
						return cacheOFASampleBidOfferAlertsHistogram[idx];
			return CacheIndicator<OFASampleBidOfferAlertsHistogram>(new OFASampleBidOfferAlertsHistogram(), input, ref cacheOFASampleBidOfferAlertsHistogram);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.OFASampleBidOfferAlertsHistogram OFASampleBidOfferAlertsHistogram()
		{
			return indicator.OFASampleBidOfferAlertsHistogram(Input);
		}

		public Indicators.OFASampleBidOfferAlertsHistogram OFASampleBidOfferAlertsHistogram(ISeries<double> input )
		{
			return indicator.OFASampleBidOfferAlertsHistogram(input);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.OFASampleBidOfferAlertsHistogram OFASampleBidOfferAlertsHistogram()
		{
			return indicator.OFASampleBidOfferAlertsHistogram(Input);
		}

		public Indicators.OFASampleBidOfferAlertsHistogram OFASampleBidOfferAlertsHistogram(ISeries<double> input )
		{
			return indicator.OFASampleBidOfferAlertsHistogram(input);
		}
	}
}

#endregion
