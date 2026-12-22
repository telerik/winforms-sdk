using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Telerik.TestingCS;

[StandardModule]
public sealed class TestData
{
	private struct ResourceSpec
	{
		public readonly string Key;

		public readonly string DisplayName;

		public readonly int RosterId;

		public readonly double ShiftStartOffsetHours;

		public readonly double ShiftEndOffsetHours;

		public readonly double? ExtendedEndOffsetHours;

		public readonly bool IsOnCall;

		public readonly bool IsAvailable;

		public readonly bool IsUnassigned;

		public ResourceSpec(string key, string displayName, int rosterId, double shiftStartOffsetHours, double shiftEndOffsetHours, double? extendedEndOffsetHours = null, bool isOnCall = false, bool isAvailable = false, bool isUnassigned = false)
		{
			this = default;
			Key = key;
			DisplayName = displayName;
			RosterId = rosterId;
			ShiftStartOffsetHours = shiftStartOffsetHours;
			ShiftEndOffsetHours = shiftEndOffsetHours;
			ExtendedEndOffsetHours = extendedEndOffsetHours;
			IsOnCall = isOnCall;
			IsAvailable = isAvailable;
			IsUnassigned = isUnassigned;
		}
	}

	private static readonly Random _rng = new Random(101);

	private static DataTable _resourceData;

	private static DataTable _appointmentData;

	private static readonly string[] _firstNames = new string[20]
	{
		"Alistair", "Callum", "Declan", "Ewan", "Fergus", "Graham", "Hamish", "Kieran", "Liam", "Malcolm",
		"Neil", "Owen", "Ross", "Scott", "Stuart", "Toby", "Blair", "Craig", "Fraser", "Gordon"
	};

	private static readonly string[] _lastNames = new string[20]
	{
		"Baird", "Cameron", "Docherty", "Ferguson", "Gillespie", "Henderson", "Johnston", "Kerr", "Leslie", "MacLeod",
		"Morrison", "Paterson", "Reid", "Robertson", "Ross", "Simpson", "Stewart", "Thomson", "Wallace", "Wilson"
	};

	private static readonly string[] _codes = new string[10] { "CH66", "DN20", "BL6", "CH63", "DN35", "S44", "ST5", "NG5", "PE6", "NG16" };

	public static DataTable ResourceData => _resourceData;

	public static DataTable AppointmentData => _appointmentData;

	public static void BuildTestData([Optional][DateTimeConstant(0L)] DateTime baseDate)
	{
		DateTime dateTime = ((DateTime.Compare(baseDate, DateTime.MinValue) == 0) ? new DateTime(2026, 11, 27) : baseDate.Date).AddHours(4.0);
		_resourceData = CreateResourceDataTable();
		_appointmentData = CreateAppointmentDataTable();
		HashSet<string> usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, ResourceSpec> dictionary = new Dictionary<string, ResourceSpec>(StringComparer.Ordinal)
		{
			{
				"Barry",
				new ResourceSpec("Barry", RandomPersonName(usedNames), 101, 2.0, 24.0)
			},
			{
				"Ben",
				new ResourceSpec("Ben", RandomPersonName(usedNames), 102, 2.0, 24.0)
			},
			{
				"DavidD",
				new ResourceSpec("DavidD", RandomPersonName(usedNames), 103, 2.0, 24.0)
			},
			{
				"DavidL",
				new ResourceSpec("DavidL", RandomPersonName(usedNames), 104, 2.0, 24.0)
			},
			{
				"Gary",
				new ResourceSpec("Gary", RandomPersonName(usedNames), 105, 2.0, 8.0)
			},
			{
				"Ian",
				new ResourceSpec("Ian", RandomPersonName(usedNames), 106, 2.0, 24.0)
			},
			{
				"Joseph",
				new ResourceSpec("Joseph", RandomPersonName(usedNames), 107, 2.0, 24.0)
			},
			{
				"Lewis",
				new ResourceSpec("Lewis", RandomPersonName(usedNames), 108, 2.0, 24.0)
			},
			{
				"Luke",
				new ResourceSpec("Luke", RandomPersonName(usedNames), 109, 2.0, 24.0, null, isOnCall: false, isAvailable: true)
			},
			{
				"Martin",
				new ResourceSpec("Martin", RandomPersonName(usedNames), 110, 2.0, 8.0)
			},
			{
				"Matthew",
				new ResourceSpec("Matthew", RandomPersonName(usedNames), 111, 2.0, 8.0)
			},
			{
				"Max",
				new ResourceSpec("Max", RandomPersonName(usedNames), 112, 2.0, 24.0)
			},
			{
				"Owayne",
				new ResourceSpec("Owayne", RandomPersonName(usedNames), 113, 2.0, 24.0)
			},
			{
				"Paul",
				new ResourceSpec("Paul", RandomPersonName(usedNames), 114, 2.0, 24.0)
			},
			{
				"Rikki",
				new ResourceSpec("Rikki", RandomPersonName(usedNames), 115, 2.0, 24.0)
			},
			{
				"John",
				new ResourceSpec("John", RandomPersonName(usedNames), 116, 2.0, 24.0)
			},
			{
				"Agency10",
				new ResourceSpec("Agency10", RandomPersonName(usedNames), 117, 2.0, 8.0)
			},
			{
				"Agency11",
				new ResourceSpec("Agency11", RandomPersonName(usedNames), 118, 2.0, 24.0)
			},
			{
				"Agency12",
				new ResourceSpec("Agency12", RandomPersonName(usedNames), 119, 2.0, 24.0)
			},
			{
				"Agency3SCU",
				new ResourceSpec("Agency3SCU", RandomPersonName(usedNames), 120, 2.0, 24.0)
			},
			{
				"Ryan",
				new ResourceSpec("Ryan", RandomPersonName(usedNames), 121, 2.0, 8.0)
			},
			{
				"Shane",
				new ResourceSpec("Shane", RandomPersonName(usedNames), 122, 2.0, 8.0)
			},
			{
				"Simon",
				new ResourceSpec("Simon", RandomPersonName(usedNames), 123, 2.0, 8.0)
			},
			{
				"Tavane",
				new ResourceSpec("Tavane", RandomPersonName(usedNames), 124, 2.0, 24.0)
			},
			{
				"Bill",
				new ResourceSpec("Bill", RandomPersonName(usedNames), 125, 2.0, 24.0)
			},
			{
				"Unassigned",
				new ResourceSpec("Unassigned", "Not Scheduled", -1, 0.0, 24.0, null, isOnCall: false, isAvailable: false, isUnassigned: true)
			}
		};
		foreach (KeyValuePair<string, ResourceSpec> item in dictionary)
		{
			ResourceSpec value = item.Value;
			DataRow dataRow = _resourceData.NewRow();
			dataRow["RosterID"] = value.RosterId;
			dataRow["TeamMemberUserDisplayName"] = value.DisplayName;
			dataRow["DescriptionText"] = $"{value.DisplayName} ({value.RosterId})";
			dataRow["ShiftStartDateTime"] = dateTime.AddHours(value.ShiftStartOffsetHours);
			dataRow["ShiftEndDateTime"] = dateTime.AddHours(value.ShiftEndOffsetHours);
			double? extendedEndOffsetHours = value.ExtendedEndOffsetHours;
			if (extendedEndOffsetHours.HasValue)
			{
				ref DateTime reference = ref dateTime;
				extendedEndOffsetHours = value.ExtendedEndOffsetHours;
				dataRow["CompositeShiftEndDateTime"] = reference.AddHours(extendedEndOffsetHours.Value);
			}
			else
			{
				dataRow["CompositeShiftEndDateTime"] = DBNull.Value;
			}
			dataRow["IsOnCall"] = value.IsOnCall;
			dataRow["IsAvailable"] = value.IsAvailable;
			_resourceData.Rows.Add(dataRow);
		}
		int value2 = 1000;
		int value3 = 5000;
		void AddAppt(string resKey, double startHoursFrom4Am, double durationHours, string summary, int trafficLightId)
		{
			ResourceSpec resourceSpec = dictionary[resKey];
			DateTime dateTime2 = dateTime.AddHours(startHoursFrom4Am);
			int num = checked((int)Math.Round(durationHours * 60.0));
			DataRow dataRow2 = _appointmentData.NewRow();
			dataRow2["TeamScheduleID"] = Increment(ref value2);
			dataRow2["RosterID"] = resourceSpec.RosterId;
			dataRow2["TaskID"] = Increment(ref value3);
			dataRow2["SummaryText"] = summary;
			dataRow2["DescriptionText"] = $"{summary} | {resourceSpec.DisplayName}";
			dataRow2["TrafficLightID"] = trafficLightId;
			dataRow2["ScheduleStartDateTime"] = dateTime2;
			dataRow2["ScheduleFinishDateTime"] = dateTime2.AddMinutes(num);
			dataRow2["CompositeDurationMins"] = num;
			dataRow2["FixedStartDateTime"] = DBNull.Value;
			dataRow2["FixedFinishDateTime"] = DBNull.Value;
			dataRow2["StartAfterDateTime"] = DBNull.Value;
			dataRow2["FinishBeforeDateTime"] = DBNull.Value;
			dataRow2["IsInProgress"] = false;
			dataRow2["IsComplete"] = false;
			dataRow2["MinDurationMins"] = 15;
			dataRow2["COLUMN_HASCHANGED"] = false;
			_appointmentData.Rows.Add(dataRow2);
		}
		AddAppt("Barry", 8.5, 0.75, "BA", 2);
		AddAppt("Barry", 12.0, 4.5, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 3);
		AddAppt("Ben", 4.0, 9.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Ben", 13.0, 0.75, "RE", 3);
		AddAppt("Ben", 13.75, 0.75, "RE", 3);
		AddAppt("DavidD", 8.5, 0.75, "BA", 2);
		AddAppt("DavidD", 12.0, 4.5, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 3);
		AddAppt("DavidL", 2.0, 0.75, "TO", 4);
		AddAppt("Gary", 1.0, 0.75, "RE", 1);
		AddAppt("Gary", 14.0, 2.5, $"IN | OP | {RandomCode()} |", 3);
		AddAppt("Ian", 4.0, 9.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Ian", 13.0, 0.75, "RE", 3);
		AddAppt("Joseph", 4.25, 9.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Joseph", 13.25, 0.75, "RE", 3);
		AddAppt("Lewis", 2.0, 0.75, "TO", 4);
		AddAppt("Lewis", 5.0, 0.75, "RE", 2);
		AddAppt("Lewis", 8.75, 0.5, "A", 2);
		AddAppt("Martin", 2.0, 0.75, "RE", 1);
		AddAppt("Matthew", 2.0, 0.75, "RE", 1);
		AddAppt("Max", 3.5, 0.75, "BA", 2);
		AddAppt("Max", 4.25, 9.5, $"OP | {RandomCode()} | {_rng.Next(100000, 999999)}E - {_rng.Next(1, 50)}", 2);
		AddAppt("Owayne", 4.25, 8.5, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Owayne", 12.75, 0.75, "RE", 3);
		AddAppt("Owayne", 10.0, 0.5, "R", 3);
		AddAppt("Rikki", 4.0, 9.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Rikki", 13.0, 0.75, "RE", 3);
		AddAppt("Agency11", 4.0, 10.0, $"OP | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Agency11", 4.0, 10.0, $"OP | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Agency11", 4.0, 12.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Agency3SCU", 4.0, 9.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Agency3SCU", 13.0, 0.75, "RE", 3);
		AddAppt("Ryan", 2.0, 0.75, "RE", 1);
		AddAppt("Ryan", 5.0, 0.75, "MA", 2);
		AddAppt("Shane", 2.0, 0.75, "RE", 1);
		AddAppt("Simon", 2.0, 0.75, "RE", 1);
		AddAppt("Tavane", 4.0, 9.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Tavane", 13.0, 0.75, "RE", 3);
		AddAppt("Unassigned", 2.0, 0.75, "RE", 1);
		AddAppt("Unassigned", 5.0, 0.75, "MA", 2);
		AddAppt("Unassigned", 2.0, 0.75, "RE", 1);
		AddAppt("Unassigned", 2.0, 0.75, "RE", 1);
		AddAppt("Unassigned", 4.0, 9.0, $"IN | {RandomCode()} | {_rng.Next(100000, 999999)} - {_rng.Next(1, 30)}", 2);
		AddAppt("Unassigned", 13.0, 0.75, "RE", 3);
	}

	private static DataTable CreateResourceDataTable()
	{
		DataTable dataTable = new DataTable("Resources");
		dataTable.Columns.Add("RosterID", typeof(int));
		dataTable.Columns.Add("TeamMemberUserDisplayName", typeof(string));
		dataTable.Columns.Add("DescriptionText", typeof(string));
		dataTable.Columns.Add("ShiftStartDateTime", typeof(DateTime));
		dataTable.Columns.Add("ShiftEndDateTime", typeof(DateTime));
		dataTable.Columns.Add("CompositeShiftEndDateTime", typeof(DateTime));
		dataTable.Columns.Add("IsOnCall", typeof(bool));
		dataTable.Columns.Add("IsAvailable", typeof(bool));
		return dataTable;
	}

	private static DataTable CreateAppointmentDataTable()
	{
		DataTable dataTable = new DataTable("Appointments");
		dataTable.Columns.Add("TeamScheduleID", typeof(int));
		dataTable.Columns.Add("RosterID", typeof(int));
		dataTable.Columns.Add("TaskID", typeof(int));
		dataTable.Columns.Add("SummaryText", typeof(string));
		dataTable.Columns.Add("DescriptionText", typeof(string));
		dataTable.Columns.Add("TrafficLightID", typeof(int));
		dataTable.Columns.Add("ScheduleStartDateTime", typeof(DateTime));
		dataTable.Columns.Add("ScheduleFinishDateTime", typeof(DateTime));
		dataTable.Columns.Add("CompositeDurationMins", typeof(int));
		dataTable.Columns.Add("FixedStartDateTime", typeof(DateTime));
		dataTable.Columns.Add("FixedFinishDateTime", typeof(DateTime));
		dataTable.Columns.Add("StartAfterDateTime", typeof(DateTime));
		dataTable.Columns.Add("FinishBeforeDateTime", typeof(DateTime));
		dataTable.Columns.Add("IsInProgress", typeof(bool));
		dataTable.Columns.Add("IsComplete", typeof(bool));
		dataTable.Columns.Add("MinDurationMins", typeof(int));
		dataTable.Columns.Add("IsLeadOp", typeof(bool));
		dataTable.Columns.Add("HasSchedule", typeof(bool));
		dataTable.Columns.Add("COLUMN_HASCHANGED", typeof(bool));
		return dataTable;
	}

	private static string RandomPersonName(HashSet<string> usedNames)
	{
		int num = 1;
		do
		{
			string text = $"{_firstNames[_rng.Next(_firstNames.Length)]} {_lastNames[_rng.Next(_lastNames.Length)]}";
			if (usedNames.Add(text))
			{
				return text;
			}
			num = checked(num + 1);
		}
		while (num <= 100);
		return $"{_firstNames[_rng.Next(_firstNames.Length)]} {_lastNames[_rng.Next(_lastNames.Length)]} {_rng.Next(10, 99)}";
	}

	private static string RandomCode()
	{
		return _codes[_rng.Next(_codes.Length)];
	}

	private static int Increment(ref int value)
	{
		checked
		{
			value++;
			return value;
		}
	}
}
