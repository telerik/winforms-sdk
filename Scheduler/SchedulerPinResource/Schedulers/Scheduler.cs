using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Telerik.TestingCS.Helpers;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace Telerik.TestingCS.Controls.Schedulers;

public class Scheduler : Control
{
	public delegate void AppointmentDroppingEventHandler(object sender, AppointmentDroppingEventArgs e);

	public delegate void AppointmentResizingEventHandler(object sender, AppointmentResizingEventArgs e);

	public delegate void AppointmentDroppedEventHandler(object sender, AppointmentMovedEventArgs e);

	public delegate void SchedulerChangedEventHandler(object sender, CustomAppointment appointment);

	public delegate void AppointmentDoubleClickEventHandler(object sender, AppointmentDoubleClickEventArgs e);

	[CompilerGenerated]
	internal sealed class _Closure_0024__265_002D0
	{
		public CustomResource _0024VB_0024Local_resource;

		public _Closure_0024__265_002D0(_Closure_0024__265_002D0 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_resource = arg0._0024VB_0024Local_resource;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(IEvent a)
		{
			return a.ResourceId != null && a.ResourceId.Equals(_0024VB_0024Local_resource.Id);
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__265_002D1
	{
		public IEvent _0024VB_0024Local_currentApp;

		public _Closure_0024__265_002D1(_Closure_0024__265_002D1 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_currentApp = arg0._0024VB_0024Local_currentApp;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__1(IEvent other)
		{
			return other != _0024VB_0024Local_currentApp && DateTime.Compare(other.Start, _0024VB_0024Local_currentApp.End) < 0 && DateTime.Compare(other.End, _0024VB_0024Local_currentApp.Start) > 0;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__265_002D2
	{
		public SchedulerResourceHeaderCellElement _0024VB_0024Local_headerCell;

		public _Closure_0024__265_002D2(_Closure_0024__265_002D2 arg0)
		{
			if (arg0 != null)
			{
				_0024VB_0024Local_headerCell = arg0._0024VB_0024Local_headerCell;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__3(IResource r)
		{
			return r.Id != null && r.Id.Equals(_0024VB_0024Local_headerCell.ResourceId);
		}
	}

	public const int UNASSIGNED_ID = -1;

	private const int APPOINTMENT_STATUS_LOCKED = 5;

	private const int APPOINTMENT_STATUS_SEMIFLEXIBLE = 6;

	private const int APPOINTMENT_STATUS_FLEXIBLE = 7;

	private const int MIN_STANDARD_ROW_SLOTS = 1;

	private const int MAX_ROW_SLOTS = 4;

	private const int APPOINTMENT_HEIGHT_PX = 18;

	private const int ROW_SLOT_HEIGHT_PX = 20;

	private const int TIME_COLUMN_WIDTH_PX = 35;

	private const int RESOURCE_HEADER_WIDTH_PX = 180;

	private static readonly Color CELL_OUTSIDE_SHIFT_COLOUR = Color.DarkGray;

	private static readonly Color CELL_MAIN_SHIFT_COLOUR = Color.White;

	private static readonly Color CELL_EXTENDED_SHIFT_COLOUR = Color.Yellow;

	private static readonly Color CELL_ONCALL_COLOUR = Color.SandyBrown;

	private static readonly Color CELL_AVAILABLE_COLOUR = Color.LightBlue;

	private static readonly Color CELL_UNASSIGNED_COLOUR = Color.LightGray;

	private static readonly Color LEAD_OP_BORDER_COLOUR = Color.Black;

	private static readonly Color NON_LEAD_OP_BORDER_COLOUR = Color.White;

	private static readonly Color ERROR_BORDER_COLOUR = Color.Red;

	private static readonly Color ERROR_BACK_COLOUR = Color.MistyRose;

	private static readonly Color ERROR_FORE_COLOUR = Color.DarkRed;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TelerikScheduler")]
	private RadScheduler _TelerikScheduler;

	private DateTime _startDateTime;

	private DateTime _endDateTime;

	private DataTable _appointmentsData;

	private DataTable _resourcesData;

	private Color _unassignedForeColour;

	private Color _unassignedBackColour;

	private Color _defaultAssignedBackColour;

	private Color _defaultAssignedForeColour;

	private Color _minuteHeaderBackColor;

	private Color _hourHeaderBackColor;

	private static readonly Dictionary<int, GridRowStyle> _trafficLightCache = new Dictionary<int, GridRowStyle>();

	private static readonly GridRowStyle _defaultTrafficLightStyle = new GridRowStyle
	{
		CellBackColor = ColorTranslator.FromHtml("#99CC66"),
		CellForeColor = Color.Black
	};

	private Dictionary<string, CustomResource> _resourceByName;

	private Font _boldFont;

	private CustomAppointment _activeAppointment;

	private DateTime _dragPrevStart;

	private DateTime _dragPrevEnd;

	private int? _dragPrevResourceId;

	private bool _dragWasResized;

	private bool _isSyncingLinkedTasks;

	private bool _isPinningUnassigned;

	private RadScrollBarElement _resourceScrollBar;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private bool _IsInitialised;

	public string HasChangedField { get; set; }

	public string ErrorFlagField { get; set; }

	public string ErrorTextField { get; set; }

	public string SummaryField { get; set; }

	public string AppointmentDescField { get; set; }

	public string TeamScheduleIDField { get; set; }

	public string RosterIDField { get; set; }

	public string TaskIDField { get; set; }

	public string IsLeadOpField { get; set; }

	public string HasScheduleField { get; set; }

	public string ResourceIdField { get; set; }

	public string TrafficLightIDField { get; set; }

	public string StartDateTimeField { get; set; }

	public string EndDateTimeField { get; set; }

	public string DurationMinsField { get; set; }

	public string FixedStartDateTimeField { get; set; }

	public string FixedFinishDateTimeField { get; set; }

	public string StartAfterField { get; set; }

	public string FinishBeforeField { get; set; }

	public string IsInProgressField { get; set; }

	public string IsCompleteField { get; set; }

	public string MinDurationField { get; set; }

	public string ResourceIdColField { get; set; }

	public string ResourceNameField { get; set; }

	public string ResourceDescField { get; set; }

	public string ShiftStartDateTimeField { get; set; }

	public string ShiftEndDateTimeField { get; set; }

	public string ExtendedShiftEndDateTimeField { get; set; }

	public string IsOnCallField { get; set; }

	public string IsAvailableField { get; set; }

	public string SaveErrorMessage { get; set; }

	internal virtual RadScheduler TelerikScheduler
	{
		[CompilerGenerated]
		get
		{
			return _TelerikScheduler;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = TelerikScheduler_FontChanged;
			EventHandler value3 = TelerikScheduler_Resize;
			EventHandler<Telerik.WinControls.UI.AppointmentResizingEventArgs> value4 = TelerikScheduler_AppointmentResizing;
			EventHandler<AppointmentResizedEventArgs> value5 = TelerikScheduler_AppointmentResized;
			EventHandler<AppointmentMovingEventArgs> value6 = TelerikScheduler_AppointmentDropping;
			EventHandler<Telerik.WinControls.UI.AppointmentMovedEventArgs> value7 = TelerikScheduler_AppointmentDropped;
			EventHandler value8 = [SpecialName] [DebuggerHidden] (object a0, EventArgs a1) =>
			{
				TelerikScheduler_AppointmentDoubleClick(RuntimeHelpers.GetObjectValue(a0), (MouseEventArgs)a1);
			};
			EventHandler<SchedulerCellEventArgs> value9 = TelerikScheduler_CellFormatting;
			EventHandler<SchedulerAppointmentEventArgs> value10 = TelerikScheduler_AppointmentFormatting;
			ToolTipTextNeededEventHandler value11 = TelerikScheduler_ToolTipTextNeeded;
			SchedulerContextMenuOpeningEventHandler value12 = TelerikScheduler_ContextMenuOpening;
			EventHandler<AppointmentEditDialogShowingEventArgs> value13 = TelerikScheduler_AppointmentEditDialogShowing;
			RadScheduler radScheduler = _TelerikScheduler;
			if (radScheduler != null)
			{
				radScheduler.FontChanged -= value2;
				radScheduler.Resize -= value3;
				radScheduler.AppointmentResizing -= value4;
				radScheduler.AppointmentResized -= value5;
				radScheduler.AppointmentDropping -= value6;
				radScheduler.AppointmentDropped -= value7;
				radScheduler.AppointmentElementDoubleClick -= value8;
				radScheduler.CellFormatting -= value9;
				radScheduler.AppointmentFormatting -= value10;
				radScheduler.ToolTipTextNeeded -= value11;
				radScheduler.ContextMenuOpening -= value12;
				radScheduler.AppointmentEditDialogShowing -= value13;
			}
			_TelerikScheduler = value;
			radScheduler = _TelerikScheduler;
			if (radScheduler != null)
			{
				radScheduler.FontChanged += value2;
				radScheduler.Resize += value3;
				radScheduler.AppointmentResizing += value4;
				radScheduler.AppointmentResized += value5;
				radScheduler.AppointmentDropping += value6;
				radScheduler.AppointmentDropped += value7;
				radScheduler.AppointmentElementDoubleClick += value8;
				radScheduler.CellFormatting += value9;
				radScheduler.AppointmentFormatting += value10;
				radScheduler.ToolTipTextNeeded += value11;
				radScheduler.ContextMenuOpening += value12;
				radScheduler.AppointmentEditDialogShowing += value13;
			}
		}
	}

	public bool IsDirty { get; set; }

	public bool IsInitialised
	{
		[CompilerGenerated]
		get
		{
			return _IsInitialised;
		}
	}

	public int SuccessCount { get; set; }

	public int ErrorCount { get; set; }

	public DataTable AppointmentErrorData { get; set; }

	public bool HasError => ErrorCount > 0;

	public bool IsPartialSuccess => SuccessCount > 0;

	public bool IsSuccess => ErrorCount == 0;

	public override Color BackColor
	{
		get
		{
			return Color.White;
		}
		set
		{
			TelerikScheduler.BackColor = value;
		}
	}

	public override Color ForeColor
	{
		get
		{
			return Color.Black;
		}
		set
		{
			TelerikScheduler.ForeColor = value;
		}
	}

	public DataTable AppointmentData
	{
		get
		{
			return _appointmentsData;
		}
		set
		{
			_appointmentsData = value;
		}
	}

	public DataTable ResourceData
	{
		get
		{
			return _resourcesData;
		}
		set
		{
			_resourcesData = value;
		}
	}

	public event AppointmentDroppingEventHandler AppointmentDropping;

	public event AppointmentResizingEventHandler AppointmentResizing;

	public event AppointmentDroppedEventHandler AppointmentDropped;

	public event SchedulerChangedEventHandler SchedulerChanged;

	public event AppointmentDoubleClickEventHandler AppointmentDoubleClick;

	public Scheduler()
	{
		HasChangedField = "COLUMN_HASCHANGED";
		ErrorFlagField = "COLUMN_ERRORFLAG";
		ErrorTextField = "COLUMN_ERRORTEXT";
		SummaryField = "SummaryText";
		AppointmentDescField = "DescriptionText";
		TeamScheduleIDField = "TeamScheduleID";
		RosterIDField = "RosterID";
		TaskIDField = "TaskID";
		IsLeadOpField = "IsLeadOp";
		HasScheduleField = "HasSchedule";
		ResourceIdField = "RosterID";
		TrafficLightIDField = "TrafficLightID";
		StartDateTimeField = "ScheduleStartDateTime";
		EndDateTimeField = "ScheduleFinishDateTime";
		DurationMinsField = "CompositeDurationMins";
		FixedStartDateTimeField = "FixedStartDateTime";
		FixedFinishDateTimeField = "FixedFinishDateTime";
		StartAfterField = "StartAfterDateTime";
		FinishBeforeField = "FinishBeforeDateTime";
		IsInProgressField = "IsInProgress";
		IsCompleteField = "IsComplete";
		MinDurationField = "MinDurationMins";
		ResourceIdColField = "RosterID";
		ResourceNameField = "TeamMemberUserDisplayName";
		ResourceDescField = "DescriptionText";
		ShiftStartDateTimeField = "ShiftStartDateTime";
		ShiftEndDateTimeField = "ShiftEndDateTime";
		ExtendedShiftEndDateTimeField = "CompositeShiftEndDateTime";
		IsOnCallField = "IsOnCall";
		IsAvailableField = "IsAvailable";
		_unassignedForeColour = ColorTranslator.FromHtml("#111111");
		_unassignedBackColour = ColorTranslator.FromHtml("#ECECEC");
		_defaultAssignedBackColour = ColorTranslator.FromHtml("#99CC66");
		_defaultAssignedForeColour = Color.Black;
		_minuteHeaderBackColor = ColorTranslator.FromHtml("#FFFFFF");
		_hourHeaderBackColor = ColorTranslator.FromHtml("#CECECE");
		_resourceByName = new Dictionary<string, CustomResource>(StringComparer.Ordinal);
		_isSyncingLinkedTasks = false;
		_isPinningUnassigned = false;
		IsDirty = false;
		_IsInitialised = false;
		InitialiseComponent();
	}

	private void InitialiseComponent()
	{
		TelerikScheduler = new RadScheduler();
		SuspendLayout();
		TelerikScheduler.Dock = DockStyle.Fill;
		TelerikScheduler.Name = "_scheduler";
		TelerikScheduler.AppointmentTitleFormat = "{2}";
		TelerikScheduler.Font = StyleHelper.GetFont(8.25f);
		Dock = DockStyle.Fill;
		TelerikScheduler.ActiveViewType = SchedulerViewType.Timeline;
		TelerikScheduler.GroupType = GroupType.Resource;
		Controls.Add(TelerikScheduler);
		ResumeLayout(performLayout: true);
		_IsInitialised = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			DisposeCachedFont();
		}
		base.Dispose(disposing);
	}

	public void RefreshScheduler(DateTime startDateTime, DateTime endDateTime)
	{
		_startDateTime = startDateTime;
		_endDateTime = endDateTime;
		SchedulerTimelineView timelineView = TelerikScheduler.GetTimelineView();
		timelineView.StartDate = _startDateTime;
		timelineView.RangeStartDate = _startDateTime;
		timelineView.RangeEndDate = _endDateTime.AddSeconds(-1.0);
		timelineView.AllowResourcesScrolling = true;
		timelineView.ShowVerticalScrollBar = false;
		timelineView.ShowTimescale(Timescales.Minutes);
		TelerikScheduler.Statuses.Clear();
		TelerikScheduler.Statuses.Add(new AppointmentStatusInfo(5, "Locked", Color.Black, Color.Black, AppointmentStatusFillType.Solid));
		TelerikScheduler.Statuses.Add(new AppointmentStatusInfo(6, "SemiFlexible", Color.Gray, Color.Gray, AppointmentStatusFillType.Solid));
		TelerikScheduler.Statuses.Add(new AppointmentStatusInfo(7, "Flexible", Color.White, Color.White, AppointmentStatusFillType.Solid));
		TelerikScheduler.SuspendLayout();
		GroupType groupType = TelerikScheduler.GroupType;
		TelerikScheduler.GroupType = GroupType.None;
		try
		{
			TelerikScheduler.Appointments.Clear();
			TelerikScheduler.Resources.Clear();
			CustomResource customResource = null;
			if (_resourcesData != null)
			{
				foreach (DataRow row3 in _resourcesData.Rows)
				{
					CustomResource customResource2 = MapRowToResource(row3);
					if (customResource2 == null)
					{
						continue;
					}
					if (customResource2.IsUnAssigned || customResource2.Id.Equals(new EventId(-1)))
					{
						if (customResource == null)
						{
							customResource2.Name = "Not Scheduled";
							customResource2.IsUnAssigned = true;
							customResource = customResource2;
						}
					}
					else
					{
						TelerikScheduler.Resources.Add(customResource2);
					}
				}
			}
			if (customResource == null)
			{
				CustomResource customResource3 = new CustomResource();
				customResource3.Id = new EventId(-1);
				customResource3.Name = "Not Scheduled";
				customResource3.IsUnAssigned = true;
				customResource = customResource3;
			}
			TelerikScheduler.Resources.Add(customResource);
			RebuildResourceLookupCache();
			if (_appointmentsData != null)
			{
				foreach (DataRow row4 in _appointmentsData.Rows)
				{
					CustomAppointment customAppointment = MapRowToAppointment(row4);
					if (customAppointment != null)
					{
						TelerikScheduler.Appointments.Add(customAppointment);
					}
					if (customAppointment.ErrorFlag)
					{
						IsDirty = true;
					}
				}
			}
			SchedulerTimescale scaling = timelineView.GetScaling();
			scaling.DisplayedCellsCount = 64;
			TelerikScheduler.SchedulerElement.SetResourceHeaderAngleTransform(SchedulerViewType.Timeline, 0);
			TelerikScheduler.ActiveViewType = SchedulerViewType.Timeline;
			TelerikScheduler.GroupType = ((groupType == GroupType.None) ? GroupType.Resource : groupType);
			ApplyResourceHeaderWidth();
		}
		finally
		{
			TelerikScheduler.ResumeLayout(performLayout: false);
		}
		if (TelerikScheduler.SchedulerElement.ViewElement is TimelineGroupingByResourcesElement timelineGroupingByResourcesElement)
		{
			foreach (RadElement child in timelineGroupingByResourcesElement.Children)
			{
				if (child is SchedulerTimelineViewElement schedulerTimelineViewElement)
				{
					schedulerTimelineViewElement.AppointmentHeight = 18;
				}
			}
		}
		TelerikScheduler.SchedulerElement.ViewElement.InvalidateMeasure();
		TelerikScheduler.SchedulerElement.ViewElement.InvalidateArrange();
		AttachResourceScrollBar();
	}

	public void Clear()
	{
		IsDirty = false;
		ResetCounts();
		AppointmentErrorData = null;
		_appointmentsData = null;
		_resourcesData = null;
		_activeAppointment = null;
		_resourceByName.Clear();
		TelerikScheduler.Appointments.Clear();
		TelerikScheduler.Resources.Clear();
	}

	public void ResetCounts()
	{
		SuccessCount = 0;
		ErrorCount = 0;
		AppointmentErrorData = null;
	}

	public List<CustomAppointment> GetDirtyAppointments()
	{
		return (from a in TelerikScheduler.Appointments.OfType<CustomAppointment>()
			where a.HasChanged
			select a).ToList();
	}

	public List<DataRow> GetDirtyAppointmentRows()
	{
		return (from a in GetDirtyAppointments()
			where a.DataRow != null
			select a.DataRow).Distinct().ToList();
	}

	private void TelerikScheduler_FontChanged(object sender, EventArgs e)
	{
		DisposeCachedFont();
	}

	private void TelerikScheduler_Resize(object sender, EventArgs e)
	{
		AdjustRowHeightsBasedOnContent();
	}

	private void TelerikScheduler_AppointmentResizing(object sender, Telerik.WinControls.UI.AppointmentResizingEventArgs e)
	{
		CustomAppointment customAppointment = ResolveActiveAppointment();
		if (customAppointment == null)
		{
			return;
		}
		_activeAppointment = customAppointment;
		_dragPrevStart = customAppointment.Start;
		_dragPrevEnd = customAppointment.End;
		_dragPrevResourceId = GetResourceIdAsInt(customAppointment.ResourceId);
		_dragWasResized = true;
		TimeSpan timeSpan = _dragPrevEnd - _dragPrevStart;
		DateTime newStartDate = e.NewStartDate;
		TimeSpan newDuration = e.NewDuration;
		DateTime dateTime = e.NewStartDate + e.NewDuration;
		if (customAppointment.FixedStartDateTime.HasValue && DateTime.Compare(newStartDate, customAppointment.FixedStartDateTime.Value) < 0)
		{
			e.Cancel = true;
			return;
		}
		if (customAppointment.FixedFinishDateTime.HasValue && DateTime.Compare(dateTime, customAppointment.FixedFinishDateTime.Value) > 0)
		{
			e.Cancel = true;
			return;
		}
		if (customAppointment.StartAfterDateTime.HasValue && DateTime.Compare(newStartDate, customAppointment.StartAfterDateTime.Value) < 0)
		{
			e.Cancel = true;
			return;
		}
		if (customAppointment.FinishBeforeDateTime.HasValue && DateTime.Compare(dateTime, customAppointment.FinishBeforeDateTime.Value) > 0)
		{
			e.Cancel = true;
			return;
		}
		if (customAppointment.IsComplete && newDuration != timeSpan)
		{
			e.Cancel = true;
			return;
		}
		if (customAppointment.MinDuration.HasValue && customAppointment.MinDuration.Value > 0 && newDuration < TimeSpan.FromMinutes(customAppointment.MinDuration.Value))
		{
			e.Cancel = true;
			return;
		}
		AppointmentResizingEventArgs e2 = new AppointmentResizingEventArgs(customAppointment, customAppointment.DataRow, newStartDate, dateTime, newDuration);
		AppointmentResizing?.Invoke(this, e2);
		if (e2.Cancel)
		{
			e.Cancel = true;
		}
	}

	private void TelerikScheduler_AppointmentResized(object sender, AppointmentResizedEventArgs e)
	{
		CustomAppointment customAppointment = (e.Appointment as CustomAppointment) ?? ResolveActiveAppointment();
		if (customAppointment != null)
		{
			if (!customAppointment.HasChanged)
			{
				customAppointment.HasChanged = true;
				GridRowStyle trafficLight = GetTrafficLight(customAppointment.TrafficLightID);
				customAppointment.BackColour = trafficLight.CellBackColor;
				customAppointment.ForeColour = trafficLight.CellForeColor;
			}
			customAppointment.ErrorFlag = false;
			customAppointment.ErrorText = string.Empty;
			IsDirty = true;
			SyncAppointmentToSourceRow(customAppointment);
			SyncLinkedTaskTimes(customAppointment, _dragPrevStart, _dragPrevEnd);
			AdjustRowHeightsBasedOnContent();
			int? resourceIdAsInt = GetResourceIdAsInt(customAppointment.ResourceId);
			AppointmentDropped?.Invoke(this, new AppointmentMovedEventArgs(customAppointment, customAppointment.DataRow, _dragPrevStart, _dragPrevEnd, _dragPrevResourceId, customAppointment.Start, customAppointment.End, resourceIdAsInt, wasResized: true));
			SchedulerChanged?.Invoke(this, customAppointment);
			_activeAppointment = null;
		}
	}

	private void TelerikScheduler_AppointmentDropping(object sender, AppointmentMovingEventArgs e)
	{
		if (!(e.Appointment is CustomAppointment customAppointment))
		{
			return;
		}
		_activeAppointment = customAppointment;
		_dragPrevStart = customAppointment.Start;
		_dragPrevEnd = customAppointment.End;
		_dragPrevResourceId = GetResourceIdAsInt(customAppointment.ResourceId);
		_dragWasResized = false;
		DateTime newDate = e.NewDate;
		DateTime dateTime = newDate + customAppointment.Duration;
		int? resourceIdAsInt = GetResourceIdAsInt(e.NewResourceId);
		bool flag = !resourceIdAsInt.HasValue || resourceIdAsInt.Value == -1;
		CustomResource customResource = null;
		if (e.NewResourceId != null)
		{
			customResource = TelerikScheduler.Resources.FirstOrDefault([SpecialName] (IResource r) => r.Id.Equals(e.NewResourceId)) as CustomResource;
		}
		if (!flag)
		{
			if (customAppointment.IsComplete)
			{
				e.Cancel = true;
				return;
			}
			if (customAppointment.IsInProgress)
			{
				e.Cancel = true;
				return;
			}
			if (customAppointment.StartAfterDateTime.HasValue && DateTime.Compare(newDate, customAppointment.StartAfterDateTime.Value) < 0)
			{
				e.Cancel = true;
				return;
			}
			if (customAppointment.FinishBeforeDateTime.HasValue && DateTime.Compare(newDate, customAppointment.FinishBeforeDateTime.Value) > 0)
			{
				e.Cancel = true;
				return;
			}
			if (customResource != null && !customResource.IsUnAssigned)
			{
				if (DateTime.Compare(newDate, customResource.ShiftStartDateTime) < 0)
				{
					string text = $"This Operative's shift does not start until {customResource.ShiftStartDateTime:HH:mm}." + "\r\n\r\nAre you sure you want to make this change?";
					if (MessageBox.Show(text, "Boundary Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
					{
						e.Cancel = true;
						return;
					}
				}
				if (DateTime.Compare(dateTime, customResource.CompositeShiftEndDateTime) > 0)
				{
					string text2 = $"This Operative's shift ends at {customResource.CompositeShiftEndDateTime:HH:mm}." + "\r\n\r\nAre you sure you want to make this change?";
					if (MessageBox.Show(text2, "Boundary Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.No)
					{
						e.Cancel = true;
						return;
					}
				}
			}
		}
		AppointmentDroppingEventArgs e2 = new AppointmentDroppingEventArgs(customAppointment, customAppointment.DataRow, newDate, dateTime, resourceIdAsInt, customResource);
		AppointmentDropping?.Invoke(this, e2);
		if (e2.Cancel)
		{
			e.Cancel = true;
		}
	}

	private void TelerikScheduler_AppointmentDropped(object sender, EventArgs e)
	{
		CustomAppointment customAppointment = ResolveActiveAppointment();
		if (customAppointment != null)
		{
			bool flag = false;
			TimeSpan duration = customAppointment.Duration;
			if (customAppointment.FixedStartDateTime.HasValue && DateTime.Compare(customAppointment.Start, _dragPrevStart) != 0)
			{
				customAppointment.Start = _dragPrevStart;
				customAppointment.End = _dragPrevEnd;
			}
			else if (customAppointment.FixedFinishDateTime.HasValue && DateTime.Compare(customAppointment.End, _dragPrevEnd) != 0)
			{
				customAppointment.Start = _dragPrevStart;
				customAppointment.End = _dragPrevEnd;
			}
			if (customAppointment.FixedStartDateTime.HasValue && DateTime.Compare(customAppointment.Start, customAppointment.FixedStartDateTime.Value) != 0)
			{
				customAppointment.Start = customAppointment.FixedStartDateTime.Value;
				customAppointment.End = customAppointment.FixedStartDateTime.Value + duration;
				flag = true;
			}
			else if (customAppointment.FixedFinishDateTime.HasValue && DateTime.Compare(customAppointment.End, customAppointment.FixedFinishDateTime.Value) != 0)
			{
				customAppointment.Start = customAppointment.FixedFinishDateTime.Value - duration;
				customAppointment.End = customAppointment.FixedFinishDateTime.Value;
				flag = true;
			}
			else if (customAppointment.StartAfterDateTime.HasValue && DateTime.Compare(customAppointment.Start, customAppointment.StartAfterDateTime.Value) < 0)
			{
				customAppointment.Start = new DateTime(customAppointment.Start.Year, customAppointment.Start.Month, customAppointment.Start.Day, customAppointment.StartAfterDateTime.Value.Hour, customAppointment.StartAfterDateTime.Value.Minute, 0);
				customAppointment.End = customAppointment.Start + duration;
				flag = true;
			}
			else if (customAppointment.FinishBeforeDateTime.HasValue && DateTime.Compare(customAppointment.End, customAppointment.FinishBeforeDateTime.Value) > 0)
			{
				DateTime dateTime = customAppointment.FinishBeforeDateTime.Value.Add(-customAppointment.Duration);
				customAppointment.Start = new DateTime(customAppointment.Start.Year, customAppointment.Start.Month, customAppointment.Start.Day, dateTime.Hour, dateTime.Minute, 0);
				customAppointment.End = customAppointment.Start + duration;
				flag = true;
			}
			if (DateTime.Compare(customAppointment.Start, _dragPrevStart) != 0 || DateTime.Compare(customAppointment.End, _dragPrevEnd) != 0 || !customAppointment.ResourceId.Equals(new EventId(_dragPrevResourceId)))
			{
				customAppointment.HasChanged = true;
				customAppointment.ErrorFlag = false;
				customAppointment.ErrorText = string.Empty;
				customAppointment.StatusId = ResolveStatusId(customAppointment);
				IsDirty = true;
				SyncAppointmentToSourceRow(customAppointment);
				SyncLinkedTaskTimes(customAppointment, _dragPrevStart, _dragPrevEnd);
				AdjustRowHeightsBasedOnContent();
				int? resourceIdAsInt = GetResourceIdAsInt(customAppointment.ResourceId);
				AppointmentDropped?.Invoke(this, new AppointmentMovedEventArgs(customAppointment, customAppointment.DataRow, _dragPrevStart, _dragPrevEnd, _dragPrevResourceId, customAppointment.Start, customAppointment.End, resourceIdAsInt, _dragWasResized));
				SchedulerChanged?.Invoke(this, customAppointment);
			}
			_activeAppointment = null;
		}
	}

	private void TelerikScheduler_AppointmentDoubleClick(object sender, MouseEventArgs e)
	{
		if (!IsDirty)
		{
			CustomAppointment customAppointment = null;
			Point point = TelerikScheduler.PointToClient(Control.MousePosition);
			RadElement radElement = TelerikScheduler.SchedulerElement?.ElementTree?.GetElementAtPoint(point);
			AppointmentElement appointmentElement = (radElement as AppointmentElement) ?? radElement?.FindAncestor<AppointmentElement>();
			if (appointmentElement != null)
			{
				customAppointment = appointmentElement.Appointment as CustomAppointment;
			}
			if (customAppointment != null)
			{
				AppointmentDoubleClickEventArgs e2 = new AppointmentDoubleClickEventArgs(customAppointment, customAppointment.DataRow);
				AppointmentDoubleClick?.Invoke(this, e2);
			}
		}
	}

	private void TelerikScheduler_CellFormatting(object sender, SchedulerCellEventArgs e)
	{
		SchedulerCellElement cellElement = e.CellElement;
		if (cellElement == null)
		{
			return;
		}
		cellElement.ResetValue(VisualElement.BackColorProperty, ValueResetFlags.Local);
		cellElement.ResetValue(RadElement.MaxSizeProperty, ValueResetFlags.Local);
		cellElement.Font = TelerikScheduler.Font;
		cellElement.GradientStyle = GradientStyles.Solid;
		cellElement.DrawFill = true;
		if (cellElement is SchedulerResourceHeaderCellElement schedulerResourceHeaderCellElement)
		{
			CustomResource customResource = ResolveResourceForHeader(schedulerResourceHeaderCellElement.Text);
			if (customResource != null)
			{
				schedulerResourceHeaderCellElement.TextAlignment = ContentAlignment.MiddleLeft;
				schedulerResourceHeaderCellElement.Text = $"  {customResource.Name}";
				if (!customResource.IsUnAssigned)
				{
					schedulerResourceHeaderCellElement.ToolTipText = customResource.ResourceDesc;
				}
				ApplyResourceHeaderWidth();
				return;
			}
		}
		if (cellElement is SchedulerHeaderCellElement schedulerHeaderCellElement)
		{
			if (!schedulerHeaderCellElement.Text.Contains(":"))
			{
				schedulerHeaderCellElement.Text = $"{_startDateTime:dddd d\"th\" HH:mm} - {_endDateTime:dddd d\"th\" HH:mm}";
				schedulerHeaderCellElement.BackColor = BackColor;
			}
			else
			{
				if (schedulerHeaderCellElement.Date.Minute != 0)
				{
					schedulerHeaderCellElement.Text = schedulerHeaderCellElement.Date.ToString("mm");
					schedulerHeaderCellElement.BackColor = _minuteHeaderBackColor;
				}
				else
				{
					schedulerHeaderCellElement.Text = schedulerHeaderCellElement.Date.ToString("HH");
					schedulerHeaderCellElement.BackColor = _hourHeaderBackColor;
				}
				schedulerHeaderCellElement.MaxSize = new Size(35, 0);
			}
			ApplyCellBorder(cellElement);
			return;
		}
		cellElement.MaxSize = new Size(35, 0);
		SchedulerResourceCollection schedulerResourceCollection = cellElement.View?.GetResources();
		if (schedulerResourceCollection != null && schedulerResourceCollection.Count > 0 && schedulerResourceCollection[0] is CustomResource customResource2)
		{
			if (customResource2.IsUnAssigned)
			{
				cellElement.BackColor = CELL_UNASSIGNED_COLOUR;
			}
			else if (customResource2.IsAvailable)
			{
				cellElement.BackColor = CELL_AVAILABLE_COLOUR;
			}
			else if (DateTime.Compare(cellElement.Date, customResource2.ShiftStartDateTime) < 0 || DateTime.Compare(cellElement.Date, customResource2.CompositeShiftEndDateTime) >= 0)
			{
				cellElement.BackColor = CELL_OUTSIDE_SHIFT_COLOUR;
			}
			else if (DateTime.Compare(cellElement.Date, customResource2.ShiftEndDateTime) >= 0)
			{
				if (customResource2.IsOnCall)
				{
					cellElement.BackColor = CELL_ONCALL_COLOUR;
				}
				else
				{
					cellElement.BackColor = CELL_EXTENDED_SHIFT_COLOUR;
				}
			}
			else
			{
				cellElement.BackColor = CELL_MAIN_SHIFT_COLOUR;
			}
		}
		ApplyCellBorder(cellElement);
	}

	private void TelerikScheduler_AppointmentFormatting(object sender, SchedulerAppointmentEventArgs e)
	{
		if (!(e.Appointment is CustomAppointment customAppointment))
		{
			return;
		}
		e.AppointmentElement.ResetValue(VisualElement.ForeColorProperty, ValueResetFlags.Local);
		e.AppointmentElement.ResetValue(RadElement.StretchVerticallyProperty, ValueResetFlags.Local);
		e.AppointmentElement.ResetValue(RadElement.MinSizeProperty, ValueResetFlags.Local);
		e.AppointmentElement.ResetValue(RadElement.MaxSizeProperty, ValueResetFlags.Local);
		e.AppointmentElement.ResetValue(RadElement.MarginProperty, ValueResetFlags.Local);
		e.AppointmentElement.ResetValue(RadElement.PaddingProperty, ValueResetFlags.Local);
		e.AppointmentElement.ResetValue(LightVisualElement.BorderColorProperty, ValueResetFlags.Local);
		e.AppointmentElement.Margin = Padding.Empty;
		e.AppointmentElement.Padding = Padding.Empty;
		e.AppointmentElement.StretchVertically = false;
		e.AppointmentElement.MinSize = new Size(0, 18);
		e.AppointmentElement.MaxSize = new Size(int.MaxValue, 18);
		e.AppointmentElement.GradientStyle = GradientStyles.Solid;
		if (customAppointment.ErrorFlag)
		{
			e.AppointmentElement.BorderColor = ERROR_BORDER_COLOUR;
			e.AppointmentElement.BackColor = ERROR_BACK_COLOUR;
			e.AppointmentElement.ForeColor = ERROR_FORE_COLOUR;
			e.AppointmentElement.Font = new Font(TelerikScheduler.Font, FontStyle.Bold);
			return;
		}
		if ((customAppointment.IsLeadOp && customAppointment.HasSchedule) || !customAppointment.HasSchedule)
		{
			e.AppointmentElement.BorderColor = LEAD_OP_BORDER_COLOUR;
		}
		else
		{
			e.AppointmentElement.BorderColor = NON_LEAD_OP_BORDER_COLOUR;
		}
		if (customAppointment.HasChanged)
		{
			e.AppointmentElement.Font = new Font(TelerikScheduler.Font, FontStyle.Bold | FontStyle.Italic);
		}
		if (e.Appointment.ResourceId == null || e.Appointment.ResourceId.Equals(new EventId(-1)))
		{
			e.AppointmentElement.ForeColor = _unassignedForeColour;
			e.AppointmentElement.BackColor = _unassignedBackColour;
			return;
		}
		Color foreColor = ((customAppointment.ForeColour.HasValue && !customAppointment.ForeColour.Value.IsEmpty) ? customAppointment.ForeColour.Value : _defaultAssignedForeColour);
		Color backColor = ((customAppointment.BackColour.HasValue && !customAppointment.BackColour.Value.IsEmpty) ? customAppointment.BackColour.Value : _defaultAssignedBackColour);
		e.AppointmentElement.ForeColor = foreColor;
		e.AppointmentElement.BackColor = backColor;
	}

	private static int ResolveStatusId(CustomAppointment app)
	{
		if (app.FixedStartDateTime.HasValue || app.FixedFinishDateTime.HasValue)
		{
			return 5;
		}
		if (app.StartAfterDateTime.HasValue || app.FinishBeforeDateTime.HasValue)
		{
			return 6;
		}
		return 7;
	}

	private void TelerikScheduler_ToolTipTextNeeded(object sender, ToolTipTextNeededEventArgs e)
	{
		Point point = TelerikScheduler.PointToClient(Control.MousePosition);
		RadElement elementAtPoint = TelerikScheduler.SchedulerElement.ElementTree.GetElementAtPoint(point);
		AppointmentElement appointmentElement = (elementAtPoint as AppointmentElement) ?? elementAtPoint?.FindAncestor<AppointmentElement>();
		if (appointmentElement != null && appointmentElement.Appointment is CustomAppointment customAppointment)
		{
			if (customAppointment.ErrorFlag && !string.IsNullOrEmpty(customAppointment.ErrorText))
			{
				e.ToolTipText = $"Error: {customAppointment.ErrorText}" + "\r\n\r\n" + customAppointment.Description;
			}
			else
			{
				e.ToolTipText = customAppointment.Description;
			}
			e.ToolTip.AutoPopDelay = 6000000;
			e.ToolTip.InitialDelay = 1000;
		}
	}

	private void TelerikScheduler_ContextMenuOpening(object sender, SchedulerContextMenuOpeningEventArgs e)
	{
		RadElement element = e.Element;
		if (e.Element is AppointmentElement || e.Element is SchedulerHeaderCellElement || e.Element is SchedulerResourceHeaderCellElement || e.Element is TimelineGroupingByResourcesElement || e.Element is SchedulerCellElement || (element != null && (element.FindAncestor<SchedulerHeaderCellElement>() != null || element.FindAncestor<SchedulerResourceHeaderCellElement>() != null || element.FindAncestor<SchedulerCellElement>() != null)))
		{
			e.Cancel = true;
		}
	}

	private void TelerikScheduler_AppointmentEditDialogShowing(object sender, AppointmentEditDialogShowingEventArgs e)
	{
		e.Cancel = true;
	}

	private void SyncLinkedTaskTimes(CustomAppointment customApp, DateTime previousStart, DateTime previousEnd)
	{
		if (_isSyncingLinkedTasks || customApp == null || !customApp.TaskID.HasValue)
		{
			return;
		}
		TimeSpan timeSpan = customApp.Start - previousStart;
		TimeSpan timeSpan2 = customApp.End - previousEnd;
		if (timeSpan == TimeSpan.Zero && timeSpan2 == TimeSpan.Zero)
		{
			return;
		}
		List<CustomAppointment> list = (from a in TelerikScheduler.Appointments.OfType<CustomAppointment>()
			where a != customApp && a.TaskID.HasValue && a.TaskID.Equals(customApp.TaskID)
			select a).ToList();
		if (list.Count == 0)
		{
			return;
		}
		_isSyncingLinkedTasks = true;
		try
		{
			foreach (CustomAppointment item in list)
			{
				if (!item.IsComplete)
				{
					DateTime start = customApp.Start;
					DateTime dateTime = customApp.End;
					if (DateTime.Compare(dateTime, start) <= 0)
					{
						dateTime = start + TimeSpan.FromMinutes(Math.Max(1, checked((int)Math.Round(item.Duration.TotalMinutes))));
					}
					item.Start = start;
					item.End = dateTime;
					item.HasChanged = true;
					item.ErrorFlag = false;
					item.ErrorText = string.Empty;
					item.StatusId = ResolveStatusId(item);
					if (item.DataRow != null)
					{
						SyncAppointmentToSourceRow(item);
					}
					SchedulerChanged?.Invoke(this, item);
				}
			}
			TelerikScheduler.SchedulerElement?.ViewElement?.InvalidateMeasure();
			TelerikScheduler.SchedulerElement?.ViewElement?.InvalidateArrange();
			TelerikScheduler.Invalidate();
		}
		finally
		{
			_isSyncingLinkedTasks = false;
		}
	}

	private void ApplyResourceHeaderWidth()
	{
		if (TelerikScheduler.SchedulerElement?.ViewElement is TimelineGroupingByResourcesElement { ResourceHeaderWidth: not 180 } timelineGroupingByResourcesElement)
		{
			timelineGroupingByResourcesElement.ResourceHeaderWidth = 180;
		}
	}

	private Font GetBoldFont()
	{
		if (_boldFont == null)
		{
			_boldFont = new Font(TelerikScheduler.Font, FontStyle.Bold);
		}
		return _boldFont;
	}

	private void DisposeCachedFont()
	{
		if (_boldFont != null)
		{
			_boldFont.Dispose();
			_boldFont = null;
		}
	}

	private void RebuildResourceLookupCache()
	{
		_resourceByName.Clear();
		foreach (CustomResource item in TelerikScheduler.Resources.OfType<CustomResource>())
		{
			if (!string.IsNullOrEmpty(item.Name) && !_resourceByName.ContainsKey(item.Name))
			{
				_resourceByName.Add(item.Name, item);
			}
		}
	}

	private CustomResource ResolveResourceForHeader(string headerText)
	{
		if (string.IsNullOrEmpty(headerText) || _resourceByName.Count == 0)
		{
			return null;
		}
		string text = headerText.TrimStart();
		int num = text.IndexOf("\n");
		string text2 = ((num >= 0) ? text.Substring(0, num) : text);
		CustomResource value = null;
		if (_resourceByName.TryGetValue(text2, out value))
		{
			return value;
		}
		return _resourceByName.Values.FirstOrDefault([SpecialName] (CustomResource r) => text2.StartsWith(r.Name, StringComparison.Ordinal));
	}

	private static void ApplyCellBorder(SchedulerCellElement cell)
	{
		if (cell != null)
		{
			cell.BorderWidth = 1f;
			cell.BorderBoxStyle = BorderBoxStyle.SingleBorder;
			cell.BorderColor = Color.Gray;
		}
	}

	private CustomResource MapRowToResource(DataRow row)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(row.Field<object>(ResourceIdColField));
		if (objectValue == null || Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			return null;
		}
		int? num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
		string name = Convert.ToString(RuntimeHelpers.GetObjectValue(row.Field<object>(ResourceNameField) ?? string.Empty));
		string resourceDesc = row.Field<object>(ResourceDescField) as string;
		object objectValue2 = RuntimeHelpers.GetObjectValue(row.Field<object>(ShiftStartDateTimeField));
		object objectValue3 = RuntimeHelpers.GetObjectValue(row.Field<object>(ShiftEndDateTimeField));
		object objectValue4 = RuntimeHelpers.GetObjectValue(row.Field<object>(ExtendedShiftEndDateTimeField));
		DateTime shiftStartDateTime = ((objectValue2 != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2))) ? Convert.ToDateTime(RuntimeHelpers.GetObjectValue(objectValue2)) : _startDateTime);
		DateTime shiftEndDateTime = ((objectValue3 != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue3))) ? Convert.ToDateTime(RuntimeHelpers.GetObjectValue(objectValue3)) : _endDateTime);
		DateTime? extendedShiftEnd = ((objectValue4 != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue4))) ? new DateTime?(Convert.ToDateTime(RuntimeHelpers.GetObjectValue(objectValue4))) : ((DateTime?)null));
		bool? flag;
		if (num.HasValue)
		{
			int? num2 = num;
			flag = (num2.HasValue ? new bool?(num2 == -1) : ((bool?)null));
		}
		else
		{
			flag = true;
		}
		bool? flag2 = flag;
		bool value = flag2.Value;
		bool isOnCall = row.Field<bool>(IsOnCallField);
		bool isAvailable = row.Field<bool>(IsAvailableField);
		return new CustomResource(num.Value, name, resourceDesc, shiftStartDateTime, shiftEndDateTime, extendedShiftEnd, value, isOnCall, isAvailable)
		{
			SourceRow = row
		};
	}

	private CustomAppointment MapRowToAppointment(DataRow row)
	{
		DateTime value = row.Field<DateTime?>(StartDateTimeField).Value;
		int value2 = row.Field<int?>(DurationMinsField).Value;
		string summary = row.Field<string>(SummaryField);
		string appointmentDesc = row.Field<string>(AppointmentDescField);
		object objectValue = RuntimeHelpers.GetObjectValue(row.Field<object>(ResourceIdField));
		int value3 = -1;
		if (objectValue != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue)))
		{
			value3 = Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue));
		}
		int? num = row.Field<int?>(TeamScheduleIDField);
		int? rosterID = row.Field<int?>(RosterIDField);
		int? taskID = row.Field<int?>(TaskIDField);
		int? trafficLightID = row.Field<int?>(TrafficLightIDField);
		DateTime? startAfterDateTime = row.Field<DateTime?>(StartAfterField);
		DateTime? finishBeforeDateTime = row.Field<DateTime?>(FinishBeforeField);
		DateTime? fixedStartDateTime = row.Field<DateTime?>(FixedStartDateTimeField);
		DateTime? fixedFinishDateTime = row.Field<DateTime?>(FixedFinishDateTimeField);
		bool isInProgress = row.Field<bool>(IsInProgressField);
		bool isComplete = row.Field<bool>(IsCompleteField);
		int? minDuration = row.Field<int?>(MinDurationField);
		bool isLeadOp = false;
		bool hasSchedule = false;
		bool errorFlag = false;
		if (row.Table != null && row.Table.Columns.Contains(ErrorFlagField))
		{
			errorFlag = row.Field<bool?>(ErrorFlagField) == true;
		}
		string errorText = string.Empty;
		if (row.Table != null && row.Table.Columns.Contains(ErrorTextField))
		{
			errorText = row.Field<string>(ErrorTextField) ?? string.Empty;
		}
		CustomAppointment customAppointment = new CustomAppointment(summary, value, value2, trafficLightID, rosterID, taskID, num, appointmentDesc, value3, hasChanged: false, fixedStartDateTime, fixedFinishDateTime, startAfterDateTime, finishBeforeDateTime, isInProgress, isComplete, minDuration, isLeadOp, hasSchedule);
		customAppointment.DataRow = row;
		customAppointment.StatusId = ResolveStatusId(customAppointment);
		customAppointment.AppointmentId = num;
		customAppointment.ErrorFlag = errorFlag;
		customAppointment.ErrorText = errorText;
		return customAppointment;
	}

	private void SyncAppointmentToSourceRow(CustomAppointment appointment)
	{
		DataRow dataRow = appointment.DataRow;
		if (dataRow != null)
		{
			dataRow.SetField(StartDateTimeField, (DateTime?)appointment.Start);
			dataRow.SetField(EndDateTimeField, (DateTime?)appointment.End);
			dataRow.SetField(DurationMinsField, (int?)checked((int)Math.Round(appointment.Duration.TotalMinutes)));
			int value = GetResourceIdAsInt(appointment.ResourceId).Value;
			appointment.RosterID = ((value == -1) ? ((int?)null) : new int?(value));
			dataRow.SetField(ResourceIdField, RuntimeHelpers.GetObjectValue((value == -1) ? DBNull.Value : ((object)value)));
			if (dataRow.Table != null && dataRow.Table.Columns.Contains(ErrorFlagField))
			{
				dataRow.SetField(ErrorFlagField, (bool?)appointment.ErrorFlag);
			}
			if (dataRow.Table != null && dataRow.Table.Columns.Contains(ErrorTextField))
			{
				dataRow.SetField(ErrorTextField, appointment.ErrorText);
			}
		}
	}

	public void AdjustRowHeightsBasedOnContent()
	{
		if (!(TelerikScheduler.ActiveView is SchedulerTimelineView schedulerTimelineView) || TelerikScheduler.GroupType != GroupType.Resource || !(TelerikScheduler.SchedulerElement.ViewElement is TimelineGroupingByResourcesElement timelineGroupingByResourcesElement))
		{
			return;
		}
		schedulerTimelineView.ShowVerticalScrollBar = false;
		Dictionary<object, int> dictionary = new Dictionary<object, int>();
		int num = 0;
		checked
		{
			int num2 = TelerikScheduler.Resources.Count - 1;
			_Closure_0024__265_002D0 obj = default;
			_Closure_0024__265_002D1 obj2 = default;
			for (int i = 0; i <= num2; i++)
			{
				obj = new _Closure_0024__265_002D0(obj);
				obj._0024VB_0024Local_resource = TelerikScheduler.Resources[i] as CustomResource;
				if (obj._0024VB_0024Local_resource == null)
				{
					continue;
				}
				List<IEvent> list = TelerikScheduler.Appointments.Where(obj._Lambda_0024__0).ToList();
				int num3 = 1;
				foreach (IEvent item in list)
				{
					obj2 = new _Closure_0024__265_002D1(obj2);
					obj2._0024VB_0024Local_currentApp = item;
					int num4 = Enumerable.Count(list, obj2._Lambda_0024__1);
					if (num4 + 1 > num3)
					{
						num3 = num4 + 1;
					}
				}
				num3 = Math.Min(obj._0024VB_0024Local_resource.IsUnAssigned ? 8 : 4, num3);
				num3 = Math.Max(1, num3);
				dictionary[obj._0024VB_0024Local_resource.Id] = num3;
				num += num3;
			}
			int num5 = Math.Max(18, 20);
			int num6 = Math.Max(num5, TelerikScheduler.Height - 40 - 15);
			int val = Math.Max(1, unchecked(num6 / num5));
			schedulerTimelineView.ResourcesPerView = Math.Max(1, Math.Min(Math.Max(1, num), val));
			schedulerTimelineView.GroupSeparatorWidth = 0;
			timelineGroupingByResourcesElement.InvalidateMeasure();
			timelineGroupingByResourcesElement.InvalidateArrange();
			TelerikScheduler.SchedulerElement.UpdateLayout();
			if (PinUnassignedResource(timelineGroupingByResourcesElement, schedulerTimelineView.ResourcesPerView))
			{
				TelerikScheduler.SchedulerElement.UpdateLayout();
			}
			SchedulerResourcesHeaderElement resourcesHeader = timelineGroupingByResourcesElement.ResourcesHeader;
			object obj3;
			if (resourcesHeader == null)
			{
				obj3 = null;
			}
			else
			{
				RadElementCollection children = resourcesHeader.Children;
				obj3 = ((children != null) ? (from c in children.OfType<SchedulerResourceHeaderCellElement>()
					orderby c.ControlBoundingRectangle.Y
					select c).ToList() : null);
			}
			List<SchedulerResourceHeaderCellElement> list2 = (List<SchedulerResourceHeaderCellElement>)obj3;
			int num7 = Math.Min(TelerikScheduler.Resources.Count, schedulerTimelineView.ResourcesPerView);
			if (list2 != null && list2.Count > 0)
			{
				int num8 = Math.Min(list2.Count, num7);
				int num9 = num8 - 1;
				_Closure_0024__265_002D2 obj4 = default;
				for (int num10 = 0; num10 <= num9; num10++)
				{
					obj4 = new _Closure_0024__265_002D2(obj4);
					obj4._0024VB_0024Local_headerCell = list2[num10];
					int value = 1;
					if (obj4._0024VB_0024Local_headerCell.ResourceId != null)
					{
						IResource resource = TelerikScheduler.Resources.FirstOrDefault(obj4._Lambda_0024__3);
						if (resource != null)
						{
							dictionary.TryGetValue(resource.Id, out value);
						}
					}
					timelineGroupingByResourcesElement.SetResourceSize(num10, Math.Max(1, value));
				}
			}
			else
			{
				int num11 = num7 - 1;
				for (int num12 = 0; num12 <= num11; num12++)
				{
					IResource resource2 = TelerikScheduler.Resources[num12];
					int value2 = 1;
					if (resource2 != null && resource2.Id != null)
					{
						dictionary.TryGetValue(resource2.Id, out value2);
					}
					timelineGroupingByResourcesElement.SetResourceSize(num12, Math.Max(1, value2));
				}
			}
			timelineGroupingByResourcesElement.InvalidateMeasure();
			timelineGroupingByResourcesElement.InvalidateArrange();
			TelerikScheduler.SchedulerElement.UpdateLayout();
		}
	}

	private void AttachResourceScrollBar()
	{
		RadScrollBarElement radScrollBarElement = ((TelerikScheduler.SchedulerElement?.ViewElement is TimelineGroupingByResourcesElement timelineGroupingByResourcesElement) ? timelineGroupingByResourcesElement.ResourceScrollBar : null);
		if (radScrollBarElement != _resourceScrollBar)
		{
			if (_resourceScrollBar != null)
			{
				_resourceScrollBar.ValueChanged -= ResourceScrollBar_ValueChanged;
			}
			_resourceScrollBar = radScrollBarElement;
			if (_resourceScrollBar != null)
			{
				_resourceScrollBar.ValueChanged += ResourceScrollBar_ValueChanged;
			}
		}
	}

	private void ResourceScrollBar_ValueChanged(object sender, EventArgs e)
	{
		if (!_isPinningUnassigned)
		{
			AdjustRowHeightsBasedOnContent();
		}
	}

	private bool PinUnassignedResource(TimelineGroupingByResourcesElement viewElement, int resourcesPerView)
	{
		if (_isPinningUnassigned)
		{
			return false;
		}
		CustomResource customResource = TelerikScheduler.Resources.OfType<CustomResource>().FirstOrDefault([SpecialName] (CustomResource r) => r.IsUnAssigned);
		if (customResource == null)
		{
			return false;
		}
		int count = TelerikScheduler.Resources.Count;
		int num = ((viewElement.ResourceScrollBar != null) ? viewElement.ResourceScrollBar.Value : 0);
		int num2 = Math.Max(0, checked(Math.Min(count - 1, num + Math.Max(1, resourcesPerView) - 1)));
		int num3 = TelerikScheduler.Resources.IndexOf(customResource);
		if (num3 == num2)
		{
			return false;
		}
		_isPinningUnassigned = true;
		try
		{
			TelerikScheduler.Resources.RemoveAt(num3);
			TelerikScheduler.Resources.Insert(num2, customResource);
			AttachResourceScrollBar();
			if (_resourceScrollBar != null && _resourceScrollBar.Value != num)
			{
				_resourceScrollBar.Value = Math.Max(_resourceScrollBar.Minimum, Math.Min(_resourceScrollBar.Maximum, num));
			}
		}
		finally
		{
			_isPinningUnassigned = false;
		}
		return true;
	}

	private CustomAppointment ResolveActiveAppointment()
	{
		if (_activeAppointment != null)
		{
			return _activeAppointment;
		}
		Point point = TelerikScheduler.PointToClient(Control.MousePosition);
		RadElement radElement = TelerikScheduler.SchedulerElement?.ElementTree?.GetElementAtPoint(point);
		AppointmentElement appointmentElement = (radElement as AppointmentElement) ?? radElement?.FindAncestor<AppointmentElement>();
		if (appointmentElement != null)
		{
			return appointmentElement.Appointment as CustomAppointment;
		}
		return TelerikScheduler.Appointments.OfType<CustomAppointment>().FirstOrDefault();
	}

	private static int? GetResourceIdAsInt(object eventId)
	{
		int? result;
		if (eventId == null || Information.IsDBNull(RuntimeHelpers.GetObjectValue(eventId)))
		{
			result = null;
		}
		else
		{
			object obj = RuntimeHelpers.GetObjectValue(eventId);
			if (eventId is EventId)
			{
				EventId eventId2 = (EventId)eventId;
				obj = eventId2.ToString();
			}
			if (obj != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(obj)))
			{
				result = ((!int.TryParse(obj.ToString(), out var result2)) ? ((int?)null) : new int?(result2));
			}
			else
			{
				result = null;
			}
		}
		return result;
	}

	internal static GridRowStyle GetTrafficLight(int? trafficLightID)
	{
		if (!trafficLightID.HasValue)
		{
			return _defaultTrafficLightStyle;
		}
		GridRowStyle value = null;
		int value2 = trafficLightID.Value;
		lock (_trafficLightCache)
		{
			if (!_trafficLightCache.TryGetValue(value2, out value))
			{
				Color cellBackColor = _defaultTrafficLightStyle.CellBackColor;
				Color cellForeColor = _defaultTrafficLightStyle.CellForeColor;
				if (cellBackColor.IsEmpty)
				{
					cellBackColor = _defaultTrafficLightStyle.CellBackColor;
				}
				if (cellForeColor.IsEmpty)
				{
					cellForeColor = _defaultTrafficLightStyle.CellForeColor;
				}
				value = new GridRowStyle
				{
					CellBackColor = cellBackColor,
					CellForeColor = cellForeColor
				};
				_trafficLightCache[value2] = value;
			}
		}
		return value;
	}
}
