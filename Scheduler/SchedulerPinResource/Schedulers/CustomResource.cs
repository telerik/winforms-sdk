using System;
using System.Data;
using Telerik.WinControls.UI;

namespace Telerik.TestingCS.Controls.Schedulers;

public class CustomResource : Resource
{
	public string ResourceDesc { get; set; }

	public DateTime ShiftStartDateTime { get; set; }

	public DateTime ShiftEndDateTime { get; set; }

	public DateTime CompositeShiftEndDateTime { get; set; }

	public bool IsUnAssigned { get; set; }

	public bool IsOnCall { get; set; }

	public bool IsAvailable { get; set; }

	public DataRow SourceRow { get; set; }

	public CustomResource()
	{
	}

	public CustomResource(int id, string name, string resourceDesc, DateTime shiftStartDateTime, DateTime shiftEndDateTime, DateTime? extendedShiftEnd = null, bool isUnAssigned = false, bool isOnCall = false, bool isAvailable = false)
	{
		Id = new EventId(id);
		Name = name;
		ResourceDesc = resourceDesc;
		ShiftStartDateTime = shiftStartDateTime;
		ShiftEndDateTime = shiftEndDateTime;
		IsUnAssigned = isUnAssigned;
		CompositeShiftEndDateTime = extendedShiftEnd ?? ShiftEndDateTime;
		IsOnCall = isOnCall;
		IsAvailable = isAvailable;
	}
}
