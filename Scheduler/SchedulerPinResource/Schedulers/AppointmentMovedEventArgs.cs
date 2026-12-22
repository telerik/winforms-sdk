using System;
using System.Data;

namespace Telerik.TestingCS.Controls.Schedulers;

public class AppointmentMovedEventArgs : EventArgs
{
	public CustomAppointment Appointment { get; }

	public DataRow SourceRow { get; }

	public DateTime PreviousStart { get; }

	public DateTime PreviousEnd { get; }

	public int? PreviousResourceId { get; }

	public DateTime NewStart { get; }

	public DateTime NewEnd { get; }

	public int? NewResourceId { get; }

	public bool WasResized { get; }

	public AppointmentMovedEventArgs(CustomAppointment appointment, DataRow sourceRow, DateTime previousStart, DateTime previousEnd, int? previousResourceId, DateTime newStart, DateTime newEnd, int? newResourceId, bool wasResized)
	{
		Appointment = appointment;
		SourceRow = sourceRow;
		PreviousStart = previousStart;
		PreviousEnd = previousEnd;
		PreviousResourceId = previousResourceId;
		NewStart = newStart;
		NewEnd = newEnd;
		NewResourceId = newResourceId;
		WasResized = wasResized;
	}
}
