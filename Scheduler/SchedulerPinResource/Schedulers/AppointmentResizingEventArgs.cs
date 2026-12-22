using System;
using System.ComponentModel;
using System.Data;

namespace Telerik.TestingCS.Controls.Schedulers;

public class AppointmentResizingEventArgs : CancelEventArgs
{
	public CustomAppointment Appointment { get; }

	public DataRow SourceRow { get; }

	public DateTime NewStart { get; }

	public DateTime NewEnd { get; }

	public TimeSpan NewDuration { get; }

	public AppointmentResizingEventArgs(CustomAppointment appointment, DataRow sourceRow, DateTime newStart, DateTime newEnd, TimeSpan newDuration)
		: base(cancel: false)
	{
		Appointment = appointment;
		SourceRow = sourceRow;
		NewStart = newStart;
		NewEnd = newEnd;
		NewDuration = newDuration;
	}
}
