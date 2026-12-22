using System;
using System.Drawing;

namespace Telerik.TestingCS.Helpers;

public class StyleHelper
{
	private static readonly Random rand = new Random();

	public static Font GetFont(float fontSize, bool isBold = false, bool isItalic = false)
	{
		FontStyle fontStyle = FontStyle.Regular;
		if (isBold)
		{
			fontStyle = FontStyle.Bold;
		}
		if (isItalic)
		{
			fontStyle |= FontStyle.Italic;
		}
		return new Font(new FontFamily("Segoe UI"), fontSize, fontStyle);
	}

	public static Color RandomColour()
	{
		return Color.FromArgb(rand.Next(256), rand.Next(256), rand.Next(256));
	}
}
