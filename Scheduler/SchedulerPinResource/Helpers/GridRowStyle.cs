using System.Drawing;

namespace Telerik.TestingCS.Helpers;

internal class GridRowStyle
{
	internal Color CellBackColor { get; set; }

	internal Color CellForeColor { get; set; }

	internal FontStyle CellFontStyle { get; set; }

	internal static GridRowStyle Deleted
	{
		get
		{
			GridRowStyle gridRowStyle = new GridRowStyle();
			gridRowStyle.CellBackColor = Color.Black;
			gridRowStyle.CellForeColor = Color.Red;
			gridRowStyle.CellFontStyle = FontStyle.Bold | FontStyle.Strikeout;
			return gridRowStyle;
		}
	}

	// C# has no syntax for parameterized property 'ReadOnly'.
	internal static GridRowStyle get_ReadOnly(bool hasChanged = false)
	{
		GridRowStyle gridRowStyle = new GridRowStyle();
		gridRowStyle.CellBackColor = ColorTranslator.FromHtml("#ecececec");
		gridRowStyle.CellForeColor = Color.Black;
		if (hasChanged)
		{
			gridRowStyle.CellFontStyle = FontStyle.Bold;
		}
		return gridRowStyle;
	}

	// C# has no syntax for parameterized property 'Editable'.
	internal static GridRowStyle get_Editable(bool hasChanged = false)
	{
		GridRowStyle gridRowStyle = new GridRowStyle();
		gridRowStyle.CellBackColor = Color.White;
		gridRowStyle.CellForeColor = Color.Black;
		if (hasChanged)
		{
			gridRowStyle.CellFontStyle = FontStyle.Bold;
		}
		return gridRowStyle;
	}

	internal static GridRowStyle Invalid
	{
		get
		{
			GridRowStyle gridRowStyle = new GridRowStyle();
			gridRowStyle.CellBackColor = Color.LightPink;
			gridRowStyle.CellForeColor = Color.Black;
			return gridRowStyle;
		}
	}

	internal static GridRowStyle Separator
	{
		get
		{
			GridRowStyle gridRowStyle = new GridRowStyle();
			gridRowStyle.CellBackColor = Color.LightGray;
			return gridRowStyle;
		}
	}

	// C# has no syntax for parameterized property 'TrafficLight'.
	internal static GridRowStyle get_TrafficLight(int? trafficLightID, bool hasChanged = false)
	{
		GridRowStyle gridRowStyle = new GridRowStyle();
		if (trafficLightID.HasValue)
		{
			gridRowStyle.CellBackColor = Color.RebeccaPurple;
			gridRowStyle.CellForeColor = Color.White;
		}
		if (hasChanged)
		{
			gridRowStyle.CellFontStyle = FontStyle.Bold;
		}
		return gridRowStyle;
	}

	public GridRowStyle()
	{
		CellFontStyle = FontStyle.Regular;
	}
}
