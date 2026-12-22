using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Telerik.TestingCS.Controls.Schedulers;

namespace Telerik.TestingCS;

[DesignerGenerated]
public class Form1 : Form
{
	private IContainer components;

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(800, 450);
		this.Font = new System.Drawing.Font("Segoe UI", 9F);
		this.Text = "Scheduler";
	}

	public Form1()
	{
		InitializeComponent();
		Scheduler scheduler = new Scheduler();
		DateTime baseDate = DateTime.Today.AddDays(1.0);
		Height = 500;
		Width = 1024;
		Controls.Add(scheduler);
		TestData.BuildTestData(baseDate);
		scheduler.ResourceData = TestData.ResourceData;
		scheduler.AppointmentData = TestData.AppointmentData;
		scheduler.RefreshScheduler(baseDate.AddHours(4.0), baseDate.AddHours(28.0));
	}
}
