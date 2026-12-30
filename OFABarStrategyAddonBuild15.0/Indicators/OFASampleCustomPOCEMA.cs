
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
using NinjaTrader.Core.FloatingPoint;
using NinjaTrader.NinjaScript.DrawingTools;
using NinjaTrader.OFA;
#endregion

//This namespace holds Indicators in this folder and is required. Do not change it. 
namespace NinjaTrader.NinjaScript.Indicators
{
	public class OFASampleCustomPOCEMA : Indicator
	{
		private OFAIndicatorSTCORE OFAIndicatorSTCORE1;
	
		//private Series<double>	POCCalculation;    // Data series to store any calculation on the OFA data.
		
		protected override void OnStateChange()
		{
			if (State == State.SetDefaults)
			{
				Description									= @"Enter the description for your new custom Indicator here.";
				Name										= "OFASampleCustomPOCEMA";
				Calculate									= Calculate.OnBarClose;
				IsOverlay									= true;
				DisplayInDataBox							= true;
				DrawOnPricePanel							= true;
				DrawHorizontalGridLines						= false;
				DrawVerticalGridLines						= false;
				PaintPriceMarkers							= true;
				ScaleJustification							= NinjaTrader.Gui.Chart.ScaleJustification.Right;
				//Disable this property if your indicator requires custom values that cumulate with each new market data event. 
				//See Help Guide for additional information.
				IsSuspendedWhileInactive					= true;
				Ma = 5;
				AddPlot(Brushes.Cyan, "Pocline");
			}
			else if (State == State.Configure)
			{
				
				//POCCalculation = new Series<double>(this);
			}
			
			else if (State == State.DataLoaded)
			{				
				
				OFAIndicatorSTCORE1				= OFAIndicatorSTCORE(Close, 30, 70, OFAColorLogic.POC);
				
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
			
			
			Pocline[0] = EMA(OFAIndicatorSTCORE1.OFAPocPrice,Ma)[0];
			
		}

		#region Properties

		[Browsable(false)]
		[XmlIgnore]
		public Series<double> Pocline
		{
			get { return Values[0]; }
		}
		
		[NinjaScriptProperty]
		[Range(1, int.MaxValue)]
		[Display(Name="Ma", Order=1, GroupName="Parameters")]
		public int Ma
		{ get; set; }
		
		#endregion
		

	}
}

#region NinjaScript generated code. Neither change nor remove.

namespace NinjaTrader.NinjaScript.Indicators
{
	public partial class Indicator : NinjaTrader.Gui.NinjaScript.IndicatorRenderBase
	{
		private OFASampleCustomPOCEMA[] cacheOFASampleCustomPOCEMA;
		public OFASampleCustomPOCEMA OFASampleCustomPOCEMA(int ma)
		{
			return OFASampleCustomPOCEMA(Input, ma);
		}

		public OFASampleCustomPOCEMA OFASampleCustomPOCEMA(ISeries<double> input, int ma)
		{
			if (cacheOFASampleCustomPOCEMA != null)
				for (int idx = 0; idx < cacheOFASampleCustomPOCEMA.Length; idx++)
					if (cacheOFASampleCustomPOCEMA[idx] != null && cacheOFASampleCustomPOCEMA[idx].Ma == ma && cacheOFASampleCustomPOCEMA[idx].EqualsInput(input))
						return cacheOFASampleCustomPOCEMA[idx];
			return CacheIndicator<OFASampleCustomPOCEMA>(new OFASampleCustomPOCEMA(){ Ma = ma }, input, ref cacheOFASampleCustomPOCEMA);
		}
	}
}

namespace NinjaTrader.NinjaScript.MarketAnalyzerColumns
{
	public partial class MarketAnalyzerColumn : MarketAnalyzerColumnBase
	{
		public Indicators.OFASampleCustomPOCEMA OFASampleCustomPOCEMA(int ma)
		{
			return indicator.OFASampleCustomPOCEMA(Input, ma);
		}

		public Indicators.OFASampleCustomPOCEMA OFASampleCustomPOCEMA(ISeries<double> input , int ma)
		{
			return indicator.OFASampleCustomPOCEMA(input, ma);
		}
	}
}

namespace NinjaTrader.NinjaScript.Strategies
{
	public partial class Strategy : NinjaTrader.Gui.NinjaScript.StrategyRenderBase
	{
		public Indicators.OFASampleCustomPOCEMA OFASampleCustomPOCEMA(int ma)
		{
			return indicator.OFASampleCustomPOCEMA(Input, ma);
		}

		public Indicators.OFASampleCustomPOCEMA OFASampleCustomPOCEMA(ISeries<double> input , int ma)
		{
			return indicator.OFASampleCustomPOCEMA(input, ma);
		}
	}
}

#endregion
