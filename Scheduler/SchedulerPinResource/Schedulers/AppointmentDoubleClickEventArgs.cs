using System.ComponentModel;
using System.Data;

namespace Telerik.TestingCS.Controls.Schedulers;

public class AppointmentDoubleClickEventArgs : HandledEventArgs
{
	public CustomAppointment Appointment { get; }

	public DataRow SourceRow { get; }

	public AppointmentDoubleClickEventArgs(CustomAppointment appointment, DataRow sourceRow, bool handled = false)
		: base(handled)
	{
		Appointment = appointment;
		SourceRow = sourceRow;
	}
}
