using System;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using Telerik.TestingCS.Helpers;
using Telerik.WinControls.UI;

namespace Telerik.TestingCS.Controls.Schedulers;

public class CustomAppointment : Appointment
{
	public object AppointmentId
	{
		get;
		[CompilerGenerated]
		set
		{
			field = RuntimeHelpers.GetObjectValue(value);
		}
	}

	public int? TeamScheduleID { get; set; }

	public int? PrevTeamScheduleID { get; set; }

	public int? TaskID { get; set; }

	public int? RosterID { get; set; }

	public bool IsLeadOp { get; set; }

	public bool HasSchedule { get; set; }

	public bool HasChanged { get; set; }

	public bool ErrorFlag { get; set; }

	public string ErrorText { get; set; }

	public int? TrafficLightID { get; set; }

	public DateTime? FixedStartDateTime { get; set; }

	public DateTime? FixedFinishDateTime { get; set; }

	public DateTime? StartAfterDateTime { get; set; }

	public DateTime? FinishBeforeDateTime { get; set; }

	public bool IsInProgress { get; set; }

	public bool IsComplete { get; set; }

	public int? MinDuration { get; set; }

	public Color? BackColour { get; set; }

	public Color? ForeColour { get; set; }

	public DataRow DataRow { get; set; }

	public CustomAppointment()
	{
		IsLeadOp = false;
		HasSchedule = false;
		HasChanged = false;
		ErrorFlag = false;
		ErrorText = string.Empty;
		TrafficLightID = null;
	}

	public CustomAppointment(string summary, DateTime startDateTime, int durationMins, int? trafficLightID, int? rosterID = null, int? taskID = null, int? teamScheduleID = null, string appointmentDesc = null, int? resourceID = null, bool hasChanged = false, DateTime? fixedStartDateTime = null, DateTime? fixedFinishDateTime = null, DateTime? startAfterDateTime = null, DateTime? finishBeforeDateTime = null, bool isInProgress = false, bool isComplete = false, int? minDuration = null, bool isLeadOp = false, bool hasSchedule = false)
		: base(startDateTime, TimeSpan.FromMinutes(durationMins), summary, appointmentDesc)
	{
		IsLeadOp = false;
		HasSchedule = false;
		HasChanged = false;
		ErrorFlag = false;
		ErrorText = string.Empty;
		TrafficLightID = null;
		ResourceId = new EventId(resourceID ?? (-1));
		TeamScheduleID = teamScheduleID;
		PrevTeamScheduleID = teamScheduleID;
		RosterID = rosterID;
		TaskID = taskID;
		HasChanged = hasChanged;
		TrafficLightID = trafficLightID;
		StartAfterDateTime = startAfterDateTime;
		FinishBeforeDateTime = finishBeforeDateTime;
		FixedStartDateTime = fixedStartDateTime;
		FixedFinishDateTime = fixedFinishDateTime;
		IsInProgress = isInProgress;
		IsComplete = isComplete;
		MinDuration = minDuration;
		IsLeadOp = isLeadOp;
		HasSchedule = hasSchedule;
		GridRowStyle trafficLight = Scheduler.GetTrafficLight(trafficLightID);
		BackColour = trafficLight.CellBackColor;
		ForeColour = trafficLight.CellForeColor;
	}
}
