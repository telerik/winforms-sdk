using System;
using System.ComponentModel;
using System.Data;

namespace Telerik.TestingCS.Controls.Schedulers;

public class AppointmentDroppingEventArgs : CancelEventArgs
{
	public CustomAppointment Appointment { get; }

	public DataRow SourceRow { get; }

	public DateTime NewStart { get; }

	public DateTime NewEnd { get; }

	public int? NewResourceId { get; }

	public CustomResource TargetResource { get; }

	public AppointmentDroppingEventArgs(CustomAppointment appointment, DataRow sourceRow, DateTime newStart, DateTime newEnd, int? newResourceId, CustomResource targetResource)
		: base(cancel: false)
	{
		Appointment = appointment;
		SourceRow = sourceRow;
		NewStart = newStart;
		NewEnd = newEnd;
		NewResourceId = newResourceId;
		TargetResource = targetResource;
	}
}
